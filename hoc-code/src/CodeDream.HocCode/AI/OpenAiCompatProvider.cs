using System.Text;
using System.Text.Json.Nodes;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Mọi API theo chuẩn OpenAI chat/completions: OpenAI, Groq, OpenRouter, DeepSeek...
/// Các bên này tự cache phần đầu prompt giống nhau, nên giữ thứ tự cố định → thay đổi.
/// </summary>
public sealed class OpenAiCompatProvider(string ten, HttpClient http, NhaCungCapOptions opt, KeyPool keys) : IModelProvider, IStreamProvider
{
    public string Ten => ten;
    public bool LaCheDoThu => false;

    readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _khongNhanEffort = new();

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key, ct), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    public Task<KetQuaModel> GoiStreamAsync(YeuCauModel yc, Action<string> nhanDoan, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key, ct, nhanDoan), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    internal JsonObject TaoBody(YeuCauModel yc, bool guiEffort = true)
    {
        var heThong = yc.NguCanh is null ? yc.HuongDan : yc.HuongDan + "\n\n" + yc.NguCanh;
        if (yc.TraVeJson is { } truong)
            heThong += "\n\nChỉ trả về một object JSON có các trường: " + string.Join(", ", truong.Select(t => $"{t.Ten} ({t.Kieu})")) + ".";

        var messages = new JsonArray(new JsonObject { ["role"] = "system", ["content"] = heThong });
        foreach (var m in yc.TinNhan)
            messages.Add(new JsonObject { ["role"] = m.LaHocSinh ? "user" : "assistant", ["content"] = m.NoiDung });

        var body = new JsonObject { ["model"] = yc.Model, ["messages"] = messages, [opt.MaxTokensField] = yc.MaxTokens };
        if (yc.TraVeJson is not null) body["response_format"] = new JsonObject { ["type"] = "json_object" };
        if (guiEffort && yc.Effort is { } effort) body["reasoning_effort"] = effort;
        return body;
    }

    async Task<KetQuaModel> GoiVoiKeyAsync(YeuCauModel yc, string key, CancellationToken ct, Action<string>? nhanDoan = null)
    {
        var baseUrl = (opt.BaseUrl ?? "https://api.openai.com/v1").TrimEnd('/');
        var guiEffort = yc.Effort is not null && !_khongNhanEffort.ContainsKey(yc.Model);
        var body = TaoBody(yc, guiEffort);
        if (nhanDoan is not null)
        {
            body["stream"] = true;
            body["stream_options"] = new JsonObject { ["include_usage"] = true }; // phần cuối có số token
        }
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
        req.Headers.Authorization = new("Bearer", key);

        HttpResponseMessage res;
        try { res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (HttpRequestException e) { throw new ModelException($"Không kết nối được {ten}.", false, e, tamThoi: true); }
        catch (TaskCanceledException e) when (!ct.IsCancellationRequested)
        {
            throw new ModelException($"{yc.Model} không trả lời kịp (hết giờ chờ), có thể đang quá tải.", false, e, tamThoi: true, thuLaiDuoc: false);
        }

        using (res)
        {
            if (res.IsSuccessStatusCode && nhanDoan is not null)
            {
                try { return await DocStreamAsync(res, nhanDoan, ct); }
                catch (Exception e) when (e is HttpRequestException or IOException)
                {
                    throw new ModelException($"{ten}: mất kết nối giữa chừng.", false, e, tamThoi: true);
                }
                catch (TaskCanceledException e) when (!ct.IsCancellationRequested)
                {
                    throw new ModelException($"{yc.Model} không trả lời kịp (hết giờ chờ), có thể đang quá tải.", false, e, tamThoi: true, thuLaiDuoc: false);
                }
            }
            var text = await res.Content.ReadAsStringAsync(ct);
            // Model không có chế độ suy luận thì không nhận reasoning_effort: bỏ đi và gửi lại.
            if (res.StatusCode == System.Net.HttpStatusCode.BadRequest && guiEffort && text.Contains("reasoning", StringComparison.OrdinalIgnoreCase))
            {
                _khongNhanEffort[yc.Model] = true;
                return await GoiVoiKeyAsync(yc, key, ct, nhanDoan);
            }
            if (!res.IsSuccessStatusCode) throw GeminiProvider.LoiTuHttp(ten, res.StatusCode, text);

            var root = JsonNode.Parse(text)!;
            var choice = root["choices"]?[0];
            var u = root["usage"];
            return new KetQuaModel(
                choice?["message"]?["content"]?.GetValue<string>()?.Trim() ?? "",
                TokenVao: u?["prompt_tokens"]?.GetValue<int>() ?? 0,
                TokenRa: u?["completion_tokens"]?.GetValue<int>() ?? 0,
                TokenDocCache: u?["prompt_tokens_details"]?["cached_tokens"]?.GetValue<int>() ?? 0,
                BiTuChoi: choice?["finish_reason"]?.GetValue<string>() == "content_filter");
        }
    }

    /// <summary>Đọc luồng SSE: mỗi dòng "data: {...}" có choices[0].delta.content; kết thúc bằng "data: [DONE]".</summary>
    static async Task<KetQuaModel> DocStreamAsync(HttpResponseMessage res, Action<string> nhanDoan, CancellationToken ct)
    {
        using var doc = new StreamReader(await res.Content.ReadAsStreamAsync(ct), Encoding.UTF8);
        var sb = new StringBuilder();
        string? lyDo = null;
        JsonNode? u = null;
        while (await doc.ReadLineAsync(ct) is { } dong)
        {
            if (!dong.StartsWith("data:", StringComparison.Ordinal)) continue;
            var du = dong.AsSpan(5).Trim().ToString();
            if (du == "[DONE]") break;
            var root = JsonNode.Parse(du);
            if (root is null) continue;
            var choice = root["choices"]?.AsArray() is { Count: > 0 } ds ? ds[0] : null;
            // Chỉ lấy phần trả lời; phần suy luận (reasoning/reasoning_content) bỏ qua, tính là thời gian suy nghĩ.
            if (choice?["delta"]?["content"]?.GetValue<string>() is { Length: > 0 } t) { sb.Append(t); nhanDoan(t); }
            lyDo = choice?["finish_reason"]?.GetValue<string>() ?? lyDo;
            u = root["usage"] ?? root["x_groq"]?["usage"] ?? u;
        }
        return new KetQuaModel(
            sb.ToString().Trim(),
            TokenVao: u?["prompt_tokens"]?.GetValue<int>() ?? 0,
            TokenRa: u?["completion_tokens"]?.GetValue<int>() ?? 0,
            TokenDocCache: u?["prompt_tokens_details"]?["cached_tokens"]?.GetValue<int>() ?? 0,
            BiTuChoi: lyDo == "content_filter");
    }
}
