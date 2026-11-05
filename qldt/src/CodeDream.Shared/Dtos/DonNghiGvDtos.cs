using System.ComponentModel.DataAnnotations;

namespace CodeDream.Shared.Dtos;

/// <summary>Giáo viên/trợ giảng gửi đơn xin nghỉ.</summary>
public class TaoDonNghiGvInput
{
    [Required]
    public string? LopHocId { get; set; }

    /// <summary>mot_buoi | nhieu_buoi | nghi_lop.</summary>
    [Required]
    public string? Loai { get; set; }

    /// <summary>Các buổi xin nghỉ (mot_buoi: đúng 1, nhieu_buoi: ít nhất 1).</summary>
    public List<string>? BuoiHocIds { get; set; }

    /// <summary>Với nghỉ hẳn lớp: nghỉ từ ngày này (giờ Việt Nam).</summary>
    public DateTimeOffset? TuNgay { get; set; }

    public string? LyDo { get; set; }

    /// <summary>Đồng ý bị phạt khi gửi muộn hơn quy định; thiếu thì API trả 409 kèm mức phạt.</summary>
    public bool ChapNhanPhat { get; set; }
}

/// <summary>Quản lý/Admin duyệt hoặc từ chối đơn xin nghỉ của giáo viên.</summary>
public class DuyetDonNghiGvInput
{
    [Required]
    public bool? DongY { get; set; }

    /// <summary>Người dạy thay; rỗng = không có (buổi bị hủy). Nghỉ hẳn lớp bắt buộc có.</summary>
    public string? GiaoVienThayId { get; set; }

    public string? GhiChu { get; set; }
}

/// <summary>Một buổi học trong đơn xin nghỉ hoặc trong danh sách buổi sắp tới để chọn.</summary>
public class DonNghiGvBuoi
{
    public Guid BuoiHocId { get; set; }
    public DateTimeOffset NgayGio { get; set; }
    public int ThoiLuong { get; set; }
    public string? Phong { get; set; }
    public string TrangThai { get; set; } = "";

    /// <summary>Buổi đã nằm trong một đơn khác đang chờ duyệt/đã duyệt của chính người này.</summary>
    public bool DaCoDon { get; set; }
}

/// <summary>Đơn xin nghỉ kèm tên người, lớp và các buổi.</summary>
public class DonNghiGv
{
    public Guid Id { get; set; }
    public Guid NguoiDungId { get; set; }
    public string TenGiaoVien { get; set; } = "";
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public string Loai { get; set; } = "";
    public DateTimeOffset? TuNgay { get; set; }
    public string LyDo { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public Guid? NguoiDuyetId { get; set; }
    public string? TenNguoiDuyet { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
    public string? GhiChuDuyet { get; set; }
    public Guid? GiaoVienThayId { get; set; }
    public string? TenGiaoVienThay { get; set; }
    public bool NopMuon { get; set; }
    public decimal TienPhat { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<DonNghiGvBuoi> Buois { get; set; } = [];
}

/// <summary>Lớp mà giáo viên/trợ giảng có thể xin nghỉ.</summary>
public class LopXinNghi
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public string TrangThai { get; set; } = "";

    /// <summary>Người này là giáo viên hoặc trợ giảng mặc định của lớp (được xin nghỉ hẳn lớp).</summary>
    public bool PhuTrach { get; set; }
}

/// <summary>Giáo viên/trợ giảng có thể dạy thay, kèm số buổi bị trùng giờ với lịch đang dạy.</summary>
public class GiaoVienRanh
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    public List<string> VaiTros { get; set; } = [];
    public int SoBuoiTrung { get; set; }
}
