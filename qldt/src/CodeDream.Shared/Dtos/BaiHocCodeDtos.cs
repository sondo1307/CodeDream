namespace CodeDream.Shared.Dtos;

/// <summary>
/// Một bài trên web học code (GET /api/tich-hop/qldt/bai bên HocCode): chỉ tên và vị trí, không có đề / test / lời giải.
/// Dùng để chọn bài giao BTVN ở bảng đánh giá buổi học.
/// </summary>
public class BaiHocCode
{
    public string Id { get; set; } = "";
    public string TieuDe { get; set; } = "";
    /// <summary>Id chương; null = bài lẻ không thuộc chương nào.</summary>
    public string? Chuong { get; set; }
    public int ThuTu { get; set; }
    /// <summary>Số bài hiển thị như sách (vd Toán và Python đánh số liên tục qua các chương).</summary>
    public int SoHienThi { get; set; }
    /// <summary>Mã bài gốc (vd mã trên trang luyện đề), nếu có.</summary>
    public string? MaGoc { get; set; }
}

/// <summary>Danh sách bài web học code cho ô "BTVN trên web học code" (GET /buoi-hoc/{id}/bai-hoc-code).</summary>
public class BaiHocCodeChonDto
{
    /// <summary>Chương theo thứ tự (kèm nhóm); rỗng khi không tải được.</summary>
    public List<ChuongHocCode> Chuong { get; set; } = [];
    public List<BaiHocCode> Bai { get; set; } = [];
    /// <summary>Không lấy được danh sách từ web học code (vẫn gõ mã tay được).</summary>
    public string? Loi { get; set; }
    /// <summary>Khoá học của lớp.</summary>
    public string? TenKhoa { get; set; }
    /// <summary>Id các chương khoá học của lớp được học (đã mở rộng tên nhóm thành chương); null = khoá không giới hạn chương.</summary>
    public List<string>? ChuongCuaKhoa { get; set; }
}
