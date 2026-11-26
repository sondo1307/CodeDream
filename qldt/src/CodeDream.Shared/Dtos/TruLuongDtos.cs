using CodeDream.Shared.Models;

namespace CodeDream.Shared.Dtos;

// Giờ vào lớp của giáo viên và trừ lương: hợp đồng ở qldt/docs/tru-luong-gv.md.

/// <summary>Một lượt vào lớp do lớp học online gửi (A6).</summary>
public class GvVaoLopOnlineItem
{
    public string? NguoiDungId { get; set; }

    /// <summary>ISO 8601 có độ lệch; đọc dạng chuỗi để bắt buộc có độ lệch.</summary>
    public string? GioVao { get; set; }
}

/// <summary>Yêu cầu A6: POST /tich-hop/hoc-code/buoi/{id}/gv-vao-lop.</summary>
public class GvVaoLopOnlineInput
{
    public List<GvVaoLopOnlineItem>? Items { get; set; }
}

/// <summary>Khoản trừ gắn với một lượt vào lớp (rút gọn).</summary>
public class KhoanTruTomTat
{
    public Guid Id { get; set; }
    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = "";
    public string? LyDoMien { get; set; }
    /// <summary>= trạng thái ap_dung và buổi đã được trả lương (da_day / day_bu).</summary>
    public bool TinhVaoLuong { get; set; }
    /// <summary>Buổi chưa được ghi đã dạy (theo_ke_hoach): chưa trừ, chờ buổi được tính lương.</summary>
    public bool BuoiChuaDay { get; set; }
}

/// <summary>Kết quả từng dòng của A6.</summary>
public class GvVaoLopKetQua
{
    public Guid NguoiDungId { get; set; }
    public string KetQua { get; set; } = "";
    public string? LyDo { get; set; }
    public DateTimeOffset? GioVao { get; set; }
    public int? PhutMuon { get; set; }
    public string? VaiTro { get; set; }
    public KhoanTruTomTat? KhoanTru { get; set; }
}

public class GvVaoLopOnlineOutput
{
    public Guid BuoiId { get; set; }
    public List<GvVaoLopKetQua> KetQua { get; set; } = [];
}

/// <summary>Một lỗi trừ lương trên trang cấu hình (danh mục trong mã ghép cấu hình trong DB).</summary>
public class LoiTruLuongOutput
{
    public string Ma { get; set; } = "";
    public string Ten { get; set; } = "";
    public string MoTa { get; set; } = "";
    public string DonViMuc { get; set; } = "";
    public bool Bat { get; set; }
    public List<MucTruLuong> Muc { get; set; } = [];
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? NguoiSua { get; set; }
}

public class LuuLoiTruLuongInput
{
    public bool Bat { get; set; }
    public List<MucTruLuong>? Muc { get; set; }
}

/// <summary>Áp lại cấu hình hiện tại cho các buổi trong khoảng ngày (yyyy-MM-dd).</summary>
public class TinhLaiTruLuongInput
{
    public string? Tu { get; set; }
    public string? Den { get; set; }
}

public class TinhLaiTruLuongOutput
{
    public int Tao { get; set; }
    public int Sua { get; set; }
    public int Xoa { get; set; }
}

/// <summary>Thêm khoản trừ tay (Admin).</summary>
public class ThemKhoanTruInput
{
    public string? NguoiDungId { get; set; }
    /// <summary>yyyy-MM-dd.</summary>
    public string? Ngay { get; set; }
    public decimal SoTien { get; set; }
    public string? LyDo { get; set; }
    public string? LopHocId { get; set; }
    public string? BuoiHocId { get; set; }
}

public class MienKhoanTruInput
{
    public string? LyDo { get; set; }
}

/// <summary>Danh sách khoản trừ (GET /tru-luong/khoan).</summary>
public class DanhSachKhoanTru
{
    public List<KhoanTruItem> Ds { get; set; } = [];
    public decimal TongApDung { get; set; }
}

