using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái điểm danh (SRS FR-DD-01).</summary>
public static class DiemDanhStatus
{
    public const string CoMat = "co_mat";
    public const string Vang = "vang";
    public const string Tre = "tre";
    public const string CoPhep = "co_phep"; // vắng có phép (báo nghỉ)
}

/// <summary>
/// Ghi chú chuẩn của dòng điểm danh do lớp học online (hoc-online) ghi qua API tích hợp.
/// Ghi chú khớp đúng mẫu của trạng thái là dấu nhận biết dòng "của lớp online"; người sửa trạng thái/ghi chú thì dòng thành "do người ghi".
/// </summary>
public static class GhiChuLopOnline
{
    public const string CoMat = "Có mặt (lớp online)";
    public const string Vang = "Không vào lớp (lớp online)";
    public const string CoPhep = "Có phép (lớp online)";

    public static string Muon(int phut) => $"Muộn {phut} phút (lớp online)";

    private static readonly System.Text.RegularExpressions.Regex MauMuon = new(@"^Muộn [0-9]+ phút \(lớp online\)$");

    /// <summary>Dòng (trạng thái, ghi chú) có phải do lớp online ghi.</summary>
    public static bool La(string? trangThai, string? ghiChu) => trangThai switch
    {
        DiemDanhStatus.CoMat => ghiChu == CoMat,
        DiemDanhStatus.Tre => ghiChu is not null && MauMuon.IsMatch(ghiChu),
        DiemDanhStatus.Vang => ghiChu == Vang,
        DiemDanhStatus.CoPhep => ghiChu == CoPhep,
        _ => false,
    };
}

/// <summary>Điểm danh một học viên trong một buổi (SRS mục 6).</summary>
public class DiemDanh : Base
{
    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public string TrangThai { get; set; } = DiemDanhStatus.CoMat;
    public string? GhiChu { get; set; }
    public DateTimeOffset? GioVao { get; set; }
}

/// <summary>Phương thức thanh toán (SRS FR-TC-03).</summary>
public static class PhuongThucTT
{
    public const string TienMat = "tien_mat";
    public const string ChuyenKhoan = "chuyen_khoan";
    public const string Online = "online";

    /// <summary>Chuyển tiền bảo lưu giữa hai ghi danh (không phải tiền thu mới).</summary>
    public const string BaoLuu = "bao_luu";
}

/// <summary>Trạng thái thanh toán (SRS FR-TC-03).</summary>
public static class ThanhToanStatus
{
    public const string DaThanhToan = "da_thanh_toan";
    public const string ChoXuLy = "cho_xu_ly";
    public const string Hoan = "hoan";

    /// <summary>Tiền bảo lưu chuyển khỏi ghi danh cũ khi học lại (giảm số đã đóng ròng, không phải hoàn tiền).</summary>
    public const string ChuyenDi = "chuyen_di";

    /// <summary>Tiền bảo lưu chuyển vào ghi danh mới khi học lại (tính là đã đóng, không phải doanh thu mới).</summary>
    public const string ChuyenDen = "chuyen_den";
}

/// <summary>Ghi nhận thu học phí theo ghi danh (SRS mục 6).</summary>
public class ThanhToan : Base
{
    public Guid GhiDanhId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GhiDanh? GhiDanh { get; set; }

    public decimal SoTien { get; set; }
    public DateTimeOffset Ngay { get; set; }
    public string PhuongThuc { get; set; } = "";
    public string TrangThai { get; set; } = ThanhToanStatus.DaThanhToan;

    /// <summary>Mã CK/online để đối soát.</summary>
    public string? MaGiaoDich { get; set; }

    public string? GhiChu { get; set; }

    /// <summary>Nhân viên thu.</summary>
    public Guid? NguoiThuId { get; set; }
}

/// <summary>Loại mục đánh giá.</summary>
public static class LoaiDanhGia
{
    public const string BaiTap = "bai_tap";
    public const string DuAn = "du_an";
    public const string NhanXet = "nhan_xet";
    public const string SanPham = "san_pham";
}

/// <summary>Bài tập, dự án, nhận xét, điểm, sản phẩm học viên (SRS FR-DG-02/03/04, mục 6).</summary>
public class BaiTapDanhGia : Base
{
    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public Guid LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? BuoiHocId { get; set; }

