using System.Net;

namespace CodeDream.HocCode.LienKet;

/// <summary>
/// Chỉ nhận yêu cầu từ chính máy chủ và từ mạng riêng Tailscale; thêm máy cùng Wi‑Fi (mạng nội bộ) khi bật
/// "TruyCap:ChoCungWifi". Máy ngoài Internet luôn bị từ chối, kể cả khi web nghe ở mọi địa chỉ (0.0.0.0).
/// Tắt hẳn bộ lọc bằng "TruyCap:ChiTailscale": false.
/// </summary>
public static class LocMang
{
    // Tailscale cấp địa chỉ trong 100.64.0.0/10 (IPv4) và fd7a:115c:a1e0::/48 (IPv6).
    static readonly (IPAddress Mang, int Bit)[] Tailscale =
        [(IPAddress.Parse("100.64.0.0"), 10), (IPAddress.Parse("fd7a:115c:a1e0::"), 48)];

    // Dải địa chỉ mạng nội bộ (Wi‑Fi/LAN): 10/8, 172.16/12, 192.168/16, IPv6 fc00::/7 và fe80::/10.
    static readonly (IPAddress Mang, int Bit)[] NoiBo =
    [
        (IPAddress.Parse("10.0.0.0"), 8), (IPAddress.Parse("172.16.0.0"), 12), (IPAddress.Parse("192.168.0.0"), 16),
        (IPAddress.Parse("fc00::"), 7), (IPAddress.Parse("fe80::"), 10),
    ];

    public static bool DuocVao(IPAddress? ip, bool choCungWifi = false)
    {
        if (ip is null) return false;
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        if (IPAddress.IsLoopback(ip)) return true;
        return Tailscale.Any(t => TrongMang(ip, t.Mang, t.Bit))
            || (choCungWifi && NoiBo.Any(t => TrongMang(ip, t.Mang, t.Bit)));
    }

    /// <summary>
    /// Tailscale Funnel/serve và Cloudflare Tunnel (cloudflared) nhận yêu cầu rồi chuyển vào web qua 127.0.0.1. Hàm này tìm
    /// IP thật của người dùng để họ không bị coi là chính máy chủ. Chỉ tin header khi kết nối đến từ chính máy chủ (máy khác
    /// tự gửi header giả thì bị bỏ qua):
    /// - Funnel: có header Tailscale-Funnel-Request; IP thật là địa chỉ cuối của X-Forwarded-For (Tailscale ghi đè).
    /// - Cloudflare: có header CF-Connecting-IP (Cloudflare ghi đè giá trị người dùng tự gửi).
    /// - tailscale serve trong mạng riêng: chỉ có X-Forwarded-For (IP 100.x của máy trong tailnet).
    /// Không tìm được IP, hoặc IP chuyển tới lại là 127.0.0.1, thì trả IPAddress.None (người ngoài không rõ địa chỉ).
    /// Funnel được xét trước: người dùng Funnel tự gửi CF-Connecting-IP cũng không đổi được IP của mình.
    /// </summary>
    public static (IPAddress? Ip, NguonVao Nguon) IpThat(IPAddress? ketNoi, string? xForwardedFor, string? funnel, string? cfConnectingIp = null)
    {
        if (ketNoi is null || !IPAddress.IsLoopback(ketNoi.IsIPv4MappedToIPv6 ? ketNoi.MapToIPv4() : ketNoi))
            return (ketNoi, NguonVao.TrucTiep);
        if (!string.IsNullOrWhiteSpace(funnel)) return (KhongPhaiMayChu(DiaChiCuoi(xForwardedFor)), NguonVao.Funnel);
        if (!string.IsNullOrWhiteSpace(cfConnectingIp)) return (KhongPhaiMayChu(DiaChiCuoi(cfConnectingIp)), NguonVao.Cloudflare);
        return (DiaChiCuoi(xForwardedFor) is { } ip ? KhongPhaiMayChu(ip) : ketNoi, NguonVao.TrucTiep);
    }

    // Lấy địa chỉ cuối cùng: do proxy thêm vào, phần trước đó người dùng tự gửi được.
    static IPAddress? DiaChiCuoi(string? danhSach)
    {
        var cuoi = (danhSach ?? "").Split(',').Select(x => x.Trim()).LastOrDefault(x => x.Length > 0);
        if (cuoi is null) return null;
        if (IPAddress.TryParse(cuoi, out var ip)) return ip;
        return IPEndPoint.TryParse(cuoi, out var ep) ? ep.Address : null; // "1.2.3.4:5678"
    }

    static IPAddress KhongPhaiMayChu(IPAddress? ip) =>
        ip is null || IPAddress.IsLoopback(ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip) ? IPAddress.None : ip;

    static bool TrongMang(IPAddress ip, IPAddress mang, int bit)
    {
        if (ip.AddressFamily != mang.AddressFamily) return false;
        var a = ip.GetAddressBytes();
        var b = mang.GetAddressBytes();
        for (int i = 0; i < a.Length && bit > 0; i++, bit -= 8)
        {
            var mat = bit >= 8 ? 0xFF : (byte)(0xFF << (8 - bit));
            if ((a[i] & mat) != (b[i] & mat)) return false;
        }
        return true;
    }
}

/// <summary>Yêu cầu vào web bằng đường nào (xem <see cref="LocMang.IpThat"/>).</summary>
public enum NguonVao { TrucTiep, Funnel, Cloudflare }
