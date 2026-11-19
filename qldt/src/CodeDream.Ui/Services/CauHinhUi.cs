namespace CodeDream.Ui.Services;

/// <summary>Cấu hình giao diện theo thương hiệu (CodeDream / DeepCode), nạp lúc khởi động app.</summary>
public sealed class CauHinhUi(string hocCodeUrl)
{
    public const string HocCodeUrlMacDinh = "http://localhost:3100";

    /// <summary>Gốc web học code, không có dấu / ở cuối (vd http://localhost:3100).</summary>
    public string HocCodeUrl { get; } =
        (string.IsNullOrWhiteSpace(hocCodeUrl) ? HocCodeUrlMacDinh : hocCodeUrl).TrimEnd('/');
}