    public string Loai { get; set; } = "";
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public decimal? Diem { get; set; }

    /// <summary>Link/ảnh sản phẩm.</summary>
    public string? Link { get; set; }

    public DateTimeOffset? HanNop { get; set; }
    public bool? DaNop { get; set; }
    public DateTimeOffset? NgayNop { get; set; }
    public Guid? GiaoVienId { get; set; }
}

/// <summary>Trạng thái đơn báo nghỉ (SRS FR-PH-06).</summary>
public static class BaoNghiStatus
{
    public const string ChoDuyet = "cho_duyet";
    public const string DaDuyet = "da_duyet";
    public const string TuChoi = "tu_choi";
}

/// <summary>Phụ huynh báo nghỉ/xin phép cho một buổi học của con.</summary>
public class DonBaoNghi : Base
{
    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public string? LyDo { get; set; }
    public string TrangThai { get; set; } = BaoNghiStatus.ChoDuyet;

    /// <summary>PH gửi.</summary>
    public Guid NguoiGuiId { get; set; }

    public Guid? NguoiDuyetId { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
}

/// <summary>
/// Trạng thái xác nhận lương của nhân viên theo tháng. Báo sai mở một ticket:
/// phan_hoi (chờ nhân sự sửa) → da_sua (chờ GV kiểm tra) → gv_dong_y (chờ đóng) → da_dong.
/// GV thấy vẫn sai thì ticket quay lại phan_hoi.
/// </summary>
public static class XacNhanStatus
{
    public const string Chua = "chua";
    public const string DaXacNhan = "da_xac_nhan";
    public const string PhanHoi = "phan_hoi";
    public const string DaSua = "da_sua";
    public const string GvDongY = "gv_dong_y";
    public const string DaDong = "da_dong";

    /// <summary>Có ticket phản hồi (đang mở hoặc đã đóng).</summary>
    public static bool LaTicket(string? v) => v is PhanHoi or DaSua or GvDongY or DaDong;

    /// <summary>Đang chờ nhân sự/quản lý làm gì đó.</summary>
    public static bool ChoNhanSu(string? v) => v is PhanHoi or GvDongY;
}

/// <summary>Hành động trong lịch sử một ticket phản hồi lương.</summary>
public static class HanhDongPhanHoiLuong
{
    public const string BaoSai = "bao_sai";
    public const string DaSua = "da_sua";
    public const string VanSai = "van_sai";
    public const string XacNhanDung = "xac_nhan_dung";
    public const string Dong = "dong";
}

/// <summary>Một bước trong ticket phản hồi lương: ai làm gì, ghi chú gì.</summary>
public class PhanHoiLuongLichSu : Base
{
    public Guid XacNhanLuongId { get; set; }
    public Guid NguoiDungId { get; set; }

    /// <summary>Tên người làm tại thời điểm ghi.</summary>
    public string TenNguoi { get; set; } = "";

    /// <summary>Xem <see cref="HanhDongPhanHoiLuong"/>.</summary>
    public string HanhDong { get; set; } = "";

    public string? NoiDung { get; set; }
}

/// <summary>Nhân viên (GV/sale) xác nhận hoặc phản hồi bảng lương tháng. Mỗi (nguoi_dung_id, thang) chỉ có 1 bản ghi.</summary>
public class XacNhanLuong : Base
{
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    /// <summary>YYYY-MM.</summary>
    public string Thang { get; set; } = "";

    public string TrangThai { get; set; } = XacNhanStatus.DaXacNhan;

    /// <summary>Lương tại thời điểm xác nhận.</summary>
    public decimal? LuongTinh { get; set; }

    /// <summary>Số buổi/lead.</summary>
    public int? SoLuong { get; set; }

    /// <summary>Nội dung phản hồi gửi admin.</summary>
    public string? NoiDung { get; set; }

    /// <summary>Admin đã xem phản hồi.</summary>
    public bool? DaXem { get; set; }

