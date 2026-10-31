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
