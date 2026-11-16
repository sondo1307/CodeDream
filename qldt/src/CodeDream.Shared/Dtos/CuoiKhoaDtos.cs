namespace CodeDream.Shared.Dtos;

/// <summary>Một dòng của bảng đánh giá cuối khoá: học viên của lớp, chuyên cần và đánh giá đã lưu.</summary>
public class DanhGiaCuoiKhoaHv
{
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";
    public string TrangThaiGhiDanh { get; set; } = "";
    /// <summary>Số buổi có mặt / trễ trên số buổi đã điểm danh của học viên.</summary>
    public int SoBuoiCoMat { get; set; }
    public int SoBuoiDiemDanh { get; set; }
    public string? KetQua { get; set; }
    public decimal? Diem { get; set; }
    public string? NhanXet { get; set; }
    public string? DeXuat { get; set; }
    public DateTimeOffset? CapNhatLuc { get; set; }
}

public class LuuDanhGiaCuoiKhoaItem
{
    public Guid HocVienId { get; set; }
    public string? KetQua { get; set; }
    public decimal? Diem { get; set; }
    public string? NhanXet { get; set; }
    public string? DeXuat { get; set; }
}

public class LuuDanhGiaCuoiKhoaInput
{
    public List<LuuDanhGiaCuoiKhoaItem>? Items { get; set; }
}

/// <summary>Kết quả đóng lớp / chuyển lớp thử sang chính thức.</summary>
public class KetQuaThaoTacLop
{
    public string ThongBao { get; set; } = "";
}