    /// <summary>Lịch sử ticket phản hồi, cũ trước mới sau.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<PhanHoiLuongLichSu>? LichSu { get; set; }
}

/// <summary>Một lỗi giám sát của giáo viên/trợ giảng. Không ảnh hưởng tới lương.</summary>
public class LoiGiamSat : Base
{
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    public Guid? BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public DateTimeOffset Ngay { get; set; }
    public string NoiDung { get; set; } = "";
    public decimal TruGioDay { get; set; }
    public decimal TruGioTichLuy { get; set; }
    public decimal TienPhat { get; set; }
    public Guid? LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    /// <summary>Tên lớp đúng như đã ghi, kể cả khi không khớp được lớp nào.</summary>
    public string? TenLop { get; set; }
    public Guid? NguoiGhiId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiGhi { get; set; }
}

/// <summary>Loại đơn xin nghỉ của giáo viên/trợ giảng.</summary>
public static class LoaiDonNghiGv
{
    public const string MotBuoi = "mot_buoi";
    public const string NhieuBuoi = "nhieu_buoi";
    public const string NghiLop = "nghi_lop";

    public static bool HopLe(string? v) => v is MotBuoi or NhieuBuoi or NghiLop;
}

/// <summary>Một giá trị cấu hình hệ thống do Admin chỉnh (khóa <see cref="CauHinhMa"/>).</summary>
public class CauHinh : Base
{
    public string Ma { get; set; } = "";
    public string GiaTri { get; set; } = "";
}

public static class CauHinhMa
{
    /// <summary>Số lớp đang hoạt động tối đa một quản lý phụ trách.</summary>
    public const string SoLopToiDaMoiQl = "so_lop_toi_da_moi_ql";
    public const int SoLopToiDaMoiQlMacDinh = 15;

    /// <summary>Cấu hình bảo lưu &amp; tái tục (JSON của CauHinhBaoLuuTaiTuc): hạn bảo lưu mặc định, ngưỡng "cần tái tục".</summary>
    public const string BaoLuuTaiTuc = "bao_luu_tai_tuc";

    // Zalo OA: thông tin app (admin nhập), token (tự cập nhật khi kết nối/làm mới), tùy chọn gửi.
    public const string ZaloAppId = "zalo_app_id";
    public const string ZaloAppSecret = "zalo_app_secret";
    public const string ZaloOaSecret = "zalo_oa_secret";
    public const string ZaloAccessToken = "zalo_access_token";
    public const string ZaloRefreshToken = "zalo_refresh_token";
    public const string ZaloHetHan = "zalo_het_han";
    public const string ZaloOaId = "zalo_oa_id";
    public const string ZaloOaTen = "zalo_oa_ten";

    /// <summary>Ảnh đại diện OA (getoa.avatar): ảnh bắt buộc của tin "Yêu cầu chia sẻ thông tin".</summary>
    public const string ZaloOaAvatar = "zalo_oa_avatar";
    public const string ZaloPkce = "zalo_pkce";

    /// <summary>Danh sách loại thông báo (LoaiThongBao) được gửi kèm qua Zalo, cách nhau dấu phẩy.</summary>
    public const string ZaloLoaiGui = "zalo_loai_gui";

    /// <summary>
    /// Cấu hình nhắc tự động (JSON của CauHinhNhacTuDong): nhắc trước buổi học, nhắc BTVN. Không đặt tiền tố zalo_
    /// để "Xóa cấu hình Zalo" không xóa mất.
    /// </summary>
    public const string NhacTuDong = "nhac_tu_dong";

    /// <summary>Chế độ lưu file đánh giá / file lớp (<see cref="CheDoLuuTru"/>); chưa có = chỉ trên máy chủ.</summary>
    public const string LuuTruCheDo = "luu_tru_che_do";

    /// <summary>Google Drive: folder id của thư mục gốc (chứa "Lớp học"), đã chia sẻ cho tài khoản dịch vụ.</summary>
    public const string DriveThuMucGoc = "drive_thu_muc_goc";

    /// <summary>
    /// Google Drive: file khoá JSON của tài khoản dịch vụ, mã hoá bằng ASP.NET Data Protection. Không bao giờ trả ra API;
    /// tên chứa "secret" để Nhật ký thao tác ẩn giá trị.
    /// </summary>
    public const string DriveKhoaSecret = "drive_khoa_secret";

