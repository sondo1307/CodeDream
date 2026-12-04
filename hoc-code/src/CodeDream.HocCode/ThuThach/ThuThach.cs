using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.ThuThach;

/// <summary>
/// Bài thử thách đã giao cho từng tài khoản theo ngày ("yyyy-MM-dd" giờ Việt Nam → mã bài): mỗi tài khoản một file JSON
/// (du-lieu/thu-thach/&lt;userId&gt;.json). Giao một lần trong ngày rồi giữ nguyên, để em làm bài nào hôm nào cũng biết.
/// Ghi ra file tạm rồi đổi tên: mất điện giữa chừng vẫn còn bản cũ.
/// </summary>
public sealed class ThuThachStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string? _thuMuc;
    readonly ConcurrentDictionary<Guid, SortedDictionary<string, string>> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public ThuThachStore(string? thuMuc)
    {
        _thuMuc = thuMuc;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid u) => _thuMuc is null ? null : Path.Combine(_thuMuc, u.ToString("N") + ".json");

    SortedDictionary<string, string> Cua(Guid u) => _cache.GetOrAdd(u, id =>
    {
        if (File(id) is { } f && System.IO.File.Exists(f))
            try
            {
                if (JsonSerializer.Deserialize<Dictionary<string, string>>(System.IO.File.ReadAllText(f), Json) is { } d)
                    return new SortedDictionary<string, string>(d, StringComparer.Ordinal);
            }
            catch (JsonException)
            {
                // File hỏng (sửa tay, khôi phục dở...): giữ lại để xem/cứu, không ghi đè mất lịch sử.
                System.IO.File.Move(f, $"{f}.hong-{DateTime.UtcNow:yyyyMMddHHmmss}", overwrite: true);
            }
        return new SortedDictionary<string, string>(StringComparer.Ordinal);
    });

    /// <summary>Mọi ngày đã giao (ngày → mã bài).</summary>
    public IReadOnlyDictionary<string, string> TatCa(Guid u)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock())) return new Dictionary<string, string>(Cua(u));
    }

    /// <summary>
    /// Bài của ngày <paramref name="ngay"/>: đã giao và <paramref name="conDung"/> còn đúng thì giữ, chưa giao (hoặc bài cũ
    /// không còn học được) thì giao bài <paramref name="chon"/> chọn. null nếu không có bài nào để giao.
    /// </summary>
    public string? GiaoNeuChua(Guid u, string ngay, Func<string, bool> conDung, Func<string?> chon)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock()))
        {
            var ds = Cua(u);
            if (ds.TryGetValue(ngay, out var cu) && conDung(cu)) return cu;
            if (chon() is not { } moi) return null;
            if (File(u) is { } f)
            {
                // Ghi file trước, xong mới sửa bộ nhớ: ghi lỗi (đĩa đầy) thì bộ nhớ và đĩa vẫn khớp.
                var moiDs = new SortedDictionary<string, string>(ds, StringComparer.Ordinal) { [ngay] = moi };
                var tam = f + ".tmp";
                System.IO.File.WriteAllText(tam, JsonSerializer.Serialize(moiDs, Json));
                System.IO.File.Move(tam, f, overwrite: true);
            }
            ds[ngay] = moi;
            return moi;
        }
    }
}

public sealed record BaiThuThach(string Id, string TieuDe, string? Chuong, string? TenChuong, int DoKho, int SoHienThi, string? MaGoc);
public sealed record NgayThuThach(string Ngay, string BaiId, string TieuDe, bool Xong);
public sealed record HuyHieuThuThach(string Id, string Ten, string BieuTuong, int Moc, bool Dat);

/// <param name="Ngay">Hôm nay theo giờ Việt Nam (yyyy-MM-dd).</param>
/// <param name="Chuoi">Số ngày liên tiếp làm xong thử thách tính tới hôm nay (hôm nay chưa xong thì tính tới hôm qua).</param>
/// <param name="Thang">Tháng của <paramref name="Lich"/> (yyyy-MM).</param>
/// <param name="NgayDau">Ngày đầu tiên em được giao thử thách (lịch tô các ngày sau đó em không làm là bỏ lỡ).</param>
public sealed record ThuThachCuaToi(string Ngay, BaiThuThach? Bai, bool DaXong, int Chuoi, int ChuoiDaiNhat, int TongNgay,
    string Thang, IReadOnlyList<NgayThuThach> Lich, IReadOnlyList<HuyHieuThuThach> HuyHieu, string? NgayDau);

