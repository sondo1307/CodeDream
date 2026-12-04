namespace CodeDream.Shared.Dtos;

/// <summary>
/// Cấu hình mọi hành động tự gửi qua Zalo OA (lưu JSON ở cau_hinh.nhac_tu_dong). Mỗi hành động một <see cref="CauHinhNhac"/>;
/// danh sách & ý nghĩa ở <see cref="HanhDongZalo.DanhSach"/>. Xem qldt/docs/nhac-tu-dong.md.
/// </summary>
public class CauHinhNhacTuDong
{
    // --- Phụ huynh & học sinh ---

    /// <summary>Nhắc lịch học: trước giờ học.</summary>
    public CauHinhNhac NhacBuoi { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.NhacBuoi);

    /// <summary>Nhắc BTVN trên web học code (giao ở buổi trước): trước giờ học buổi sau.</summary>
    public CauHinhNhac NhacBtvn { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.NhacBtvn);

    /// <summary>Báo vắng học: ngay khi điểm danh vắng.</summary>
    public CauHinhNhac BaoVang { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.BaoVang);

    /// <summary>Báo cáo tiến độ / nhận xét: ngay khi giáo viên gửi báo cáo.</summary>
    public CauHinhNhac BaoTienDo { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.BaoTienDo);

    // --- Giáo viên ---

    /// <summary>Nhắc giáo viên / trợ giảng lịch dạy: trước giờ học.</summary>
    public CauHinhNhac GvNhacLich { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.GvNhacLich);

    /// <summary>Nhắc giáo viên gửi đánh giá học sinh: sau khi buổi kết thúc mà chưa đánh giá.</summary>
    public CauHinhNhac GvNhacDanhGia { get; set; } = HanhDongZalo.MacDinh(HanhDongZalo.GvNhacDanhGia);

    public CauHinhNhac Lay(string ma) => ma switch
    {
        HanhDongZalo.NhacBuoi => NhacBuoi,
        HanhDongZalo.NhacBtvn => NhacBtvn,
        HanhDongZalo.BaoVang => BaoVang,
        HanhDongZalo.BaoTienDo => BaoTienDo,
        HanhDongZalo.GvNhacLich => GvNhacLich,
        HanhDongZalo.GvNhacDanhGia => GvNhacDanhGia,
        _ => throw new ArgumentOutOfRangeException(nameof(ma), ma, "Không có hành động Zalo này"),
    };

    public void Dat(string ma, CauHinhNhac c)
    {
        switch (ma)
        {
            case HanhDongZalo.NhacBuoi: NhacBuoi = c; break;
            case HanhDongZalo.NhacBtvn: NhacBtvn = c; break;
            case HanhDongZalo.BaoVang: BaoVang = c; break;
            case HanhDongZalo.BaoTienDo: BaoTienDo = c; break;
            case HanhDongZalo.GvNhacLich: GvNhacLich = c; break;
            case HanhDongZalo.GvNhacDanhGia: GvNhacDanhGia = c; break;
            default: throw new ArgumentOutOfRangeException(nameof(ma), ma, "Không có hành động Zalo này");
        }
    }
}

/// <summary>Cấu hình một hành động. Trường nào dùng tuỳ hành động (xem <see cref="MoTaHanhDong"/>).</summary>
public class CauHinhNhac
{
    public bool Bat { get; set; }

    /// <summary>Kiểu "trước buổi": gửi trước giờ bắt đầu bao nhiêu phút (giao diện tách giờ + phút).</summary>
    public int TruocPhut { get; set; } = 120;

    /// <summary>Kiểu "sau buổi": gửi sau giờ kết thúc buổi bao nhiêu phút.</summary>
    public int SauPhut { get; set; } = 30;

    /// <summary>
    /// Các giờ gửi thêm (phút, cùng chiều với giờ chính: trước buổi hoặc sau buổi). Vd giờ chính 120 + thêm [1440] = nhắc trước 1 ngày
    /// và trước 2 giờ. Tối đa <see cref="SoMocToiDa"/> mốc kể cả giờ chính.
    /// </summary>
    public List<int> MocThem { get; set; } = [];

    public const int SoMocToiDa = 5;

    /// <summary>Mọi mốc trước buổi (phút), tăng dần, không trùng.</summary>
    public List<int> CacMocTruoc() => [.. MocThem.Prepend(TruocPhut).Distinct().Order()];

