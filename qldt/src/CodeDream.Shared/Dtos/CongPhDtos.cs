using System.ComponentModel.DataAnnotations;
using CodeDream.Shared.Models;

namespace CodeDream.Shared.Dtos;

public class DiemDanhConKetQua
{
    public ThongKeChuyenCan? ChuyenCan { get; set; }
    public List<DiemDanh> DiemDanh { get; set; } = [];
}
