namespace CodeDream.Shared.Models;

/// <summary>
/// Một mục trong kho lưu trữ file (thư mục hoặc file). Nội dung file nằm trên đĩa, ở đây chỉ có metadata.
/// Thùng rác: VaoThungRacLuc khác null. Đưa một thư mục vào thùng rác thì mọi mục con cũng được đánh dấu,
/// cùng XoaTheoId = id thư mục đó, để khôi phục cả nhóm một lần.
/// </summary>
public class TepLuuTru : Base
{
    public string Ten { get; set; } = "";

    /// <summary>Tên viết thường, bỏ dấu, để tìm kiếm không cần gõ dấu.</summary>
    public string TenKhongDau { get; set; } = "";

    public bool LaThuMuc { get; set; }
    public Guid? ThuMucChaId { get; set; }
    public long KichThuoc { get; set; }
    public string? LoaiNoiDung { get; set; }

    /// <summary>Tên file trên đĩa (sinh từ id, không lấy từ tên người dùng gửi lên). Thư mục: null.</summary>
    public string? KhoaLuu { get; set; }

    public Guid? NguoiTaoId { get; set; }
    public DateTimeOffset? VaoThungRacLuc { get; set; }

    /// <summary>Id mục người dùng bấm xóa (gốc của nhóm trong thùng rác).</summary>
    public Guid? XoaTheoId { get; set; }
}

/// <summary>
/// Cây thư mục lớp trong kho lưu file: "Lớp học" → "&lt;tên lớp&gt;" → 4 thư mục con.
/// Mã loại dùng ở <see cref="ThuMucLopKho.Loai"/> và tham số thu_muc của API lưu file vào thư mục lớp.
/// </summary>
public static class ThuMucLop
{
    /// <summary>Thư mục gốc "Lớp học" (dòng ánh xạ có LopHocId = Guid.Empty).</summary>
    public const string Goc = "goc";

    /// <summary>Thư mục "&lt;tên lớp&gt;".</summary>
    public const string Lop = "lop";

    public const string CuoiGio = "cuoi_gio";
    public const string DinhKi = "dinh_ki";
    public const string HocThu = "hoc_thu";
    public const string VideoAnh = "video_anh";

    public const string TenGoc = "Lớp học";

    /// <summary>Bốn thư mục con của mỗi lớp, theo thứ tự hiển thị.</summary>
    public static readonly string[] Con = [CuoiGio, DinhKi, HocThu, VideoAnh];

    public static bool LaThuMucCon(string? v) => v is CuoiGio or DinhKi or HocThu or VideoAnh;

    public static string Ten(string loai) => loai switch
    {
        CuoiGio => "Đánh giá cuối giờ",
        DinhKi => "Đánh giá định kì",
        HocThu => "Đánh giá học thử",
        VideoAnh => "Video + ảnh",
        Goc => TenGoc,
        _ => loai,
    };
}

/// <summary>Nơi lưu file: kho Lưu trữ trên máy chủ (bảng tep_luu_tru) hoặc kho ngoài (Google Drive).</summary>
public static class KhoLuu
{
    public const string MayChu = "may_chu";
    public const string Drive = "drive";
}

/// <summary>Chế độ lưu file đánh giá / file lớp (Admin chọn trong trang Lưu trữ).</summary>
public static class CheDoLuuTru
{
    /// <summary>Chỉ trên máy chủ (mặc định).</summary>
    public const string MayChu = "may_chu";

    /// <summary>Chỉ Google Drive (file giữ tạm trên máy chủ tới khi gửi xong).</summary>
    public const string Drive = "drive";

    /// <summary>Cả hai: máy chủ ghi ngay, Google Drive gửi nền.</summary>
    public const string CaHai = "ca_hai";

    public static readonly string[] TatCa = [MayChu, Drive, CaHai];

    public static bool HopLe(string? v) => v is MayChu or Drive or CaHai;

    public static string Ten(string? v) => v switch
    {
        Drive => "Chỉ Google Drive",
        CaHai => "Cả máy chủ và Google Drive",
        _ => "Chỉ trên máy chủ",
    };
}

/// <summary>Loại file đánh giá tự lưu, và thư mục con tương ứng của lớp.</summary>
public static class LoaiFileDanhGia
{
    /// <summary>Ảnh đánh giá cuối buổi (PNG), khoá theo id buổi học.</summary>
    public const string CuoiBuoi = "cuoi_buoi";

    /// <summary>Phiếu đánh giá cuối khoá (PDF), khoá theo id phiếu.</summary>
    public const string CuoiKhoa = "cuoi_khoa";

    /// <summary>Phiếu đánh giá học thử (PDF), khoá theo id phiếu.</summary>
    public const string HocThu = "hoc_thu";

    public static string ThuMuc(string loai) => loai switch
    {
        CuoiBuoi => ThuMucLop.CuoiGio,
        CuoiKhoa => ThuMucLop.DinhKi,
        HocThu => ThuMucLop.HocThu,
        _ => throw new ArgumentOutOfRangeException(nameof(loai), loai, "Loại file đánh giá không hợp lệ"),
    };

