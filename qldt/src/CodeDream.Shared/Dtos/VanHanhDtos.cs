namespace CodeDream.Shared.Dtos;

/// <summary>Báo cáo vận hành trung tâm theo tháng.</summary>
public class BaoCaoVanHanh
{
    public string Thang { get; set; } = "";
    public int TongBuoi { get; set; }
    public int BuoiHuy { get; set; }
    public int NghiLe { get; set; }
    public int Nghi1Buoi { get; set; }
    public int LopKetThuc { get; set; }
    public int ThayDoiGv { get; set; }
    public int ThayDoiLich { get; set; }
    public int LichBoSung { get; set; }
    public List<VanHanhTheoCoSo> TheoCoSo { get; set; } = [];
    public List<VanHanhTheoPhong> TheoPhong { get; set; } = [];
    public List<VanHanhGiaoVien> GiaoViens { get; set; } = [];
}

public class VanHanhTheoCoSo
{
    /// <summary>Rỗng ở dòng "Khác".</summary>
    public string Ma { get; set; } = "";
    public string Ten { get; set; } = "";
    public int SoBuoi { get; set; }
}

public class VanHanhTheoPhong
{
    public string Phong { get; set; } = "";
    public int SoBuoi { get; set; }
}

public class VanHanhGiaoVien
{
    public string GiaoVienId { get; set; } = "";
    public string MaNv { get; set; } = "";
    public string PhongBan { get; set; } = "";
    public string ChucVu { get; set; } = "";
    public string HoTen { get; set; } = "";
    /// <summary>giao_vien | tro_giang | rỗng nếu không giữ hai vai trò này.</summary>
    public string VaiTro { get; set; } = "";
    public int BuoiTheoTkb { get; set; }
    public double GioTheoTkb { get; set; }
    /// <summary>Tất cả lỗi giám sát trong tháng, kể cả lỗi không bị trừ giờ hay phạt tiền.</summary>
    public int SoLoi { get; set; }
    public double TruGioDay { get; set; }
    public double TruGioTichLuy { get; set; }
    /// <summary>GioTheoTkb − TruGioDay, không chặn dưới 0 (khớp bảng tính gốc).</summary>
    public double GioThucTe { get; set; }
    /// <summary>GioThucTe − TruGioTichLuy, không chặn dưới 0.</summary>
    public double GioTichLuy { get; set; }
    public double GioBasicAdvOnThi { get; set; }
    /// <summary>Giờ các buổi có dạy do người này ra đề, dù họ có dạy buổi đó hay không.</summary>
    public double GioTuRaDe { get; set; }
    public decimal TienHoTro { get; set; }
    public decimal TienPhat { get; set; }
    /// <summary>Số buổi có dạy của người này mang tình trạng Thay đổi GV.</summary>
    public int DayThay { get; set; }
}
