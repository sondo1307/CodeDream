using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Khóa/chương trình học (SRS FR-LH-01, mục 6).</summary>
public class KhoaHoc : Base
{
    public string Ten { get; set; } = "";
    public string? Mon { get; set; }
    public string? CapDo { get; set; }
    public int SoBuoi { get; set; }
    public decimal HocPhi { get; set; }
    public string? MoTa { get; set; }
    public bool? KichHoat { get; set; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<LopHoc>? LopHocs { get; set; }
}

public static class HinhThuc
{
    public const string Offline = "offline";
    public const string Online = "online";
}

public static class LopStatus
{
    public const string SapMo = "sap_mo";
    public const string DangHoc = "dang_hoc";
    public const string HoanThanh = "hoan_thanh";
    public const string TamDung = "tam_dung";
}

/// <summary>Một khung giờ lặp theo tuần của lớp; Thu: 1=Thứ Hai ... 7=Chủ nhật (SRS FR-LH-02).</summary>
public class KhungLich
{
    public int Thu { get; set; }
    public string GioBatDau { get; set; } = "";
    public string GioKetThuc { get; set; } = "";
}

/// <summary>Lớp cụ thể của một khóa (SRS mục 6). Lịch lặp theo tuần lưu jsonb để sinh BuoiHoc.</summary>
public class LopHoc : Base
{
    public Guid KhoaHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KhoaHoc? KhoaHoc { get; set; }

    public string Ten { get; set; } = "";
    public Guid? GiaoVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? GiaoVien { get; set; }

    public Guid? QuanLyId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? QuanLy { get; set; }

    public string HinhThuc { get; set; } = Models.HinhThuc.Offline;
    public string? Phong { get; set; }
    public string? LinkHoc { get; set; }
    public int? SiSoToiDa { get; set; }
    public DateTimeOffset? NgayBatDau { get; set; }
    public DateTimeOffset? NgayKetThuc { get; set; }
    public string TrangThai { get; set; } = LopStatus.SapMo;
    public List<KhungLich>? Lich { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<BuoiHoc>? BuoiHocs { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<GhiDanh>? GhiDanhs { get; set; }
}

public static class BuoiStatus
{
    public const string TheoKeHoach = "theo_ke_hoach";
    public const string DaDay = "da_day";
    public const string Huy = "huy";
    public const string DayBu = "day_bu";
}

/// <summary>Một buổi học cụ thể của lớp (SRS mục 6, FR-DD-02).</summary>
public class BuoiHoc : Base
{
    public Guid LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    public DateTimeOffset NgayGio { get; set; }

    /// <summary>Phút.</summary>
    public int? ThoiLuong { get; set; } = 90;

    public string? NoiDung { get; set; }
    public string? Phong { get; set; }
    public string TrangThai { get; set; } = BuoiStatus.TheoKeHoach;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? BuoiBuChoId { get; set; }

    /// <summary>Giáo viên dạy thay riêng buổi này (nếu khác GV mặc định của lớp).</summary>
    public Guid? GiaoVienThayId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? GiaoVienThay { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DiemDanh>? DiemDanhs { get; set; }
}

public static class GhiDanhStatus
{
    public const string DangHoc = "dang_hoc";
    public const string HoanThanh = "hoan_thanh";
    public const string BaoLuu = "bao_luu";
    public const string Nghi = "nghi";
}

/// <summary>Đăng ký học viên vào lớp (SRS mục 6, FR-LH-03).</summary>
public class GhiDanh : Base
{
    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public Guid LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    public DateTimeOffset NgayGhiDanh { get; set; }
    public string TrangThai { get; set; } = GhiDanhStatus.DangHoc;
    public string? GhiChu { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ThanhToan>? ThanhToans { get; set; }
}