    /// <summary>Google Drive: email tài khoản dịch vụ (client_email trong file khoá), để hiện cho Admin.</summary>
    public const string DriveEmail = "drive_email";
}

/// <summary>
/// Một lần nhắc tự động về một buổi học cho một học viên (phụ huynh + em) hoặc một giáo viên (qldt/docs/nhac-tu-dong.md).
/// Duy nhất theo (Loai, BuoiHocId, HocVienId) / (Loai, BuoiHocId, NguoiDungId): dòng được tạo TRƯỚC khi gửi để hai lượt quét
/// (hoặc hai máy chạy API) không gửi trùng.
/// </summary>
public class NhacTuDong : Base
{
    /// <summary>LoaiThongBao.NhacBuoi | NhacBtvn | GvNhacLich | GvNhacDanhGia.</summary>
    public string Loai { get; set; } = "";
    public Guid BuoiHocId { get; set; }
    public Guid LopHocId { get; set; }

    /// <summary>Nhắc cho học viên (và phụ huynh của em); null với nhắc giáo viên.</summary>
    public Guid? HocVienId { get; set; }

    /// <summary>Nhắc cho giáo viên / trợ giảng; null với nhắc học viên.</summary>
    public Guid? NguoiDungId { get; set; }

    /// <summary>Mốc giờ gửi (phút trước buổi, hoặc sau buổi với nhắc đánh giá): mỗi mốc nhắc một lần.</summary>
    public int MocPhut { get; set; }

    /// <summary>Xem <see cref="TrangThaiNhac"/>.</summary>
    public string TrangThai { get; set; } = TrangThaiNhac.DangGui;

    /// <summary>Số tin Zalo gửi được tới phụ huynh / học sinh / giáo viên.</summary>
    public int SoTinPhuHuynh { get; set; }
    public int SoTinHocSinh { get; set; }
    public int SoTinGiaoVien { get; set; }

    /// <summary>Riêng BTVN: số bài đã làm đúng / số bài được giao lúc nhắc.</summary>
    public int? BtvnXong { get; set; }
    public int? BtvnTong { get; set; }

    /// <summary>Nội dung gửi phụ huynh (hoặc học sinh nếu chỉ gửi học sinh), để xem lại.</summary>
    public string? NoiDung { get; set; }

    /// <summary>Lý do bỏ qua / lỗi.</summary>
    public string? GhiChu { get; set; }
}

public static class TrangThaiNhac
{
    /// <summary>Đã giữ chỗ, đang gửi (nếu còn mãi trạng thái này: máy dừng giữa chừng).</summary>
    public const string DangGui = "dang_gui";
    /// <summary>Gửi được ít nhất một tin.</summary>
    public const string DaGui = "da_gui";
    /// <summary>Không có ai nhận được (chưa liên kết Zalo, OA chưa kết nối, Zalo từ chối...).</summary>
    public const string KhongGuiDuoc = "khong_gui_duoc";
    /// <summary>Không cần gửi (vd đã làm đủ BTVN mà cấu hình bỏ qua người đã xong).</summary>
    public const string BoQua = "bo_qua";
}

/// <summary>Quy định xin nghỉ của giáo viên (Nội quy mục 2).</summary>
public static class QuyDinhNghiGv
{
    /// <summary>Phải gửi đơn trước buổi nghỉ đầu tiên ít nhất ngần này giờ.</summary>
    public const int SoGioBaoTruoc = 48;

    /// <summary>Tiền phạt mỗi đơn gửi muộn, ghi vào Giám sát khi đơn được duyệt.</summary>
    public const decimal TienPhatNopMuon = 300_000m;
}

/// <summary>Trạng thái đơn xin nghỉ của giáo viên.</summary>
public static class DonNghiGvStatus
{
    public const string ChoDuyet = "cho_duyet";
    public const string DaDuyet = "da_duyet";
    public const string TuChoi = "tu_choi";
    public const string DaHuy = "da_huy";

    public static bool HopLe(string? v) => v is ChoDuyet or DaDuyet or TuChoi or DaHuy;
}

/// <summary>Giáo viên/trợ giảng xin nghỉ một hoặc nhiều buổi, hoặc nghỉ hẳn một lớp.</summary>
public class DonXinNghiGv : Base
{
    /// <summary>Người xin nghỉ.</summary>
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    public Guid LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    /// <summary>Xem <see cref="LoaiDonNghiGv"/>.</summary>
    public string Loai { get; set; } = LoaiDonNghiGv.MotBuoi;

    /// <summary>Chỉ với nghỉ hẳn lớp: nghỉ từ ngày này.</summary>
    public DateTimeOffset? TuNgay { get; set; }

