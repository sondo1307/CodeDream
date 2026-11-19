namespace CodeDream.Shared.Dtos;

/// <summary>Nhân viên gửi góp ý / báo lỗi / đề xuất cho admin.</summary>
public class GuiGopYInput
{
    public string Loai { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public string? TrangLienQuan { get; set; }
}

/// <summary>Admin xử lý góp ý: đổi trạng thái, trả lời người gửi.</summary>
public class XuLyGopYInput
{
    public string? TrangThai { get; set; }
    public string? PhanHoi { get; set; }
}
