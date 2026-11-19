using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>Tạo hồ sơ học viên (FR-HV-01).</summary>
public class TaoHocVienInput
{
    private string? _email;

    [Required(AllowEmptyStrings = false)]
    public string HoTen { get; set; } = "";
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgaySinh { get; set; }
    /// <summary>Ngày vào trung tâm (bỏ trống khi tạo = hôm nay).</summary>
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayVao { get; set; }
    public string? GioiTinh { get; set; }
    public string? Truong { get; set; }
    public string? SoDienThoai { get; set; }
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    public string? GhiChu { get; set; }
    public string? TrangThai { get; set; }
    /// <summary>Liên kết phụ huynh sẵn có (FR-HV-02).</summary>
    public List<string>? PhuHuynhIds { get; set; }
    // Thông tin bố/mẹ nhập trực tiếp cùng hồ sơ.
    public string? BoHoTen { get; set; }
    public string? BoSdt { get; set; }
    public string? MeHoTen { get; set; }
    public string? MeSdt { get; set; }
}

/// <summary>Cập nhật hồ sơ (null = không đổi).</summary>
public class CapNhatHocVienInput
{
    public string? HoTen { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgaySinh { get; set; }
    /// <summary>Ngày vào trung tâm (bỏ trống khi tạo = hôm nay).</summary>
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgayVao { get; set; }
    public string? GioiTinh { get; set; }
    public string? Truong { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? GhiChu { get; set; }
    public string? TrangThai { get; set; }
    // Có giá trị thì upsert phụ huynh tương ứng.
    public string? BoHoTen { get; set; }
    public string? BoSdt { get; set; }
    public string? MeHoTen { get; set; }
    public string? MeSdt { get; set; }
    /// <summary>Tên đăng nhập web học code (null = không đổi). Chưa có tài khoản thì cấp mới với tên này.</summary>
    public string? TaiKhoanHocCode { get; set; }
    /// <summary>Mật khẩu web học code mới (null/rỗng hoặc trùng mật khẩu đang lưu = không đổi).</summary>
    public string? MatKhauHocCode { get; set; }
}

/// <summary>Tạo phụ huynh (FR-HV-02).</summary>
public class TaoPhuHuynhInput
{
    private string? _email;
    private string? _matKhau;

    [Required(AllowEmptyStrings = false)]
    public string HoTen { get; set; } = "";
    [Required(AllowEmptyStrings = false)]
    public string SoDienThoai { get; set; } = "";
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    public string? QuanHe { get; set; }
    /// <summary>Danh sách học viên (con) liên kết.</summary>
    public List<string>? HocVienIds { get; set; }
    /// <summary>True: tạo luôn tài khoản đăng nhập (sđt + mật khẩu).</summary>
    public bool TaoTaiKhoan { get; set; }
    [Min(6)]
    public string? MatKhau { get => _matKhau; set => _matKhau = value == "" ? null : value; }
}

public class CapNhatPhuHuynhInput
{
    public string? HoTen { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? QuanHe { get; set; }
}

/// <summary>Liên kết/huỷ liên kết PH–HV.</summary>
public class LienKetInput
{
    [Required, Min(1)]
    public List<string>? HocVienIds { get; set; }
}
