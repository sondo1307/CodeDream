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
