using System.ComponentModel.DataAnnotations;
using CodeDream.Shared.Models;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>Đăng nhập bằng số điện thoại hoặc email + mật khẩu.</summary>
public class DangNhapInput
{
    [Required(AllowEmptyStrings = false)]
    public string TaiKhoan { get; set; } = "";
    [Required(AllowEmptyStrings = false)]
    public string MatKhau { get; set; } = "";
}

/// <summary>Tạo tài khoản nhân viên (chỉ Admin/Quản lý).</summary>
public class TaoNhanVienInput
{
    private string? _email;

    [Required(AllowEmptyStrings = false)]
    public string HoTen { get; set; } = "";
    [Required(AllowEmptyStrings = false)]
    public string SoDienThoai { get; set; } = "";
    /// <summary>omitempty: rỗng coi như không nhập.</summary>
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    [Required(AllowEmptyStrings = false), Min(6)]
    public string MatKhau { get; set; } = "";
    [Required, Min(1)]
    public List<string>? VaiTros { get; set; }
}

/// <summary>Người dùng tự đổi mật khẩu.</summary>
public class DoiMatKhauInput
{
    [Required(AllowEmptyStrings = false)]
    public string MatKhauCu { get; set; } = "";
    [Required(AllowEmptyStrings = false), Min(6)]
    public string MatKhauMoi { get; set; } = "";
}

public class TaoGiaoVienInput
{
    private string? _email;

    [Required(AllowEmptyStrings = false)]
    public string HoTen { get; set; } = "";
    /// <summary>Tùy chọn nếu đã có email để đăng nhập.</summary>
    public string? SoDienThoai { get; set; }
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    [Required(AllowEmptyStrings = false), Min(6)]
    public string MatKhau { get; set; } = "";
    [Min(0)]
    public decimal LuongMoiBuoi { get; set; }
    /// <summary>giao_vien (mặc định) | tro_giang.</summary>
    public string? Loai { get; set; } = Roles.GiaoVien;
    [MaxLength(20)]
    public string? MaNhanVien { get; set; }
    [MaxLength(100)]
    public string? PhongBan { get; set; }
    [MaxLength(100)]
    public string? ChucVu { get; set; }
    public DateTimeOffset? NgaySinh { get; set; }
    [MaxLength(255)]
    public string? NoiCongTac { get; set; }
    /// <summary>"Thầy" | "Cô"; "" = bỏ, null = không đổi.</summary>
    [MaxLength(20)]
    public string? DanhXung { get; set; }
    public string? BangCap { get; set; }
    [MaxLength(255)]
    public string? LopMucTieu { get; set; }
    public decimal? TongGioTichLuy { get; set; }
    /// <summary>"" = bỏ bậc, null = không đổi.</summary>
    public string? BacGiaoVienId { get; set; }
}

/// <summary>Cập nhật giáo viên (null = không đổi).</summary>
/// <summary>Admin sửa nhân sự văn phòng (PUT /nhan-su/{id}): các trường như giáo viên + vai trò văn phòng.</summary>
public class CapNhatNhanSuInput : CapNhatGiaoVienInput
{
    /// <summary>Vai trò văn phòng (admin, quan_ly, sale, le_tan_ke_toan) thay cho các vai trò văn phòng cũ;
    /// vai trò khác (giáo viên, trợ giảng...) giữ nguyên. null = không đổi.</summary>
    public List<string>? VaiTros { get; set; }
}

public class CapNhatGiaoVienInput
{
    public string? HoTen { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? TrangThai { get; set; }
    public decimal? LuongMoiBuoi { get; set; }
    /// <summary>Nếu có thì đặt lại mật khẩu.</summary>
    public string? MatKhauMoi { get; set; }
    /// <summary>"" = xóa.</summary>
    [MaxLength(20)]
    public string? MaNhanVien { get; set; }
    [MaxLength(100)]
    public string? PhongBan { get; set; }
    [MaxLength(100)]
    public string? ChucVu { get; set; }
    public DateTimeOffset? NgaySinh { get; set; }
    [MaxLength(255)]
    public string? NoiCongTac { get; set; }
    /// <summary>"Thầy" | "Cô"; "" = bỏ, null = không đổi.</summary>
    [MaxLength(20)]
    public string? DanhXung { get; set; }
    public string? BangCap { get; set; }
    [MaxLength(255)]
    public string? LopMucTieu { get; set; }
    public decimal? TongGioTichLuy { get; set; }
    /// <summary>"" = bỏ bậc, null = không đổi.</summary>
    public string? BacGiaoVienId { get; set; }
}

/// <summary>Tài khoản đăng nhập của một nhân sự (chỉ admin xem): tên đăng nhập và mật khẩu ban đầu nếu chưa tự đổi.</summary>
public class TaiKhoanNhanSu
{
    public Guid Id { get; set; }
    /// <summary>Số điện thoại, không có thì email (đăng nhập bằng một trong hai).</summary>
    public string TaiKhoan { get; set; } = "";
    public string? MatKhauBanDau { get; set; }
}

/// <summary>Phản hồi sau khi đăng nhập.</summary>
public class TokenOutput
{
    public string AccessToken { get; set; } = "";
    public string TokenType { get; set; } = "";
    /// <summary>Giây.</summary>
    public long ExpiresIn { get; set; }
    public NguoiDung? User { get; set; }
}

/// <summary>Thông tin giáo viên kèm số lớp đang phụ trách.</summary>
public class GiaoVienChiTiet
{
    public string Id { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string Email { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public double LuongMoiBuoi { get; set; }
    public long SoLopDangDay { get; set; }
    public string MaNhanVien { get; set; } = "";
    public string PhongBan { get; set; } = "";
    public string ChucVu { get; set; } = "";
    /// <summary>Chỉ trả cho Admin và Quản lý.</summary>
    public DateTimeOffset? NgaySinh { get; set; }
    public string NoiCongTac { get; set; } = "";
    public string DanhXung { get; set; } = "";
    public string BangCap { get; set; } = "";
    public string LopMucTieu { get; set; } = "";
    public double TongGioTichLuy { get; set; }
    public string BacGiaoVienId { get; set; } = "";
    public string BacTen { get; set; } = "";
    /// <summary>Chỉ Admin và chính chủ nhận được giá trị này.</summary>
    public double DonGiaBac { get; set; }
    public string DonViBac { get; set; } = "";
    /// <summary>giao_vien | tro_giang (giữ cả hai vai trò thì tính là giao_vien).</summary>
    public string VaiTro { get; set; } = "";
}
