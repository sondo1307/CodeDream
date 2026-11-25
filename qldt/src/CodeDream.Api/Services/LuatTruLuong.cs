using System.Globalization;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Services;

/// <summary>
/// Luật trừ lương (qldt/docs/tru-luong-gv.md §1, §5, §6). Hàm thuần: không đụng DB, để thử nhanh.
/// </summary>
public static class LuatTruLuong
{
    public const int SoMucToiDa = 20;
    public const int PhutToiDa = 1440;
    public const decimal TienToiDa = 100_000_000m;

    /// <summary>Phút muộn N = max(0, ⌊(giờ vào − giờ bắt đầu) / 1 phút⌋). Muộn khi N ≥ 1.</summary>
    public static int PhutMuon(DateTimeOffset gioVao, DateTimeOffset batDau) =>
        Math.Max(0, (int)Math.Floor((gioVao - batDau).TotalMinutes));

    /// <summary>
    /// Lần đầu vào lớp từ giờ kết thúc buổi E = S + thời lượng trở đi: không tính là "vào muộn" (không sinh khoản trừ), như chưa vào lớp —
    /// để vào lớp sau giờ học (chào, kiểm tra phòng) không bị trừ nặng hơn không vào.
    /// </summary>
    public static bool VaoSauKetThuc(DateTimeOffset gioVao, BuoiHoc buoi) => gioVao >= buoi.NgayGio.AddMinutes(buoi.ThoiLuong ?? 90);

    /// <summary>
    /// Kiểm và chuẩn hoá các mức: sắp theo TuPhut, làm tròn tiền tới đồng. Sai → <see cref="ApiException"/> 400.
    /// Khoảng hở giữa các mức được phép (phút rơi vào khoảng hở không bị trừ).
    /// </summary>
    public static List<MucTruLuong> KiemMuc(bool bat, List<MucTruLuong>? muc)
    {
        var ds = (muc ?? []).Select(m => new MucTruLuong { TuPhut = m.TuPhut, DenPhut = m.DenPhut, SoTien = m.SoTien }).ToList();
        if (ds.Count > SoMucToiDa) throw ApiException.BadRequest($"Tối đa {SoMucToiDa} mức trừ");
        if (bat && ds.Count == 0) throw ApiException.BadRequest("Bật lỗi này cần ít nhất một mức trừ");
        ds = ds.OrderBy(m => m.TuPhut).ThenBy(m => m.DenPhut ?? int.MaxValue).ToList();
        for (var i = 0; i < ds.Count; i++)
        {
            var m = ds[i];
            var so = i + 1;
            if (m.TuPhut < 1) throw ApiException.BadRequest($"Mức {so}: \"Từ\" phải từ 1 phút");
            if (m.TuPhut > PhutToiDa) throw ApiException.BadRequest($"Mức {so}: \"Từ\" tối đa {PhutToiDa} phút");
            if (m.DenPhut is { } den)
            {
                if (den < m.TuPhut) throw ApiException.BadRequest($"Mức {so}: \"Đến\" phải lớn hơn hoặc bằng \"Từ\"");
                if (den > PhutToiDa) throw ApiException.BadRequest($"Mức {so}: \"Đến\" tối đa {PhutToiDa} phút");
            }
            else if (i < ds.Count - 1)
            {
                throw ApiException.BadRequest("Chỉ mức cuối được để trống \"Đến\" (trở lên)");
            }
            if (m.SoTien < 0 || m.SoTien > TienToiDa) throw ApiException.BadRequest($"Mức {so}: số tiền không hợp lệ");
            m.SoTien = decimal.Round(m.SoTien, 0, MidpointRounding.AwayFromZero);
            if (i > 0 && m.TuPhut <= ds[i - 1].DenPhut) throw ApiException.BadRequest($"Mức {so} chồng với mức {so - 1}");
        }
        return ds;
    }

    /// <summary>Mức đầu tiên có TuPhut ≤ phut ≤ (DenPhut ?? ∞); không có → null.</summary>
    public static MucTruLuong? TimMuc(IEnumerable<MucTruLuong>? muc, int phut) =>
        (muc ?? []).OrderBy(m => m.TuPhut).FirstOrDefault(m => m.TuPhut <= phut && phut <= (m.DenPhut ?? int.MaxValue));

    private static readonly string[] Thu = ["CN", "T2", "T3", "T4", "T5", "T6", "T7"];

    /// <summary>"Vào lớp muộn 12 phút (Python tối T3, CN 22/11 19:30)" — giờ VN của giờ bắt đầu buổi.</summary>
    public static string LyDoVaoMuon(int phut, string tenLop, DateTimeOffset batDau)
    {
        var s = batDau.ToOffset(Vn.Offset);
        return $"Vào lớp muộn {phut} phút ({tenLop}, {Thu[(int)s.DayOfWeek]} {s.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture)})";
    }

    /// <summary>Câu đọc lại các mức: "Muộn 1–5 phút: trừ 20.000đ · 6–15 phút: 50.000đ · từ 16 phút: 100.000đ".</summary>
    public static string DocMuc(IEnumerable<MucTruLuong> muc)
    {
        var parts = muc.OrderBy(m => m.TuPhut).Select(m =>
            (m.DenPhut is { } d ? (d == m.TuPhut ? $"{d} phút" : $"{m.TuPhut}–{d} phút") : $"từ {m.TuPhut} phút")
            + $": {GoCompat.FormatTien((double)m.SoTien)}đ").ToList();
        return parts.Count == 0 ? "" : "Muộn " + string.Join(" · ", parts);
    }
}
