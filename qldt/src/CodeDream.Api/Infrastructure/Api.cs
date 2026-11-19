using CodeDream.Shared.Dtos;

namespace CodeDream.Api.Infrastructure;

/// <summary>Lỗi nghiệp vụ mang sẵn HTTP status; middleware đổi thành { success: false, message }.</summary>
public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;

    public static ApiException BadRequest(string m) => new(StatusCodes.Status400BadRequest, m);
    public static ApiException Unauthorized(string m) => new(StatusCodes.Status401Unauthorized, m);
    public static ApiException Forbidden(string m) => new(StatusCodes.Status403Forbidden, m);
    public static ApiException NotFound(string m) => new(StatusCodes.Status404NotFound, m);
    public static ApiException Conflict(string m) => new(StatusCodes.Status409Conflict, m);
    public static ApiException ServerError(string m) => new(StatusCodes.Status500InternalServerError, m);
}

/// <summary>Chuẩn hóa response API: { success, message, data, phan_trang }.</summary>
public static class Api
{
    public static IResult Ok(object? data) => Results.Json(new { success = true, data });

    public static IResult OkMsg(string message, object? data = null) => Results.Json(new { success = true, message, data });

    public static IResult Created(object? data) => Results.Json(new { success = true, data }, statusCode: StatusCodes.Status201Created);

    public static IResult Page(object? data, long tong, PhanTrang p) => Results.Json(new
    {
        success = true,
        data,
        phan_trang = new PhanTrangInfo { Tong = tong, Trang = p.Trang, KichThuoc = p.KichThuoc },
    });

    /// <summary>Đổi ApiException và lỗi không lường trước thành JSON chuẩn.</summary>
    public static async Task ErrorMiddleware(HttpContext c, RequestDelegate next)
    {
        try
        {
            await next(c);
        }
        catch (ApiException e)
        {
            await GhiLoi(c, e.Status, e.Message);
        }
        catch (Exception e) when (!c.Response.HasStarted)
        {
            c.RequestServices.GetRequiredService<ILogger<AppConfig>>().LogError(e, "Lỗi xử lý {Path}", c.Request.Path);
            await GhiLoi(c, StatusCodes.Status500InternalServerError, "Lỗi máy chủ");
        }
    }

    private static Task GhiLoi(HttpContext c, int status, string message)
    {
        c.Response.StatusCode = status;
        return c.Response.WriteAsJsonAsync(new { success = false, message });
    }
}

/// <summary>Tham số phân trang đã chuẩn hóa: mặc định trang 1, 20 dòng, tối đa 200.</summary>
public readonly record struct PhanTrang(int Trang, int KichThuoc)
{
    public int Offset => (Trang - 1) * KichThuoc;

    public static PhanTrang From(HttpContext c)
    {
        var trang = int.TryParse(c.Request.Query["trang"], out var t) && t >= 1 ? t : 1;
        var kt = int.TryParse(c.Request.Query["kich_thuoc"], out var k) && k is >= 1 and <= 200 ? k : 20;
        return new PhanTrang(trang, kt);
    }
}

public static class HttpContextExtensions
{
    /// <summary>Đọc body JSON; sai định dạng hoặc rỗng → 400 "Dữ liệu không hợp lệ" như handler cũ.</summary>
    public static async Task<T> Body<T>(this HttpContext c) where T : class, new()
    {
        try
        {
            if (c.Request.ContentLength == 0) throw ApiException.BadRequest("Dữ liệu không hợp lệ");
            var v = await c.Request.ReadFromJsonAsync<T>(CodeDream.Shared.Json.Options);
            return v ?? throw ApiException.BadRequest("Dữ liệu không hợp lệ");
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or InvalidOperationException or NotSupportedException)
        {
            throw ApiException.BadRequest("Dữ liệu không hợp lệ");
        }
    }

    /// <summary>Đọc body và kiểm tra DataAnnotations; lỗi → 400 với thông báo tiếng Việt.</summary>
    public static async Task<T> BodyHopLe<T>(this HttpContext c) where T : class, new()
    {
        var v = await c.Body<T>();
        Validation.Check(v);
        return v;
    }

    /// <summary>Tham số route dạng UUID; sai → 400 "ID không hợp lệ".</summary>
    public static Guid RouteId(this HttpContext c, string name = "id") =>
        Guid.TryParse(c.Request.RouteValues[name]?.ToString(), out var id) ? id : throw ApiException.BadRequest("ID không hợp lệ");

    public static string Q(this HttpContext c, string name) => c.Request.Query[name].ToString();
}
