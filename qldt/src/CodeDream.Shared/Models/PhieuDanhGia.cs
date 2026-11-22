namespace CodeDream.Shared.Models;

/// <summary>Loại phiếu đánh giá học sinh.</summary>
public static class LoaiPhieuDanhGia
{
    public const string CuoiKhoa = "cuoi_khoa";
    public const string HocThu = "hoc_thu";

    public static bool HopLe(string? v) => v is CuoiKhoa or HocThu;
    public static string Ten(string? v) => v == HocThu ? "Phiếu đánh giá học thử" : "Phiếu đánh giá cuối khoá";
}

/// <summary>
/// Phiếu đánh giá chi tiết của một học viên trong một lớp (cuối khoá hoặc học thử).
/// Nội dung là JSON {mã ô: giá trị} theo <see cref="MauPhieuDanhGia"/>, để đổi mẫu không phải đổi bảng.
/// </summary>
public class PhieuDanhGia : Base
{
    public Guid LopHocId { get; set; }
    public Guid HocVienId { get; set; }

    /// <summary>Xem <see cref="LoaiPhieuDanhGia"/>.</summary>
    public string Loai { get; set; } = LoaiPhieuDanhGia.CuoiKhoa;

    /// <summary>JSON object {mã ô: giá trị}.</summary>
    public string NoiDung { get; set; } = "{}";

    public Guid? NguoiGhiId { get; set; }
}

/// <summary>text | date | select (chỉ chọn) | combo (chọn hoặc gõ) | muc (mức Tốt/Khá...) | textarea (kèm mẫu nhanh nếu có gợi ý)</summary>
public sealed record OPhieu(string Ma, string Nhan, string Kieu = "text", bool BatBuoc = false, string? GoiYNhap = null, string[]? GoiY = null);

public sealed record NhomPhieu(string Ten, OPhieu[] O);

/// <summary>Mẫu hai loại phiếu: dùng chung cho form, kiểm tra phía server và bản in PDF.</summary>
public static class MauPhieuDanhGia
{
    public static readonly string[] DanhXung = ["Thầy", "Cô"];
    public static readonly string[] MucRenLuyen = ["Tốt", "Khá", "Trung bình", "Cần cố gắng"];

    // Các ô "cơ sở" và "khoá học phù hợp" lấy lựa chọn từ dữ liệu (danh sách cơ sở / khoá học) ở giao diện.
    public const string MaCoSo = "co_so";
    public const string MaKhoaPhuHop = "khoa_phu_hop";

    public static readonly NhomPhieu[] CuoiKhoa =
    [
        new("Thông tin chung",
        [
            new("giao_vien", "Giáo viên", BatBuoc: true),
            new("danh_xung", "Danh xưng", "select", true, "Chọn danh xưng...", DanhXung),
            new(MaCoSo, "Cơ sở", "select", true, "Chọn cơ sở..."),
            new("ma_lop", "Mã lớp", BatBuoc: true),
        ]),
        new("Thông tin học sinh",
        [
            new("ma_hv", "Mã HV"),
            new("hoc_sinh", "Học sinh", BatBuoc: true),
            new("ngay_sinh", "Ngày sinh", "date", true),
            new("truong", "Trường", BatBuoc: true),
            new("phu_huynh", "Phụ huynh", GoiYNhap: "Họ tên phụ huynh"),
            new("sdt_phu_huynh", "SĐT phụ huynh", GoiYNhap: "VD: 0912345678"),
        ]),
        new("Kết quả kiểm tra",
        [
            new("diem_kiem_tra", "Điểm kiểm tra", GoiYNhap: "VD: 200/500"),
            new("ten_bai_kiem_tra", "Tên bài kiểm tra"),
        ]),
        new("I. Quá trình học tập",
        [
            new("kien_thuc", "1.1. Kiến thức - Kĩ năng", "combo", true, "Chọn hoặc nhập đánh giá...",
            [
                "Nắm vững kiến thức của khoá, vận dụng tốt vào bài tập.",
                "Nắm được kiến thức cơ bản, cần luyện thêm các bài vận dụng.",
                "Còn hổng một số kiến thức nền, cần ôn lại.",
            ]),
            new("code_style", "1.2. Phong cách lập trình (Code Style)", "combo", true, "Chọn hoặc nhập đánh giá...",
            [
                "Code sạch, đặt tên biến rõ ràng, trình bày dễ đọc.",
                "Code chạy đúng nhưng cần đặt tên biến và căn lề gọn hơn.",
                "Code còn rối, cần rèn cách trình bày và chia nhỏ bài toán.",
            ]),
            new("debug", "1.3. Kỹ năng sửa lỗi (Debug)", "combo", true, "Chọn hoặc nhập đánh giá...",
            [
                "Tự tìm và sửa lỗi tốt, biết đọc thông báo lỗi.",
                "Sửa được lỗi đơn giản, lỗi logic còn cần gợi ý.",
                "Còn phụ thuộc giáo viên khi gặp lỗi, cần rèn thói quen tự kiểm tra.",
            ]),
        ]),
        new("II. Quá trình rèn luyện",
        [
            new("chuyen_can", "2.1.1. Chuyên cần", "muc", true),
            new("dung_gio", "2.1.2. Đi học đúng giờ", "muc", true),
            new("do_dung", "2.1.3. Chuẩn bị đồ dùng", "muc", true),
            new("noi_quy", "2.1.4. Nội quy lớp", "muc", true),
            new("btvn", "2.2.1. Bài tập về nhà", "muc", true),
            new("tap_trung", "2.2.2. Tập trung nghe giảng", "muc", true),
            new("dong_gop", "2.2.3. Đóng góp ý kiến", "muc", true),
            new("tuong_tac", "2.2.4. Tương tác & hỗ trợ", "muc", true),
        ]),
        new("III. Nhận xét chung",
        [
            new("lam_tot", "3.1. Điều con làm tốt, có tiến bộ", "textarea", true, "Nhập nhận xét chi tiết..."),
            new("can_co_gang", "3.2. Con cần cố gắng", "textarea", true, "Nhập nội dung cần cải thiện..."),
            new("dinh_huong", "3.3. Định hướng", "textarea", true, "Nhập nội dung định hướng khóa học tiếp theo con nên theo"),
        ]),
    ];

