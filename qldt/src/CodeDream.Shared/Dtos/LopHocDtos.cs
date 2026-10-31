using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Models;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

// --- Khóa học (FR-LH-01, FR-TC-01) ---

public class TaoKhoaHocInput
{
    [Required(AllowEmptyStrings = false)]
    public string Ten { get; set; } = "";
    public string? Mon { get; set; }
    public string? CapDo { get; set; }
    [Range(0, int.MaxValue)]
    public int SoBuoi { get; set; }
    [Range(0d, double.MaxValue)]
    public decimal HocPhi { get; set; }
    public string? MoTa { get; set; }
}

public class CapNhatKhoaHocInput
{
    public string? Ten { get; set; }
    public string? Mon { get; set; }
    public string? CapDo { get; set; }
    public int? SoBuoi { get; set; }
    public decimal? HocPhi { get; set; }
    public string? MoTa { get; set; }
    public bool? KichHoat { get; set; }
}

// --- Lớp học (FR-LH-01..05) ---

public class TaoLopHocInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string KhoaHocId { get; set; } = "";
    [Required(AllowEmptyStrings = false)]
    public string Ten { get; set; } = "";
    [Uuid]
    public string? GiaoVienId { get; set; }
    [Uuid]
    public string? QuanLyId { get; set; }
    /// <summary>offline | online.</summary>
    public string? HinhThuc { get; set; }
    public string? Phong { get; set; }
    public string? LinkHoc { get; set; }
    [Min(0)]
    public int SiSoToiDa { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayBatDau { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayKetThuc { get; set; }
    public List<KhungLich>? Lich { get; set; }
}

public class CapNhatLopHocInput
{
    public string? Ten { get; set; }
    public string? GiaoVienId { get; set; }
    public string? QuanLyId { get; set; }
    public string? HinhThuc { get; set; }
    public string? Phong { get; set; }
    public string? LinkHoc { get; set; }
    public int? SiSoToiDa { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayBatDau { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayKetThuc { get; set; }
    public string? TrangThai { get; set; }
    public List<KhungLich>? Lich { get; set; }
}

/// <summary>Sinh các buổi học theo lịch lặp (FR-LH-02).</summary>
public class SinhLichInput
{
    /// <summary>Xóa các buổi theo-kế-hoạch cũ trước khi sinh.</summary>
    public bool XoaBuoiCu { get; set; }
}

/// <summary>Đổi lịch / dạy bù / gán GV dạy thay một buổi (FR-LH-05).</summary>
public class DoiLichBuoiInput
{
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayGio { get; set; }
    public string? Phong { get; set; }
    public string? TrangThai { get; set; }
    public string? NoiDung { get; set; }
    /// <summary>"" = bỏ GV dạy thay.</summary>
    public string? GiaoVienThayId { get; set; }
}

/// <summary>Kết quả sinh lịch: số buổi tạo + các buổi bị bỏ do trùng.</summary>
public class KetQuaSinhLich
{
    public int SoBuoiTao { get; set; }
    public List<XungDotLich>? Trung { get; set; }
    public List<BuoiHoc>? Buois { get; set; }
}

public class XungDotLich
{
    public DateTimeOffset NgayGio { get; set; }
    /// <summary>"trùng phòng X" / "trùng giáo viên".</summary>
    public string LyDo { get; set; } = "";
    public string LopTrung { get; set; } = "";
}

// --- Ghi danh (FR-LH-03) ---

public class GhiDanhInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string HocVienId { get; set; } = "";
    [Required(AllowEmptyStrings = false), Uuid]
    public string LopHocId { get; set; } = "";
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayGhiDanh { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Chuyển học viên sang lớp khác (FR-LH-03).</summary>
public class ChuyenLopInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string LopMoiId { get; set; } = "";
}

public class CapNhatTrangThaiGhiDanhInput
{
    public string? TrangThai { get; set; }
}
