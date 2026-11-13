using System.Net;

namespace CodeDream.HocCode.LienKet;

/// <summary>
/// Chỉ nhận yêu cầu từ chính máy chủ và từ mạng riêng Tailscale. Máy cùng Wi‑Fi hay ngoài Internet bị từ chối,
/// kể cả khi web nghe ở mọi địa chỉ (0.0.0.0). Tắt bằng "TruyCap:ChiTailscale": false.
/// </summary>
public static class LocMang
{
    // Tailscale cấp địa chỉ trong 100.64.0.0/10 (IPv4) và fd7a:115c:a1e0::/48 (IPv6).
    static readonly (IPAddress Mang, int Bit)[] Tailscale =
        [(IPAddress.Parse("100.64.0.0"), 10), (IPAddress.Parse("fd7a:115c:a1e0::"), 48)];

    public static bool DuocVao(IPAddress? ip)
    {
        if (ip is null) return false;
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        if (IPAddress.IsLoopback(ip)) return true;
        return Tailscale.Any(t => TrongMang(ip, t.Mang, t.Bit));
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
