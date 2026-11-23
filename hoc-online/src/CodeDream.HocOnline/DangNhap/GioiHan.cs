using System.Collections.Concurrent;

namespace CodeDream.HocOnline.DangNhap;

/// <summary>
/// Chặn dò mật khẩu: đếm lần thử đăng nhập theo IP và theo tài khoản (đã chuẩn hoá) trong một cửa sổ thời gian.
/// Mỗi lần thử <see cref="GiuCho"/> giữ trước một lượt cho cả hai (kiểm và cộng cùng lúc trong một khoá, nên gửi
/// nhiều yêu cầu song song không vượt được giới hạn). Sai mật khẩu: lượt giữ thành lượt sai.
/// Đúng: <see cref="Dung"/> xoá đếm của tài khoản đó và trả lại lượt vừa giữ của IP, không xoá các lượt sai trước của IP.
/// </summary>
public sealed class GioiHanDangNhapSai(TimeProvider gio, int toiDaIp = 30, int toiDaTaiKhoan = 10, TimeSpan? cuaSo = null)
{
    readonly TimeSpan _cuaSo = cuaSo ?? TimeSpan.FromMinutes(10);
    readonly Dictionary<string, (DateTimeOffset Tu, int Lan)> _dem = new();
    readonly Lock _khoa = new();

    static string KhoaIp(string ip) => "ip:" + ip;
    static string KhoaTaiKhoan(string taiKhoan) => "tk:" + taiKhoan.Trim().ToLowerInvariant();

    int Lan(string khoa, DateTimeOffset now) =>
        _dem.TryGetValue(khoa, out var s) && now - s.Tu < _cuaSo ? s.Lan : 0;

    public bool BiChan(string ip, string taiKhoan)
    {
        var now = gio.GetUtcNow();
        lock (_khoa) return Lan(KhoaIp(ip), now) >= toiDaIp || Lan(KhoaTaiKhoan(taiKhoan), now) >= toiDaTaiKhoan;
    }

    /// <summary>Giữ một lượt thử cho IP và tài khoản; false = đã hết lượt (không giữ gì).</summary>
    public bool GiuCho(string ip, string taiKhoan)
    {
        var now = gio.GetUtcNow();
        string kIp = KhoaIp(ip), kTk = KhoaTaiKhoan(taiKhoan);
        lock (_khoa)
        {
            if (_dem.Count > 5000)
                foreach (var k in _dem.Where(kv => now - kv.Value.Tu >= _cuaSo).Select(kv => kv.Key).ToList()) _dem.Remove(k);
            int lanIp = Lan(kIp, now), lanTk = Lan(kTk, now);
            if (lanIp >= toiDaIp || lanTk >= toiDaTaiKhoan) return false;
            _dem[kIp] = lanIp == 0 ? (now, 1) : (_dem[kIp].Tu, lanIp + 1);
            _dem[kTk] = lanTk == 0 ? (now, 1) : (_dem[kTk].Tu, lanTk + 1);
            return true;
        }
    }

    /// <summary>Đăng nhập đúng: xoá đếm của tài khoản này, trả lại lượt vừa giữ của IP.</summary>
    public void Dung(string ip, string taiKhoan)
    {
        lock (_khoa)
        {
            _dem.Remove(KhoaTaiKhoan(taiKhoan));
            TraMotLuot(KhoaIp(ip));
        }
    }

    /// <summary>Không kiểm được mật khẩu (QLĐT lỗi...): trả lại lượt vừa giữ cho cả hai.</summary>
    public void TraLai(string ip, string taiKhoan)
    {
        lock (_khoa)
        {
            TraMotLuot(KhoaIp(ip));
            TraMotLuot(KhoaTaiKhoan(taiKhoan));
        }
    }

    void TraMotLuot(string khoa)
    {
        if (!_dem.TryGetValue(khoa, out var s)) return;
        if (s.Lan <= 1) _dem.Remove(khoa);
        else _dem[khoa] = (s.Tu, s.Lan - 1);
    }
}

/// <summary>Giới hạn tần suất kiểu cửa sổ trượt: tối đa <c>toiDa</c> lần trong <c>cuaSo</c> cho mỗi khoá.</summary>
public sealed class GioiHanTanSuat(TimeProvider gio, int toiDa, TimeSpan cuaSo)
{
    readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> _lan = new();

    /// <summary>Ghi một lần; false nếu đã vượt giới hạn (không ghi).</summary>
    public bool Thu(string khoa)
    {
        var now = gio.GetUtcNow();
        var q = _lan.GetOrAdd(khoa, _ => new Queue<DateTimeOffset>());
        lock (q)
        {
            while (q.Count > 0 && now - q.Peek() >= cuaSo) q.Dequeue();
            if (q.Count >= toiDa) return false;
            q.Enqueue(now);
            return true;
        }
    }
}
