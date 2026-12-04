using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Các loại đơn từ (ngoài đơn xin nghỉ giáo viên đã có bảng riêng).</summary>
public static class LoaiDonTu
{
    /// <summary>Đơn xin nghỉ giáo viên — bảng don_xin_nghi_gv, chỉ dùng làm mã lọc trên trang Đơn từ.</summary>
    public const string NghiGv = "nghi_gv";
    public const string NghiNhanSu = "nghi_nhan_su";
    public const string MuonSom = "muon_som";
    public const string TamUng = "tam_ung";
    public const string MuaSam = "mua_sam";
    public const string Khac = "khac";

    /// <summary>Loại lưu ở bảng don_tu.</summary>
    public static bool HopLe(string? v) => v is NghiNhanSu or MuonSom or TamUng or MuaSam or Khac;

    /// <summary>Đơn liên quan đến tiền: không ai (kể cả Admin) tự duyệt đơn của mình.</summary>
    public static bool LienQuanTien(string? v) => v is TamUng or MuaSam;

    /// <summary>Admin duyệt mọi đơn trừ đơn tiền của chính mình; Quản lý duyệt đơn của người khác.</summary>
    public static bool DuocDuyet(bool laAdmin, bool laQuanLy, bool laNguoiTao, string? loai) =>
        !laNguoiTao ? laAdmin || laQuanLy : laAdmin && !LienQuanTien(loai);

    public static string Ten(string? v) => v switch
    {
        NghiGv => "Xin nghỉ giáo viên",
        NghiNhanSu => "Xin nghỉ nhân sự",
        MuonSom => "Xin đi muộn / về sớm",
        TamUng => "Xin tạm ứng lương",
        MuaSam => "Đề xuất mua sắm / thanh toán",
        Khac => "Đơn khác",
        _ => v ?? "",
    };
}

/// <summary>Loại nghỉ của đơn xin nghỉ nhân sự.</summary>
public static class LoaiNghiNhanSu
{
    public const string Phep = "phep";
    public const string KhongLuong = "khong_luong";
    public const string Om = "om";

    public static bool HopLe(string? v) => v is Phep or KhongLuong or Om;

    public static string Ten(string? v) => v switch { Phep => "Nghỉ phép", KhongLuong => "Nghỉ không lương", Om => "Nghỉ ốm", _ => v ?? "" };
}

/// <summary>Nghỉ cả ngày hay nửa ngày.</summary>
public static class NuaNgayNghi
{
    public const string CaNgay = "ca_ngay";
    public const string Sang = "sang";
    public const string Chieu = "chieu";

    public static bool HopLe(string? v) => v is CaNgay or Sang or Chieu;

    public static string Ten(string? v) => v switch { Sang => "Nửa ngày sáng", Chieu => "Nửa ngày chiều", _ => "Cả ngày" };
}

/// <summary>Đi muộn hay về sớm.</summary>
public static class KieuMuonSom
{
    public const string DiMuon = "di_muon";
    public const string VeSom = "ve_som";

    public static bool HopLe(string? v) => v is DiMuon or VeSom;

    public static string Ten(string? v) => v == VeSom ? "Về sớm" : "Đi muộn";
}

/// <summary>
/// Đơn từ chung của nhân sự (nghỉ, đi muộn/về sớm, tạm ứng, mua sắm, khác). Trạng thái dùng <see cref="DonNghiGvStatus"/>.
/// Các trường riêng từng loại để null khi không dùng.
/// </summary>
public class DonTu : Base
{
    /// <summary>Xem <see cref="LoaiDonTu"/>.</summary>
    public string Loai { get; set; } = LoaiDonTu.Khac;

    public Guid NguoiTaoId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiTao { get; set; }

    public string TrangThai { get; set; } = DonNghiGvStatus.ChoDuyet;

    /// <summary>Tiêu đề (đơn khác) hoặc nội dung mua sắm.</summary>
    public string? TieuDe { get; set; }

    /// <summary>Lý do / nội dung chính của đơn.</summary>
    public string LyDo { get; set; } = "";

    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }

    /// <summary>Nghỉ nhân sự: <see cref="NuaNgayNghi"/>.</summary>
    public string? NuaNgay { get; set; }

    /// <summary>Nghỉ nhân sự: <see cref="LoaiNghiNhanSu"/>.</summary>
    public string? LoaiNghi { get; set; }

    /// <summary>Đi muộn / về sớm: <see cref="KieuMuonSom"/>.</summary>
    public string? KieuGio { get; set; }

    /// <summary>Đi muộn / về sớm: giờ đến hoặc giờ về (HH:mm).</summary>
    public string? Gio { get; set; }

    /// <summary>Tạm ứng / mua sắm.</summary>
    public decimal? SoTien { get; set; }

    /// <summary>Tạm ứng: tháng lương (yyyy-MM).</summary>
    public string? Thang { get; set; }

    /// <summary>Nghỉ nhân sự: người nhận bàn giao công việc.</summary>
    public Guid? NguoiBanGiaoId { get; set; }

    /// <summary>Link / ghi chú thêm.</summary>
    public string? GhiChu { get; set; }

    public Guid? NguoiDuyetId { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
    public string? GhiChuDuyet { get; set; }
}

/// <summary>Mức ưu tiên của thẻ công việc.</summary>
public static class UuTienCongViec
{
    public const string Thap = "thap";
    public const string TrungBinh = "trung_binh";
    public const string Cao = "cao";

    public static bool HopLe(string? v) => v is Thap or TrungBinh or Cao;

    public static string Ten(string? v) => v switch { Thap => "Thấp", Cao => "Cao", _ => "Trung bình" };
}

/// <summary>Một cột trên bảng công việc chung của công ty (kanban).</summary>
public class CotCongViec : Base
{
    public string Ten { get; set; } = "";
    public int ThuTu { get; set; }

    /// <summary>Mã màu hex (#rrggbb), không bắt buộc.</summary>
    public string? Mau { get; set; }

    /// <summary>Cột "đã xong": thẻ trong cột này không bị tính quá hạn.</summary>
    public bool LaCotXong { get; set; }
}

/// <summary>Một thẻ công việc giao cho nhân sự.</summary>
public class TheCongViec : Base
{
    public string TieuDe { get; set; } = "";
    public string? MoTa { get; set; }
    public Guid CotId { get; set; }
    public int ThuTu { get; set; }
    public Guid? NguoiDuocGiaoId { get; set; }
    public DateOnly? HanChot { get; set; }
    public string UuTien { get; set; } = UuTienCongViec.TrungBinh;

    /// <summary>Nhãn ngắn (vd. "Tuyển sinh") và màu nhãn hex, không bắt buộc.</summary>
    public string? Nhan { get; set; }
    public string? MauNhan { get; set; }

    public Guid NguoiTaoId { get; set; }
}