    public string LyDo { get; set; } = "";
    public string TrangThai { get; set; } = DonNghiGvStatus.ChoDuyet;
    public Guid? NguoiDuyetId { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
    public string? GhiChuDuyet { get; set; }

    /// <summary>Người dạy thay chọn khi duyệt; với nghỉ hẳn lớp là người phụ trách mới.</summary>
    public Guid? GiaoVienThayId { get; set; }

    /// <summary>Gửi chưa đủ <see cref="QuyDinhNghiGv.SoGioBaoTruoc"/> giờ trước buổi nghỉ đầu tiên.</summary>
    public bool NopMuon { get; set; }

    /// <summary>Tiền phạt người gửi đã chấp nhận khi gửi muộn; ghi vào Giám sát khi đơn được duyệt.</summary>
    public decimal TienPhat { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DonXinNghiGvBuoi>? Buois { get; set; }
}

/// <summary>Một buổi trong đơn xin nghỉ một/nhiều buổi.</summary>
public class DonXinNghiGvBuoi : Base
{
    public Guid DonId { get; set; }

    [JsonIgnore]
    public DonXinNghiGv? Don { get; set; }

    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }
}

/// <summary>Đánh giá một học viên sau một buổi học, theo mẫu "Đánh giá học sinh buổi học" của trung tâm.</summary>
public class DanhGiaBuoi : Base
{
    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    /// <summary>Giờ học viên vào học (HH:mm, giờ Việt Nam).</summary>
    public string? GioVao { get; set; }

    /// <summary>1. Nhận xét bài tập về nhà của buổi trước.</summary>
    public string? BtvnBuoiTruoc { get; set; }

    /// <summary>2. Đánh giá buổi học (thái độ, khả năng tiếp thu, mức độ hoàn thành).</summary>
    public string? DanhGiaBuoiHoc { get; set; }

    /// <summary>3. Nội dung đã học.</summary>
    public string? NoiDungBuoiHoc { get; set; }

    /// <summary>4. Bài tập về nhà giao cho buổi sau.</summary>
    public string? Btvn { get; set; }

    /// <summary>5. Dự kiến nội dung buổi tới.</summary>
    public string? NoiDungBuoiToi { get; set; }

    /// <summary>6. Ghi chú riêng của CSKH.</summary>
    public string? GhiChuCskh { get; set; }

    public Guid? NguoiGhiId { get; set; }
}

/// <summary>Kết quả học viên ở đánh giá cuối khoá.</summary>
public static class KetQuaCuoiKhoa
{
    public const string XuatSac = "xuat_sac";
    public const string Dat = "dat";
    public const string ChuaDat = "chua_dat";

    public static readonly IReadOnlyList<(string Ma, string Ten)> TatCa = [(XuatSac, "Xuất sắc"), (Dat, "Đạt"), (ChuaDat, "Chưa đạt")];

    public static bool HopLe(string? v) => TatCa.Any(t => t.Ma == v);
}

/// <summary>Đánh giá cuối khoá của một học viên trong một lớp (kết quả, điểm, nhận xét, đề xuất khoá tiếp).</summary>
public class DanhGiaCuoiKhoa : Base
{
    public Guid LopHocId { get; set; }
    public Guid HocVienId { get; set; }

    /// <summary>Xem <see cref="KetQuaCuoiKhoa"/>.</summary>
    public string? KetQua { get; set; }

    /// <summary>Thang 10.</summary>
    public decimal? Diem { get; set; }

    public string? NhanXet { get; set; }

    /// <summary>Đề xuất: khoá học tiếp theo, học lại, cần bổ trợ...</summary>
    public string? DeXuat { get; set; }

    public Guid? NguoiGhiId { get; set; }
}

/// <summary>Loại góp ý gửi admin.</summary>
public static class LoaiGopY
{
    public const string Loi = "loi";
    public const string DeXuat = "de_xuat";
    public const string Khac = "khac";

    public static readonly IReadOnlyList<(string Ma, string Ten)> TatCa = [(Loi, "Báo lỗi"), (DeXuat, "Đề xuất tính năng"), (Khac, "Góp ý khác")];

