using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái bản ghi bảo lưu. "Hết hạn" không lưu mà tính khi đọc (<see cref="BaoLuu.TrangThaiHieuLuc"/>).</summary>
public static class BaoLuuStatus
{
    public const string DangBaoLuu = "dang_bao_luu";
    public const string DaHocLai = "da_hoc_lai";
    public const string DaHuy = "da_huy";

    /// <summary>Chỉ là trạng thái hiệu lực (tính khi đọc) của bản ghi đang bảo lưu.</summary>
    public const string SapHetHan = "sap_het_han";
    public const string HetHan = "het_han";

    public static string Nhan(string? v) => v switch
    {
        DangBaoLuu => "Đang bảo lưu",
        DaHocLai => "Đã học lại",
        DaHuy => "Đã huỷ",
        SapHetHan => "Sắp hết hạn",
        HetHan => "Hết hạn",
        _ => v ?? "",
    };
}

/// <summary>
/// Bảo lưu một ghi danh: chốt số buổi đã học/còn lại và số tiền học phí còn dư được giữ lại.
/// Khi học lại, số tiền này chuyển thành khoản đã đóng của ghi danh mới (thanh toán trạng thái chuyển đến / chuyển đi).
/// </summary>
public class BaoLuu : Base
{
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public Guid LopHocId { get; set; }

    public DateOnly NgayBatDau { get; set; }
    public DateOnly HanBaoLuu { get; set; }
    public string LyDo { get; set; } = "";

    public int TongSoBuoi { get; set; }
    public int SoBuoiDaHoc { get; set; }
    public int SoBuoiConLai { get; set; }

    /// <summary>Học phí khoá lúc bảo lưu và số đã đóng ròng (thu − hoàn ± chuyển) của ghi danh (ảnh chụp để đối chiếu).</summary>
    public decimal HocPhi { get; set; }
    public decimal DaDongRong { get; set; }

    /// <summary>Số tiền hệ thống gợi ý (= đã đóng ròng − giá trị các buổi đã học, không âm).</summary>
    public decimal SoTienGoiY { get; set; }

    /// <summary>Số tiền được bảo lưu (mặc định bằng gợi ý; người có quyền học phí sửa được).</summary>
    public decimal SoTienBaoLuu { get; set; }

    public string TrangThai { get; set; } = BaoLuuStatus.DangBaoLuu;
    public string? GhiChu { get; set; }

    public Guid? NguoiTaoId { get; set; }
    public Guid? NguoiXuLyId { get; set; }
    public DateTimeOffset? KetThucLuc { get; set; }

    /// <summary>Lớp học lại (có thể chính lớp cũ) và ghi danh mới tạo khi học lại sang lớp khác.</summary>
    public Guid? LopMoiId { get; set; }
    public Guid? GhiDanhMoiId { get; set; }

    /// <summary>Đã nhắc quản lý bảo lưu sắp hết hạn (thông báo trong app) lúc nào; null = chưa nhắc.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTimeOffset? DaNhacHetHanLuc { get; set; }

    /// <summary>Trạng thái hiệu lực theo ngày <paramref name="homNay"/>: đang bảo lưu → sắp hết hạn / hết hạn.</summary>
    public string TrangThaiHieuLuc(DateOnly homNay, int nhacTruocNgay)
    {
        if (TrangThai != BaoLuuStatus.DangBaoLuu) return TrangThai;
        if (HanBaoLuu < homNay) return BaoLuuStatus.HetHan;
        if (HanBaoLuu.DayNumber - homNay.DayNumber <= nhacTruocNgay) return BaoLuuStatus.SapHetHan;
        return BaoLuuStatus.DangBaoLuu;
    }
}

/// <summary>Trạng thái chăm sóc tái tục của một ghi danh sắp/vừa kết thúc.</summary>
public static class ChamSocStatus
{
    public const string ChuaLienHe = "chua_lien_he";
    public const string DaLienHe = "da_lien_he";
    public const string Hen = "hen";
    public const string KhongTaiTuc = "khong_tai_tuc";
    public const string DaTaiTuc = "da_tai_tuc";

    public static readonly string[] TatCa = [ChuaLienHe, DaLienHe, Hen, KhongTaiTuc, DaTaiTuc];

    public static bool HopLe(string? v) => TatCa.Contains(v);

    public static string Nhan(string? v) => v switch
    {
        ChuaLienHe => "Chưa liên hệ",
        DaLienHe => "Đã liên hệ",
        Hen => "Hẹn",
        KhongTaiTuc => "Không tái tục",
        DaTaiTuc => "Đã tái tục",
        _ => v ?? "",
    };
}

/// <summary>Theo dõi chăm sóc tái tục cho một ghi danh (mỗi ghi danh tối đa một dòng).</summary>
public class ChamSocTaiTuc : Base
{
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public Guid LopHocId { get; set; }

    public string TrangThai { get; set; } = ChamSocStatus.ChuaLienHe;
    public DateOnly? NgayHen { get; set; }
    public string? LyDo { get; set; }
    public string? GhiChu { get; set; }

    /// <summary>Ghi danh mới tạo khi tái tục.</summary>
    public Guid? GhiDanhMoiId { get; set; }

    public Guid? NguoiCapNhatId { get; set; }
    public DateTimeOffset? LienHeLuc { get; set; }
}
