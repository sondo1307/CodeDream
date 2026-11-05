using System.Collections.Concurrent;
using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace CodeDream.HocCode.AI;

/// <summary>Claude qua SDK chính thức. Hướng dẫn và đề bài được đánh dấu cache rõ ràng.</summary>
public sealed class ClaudeProvider(string ten, NhaCungCapOptions opt, KeyPool keys) : IModelProvider
{
    readonly ConcurrentDictionary<string, AnthropicClient> _clients = new();

    public string Ten => ten;
    public bool LaCheDoThu => false;

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi));

    async Task<KetQuaModel> GoiVoiKeyAsync(YeuCauModel yc, string key)
    {
        var client = _clients.GetOrAdd(key, k => new AnthropicClient { ApiKey = k, MaxRetries = 0 });

        var system = new List<TextBlockParam>
        {
            new() { Text = yc.HuongDan, CacheControl = new CacheControlEphemeral() },
        };
        if (yc.NguCanh is not null)
            system.Add(new() { Text = yc.NguCanh, CacheControl = new CacheControlEphemeral() });

        var messages = new List<MessageParam>();
        foreach (var m in yc.TinNhan)
            messages.Add(m.LaHocSinh ? new UserMessageParam(m.NoiDung) : new AssistantMessageParam(m.NoiDung));

        var p = new MessageCreateParams
        {
            Model = yc.Model,
            MaxTokens = yc.MaxTokens,
            System = system,
            Messages = messages,
        };
        if (yc.TraVeJson is { } truong)
        {
            p = p with
            {
                OutputConfig = new OutputConfig
                {
                    Format = new JsonOutputFormat
                    {
                        Schema = new Dictionary<string, JsonElement>
                        {
                            ["type"] = JsonSerializer.SerializeToElement("object"),
                            ["properties"] = JsonSerializer.SerializeToElement(
                                truong.ToDictionary(t => t.Ten, t => new { type = t.Kieu })),
                            ["required"] = JsonSerializer.SerializeToElement(truong.Select(t => t.Ten).ToArray()),
                            ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
                        },
                    },
                },
            };
        }

        Message res;
        try
        {
            res = await client.Messages.Create(p);
        }
        catch (AnthropicRateLimitException e) { throw new ModelException("Claude: vượt giới hạn tần suất (429).", true, e); }
        catch (AnthropicUnauthorizedException e) { throw new ModelException("Claude: API key không hợp lệ (401).", true, e); }
        catch (AnthropicForbiddenException e) { throw new ModelException("Claude: key không có quyền (403).", true, e); }
        catch (AnthropicNotFoundException e) { throw new ModelException("Claude: không tìm thấy model (404). Kiểm tra tên model.", false, e); }
        catch (Anthropic5xxException e) { throw new ModelException("Claude: lỗi máy chủ.", true, e); }
        catch (AnthropicIOException e) { throw new ModelException("Không kết nối được Claude.", true, e); }
        catch (AnthropicApiException e) { throw new ModelException($"Claude: yêu cầu bị từ chối: {e.Message}", false, e); }

        var text = string.Join("\n", res.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text));
        return new KetQuaModel(
            text.Trim(),
            TokenVao: (int)res.Usage.InputTokens + (int)(res.Usage.CacheReadInputTokens ?? 0) + (int)(res.Usage.CacheCreationInputTokens ?? 0),
            TokenRa: (int)res.Usage.OutputTokens,
            TokenDocCache: (int)(res.Usage.CacheReadInputTokens ?? 0),
            BiTuChoi: res.StopReason == "refusal");
    }
}