    public static bool HopLe(string? v) => TatCa.Any(t => t.Ma == v);
}

/// <summary>Trạng thái xử lý góp ý.</summary>
public static class TrangThaiGopY
{
    public const string Moi = "moi";
    public const string DangXuLy = "dang_xu_ly";
    public const string DaXong = "da_xong";
    public const string TuChoi = "tu_choi";

    public static readonly IReadOnlyList<(string Ma, string Ten)> TatCa =
        [(Moi, "Mới"), (DangXuLy, "Đang xử lý"), (DaXong, "Đã xong"), (TuChoi, "Không thực hiện")];

    public static bool HopLe(string? v) => TatCa.Any(t => t.Ma == v);
}

/// <summary>Góp ý / báo lỗi / đề xuất nhân viên gửi admin khi dùng hệ thống; admin trả lời ngay trên đó.</summary>
public class GopY : Base
{
    public Guid NguoiGuiId { get; set; }
    public string TenNguoiGui { get; set; } = "";
    public string Loai { get; set; } = LoaiGopY.Loi;
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";

    /// <summary>Trang đang dùng khi gặp vấn đề (vd /lop-hoc/...), để admin tìm lại.</summary>
    public string? TrangLienQuan { get; set; }

    public string TrangThai { get; set; } = TrangThaiGopY.Moi;
    public string? PhanHoi { get; set; }
    public Guid? NguoiXuLyId { get; set; }
    public string? TenNguoiXuLy { get; set; }
    public DateTimeOffset? XuLyLuc { get; set; }
}

/// <summary>Hành động ghi trong nhật ký thao tác.</summary>
public static class HanhDongNhatKy
{
    public const string Tao = "tao";
    public const string Sua = "sua";
    public const string Xoa = "xoa";
    /// <summary>Bản ghi đã xoá mềm được lấy lại (vd mở lại lớp khôi phục buổi học).</summary>
    public const string KhoiPhuc = "khoi_phuc";
    public const string DangNhap = "dang_nhap";
}

/// <summary>
/// Nhật ký thao tác: mỗi bản ghi bị tạo/sửa/xóa qua API (người đã đăng nhập) sinh một dòng,
/// kèm các trường thay đổi (cũ → mới). Ghi tự động trong <c>AppDb.SaveChanges</c>.
/// </summary>
public class NhatKyThaoTac : Base
{
    /// <summary>
    /// Mã thao tác: mọi dòng sinh ra từ cùng một lần thao tác (một request) dùng chung mã, để hiển thị gộp thành
    /// một mục (vd "Xoá lớp" kèm các buổi học bị xoá theo). Hai thao tác dù cùng thời điểm vẫn khác mã.
    /// </summary>
    public Guid MaThaoTac { get; set; }

    /// <summary>Tên nghiệp vụ của thao tác (vd "Đóng lớp"); null = suy ra từ dòng chính.</summary>
    public string? TenThaoTac { get; set; }

    /// <summary>Số thứ tự tăng dần do CSDL cấp: thứ tự ghi tuyệt đối, kể cả khi trùng thời điểm.</summary>
    public long Stt { get; set; }

    public Guid? NguoiDungId { get; set; }
    public string? TenNguoi { get; set; }
    public string HanhDong { get; set; } = "";

    /// <summary>Tên bảng (vd lop_hoc).</summary>
    public string Bang { get; set; } = "";

    public Guid DoiTuongId { get; set; }
    public string? TenDoiTuong { get; set; }

    /// <summary>jsonb: { "ten_truong": [cũ, mới] } (tạo: [null, mới]).</summary>
    public string? ThayDoi { get; set; }

    /// <summary>"PUT /api/v1/lop-hoc/…" — request sinh ra thay đổi.</summary>
    public string? DuongDan { get; set; }

    public string? Ip { get; set; }
}

/// <summary>Tin nhắn đã gửi (hoặc gửi lỗi) qua Zalo OA.</summary>
public class ZaloTinNhan : Base
{
    public Guid? PhuHuynhId { get; set; }

    /// <summary>Tin gửi thẳng cho học sinh (học sinh tự liên kết Zalo).</summary>
    public Guid? HocVienId { get; set; }

