using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>Tạo bài tập/dự án/nhận xét/sản phẩm (FR-DG-02/03/04).</summary>
public class TaoDanhGiaInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string? HocVienId { get; set; }
    [Required(AllowEmptyStrings = false), Uuid]
    public string? LopHocId { get; set; }
    [Uuid]
    public string? BuoiHocId { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string? Loai { get; set; }
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public decimal? Diem { get; set; }
    public string? Link { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? HanNop { get; set; }
}

/// <summary>Cập nhật (chấm điểm, đánh dấu đã nộp...).</summary>
public class CapNhatDanhGiaInput
{
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public decimal? Diem { get; set; }
    public string? Link { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? HanNop { get; set; }
    public bool? DaNop { get; set; }
}

/// <summary>Gửi báo cáo tiến độ cho phụ huynh (FR-DG-05).</summary>
public class BaoCaoTienDoInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string? HocVienId { get; set; }
    [Uuid]
    public string? LopHocId { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string? TieuDe { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string? NoiDung { get; set; }
}

public class KetQuaGuiBaoCao
{
    public int SoNguoiNhan { get; set; }
}
