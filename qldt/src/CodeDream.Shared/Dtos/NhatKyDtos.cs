using System.Text.Json;

namespace CodeDream.Shared.Dtos;

/// <summary>Một dòng nhật ký thao tác.</summary>
public class NhatKyDong
{
    public Guid Id { get; set; }
    public long Stt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? NguoiDungId { get; set; }
    public string? TenNguoi { get; set; }
    public string HanhDong { get; set; } = "";
    public string Bang { get; set; } = "";
    public Guid DoiTuongId { get; set; }
    public string? TenDoiTuong { get; set; }

    /// <summary>{ "ten_cot": [cũ, mới] }.</summary>
    public Dictionary<string, JsonElement[]>? ThayDoi { get; set; }

    public string? DuongDan { get; set; }
    public string? Ip { get; set; }
}

/// <summary>Một thao tác (một request): dòng chính + mọi thay đổi kéo theo, hiện gộp thành một mục.</summary>
public class NhatKyNhom
{
    public Guid MaThaoTac { get; set; }
    /// <summary>Tên nghiệp vụ (vd "Đóng lớp"); null = hiện theo dòng chính.</summary>
    public string? TenThaoTac { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? NguoiDungId { get; set; }
    public string? TenNguoi { get; set; }
    public string? DuongDan { get; set; }
    public string? Ip { get; set; }
    /// <summary>Dòng chính: đối tượng của thao tác (vd lớp bị đóng); các dòng còn lại là thay đổi kéo theo.</summary>
    public NhatKyDong Chinh { get; set; } = new();
    public List<NhatKyDong> KemTheo { get; set; } = [];
}

public class NhatKyTrang
{
    public List<NhatKyNhom> Nhom { get; set; } = [];
    /// <summary>Tổng số thao tác (nhóm) khớp bộ lọc.</summary>
    public long Tong { get; set; }

    /// <summary>Tên hiển thị cho các id (người, lớp, khóa, học viên, cơ sở…) xuất hiện trong trang này.</summary>
    public Dictionary<Guid, string> TenTheoId { get; set; } = [];
}

/// <summary>Nhãn tiếng Việt cho tên bảng và tên cột hay gặp trong nhật ký.</summary>
public static class NhanNhatKy
{
    public static readonly Dictionary<string, string> Bang = new()
    {
        ["vai_tro"] = "Vai trò", ["hocvien_phuhuynh"] = "Liên kết phụ huynh – học viên", ["nguoidung_vaitro"] = "Vai trò của người dùng", ["anh_qr_ngan_hang"] = "Ảnh QR ngân hàng", ["danh_gia_cuoi_khoa"] = "Đánh giá cuối khoá", ["gop_y"] = "Góp ý", ["don_xin_nghi_gv"] = "Đơn xin nghỉ GV", ["nguoi_dung"] = "Người dùng", ["hoc_vien"] = "Học viên", ["phu_huynh"] = "Phụ huynh",
        ["khoa_hoc"] = "Khóa học", ["lop_hoc"] = "Lớp học", ["buoi_hoc"] = "Buổi học", ["buoi_hoc_giao_vien"] = "GV buổi học",
        ["ghi_danh"] = "Ghi danh", ["diem_danh"] = "Điểm danh", ["thanh_toan"] = "Thanh toán", ["bai_tap_danh_gia"] = "Đánh giá",
        ["lead"] = "Lead", ["don_bao_nghi"] = "Đơn báo nghỉ HS", ["xac_nhan_luong"] = "Xác nhận lương",
        ["bac_giao_vien"] = "Bậc giáo viên", ["co_so"] = "Cơ sở", ["loi_giam_sat"] = "Lỗi giám sát",
        ["don_xin_nghi_gv"] = "Đơn nghỉ GV", ["don_xin_nghi_gv_buoi"] = "Buổi nghỉ GV", ["phan_hoi_luong_lich_su"] = "Phản hồi lương",
        ["danh_gia_buoi"] = "Đánh giá buổi", ["cau_hinh"] = "Cấu hình",
        ["tep_luu_tru"] = "Lưu trữ file",
        ["gv_vao_lop"] = "Giờ vào lớp GV", ["loi_tru_luong"] = "Cấu hình trừ lương", ["khoan_tru_luong"] = "Khoản trừ lương", ["tra_luong"] = "Trả lương", ["khoan_cong_luong"] = "Khoản cộng lương",
        ["don_tu"] = "Đơn từ", ["cot_cong_viec"] = "Cột công việc", ["the_cong_viec"] = "Thẻ công việc",
        ["bao_luu"] = "Bảo lưu", ["cham_soc_tai_tuc"] = "Chăm sóc tái tục",
    };

    public static readonly Dictionary<string, string> Cot = new()
    {
        ["ten"] = "Tên", ["ho_ten"] = "Họ tên", ["trang_thai"] = "Trạng thái", ["giao_vien_id"] = "Giáo viên",
        ["quan_ly_id"] = "Quản lý", ["tro_giang_id"] = "Trợ giảng", ["khoa_hoc_id"] = "Khóa học", ["lop_hoc_id"] = "Lớp",
        ["hoc_vien_id"] = "Học viên", ["co_so_id"] = "Cơ sở", ["ngay_gio"] = "Ngày giờ", ["thoi_luong"] = "Thời lượng (phút)",
        ["phong"] = "Phòng", ["ghi_chu"] = "Ghi chú", ["so_dien_thoai"] = "SĐT", ["email"] = "Email", ["mat_khau"] = "Mật khẩu",
        ["so_tien"] = "Số tiền", ["hoc_phi"] = "Học phí", ["lich"] = "Lịch tuần", ["ngay_bat_dau"] = "Ngày bắt đầu",
        ["ngay_ket_thuc"] = "Ngày kết thúc", ["giao_vien_thay_id"] = "GV dạy thay", ["noi_dung"] = "Nội dung", ["mau"] = "Màu",
        ["gia_tri"] = "Giá trị", ["ma"] = "Mã", ["ma_lop"] = "Mã lớp", ["si_so_toi_da"] = "Sĩ số tối đa", ["ly_do"] = "Lý do",
        ["nguoi_dung_id"] = "Người", ["so_buoi"] = "Số buổi", ["deleted_at"] = "Đã xóa lúc",
        ["kich_hoat"] = "Kích hoạt", ["quan_he"] = "Quan hệ", ["zalo_user_id"] = "Zalo", ["zalo_lien_ket_luc"] = "Liên kết Zalo lúc",
        ["zalo_ma_lien_ket"] = "Mã liên kết Zalo", ["zalo_ma_het_han"] = "Mã Zalo hết hạn", ["phuong_thuc"] = "Phương thức",
        ["loai"] = "Loại", ["thang"] = "Tháng",
    };

    public static readonly Dictionary<string, string> HanhDong = new() { ["tao"] = "Tạo", ["sua"] = "Sửa", ["xoa"] = "Xóa", ["khoi_phuc"] = "Khôi phục", ["dang_nhap"] = "Đăng nhập" };
}
