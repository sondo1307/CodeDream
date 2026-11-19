namespace CodeDream.Shared.Dtos;

/// <summary>Một lần bị trùng: lớp đang chiếm khung giờ của giáo viên / phòng.</summary>
public class TrungLich
{
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public string? KhoaHocMau { get; set; }

    /// <summary>Thứ (1=T2..7=CN) và giờ của lớp bị trùng.</summary>
    public int Thu { get; set; }
    public string Gio { get; set; } = "";

    /// <summary>Số buổi trùng trong khoảng tra (0: trùng theo lịch tuần, lớp chưa sinh buổi).</summary>
    public int SoBuoi { get; set; }
    public string? Phong { get; set; }
}

public class GvTrong
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? Bac { get; set; }

    /// <summary>Số lớp sắp mở / đang học mà GV là giáo viên chính.</summary>
    public int SoLopDangDay { get; set; }

    /// <summary>Tổng số buổi dạy trong mỗi tuần của khoảng tra (trung bình), để chọn người ít tải.</summary>
    public double BuoiMoiTuan { get; set; }

    public bool Trong => Trung.Count == 0;
    public List<TrungLich> Trung { get; set; } = [];
}

public class PhongBan
{
    public string Phong { get; set; } = "";
    public List<TrungLich> Lops { get; set; } = [];
}

public class KetQuaLichTrong
{
    public List<int> Thu { get; set; } = [];
    public string GioBatDau { get; set; } = "";
    public string GioKetThuc { get; set; } = "";
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public List<GvTrong> GiaoViens { get; set; } = [];
    public List<PhongBan> PhongBan { get; set; } = [];
}
