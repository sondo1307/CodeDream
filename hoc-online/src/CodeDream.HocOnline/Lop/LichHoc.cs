using System.Collections.Concurrent;
using System.Globalization;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

/// <summary>Cấu hình lịch học (mục 18.1). Số phút nhận số thập phân để thử.</summary>
public sealed class LichHocOptions
{
    public bool Bat { get; set; } = true;
    public double MoTruocPhut { get; set; } = 15;
    public double TuKetThucSauPhut { get; set; } = 30;
    public double CanhBaoTruocPhut { get; set; } = 5;
    public double NguongMuonPhut { get; set; }
    public double ChuKyGiay { get; set; } = 15;
    public double GiuLichGiay { get; set; } = 60;
    public int XemTruocNgay { get; set; } = 14;
    /// <summary>Chế độ thử lúc đầu (mục 12.5) khi chưa có du-lieu/che-do-thu.json; sau đó quản trị bật / tắt trên trang.</summary>
    public bool CheDoThu { get; set; }
}

/// <summary>Giờ Việt Nam cố định +07:00 (không theo múi giờ của máy).</summary>
public static class Vn
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(7);
    static readonly string[] TenThu = ["Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy"];

    public static DateTimeOffset Gio(DateTimeOffset t) => t.ToOffset(Offset);
    public static DateOnly Ngay(DateTimeOffset t) => DateOnly.FromDateTime(Gio(t).DateTime);
    public static string Thu(DateTimeOffset t) => TenThu[(int)Gio(t).DayOfWeek];
    public static string HHmm(DateTimeOffset t) => Gio(t).ToString("HH:mm", CultureInfo.InvariantCulture);
    public static string DdMM(DateTimeOffset t) => Gio(t).ToString("dd/MM", CultureInfo.InvariantCulture);
}

/// <summary>Các mốc giờ của một buổi (mục 12.1). Mọi mốc có độ lệch +07:00.</summary>
public sealed record MocBuoi(BuoiQldt Buoi, DateTimeOffset S, DateTimeOffset E, DateTimeOffset M, DateTimeOffset D, DateTimeOffset CanhBao)
{
    public Guid Id => Buoi.Id;
}

public sealed record NguoiDayBuoi(Guid Id, string HoTen);

public sealed record BuoiDto(Guid Id, DateTimeOffset BatDau, DateTimeOffset KetThuc, DateTimeOffset MoLuc, DateTimeOffset TuDongLuc,
    int ThoiLuong, string Ngay, string Gio, string Nhan, List<NguoiDayBuoi> NguoiDay);

/// <summary>trangThai.buoi (mục 6).</summary>
public sealed record BuoiTrangThai(Guid Id, DateTimeOffset BatDau, DateTimeOffset KetThuc, DateTimeOffset TuDongLuc, string Nhan);

/// <summary>LichLop (mục 12.3). BayGio: UTC (Z). CheDoThu (mục 12.5): chế độ thử đang bật (vào được ngoài giờ).</summary>
public sealed record LichLop(DateTime BayGio, string MoCua, string? Loi, BuoiDto? Buoi, BuoiDto? BuoiToi, DateTimeOffset? MoLuc,
    bool DuocVaoNgoaiGio, bool CheDoThu = false);

public static class MoCua
{
    public const string Mo = "mo";
    public const string ChuaMo = "chua-mo";
    public const string HetBuoi = "het-buoi";
    public const string KhongCoBuoi = "khong-co-buoi";
    public const string Tat = "tat";
}

/// <summary>Kết quả tính lịch tại một thời điểm. <see cref="Buoi"/>: buổi hiện tại (mo) hoặc buổi sắp mở (chua-mo).</summary>
public sealed record KetQuaLich(string MoCua, string? Loi, MocBuoi? HienTai, MocBuoi? Buoi, MocBuoi? BuoiToi)
{
    public bool Khoa => MoCua is not (Lop.MoCua.Mo or Lop.MoCua.Tat);
}

/// <summary>Hàm thuần tính lịch (mục 12): buổi hiện tại, buổi tới, trạng thái mở cửa, nhãn giờ.</summary>
public static class TinhLich
{
    public static MocBuoi Moc(BuoiQldt b, LichHocOptions o)
    {
        var s = Vn.Gio(b.NgayGio);
        var e = Vn.Gio(b.GioKetThuc);
        var d = e.AddMinutes(o.TuKetThucSauPhut);
        return new MocBuoi(b, s, e, s.AddMinutes(-o.MoTruocPhut), d, d.AddMinutes(-o.CanhBaoTruocPhut));
    }

    public static string NhanNgay(MocBuoi m) => $"{Vn.Thu(m.S)} {Vn.DdMM(m.S)}";
    public static string NhanGio(MocBuoi m) => $"{Vn.HHmm(m.S)}–{Vn.HHmm(m.E)}";
    public static string Nhan(MocBuoi m) => $"{NhanNgay(m)} · {NhanGio(m)}";

    public static BuoiDto Dto(MocBuoi m) => new(m.Id, m.S, m.E, m.M, m.D, (int)Math.Round((m.E - m.S).TotalMinutes),
        NhanNgay(m), NhanGio(m), Nhan(m), [.. (m.Buoi.NguoiDay ?? []).Select(n => new NguoiDayBuoi(n.Id, n.HoTen))]);

    public static BuoiTrangThai TrangThai(MocBuoi m) => new(m.Id, m.S, m.E, m.D, Nhan(m));

