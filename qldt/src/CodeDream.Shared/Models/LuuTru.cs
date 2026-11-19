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
