using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái lead trong phễu CRM (SRS FR-CRM-02/04).</summary>
public static class LeadStatus
{
    public const string Moi = "moi";
    public const string DangTuVan = "dang_tu_van";
    public const string HocThu = "hoc_thu";
    public const string Chot = "chot";
    public const string Mat = "mat";
}

/// <summary>Nguồn lead.</summary>
public static class NguonLead
{
    public const string Form = "form";
    public const string Ads = "ads";
    public const string ThuCong = "thu_cong";
    public const string Referral = "referral";

    /// <summary>Web bài test đầu vào / chatbot tư vấn tuyển sinh.</summary>
    public const string WebTest = "web_test";
}

/// <summary>Khách tiềm năng (SRS mục 6, module CRM).</summary>
public class Lead : Base
{
    public string Ten { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? Nguon { get; set; }
    public string TrangThai { get; set; } = LeadStatus.Moi;
    public string? GhiChu { get; set; }

    /// <summary>Khóa/môn quan tâm.</summary>
    public string? QuanTam { get; set; }

    public Guid? SaleId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? Sale { get; set; }

    public DateTimeOffset? LichGoiKe { get; set; }
    public DateTimeOffset? NgayChot { get; set; }

    /// <summary>Nếu lead được giới thiệu (referral) bởi phụ huynh/học viên hiện hữu.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? NguoiGioiThieuId { get; set; }

    // --- Từ web tư vấn tuyển sinh (bài test đầu vào) ---

    /// <summary>Tên phụ huynh; Ten là tên học viên.</summary>
    public string? TenPhuHuynh { get; set; }

    public int? Tuoi { get; set; }
    public string? DiaChi { get; set; }

    /// <summary>Trình độ tự khai: ngôn ngữ đã biết, đã học ở đâu...</summary>
    public string? TrinhDo { get; set; }

    /// <summary>Điểm bài test đầu vào (thang 100); null = chưa làm/bỏ qua.</summary>
    public int? DiemTest { get; set; }

    /// <summary>Chi tiết bài test (jsonb): điểm từng phần, từng câu, code đã nộp.</summary>
    public string? KetQuaTest { get; set; }

    /// <summary>Khoá web gợi ý theo tuổi + điểm test.</summary>
    public Guid? KhoaGoiYId { get; set; }

    /// <summary>Mã phiên làm bài bên web tuyển sinh, chống gửi trùng.</summary>
    public string? MaPhienTest { get; set; }
}

/// <summary>Loại &amp; trạng thái thông báo (SRS FR-PH-05).</summary>
public static class LoaiThongBao
{
    public const string Vang = "vang";
    public const string NhacPhi = "nhac_phi";
    public const string Lich = "lich";
    public const string SuKien = "su_kien";
    public const string TienDo = "tien_do";
    public const string Chung = "chung";

    /// <summary>Nhắc tự động trước buổi học (Zalo OA, qldt/docs/nhac-tu-dong.md).</summary>
    public const string NhacBuoi = "nhac_buoi";

    /// <summary>Nhắc / báo tiến độ bài tập về nhà trên web học code (Zalo OA).</summary>
    public const string NhacBtvn = "nhac_btvn";

    /// <summary>Nhắc giáo viên lịch dạy trước buổi (Zalo OA).</summary>
    public const string GvNhacLich = "gv_nhac_lich";

    /// <summary>Nhắc giáo viên gửi đánh giá học sinh sau buổi khi chưa gửi (Zalo OA).</summary>
    public const string GvNhacDanhGia = "gv_nhac_danh_gia";

    public const string ChuaDoc = "chua_doc";
    public const string DaDoc = "da_doc";
}

/// <summary>Thông báo đẩy tới người dùng (SRS mục 6).</summary>
public class ThongBao : Base
{
    public Guid NguoiNhanId { get; set; }

    [JsonIgnore]
    public NguoiDung? NguoiNhan { get; set; }

    public string Loai { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string? NoiDung { get; set; }
    public string TrangThai { get; set; } = LoaiThongBao.ChuaDoc;

    /// <summary>Payload điều hướng (deep-link), cột jsonb.</summary>
    public string? DuLieu { get; set; }

    public DateTimeOffset? NgayDoc { get; set; }
}

/// <summary>Token FCM của thiết bị người dùng (phục vụ push notification).</summary>
public class ThietBi : Base
{
    public Guid NguoiDungId { get; set; }
    public string FcmToken { get; set; } = "";

    /// <summary>ios / android.</summary>
    public string? NenTang { get; set; }
}