    /// <summary>
    /// Tính lịch tại <paramref name="t"/>. <paramref name="daKetThuc"/>: buổi đã có ketThucLuc (người dạy bấm kết thúc).
    /// </summary>
    public static KetQuaLich Tinh(IEnumerable<BuoiQldt> ds, DateTimeOffset t, LichHocOptions o, Func<Guid, bool>? daKetThuc = null)
    {
        if (!o.Bat) return new KetQuaLich(MoCua.Tat, null, null, null, null);
        var moc = ds.Where(b => b.CoHoc).Select(b => Moc(b, o)).OrderBy(m => m.S).ThenBy(m => m.Id).ToList();

        var hienTai = moc.Where(m => m.M <= t && t < m.D).ToList();
        if (hienTai.Count > 1 && daKetThuc is not null && hienTai.Any(m => !daKetThuc(m.Id)))
            hienTai = [.. hienTai.Where(m => !daKetThuc(m.Id))];
        // Buổi chồng nhau (mục 12.1): ưu tiên buổi chưa hết giờ học (t < E), sớm nhất theo S; hết giờ cả thì buổi sớm nhất
        // (đang trong 30 phút trước khi tự kết thúc). Vd A 08:00–09:30 và B 09:45–11:15: từ 09:30 (B mở, A đã hết giờ) là B.
        var ht = hienTai.FirstOrDefault(m => t < m.E) ?? hienTai.FirstOrDefault();
        if (ht is not null)
            return new KetQuaLich(MoCua.Mo, null, ht, ht, moc.FirstOrDefault(m => m.S > ht.S && m.Id != ht.Id));

        var toi = moc.FirstOrDefault(m => m.S > t);
        var homNay = Vn.Ngay(t);
        if (toi is not null && (Vn.Ngay(toi.S) == homNay || Vn.Ngay(toi.M) == homNay))
        {
            var loi = $"Lớp mở lúc {Vn.HHmm(toi.M)} {Vn.DdMM(toi.M)} ({SoPhut(o.MoTruocPhut)} phút trước giờ học).";
            return new KetQuaLich(MoCua.ChuaMo, loi, null, toi, moc.FirstOrDefault(m => m.S > toi.S && m.Id != toi.Id));
        }
        var tiepTheo = toi is null ? "" : $" Buổi tiếp theo: {Nhan(toi)}.";
        var buoiHomNay = moc.Where(m => Vn.Ngay(m.S) == homNay).ToList();
        if (buoiHomNay.Count > 0 && buoiHomNay.All(m => t >= m.D))
            return new KetQuaLich(MoCua.HetBuoi, "Buổi học hôm nay đã kết thúc." + tiepTheo, null, null, toi);
        return new KetQuaLich(MoCua.KhongCoBuoi, "Hôm nay lớp không có buổi học." + tiepTheo, null, null, toi);
    }

    static string SoPhut(double phut) => phut.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary><paramref name="cheDoThu"/>: chế độ thử đang bật → ai trong lớp cũng vào được ngoài giờ (mục 12.5).</summary>
    public static LichLop ThanhDto(KetQuaLich k, DateTimeOffset t, bool quanTri, bool cheDoThu = false) => new(
        t.UtcDateTime, k.MoCua, k.Loi, k.Buoi is { } b ? Dto(b) : null, k.BuoiToi is { } bt ? Dto(bt) : null,
        k.MoCua == MoCua.ChuaMo ? k.Buoi?.M : null, quanTri || cheDoThu, cheDoThu);
}

/// <summary>
/// Lịch của lớp lấy từ QLĐT (A1), giữ <see cref="LichHocOptions.GiuLichGiay"/> giây theo lớp.
/// QLĐT lỗi thì dùng bản cũ còn trong bộ nhớ (≤ 6 giờ); không có thì ném lỗi QLĐT (503).
/// </summary>
public sealed class KhoLich(IQldtClient qldt, LichHocOptions o, TimeProvider gio)
{
    static readonly TimeSpan GiuKhiLoi = TimeSpan.FromHours(6);
    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, List<BuoiQldt> Ds)> _lich = new();

    public LichHocOptions Opt => o;
    public DateTimeOffset BayGio => gio.GetUtcNow();

    public async Task<List<BuoiQldt>> Lay(Guid lopId, CancellationToken ct)
    {
        var now = gio.GetUtcNow();
        if (_lich.TryGetValue(lopId, out var c) && (now - c.Luc).TotalSeconds < o.GiuLichGiay) return c.Ds;
        try
        {
            var ds = await qldt.LichCuaLopAsync(lopId, now.AddDays(-1), now.AddDays(Math.Max(1, o.XemTruocNgay)), ct);
            _lich[lopId] = (now, ds);
            return ds;
        }
        catch (QldtException) when (c.Ds is not null && now - c.Luc < GiuKhiLoi) { return c.Ds; }
    }

    /// <summary>Tính lịch của lớp lúc này (lịch tắt: không hỏi QLĐT).</summary>
    public async Task<KetQuaLich> Tinh(Guid lopId, Func<Guid, bool>? daKetThuc, CancellationToken ct)
    {
        if (!o.Bat) return TinhLich.Tinh([], gio.GetUtcNow(), o);
        var ds = await Lay(lopId, ct);
        return TinhLich.Tinh(ds, gio.GetUtcNow(), o, daKetThuc);
    }
}
