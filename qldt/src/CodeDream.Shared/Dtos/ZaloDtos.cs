namespace CodeDream.Shared.Dtos;

public class ZaloTrangThai
{
    public string? AppId { get; set; }
    public bool CoAppSecret { get; set; }
    public bool CoOaSecret { get; set; }
    public bool DaKetNoi { get; set; }
    public string? OaId { get; set; }
    public string? OaTen { get; set; }

    /// <summary>Link mở trang OA để Quan tâm (https://zalo.me/{oa_id}); null khi chưa có OA ID.</summary>
    public string? LinkQuanTam { get; set; }
    public DateTimeOffset? TokenHetHan { get; set; }

    /// <summary>URL cần khai báo trong Zalo for Developers.</summary>
    public string CallbackUrl { get; set; } = "";
    public string WebhookUrl { get; set; } = "";

    public int SoPhuHuynhLienKet { get; set; }
    public int SoPhuHuynh { get; set; }
    public int SoHocSinhLienKet { get; set; }
    public int SoGiaoVienLienKet { get; set; }
}

public class ZaloCauHinhInput
{
    public string? AppId { get; set; }

    /// <summary>Để trống = giữ nguyên.</summary>
    public string? AppSecret { get; set; }
    public string? OaSecret { get; set; }
}

public class ZaloKetNoiInput
{
    /// <summary>Trang web quay về sau khi Zalo cấp quyền.</summary>
    public string? QuayVe { get; set; }
}

public class ZaloLinkKetNoi
{
    public string Url { get; set; } = "";
}

public class ZaloPhuHuynh
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? QuanHe { get; set; }
    public List<string> HocViens { get; set; } = [];
    public bool DaLienKet { get; set; }
    public DateTimeOffset? LienKetLuc { get; set; }
    public string? MaLienKet { get; set; }
    public DateTimeOffset? MaHetHan { get; set; }
}

public class ZaloMaLienKet
{
    public string Ma { get; set; } = "";
    public DateTimeOffset HetHan { get; set; }
    public string? OaTen { get; set; }

    /// <summary>Câu hướng dẫn gửi cho phụ huynh.</summary>
    public string HuongDan { get; set; } = "";
}

public class ZaloGuiThuInput
{
    public string? NoiDung { get; set; }
}

public class ZaloTinNhanDong
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? PhuHuynh { get; set; }

    /// <summary>Tin gửi thẳng cho học sinh.</summary>
    public string? HocSinh { get; set; }

    /// <summary>Tin gửi giáo viên / trợ giảng.</summary>
    public string? GiaoVien { get; set; }
    public string Loai { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public bool ThanhCong { get; set; }
    public string? Loi { get; set; }
}

/// <summary>Một người có thể nhận tin Zalo: học sinh hoặc một phụ huynh của em.</summary>
public class ZaloNguoiNhan
{
    public Guid Id { get; set; }

    /// <summary>"hoc_sinh" | "phu_huynh".</summary>
    public string Loai { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }

    /// <summary>Quan hệ của phụ huynh: bo, me, …</summary>
    public string? QuanHe { get; set; }
    public bool DaLienKet { get; set; }
    public DateTimeOffset? LienKetLuc { get; set; }
    public string? MaLienKet { get; set; }
    public DateTimeOffset? MaHetHan { get; set; }
}

/// <summary>Liên kết Zalo theo học sinh: em, bố, mẹ (và người giám hộ khác nếu có).</summary>
public class ZaloLienKetHocSinh
{
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";
    public string? TaiKhoanHocCode { get; set; }
    public List<string> Lop { get; set; } = [];
    public ZaloNguoiNhan HocSinh { get; set; } = new();
    public ZaloNguoiNhan? Bo { get; set; }
    public ZaloNguoiNhan? Me { get; set; }
    public List<ZaloNguoiNhan> Khac { get; set; } = [];
}

/// <summary>Giáo viên / trợ giảng trong bảng liên kết Zalo (QuanHe = danh xưng).</summary>
public class ZaloGiaoVien : ZaloNguoiNhan
{
    public string VaiTro { get; set; } = "";

    /// <summary>Lớp đang dạy chính / trợ giảng.</summary>
    public List<string> Lop { get; set; } = [];
}
