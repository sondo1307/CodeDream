using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
    /// <summary>
    /// Hiện lối vào "Robo phiêu lưu" (bản thử, PhieuLuu/) trên trang chủ. Máy chủ build từ trước khi có trang này không gửi
    /// cờ nên link tự ẩn: web thương hiệu khác chạy chung wwwroot mà chưa khởi động lại thì không lộ link hỏng.
    /// </summary>
    public bool CoPhieuLuu { get; set; } = true;
    /// <summary>
    /// Học viên có thấy, chơi được Robo phiêu lưu không. Mặc định không: chỉ thầy cô, quản trị (game còn đang thử). Bật
    /// (ThuongHieu:PhieuLuuChoHocVien = true) thì học viên thấy màn game xen giữa bài và chơi theo khoá như thiết kế.
    /// </summary>
    public bool PhieuLuuChoHocVien { get; set; }

    public bool LaMacDinh => Ten == TenMacDinh;
}

/// <summary>Điền tên thương hiệu vào chữ giữ chỗ trong các trang HTML (mọi web đều qua đây, kể cả CodeDream).</summary>
public sealed class TrangTheoThuongHieu(IFileProvider web, ThuongHieuOptions th)
{
    // Khoá = file thật trên đĩa (không phải đường dẫn gõ vào): /BAI.html và /bai.html dùng chung một bản, bộ nhớ không phình theo cách viết hoa.
    readonly Dictionary<string, (string Noi, DateTimeOffset Sua, string PhienBan)> _nho = new(StringComparer.OrdinalIgnoreCase);
    readonly Lock _khoa = new();

    /// <summary>Đường dẫn trang ("/", "/thay-co/", "/bai.html") → nội dung đã đổi tên; null nếu không phải trang HTML có sẵn.</summary>
    public string? Lay(string duong)
    {
        if (duong.EndsWith('/')) duong += "index.html";
        if (!duong.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || duong.Contains("..")) return null;
        var f = web.GetFileInfo(duong);
        if (!f.Exists || f.IsDirectory) return null;
        var khoa = f.PhysicalPath ?? duong;
        var pb = PhienBan();
        lock (_khoa)
            if (_nho.TryGetValue(khoa, out var c) && c.Sua == f.LastModified && c.PhienBan == pb) return c.Noi;
        using var r = new StreamReader(f.CreateReadStream());
        var noi = GanPhienBan(DoiTen(r.ReadToEnd(), th), duong, pb);
        lock (_khoa) _nho[khoa] = (noi, f.LastModified, pb);
        return noi;
    }

    // ------------------------------------------------------------ file js/css có phiên bản
    // Trang HTML luôn hỏi lại máy chủ (để chặn đăng nhập), còn js/css được gọi qua /v/<phiên bản>/... và trình duyệt giữ
    // một năm. Sửa bất kỳ file js/css nào thì phiên bản đổi, trang trỏ sang đường dẫn mới nên lấy bản mới ngay.
    // Import tương đối trong file js ("./app.js", "../app.js") tự nằm trong cùng /v/<phiên bản>/, nên mỗi file chỉ nạp một lần.
    // Qua Funnel/Cloudflare mỗi lần hỏi lại tốn vài trăm ms, giữ file trong trình duyệt giúp trang mở nhanh hơn nhiều.

    public const string TienToPhienBan = "/v/";

    /// <summary>Phiên bản chung của mọi file js/css: đổi khi có file thêm, bớt hoặc sửa.</summary>
    public string PhienBan()
    {
        var sb = new StringBuilder();
        void Duyet(string thuMuc)
        {
            foreach (var f in web.GetDirectoryContents(thuMuc).OrderBy(f => f.Name, StringComparer.Ordinal))
            {
                if (f.IsDirectory) Duyet(thuMuc + f.Name + "/");
                else if (LaJsCss(f.Name)) sb.Append(thuMuc).Append(f.Name).Append('|').Append(f.Length).Append('|').Append(f.LastModified.UtcTicks).Append('\n');
            }
        }
        Duyet("/");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())))[..12];
    }

    static bool LaJsCss(string ten) =>
        ten.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || ten.EndsWith(".css", StringComparison.OrdinalIgnoreCase);

    /// <summary>"/v/abc123/thay-co/thay-co.js" → (abc123, "/thay-co/thay-co.js"); không phải js/css có phiên bản thì null.</summary>
    public static (string PhienBan, string Duong)? TachPhienBan(string duong)
    {
        if (!duong.StartsWith(TienToPhienBan, StringComparison.Ordinal)) return null;
        var i = duong.IndexOf('/', TienToPhienBan.Length);
        if (i <= TienToPhienBan.Length || !LaJsCss(duong) || duong.Contains("..")) return null;
        return (duong[TienToPhienBan.Length..i], duong[i..]);
    }

    // href="app.css", src="thay-co.js", href="../app.css" (không đụng "/...", "https://...", "#...").
    static readonly Regex ThuocTinh = new(@"\b(href|src)=""(?![a-zA-Z][a-zA-Z0-9+.-]*:|/|#)([^""?#]+\.(?:js|css))""", RegexOptions.Compiled);
    // import ... from "./app.js", import "./x.js" trong <script type="module"> của trang.
    static readonly Regex Import = new(@"\b(from|import)(\s*)([""'])(\.{1,2}/[^""']+\.js)\3", RegexOptions.Compiled);

    /// <summary>Đổi đường dẫn js/css tương đối trong trang <paramref name="duongTrang"/> sang /v/<phiên bản>/....</summary>
    public static string GanPhienBan(string html, string duongTrang, string phienBan)
    {
        var goc = new Uri("http://may" + duongTrang[..(duongTrang.LastIndexOf('/') + 1)]);
        string Doi(string tuongDoi) => TienToPhienBan + phienBan + new Uri(goc, tuongDoi).AbsolutePath;
        html = ThuocTinh.Replace(html, m => $"{m.Groups[1].Value}=\"{Doi(m.Groups[2].Value)}\"");
        return Import.Replace(html, m => m.Groups[1].Value + m.Groups[2].Value + m.Groups[3].Value + Doi(m.Groups[4].Value) + m.Groups[3].Value);
    }

    public static string DoiTen(string html, ThuongHieuOptions th)
    {
        var cauHinh = JsonSerializer.Serialize(new { ten = th.Ten, coPhieuLuu = th.CoPhieuLuu, phieuLuuChoHocVien = th.PhieuLuuChoHocVien });
        html = html.Replace(ThuongHieuOptions.Moc, System.Net.WebUtility.HtmlEncode(th.Ten));
        var i = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        var chen = $"<script>window.THUONG_HIEU = {cauHinh};</script>\n";
        return i < 0 ? chen + html : html.Insert(i, chen);
    }
}
