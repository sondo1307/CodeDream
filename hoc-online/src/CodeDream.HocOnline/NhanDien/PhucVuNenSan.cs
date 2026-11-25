using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace CodeDream.HocOnline.NhanDien;

/// <summary>
/// (v6, mục 42) Phục vụ bản nén sẵn cho <c>GET/HEAD /lib/**</c> (thư viện / mô hình AI chạy trên trình duyệt học sinh): script tải
/// (<c>nhan-dien-web/tai-mo-hinh.mjs</c>) ghi sẵn <c>X.br</c> (brotli) và <c>X.gz</c> (gzip) cạnh mọi <c>.wasm</c>, <c>.mjs</c>, <c>.js</c>.
/// Trình duyệt nhận <c>br</c> và có <c>X.br</c> → trả <c>X.br</c> với <c>Content-Encoding: br</c>, <c>Content-Type</c> của <c>X</c>; không thì
/// <c>gzip</c> + <c>X.gz</c>; không thì <c>X</c>. Luôn kèm <c>Vary: Accept-Encoding</c>. Không nén lúc chạy (máy chủ không tốn CPU).
/// Gọi thẳng <c>/lib/…/X.br</c> hay <c>.gz</c> → 404 (chỉ dùng qua thương lượng).
/// </summary>
public static class PhucVuNenSan
{
    public static readonly string[] DuoiCoBanNen = [".wasm", ".mjs", ".js"];
    const string KhoaItem = "nen-san";

    /// <summary>Các mã hoá trình duyệt nhận (bỏ mục q=0), chữ thường.</summary>
    public static HashSet<string> ChapNhan(string? acceptEncoding)
    {
        var ds = new HashSet<string>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(acceptEncoding)) return ds;
        foreach (var muc in acceptEncoding.Split(','))
        {
            var phan = muc.Split(';');
            var ten = phan[0].Trim().ToLowerInvariant();
            if (ten.Length == 0) continue;
            var q = 1.0;
            foreach (var tham in phan.Skip(1))
            {
                var kv = tham.Split('=', 2);
                if (kv.Length == 2 && kv[0].Trim().Equals("q", StringComparison.OrdinalIgnoreCase)
                    && double.TryParse(kv[1].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var x))
                    q = x;
            }
            if (q > 0) ds.Add(ten);
        }
        return ds;
    }

    /// <summary>
    /// Chọn bản phục vụ cho <paramref name="duong"/> (đã biết là file nén được): (đường dẫn file, Content-Encoding hoặc null).
    /// <paramref name="co"/>: file có trong wwwroot không.
    /// </summary>
    public static (string Duong, string? MaHoa) Chon(string duong, string? acceptEncoding, Func<string, bool> co)
    {
        var nhan = ChapNhan(acceptEncoding);
        if (nhan.Contains("br") && co(duong + ".br")) return (duong + ".br", "br");
        if ((nhan.Contains("gzip") || nhan.Contains("x-gzip")) && co(duong + ".gz")) return (duong + ".gz", "gzip");
        return (duong, null);
    }

    static bool LaLib(PathString p) => p.StartsWithSegments("/lib", StringComparison.OrdinalIgnoreCase);

    /// <summary>Middleware đặt trước UseStaticFiles: đổi đường dẫn sang bản nén khi được.</summary>
    public static IApplicationBuilder UsePhucVuNenSan(this IApplicationBuilder app, IFileProvider web, IContentTypeProvider kieu) =>
        app.Use(async (ctx, next) =>
        {
            var yc = ctx.Request;
            if ((HttpMethods.IsGet(yc.Method) || HttpMethods.IsHead(yc.Method)) && LaLib(yc.Path) && yc.Path.Value is { } duong)
            {
                if (duong.EndsWith(".br", StringComparison.OrdinalIgnoreCase) || duong.EndsWith(".gz", StringComparison.OrdinalIgnoreCase))
                {
                    ctx.Response.StatusCode = 404;
                    return;
                }
                if (DuoiCoBanNen.Contains(Path.GetExtension(duong).ToLowerInvariant()))
                {
                    ctx.Response.Headers.Vary = "Accept-Encoding";
                    var (moi, maHoa) = Chon(duong, yc.Headers.AcceptEncoding, p => web.GetFileInfo(p) is { Exists: true, IsDirectory: false });
                    if (maHoa is not null && kieu.TryGetContentType(duong, out var loai))
                    {
                        ctx.Items[KhoaItem] = (maHoa, loai);
                        yc.Path = moi;
                    }
                }
            }
            await next();
        });

    /// <summary>Gọi trong StaticFileOptions.OnPrepareResponse: bản nén → Content-Encoding + Content-Type của file gốc.</summary>
    public static void SuaPhanHoi(HttpContext ctx)
    {
        // Worker giám sát AI (CSP của Worker lấy từ phản hồi file script của nó): chỉ được gọi mạng về máy chủ này. Chặn thống kê
        // MediaPipe 1.2.2 tự gửi tới odml.pa.googleapis.com — ngoài API hoc-online không gì được rời máy học sinh.
        if (LaWorkerAi(ctx.Request.Path)) ctx.Response.Headers.ContentSecurityPolicy = CspWorkerAi;
        SuaMaHoa(ctx);
    }

    /// <summary>CSP gửi kèm file script Worker giám sát AI.</summary>
    public const string CspWorkerAi = "connect-src 'self' blob: data:";

    static bool LaWorkerAi(PathString duong) =>
        duong.StartsWithSegments("/nhan-dien", out var con) && con.Value is { } s && s.StartsWith("/worker-", StringComparison.Ordinal);

    static void SuaMaHoa(HttpContext ctx)
    {
        if (ctx.Items.TryGetValue(KhoaItem, out var v) && v is (string maHoa, string loai))
        {
            ctx.Response.Headers.ContentEncoding = maHoa;
            ctx.Response.ContentType = loai;
            ctx.Response.Headers.Vary = "Accept-Encoding";
        }
    }

    /// <summary>Kiểu file cho static: thêm .br / .gz (bản nén sẵn, Content-Type được sửa lại ở <see cref="SuaPhanHoi"/>).</summary>
    public static void ThemKieu(FileExtensionContentTypeProvider kieu)
    {
        kieu.Mappings[".br"] = "application/octet-stream";
        kieu.Mappings[".gz"] = "application/octet-stream";
    }
}