    /// <summary>Loại phiếu (<see cref="LoaiPhieuDanhGia"/>) → loại file đánh giá.</summary>
    public static string TuPhieu(string loaiPhieu) => loaiPhieu == LoaiPhieuDanhGia.HocThu ? HocThu : CuoiKhoa;
}

/// <summary>
/// Id thư mục đã tạo trong một kho (<see cref="KhoLuu"/>) cho cây thư mục lớp, để lần sau dùng lại đúng thư mục
/// (đổi tên lớp thì đổi tên thư mục chứ không tạo mới). Thư mục bị xoá bằng tay thì tạo lại và cập nhật dòng này.
/// </summary>
public class ThuMucLopKho : Base
{
    public string Kho { get; set; } = KhoLuu.MayChu;

    /// <summary>Lớp; Guid.Empty cho thư mục gốc "Lớp học".</summary>
    public Guid LopHocId { get; set; }

    /// <summary>Xem <see cref="ThuMucLop"/>.</summary>
    public string Loai { get; set; } = ThuMucLop.Lop;

    /// <summary>Id thư mục trong kho: id tep_luu_tru (máy chủ) hoặc file id Google Drive.</summary>
    public string MaThuMuc { get; set; } = "";

    /// <summary>Tên lớp lúc đặt tên thư mục: khác tên lớp hiện tại thì đổi tên thư mục.</summary>
    public string? TenNguon { get; set; }
}

/// <summary>
/// Hàng đợi gửi lên kho ngoài (Google Drive), giữ bền trong CSDL: một dòng là một file cần gửi (nội dung giữ tạm trên đĩa,
/// ở thư mục "hang-doi-drive" trong LUU_TRU_DIR) hoặc một việc đổi tên thư mục lớp. Dịch vụ nền gửi đi, thử lại có giãn cách;
/// gửi xong thì xoá dòng và file tạm. Lỗi vĩnh viễn / quá số lần thử thì <see cref="TrangThai"/> = loi để Admin "Gửi lại".
/// </summary>
public class HangDoiKhoNgoai : Base
{
    public string Kho { get; set; } = KhoLuu.Drive;

    /// <summary>Xem <see cref="LoaiViecKhoNgoai"/>.</summary>
    public string Loai { get; set; } = LoaiViecKhoNgoai.LuuFile;

    public Guid LopHocId { get; set; }

    /// <summary>JSON của yêu cầu lưu file vào thư mục lớp (YeuCauLuuFileLop); null với việc đổi tên lớp.</summary>
    public string? YeuCau { get; set; }

    /// <summary>File đánh giá (loại + id đánh giá): có bản mới hơn trong hàng đợi thì bản cũ bị bỏ, không gửi đè lên bản mới.</summary>
    public string? LoaiDanhGia { get; set; }
    public Guid? NguonId { get; set; }

    public string? TenFile { get; set; }

    /// <summary>Tên file tạm (sinh từ id) trong thư mục hàng đợi.</summary>
    public string? TepTam { get; set; }

    public long KichThuoc { get; set; }

    /// <summary>Xem <see cref="TrangThaiHangDoi"/>.</summary>
    public string TrangThai { get; set; } = TrangThaiHangDoi.Cho;

    public int SoLanThu { get; set; }

    /// <summary>Không gửi trước lúc này (giãn cách thử lại).</summary>
    public DateTimeOffset LanThuTiep { get; set; }

    /// <summary>Lỗi của lần thử gần nhất (tiếng Việt, không chứa bí mật).</summary>
    public string? LoiCuoi { get; set; }
}

public static class LoaiViecKhoNgoai
{
    public const string LuuFile = "luu_file";
    public const string DoiTenLop = "doi_ten_lop";
}

public static class TrangThaiHangDoi
{
    /// <summary>Đang chờ gửi (kể cả đang chờ thử lại sau lỗi tạm thời).</summary>
    public const string Cho = "cho";

    /// <summary>Đã dừng thử: lỗi vĩnh viễn hoặc quá số lần thử. Admin bấm "Gửi lại" để thử tiếp.</summary>
    public const string Loi = "loi";
}

/// <summary>
/// File đánh giá đã lưu vào một kho, khoá theo loại + id đánh giá: lưu lại cùng đánh giá thì thay đúng file cũ.
/// </summary>
public class TepDanhGiaKho : Base
{
    public string Kho { get; set; } = KhoLuu.MayChu;

    /// <summary>Xem <see cref="LoaiFileDanhGia"/>.</summary>
    public string LoaiDanhGia { get; set; } = LoaiFileDanhGia.CuoiBuoi;

    /// <summary>Id đánh giá: id buổi học (cuối buổi) hoặc id phiếu đánh giá.</summary>
    public Guid NguonId { get; set; }

    public Guid LopHocId { get; set; }

    /// <summary>Id file trong kho: id tep_luu_tru (máy chủ) hoặc file id Google Drive.</summary>
    public string MaTep { get; set; } = "";
}
