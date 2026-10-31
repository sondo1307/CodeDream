using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái học viên (SRS FR-HV-05).</summary>
public static class HocVienStatus
{
    public const string DangHoc = "dang_hoc";
    public const string BaoLuu = "bao_luu";
    public const string Nghi = "nghi";
    public const string TiemNang = "tiem_nang"; // chưa ghi danh chính thức
}

/// <summary>Hồ sơ học viên (SRS mục 6). Học sinh có sđt sẽ được cấp tài khoản riêng (Phụ lục B).</summary>
public class HocVien : Base
{
    public string HoTen { get; set; } = "";
    public DateTimeOffset? NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? Truong { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }

    /// <summary>Tên tài khoản oj.codedream.</summary>
    public string? TaiKhoanOj { get; set; }

    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = HocVienStatus.TiemNang;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? UserId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? User { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<PhuHuynh>? PhuHuynhs { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<GhiDanh>? GhiDanhs { get; set; }
}

/// <summary>Phụ huynh. Một PH có thể theo dõi nhiều con (SRS mục 5 &amp; 6).</summary>
public class PhuHuynh : Base
{
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }

    /// <summary>bố, mẹ, người giám hộ...</summary>
    public string? QuanHe { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? UserId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? User { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<HocVien>? HocViens { get; set; }
}