    /// <summary>Tin gửi cho giáo viên / trợ giảng.</summary>
    public Guid? NguoiDungId { get; set; }
    public string ZaloUserId { get; set; } = "";
    public string Loai { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public bool ThanhCong { get; set; }
    public string? Loi { get; set; }
}

/// <summary>Vai trò của người vào lớp trong buổi (lúc ghi), xem qldt/docs/tru-luong-gv.md §1.</summary>
public static class VaiTroVaoLop
{
    public const string NguoiDay = "nguoi_day";
    public const string Khac = "khac";
}

/// <summary>Nguồn của giờ vào lớp: lớp học online báo sang, hoặc Admin nhập tay (lớp offline / lớp online bị sót).</summary>
public static class NguonVaoLop
{
    public const string LopOnline = "lop_online";
    /// <summary>Admin nhập / sửa tay. Lớp học online gửi sau đó không ghi đè (giu_nguyen / nguoi_da_ghi).</summary>
    public const string ThuCong = "thu_cong";
}

/// <summary>Giờ vào lớp (lần đầu) của một người dạy trong một buổi, do lớp học online báo sang. Duy nhất theo (buổi, người).</summary>
public class GvVaoLop : Base
{
    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    public Guid LopHocId { get; set; }

    /// <summary>Lần đầu vào lớp (giữ sớm nhất).</summary>
    public DateTimeOffset GioVao { get; set; }

    /// <summary>max(0, ⌊(GioVao − NgayGio buổi)/1 phút⌋), tính lại khi giờ vào hoặc giờ buổi đổi.</summary>
    public int PhutMuon { get; set; }

    /// <summary>Xem <see cref="VaiTroVaoLop"/>.</summary>
    public string VaiTro { get; set; } = VaiTroVaoLop.NguoiDay;

    /// <summary>Nguồn ghi, xem <see cref="NguonVaoLop"/>.</summary>
    public string Nguon { get; set; } = NguonVaoLop.LopOnline;
}

/// <summary>Một mức của lỗi trừ lương: từ TuPhut tới DenPhut (gồm cả hai đầu; null = trở lên) trừ SoTien.</summary>
public class MucTruLuong
{
    public int TuPhut { get; set; }
    public int? DenPhut { get; set; }
    public decimal SoTien { get; set; }
}

/// <summary>Mã lỗi trừ lương. Danh mục cố định trong mã; DB chỉ lưu cấu hình (bật/tắt, mức) của từng mã.</summary>
public static class MaLoiTruLuong
{
    public const string VaoLopMuon = "vao_lop_muon";

    /// <summary>Khoản trừ tay (không có cấu hình, không có trong trang cấu hình).</summary>
    public const string Khac = "khac";

    public sealed record MoTaLoi(string Ma, string Ten, string MoTa, string DonViMuc);

    /// <summary>Các lỗi hiện trên trang cấu hình, theo thứ tự. Thêm lỗi mới = thêm một dòng ở đây + luật sinh khoản trừ.</summary>
    public static readonly IReadOnlyList<MoTaLoi> DanhMuc =
    [
        new(VaoLopMuon, "Vào lớp muộn", "Giáo viên vào lớp sau giờ bắt đầu buổi học (tính theo phút, từ 1 phút): giờ vào do lớp học online ghi, hoặc Admin nhập ở mục Giáo viên của điểm danh buổi.", "phút muộn"),
    ];

    public static string Ten(string ma) => DanhMuc.FirstOrDefault(x => x.Ma == ma)?.Ten ?? (ma == Khac ? "Khác" : ma);
}

/// <summary>Cấu hình một lỗi trừ lương (mỗi mã một dòng; chưa có dòng = tắt, chưa có mức).</summary>
public class LoiTruLuong : Base
{
    public string Ma { get; set; } = "";
    public bool Bat { get; set; }

    /// <summary>Các mức, tăng dần theo TuPhut, không chồng nhau.</summary>
    public List<MucTruLuong> Muc { get; set; } = [];

    public Guid? NguoiSuaId { get; set; }
}

public static class TrangThaiKhoanTru
{
    public const string ApDung = "ap_dung";
    public const string Mien = "mien";
}

public static class NguonKhoanTru
{
    public const string TuDong = "tu_dong";
    public const string ThuCong = "thu_cong";
}

/// <summary>Một khoản phạt / trừ lương của nhân viên. Số tiền là ảnh chụp lúc tạo (sửa cấu hình sau không đổi).</summary>
public class KhoanTruLuong : Base
{
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    public Guid? BuoiHocId { get; set; }
    public Guid? LopHocId { get; set; }

