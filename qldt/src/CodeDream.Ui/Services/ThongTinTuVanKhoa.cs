using CodeDream.Shared.Models;

namespace CodeDream.Ui.Services;

/// <summary>Giá trị form của nhóm trường tư vấn tuyển sinh trên khoá học (giữ dạng chuỗi để ô trống = null).</summary>
public sealed class ThongTinTuVanKhoa
{
    public string TuoiMin { get; set; } = "";
    public string TuoiMax { get; set; } = "";
    public string KhoaTienQuyetId { get; set; } = "";
    public string DiemTestToiThieu { get; set; } = "";

    public static ThongTinTuVanKhoa Tu(KhoaHoc k) => new()
    {
        TuoiMin = k.TuoiMin?.ToString() ?? "",
        TuoiMax = k.TuoiMax?.ToString() ?? "",
        KhoaTienQuyetId = k.KhoaTienQuyetId?.ToString() ?? "",
        DiemTestToiThieu = k.DiemTestToiThieu?.ToString() ?? "",
    };

    /// <summary>Ô trống = null. Gọi Loi() trước để chắc ô có chữ đều là số nguyên.</summary>
    public static int? So(string s) => int.TryParse(s.Trim(), out var v) ? v : null;

    /// <summary>Báo lỗi nếu có ô nhập chữ nhưng không phải số nguyên (vd "6.5", "1e1"); null = hợp lệ.</summary>
    public string? Loi()
    {
        foreach (var (ten, gt) in new[]
        {
            ("Tuổi từ", TuoiMin), ("Tuổi đến", TuoiMax), ("Điểm test tối thiểu", DiemTestToiThieu),
        })
        {
            if (!string.IsNullOrWhiteSpace(gt) && !int.TryParse(gt.Trim(), out _))
                return $"{ten} phải là số nguyên (đang nhập \"{gt.Trim()}\"), hoặc để trống nếu không giới hạn";
        }
        return null;
    }

    public static string? Id(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
}