    /// <summary>Mọi mốc sau buổi (phút), tăng dần, không trùng.</summary>
    public List<int> CacMocSau() => [.. MocThem.Prepend(SauPhut).Distinct().Order()];

    public bool GuiPhuHuynh { get; set; } = true;
    public bool GuiHocSinh { get; set; } = true;

    /// <summary>Mẫu tin; chèn biến dạng {hoc_sinh}. Biến dùng được: <see cref="MoTaHanhDong.Bien"/>.</summary>
    public string MauPhuHuynh { get; set; } = "";
    public string MauHocSinh { get; set; } = "";
    public string MauGiaoVien { get; set; } = "";

    /// <summary>Riêng BTVN: học sinh đã làm đủ bài thì không nhắc nữa.</summary>
    public bool BoQuaKhiXong { get; set; } = true;

    /// <summary>Giới hạn: tối đa 7 ngày trước buổi học.</summary>
    public const int TruocPhutToiDa = 7 * 24 * 60;

    /// <summary>Nhắc đánh giá phải trước hạn gửi đánh giá (12 tiếng sau buổi).</summary>
    public const int SauPhutToiDa = 12 * 60;
}

/// <summary>Khi nào hành động chạy.</summary>
public static class KieuThoiGian
{
    /// <summary>Trước giờ bắt đầu buổi (TruocPhut).</summary>
    public const string TruocBuoi = "truoc_buoi";
    /// <summary>Sau giờ kết thúc buổi (SauPhut).</summary>
    public const string SauBuoi = "sau_buoi";
    /// <summary>Ngay khi có sự kiện (điểm danh vắng, gửi báo cáo).</summary>
    public const string NgayLapTuc = "ngay_lap_tuc";
}

/// <summary>Mô tả một hành động tự gửi Zalo: giao diện dựng ô cấu hình từ đây.</summary>
public sealed record MoTaHanhDong(
    string Ma, string Ten, string MoTa, string Nhom, string KieuThoiGian,
    bool ChoPhuHuynh, bool ChoHocSinh, bool ChoGiaoVien,
    IReadOnlyList<(string Bien, string MoTa)> Bien);

/// <summary>Danh mục hành động tự gửi Zalo OA. Thêm hành động mới = thêm một dòng ở đây + một thuộc tính ở CauHinhNhacTuDong + chỗ gửi.</summary>
public static class HanhDongZalo
{
    public const string NhacBuoi = "nhac_buoi", NhacBtvn = "nhac_btvn", BaoVang = "vang", BaoTienDo = "tien_do",
        GvNhacLich = "gv_nhac_lich", GvNhacDanhGia = "gv_nhac_danh_gia";

    public const string NhomHocVien = "hoc_vien", NhomGiaoVien = "giao_vien";

    private static readonly (string, string)[] BienBuoi =
    [
        ("{lop}", "Tên lớp"), ("{ma_lop}", "Mã lớp (trống thì tên lớp)"),
        ("{gio}", "Giờ bắt đầu buổi, vd 18:00"), ("{ngay}", "Ngày học, vd 25/11/2026"), ("{thu}", "Thứ, vd Thứ Tư"),
        ("{dia_diem}", "\" Phòng: …\" (offline) hoặc \" Link học: …\" (online); trống nếu chưa có"),
        ("{giao_vien}", "Giáo viên dạy buổi đó"),
    ];

    private static readonly (string, string)[] BienHs = [("{hoc_sinh}", "Họ tên học sinh"), ("{ten}", "Tên gọi của học sinh (chữ cuối họ tên)")];

    private static readonly (string, string)[] BienGv =
    [
        ("{nguoi_nhan}", "Họ tên giáo viên / trợ giảng nhận tin"), ("{danh_xung}", "Thầy / Cô (theo hồ sơ; trống thì \"Thầy/Cô\")"),
        ("{si_so}", "Số học sinh đang học của lớp"),
    ];

