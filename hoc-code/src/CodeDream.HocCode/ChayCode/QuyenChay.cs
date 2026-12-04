namespace CodeDream.HocCode.ChayCode;

public static class QuyenChay
{
    /// <summary>
    /// Chạy/nộp code: có hộp cách ly thì mọi người đã đăng nhập đều dùng được (code chạy trong hộp, không đụng máy chủ);
    /// không có hộp thì chỉ cho chính máy chủ (code chạy thẳng trên máy).
    /// SQL luôn chạy trong MySQL với tài khoản tạm chỉ thấy một CSDL, nên ai đã vào web cũng chạy được.
    /// </summary>
    public static bool Duoc(HttpContext ctx, BoChayCode b, string ngonNgu = "") =>
        ngonNgu == "sql" || b.CoCachLy || (ctx.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip));
}
