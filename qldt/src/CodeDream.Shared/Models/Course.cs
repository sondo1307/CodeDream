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

    // --- Thông tin cho tư vấn tuyển sinh (web bài test đầu vào gợi ý khoá theo tuổi + điểm test) ---

    /// <summary>Tuổi nhỏ nhất phù hợp; null = không giới hạn.</summary>
    public int? TuoiMin { get; set; }

    /// <summary>Tuổi lớn nhất phù hợp; null = không giới hạn.</summary>
    public int? TuoiMax { get; set; }

    /// <summary>Khoá nên học xong trước khoá này.</summary>
    public Guid? KhoaTienQuyetId { get; set; }

    /// <summary>Điểm bài test đầu vào tối thiểu (thang 100); null = không yêu cầu.</summary>
    public int? DiemTestToiThieu { get; set; }

    /// <summary>
    /// Khung chương trình (syllabus): các module, mỗi module gồm các buổi. null = chưa thiết kế.
    /// Không trả kèm KhoaHoc (nó lồng trong lớp/buổi ở nhiều API, kể cả cổng phụ huynh); đọc riêng qua
    /// GET /khoa-hoc/{id}/khung-chuong-trinh. Danh sách khoá chỉ kèm tóm tắt SoBuoiKhung/TongGioKhung.
    /// </summary>
    [JsonIgnore]
    public List<ModuleKhung>? KhungChuongTrinh { get; set; }

    /// <summary>
    /// Các chương trên web học code (HOC_CODE_URL, mặc định cổng 3100) học sinh của khoá này được học (id chương bên HocCode).
    /// null = không giới hạn (mọi chương, kể cả chương thêm sau); danh sách rỗng = chưa mở chương nào.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? MucHocCode { get; set; }

    /// <summary>Tóm tắt khung chương trình (chỉ API khoá học điền); null = không kèm/chưa thiết kế.</summary>
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SoBuoiKhung { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? TongGioKhung { get; set; }

    /// <summary>Gắn tóm tắt khung chương trình trước khi trả ra API khoá học.</summary>
    public KhoaHoc KemTomTatKhung()
    {
        // Có module (kể cả chưa có buổi) là đã bắt đầu thiết kế.
        if (KhungChuongTrinh is { Count: > 0 } ds)
        {
            SoBuoiKhung = ds.Sum(m => m.Buoi.Count);
            TongGioKhung = ds.Sum(m => m.Buoi.Sum(b => b.SoGio));
        }
        return this;
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<LopHoc>? LopHocs { get; set; }
}

/// <summary>Một module (chương) trong khung chương trình của khoá; số giờ = tổng giờ các buổi.</summary>
public class ModuleKhung
{
    public string Ten { get; set; } = "";
    /// <summary>Kết quả đạt được (outcome), vd sản phẩm cuối module.</summary>
    public string? KetQua { get; set; }
    /// <summary>Thư mục tài liệu của module (link).</summary>
    public string? TaiLieu { get; set; }
    public List<BuoiKhung> Buoi { get; set; } = [];
}

/// <summary>Một buổi trong module của khung chương trình.</summary>
public class BuoiKhung
{
    public string Ten { get; set; } = "";
    public string? KetQua { get; set; }
    public decimal SoGio { get; set; } = 2;
    /// <summary>Loại bài học, vd "Lý thuyết + Thực hành", "Dự án", "Kiểm tra".</summary>
    public string? LoaiBai { get; set; }
    /// <summary>Link tài liệu/giáo án của buổi.</summary>
    public string? TaiLieu { get; set; }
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

    /// <summary>Lớp học thử: nằm ở tab riêng, sinh tối đa <see cref="SoBuoiHocThu"/> buổi; chuyển sang chính thức thì giữ các buổi đã học.</summary>
    public bool LaHocThu { get; set; }

    /// <summary>Số buổi học thử tối đa (null = mặc định 2).</summary>
    public int? SoBuoiHocThu { get; set; }

    /// <summary>Lúc bấm "Đóng lớp" (cũng là mốc xoá mềm các buổi bị bỏ khi đóng), để "Mở lại lớp" khôi phục đúng.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTimeOffset? DongLopLuc { get; set; }

    /// <summary>Ngày kết thúc trước khi đóng lớp (đóng lớp ghi đè thành ngày đóng).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTimeOffset? NgayKetThucTruocDong { get; set; }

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

    /// <summary>
    /// BTVN trên web học code giao ở buổi này (mã bài, vd "pnio1"), làm trước buổi sau; null/rỗng = không giao.
    /// Nhắc tự động hỏi web học code xem từng học sinh đã làm đúng bao nhiêu bài (qldt/docs/nhac-tu-dong.md).
    /// </summary>
    public List<string>? BtvnHocCode { get; set; }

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

    /// <summary>
    /// Người hưởng lương của buổi (đúng luật tính lương): danh sách người dạy (<paramref name="rows"/>, mặc định <see cref="GiaoViens"/>);
    /// rỗng thì GV dạy thay hoặc GV của lớp. Khác <see cref="NguoiDay"/> ở chỗ không cộng trợ giảng.
    /// </summary>
    public List<Guid> NguoiHuongLuong(LopHoc lop, IEnumerable<BuoiHocGiaoVien>? rows = null)
    {
        var ds = (rows ?? GiaoViens ?? []).Select(x => x.NguoiDungId).Distinct().ToList();
        return ds.Count > 0 ? ds : new[] { GiaoVienThayId ?? lop.GiaoVienId }.OfType<Guid>().ToList();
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

    /// <summary>
    /// Học phí chốt riêng cho ghi danh này (khi bảo lưu: giá trị phần đã học); null = học phí của khoá.
    /// Không trả ra JSON (học phí chỉ hiện ở API học phí / bảo lưu).
    /// </summary>
    [JsonIgnore]
    public decimal? HocPhiChot { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ThanhToan>? ThanhToans { get; set; }
}
