namespace CodeDream.Shared.Dtos;

public class ZaloTrangThai
{
    public string? AppId { get; set; }
    public bool CoAppSecret { get; set; }
    public bool CoOaSecret { get; set; }
    public bool DaKetNoi { get; set; }
    public string? OaId { get; set; }
    public string? OaTen { get; set; }
    public DateTimeOffset? TokenHetHan { get; set; }

    /// <summary>Loại thông báo (LoaiThongBao) gửi kèm qua Zalo.</summary>
    public List<string> LoaiGui { get; set; } = [];

    /// <summary>URL cần khai báo trong Zalo for Developers.</summary>
    public string CallbackUrl { get; set; } = "";
    public string WebhookUrl { get; set; } = "";

    public int SoPhuHuynhLienKet { get; set; }
    public int SoPhuHuynh { get; set; }
}

public class ZaloCauHinhInput
{
    public string? AppId { get; set; }

    /// <summary>Để trống = giữ nguyên.</summary>
    public string? AppSecret { get; set; }
    public string? OaSecret { get; set; }
    public List<string>? LoaiGui { get; set; }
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
    public string Loai { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public bool ThanhCong { get; set; }
    public string? Loi { get; set; }
}
