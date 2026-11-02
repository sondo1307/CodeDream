using System.ComponentModel.DataAnnotations;
using CodeDream.Shared.Models;

namespace CodeDream.Shared.Dtos;

public class BaoNghiInput
{
    public string? BuoiHocId { get; set; }
    public string? LyDo { get; set; }
}

public class DiemDanhConKetQua
{
    public ThongKeChuyenCan? ChuyenCan { get; set; }
    public List<DiemDanh> DiemDanh { get; set; } = [];
}

/// <summary>Nhân viên duyệt hoặc từ chối đơn báo nghỉ.</summary>
public class DuyetBaoNghiInput
{
    [Required]
    public bool? DongY { get; set; }
}
