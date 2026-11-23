using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.HocOnline.DangNhap;

namespace CodeDream.HocOnline.Lop;

/// <summary>Giới hạn bảng trắng (mục 18.1).</summary>
public sealed class BangTrangOptions
{
    public static readonly string[] MauMacDinh = ["#111111", "#e53935", "#1e88e5", "#43a047", "#fdd835", "#fb8c00", "#8e24aa", "#ffffff"];

    public int NetToiDa { get; set; } = 3000;
    public int DiemToiDa { get; set; } = 200_000;
    public int DiemMotNetToiDa { get; set; } = 5000;
    public int DiemMotLanGuiToiDa { get; set; } = 300;
    /// <summary>Để null mặc định: binder cấu hình nối mảng vào giá trị có sẵn chứ không thay.</summary>
    public string[]? Mau { get; set; }
    public string[] BangMau => Mau is { Length: > 0 } ? Mau : MauMacDinh;
}

/// <summary>Một nét (mục 15.1). Toạ độ chuẩn hoá [0,1] theo khung bảng 16:9.</summary>
public sealed record Net(string Tu, string Ma, string Loai, string Mau, int Co, List<double[]> Diem, string? Chu);

public sealed record YeuCauNet(string? Ma, string? Loai, string? Mau, int? Co, List<double[]>? Diem, string? Chu);
public sealed record YeuCauCheDoBang(bool? Hien, bool? HocSinhVe);

public static partial class LuatBang
{
    public const string But = "but", Tay = "tay", ChuLoai = "chu";
    public const int CoHocSinhToiDa = 20, ChuToiDa = 200;
    public const string BangDay = "Bảng trắng đã đầy, thầy cô hãy xoá bớt";

    [GeneratedRegex("^[a-z0-9]{8,24}$")]
    private static partial Regex MaHopLe();

    /// <summary>Kẹp vào [0,1], làm tròn 4 chữ số.</summary>
    public static double Kep(double v) => double.IsFinite(v) ? Math.Round(Math.Clamp(v, 0, 1), 4) : throw LoiApi.SaiDuLieu("Toạ độ không hợp lệ.");

    /// <summary>Kiểm một lần gửi nét; trả điểm đã chuẩn hoá và màu (chữ thường). Sai → 400 / 403.</summary>
    public static (List<double[]> Diem, string Mau) Kiem(YeuCauNet yc, bool laHocSinh, BangTrangOptions o)
    {
        if (yc.Ma is null || !MaHopLe().IsMatch(yc.Ma)) throw LoiApi.SaiDuLieu("Mã nét không hợp lệ.");
        if (yc.Loai is not (But or Tay or ChuLoai)) throw LoiApi.SaiDuLieu("Loại nét không hợp lệ.");
        if (laHocSinh && yc.Loai != But) throw LoiApi.KhongCoQuyen("Học sinh chỉ được dùng bút.");
        var mau = (yc.Mau ?? "").Trim().ToLowerInvariant();
        if (!o.BangMau.Any(m => m.Equals(mau, StringComparison.OrdinalIgnoreCase))) throw LoiApi.SaiDuLieu("Màu không hợp lệ.");
        if (yc.Co is not { } co || co is < 1 or > 80) throw LoiApi.SaiDuLieu("Cỡ nét phải từ 1 đến 80.");
        if (laHocSinh && co > CoHocSinhToiDa) throw LoiApi.KhongCoQuyen($"Học sinh chỉ dùng cỡ nét tối đa {CoHocSinhToiDa}.");
        var diem = yc.Diem ?? [];
        if (diem.Count == 0) throw LoiApi.SaiDuLieu("Nét không có điểm nào.");
        if (diem.Count > o.DiemMotLanGuiToiDa) throw LoiApi.SaiDuLieu($"Mỗi lần gửi tối đa {o.DiemMotLanGuiToiDa} điểm.");
        var ra = new List<double[]>(diem.Count);
        foreach (var p in diem)
        {
            if (p is not { Length: 2 }) throw LoiApi.SaiDuLieu("Mỗi điểm phải có dạng [x, y].");
            ra.Add([Kep(p[0]), Kep(p[1])]);
        }
        if (yc.Loai == ChuLoai)
        {
            if (ra.Count != 1) throw LoiApi.SaiDuLieu("Chữ chỉ có đúng một điểm.");
            if (yc.Chu is not { Length: >= 1 and <= ChuToiDa } || string.IsNullOrWhiteSpace(yc.Chu))
                throw LoiApi.SaiDuLieu($"Chữ từ 1 đến {ChuToiDa} ký tự.");
        }
        else if (yc.Chu is not null) throw LoiApi.SaiDuLieu("Chỉ nét chữ mới có nội dung chữ.");
        return (ra, mau);
    }
}