/// <summary>Một dòng báo cáo giờ vào lớp: (buổi, người).</summary>
public class DongGvVaoLop
{
    public Guid BuoiHocId { get; set; }
    public DateTimeOffset NgayGio { get; set; }
    public int ThoiLuong { get; set; }
    public Guid LopHocId { get; set; }
    public string LopTen { get; set; } = "";
    public string? MaLop { get; set; }
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = "";
    public bool LaDayThay { get; set; }
    public string VaiTro { get; set; } = VaiTroVaoLop.NguoiDay;
    public DateTimeOffset? GioVao { get; set; }
    public int? PhutMuon { get; set; }
    /// <summary>dung_gio | muon | chua_vao | chua_den_gio.</summary>
    public string TinhTrang { get; set; } = "";
    public KhoanTruTomTat? KhoanTru { get; set; }
}

public static class TinhTrangVaoLop
{
    public const string DungGio = "dung_gio";
    public const string Muon = "muon";
    public const string ChuaVao = "chua_vao";
    public const string ChuaDenGio = "chua_den_gio";
}

public class TomTatGvVaoLop
{
    public int SoLuot { get; set; }
    public int DungGio { get; set; }
    public int Muon { get; set; }
    public int ChuaVao { get; set; }
    public decimal TongTru { get; set; }
}

public class BaoCaoGvVaoLop
{
    public List<DongGvVaoLop> Ds { get; set; } = [];
    public TomTatGvVaoLop TomTat { get; set; } = new();
}

/// <summary>Một lượt vào lớp trên trang chi tiết lớp (GET /lop-hoc/{id}/gv-vao-lop).</summary>
public class GvVaoLopCuaLop
{
    public Guid BuoiHocId { get; set; }
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = "";
    public DateTimeOffset GioVao { get; set; }
    public int PhutMuon { get; set; }
    public string VaiTro { get; set; } = "";
    public KhoanTruTomTat? KhoanTru { get; set; }
    /// <summary>lop_online | thu_cong (Admin nhập tay), xem <see cref="NguonVaoLop"/>.</summary>
    public string Nguon { get; set; } = NguonVaoLop.LopOnline;
}

/// <summary>Một người dạy của buổi trong mục "Giáo viên" của điểm danh (GET /buoi-hoc/{id}/gv-vao-lop).</summary>
public class GvVaoLopBuoiItem
{
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = "";
    /// <summary>Nhãn vai trò trong buổi: "Giáo viên", "Dạy thay", "Trợ giảng", "Không dạy buổi này".</summary>
    public string VaiTroNhan { get; set; } = "";
    /// <summary>Người hưởng lương của buổi (khoản trừ vào lớp muộn chỉ áp cho người này).</summary>
    public bool HuongLuong { get; set; }
    public DateTimeOffset? GioVao { get; set; }
    public int? PhutMuon { get; set; }
    /// <summary>lop_online | thu_cong; null khi chưa vào lớp.</summary>
    public string? Nguon { get; set; }
    /// <summary>dung_gio | muon | chua_vao | chua_den_gio (xem <see cref="TinhTrangVaoLop"/>).</summary>
    public string TinhTrang { get; set; } = "";
    public KhoanTruTomTat? KhoanTru { get; set; }
}

public class GvVaoLopBuoiOutput
{
    public List<GvVaoLopBuoiItem> Ds { get; set; } = [];
    /// <summary>Người xem được nhập / sửa / xoá giờ vào (chỉ Admin).</summary>
    public bool SuaDuoc { get; set; }
}

/// <summary>Admin nhập / sửa giờ vào lớp của một người dạy (PUT /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId}).</summary>
public class GhiGvVaoLopInput
{
    /// <summary>ISO 8601 có độ lệch, vd "2026-11-22T19:42:00+07:00".</summary>
    public string? GioVao { get; set; }
}