    public static readonly IReadOnlyList<MoTaHanhDong> DanhSach =
    [
        new(NhacBuoi, "Nhắc lịch học", "Trước giờ học, nhắc phụ huynh / học sinh đang học của lớp (bỏ qua buổi hủy, nghỉ, em đã được duyệt báo nghỉ).",
            NhomHocVien, KieuThoiGian.TruocBuoi, true, true, false, [.. BienHs, .. BienBuoi]),
        new(NhacBtvn, "Nhắc BTVN (web học code)", "Trước giờ học buổi sau, báo em chưa làm / đã làm x/y bài BTVN giao ở buổi trước, kèm link bài. GV nhập mã bài ở \"Đánh giá học sinh\" của buổi.",
            NhomHocVien, KieuThoiGian.TruocBuoi, true, true, false,
            [.. BienHs, .. BienBuoi, ("{da_lam}", "Số bài BTVN đã làm đúng"), ("{tong_bai}", "Số bài BTVN được giao"), ("{con_lai}", "Số bài chưa xong"),
             ("{tinh_trang}", "\"chưa làm bài nào (0/5)\" / \"đã làm 2/5 bài\" / \"đã làm đủ 5/5 bài\""),
             ("{bai_chua_xong}", "Tên các bài chưa xong"), ("{link_btvn}", "Link bài đầu tiên chưa xong trên web học code")]),
        new(BaoVang, "Báo vắng học", "Ngay khi điểm danh (tay hoặc lớp online) ghi em vắng buổi học.",
            NhomHocVien, KieuThoiGian.NgayLapTuc, true, true, false, [.. BienHs, .. BienBuoi]),
        new(BaoTienDo, "Báo cáo tiến độ / nhận xét", "Ngay khi giáo viên gửi báo cáo tiến độ của học sinh.",
            NhomHocVien, KieuThoiGian.NgayLapTuc, true, true, false,
            [.. BienHs, ("{tieu_de}", "Tiêu đề báo cáo GV nhập"), ("{noi_dung}", "Nội dung báo cáo GV nhập"),
             ("{tien_do_tuan}", "\"Tuần này … làm đúng N bài mới trên web học code (tuần trước M).\" Trống nếu em không làm bài trên web học code; mẫu không có biến này thì câu tự nối cuối tin")]),
        new(GvNhacLich, "Nhắc lịch dạy", "Trước giờ học, nhắc người dạy buổi đó (giáo viên, dạy thay, trợ giảng) đã liên kết Zalo.",
            NhomGiaoVien, KieuThoiGian.TruocBuoi, false, false, true, [.. BienGv, .. BienBuoi]),
        new(GvNhacDanhGia, "Nhắc đánh giá cuối buổi", "Sau khi buổi kết thúc mà lớp chưa có đánh giá học sinh, nhắc giáo viên (không gồm trợ giảng). Hạn gửi đánh giá: 12 tiếng sau buổi.",
            NhomGiaoVien, KieuThoiGian.SauBuoi, false, false, true, [.. BienGv, .. BienBuoi, ("{han_gui}", "Hạn gửi đánh giá, vd 08:30 26/11/2026")]),
    ];

    public static MoTaHanhDong? Tim(string ma) => DanhSach.FirstOrDefault(x => x.Ma == ma);

    public static CauHinhNhac MacDinh(string ma) => ma switch
    {
        NhacBuoi => new()
        {
            TruocPhut = 120,
            MauPhuHuynh = "Trung tâm nhắc lịch học: con {hoc_sinh} có buổi học lớp {lop} lúc {gio} {thu} {ngay}.{dia_diem}",
            MauHocSinh = "Chào {hoc_sinh}! Em có buổi học lớp {lop} lúc {gio} {thu} {ngay}.{dia_diem} Nhớ vào lớp đúng giờ nhé!",
        },
        NhacBtvn => new()
        {
            TruocPhut = 24 * 60,
            MauPhuHuynh = "Bài tập về nhà của con {hoc_sinh} (lớp {lop}): {tinh_trang}. Hạn làm trước buổi học {gio} {thu} {ngay}. Con làm bài tại: {link_btvn}",
            MauHocSinh = "{hoc_sinh} ơi, BTVN lớp {lop}: em {tinh_trang}. Hạn trước buổi học {gio} {thu} {ngay}. Làm bài tại: {link_btvn}",
        },
        // Hai hành động trước đây đã bật mặc định (zalo_loai_gui): giữ bật, chỉ gửi phụ huynh như cũ.
        BaoVang => new()
        {
            Bat = true, GuiHocSinh = false,
            MauPhuHuynh = "Trung tâm thông báo: con {hoc_sinh} vắng buổi học lớp {lop} lúc {gio} {thu} {ngay}.",
            MauHocSinh = "{hoc_sinh} ơi, em đã vắng buổi học lớp {lop} lúc {gio} {ngay}. Nhớ xem lại bài và làm BTVN nhé!",
        },
        BaoTienDo => new()
        {
            Bat = true, GuiHocSinh = false,
            MauPhuHuynh = "{tieu_de}\n{noi_dung}",
            MauHocSinh = "{tieu_de}\n{noi_dung}",
        },
        GvNhacLich => new()
        {
            TruocPhut = 60, GuiPhuHuynh = false, GuiHocSinh = false,
            MauGiaoVien = "Nhắc lịch dạy: {danh_xung} {nguoi_nhan} có buổi dạy lớp {lop} lúc {gio} {thu} {ngay}.{dia_diem} Sĩ số: {si_so} học sinh.",
        },
        GvNhacDanhGia => new()
        {
            SauPhut = 30, GuiPhuHuynh = false, GuiHocSinh = false,
            MauGiaoVien = "{danh_xung} {nguoi_nhan} ơi, buổi học lớp {lop} lúc {gio} {thu} {ngay} chưa có đánh giá học sinh. Hạn gửi đánh giá: {han_gui}.",
        },
        _ => throw new ArgumentOutOfRangeException(nameof(ma), ma, "Không có hành động Zalo này"),
    };
}

