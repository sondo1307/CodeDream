using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeDream.HocOnline.Lop;

/// <summary>Người đã bấm lưu ảnh.</summary>
public sealed record NguoiLuu(string DanhTinh, string HoTen);

/// <summary>File kèm {ten}.json của một ảnh trong thư mục lớp (mục 22.1).</summary>
public sealed record AnhThuMuc(string Ten, string DanhTinh, Guid? HocVienId, string? HoTen, string Loai,
    DateTimeOffset ChupLuc, DateTimeOffset LuuLuc, NguoiLuu LuuBoi);

/// <summary>buoi.json trong thư mục của một buổi QLĐT.</summary>
public sealed record BuoiThuMuc(Guid BuoiId, DateTimeOffset BatDau, DateTimeOffset KetThuc);

/// <summary>Một buổi để xếp ảnh vào (mục 22.2).</summary>
public sealed record BuoiUngVien(Guid Id, DateTimeOffset BatDau, DateTimeOffset KetThuc);

public sealed record VideoThuMucDto(string Ten, long CoByte, DateTime Luc, string Url);

public sealed record AnhThuMucDto(string Ten, string Url, string DanhTinh, Guid? HocVienId, string? HoTen, string Loai,
    DateTimeOffset ChupLuc, DateTimeOffset LuuLuc, NguoiLuu LuuBoi);

public sealed record BuoiThuMucDto(string Khoa, string Loai, Guid? BuoiId, DateTimeOffset BatDau, DateTimeOffset? KetThuc,
    string Nhan, List<VideoThuMucDto> Video, List<AnhThuMucDto> Anh);

public sealed record KetQuaLuuAnh(string Khoa, string Nhan, bool DaCo, AnhThuMucDto Anh);