    public static readonly NhomPhieu[] HocThu =
    [
        new("1. Thông tin học sinh & Giáo viên",
        [
            new("giao_vien", "Giáo viên"),
            new("danh_xung", "Danh xưng", "select", false, "-- Chọn danh xưng --", DanhXung),
            new(MaCoSo, "Cơ sở", "select", false, "-- Chọn cơ sở --"),
            new("hoc_sinh", "Học sinh"),
            new("ngay_sinh", "Ngày sinh", "date"),
            new("truong", "Trường"),
            new("phu_huynh", "Phụ huynh"),
            new("sdt_phu_huynh", "Số điện thoại"),
        ]),
        new("2. Nhận xét của Giáo viên (Ưu điểm)",
        [
            new("uu_kien_thuc", "1.1. Kiến thức, tư duy", "textarea", false, "-- Chọn mẫu nhận xét nhanh --",
            [
                "Con tiếp thu nhanh, hiểu bài ngay trong buổi học thử.",
                "Con có tư duy logic tốt, biết chia bài toán thành các bước nhỏ.",
                "Con tò mò, chủ động đặt câu hỏi để hiểu sâu vấn đề.",
            ]),
            new("uu_ky_thuat", "1.2. Kỹ thuật lập trình", "textarea", false, "-- Chọn mẫu nhận xét nhanh --",
            [
                "Con thao tác máy tính thành thạo, gõ code nhanh và chính xác.",
                "Con tự hoàn thành được bài tập mẫu sau khi được hướng dẫn.",
                "Con biết chạy thử và kiểm tra kết quả chương trình.",
            ]),
        ]),
        new("3. Con cần cải thiện",
        [
            new("cai_kien_thuc", "2.1. Kiến thức", "textarea", false, "-- Chọn mẫu nhận xét nhanh --",
            [
                "Con cần củng cố thêm kiến thức toán nền tảng (phép chia lấy dư, số nguyên tố...).",
                "Con cần làm quen thêm với các khái niệm biến, vòng lặp, điều kiện.",
                "Con cần luyện đọc hiểu đề bài kỹ trước khi làm.",
            ]),
            new("cai_ky_nang", "2.2. Kỹ năng", "textarea", false, "-- Chọn mẫu nhận xét nhanh --",
            [
                "Con cần luyện gõ phím để thao tác nhanh hơn.",
                "Con cần rèn tính kiên nhẫn khi gặp lỗi, tự đọc thông báo lỗi.",
                "Con cần mạnh dạn hỏi khi chưa hiểu bài.",
            ]),
        ]),
        new("4. Kết luận & Đề xuất",
        [
            new(MaKhoaPhuHop, "3.1. Khóa học phù hợp", "textarea", false, "-- Chọn khóa học mẫu --"),
            new("lo_trinh", "3.2. Lộ trình dự kiến", "textarea", false, "-- Chọn lộ trình mẫu --",
            [
                "Python cơ bản (3 tháng) → Python nâng cao (3 tháng) → Thuật toán cơ bản.",
                "C++ cơ bản (3 tháng) → C++ nâng cao (3 tháng) → Ôn thi học sinh giỏi.",
                "Lập trình Scratch (2 tháng) → Python cơ bản (3 tháng).",
            ]),
        ]),
    ];

    public static NhomPhieu[] Theo(string loai) => loai == LoaiPhieuDanhGia.HocThu ? HocThu : CuoiKhoa;

    public static IEnumerable<OPhieu> TatCaO(string loai) => Theo(loai).SelectMany(n => n.O);
}