/// <summary>Kết quả thêm nét: nét chỉ gồm phần điểm mới.</summary>
public sealed record KetQuaThemNet(int PhienBan, int TuDiem, Net NetMoi);

/// <summary>Bảng trắng của một lớp. Mọi thao tác giữ <see cref="Khoa"/>; <see cref="CuaGui"/> giữ thứ tự gửi tin bang.</summary>
public sealed class BangTrang
{
    sealed class NetBang(string tu, string ma, string loai, string mau, int co, string? chu)
    {
        public string Tu { get; } = tu;
        public string Ma { get; } = ma;
        public string Loai { get; } = loai;
        public string Mau { get; } = mau;
        public int Co { get; } = co;
        public string? Chu { get; } = chu;
        public List<double[]> Diem { get; } = [];
        public Net ThanhNet() => new(Tu, Ma, Loai, Mau, Co, [.. Diem], Chu);
    }

    public object Khoa { get; } = new();
    public SemaphoreSlim CuaGui { get; } = new(1, 1);
    readonly List<NetBang> _net = [];
    int _tongDiem;

    public int PhienBan { get; private set; }
    public int SoNet { get { lock (Khoa) return _net.Count; } }
    public int TongDiem { get { lock (Khoa) return _tongDiem; } }

    /// <summary>Thêm nét mới hoặc nối điểm vào nét (tu, ma) đã có. Sai → 400/403; vượt giới hạn → 413.</summary>
    public KetQuaThemNet Them(string tu, bool laHocSinh, YeuCauNet yc, BangTrangOptions o)
    {
        var (diem, mau) = LuatBang.Kiem(yc, laHocSinh, o);
        lock (Khoa)
        {
            var net = _net.FindLast(n => n.Tu == tu && n.Ma == yc.Ma);
            if (net is null)
            {
                if (_net.Count >= o.NetToiDa || _tongDiem + diem.Count > o.DiemToiDa || diem.Count > o.DiemMotNetToiDa)
                    throw new LoiApi(413, LuatBang.BangDay);
                net = new NetBang(tu, yc.Ma!, yc.Loai!, mau, yc.Co!.Value, yc.Loai == LuatBang.ChuLoai ? yc.Chu : null);
                _net.Add(net);
            }
            else
            {
                if (net.Loai != yc.Loai || net.Mau != mau || net.Co != yc.Co)
                    throw LoiApi.SaiDuLieu("Nét đang vẽ phải giữ nguyên loại, màu và cỡ.");
                if (net.Loai == LuatBang.ChuLoai) throw LoiApi.SaiDuLieu("Chữ không nối thêm điểm được.");
                if (net.Diem.Count + diem.Count > o.DiemMotNetToiDa || _tongDiem + diem.Count > o.DiemToiDa)
                    throw new LoiApi(413, LuatBang.BangDay);
            }
            var tuDiem = net.Diem.Count;
            net.Diem.AddRange(diem);
            _tongDiem += diem.Count;
            PhienBan++;
            return new KetQuaThemNet(PhienBan, tuDiem, new Net(net.Tu, net.Ma, net.Loai, net.Mau, net.Co, diem, net.Chu));
        }
    }

    /// <summary>Xoá nét mới nhất của chính mình. Không có nét nào: (phienBan, null), không đổi phiên bản.</summary>
    public (int PhienBan, string? Ma) HoanTac(string tu)
    {
        lock (Khoa)
        {
            var i = _net.FindLastIndex(n => n.Tu == tu);
            if (i < 0) return (PhienBan, null);
            var ma = _net[i].Ma;
            _tongDiem -= _net[i].Diem.Count;
            _net.RemoveAt(i);
            PhienBan++;
            return (PhienBan, ma);
        }
    }

    /// <summary>Xoá hết (hoặc chỉ nét của học sinh).</summary>
    public int Xoa(bool chiHocSinh)
    {
        lock (Khoa)
        {
            if (chiHocSinh) _net.RemoveAll(n => n.Tu.StartsWith("hv-", StringComparison.Ordinal));
            else _net.Clear();
            _tongDiem = _net.Sum(n => n.Diem.Count);
            PhienBan++;
            return PhienBan;
        }
    }