/// <summary>
/// Thư mục lớp (mục 22): du-lieu/thu-muc-lop/{lopId:N}/{khoa}/{ten}.jpg + {ten}.json, khoa = buoi-yyyyMMdd-HHmm | ngoai-gio-yyyyMMdd.
/// Video không chép: gắn file của <see cref="KhoGhiHinh"/> vào buổi theo tên file.
/// </summary>
public sealed partial class KhoThuMucLop(string thuMuc, AnhKiemTra anhKt, KhoGhiHinh ghi, TimeProvider gio,
    long tongToiDa = KhoThuMucLop.TongMacDinh)
{
    public const long TongMacDinh = 2L * 1024 * 1024 * 1024;
    public static readonly TimeSpan BienBuoi = TimeSpan.FromMinutes(30);
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    readonly Lock _khoa = new();

    [GeneratedRegex(@"^(?<dt>hv-[0-9a-f]{32})-(?<loai>cam|man-hinh)-(?<luc>\d{8}-\d{6}-\d{3})\.jpg$")]
    private static partial Regex MauTenAnh();

    [GeneratedRegex(@"^(buoi-\d{8}-\d{4}|ngoai-gio-\d{8})$")]
    private static partial Regex MauKhoa();

    string ThuMucLop(Guid lopId) => Path.Combine(thuMuc, lopId.ToString("N"));

    /// <summary>Đọc danh tính, loại, lúc chụp (UTC) từ tên ảnh kiểm tra; null nếu tên không đúng dạng.</summary>
    public static (string DanhTinh, string Loai, DateTimeOffset ChupLuc)? DocTenAnh(string? ten)
    {
        if (!TenFileAnToan.HopLe(ten, ".jpg")) return null;
        var m = MauTenAnh().Match(ten!);
        if (!m.Success || !DateTime.TryParseExact(m.Groups["luc"].Value, "yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var luc)) return null;
        return (m.Groups["dt"].Value, m.Groups["loai"].Value, new DateTimeOffset(luc, TimeSpan.Zero));
    }

    public static string KhoaBuoi(DateTimeOffset batDau) => $"buoi-{Vn.Gio(batDau):yyyyMMdd-HHmm}";
    public static string KhoaNgoaiGio(DateTimeOffset luc) => $"ngoai-gio-{Vn.Gio(luc):yyyyMMdd}";

    /// <summary>Buổi của ảnh chụp lúc <paramref name="chupLuc"/> (mục 22.2); null = ngoài giờ.</summary>
    public static BuoiUngVien? ChonBuoi(DateTimeOffset chupLuc, IEnumerable<BuoiUngVien> ds) =>
        ds.Where(b => b.BatDau - BienBuoi <= chupLuc && chupLuc <= b.KetThuc + BienBuoi)
            .OrderBy(b => (b.BatDau - chupLuc).Duration()).FirstOrDefault();

    /// <summary>Đường dẫn ảnh đã lưu (tìm trong mọi buổi), null nếu tên sai dạng / không có.</summary>
    public string? DuongDanAnh(Guid lopId, string ten) => TimAnh(lopId, ten) is { } k ? Path.Combine(ThuMucLop(lopId), k, ten) : null;

    string? TimAnh(Guid lopId, string ten)
    {
        if (!TenFileAnToan.HopLe(ten, ".jpg")) return null;
        var goc = new DirectoryInfo(ThuMucLop(lopId));
        if (!goc.Exists) return null;
        foreach (var d in goc.EnumerateDirectories())
            if (MauKhoa().IsMatch(d.Name) && File.Exists(Path.Combine(d.FullName, ten))) return d.Name;
        return null;
    }

    /// <summary>
    /// Chép ảnh kiểm tra <paramref name="ten"/> vào thư mục buổi (idempotent). 400 tên sai, 404 không còn ảnh, 507 đầy.
    /// </summary>
    public KetQuaLuuAnh LuuAnh(Guid lopId, string? ten, IEnumerable<BuoiUngVien> buoi,
        IReadOnlyDictionary<string, (Guid Id, string HoTen)> hocVien, NguoiLuu luuBoi)
    {
        var doc = DocTenAnh(ten) ?? throw LoiApi.SaiDuLieu("Tên ảnh không hợp lệ.");
        var tenAnh = ten!;
        var dsBuoi = buoi.ToList();
        lock (_khoa)
        {
            if (TimAnh(lopId, tenAnh) is { } daCo)
            {
                var cu = DocAnh(Path.Combine(ThuMucLop(lopId), daCo), tenAnh, lopId);
                return new KetQuaLuuAnh(daCo, Nhan(daCo, DocBuoi(Path.Combine(ThuMucLop(lopId), daCo)), cu?.ChupLuc ?? doc.ChupLuc), true,
                    cu ?? throw LoiApi.KhongThay("Không có ảnh này."));
            }
            var nguon = anhKt.DuongDan(lopId, tenAnh) ?? throw LoiApi.KhongThay("Ảnh này không còn (kho ảnh tạm đã dọn).");
            var coByte = new FileInfo(nguon).Length;
            if (TongByte(lopId) + coByte > tongToiDa) throw new LoiApi(507, "Thư mục lớp đã đầy, xoá bớt ảnh cũ.");

            var b = ChonBuoi(doc.ChupLuc, dsBuoi);
            var khoa = b is null ? KhoaNgoaiGio(doc.ChupLuc) : KhoaBuoi(b.BatDau);
            var dir = Directory.CreateDirectory(Path.Combine(ThuMucLop(lopId), khoa)).FullName;
            BuoiThuMuc? bt = null;
            if (b is not null)
            {
                bt = new BuoiThuMuc(b.Id, Vn.Gio(b.BatDau), Vn.Gio(b.KetThuc));
                GhiNguyen(Path.Combine(dir, "buoi.json"), JsonSerializer.Serialize(bt, Json));
            }
            var hv = hocVien.TryGetValue(doc.DanhTinh, out var h) ? h : ((Guid, string)?)null;
            var anh = new AnhThuMuc(tenAnh, doc.DanhTinh, hv?.Item1, hv?.Item2, doc.Loai, doc.ChupLuc, gio.GetUtcNow(), luuBoi);
            File.Copy(nguon, Path.Combine(dir, tenAnh + ".tam"), overwrite: true);
            File.Move(Path.Combine(dir, tenAnh + ".tam"), Path.Combine(dir, tenAnh), overwrite: true);
            GhiNguyen(Path.Combine(dir, Path.ChangeExtension(tenAnh, ".json")), JsonSerializer.Serialize(anh, Json));
            return new KetQuaLuuAnh(khoa, Nhan(khoa, bt, doc.ChupLuc), false, ThanhDto(lopId, anh));
        }
    }

    /// <summary>Xoá ảnh + file kèm; thư mục buổi chỉ còn buoi.json thì xoá luôn. false = không có.</summary>
    public bool XoaAnh(Guid lopId, string ten)
    {
        lock (_khoa)
        {
            if (TimAnh(lopId, ten) is not { } khoa) return false;
            var dir = Path.Combine(ThuMucLop(lopId), khoa);
            File.Delete(Path.Combine(dir, ten));
            File.Delete(Path.Combine(dir, Path.ChangeExtension(ten, ".json")));
            try
            {
                if (!Directory.EnumerateFiles(dir, "*.jpg").Any()) Directory.Delete(dir, recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* ảnh đã xoá; thư mục rỗng để lần sau */ }
            return true;
        }
    }

    /// <summary>Danh sách buổi (mục 22.3), mới nhất trước.</summary>
    /// <param name="biet">Buổi QLĐT máy chủ còn biết (buổi hiện tại + file buổi): buổi chỉ có video vẫn có giờ kết thúc + buoiId.</param>
    public List<BuoiThuMucDto> DanhSach(Guid lopId, IEnumerable<BuoiUngVien>? biet = null)
    {
        // Khoá cùng LuuAnh/XoaAnh: XoaAnh có thể xoá thư mục buổi giữa lúc đang liệt kê.
        lock (_khoa) return DanhSachKhongKhoa(lopId, biet);
    }

    List<BuoiThuMucDto> DanhSachKhongKhoa(Guid lopId, IEnumerable<BuoiUngVien>? biet)
    {
        var nhom = new Dictionary<string, (BuoiThuMuc? Buoi, List<VideoThuMucDto> Video, List<AnhThuMucDto> Anh, DateTimeOffset Som)>();
        (BuoiThuMuc?, List<VideoThuMucDto>, List<AnhThuMucDto>, DateTimeOffset) Lay(string k, DateTimeOffset luc) =>
            nhom.TryGetValue(k, out var v) ? v : (null, [], [], luc);

        foreach (var f in ghi.DanhSach(lopId))
        {
            var lucGhi = LucGhiVideo(f.Ten) ?? new DateTimeOffset(f.Luc, TimeSpan.Zero);
            var k = f.BuoiLuc is { } bl ? KhoaBuoi(bl) : KhoaNgoaiGio(lucGhi);
            var v = Lay(k, lucGhi);
            v.Item2.Add(new VideoThuMucDto(f.Ten, f.CoByte, f.Luc, $"/api/lop/{lopId}/ghi-hinh/{Uri.EscapeDataString(f.Ten)}"));
            nhom[k] = (v.Item1, v.Item2, v.Item3, f.BuoiLuc ?? Min(v.Item4, lucGhi));
        }

        var goc = new DirectoryInfo(ThuMucLop(lopId));
        if (goc.Exists)
            foreach (var d in goc.EnumerateDirectories().Where(d => MauKhoa().IsMatch(d.Name)))
            {
                List<AnhThuMucDto> ds;
                try
                {
                    ds = d.EnumerateFiles("*.jpg").Where(f => TenFileAnToan.HopLe(f.Name, ".jpg"))
                        .Select(f => DocAnh(d.FullName, f.Name, lopId)).OfType<AnhThuMucDto>().ToList();
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { continue; } // thư mục vừa bị xoá / không đọc được
                if (ds.Count == 0) continue;
                var v = Lay(d.Name, ds.Min(a => a.ChupLuc));
                v.Item3.AddRange(ds);
                var bt = DocBuoi(d.FullName);
                nhom[d.Name] = (bt ?? v.Item1, v.Item2, v.Item3, bt?.BatDau ?? Min(v.Item4, ds.Min(a => a.ChupLuc)));
            }

        foreach (var b in biet ?? [])
        {
            var k = KhoaBuoi(b.BatDau);
            if (nhom.TryGetValue(k, out var v) && v.Buoi is null)
                nhom[k] = (new BuoiThuMuc(b.Id, Vn.Gio(b.BatDau), Vn.Gio(b.KetThuc)), v.Video, v.Anh, Vn.Gio(b.BatDau));
        }

        return [.. nhom.Select(kv =>
            {
                var (bt, video, anh, som) = kv.Value;
                var laBuoi = kv.Key.StartsWith("buoi-", StringComparison.Ordinal);
                var batDau = bt?.BatDau ?? (laBuoi ? BatDauTuKhoa(kv.Key) ?? som : som);
                return new BuoiThuMucDto(kv.Key, laBuoi ? "buoi" : "ngoai-gio", bt?.BuoiId, Vn.Gio(batDau),
                    bt is null ? null : Vn.Gio(bt.KetThuc), Nhan(kv.Key, bt, batDau),
                    [.. video.OrderBy(x => LucGhiVideo(x.Ten) ?? new DateTimeOffset(x.Luc, TimeSpan.Zero))],
                    [.. anh.OrderBy(x => x.ChupLuc).ThenBy(x => x.Ten, StringComparer.Ordinal)]);
            })
            .OrderByDescending(b => b.BatDau).ThenBy(b => b.Khoa, StringComparer.Ordinal)];
    }

    static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;

    static DateTimeOffset? BatDauTuKhoa(string khoa) =>
        DateTime.TryParseExact(khoa["buoi-".Length..], "yyyyMMdd-HHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? new DateTimeOffset(d, Vn.Offset) : null;

    /// <summary>Lúc bắt đầu ghi đọc từ tên file (yyyyMMdd-HHmmss-fff, giờ VN do KhoGhiHinh.FileMoi đặt), sau tiền tố buoi-…_ nếu có.</summary>
    static DateTimeOffset? LucGhiVideo(string ten)
    {
        var s = KhoGhiHinh.BuoiLuc(ten) is null ? ten : ten[19..];
        return s.Length >= 19 && DateTime.TryParseExact(s[..19], "yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d) ? new DateTimeOffset(d, Vn.Offset) : null;
    }

    static string Nhan(string khoa, BuoiThuMuc? bt, DateTimeOffset luc)
    {
        if (khoa.StartsWith("buoi-", StringComparison.Ordinal))
        {
            var s = bt?.BatDau ?? BatDauTuKhoa(khoa) ?? luc;
            return bt is null ? $"{Vn.Thu(s)} {Vn.DdMM(s)} · {Vn.HHmm(s)}"
                : $"{Vn.Thu(s)} {Vn.DdMM(s)} · {Vn.HHmm(s)}–{Vn.HHmm(bt.KetThuc)}";
        }
        return $"Ngoài giờ {Vn.DdMM(luc)} {Vn.HHmm(luc)}";
    }

    AnhThuMucDto ThanhDto(Guid lopId, AnhThuMuc a) => new(a.Ten, $"/api/lop/{lopId}/thu-muc/anh/{Uri.EscapeDataString(a.Ten)}",
        a.DanhTinh, a.HocVienId, a.HoTen, a.Loai, a.ChupLuc, a.LuuLuc, a.LuuBoi);

    /// <summary>Đọc file kèm; thiếu / hỏng thì dựng lại từ tên ảnh.</summary>
    AnhThuMucDto? DocAnh(string dir, string ten, Guid lopId)
    {
        try
        {
            var p = Path.Combine(dir, Path.ChangeExtension(ten, ".json"));
            if (File.Exists(p) && JsonSerializer.Deserialize<AnhThuMuc>(File.ReadAllText(p), Json) is { } a && a.Ten == ten)
                return ThanhDto(lopId, a);
        }
        catch (Exception e) when (e is IOException or JsonException) { }
        return DocTenAnh(ten) is { } d
            ? ThanhDto(lopId, new AnhThuMuc(ten, d.DanhTinh, null, null, d.Loai, d.ChupLuc,
                File.GetLastWriteTimeUtc(Path.Combine(dir, ten)), new NguoiLuu("", "")))
            : null;
    }

    static BuoiThuMuc? DocBuoi(string dir)
    {
        try
        {
            var p = Path.Combine(dir, "buoi.json");
            return File.Exists(p) ? JsonSerializer.Deserialize<BuoiThuMuc>(File.ReadAllText(p), Json) : null;
        }
        catch (Exception e) when (e is IOException or JsonException) { return null; }
    }

    long TongByte(Guid lopId)
    {
        var goc = new DirectoryInfo(ThuMucLop(lopId));
        return goc.Exists ? goc.EnumerateFiles("*.jpg", SearchOption.AllDirectories).Sum(f => f.Length) : 0;
    }

    static void GhiNguyen(string p, string noiDung)
    {
        File.WriteAllText(p + ".tam", noiDung);
        File.Move(p + ".tam", p, overwrite: true);
    }
}
