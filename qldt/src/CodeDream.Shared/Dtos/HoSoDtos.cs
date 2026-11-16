using System.ComponentModel.DataAnnotations;

namespace CodeDream.Shared.Dtos;

// --- Hồ sơ cá nhân & ngân hàng: mỗi người tự xem/sửa của mình ---

/// <summary>Hồ sơ của người đang đăng nhập (trang Hồ sơ & Ngân hàng).</summary>
public class HoSoCuaToi
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    /// <summary>Email định danh, không tự sửa được.</summary>
    public string? Email { get; set; }
    public string? SoDienThoai { get; set; }
    public DateTimeOffset? NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? DiaChi { get; set; }
    public string? MaNhanVien { get; set; }
    public string? PhongBan { get; set; }
    public string? ChucVu { get; set; }
    public List<string> VaiTros { get; set; } = [];
    /// <summary>Phụ huynh/học sinh không có phần ngân hàng.</summary>
    public bool CoNganHang { get; set; }
    public string? NganHang { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? ChuTaiKhoan { get; set; }
    public string? AnhQrNganHang { get; set; }
}

/// <summary>Lưu hồ sơ của chính mình. Các trường ngân hàng bỏ qua với phụ huynh/học sinh.</summary>
public class CapNhatHoSoInput
{
    [Required(AllowEmptyStrings = false), MaxLength(150)]
    public string HoTen { get; set; } = "";
    /// <summary>Cũng là tài khoản đăng nhập; không được trùng người khác.</summary>
    [MaxLength(20)]
    public string? SoDienThoai { get; set; }
    public DateTimeOffset? NgaySinh { get; set; }
    /// <summary>nam | nu | khac | null.</summary>
    public string? GioiTinh { get; set; }
    [MaxLength(255)]
    public string? DiaChi { get; set; }

    [MaxLength(100)]
    public string? NganHang { get; set; }
    [MaxLength(30)]
    public string? SoTaiKhoan { get; set; }
    [MaxLength(100)]
    public string? ChuTaiKhoan { get; set; }
    /// <summary>Data URL ảnh QR; null = giữ nguyên, "" = xoá.</summary>
    public string? AnhQrNganHang { get; set; }
}

/// <summary>Thông tin ngân hàng của một giáo viên/nhân viên (admin xem để trả lương).</summary>
public class NganHangNhanVien
{
    public string? NganHang { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? ChuTaiKhoan { get; set; }
    public string? AnhQrNganHang { get; set; }
}
