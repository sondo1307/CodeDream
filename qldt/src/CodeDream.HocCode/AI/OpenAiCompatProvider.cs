using System.Text;
using System.Text.Json.Nodes;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Mọi API theo chuẩn OpenAI chat/completions: OpenAI, Groq, OpenRouter, DeepSeek...
/// Các bên này tự cache phần đầu prompt giống nhau, nên giữ thứ tự cố định → thay đổi.
/// </summary>
public sealed class OpenAiCompatProvider(string ten, HttpClient http, NhaCungCapOptions opt, KeyPool keys) : IModelProvider
{
    public string Ten => ten;
    public bool LaCheDoThu => false;

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key, ct), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi));

    internal JsonObject TaoBody(YeuCauModel yc)
    {
        var heThong = yc.NguCanh is null ? yc.HuongDan : yc.HuongDan + "\n\n" + yc.NguCanh;
        if (yc.TraVeJson is { } truong)
            heThong += "\n\nChỉ trả về một object JSON có các trường: " + string.Join(", ", truong.Select(t => $"{t.Ten} ({t.Kieu})")) + ".";

        var messages = new JsonArray(new JsonObject { ["role"] = "system", ["content"] = heThong });
        foreach (var m in yc.TinNhan)
            messages.Add(new JsonObject { ["role"] = m.LaHocSinh ? "user" : "assistant", ["content"] = m.NoiDung });

        var body = new JsonObject { ["model"] = yc.Model, ["messages"] = messages, [opt.MaxTokensField] = yc.MaxTokens };
        if (yc.TraVeJson is not null) body["response_format"] = new JsonObject { ["type"] = "json_object" };
        return body;
    }

    async Task<KetQuaModel> GoiVoiKeyAsync(YeuCauModel yc, string key, CancellationToken ct)
    {
        var baseUrl = (opt.BaseUrl ?? "https://api.openai.com/v1").TrimEnd('/');
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
        {
            Content = new StringContent(TaoBody(yc).ToJsonString(), Encoding.UTF8, "application/json"),
        };
        req.Headers.Authorization = new("Bearer", key);

        HttpResponseMessage res;
        try { res = await http.SendAsync(req, ct); }
        catch (HttpRequestException e) { throw new ModelException($"Không kết nối được {ten}.", true, e); }

        using (res)
        {
            var text = await res.Content.ReadAsStringAsync(ct);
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
}
