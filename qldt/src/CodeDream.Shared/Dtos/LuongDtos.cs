using CodeDream.Shared.Models;

namespace CodeDream.Shared.Dtos;

/// <summary>Một buổi đã dạy, quy cho giáo viên hiệu lực (dạy thay nếu có).</summary>
public class BuoiDayItem
{
    public string BuoiId { get; set; } = "";
    public DateTimeOffset NgayGio { get; set; }
    public string LopId { get; set; } = "";
    public string LopTen { get; set; } = "";
    public string KhoaTen { get; set; } = "";
    public string Mon { get; set; } = "";
    public string CapDo { get; set; } = "";
    public string Phong { get; set; } = "";
    public int ThoiLuong { get; set; }
    public string TrangThai { get; set; } = "";
    public bool LaDayThay { get; set; }
}

/// <summary>Tổng kết buổi dạy &amp; lương của một giáo viên trong tháng.</summary>
public class LuongGiaoVien
{
    public string GiaoVienId { get; set; } = "";
    public string GiaoVienTen { get; set; } = "";
    public double LuongMoiBuoi { get; set; }
    public string BacTen { get; set; } = "";
    /// <summary>gio | buoi: đơn vị của LuongMoiBuoi.</summary>
    public string DonViLuong { get; set; } = "buoi";
    public int SoBuoiDay { get; set; }
    public int SoBuoiDayThay { get; set; }
    public int TongPhut { get; set; }
    public double LuongThucNhan { get; set; }
    public List<BuoiDayItem>? ChiTiet { get; set; }
    /// <summary>Số lượng tính lương × đơn giá (trước khi trừ). LuongThucNhan = LuongTruocTru − TongTru.</summary>
    public double LuongTruocTru { get; set; }
    /// <summary>Tổng các khoản trừ tính vào lương tháng này (áp dụng, buổi không hủy).</summary>
    public double TongTru { get; set; }
    /// <summary>Mọi khoản trừ trong tháng (cả khoản đã miễn, để hiện); null khi không có.</summary>
    public List<KhoanTruItem>? KhoanTru { get; set; }
}

/// <summary>Một dòng cơ sở tính lương (buổi dạy hoặc lead chốt).</summary>
public class ChiTietLuong
{
    public DateTimeOffset Ngay { get; set; }
    public string MoTa { get; set; } = "";
}

/// <summary>Lương tháng của một nhân viên hưởng lương biến động (GV/Sale).</summary>
public class LuongNhanVien
{
    public string NguoiDungId { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string VaiTro { get; set; } = "";
    public string DonVi { get; set; } = "";
    public double SoLuong { get; set; }
    public double DonGia { get; set; }
    /// <summary>Lương thực nhận (sau trừ).</summary>
    public double Luong { get; set; }
    public List<ChiTietLuong>? ChiTiet { get; set; }
    public double LuongTruocTru { get; set; }
    public double TongTru { get; set; }
    public List<KhoanTruItem>? KhoanTru { get; set; }
}

/// <summary>Một khoản phạt / trừ lương (qldt/docs/tru-luong-gv.md §6).</summary>
public class KhoanTruItem
{
    public Guid Id { get; set; }
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = "";
    public DateTimeOffset Ngay { get; set; }
    public Guid? LopHocId { get; set; }
    public string? TenLop { get; set; }
    public Guid? BuoiHocId { get; set; }
    public string MaLoi { get; set; } = "";
    public string TenLoi { get; set; } = "";
    public string LyDo { get; set; } = "";
    public int? SoPhut { get; set; }
    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = "";
    public string Nguon { get; set; } = "";
    /// <summary>Buổi đã hủy / bị xoá → không tính vào lương.</summary>
    public bool BuoiHuy { get; set; }
    public string? NguoiMien { get; set; }
    public DateTimeOffset? NgayMien { get; set; }
    public string? LyDoMien { get; set; }
    /// <summary>= trạng thái ap_dung và (không gắn buổi, hoặc buổi đã được trả lương: da_day / day_bu, chưa xoá).</summary>
    public bool TinhVaoLuong { get; set; }
    /// <summary>Buổi còn theo_ke_hoach (chưa ghi đã dạy nên chưa có lương buổi): khoản chờ, chưa trừ.</summary>
    public bool BuoiChuaDay { get; set; }
}

/// <summary>Một lần vào lớp của chính GV (Lương của tôi).</summary>
public class GioVaoLopCuaToi
{
    public string BuoiHocId { get; set; } = "";
    public DateTimeOffset NgayGio { get; set; }
    public string LopTen { get; set; } = "";
    /// <summary>null = chưa vào lớp (buổi online đã bắt đầu, mình hưởng lương).</summary>
    public DateTimeOffset? GioVao { get; set; }
    public int? PhutMuon { get; set; }
}

// Thứ tự trường theo khóa của fiber.Map (Go sắp xếp alphabet).

public class BaoCaoLuongGv
{
    public DateTimeOffset Den { get; set; }
    public List<LuongGiaoVien>? Ds { get; set; }
    public string Thang { get; set; } = "";
    public DateTimeOffset Tu { get; set; }
}

public class BangLuongNhanVien
{
    public List<LuongNhanVien>? Ds { get; set; }
    public string Thang { get; set; } = "";
}

public class LuongCuaToi
{
    public LuongNhanVien? Luong { get; set; }
    public string Thang { get; set; } = "";
    public XacNhanLuong? XacNhan { get; set; }
    /// <summary>Giờ vào lớp online của mình trong tháng; null khi không có buổi online.</summary>
    public List<GioVaoLopCuaToi>? GioVaoLop { get; set; }
}

public class HopThuPhanHoi
{
    public long ChuaXem { get; set; }
    public List<XacNhanLuong> Ds { get; set; } = [];
}

public class XacNhanLuongInput
{
    public string? Thang { get; set; }
}

public class PhanHoiLuongInput
{
    public string? Thang { get; set; }
    public string? NoiDung { get; set; }
}

/// <summary>Nhân sự/quản lý báo đã sửa hoặc đóng ticket phản hồi lương.</summary>
public class XuLyPhanHoiLuongInput
{
    public string? GhiChu { get; set; }
}

public class CapNhatDonGiaInput
{
    public decimal LuongMoiBuoi { get; set; }
}
