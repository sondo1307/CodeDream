using System.ComponentModel.DataAnnotations;

namespace CodeDream.Shared.Dtos;

/// <summary>Một thư mục/file hiển thị trong kho lưu trữ.</summary>
public class MucLuuTru
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public bool LaThuMuc { get; set; }
    public Guid? ThuMucChaId { get; set; }
    public long KichThuoc { get; set; }
    public string? LoaiNoiDung { get; set; }
    public string? TenNguoiTao { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? VaoThungRacLuc { get; set; }

    /// <summary>Đường dẫn thư mục chứa (vd "Tài liệu / Giáo án"), dùng khi tìm kiếm và trong thùng rác.</summary>
    public string? NoiChua { get; set; }
}

public class MucDuongDan
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
}

/// <summary>Nội dung một thư mục (null = thư mục gốc) hoặc kết quả tìm kiếm.</summary>
public class ThuMucLuuTru
{
    public List<MucDuongDan> DuongDan { get; set; } = [];
    public List<MucLuuTru> Muc { get; set; } = [];
    public long ToiDaMoiFile { get; set; }

    /// <summary>Thư mục đang xem thuộc cây "Lớp học" của một lớp: id lớp và loại (<see cref="Models.ThuMucLop"/>).</summary>
    public Guid? LopHocId { get; set; }
    public string? ThuMucLop { get; set; }

    /// <summary>
    /// Người đang xem được tải file lên thư mục này: Admin mọi thư mục; người dạy / quản lý của lớp ở thư mục
    /// "Video + ảnh" của lớp (qua API lưu file vào thư mục lớp, chỉ ảnh / video / PDF).
    /// </summary>
    public bool DuocTaiLen { get; set; }
}

/// <summary>Kết quả lưu một file vào thư mục lớp (tự lưu file đánh giá, tải ảnh / video lớp).</summary>
public class KetQuaLuuFileLop
{
    /// <summary>Câu báo cho người dùng, vd "Đã lưu vào Lưu trữ: Lớp học / Python 1 / Đánh giá cuối giờ".</summary>
    public string ThongBao { get; set; } = "";

    public string TenFile { get; set; } = "";

    /// <summary>Đã ghi vào Lưu trữ trên máy chủ: id file và id thư mục chứa (để mở trong trang Lưu trữ).</summary>
    public Guid? TepId { get; set; }
    public Guid? ThuMucId { get; set; }

    /// <summary>Đã xếp hàng gửi lên Google Drive (gửi nền, có thể chưa xong).</summary>
    public bool DaXepHangDrive { get; set; }

    /// <summary>Cảnh báo không chặn (vd chọn Google Drive nhưng chưa cấu hình xong nên lưu tạm trên máy chủ).</summary>
    public string? CanhBao { get; set; }
}

/// <summary>Thư mục lớp trong Lưu trữ trên máy chủ (tạo nếu chưa có).</summary>
public class ThuMucLopDto
{
    public Guid ThuMucLopId { get; set; }

    /// <summary>Mã thư mục con (<see cref="Models.ThuMucLop"/>) → id thư mục.</summary>
    public Dictionary<string, Guid> ThuMucCon { get; set; } = [];
}

/// <summary>Cấu hình nơi lưu file đánh giá / file lớp (chỉ Admin). Không bao giờ chứa khoá bí mật.</summary>
public class CauHinhLuuTruDto
{
    /// <summary>Xem <see cref="Models.CheDoLuuTru"/>.</summary>
    public string CheDo { get; set; } = Models.CheDoLuuTru.MayChu;

    /// <summary>Máy chủ đã có bản cài kho Google Drive.</summary>
    public bool CoDrive { get; set; }

    /// <summary>Google Drive đã cấu hình đủ để gửi file.</summary>
    public bool DriveSanSang { get; set; }

    /// <summary>Mô tả trạng thái Google Drive (vd email tài khoản dịch vụ, hoặc việc còn thiếu).</summary>
    public string? DriveMoTa { get; set; }

    /// <summary>Folder id thư mục gốc trên Google Drive (công khai, không phải bí mật).</summary>
    public string? DriveThuMucGoc { get; set; }

    /// <summary>Email tài khoản dịch vụ đọc từ file khoá đã lưu (có = đã tải file khoá lên). Không bao giờ trả khoá.</summary>
    public string? DriveEmail { get; set; }

    /// <summary>Số file / việc đang chờ gửi lên Google Drive, và số đã dừng vì lỗi (cần Admin "Gửi lại").</summary>
    public int DriveSoCho { get; set; }
    public int DriveSoLoi { get; set; }
}

public class LuuCauHinhLuuTruInput
{
    [Required(AllowEmptyStrings = false)]
    public string CheDo { get; set; } = "";
}

/// <summary>
/// Lưu cấu hình Google Drive (Admin). <see cref="ThuMucGoc"/>: folder id hoặc cả link thư mục.
/// <see cref="KhoaJson"/>: nội dung file khoá JSON mới (null = giữ khoá đã lưu); chỉ gửi lên, không bao giờ trả về.
/// </summary>
public class LuuCauHinhDriveInput
{
    [MaxLength(500)]
    public string? ThuMucGoc { get; set; }

    [MaxLength(20000)]
    public string? KhoaJson { get; set; }

    /// <summary>Xoá khoá đã lưu (tắt Google Drive).</summary>
    public bool XoaKhoa { get; set; }
}

/// <summary>Một file / việc trong hàng đợi gửi Google Drive chưa gửi xong (cho Admin xem và "Gửi lại").</summary>
public class MucHangDoiDrive
{
    public Guid Id { get; set; }

    /// <summary>Models.LoaiViecKhoNgoai: luu_file | doi_ten_lop.</summary>
    public string Loai { get; set; } = "";
    public string? TenFile { get; set; }
    public Guid LopHocId { get; set; }
    public string? TenLop { get; set; }

    /// <summary>Tên thư mục con (vd "Đánh giá cuối giờ").</summary>
    public string? ThuMuc { get; set; }
    public long KichThuoc { get; set; }

    /// <summary>Models.TrangThaiHangDoi: cho | loi.</summary>
    public string TrangThai { get; set; } = "";
    public int SoLanThu { get; set; }
    public DateTimeOffset LanThuTiep { get; set; }
    public string? LoiCuoi { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Lưu phiếu đánh giá thành PDF vào thư mục lớp; tên thương hiệu in ở đầu phiếu (mỗi web một thương hiệu).</summary>
public class LuuFilePhieuInput
{
    [MaxLength(100)]
    public string? TenThuongHieu { get; set; }
}

/// <summary>Thư mục để chọn nơi chuyển tới.</summary>
public class ThuMucChon
{
    public Guid Id { get; set; }
    public string DuongDan { get; set; } = "";
}

public class TaoThuMucInput
{
    [Required(AllowEmptyStrings = false), MaxLength(255)]
    public string Ten { get; set; } = "";
    public Guid? ThuMucChaId { get; set; }
}

public class DoiTenInput
{
    [Required(AllowEmptyStrings = false), MaxLength(255)]
    public string Ten { get; set; } = "";
}

/// <summary>Chuyển tới thư mục khác (null = thư mục gốc).</summary>
public class DiChuyenInput
{
    public Guid? ThuMucChaId { get; set; }
}
