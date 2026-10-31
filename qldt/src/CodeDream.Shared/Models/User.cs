using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Mã vai trò chuẩn trong hệ thống (SRS mục 2).</summary>
public static class Roles
{
    public const string Admin = "admin";
    public const string QuanLy = "quan_ly";
    public const string Sale = "sale";
    public const string LeTanKeToan = "le_tan_ke_toan";
    public const string GiaoVien = "giao_vien";
    public const string PhuHuynh = "phu_huynh";
    public const string HocSinh = "hoc_sinh";
}

/// <summary>Trạng thái tài khoản.</summary>
public static class UserStatus
{
    public const string Active = "active";
    public const string Inactive = "inactive";
    public const string Locked = "locked";
}

/// <summary>Tài khoản đăng nhập. Một người dùng có 1..n vai trò (SRS mục 6).</summary>
public class NguoiDung : Base
{
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }

    /// <summary>bcrypt hash, không bao giờ trả ra JSON.</summary>
    [JsonIgnore]
    public string MatKhau { get; set; } = "";

    public string TrangThai { get; set; } = UserStatus.Active;

    /// <summary>Đơn giá/buổi (GV).</summary>
    public decimal? LuongMoiBuoi { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<VaiTro>? VaiTros { get; set; }

    public bool CoVaiTro(string ma) => VaiTros?.Any(vt => vt.Ma == ma) == true;
}

/// <summary>Vai trò &amp; tập quyền dạng "module:action" (SRS mục 6 &amp; 7).</summary>
public class VaiTro : Base
{
    public string Ma { get; set; } = "";
    public string Ten { get; set; } = "";
    public string? MoTa { get; set; }
    public List<string>? Quyen { get; set; }

    /// <summary>Vai trò mặc định của hệ thống, không cho xóa.</summary>
    public bool? HeThong { get; set; }

    [JsonIgnore]
    public List<NguoiDung>? NguoiDungs { get; set; }
}
