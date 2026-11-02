namespace CodeDream.Shared.Models;

/// <summary>Đơn vị tính lương của một bậc.</summary>
public static class DonViLuong
{
    public const string Gio = "gio";
    public const string Buoi = "buoi";

    public static bool HopLe(string? v) => v is Gio or Buoi;

    public static string Nhan(string? v) => v == Buoi ? "buổi" : "giờ";
}

/// <summary>Bậc giáo viên: mọi giáo viên cùng bậc hưởng chung một đơn giá.</summary>
public class BacGiaoVien : Base
{
    public string Ten { get; set; } = "";
    public decimal DonGia { get; set; }
    public string DonVi { get; set; } = DonViLuong.Gio;
}
