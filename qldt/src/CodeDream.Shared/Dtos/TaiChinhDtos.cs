using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>validate:"required" trên số: Go coi 0 là thiếu (báo "là bắt buộc").</summary>
public class BatBuocSoAttribute : RequiredAttribute
{
    public override bool IsValid(object? value) => value is decimal d ? d != 0 : base.IsValid(value);
}

/// <summary>Ghi nhận một lần thu học phí (FR-TC-03).</summary>
public class GhiNhanThanhToanInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string? GhiDanhId { get; set; }
    [BatBuocSo, Range(0d, double.MaxValue)]
    public decimal SoTien { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string? PhuongThuc { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? Ngay { get; set; }
    public string? MaGiaoDich { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Hoàn/bảo lưu học phí (FR-TC-05).</summary>
public class HoanPhiInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string? GhiDanhId { get; set; }
    [BatBuocSo, Range(0d, double.MaxValue)]
    public decimal SoTien { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Tình trạng công nợ của một ghi danh. Tiền là double để JSON giống float64 của Go.</summary>
public class CongNo
{
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public string HocVien { get; set; } = "";
    public string LopHoc { get; set; } = "";
    public double HocPhi { get; set; }
    public double DaThanhToan { get; set; }
    public double DaHoan { get; set; }

    /// <summary>Tiền bảo lưu chuyển vào − chuyển ra của ghi danh (không phải tiền thu mới); 0 nếu không có.</summary>
    public double DaChuyenBaoLuu { get; set; }
    public double ConNo { get; set; }
}

public class KetQuaNhacPhi
{
    public int SoPhNhan { get; set; }
}
