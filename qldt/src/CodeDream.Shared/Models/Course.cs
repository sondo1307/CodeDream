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

    /// <summary>Màu hiển thị các buổi của khóa trên lịch, dạng #RRGGBB.</summary>
    public string? Mau { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<LopHoc>? LopHocs { get; set; }
}

/// <summary>Cơ sở (chi nhánh) của trung tâm.</summary>
public class CoSo : Base
{
    public string Ma { get; set; } = "";
    public string Ten { get; set; } = "";
    public bool? KichHoat { get; set; } = true;
}

/// <summary>Loại giờ dạy của lớp, dùng cho báo cáo vận hành.</summary>
public static class LoaiGioDay
{
    public const string BasicAdvOnThi = "basic_adv_on_thi";

    public static bool HopLe(string? v) => v is BasicAdvOnThi;
}

/// <summary>Tình trạng vận hành của buổi học, theo báo cáo tháng của trung tâm.</summary>
public static class TinhTrangBuoi
{
    public const string HocTheoLich = "hoc_theo_lich";
    public const string ThayDoiGv = "thay_doi_gv";
    public const string Nghi1Buoi = "nghi_1_buoi";
    public const string NghiLe = "nghi_le";
    public const string LopKetThuc = "lop_ket_thuc";
    public const string LichBoSung = "lich_bo_sung";
    public const string ThayDoiGio = "thay_doi_gio";
    public const string ThayDoiLich = "thay_doi_lich";
    public const string DoiKg = "doi_kg";

    public static readonly IReadOnlyList<(string Ma, string Ten)> TatCa =
    [
        (HocTheoLich, "Học theo lịch"), (ThayDoiGv, "Thay đổi GV"), (Nghi1Buoi, "Nghỉ 1 buổi"), (NghiLe, "Nghỉ lễ"),
        (LopKetThuc, "Lớp kết thúc"), (LichBoSung, "Lịch bổ sung"), (ThayDoiGio, "Thay đổi giờ"),
        (ThayDoiLich, "Thay đổi lịch"), (DoiKg, "Đợi KG"),
    ];

    public static bool HopLe(string? v) => TatCa.Any(t => t.Ma == v);

    /// <summary>Các tình trạng buổi không diễn ra: không tính giờ dạy.</summary>
    public static bool LaNghi(string? v) => v is Nghi1Buoi or NghiLe or LopKetThuc;

    public static string Nhan(string? v) => TatCa.FirstOrDefault(t => t.Ma == v).Ten ?? v ?? "";

    /// <summary>Tình trạng hiệu lực: giá trị đã đặt, nếu không thì suy ra từ các trường khác của buổi.</summary>
    public static string Hieu(BuoiHoc b) => Hieu(b.TinhTrang, b.TrangThai, b.LyDoNghi, b.GiaoVienThayId, b.NgayGioGoc);

    public static string Hieu(string? tinhTrang, string trangThai, string? lyDoNghi, Guid? giaoVienThayId, DateTimeOffset? ngayGioGoc)
    {
        if (!string.IsNullOrEmpty(tinhTrang)) return tinhTrang;
        if (trangThai == BuoiStatus.Huy) return lyDoNghi == LyDoNghiBuoi.NghiLe ? NghiLe : Nghi1Buoi;
        if (trangThai == BuoiStatus.DayBu) return LichBoSung;
        if (giaoVienThayId is not null) return ThayDoiGv;
        if (ngayGioGoc is not null) return ThayDoiGio;
        return HocTheoLich;
    }
}

/// <summary>Lý do hủy buổi học.</summary>
public static class LyDoNghiBuoi
{
    public const string NghiLe = "nghi_le";
    public const string Nghi1Buoi = "nghi_1_buoi";

    public static bool HopLe(string? v) => v is NghiLe or Nghi1Buoi;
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

    /// <summary>Trợ giảng của lớp.</summary>
    public Guid? TroGiangId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? TroGiang { get; set; }

    public Guid? CoSoId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CoSo? CoSo { get; set; }

    /// <summary>Xem <see cref="LoaiGioDay"/>; null = chưa phân loại.</summary>
    public string? LoaiGio { get; set; }

    public string? MaLop { get; set; }
    public string? LinkZalo { get; set; }
    public string? GhiChu { get; set; }
    public decimal? TienHoTro { get; set; }

    /// <summary>Người ra đề mặc định, chép sang buổi khi sinh lịch.</summary>
    public Guid? GvRaDeId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? GvRaDe { get; set; }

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

    /// <summary>Ngày giờ ban đầu nếu buổi đã bị dời; null = chưa đổi lịch.</summary>
    public DateTimeOffset? NgayGioGoc { get; set; }

    /// <summary>Xem <see cref="LyDoNghiBuoi"/>; chỉ có khi buổi bị hủy. Dữ liệu cũ null tính là nghỉ 1 buổi.</summary>
    public string? LyDoNghi { get; set; }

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

    public string? LinkHoc { get; set; }

    /// <summary>Xem <see cref="TinhTrangBuoi"/>; null = suy ra theo <see cref="TinhTrangBuoi.Hieu(BuoiHoc)"/>.</summary>
    public string? TinhTrang { get; set; }

    public bool? LaBasicAdv { get; set; } = false;
    public Guid? GvRaDeId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? GvRaDe { get; set; }

    public decimal? TienHoTro { get; set; }
    public string? GhiChu { get; set; }
    public string? NguoiGhiNhan { get; set; }

    /// <summary>Những người thực dạy buổi này (có thể 2-3 người); rỗng = theo GV dạy thay/GV lớp và trợ giảng.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<BuoiHocGiaoVien>? GiaoViens { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DiemDanh>? DiemDanhs { get; set; }

    /// <summary>
    /// Người dạy hiệu lực của buổi: danh sách người dạy (<paramref name="rows"/>, mặc định <see cref="GiaoViens"/>);
    /// rỗng thì GV dạy thay hoặc GV của lớp, cộng trợ giảng.
    /// </summary>
    public List<Guid> NguoiDay(LopHoc lop, IEnumerable<BuoiHocGiaoVien>? rows = null)
    {
        var ds = (rows ?? GiaoViens ?? []).Select(x => x.NguoiDungId).Distinct().ToList();
        return ds.Count > 0 ? ds : new[] { GiaoVienThayId ?? lop.GiaoVienId, lop.TroGiangId }.OfType<Guid>().Distinct().ToList();
    }
}

/// <summary>Một người thực dạy một buổi học.</summary>
public class BuoiHocGiaoVien : Base
{
    public Guid BuoiHocId { get; set; }

    [JsonIgnore]
    public BuoiHoc? BuoiHoc { get; set; }

    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }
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
