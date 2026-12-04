using System.Collections.Concurrent;
using System.Text.Json;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.ThuThach;
using CodeDream.HocCode.TienDo;
using CodeDream.HocCode.TroGiang;

namespace CodeDream.HocCode.XepHang;

/// <summary>
/// Một huy hiệu của một học sinh. <see cref="HienTai"/>/<see cref="Moc"/>: tiến trình (vd 7/10 bài đúng).
/// <see cref="DatLuc"/>: lúc đạt (lấy từ dữ liệu khi biết, vd lần đúng thứ 10; không thì lúc máy chủ ghi nhận).
/// <see cref="Moi"/>: vừa ghi nhận ở lần hỏi này (trình duyệt hiện thông báo một lần).
/// </summary>
public sealed record HuyHieu(string Id, string Ten, string BieuTuong, string MoTa, string Nhom, int Moc, int HienTai,
    bool Dat, DateTimeOffset? DatLuc, bool Moi);

/// <summary>
/// Huy hiệu đã đạt của từng tài khoản (mã huy hiệu → lúc đạt): mỗi tài khoản một file JSON (du-lieu/huy-hieu/&lt;userId&gt;.json).
/// Đã ghi thì giữ luôn (kể cả khi sau này thầy cô thêm bài làm chương không còn "trọn"), và chỉ thông báo một lần.
/// Ghi ra file tạm rồi đổi tên: mất điện giữa chừng vẫn còn bản cũ.
/// </summary>
public sealed class HuyHieuStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string? _thuMuc;
    readonly ConcurrentDictionary<Guid, SortedDictionary<string, DateTimeOffset>> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public HuyHieuStore(string? thuMuc)
    {
        _thuMuc = thuMuc;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid u) => _thuMuc is null ? null : Path.Combine(_thuMuc, u.ToString("N") + ".json");

    SortedDictionary<string, DateTimeOffset> Cua(Guid u) => _cache.GetOrAdd(u, id =>
    {
        if (File(id) is { } f && System.IO.File.Exists(f))
            try
            {
                if (JsonSerializer.Deserialize<Dictionary<string, DateTimeOffset>>(System.IO.File.ReadAllText(f), Json) is { } d)
                    return new SortedDictionary<string, DateTimeOffset>(d, StringComparer.Ordinal);
            }
            catch (JsonException)
            {
                // File hỏng: giữ lại để xem/cứu. Huy hiệu tính lại được từ bài nộp, chỉ mất ngày đạt cũ.
                System.IO.File.Move(f, $"{f}.hong-{DateTime.UtcNow:yyyyMMddHHmmss}", overwrite: true);
            }
        return new SortedDictionary<string, DateTimeOffset>(StringComparer.Ordinal);
    });

    /// <summary>Huy hiệu đã ghi nhận (mã → lúc đạt).</summary>
    public IReadOnlyDictionary<string, DateTimeOffset> Lay(Guid u)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock())) return new Dictionary<string, DateTimeOffset>(Cua(u));
    }

    /// <summary>Ghi thêm các huy hiệu chưa có; trả về mã những huy hiệu vừa ghi (đã có từ trước thì bỏ qua).</summary>
    public IReadOnlyList<string> GhiThem(Guid u, IEnumerable<KeyValuePair<string, DateTimeOffset>> dat)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock()))
        {
            var ds = Cua(u);
            var moi = dat.Where(x => !ds.ContainsKey(x.Key)).DistinctBy(x => x.Key).ToList();
            if (moi.Count == 0) return [];
            if (File(u) is { } f)
            {
                // Ghi file trước, xong mới sửa bộ nhớ: ghi lỗi thì bộ nhớ và đĩa vẫn khớp (lần sau báo lại).
                var moiDs = new SortedDictionary<string, DateTimeOffset>(ds, StringComparer.Ordinal);
                foreach (var (k, v) in moi) moiDs[k] = v;
                var tam = f + ".tmp";
                System.IO.File.WriteAllText(tam, JsonSerializer.Serialize(moiDs, Json));
                System.IO.File.Move(tam, f, overwrite: true);
            }
            foreach (var (k, v) in moi) ds[k] = v;
            return moi.Select(x => x.Key).ToList();
        }
    }
}