/// <summary>
/// Thử thách mỗi ngày (kiểu "Daily Challenge" của LeetCode): mỗi ngày (giờ Việt Nam) mỗi em được giao một bài, làm đúng
/// (máy chủ chấm AC) trong chính ngày đó thì ngày đó xong, xong nhiều ngày liền là một chuỗi 🔥.
/// Mỗi em học khoá khác nhau, mở chương khác nhau, nên bài giao riêng từng em: lấy trong các chương em đã học tới
/// (chương có bài em đã nộp, và các chương trước nó trong cùng nhóm), ưu tiên bài em chưa làm đúng; chọn theo mã tài khoản
/// + ngày nên tải lại trang vẫn là bài đó.
/// </summary>
public sealed class ThuThachDichVu(BaiHocStore bai, BaiNopStore nop, ThuThachStore st, TimeProvider? gio = null)
{
    static readonly TimeSpan GioVietNam = TimeSpan.FromHours(7);   // Việt Nam không đổi giờ mùa hè
    public static readonly int[] MocChuoi = [3, 7, 14, 30, 60, 100];

    readonly TimeProvider _gio = gio ?? TimeProvider.System;

    public static DateOnly NgayCua(DateTimeOffset luc) => DateOnly.FromDateTime(luc.ToOffset(GioVietNam).DateTime);
    public DateOnly HomNay() => NgayCua(_gio.GetUtcNow());
    static string Chu(DateOnly d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Chương Đề thi, Đề kiểm tra không đưa vào thử thách hằng ngày (bài dài, làm theo đề).</summary>
    static bool ChuongHop(ChuongTomTat c) =>
        ChuongTichHop.NhomCua(c.Ten) != "Đề thi" && !c.Id.EndsWith("-kt", StringComparison.Ordinal)
        && !c.Ten.Contains("kiểm tra", StringComparison.OrdinalIgnoreCase) && c.SoBai > 0;

    /// <summary>Thử thách của tài khoản <paramref name="u"/> (muc: chương được học, null = mọi chương), kèm lịch tháng
    /// <paramref name="thang"/> (yyyy-MM; null = tháng này).</summary>
    public ThuThachCuaToi Lay(Guid u, HashSet<string>? muc, string? thang = null)
    {
        var homNay = HomNay();
        var ngay = Chu(homNay);
        var dsBai = bai.DanhSach().ToDictionary(b => b.Id);
        bool HocDuoc(string id) => dsBai.TryGetValue(id, out var b) && QuyenMuc.DuocHoc(muc, b.Chuong);

        // Bài đã giao giữ nguyên cả ngày; chỉ đổi khi không còn học được (quyền chương đổi, bài bị xoá) mà em chưa làm
        // xong, để chuỗi của em không đứt vì việc em không làm.
        var baiId = st.GiaoNeuChua(u, ngay, id => HocDuoc(id) || XongNgay(u, id, homNay), () => Chon(u, homNay, muc));
        var giao = st.TatCa(u);
        var xong = NgayXong(u, giao);

        var chuoi = 0;
        for (var d = xong.Contains(homNay) ? homNay : homNay.AddDays(-1); xong.Contains(d); d = d.AddDays(-1)) chuoi++;
        var daiNhat = ChuoiDaiNhat(xong);

        var tenChuong = bai.DanhSachChuong().ToDictionary(c => c.Id, c => c.Ten);
        BaiThuThach? baiHomNay = baiId is not null && dsBai.TryGetValue(baiId, out var bh)
            ? new(bh.Id, bh.TieuDe, bh.Chuong, bh.Chuong is null ? null : tenChuong.GetValueOrDefault(bh.Chuong), bh.DoKho,
                bh.SoHienThi > 0 ? bh.SoHienThi : bh.ThuTu, bh.MaGoc)
            : null;

        var thangXem = thang is { Length: 7 } && DateOnly.TryParseExact(thang + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var dauThang) ? dauThang : new DateOnly(homNay.Year, homNay.Month, 1);
        var tienTo = thangXem.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var lich = giao.Where(g => g.Key.StartsWith(tienTo, StringComparison.Ordinal)).OrderBy(g => g.Key)
            .Select(g => new NgayThuThach(g.Key, g.Value, dsBai.GetValueOrDefault(g.Value)?.TieuDe ?? g.Value,
                DateOnly.TryParseExact(g.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) && xong.Contains(d)))
            .ToList();

        var huyHieu = MocChuoi.Select(m => new HuyHieuThuThach($"chuoi-{m}", $"Chuỗi {m} ngày", BieuTuongChuoi(m), m, daiNhat >= m)).ToList();

        return new(ngay, baiHomNay, xong.Contains(homNay), chuoi, daiNhat, xong.Count, tienTo, lich, huyHieu, giao.Keys.Min());
    }

    /// <summary>Biểu tượng huy hiệu chuỗi ngày (dùng chung với trang Huy hiệu).</summary>
    public static string BieuTuongChuoi(int moc) => moc switch
    {
        3 => "🔥", 7 => "⚡", 14 => "🌟", 30 => "🏅", 60 => "💎", _ => "👑",
    };

    static int ChuoiDaiNhat(IEnumerable<DateOnly> xong)
    {
        int daiNhat = 0, dang = 0;
        DateOnly? truoc = null;
        foreach (var d in xong.Order())
        {
            dang = truoc is { } t && t.AddDays(1) == d ? dang + 1 : 1;
            daiNhat = Math.Max(daiNhat, dang);
            truoc = d;
        }
        return daiNhat;
    }

    /// <summary>Chuỗi dài nhất và tổng số ngày đã xong, chỉ đọc (không giao bài hôm nay): dùng cho huy hiệu, kể cả khi thầy cô xem.</summary>
    public (int ChuoiDaiNhat, int TongNgay) ThongKeNgay(Guid u)
    {
        var xong = NgayXong(u, st.TatCa(u));
        return (ChuoiDaiNhat(xong), xong.Count);
    }

    /// <summary>
    /// Ngày đã xong: ngày có bài giao và có lần nộp AC bài đó trong chính ngày ấy (giờ Việt Nam). Bài em đã làm đúng từ
    /// trước (ngày ôn lại khi em đã làm hết bài): lần AC trong ngày phải là code mới, khác mọi lần AC trước, để không giữ
    /// chuỗi bằng cách nộp lại code cũ.
    /// </summary>
    HashSet<DateOnly> NgayXong(Guid u, IReadOnlyDictionary<string, string> giao)
    {
        var ac = nop.TatCa(u).Where(n => n.Loai == "AC").ToList();
        var kq = new HashSet<DateOnly>();
        foreach (var (ngay, id) in giao)
            if (DateOnly.TryParseExact(ngay, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) && XongNgay(ac, id, d))
                kq.Add(d);
        return kq;
    }

    bool XongNgay(Guid u, string baiId, DateOnly d) => XongNgay(nop.TatCa(u).Where(n => n.Loai == "AC").ToList(), baiId, d);

    static bool XongNgay(List<BaiNop> ac, string baiId, DateOnly d)
    {
        static string Gon(string code) => string.Join(' ', code.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var cuaBai = ac.Where(n => n.BaiId == baiId).ToList();
        var truoc = cuaBai.Where(n => NgayCua(n.Luc) < d).Select(n => Gon(n.Code)).ToHashSet();
        return cuaBai.Any(n => NgayCua(n.Luc) == d && !truoc.Contains(Gon(n.Code)));
    }

    /// <summary>
    /// Chọn bài cho ngày <paramref name="ngay"/>. Vùng chọn, mở rộng dần khi hết bài chưa làm đúng:
    /// 1) bài chưa làm đúng trong các chương em đã học tới (mỗi nhóm: từ chương đầu tới chương xa nhất em đã nộp bài;
    ///    chưa nộp bài nào thì chương đầu tiên em được học); 2) thêm chương kế tiếp của mỗi nhóm; 3) mọi bài chưa làm đúng
    ///    em được học; 4) mọi bài em được học (ôn lại). Trong vùng, bốc theo băm (tài khoản, ngày).
    /// </summary>
    public string? Chon(Guid u, DateOnly ngay, HashSet<string>? muc)
    {
        var chuong = bai.DanhSachChuong().Where(c => ChuongHop(c) && QuyenMuc.DuocHoc(muc, c.Id)).ToList();
        if (chuong.Count == 0) return null;
        var baiTheoChuong = bai.DanhSach().Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!)
            .ToDictionary(g => g.Key, g => g.OrderBy(b => b.ThuTu).ToList());
        var trangThai = nop.TrangThai(u);
        bool DaDung(string id) => trangThai.TryGetValue(id, out var t) && t.TrangThai == "dung";

        var nhom = chuong.GroupBy(c => ChuongTichHop.NhomCua(c.Ten)).Select(g => g.OrderBy(c => c.ThuTu).ToList()).ToList();
        var toi = new List<ChuongTomTat>();     // chương đã học tới
        var keTiep = new List<ChuongTomTat>();
        foreach (var cs in nhom)
        {
            var xa = cs.FindLastIndex(c => baiTheoChuong.GetValueOrDefault(c.Id)?.Any(b => trangThai.ContainsKey(b.Id)) == true);
            if (xa < 0) continue;
            toi.AddRange(cs.Take(xa + 1));
            if (xa + 1 < cs.Count) keTiep.Add(cs[xa + 1]);
        }
        if (toi.Count == 0) toi.Add(chuong.OrderBy(c => c.ThuTu).First());

        List<BaiHocTomTat> BaiTrong(IEnumerable<ChuongTomTat> cs) =>
            cs.Distinct().OrderBy(c => c.ThuTu).SelectMany(c => baiTheoChuong.GetValueOrDefault(c.Id) ?? []).ToList();
        var vung = BaiTrong(toi).Where(b => !DaDung(b.Id)).ToList();
        if (vung.Count == 0) vung = BaiTrong(toi.Concat(keTiep)).Where(b => !DaDung(b.Id)).ToList();
        if (vung.Count == 0) vung = BaiTrong(chuong).Where(b => !DaDung(b.Id)).ToList();
        if (vung.Count == 0) vung = BaiTrong(chuong);
        if (vung.Count == 0) return null;

        var bam = SHA256.HashData(Encoding.UTF8.GetBytes($"{u:N}|{Chu(ngay)}"));
        return vung[(int)(BitConverter.ToUInt32(bam, 0) % (uint)vung.Count)].Id;
    }
}