/// <summary>Một tin dự kiến (xem trước) hoặc đã gửi.</summary>
public class NhacTuDongDong
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string Loai { get; set; } = "";
    public Guid BuoiHocId { get; set; }
    public DateTimeOffset NgayGioBuoi { get; set; }
    public string TenLop { get; set; } = "";
    public Guid? HocVienId { get; set; }

    /// <summary>Học viên được nhắc, hoặc giáo viên (nhắc GV).</summary>
    public string HocVien { get; set; } = "";
    public Guid? NguoiDungId { get; set; }
    public string TrangThai { get; set; } = "";
    public int SoTinGiaoVien { get; set; }

    /// <summary>Mốc giờ gửi của lần nhắc (phút trước / sau buổi).</summary>
    public int MocPhut { get; set; }
    public int SoTinPhuHuynh { get; set; }
    public int SoTinHocSinh { get; set; }
    public int? BtvnXong { get; set; }
    public int? BtvnTong { get; set; }
    public string? NoiDung { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Kết quả "Xem trước": các tin sẽ gửi nếu bây giờ tới lượt quét, không gửi thật.</summary>
public class NhacTuDongXemTruoc
{
    public DateTimeOffset BayGio { get; set; }
    public List<NhacTuDongDuKien> Tin { get; set; } = [];

    /// <summary>Lỗi khi hỏi web học code (nếu có) — BTVN sẽ thử lại ở lượt quét sau.</summary>
    public string? LoiHocCode { get; set; }

    /// <summary>Cảnh báo cấu hình (link web học code nội bộ, OA chưa kết nối…).</summary>
    public List<string> CanhBao { get; set; } = [];
}

public class NhacTuDongDuKien
{
    public string Loai { get; set; } = "";

    /// <summary>Mốc giờ gửi đang tới lượt (phút trước / sau buổi).</summary>
    public int MocPhut { get; set; }
    public DateTimeOffset NgayGioBuoi { get; set; }
    public string TenLop { get; set; } = "";
    public string HocVien { get; set; } = "";

    /// <summary>"phu_huynh" | "hoc_sinh".</summary>
    public string NguoiNhan { get; set; } = "";
    public string TenNguoiNhan { get; set; } = "";
    public bool DaLienKetZalo { get; set; }
    public string NoiDung { get; set; } = "";

    /// <summary>Buổi/học viên này đã được nhắc trước đó (lượt quét thật sẽ bỏ qua).</summary>
    public bool DaNhac { get; set; }
}

/// <summary>Học sinh trong danh sách liên kết Zalo của chính em.</summary>
public class ZaloHocSinh
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? TaiKhoanHocCode { get; set; }
    public List<string> PhuHuynhs { get; set; } = [];
    public bool DaLienKet { get; set; }
    public DateTimeOffset? LienKetLuc { get; set; }
    public string? MaLienKet { get; set; }
    public DateTimeOffset? MaHetHan { get; set; }
}