    public (int PhienBan, List<Net> Net) AnhChup()
    {
        lock (Khoa) return (PhienBan, [.. _net.Select(n => n.ThanhNet())]);
    }

    public sealed record DuLieuFile(int PhienBan, List<Net> Net);

    public DuLieuFile ThanhFile() { var (p, n) = AnhChup(); return new(p, n); }

    public static BangTrang TuFile(DuLieuFile? f)
    {
        var b = new BangTrang();
        if (f is null) return b;
        b.PhienBan = f.PhienBan;
        foreach (var n in f.Net ?? [])
        {
            var nb = new NetBang(n.Tu, n.Ma, n.Loai, n.Mau, n.Co, n.Chu);
            nb.Diem.AddRange(n.Diem ?? []);
            b._net.Add(nb);
            b._tongDiem += nb.Diem.Count;
        }
        return b;
    }
}

/// <summary>
/// Bảng trắng theo lớp: giữ trong bộ nhớ, ghi du-lieu/bang/{lopId:N}.json (gộp, tối đa 3 giây một lần; ngay khi xoá).
/// Giới hạn tần suất: 8 lần / giây / người, 40 lần / giây / lớp (chỉ tính học sinh: người dạy không bị học sinh chiếm phần).
/// </summary>
public sealed class KhoBang(string thuMuc, BangTrangOptions o, TimeProvider gio, ILogger<KhoBang>? log = null)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    static readonly TimeSpan GopGhi = TimeSpan.FromSeconds(3);

    readonly ConcurrentDictionary<Guid, Lazy<BangTrang>> _bang = new();
    readonly ConcurrentDictionary<Guid, byte> _choGhi = new();
    readonly GioiHanTanSuat _nguoi = new(gio, 8, TimeSpan.FromSeconds(1));
    readonly GioiHanTanSuat _lop = new(gio, 40, TimeSpan.FromSeconds(1));
    readonly Lock _ghi = new();

    public BangTrangOptions Opt => o;

    string DuongDan(Guid lopId) => Path.Combine(thuMuc, lopId.ToString("N") + ".json");

    public BangTrang Lay(Guid lopId) =>
        _bang.GetOrAdd(lopId, id => new Lazy<BangTrang>(() => Doc(id), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

    BangTrang Doc(Guid lopId)
    {
        var p = DuongDan(lopId);
        try { return File.Exists(p) ? BangTrang.TuFile(JsonSerializer.Deserialize<BangTrang.DuLieuFile>(File.ReadAllText(p), Json)) : new(); }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log?.LogWarning(e, "Đọc bảng trắng {File} lỗi", p);
            return new();
        }
    }

    /// <summary>Đếm một lần gửi nét / hoàn tác; false = quá nhanh (429). Người dạy (không phải hv-) chỉ theo giới hạn từng người.</summary>
    public bool ThuGui(Guid lopId, string danhTinh) =>
        _nguoi.Thu(danhTinh) && (!danhTinh.StartsWith("hv-", StringComparison.Ordinal) || _lop.Thu(lopId.ToString("N")));

    /// <summary>Hẹn ghi ra đĩa (gộp trong 3 giây).</summary>
    public void HenGhi(Guid lopId)
    {
        if (!_choGhi.TryAdd(lopId, 0)) return;
        _ = Task.Run(async () =>
        {
            try { await Task.Delay(GopGhi, gio); }
            catch (Exception) { /* bỏ qua */ }
            _choGhi.TryRemove(lopId, out _);
            GhiNgay(lopId);
        });
    }

    public void GhiNgay(Guid lopId)
    {
        var b = Lay(lopId);
        var json = JsonSerializer.Serialize(b.ThanhFile(), Json);
        var p = DuongDan(lopId);
        lock (_ghi)
        {
            try
            {
                Directory.CreateDirectory(thuMuc);
                File.WriteAllText(p + ".tam", json);
                File.Move(p + ".tam", p, overwrite: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log?.LogWarning(e, "Ghi bảng trắng {File} lỗi", p); }
        }
    }

    /// <summary>Lớp kết thúc: xoá bảng (giữ phienBan tăng dần) và ghi ngay.</summary>
    public int XoaKhiKetThuc(Guid lopId)
    {
        var p = Lay(lopId).Xoa(false);
        GhiNgay(lopId);
        return p;
    }
}