    /// <summary>Tên lớp lúc tạo (hiện cả khi lớp bị xoá).</summary>
    public string? TenLop { get; set; }

    /// <summary>Ngày tính vào kỳ lương: = NgayGio của buổi (tự động) hoặc ngày người tạo chọn (thủ công).</summary>
    public DateTimeOffset Ngay { get; set; }

    /// <summary>Xem <see cref="MaLoiTruLuong"/>.</summary>
    public string MaLoi { get; set; } = "";

    /// <summary>Lý do hiện cho giáo viên, vd "Vào lớp muộn 12 phút (Python tối T3, CN 22/11 19:30)".</summary>
    public string LyDo { get; set; } = "";

    /// <summary>Số phút muộn (lỗi vào lớp muộn).</summary>
    public int? SoPhut { get; set; }

    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = TrangThaiKhoanTru.ApDung;
    public string Nguon { get; set; } = NguonKhoanTru.TuDong;
    public Guid? GvVaoLopId { get; set; }
    public Guid? NguoiTaoId { get; set; }
    public Guid? NguoiMienId { get; set; }
    public DateTimeOffset? NgayMien { get; set; }
    public string? LyDoMien { get; set; }
}

/// <summary>
/// Đã trả lương tháng cho một nhân viên (người trả chuyển khoản theo mã VietQR rồi bấm "Đã thanh toán").
/// Mỗi (nguoi_dung_id, thang) chỉ một bản ghi còn sống; huỷ đánh dấu = xoá mềm. Số tiền và tài khoản nhận là ảnh chụp lúc trả.
/// </summary>
public class TraLuong : Base
{
    public Guid NguoiDungId { get; set; }

    /// <summary>YYYY-MM.</summary>
    public string Thang { get; set; } = "";

    /// <summary>Số tiền đã chuyển (đồng, làm tròn).</summary>
    public decimal SoTien { get; set; }

    public Guid? NguoiTraId { get; set; }

    /// <summary>Tên người trả lúc ghi (hiện cả khi tài khoản người trả bị xoá).</summary>
    public string TenNguoiTra { get; set; } = "";

    public DateTimeOffset NgayTra { get; set; }

    /// <summary>Nội dung chuyển khoản (không dấu) đã dùng trong mã QR.</summary>
    public string NoiDung { get; set; } = "";

    public string? NganHang { get; set; }
    public string? SoTaiKhoan { get; set; }
    public string? ChuTaiKhoan { get; set; }
}

/// <summary>Loại khoản cộng lương (thưởng / phụ cấp / điều chỉnh tăng / khác).</summary>
public static class LoaiKhoanCong
{
    public const string Thuong = "thuong";
    public const string PhuCap = "phu_cap";
    public const string DieuChinh = "dieu_chinh";
    public const string Khac = "khac";

    public static readonly (string Ma, string Ten)[] DanhMuc =
    [
        (Thuong, "Thưởng"), (PhuCap, "Phụ cấp"), (DieuChinh, "Điều chỉnh tăng"), (Khac, "Khác"),
    ];

    public static bool HopLe(string? ma) => DanhMuc.Any(x => x.Ma == ma);

    public static string Ten(string ma) => DanhMuc.FirstOrDefault(x => x.Ma == ma) is { Ten: { } t } ? t : ma;
}

/// <summary>
/// Một khoản cộng thêm vào lương tháng của nhân viên (thưởng, phụ cấp, điều chỉnh tăng) do Admin nhập ở Chi &amp; Thu → Lương giáo viên.
/// Lương thực nhận = lương theo buổi + Σ khoản cộng của tháng − Σ khoản trừ. Số tiền luôn &gt; 0 (khoản trừ là bảng riêng).
/// </summary>
public class KhoanCongLuong : Base
{
    public Guid NguoiDungId { get; set; }

    /// <summary>YYYY-MM: tháng lương được cộng.</summary>
    public string Thang { get; set; } = "";

    /// <summary>Xem <see cref="LoaiKhoanCong"/>.</summary>
    public string Loai { get; set; } = LoaiKhoanCong.Thuong;

    public string LyDo { get; set; } = "";
    public decimal SoTien { get; set; }
    public Guid? NguoiTaoId { get; set; }
}
