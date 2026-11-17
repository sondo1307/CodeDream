using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Gemini API (generateContent). Gemini tự cache phần đầu prompt giống nhau giữa các request
/// (implicit caching), nên hướng dẫn và đề bài luôn đặt trước, phần thay đổi đặt sau.
/// </summary>
public sealed class GeminiProvider(string ten, HttpClient http, NhaCungCapOptions opt, KeyPool keys) : IModelProvider, IStreamProvider
{
    public string Ten => ten;
    public bool LaCheDoThu => false;

    // Model nào báo không nhận thinkingConfig thì lần sau không gửi nữa.
    readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _khongNhanThinking = new();

    string BaseUrl => (opt.BaseUrl ?? "https://generativelanguage.googleapis.com/v1beta").TrimEnd('/');

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key, ct), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    public Task<KetQuaModel> GoiStreamAsync(YeuCauModel yc, Action<string> nhanDoan, CancellationToken ct = default) =>
        keys.ThuLanLuotAsync(key => GoiVoiKeyAsync(yc, key, ct, nhanDoan), TimeSpan.FromSeconds(opt.GiayNghiKhiLoi), yc.Model);

    internal static JsonObject TaoBody(YeuCauModel yc, bool guiThinking = true)
    {
        var heThong = yc.NguCanh is null ? yc.HuongDan : yc.HuongDan + "\n\n" + yc.NguCanh;
        var contents = new JsonArray();
        foreach (var m in yc.TinNhan)
            contents.Add(new JsonObject
            {
                ["role"] = m.LaHocSinh ? "user" : "model",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = m.NoiDung }),
            });

        var gen = new JsonObject { ["maxOutputTokens"] = yc.MaxTokens };
        if (guiThinking && yc.Effort is { } effort)
            gen["thinkingConfig"] = new JsonObject { ["thinkingLevel"] = effort };
        if (yc.TraVeJson is { } truong)
        {
            var props = new JsonObject();
            foreach (var t in truong) props[t.Ten] = new JsonObject { ["type"] = t.Kieu.ToUpperInvariant() };
            gen["responseMimeType"] = "application/json";
            gen["responseSchema"] = new JsonObject
            {
                ["type"] = "OBJECT",
                ["properties"] = props,
                ["required"] = new JsonArray(truong.Select(t => (JsonNode)t.Ten).ToArray()),
            };
        }

        return new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = heThong }) },
            ["contents"] = contents,
            ["generationConfig"] = gen,
        };
    }

    async Task<KetQuaModel> GoiVoiKeyAsync(YeuCauModel yc, string key, CancellationToken ct, Action<string>? nhanDoan = null)
    {
        var guiThinking = yc.Effort is not null && !_khongNhanThinking.ContainsKey(yc.Model);
        var url = nhanDoan is null
            ? $"{BaseUrl}/models/{yc.Model}:generateContent"
            : $"{BaseUrl}/models/{yc.Model}:streamGenerateContent?alt=sse";
        using var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(TaoBody(yc, guiThinking).ToJsonString(), Encoding.UTF8, "application/json"),
        };
        req.Headers.Add("x-goog-api-key", key);

        HttpResponseMessage res;
        try { res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (HttpRequestException e) { throw new ModelException("Không kết nối được Gemini.", false, e, tamThoi: true); }
        catch (TaskCanceledException e) when (!ct.IsCancellationRequested)
        {
            throw new ModelException($"{yc.Model} không trả lời kịp (hết giờ chờ), có thể đang quá tải.", false, e, tamThoi: true, thuLaiDuoc: false);
        }

        using (res)
        {
            if (!res.IsSuccessStatusCode || nhanDoan is null)
            {
                var text = await res.Content.ReadAsStringAsync(ct);
                if (res.StatusCode == HttpStatusCode.BadRequest && guiThinking && text.Contains("thinking", StringComparison.OrdinalIgnoreCase))
                {
                    _khongNhanThinking[yc.Model] = true;
                    return await GoiVoiKeyAsync(yc, key, ct, nhanDoan);
                }
                if (!res.IsSuccessStatusCode) throw LoiTuHttp("Gemini", res.StatusCode, text);
                return DocKetQua(text);
            }
            try { return await DocStreamAsync(res, nhanDoan, ct); }
            catch (Exception e) when (e is HttpRequestException or IOException)
            {
                throw new ModelException("Gemini: mất kết nối giữa chừng.", false, e, tamThoi: true);
            }
            catch (TaskCanceledException e) when (!ct.IsCancellationRequested)
            {
                throw new ModelException($"{yc.Model} không trả lời kịp (hết giờ chờ), có thể đang quá tải.", false, e, tamThoi: true, thuLaiDuoc: false);
            }
        }
    }

    /// <summary>Đọc luồng SSE của streamGenerateContent: mỗi dòng "data: {...}" là một phần câu trả lời.</summary>
    static async Task<KetQuaModel> DocStreamAsync(HttpResponseMessage res, Action<string> nhanDoan, CancellationToken ct)
    {
        using var doc = new StreamReader(await res.Content.ReadAsStreamAsync(ct), Encoding.UTF8);
        var sb = new StringBuilder();
        string? lyDo = null;
        JsonNode? u = null;
        bool biChan = false;
        while (await doc.ReadLineAsync(ct) is { } dong)
        {
            if (!dong.StartsWith("data:", StringComparison.Ordinal)) continue;
            var root = JsonNode.Parse(dong.AsSpan(5).Trim().ToString());
            if (root is null) continue;
            if (root["promptFeedback"]?["blockReason"] is not null) biChan = true;
            var cand = root["candidates"]?[0];
            lyDo = cand?["finishReason"]?.GetValue<string>() ?? lyDo;
            foreach (var p in cand?["content"]?["parts"]?.AsArray() ?? [])
            {
                if (p?["thought"]?.GetValue<bool>() == true) continue;
                if (p?["text"]?.GetValue<string>() is { Length: > 0 } t) { sb.Append(t); nhanDoan(t); }
            }
            u = root["usageMetadata"] ?? u; // số token cộng dồn, phần cuối là đủ
        }
        if (biChan) return new KetQuaModel("", 0, 0, 0, BiTuChoi: true);
        int Doc(string k) => u?[k]?.GetValue<int>() ?? 0;
        return new KetQuaModel(
            sb.ToString().Trim(),
            TokenVao: Doc("promptTokenCount"),
            TokenRa: Doc("candidatesTokenCount") + Doc("thoughtsTokenCount"),
            TokenDocCache: Doc("cachedContentTokenCount"),
            BiTuChoi: lyDo is "SAFETY" or "PROHIBITED_CONTENT" or "BLOCKLIST");
    }

    internal static KetQuaModel DocKetQua(string json)
    {
        var root = JsonNode.Parse(json)!;
        if (root["promptFeedback"]?["blockReason"] is not null)
            return new KetQuaModel("", 0, 0, 0, BiTuChoi: true);

        var cand = root["candidates"]?[0];
        var lyDo = cand?["finishReason"]?.GetValue<string>();
        var sb = new StringBuilder();
        foreach (var p in cand?["content"]?["parts"]?.AsArray() ?? [])
        {
            if (p?["thought"]?.GetValue<bool>() == true) continue; // bỏ phần suy nghĩ nội bộ
            sb.Append(p?["text"]?.GetValue<string>());
        }

        var u = root["usageMetadata"];
        int Doc(string k) => u?[k]?.GetValue<int>() ?? 0;
        return new KetQuaModel(
            sb.ToString().Trim(),
            TokenVao: Doc("promptTokenCount"),
            TokenRa: Doc("candidatesTokenCount") + Doc("thoughtsTokenCount"),
            TokenDocCache: Doc("cachedContentTokenCount"),
            BiTuChoi: lyDo is "SAFETY" or "PROHIBITED_CONTENT" or "BLOCKLIST");
    }

    internal static ModelException LoiTuHttp(string hang, HttpStatusCode code, string body)
    {
        var ngan = body.Length > 300 ? body[..300] : body;
        return code switch
        {
            HttpStatusCode.TooManyRequests => new ModelException($"{hang}: vượt giới hạn tần suất (429).", true, gioiHan: true),
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                new ModelException($"{hang}: API key không hợp lệ hoặc không có quyền ({(int)code}).", true),
            HttpStatusCode.NotFound => new ModelException($"{hang}: không tìm thấy model (404). Kiểm tra tên model trong appsettings. {ngan}", false),
            >= HttpStatusCode.InternalServerError => new ModelException(
                code == HttpStatusCode.ServiceUnavailable ? $"{hang}: model đang quá tải (503), thử lại sau." : $"{hang}: lỗi máy chủ ({(int)code}).",
                doiKeyDuoc: false, tamThoi: true),
            _ => new ModelException($"{hang}: yêu cầu bị từ chối ({(int)code}): {ngan}", false),
        };
    }
}
