using System.Text.Json;
using Microsoft.Extensions.FileProviders;

namespace CodeDream.HocCode.Services;

/// <summary>
/// Cấu hình thương hiệu của nhánh deepcode (web học code DeepCode, cổng 4100),
/// chạy bằng <c>--environment DeepCode</c> + <c>appsettings.DeepCode.json</c>. Mặc định = web CodeDream (appsettings.json).
/// Code dùng chung không ghi tên thương hiệu nào: trang HTML và hướng dẫn của Robo dùng chữ giữ chỗ <see cref="Moc"/>,
/// máy chủ điền <see cref="Ten"/> lúc trả trang. Mỗi nhánh chỉ khác nhau ở file cấu hình → merge không còn conflict vì tên.
/// Web DeepCode nối với QLĐT riêng của DeepCode (cổng 4080), có kho bài, dữ liệu nộp bài, cookie và khoá tích hợp riêng.
/// </summary>
public sealed class ThuongHieuOptions
{
    public const string TenMacDinh = "CodeDream";
    /// <summary>Chữ giữ chỗ tên thương hiệu trong trang HTML và hướng dẫn của Robo.</summary>
    public const string Moc = "{{THUONG_HIEU}}";

    /// <summary>Tên hiện trên giao diện, trong thông báo chặn mạng và trong hướng dẫn của Robo.</summary>
    public string Ten { get; set; } = TenMacDinh;
    /// <summary>Thư mục kho bài (tương đối với thư mục gốc của web).</summary>
    public string ThuMucData { get; set; } = "Data";
    /// <summary>Thư mục dữ liệu phát sinh: bài nộp, phiên Robo, hỏi đáp.</summary>
    public string ThuMucDuLieu { get; set; } = "du-lieu";
    /// <summary>File API key (AI, khoá tích hợp QLĐT/tuyển sinh), không commit. Web thương hiệu khác dùng file riêng → khoá tích hợp riêng.</summary>
    public string FileApiKeys { get; set; } = "api-keys.json";
    /// <summary>Thư mục giao diện; để trống = wwwroot.</summary>
    public string? ThuMucGiaoDien { get; set; }
    /// <summary>Trình duyệt dùng chung cookie giữa các cổng cùng máy: mỗi web cần tên riêng để đăng nhập không đè nhau.</summary>
    public string CookieDangNhap { get; set; } = "hoc_code_dang_nhap";
    public string CookieAnDanh { get; set; } = "hv";
    /// <summary>
    /// Bỏ qua "Quyền học code" của QLĐT: ma trận khoá học × chương bên QLĐT chỉ biết chương của web CodeDream,
    /// nên web thương hiệu khác cho học sinh học mọi chương của mình.
    /// </summary>
    public bool BoQuaMucHocCode { get; set; }
    /// <summary>Hiện lối vào "Sân chơi SQL" trên trang chủ.</summary>
    public bool CoSql { get; set; } = true;

    public bool LaMacDinh => Ten == TenMacDinh;
}

/// <summary>Điền tên thương hiệu vào chữ giữ chỗ trong các trang HTML (mọi web đều qua đây, kể cả CodeDream).</summary>
public sealed class TrangTheoThuongHieu(IFileProvider web, ThuongHieuOptions th)
{
    // Khoá = file thật trên đĩa (không phải đường dẫn gõ vào): /BAI.html và /bai.html dùng chung một bản, bộ nhớ không phình theo cách viết hoa.
    readonly Dictionary<string, (string Noi, DateTimeOffset Sua)> _nho = new(StringComparer.OrdinalIgnoreCase);
    readonly Lock _khoa = new();

    /// <summary>Đường dẫn trang ("/", "/thay-co/", "/bai.html") → nội dung đã đổi tên; null nếu không phải trang HTML có sẵn.</summary>
    public string? Lay(string duong)
    {
        if (duong.EndsWith('/')) duong += "index.html";
        if (!duong.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || duong.Contains("..")) return null;
        var f = web.GetFileInfo(duong);
        if (!f.Exists || f.IsDirectory) return null;
        var khoa = f.PhysicalPath ?? duong;
        lock (_khoa)
            if (_nho.TryGetValue(khoa, out var c) && c.Sua == f.LastModified) return c.Noi;
        using var r = new StreamReader(f.CreateReadStream());
        var noi = DoiTen(r.ReadToEnd(), th);
        lock (_khoa) _nho[khoa] = (noi, f.LastModified);
        return noi;
    }

    public static string DoiTen(string html, ThuongHieuOptions th)
    {
        var cauHinh = JsonSerializer.Serialize(new { ten = th.Ten, coSql = th.CoSql });
        html = html.Replace(ThuongHieuOptions.Moc, System.Net.WebUtility.HtmlEncode(th.Ten));
        var i = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        var chen = $"<script>window.THUONG_HIEU = {cauHinh};</script>\n";
        return i < 0 ? chen + html : html.Insert(i, chen);
    }
}
