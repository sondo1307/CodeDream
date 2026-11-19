namespace CodeDream.Shared.Dtos;

/// <summary>Một chương trên web học code (HOC_CODE_URL, mặc định cổng 3100), lấy từ GET /api/tich-hop/qldt/chuong bên HocCode.</summary>
public class ChuongHocCode
{
    public string Id { get; set; } = "";
    /// <summary>Tên chương đã bỏ tiền tố nhóm (vd "Toán và Python · ").</summary>
    public string Ten { get; set; } = "";
    public string TenDayDu { get; set; } = "";
    public string Nhom { get; set; } = "";
    public int ThuTu { get; set; }
    public int SoBai { get; set; }
}

/// <summary>Khoá học kèm các chương web học code được mở; MucHocCode null = không giới hạn.</summary>
public class KhoaMucHocCode
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public string? Mon { get; set; }
    public bool? KichHoat { get; set; }
    public List<string>? MucHocCode { get; set; }
}

/// <summary>Dữ liệu ma trận "Quyền học code": chương (từ HocCode) × khoá học.</summary>
public class MucHocCodeDto
{
    /// <summary>null khi không lấy được danh sách chương từ web học code.</summary>
    public List<ChuongHocCode>? Chuong { get; set; }
    public string? LoiHocCode { get; set; }
    public List<KhoaMucHocCode> Khoa { get; set; } = [];
    /// <summary>Học viên được mở thêm nhóm bài riêng (ngoài quyền theo khoá), theo họ tên.</summary>
    public List<HocVienMucHocCodeThem> HocVienThem { get; set; } = [];
}

public class LuuMucHocCodeInput
{
    public List<KhoaMucHocCodeInput>? Khoa { get; set; }
}

public class KhoaMucHocCodeInput
{
    public Guid Id { get; set; }
    /// <summary>null = không giới hạn; rỗng = chưa mở chương nào.</summary>
    public List<string>? MucHocCode { get; set; }
}

/// <summary>Khoá học (rút gọn) của lớp học viên đang học.</summary>
public class KhoaRutGon
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
}

/// <summary>Quyền web học code mở thêm riêng cho một học viên (cộng vào quyền theo khoá).</summary>
public class HocVienMucHocCodeThem
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    public string TrangThai { get; set; } = "";
    /// <summary>Khoá của các lớp học viên đang học (ghi danh dang_hoc).</summary>
    public List<KhoaRutGon> Khoa { get; set; } = [];
    /// <summary>Tên nhóm bài mở thêm; rỗng = không mở thêm.</summary>
    public List<string> MucHocCodeThem { get; set; } = [];
    /// <summary>Ngày cuối được mở thêm (tính cả ngày đó); null = không hết hạn.</summary>
    public DateOnly? Han { get; set; }
    public string? GhiChu { get; set; }
    public bool HetHan { get; set; }
}

public class LuuMucHocCodeHocVienInput
{
    /// <summary>Rỗng (hoặc null) = bỏ mở thêm.</summary>
    public List<string>? MucHocCodeThem { get; set; }
    public DateOnly? Han { get; set; }
    public string? GhiChu { get; set; }
}
