using System.Globalization;
using System.Text;
using CodeDream.Shared.Models;

namespace CodeDream.Ui.Services;

/// <summary>Tiện ích hiển thị khoá học & khung chương trình (thẻ khoá, trang lộ trình).</summary>
public static class KhungCt
{
    /// <summary>Theo tóm tắt API khoá học gửi kèm (khung chương trình đầy đủ đọc riêng).</summary>
    public static bool CoKhung(KhoaHoc k) => k.SoBuoiKhung is not null;

    /// <summary>Tổng giờ theo khung chương trình; null = chưa thiết kế.</summary>
    public static decimal? TongGio(KhoaHoc k) => k.TongGioKhung;

    public static decimal GioModule(ModuleKhung m) => m.Buoi.Sum(b => b.SoGio);

    /// <summary>Nền ảnh bìa theo màu khoá (mặc định tím chàm), phủ chuyển sắc tối để chữ trắng luôn đọc được.</summary>
    public static string NenBia(string? mau)
    {
        var m = mau is { Length: 7 } && mau[0] == '#' && mau[1..].All(Uri.IsHexDigit) ? mau : "#6366f1";
        return $"background: radial-gradient(circle at 85% 15%, rgba(255,255,255,.18), transparent 45%), linear-gradient(135deg, {m} 0%, #0f172a 115%);";
    }

    /// <summary>Chữ thường bỏ dấu để tìm kiếm không cần gõ dấu.</summary>
    public static string BoDau(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
    }

    /// <summary>Hiện link gọn: bỏ http(s):// và cắt bớt.</summary>
    public static string LinkGon(string url)
    {
        var s = url.Replace("https://", "").Replace("http://", "");
        return s.Length > 40 ? s[..40] + "…" : s;
    }
}
