using System.Collections.Concurrent;
using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;
using Anthropic.Models.Messages.Batches;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Claude qua SDK chính thức. Hướng dẫn và đề bài được đánh dấu cache rõ ràng.
/// Có thêm gửi theo lô (Message Batches, rẻ hơn 50%) cho bộ kiểm thử.
/// </summary>
public sealed class ClaudeProvider(string ten, NhaCungCapOptions opt, KeyPool keys) : IModelProvider, IBatchProvider, IStreamProvider
{
    readonly ConcurrentDictionary<string, AnthropicClient> _clients = new();

    public string Ten => ten;
    public bool LaCheDoThu => false;

    AnthropicClient Client(string key) => _clients.GetOrAdd(key, k => new AnthropicClient { ApiKey = k, MaxRetries = 0 });

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(async key =>
        {
            var p = TaoParams(yc);
            return DocKetQua(await GoiCoBatLoi(() => Client(key).Messages.Create(p, ct)));
        }, TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    /// <summary>Gọi kiểu streaming: báo từng đoạn chữ (phần suy nghĩ không báo), cuối cùng trả cả câu và số token.</summary>
    public Task<KetQuaModel> GoiStreamAsync(YeuCauModel yc, Action<string> nhanDoan, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiCoBatLoi(async () =>
        {
            var sb = new System.Text.StringBuilder();
            long vao = 0, ra = 0, docCache = 0, ghiCache = 0;
            bool tuChoi = false;
            await foreach (var ev in Client(key).Messages.CreateStreaming(TaoParams(yc), ct))
            {
                if (ev.TryPickStart(out var bd))
                {
                    vao = bd.Message.Usage.InputTokens;
                    docCache = bd.Message.Usage.CacheReadInputTokens ?? 0;
                    ghiCache = bd.Message.Usage.CacheCreationInputTokens ?? 0;
                }
                else if (ev.TryPickContentBlockDelta(out var d) && d.Delta.TryPickText(out var t) && t.Text.Length > 0)
                {
                    sb.Append(t.Text);
                    nhanDoan(t.Text);
                }
                else if (ev.TryPickDelta(out var md))
                {
                    ra = md.Usage.OutputTokens;
                    if (md.Delta.StopReason == "refusal") tuChoi = true;
                }
            }
            return new KetQuaModel(sb.ToString().Trim(), (int)(vao + docCache + ghiCache), (int)ra, (int)docCache,
                BiTuChoi: tuChoi);
        }), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    static MessageCreateParams TaoParams(YeuCauModel yc) => new()
    {
        Model = yc.Model,
        MaxTokens = yc.MaxTokens,
        System = TaoSystem(yc),
        Messages = TaoMessages(yc),
        OutputConfig = TaoOutputConfig(yc),
        // Tự cache cả phần hội thoại đang dài ra (lượt 2, 3... đọc lại lịch sử từ cache).
        CacheControl = new CacheControlEphemeral(),
    };

    public Task<IReadOnlyList<KetQuaModel>> GoiTheoLoAsync(IReadOnlyList<YeuCauModel> ds, Action<string>? baoTienDo, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync<IReadOnlyList<KetQuaModel>>(async key =>
        {
            var client = Client(key);
            var requests = ds.Select((yc, i) => new Request
            {
                CustomID = $"r{i}",
                Params = new Params
                {
                    Model = yc.Model,
                    MaxTokens = yc.MaxTokens,
                    System = TaoSystem(yc),
                    Messages = TaoMessages(yc),
                    OutputConfig = TaoOutputConfig(yc),
                },
            }).ToList();

            var batch = await GoiCoBatLoi(() => client.Messages.Batches.Create(new BatchCreateParams { Requests = requests }, ct));
            baoTienDo?.Invoke($"Đã gửi lô {batch.ID} ({ds.Count} yêu cầu), đang chờ xử lý…");
            var batDau = DateTimeOffset.UtcNow;
            while (true)
            {
                batch = await GoiCoBatLoi(() => client.Messages.Batches.Retrieve(batch.ID, cancellationToken: ct));
                if (batch.ProcessingStatus.ToString().Contains("ended", StringComparison.OrdinalIgnoreCase)) break;
                baoTienDo?.Invoke($"  …{(int)(DateTimeOffset.UtcNow - batDau).TotalSeconds}s: xong {batch.RequestCounts.Succeeded}/{ds.Count}");
                await Task.Delay(TimeSpan.FromSeconds(15), ct);
            }

            // Kết quả về không theo thứ tự: ghép lại theo CustomID.
            var theoId = new Dictionary<string, KetQuaModel>();
            await foreach (var r in client.Messages.Batches.ResultsStreaming(batch.ID, cancellationToken: ct))
                theoId[r.CustomID] = r.Result.TryPickSucceeded(out var ok)
                    ? DocKetQua(ok.Message)
                    : new KetQuaModel("", 0, 0, 0, BiTuChoi: true);
            return ds.Select((_, i) => theoId.GetValueOrDefault($"r{i}") ?? new KetQuaModel("", 0, 0, 0, BiTuChoi: true)).ToList();
        }, TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), ds[0].Model);

    static List<TextBlockParam> TaoSystem(YeuCauModel yc)
    {
        var system = new List<TextBlockParam> { new() { Text = yc.HuongDan, CacheControl = new CacheControlEphemeral() } };
        if (yc.NguCanh is not null) system.Add(new() { Text = yc.NguCanh, CacheControl = new CacheControlEphemeral() });
        return system;
    }

    static List<MessageParam> TaoMessages(YeuCauModel yc) =>
        yc.TinNhan.Select(m => m.LaHocSinh ? (MessageParam)new UserMessageParam(m.NoiDung) : new AssistantMessageParam(m.NoiDung)).ToList();

    static OutputConfig? TaoOutputConfig(YeuCauModel yc)
    {
        if (yc.Effort is null && yc.TraVeJson is null) return null;
        var cfg = new OutputConfig();
        if (yc.Effort is { } e)
            cfg = cfg with { Effort = e switch { "high" => Effort.High, "medium" => Effort.Medium, _ => Effort.Low } }; // Claude không có "minimal"
        if (yc.TraVeJson is { } truong)
            cfg = cfg with
            {
                Format = new JsonOutputFormat
                {
                    Schema = new Dictionary<string, JsonElement>
                    {
                        ["type"] = JsonSerializer.SerializeToElement("object"),
                        ["properties"] = JsonSerializer.SerializeToElement(truong.ToDictionary(t => t.Ten, t => new { type = t.Kieu })),
                        ["required"] = JsonSerializer.SerializeToElement(truong.Select(t => t.Ten).ToArray()),
                        ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
                    },
                },
            };
        return cfg;
    }

    static KetQuaModel DocKetQua(Message res)
    {
        var text = string.Join("\n", res.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text));
        long docCache = res.Usage.CacheReadInputTokens ?? 0, ghiCache = res.Usage.CacheCreationInputTokens ?? 0;
        return new KetQuaModel(
            text.Trim(),
            TokenVao: (int)(res.Usage.InputTokens + docCache + ghiCache),
            TokenRa: (int)res.Usage.OutputTokens,
            TokenDocCache: (int)docCache,
            BiTuChoi: res.StopReason == "refusal");
    }

    static async Task<T> GoiCoBatLoi<T>(Func<Task<T>> goi)
    {
        try { return await goi(); }
        catch (AnthropicRateLimitException e) { throw new ModelException("Claude: vượt giới hạn tần suất (429).", true, e, gioiHan: true); }
        catch (AnthropicUnauthorizedException e) { throw new ModelException("Claude: API key không hợp lệ (401).", true, e); }
        catch (AnthropicForbiddenException e) { throw new ModelException("Claude: key không có quyền (403).", true, e); }
        catch (AnthropicNotFoundException e) { throw new ModelException("Claude: không tìm thấy model (404). Kiểm tra tên model.", false, e); }
        catch (Anthropic5xxException e) { throw new ModelException("Claude: máy chủ lỗi hoặc quá tải.", false, e, tamThoi: true); }
        catch (AnthropicIOException e) { throw new ModelException("Không kết nối được Claude.", false, e, tamThoi: true); }
        catch (AnthropicApiException e) { throw new ModelException($"Claude: yêu cầu bị từ chối: {e.Message}", false, e); }
    }
}
