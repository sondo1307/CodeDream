using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>Một dòng điểm danh; Go không "dive" nên các trường không được validate ở tầng DTO.</summary>
public class DiemDanhItem
{
    public string? HocVienId { get; set; }
    public string? TrangThai { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Điểm danh cả buổi (FR-DD-01).</summary>
public class DiemDanhBuoiInput
{
    [Required, Min(1)]
    public List<DiemDanhItem>? Items { get; set; }
    /// <summary>Nội dung đã dạy (FR-DD-02).</summary>
    public string? NoiDung { get; set; }
}

/// <summary>Thống kê chuyên cần (FR-DD-04).</summary>
public class ThongKeChuyenCan
{
    public int TongBuoi { get; set; }
    public int CoMat { get; set; }
    public int Vang { get; set; }
    public int Tre { get; set; }
    public int CoPhep { get; set; }
    /// <summary>% (co_mat+tre)/tong.</summary>
    [JsonPropertyName("ty_le_chuyen_can")]
    public double TyLe { get; set; }
}