/// <summary>
/// Huy hiệu tính từ dữ liệu sẵn có (bài nộp do máy chủ chấm, thử thách mỗi ngày, phiên hỏi Robo), không lưu thêm gì ngoài
/// danh sách đã đạt. Nhẹ: chỉ duyệt bài nộp của một tài khoản (đã nằm trong bộ nhớ), không gọi QLĐT, không làm chậm /api/nop
/// (trình duyệt hỏi riêng sau khi nộp đúng).
/// </summary>
public sealed class HuyHieuDichVu(BaiHocStore bai, BaiNopStore nop, HuyHieuStore st, ThuThachDichVu? thuThach = null,
    PhienStore? phien = null, TimeProvider? gio = null)
{
    public static readonly int[] MocBaiDung = [1, 10, 50, 100, 200];
    public static readonly int[] MocDungNgay = [5, 20, 50];
    public static readonly int[] MocTronChuong = [1, 3, 5];
    public static readonly int[] MocThuThach = [5, 20, 50];
    public static readonly int[] MocTuLuc = [10, 30, 100];

    readonly TimeProvider _gio = gio ?? TimeProvider.System;

    /// <summary>
    /// Mọi huy hiệu (đã đạt và chưa đạt, kèm tiến trình) của tài khoản <paramref name="u"/>.
    /// <paramref name="muc"/>: chương được học (null = mọi chương), chỉ dùng cho huy hiệu "trọn chương".
    /// <paramref name="ghiNhan"/> = true (học sinh tự xem): ghi huy hiệu mới đạt vào store và đánh dấu <see cref="HuyHieu.Moi"/>;
    /// thầy cô xem thì không ghi, để em vẫn nhận thông báo.
    /// </summary>
    public IReadOnlyList<HuyHieu> Xem(Guid u, HashSet<string>? muc, bool ghiNhan)
    {
        var ds = nop.TatCa(u);
        // Lần đúng (AC) đầu tiên của từng bài.
        var dungDau = ds.Where(n => n.Loai == "AC").GroupBy(n => n.BaiId).ToDictionary(g => g.Key, g => g.Min(n => n.Luc));
        var lucDung = dungDau.Values.Order().ToList();
        // Bài mà lần nộp đầu tiên đã đúng luôn.
        var lucDungNgay = ds.GroupBy(n => n.BaiId).Select(g => g.MinBy(n => n.Luc)!).Where(n => n.Loai == "AC")
            .Select(n => n.Luc).Order().ToList();
        // Chương (được học) đã đúng hết mọi bài: lúc xong = lần đúng đầu tiên muộn nhất trong chương.
        var baiTheoChuong = bai.DanhSach().Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!)
            .ToDictionary(g => g.Key, g => g.Select(b => b.Id).ToList());
        var lucTronChuong = bai.DanhSachChuong()
            .Where(c => QuyenMuc.DuocHoc(muc, c.Id) && baiTheoChuong.TryGetValue(c.Id, out var bs) && bs.Count > 0)
            .Select(c => baiTheoChuong[c.Id])
            .Where(bs => bs.All(dungDau.ContainsKey))
            .Select(bs => bs.Max(id => dungDau[id])).Order().ToList();
        // Bài đúng mà trước lần đúng đầu tiên em chưa hỏi Robo (cả "Phân tích lỗi sai") ở bài đó.
        var lucTuLuc = dungDau.Where(kv => !DaHoiRobo(u, kv.Key, kv.Value)).Select(kv => kv.Value).Order().ToList();
        var (chuoiDaiNhat, tongNgay) = thuThach?.ThongKeNgay(u) ?? (0, 0);

        var tinh = new List<(string Id, string Ten, string BieuTuong, string MoTa, string Nhom, int Moc, int HienTai, DateTimeOffset? Luc)>();
        void TheoMoc(int[] moc, string tienTo, string nhom, List<DateTimeOffset> luc, Func<int, (string Ten, string BieuTuong, string MoTa)> mo)
        {
            foreach (var m in moc)
            {
                var (ten, bt, mt) = mo(m);
                tinh.Add(($"{tienTo}-{m}", ten, bt, mt, nhom, m, luc.Count, luc.Count >= m ? luc[m - 1] : null));
            }
        }
        TheoMoc(MocBaiDung, "bai-dung", "Bài đúng", lucDung, m => m == 1
            ? ("Bài đúng đầu tiên", "🌱", "Làm đúng (qua hết test) bài đầu tiên.")
            : ($"{m} bài đúng", m switch { 10 => "⭐", 50 => "🌟", 100 => "🏆", _ => "👑" }, $"Làm đúng {m} bài khác nhau."));
        TheoMoc(MocDungNgay, "dung-ngay", "Một lần ăn ngay", lucDungNgay, m =>
            ($"Ăn ngay ×{m}", m switch { 5 => "🎯", 20 => "🏹", _ => "🚀" }, $"{m} bài đúng ngay ở lần nộp đầu tiên."));
        TheoMoc(MocTronChuong, "tron-chuong", "Trọn chương", lucTronChuong, m => m == 1
            ? ("Trọn một chương", "📗", "Làm đúng hết mọi bài của một chương.")
            : ($"Trọn {m} chương", m switch { 3 => "📚", _ => "🎓" }, $"Làm đúng hết mọi bài của {m} chương."));
        TheoMoc(MocTuLuc, "tu-luc", "Tự lực", lucTuLuc, m =>
            ($"Tự lực {m} bài", m switch { 10 => "💪", 30 => "🦾", _ => "🧠" }, $"{m} bài đúng mà em chưa hỏi Robo ở bài đó."));
        // Chuỗi ngày, số ngày thử thách: không biết chính xác lúc đạt, lấy lúc máy chủ ghi nhận.
        foreach (var m in ThuThachDichVu.MocChuoi)
            tinh.Add(($"chuoi-{m}", $"Chuỗi {m} ngày", ThuThachDichVu.BieuTuongChuoi(m), $"Làm xong thử thách mỗi ngày {m} ngày liên tiếp.",
                "Chuỗi ngày", m, chuoiDaiNhat, null));
        foreach (var m in MocThuThach)
            tinh.Add(($"thu-thach-{m}", $"{m} thử thách", m switch { 5 => "📅", 20 => "🗓️", _ => "🏅" }, $"Hoàn thành {m} thử thách mỗi ngày.",
                "Thử thách", m, tongNgay, null));

        var bayGio = _gio.GetUtcNow();
        bool Dat((string Id, string Ten, string BieuTuong, string MoTa, string Nhom, int Moc, int HienTai, DateTimeOffset? Luc) h) =>
            h.HienTai >= h.Moc;
        var daGhi = st.Lay(u);
        var moi = ghiNhan
            ? st.GhiThem(u, tinh.Where(h => Dat(h) && !daGhi.ContainsKey(h.Id))
                .Select(h => KeyValuePair.Create(h.Id, h.Luc ?? bayGio))).ToHashSet()
            : [];
        if (moi.Count > 0) daGhi = st.Lay(u);

        return tinh.Select(h =>
        {
            var coGhi = daGhi.TryGetValue(h.Id, out var luc);
            var dat = coGhi || Dat(h);
            return new HuyHieu(h.Id, h.Ten, h.BieuTuong, h.MoTa, h.Nhom, h.Moc, h.HienTai, dat,
                coGhi ? luc : dat ? h.Luc ?? bayGio : null, moi.Contains(h.Id));
        }).ToList();
    }

    bool DaHoiRobo(Guid u, string baiId, DateTimeOffset dungLuc)
    {
        if (phien?.Lay(u.ToString(), baiId) is not { } p) return false;
        lock (p.Khoa) return p.DaHien.Any(t => t.LaHocSinh && t.Luc <= dungLuc);
    }
}
