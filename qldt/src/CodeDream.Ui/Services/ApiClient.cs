using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CodeDream.Shared;
using CodeDream.Shared.Dtos;

namespace CodeDream.Ui.Services;

/// <summary>Lỗi trả về từ API, kèm HTTP status.</summary>
public class ApiError(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

/// <summary>Nơi lưu token: web dùng localStorage, mobile dùng SecureStorage.</summary>
public interface ITokenStore
{
    ValueTask<string?> Get();
    ValueTask Set(string token);
    ValueTask Clear();
}

/// <summary>Client gọi API. Tự đính token JWT và chuẩn hóa lỗi.</summary>
public class ApiClient(HttpClient http, ITokenStore tokens)
{
    /// <summary>Gọi khi API trả 401 để giao diện quay về trang đăng nhập.</summary>
    public event Action? Unauthorized;

    /// <summary>Các lỗi có thể phát sinh khi gọi API, cần bắt để không làm sập giao diện.</summary>
    public static bool LaLoiGoi(Exception e) => e is ApiError or HttpRequestException or TaskCanceledException or JsonException;

    public Task<ApiResponse<T>> Get<T>(string path) => Send<T>(HttpMethod.Get, path, null);
    public Task<ApiResponse<T>> Post<T>(string path, object? body = null) => Send<T>(HttpMethod.Post, path, body);
    public Task<ApiResponse<T>> Put<T>(string path, object? body = null) => Send<T>(HttpMethod.Put, path, body);
    public Task<ApiResponse<T>> Del<T>(string path, object? body = null) => Send<T>(HttpMethod.Delete, path, body);

    public Task Post(string path, object? body = null) => Send<JsonElement>(HttpMethod.Post, path, body);
    public Task Put(string path, object? body = null) => Send<JsonElement>(HttpMethod.Put, path, body);
    public Task Del(string path, object? body = null) => Send<JsonElement>(HttpMethod.Delete, path, body);

    /// <summary>Gửi nội dung tự dựng (vd multipart tải file lên).</summary>
    public Task<ApiResponse<T>> PostNoiDung<T>(string path, HttpContent noiDung) => Send<T>(HttpMethod.Post, path, noiDung);

    /// <summary>Địa chỉ tuyệt đối của một đường dẫn API (dùng khi trình duyệt tự gọi: tải file lớn lên/xuống).</summary>
    public string DiaChi(string path) => new Uri(http.BaseAddress!, path.TrimStart('/')).ToString();

    /// <summary>Token đăng nhập hiện tại, để JS tự gửi request kèm header Authorization.</summary>
    public ValueTask<string?> Token() => tokens.Get();

    /// <summary>JS gọi API thất bại: báo như lỗi API thường (401 thì đăng xuất).</summary>
    public async Task BaoLoiTuJs(int status, string raw)
    {
        using var res = new HttpResponseMessage((System.Net.HttpStatusCode)status);
        await NemLoi(res, raw);
    }

    /// <summary>Tải nội dung nhị phân (vd file trong kho lưu trữ). Người gọi phải Dispose response.</summary>
    public async Task<HttpResponseMessage> GetFile(string path)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, path.TrimStart('/'));
        var token = await tokens.Get();
        if (!string.IsNullOrEmpty(token)) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead);
        if (res.IsSuccessStatusCode) return res;
        using (res) await NemLoi(res, await res.Content.ReadAsStringAsync());
        throw new InvalidOperationException(); // NemLoi luôn ném lỗi.
    }

    /// <summary>Dựng query string, bỏ qua tham số rỗng.</summary>
    public static string Qs(params (string Key, object? Value)[] ps)
    {
        var parts = ps.Where(p => p.Value is not null && p.Value.ToString() != "")
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!.ToString()!)}").ToList();
        return parts.Count > 0 ? "?" + string.Join("&", parts) : "";
    }

    private async Task<ApiResponse<T>> Send<T>(HttpMethod method, string path, object? body)
    {
        using var req = new HttpRequestMessage(method, path.TrimStart('/'));
        var token = await tokens.Get();
        if (!string.IsNullOrEmpty(token)) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is HttpContent noiDung) req.Content = noiDung;
        else if (body is not null) req.Content = JsonContent.Create(body, body.GetType(), options: Json.Options);

        using var res = await http.SendAsync(req);
        var raw = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode) await NemLoi(res, raw);
        return JsonSerializer.Deserialize<ApiResponse<T>>(raw, Json.Options) ?? new ApiResponse<T> { Success = true };
    }

    /// <summary>Đọc thông báo lỗi trong phản hồi rồi ném ApiError; 401 thì xóa token.</summary>
    private async Task NemLoi(HttpResponseMessage res, string raw)
    {
        string? message = null;
        try { message = JsonSerializer.Deserialize<ApiResponse<JsonElement>>(raw, Json.Options)?.Message; }
        catch (JsonException) { /* phản hồi không phải JSON */ }

        if ((int)res.StatusCode == 401)
        {
            await tokens.Clear();
            Unauthorized?.Invoke();
        }
        throw new ApiError((int)res.StatusCode, message ?? $"Lỗi {(int)res.StatusCode}");
    }
}

/// <summary>Lưu token trong localStorage của trình duyệt.</summary>
public class LocalStorageTokenStore(Microsoft.JSInterop.IJSRuntime js) : ITokenStore
{
    private const string Key = "cd_token";

    public async ValueTask<string?> Get()
    {
        try { return await Microsoft.JSInterop.JSRuntimeExtensions.InvokeAsync<string?>(js, "localStorage.getItem", Key); }
        catch (Microsoft.JSInterop.JSException) { return null; }
    }

    public async ValueTask Set(string token)
    {
        try { await Microsoft.JSInterop.JSRuntimeExtensions.InvokeVoidAsync(js, "localStorage.setItem", Key, token); }
        catch (Microsoft.JSInterop.JSException) { }
    }

    public async ValueTask Clear()
    {
        try { await Microsoft.JSInterop.JSRuntimeExtensions.InvokeVoidAsync(js, "localStorage.removeItem", Key); }
        catch (Microsoft.JSInterop.JSException) { }
    }
}
