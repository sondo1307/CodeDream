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
    /// <summary>#RRGGBB; "" = bỏ màu.</summary>
    public string? Mau { get; set; }
    [Range(0, 100)] public int? TuoiMin { get; set; }
    [Range(0, 100)] public int? TuoiMax { get; set; }
    [Uuid] public string? KhoaTienQuyetId { get; set; }
    [Range(0, 100)] public int? DiemTestToiThieu { get; set; }
}

public class CapNhatKhoaHocInput
{
    public string? Ten { get; set; }
    public string? Mon { get; set; }
    public string? CapDo { get; set; }
    public int? SoBuoi { get; set; }
    public decimal? HocPhi { get; set; }
    public string? MoTa { get; set; }
    /// <summary>#RRGGBB; "" = bỏ màu, null = không đổi.</summary>
    public string? Mau { get; set; }
    public bool? KichHoat { get; set; }

    /// <summary>Các trường tư vấn tuyển sinh: gửi lại đủ cả nhóm khi sửa (null = bỏ giới hạn), vì form sửa luôn có đủ.</summary>
    public bool CoThongTinTuVan { get; set; }
    public int? TuoiMin { get; set; }
    public int? TuoiMax { get; set; }
    public string? KhoaTienQuyetId { get; set; }
    public int? DiemTestToiThieu { get; set; }
}

/// <summary>Lưu khung chương trình của khoá (thay thế toàn bộ).</summary>
public class LuuKhungChuongTrinhInput
{
    public List<ModuleKhung?>? Modules { get; set; }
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
    [Uuid]
    public string? TroGiangId { get; set; }
    [Uuid]
    public string? CoSoId { get; set; }
    /// <summary>basic_adv_on_thi; rỗng = không phải lớp Basic/Adv/Ôn thi.</summary>
    public string? LoaiGio { get; set; }
    public string? MaLop { get; set; }
    public string? LinkZalo { get; set; }
    public string? GhiChu { get; set; }
    public decimal? TienHoTro { get; set; }
    [Uuid]
    public string? GvRaDeId { get; set; }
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
    /// <summary>Tạo lớp học thử.</summary>
    public bool LaHocThu { get; set; }
    /// <summary>Số buổi học thử tối đa (1–20, mặc định 2).</summary>
    public int? SoBuoiHocThu { get; set; }
}

public class CapNhatLopHocInput
{
    public string? Ten { get; set; }
    /// <summary>Đổi khoá của lớp; null = không đổi. Lớp luôn phải thuộc một khoá nên không nhận "".</summary>
    public string? KhoaHocId { get; set; }
    public string? GiaoVienId { get; set; }
    public string? QuanLyId { get; set; }
    /// <summary>"" = bỏ gán; tương tự với CoSoId, LoaiGio.</summary>
    public string? TroGiangId { get; set; }
    public string? CoSoId { get; set; }
    public string? LoaiGio { get; set; }
    public string? MaLop { get; set; }
    public string? LinkZalo { get; set; }
    public string? GhiChu { get; set; }
    public decimal? TienHoTro { get; set; }
    /// <summary>"" = bỏ gán.</summary>
    public string? GvRaDeId { get; set; }
    public string? HinhThuc { get; set; }
    public string? Phong { get; set; }
    public string? LinkHoc { get; set; }
    public int? SiSoToiDa { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayBatDau { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayKetThuc { get; set; }
    /// <summary>Số buổi học thử tối đa (chỉ với lớp học thử).</summary>
    public int? SoBuoiHocThu { get; set; }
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
    /// <summary>nghi_le | nghi_1_buoi; chỉ áp dụng khi buổi bị hủy.</summary>
    public string? LyDoNghi { get; set; }
    /// <summary>Xem TinhTrangBuoi; "" = bỏ, quay về suy ra tự động. Nghỉ 1 buổi, nghỉ lễ, lớp kết thúc sẽ hủy buổi.</summary>
    public string? TinhTrang { get; set; }
    public bool? LaBasicAdv { get; set; }
    /// <summary>"" = bỏ gán.</summary>
    public string? GvRaDeId { get; set; }
    public decimal? TienHoTro { get; set; }
    public string? GhiChu { get; set; }
    public string? LinkHoc { get; set; }
    /// <summary>Thay toàn bộ người dạy của buổi; null = không đổi.</summary>
    public List<string>? GiaoVienIds { get; set; }
}

/// <summary>Kết quả sinh lịch: số buổi tạo + các buổi bị bỏ do trùng.</summary>
public class KetQuaSinhLich
{
    public int SoBuoiTao { get; set; }
    public List<XungDotLich>? Trung { get; set; }
    public List<BuoiHoc>? Buois { get; set; }
}

/// <summary>Kết quả thao tác "Gán link học online cho các lớp online" (admin).</summary>
public class KetQuaGanLinkHocOnline
{
    public int SoLopOnline { get; set; }
    public int SoLopDoi { get; set; }
    public int SoBuoiDoi { get; set; }
    /// <summary>Tên file sao lưu link cũ trong du-lieu/sao-luu của API; null = không có gì phải đổi.</summary>
    public string? FileSaoLuu { get; set; }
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

/// <summary>Ghi danh nhiều học viên vào một lớp trong một lần (mỗi em theo đúng luật ghi danh đơn).</summary>
public class GhiDanhNhieuInput
{
    /// <summary>Số học viên tối đa trong một lần ghi danh.</summary>
    public const int ToiDa = 200;

    [Required(AllowEmptyStrings = false), Uuid]
    public string LopHocId { get; set; } = "";
    public List<string> HocVienIds { get; set; } = [];
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayGhiDanh { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Kết quả ghi danh của từng học viên trong một lần ghi danh nhiều em.</summary>
public class KetQuaGhiDanhHocVien
{
    public string HocVienId { get; set; } = "";
    public string HoTen { get; set; } = "";
    public bool ThanhCong { get; set; }
    /// <summary>Lý do không ghi danh được (rỗng khi thành công).</summary>
    public string LyDo { get; set; } = "";
    public Guid? GhiDanhId { get; set; }
}

public class KetQuaGhiDanhNhieu
{
    public int SoThanhCong { get; set; }
    public int SoLoi { get; set; }
    public List<KetQuaGhiDanhHocVien> KetQua { get; set; } = [];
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
