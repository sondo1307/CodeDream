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
    [Required(AllowEmptyStrings = false)]
    public string SoDienThoai { get; set; } = "";
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    [Required(AllowEmptyStrings = false), Min(6)]
    public string MatKhau { get; set; } = "";
    [Min(0)]
    public decimal LuongMoiBuoi { get; set; }
}

/// <summary>Cập nhật giáo viên (null = không đổi).</summary>
public class CapNhatGiaoVienInput
{
    public string? HoTen { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? TrangThai { get; set; }
    public decimal? LuongMoiBuoi { get; set; }
    /// <summary>Nếu có thì đặt lại mật khẩu.</summary>
    public string? MatKhauMoi { get; set; }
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
}
