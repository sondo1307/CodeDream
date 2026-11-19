namespace CodeDream.Shared.Dtos;

/// <summary>Lớp đang hoạt động (sắp mở / đang học) trong bảng phân bổ quản lý.</summary>
public class LopPhanBo
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public string? MaLop { get; set; }
    public string TrangThai { get; set; } = "";
    public string? KhoaHoc { get; set; }
    public string? KhoaHocMau { get; set; }
    public string? GiaoVien { get; set; }
}

public class TaiQuanLy
{
    public Guid QuanLyId { get; set; }
    public string HoTen { get; set; } = "";
    public int SoLop => Lops.Count;
    public List<LopPhanBo> Lops { get; set; } = [];
}

public class PhanBoQuanLy
{
    public int SoLopToiDa { get; set; }
    public List<TaiQuanLy> QuanLys { get; set; } = [];
    public List<LopPhanBo> ChuaGan { get; set; } = [];

    /// <summary>Số quản lý cần thêm để không ai vượt <see cref="SoLopToiDa"/>.</summary>
    public int CanThemQl { get; set; }
}

/// <summary>Một lần chuyển lớp sang quản lý khác (gợi ý chia đều hoặc áp dụng).</summary>
public class ChuyenLopQl
{
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public Guid? TuQuanLyId { get; set; }
    public string? TuTen { get; set; }
    public Guid DenQuanLyId { get; set; }
    public string DenTen { get; set; } = "";
}

public class DatSoLopToiDaInput
{
    public int SoLop { get; set; }
}

public class GanQuanLyInput
{
    /// <summary>Rỗng = bỏ quản lý của lớp.</summary>
    public string? QuanLyId { get; set; }
}

public class ApDungChiaDeuInput
{
    public List<ChuyenLopQl>? Chuyen { get; set; }
}
