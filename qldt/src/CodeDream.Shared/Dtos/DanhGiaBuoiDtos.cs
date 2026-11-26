namespace CodeDream.Shared.Dtos;

/// <summary>Các ô đánh giá của một học viên trong một buổi (6 mục theo mẫu của trung tâm).</summary>
public class DanhGiaBuoiNoiDung
{
    /// <summary>Giờ vào học "HH:mm" (giờ Việt Nam); null = chưa ghi.</summary>
    public string? GioVao { get; set; }
    public string? BtvnBuoiTruoc { get; set; }
    public string? DanhGiaBuoiHoc { get; set; }
    public string? NoiDungBuoiHoc { get; set; }
    public string? Btvn { get; set; }
    public string? NoiDungBuoiToi { get; set; }
    public string? GhiChuCskh { get; set; }
}

/// <summary>Một dòng trong bảng đánh giá buổi học.</summary>
public class DanhGiaBuoiHv : DanhGiaBuoiNoiDung
{
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";

    /// <summary>Trạng thái điểm danh của buổi này; null = chưa điểm danh.</summary>
    public string? TrangThaiDiemDanh { get; set; }

    /// <summary>BTVN đã giao ở buổi trước (để nhận xét mục 1).</summary>
    public string? BtvnDaGiao { get; set; }

    public bool DaLuu { get; set; }
}

/// <summary>Bảng đánh giá của một buổi học.</summary>
public class DanhGiaBuoiKetQua
{
    public Guid BuoiHocId { get; set; }
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public string? MaLop { get; set; }
    public string? GiaoVien { get; set; }
    public DateTimeOffset NgayGio { get; set; }

    /// <summary>Hạn gửi đánh giá: 12 tiếng sau khi buổi học kết thúc (Nội quy mục 5).</summary>
    public DateTimeOffset HanGui { get; set; }

    /// <summary>Lần đầu lưu đánh giá của buổi; null = chưa đánh giá.</summary>
    public DateTimeOffset? LanDauLuu { get; set; }

    public List<DanhGiaBuoiHv> Items { get; set; } = [];

    /// <summary>BTVN trên web học code giao ở buổi này (mã bài), dùng để nhắc tự động trước buổi sau.</summary>
    public List<string> BtvnHocCode { get; set; } = [];
}

public class LuuDanhGiaBuoiItem : DanhGiaBuoiNoiDung
{
    public string? HocVienId { get; set; }
}

public class LuuDanhGiaBuoiInput
{
    public List<LuuDanhGiaBuoiItem>? Items { get; set; }

    /// <summary>null = giữ nguyên; rỗng = bỏ giao BTVN trên web học code.</summary>
    public List<string>? BtvnHocCode { get; set; }
}
