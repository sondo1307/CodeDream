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
