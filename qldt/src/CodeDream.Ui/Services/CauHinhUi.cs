namespace CodeDream.Ui.Services;

/// <summary>Cấu hình giao diện theo thương hiệu (CodeDream / DeepCode), nạp lúc khởi động app
/// từ wwwroot/appsettings.json (DeepCode: appsettings.DeepCode.json).</summary>
public sealed class CauHinhUi(string hocCodeUrl, string tenThuongHieu = CauHinhUi.TenMacDinh, string tenNgan = CauHinhUi.TenNganMacDinh)
{
    public const string HocCodeUrlMacDinh = "http://localhost:3100";
    public const string TenMacDinh = "Code Dream";
    public const string TenNganMacDinh = "CD";

    /// <summary>Gốc web học code, không có dấu / ở cuối (vd http://localhost:3100).</summary>
    public string HocCodeUrl { get; } =
        (string.IsNullOrWhiteSpace(hocCodeUrl) ? HocCodeUrlMacDinh : hocCodeUrl).TrimEnd('/');

    /// <summary>Tên thương hiệu hiện trên menu, trang đăng nhập, tiêu đề tab (vd "Code Dream", "DeepCode").</summary>
    public string TenThuongHieu { get; } = string.IsNullOrWhiteSpace(tenThuongHieu) ? TenMacDinh : tenThuongHieu.Trim();

    /// <summary>Tên viết tắt khi menu thu gọn (vd "CD", "DC").</summary>
    public string TenNgan { get; } = string.IsNullOrWhiteSpace(tenNgan) ? TenNganMacDinh : tenNgan.Trim();

    /// <summary>Tiêu đề tab trình duyệt.</summary>
    public string TieuDeTrang => $"{TenThuongHieu} — Quản lý Đào tạo";
}
