namespace CodeDream.Shared.Dtos;

public class LuuBacGiaoVienInput
{
    public string Ten { get; set; } = "";
    public decimal DonGia { get; set; }
    public string DonVi { get; set; } = "gio";
}

public class BacGiaoVienChiTiet
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public decimal DonGia { get; set; }
    public string DonVi { get; set; } = "gio";
    public int SoGiaoVien { get; set; }
}
