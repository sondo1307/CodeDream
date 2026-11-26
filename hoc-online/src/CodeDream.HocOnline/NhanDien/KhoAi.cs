using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.NhanDien;

/// <summary>
/// Cài đặt AI của một lớp (du-lieu/nhan-dien/lop/{lopId:N}.json). (v6) <c>BaoChat</c>: cảnh báo mới cũng vào chat cho người dạy
/// (mặc định bật; file cũ thiếu trường = bật). (v7) Lớp chưa có file cài đặt → giám sát AI BẬT (tự động, thiet-ke.md mục 52); người dạy tắt thì
/// file lưu tắt và giữ tắt. <c>PhienBan</c>: mọi lần ghi từ v7 là 7; file trước v7 (thiếu trường = 0) không phân biệt được "người dạy tắt" với
/// "mặc định tắt thừa hưởng" (v6 ghi cả bản ghi khi đổi bất kỳ công tắc nào) → bỏ <c>giamSat</c> của file đó, dùng mặc định v7 (mục 52.1).
/// </summary>
public sealed record CaiDatLopAi(bool GiamSat, bool LamGame, DateTime? DoiLuc = null, string? NguoiDoi = null, bool BaoChat = true, int PhienBan = 0)
{
    public const int PhienBanHienTai = 7;
    public static readonly CaiDatLopAi MacDinh = new(true, false);
    /// <summary>(v7) File cài đặt có nhưng đọc lỗi: tạm coi TẮT giám sát (an toàn như trước v7), không nhớ vào bộ đệm — lần sau đọc lại.</summary>
    public static readonly CaiDatLopAi LoiDoc = new(false, false);
}

/// <summary>Một dòng manifest mẫu có nhãn (không có họ tên, mục 29).</summary>
public sealed record DongManifest(string? Tep, string Nhan, string? NhanAi, double? DoTinCay, string? Luat, IReadOnlyList<string> TuKhoa,
    bool Dung, string Loai, Guid LopId, string DanhTinh, DateTime Luc, DateTime DanhGiaLuc, string Boi, string? MoHinh = null);

/// <summary>
/// Lưu trữ giám sát AI trên đĩa (mục 29):
/// <code>
/// du-lieu/nhan-dien/
///   lop/{lopId:N}.json                       cài đặt lớp
///   canh-bao/{lopId:N}/{yyyy-MM-dd}.jsonl    CanhBaoAi, mỗi dòng một bản (đánh giá = dòng mới cùng id; đọc lấy dòng sau cùng)
///   bang-chung/{lopId:N}/{id}.jpg            ảnh bằng chứng
///   nhan/{nhan}/{lopId:N}-{id}.jpg           mẫu có nhãn (không tự xoá)
///   nhan/manifest.jsonl
/// </code>
/// </summary>
public sealed partial class KhoAi(string thuMuc, NhanDienOptions o, TimeProvider gio, ILogger<KhoAi>? log = null)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    /// <summary>jsonl không có BOM (Encoding.UTF8 ghi BOM ở đầu file mới → dòng đầu manifest không đọc được bằng json.loads / JSON.parse).</summary>
    static readonly Encoding Utf8KhongBom = new UTF8Encoding(false);
    readonly ConcurrentDictionary<Guid, CaiDatLopAi> _caiDat = new();
    readonly object _ghi = new();

    [GeneratedRegex(@"^(\d{8})-\d{6}-\d{3}-[0-9a-f]{6}$")]
    private static partial Regex MauId();

    public string ThuMuc => thuMuc;
    string FileCaiDat(Guid lopId) => Path.Combine(thuMuc, "lop", lopId.ToString("N") + ".json");
    string ThuMucCanhBao(Guid lopId) => Path.Combine(thuMuc, "canh-bao", lopId.ToString("N"));
    string ThuMucBangChung(Guid lopId) => Path.Combine(thuMuc, "bang-chung", lopId.ToString("N"));
    string ThuMucNhan => Path.Combine(thuMuc, "nhan");

    // ---------- Cài đặt lớp ----------

    /// <summary>
    /// Không có file → <see cref="CaiDatLopAi.MacDinh"/> (bật). File trước v7 → giữ lamGame / baoChat, giamSat theo mặc định v7. Đọc lỗi (kể cả
    /// JSON <c>null</c>) → <see cref="CaiDatLopAi.LoiDoc"/> (tắt), không lưu bộ đệm để lần sau đọc lại.
    /// </summary>
    public CaiDatLopAi CaiDat(Guid lopId)
    {
        if (_caiDat.TryGetValue(lopId, out var daCo)) return daCo;
        var f = FileCaiDat(lopId);
        try
        {
            if (!File.Exists(f)) return _caiDat.GetOrAdd(lopId, CaiDatLopAi.MacDinh);
            var c = JsonSerializer.Deserialize<CaiDatLopAi>(File.ReadAllText(f), Json) ?? throw new JsonException("Cài đặt AI là null.");
            if (c.PhienBan < CaiDatLopAi.PhienBanHienTai) c = c with { GiamSat = CaiDatLopAi.MacDinh.GiamSat };
            return _caiDat.GetOrAdd(lopId, c);
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log?.LogWarning(e, "Đọc cài đặt AI lớp {Lop} lỗi: tạm coi tắt giám sát, lần sau đọc lại", lopId);
            return CaiDatLopAi.LoiDoc;
        }
    }

    /// <summary>Trường <c>ai</c> của TrangThaiLop: toàn cục tắt → luôn tắt.</summary>
    public AiLop TrangThai(Guid lopId) => o.Bat && CaiDat(lopId) is var c ? new AiLop(c.GiamSat, c.LamGame) : AiLop.Tat;

    public CaiDatLopAi DatCaiDat(Guid lopId, bool? giamSat, bool? lamGame, string nguoiDoi, bool? baoChat = null)
    {
        lock (_ghi)
        {
            var cu = CaiDat(lopId);
            var moi = new CaiDatLopAi(giamSat ?? cu.GiamSat, lamGame ?? cu.LamGame, gio.GetUtcNow().UtcDateTime, nguoiDoi,
                baoChat ?? cu.BaoChat, CaiDatLopAi.PhienBanHienTai);
            var f = FileCaiDat(lopId);
            Directory.CreateDirectory(Path.GetDirectoryName(f)!);
            var tam = f + ".tmp";
            File.WriteAllText(tam, JsonSerializer.Serialize(moi, Json));
            File.Move(tam, f, overwrite: true);
            _caiDat[lopId] = moi;
            return moi;
        }
    }

    // ---------- Cảnh báo ----------

    /// <summary>id = {yyyyMMdd-HHmmss-fff UTC}-{6 hex ngẫu nhiên}.</summary>
    public static string TaoId(DateTimeOffset luc) =>
        $"{luc.UtcDateTime:yyyyMMdd-HHmmss-fff}-{Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(3))}";

    public static bool IdHopLe(string? id) => id is not null && MauId().IsMatch(id);

    /// <summary>Ngày (UTC) của cảnh báo theo id: tên file jsonl.</summary>
    static string? NgayCuaId(string id) =>
        MauId().Match(id) is { Success: true } m && DateTime.TryParseExact(m.Groups[1].Value, "yyyyMMdd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d) ? d.ToString("yyyy-MM-dd") : null;

    void GhiDong(CanhBaoAi cb)
    {
        var dir = Directory.CreateDirectory(ThuMucCanhBao(cb.LopId)).FullName;
        File.AppendAllText(Path.Combine(dir, NgayCuaId(cb.Id) + ".jsonl"), JsonSerializer.Serialize(cb, Json) + "\n", Utf8KhongBom);
    }

    /// <summary>
    /// Lưu cảnh báo mới (v6: chưa có ảnh; <paramref name="choAnh"/>: máy chủ sẽ xin ảnh bằng chứng từ máy học sinh, mục 44).
    /// Trả cảnh báo đã có id.
    /// </summary>
    public CanhBaoAi LuuCanhBao(Guid lopId, CanhBaoMoi m, bool choAnh = false)
    {
        var luc = gio.GetUtcNow();
        var id = TaoId(luc);
        lock (_ghi)
        {
            var cb = new CanhBaoAi(id, luc.UtcDateTime, lopId, m.DanhTinh, m.HoTen, m.Loai, m.LyDo, m.Nhan,
                m.DoTinCay is { } d ? Math.Round(d, 3) : null, m.TuKhoa, null, null, m.Luat, choAnh, m.MoHinh);
            GhiDong(cb);
            return cb;
        }
    }

    /// <summary>
    /// (v6, mục 44) Ảnh bằng chứng tới (hoặc hết hạn khi <paramref name="anh"/> null): ghi <c>bang-chung/{lopId:N}/{idĐầu}.jpg</c>, mọi cảnh báo
    /// trong <paramref name="ids"/> được <c>anh = "{idĐầu}.jpg"</c> (hoặc null), <c>choAnh = false</c>, mỗi cảnh báo thêm một dòng jsonl.
    /// Trả các cảnh báo đã cập nhật (id không còn thì bỏ qua). Ghi ảnh lỗi → coi như không có ảnh.
    /// </summary>
    public List<CanhBaoAi> CapNhatAnh(Guid lopId, IReadOnlyList<string> ids, byte[]? anh)
    {
        var kq = new List<CanhBaoAi>();
        if (ids.Count == 0) return kq;
        lock (_ghi)
        {
            string? ten = null;
            if (anh is { Length: > 0 } && IdHopLe(ids[0]))
            {
                try
                {
                    var dir = Directory.CreateDirectory(ThuMucBangChung(lopId)).FullName;
                    ten = ids[0] + ".jpg";
                    File.WriteAllBytes(Path.Combine(dir, ten), anh);
                    DonTheoCo(lopId, giu: ten);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    log?.LogWarning(e, "Ghi ảnh bằng chứng lỗi");
                    ten = null;
                }
            }
            foreach (var id in ids.Distinct())
            {
                if (TimCanhBao(lopId, id) is not { } cb) continue;
                var moi = cb with { Anh = ten ?? cb.Anh, ChoAnh = false };
                GhiDong(moi);
                kq.Add(moi);
                // Người dạy đã bấm Đúng / Sai khi còn "Đang chờ ảnh…": ảnh tới sau thì vẫn vào bộ mẫu có nhãn (nhan/ + manifest).
                if (ten is not null && moi.DanhGia is { } dg) ChepMauNhan(moi, dg);
            }
        }
        return kq;
    }

    /// <summary>
    /// Cảnh báo còn <c>choAnh</c> quá lâu (máy chủ khởi động lại / lớp kết thúc giữa chừng nên không còn ai cập nhật): coi như không có ảnh.
    /// </summary>
    TimeSpan HanChoAnhToiDa => TimeSpan.FromSeconds(2 * Math.Max(o.ChuKyNheGiay, o.ChuKyManHinhGiay) + 30 + o.HanAnhGiay + 60);

    CanhBaoAi SuaChoAnhCu(CanhBaoAi cb, DateTimeOffset now) =>
        cb.ChoAnh && now.UtcDateTime - cb.Luc > HanChoAnhToiDa ? cb with { ChoAnh = false } : cb;

    /// <summary>Đọc một file jsonl: mỗi id lấy dòng sau cùng (dòng hỏng bỏ qua).</summary>
    static Dictionary<string, CanhBaoAi> DocFile(string f)
    {
        var ds = new Dictionary<string, CanhBaoAi>();
        if (!File.Exists(f)) return ds;
        foreach (var dong in File.ReadLines(f, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(dong)) continue;
            try { if (JsonSerializer.Deserialize<CanhBaoAi>(dong, Json) is { Id: not null } cb) ds[cb.Id] = cb; }
            catch (JsonException) { }
        }
        return ds;
    }

    public CanhBaoAi? TimCanhBao(Guid lopId, string id)
    {
        if (!IdHopLe(id) || NgayCuaId(id) is not { } ngay) return null;
        lock (_ghi)
            return DocFile(Path.Combine(ThuMucCanhBao(lopId), ngay + ".jsonl")).GetValueOrDefault(id) is { } cb
                ? SuaChoAnhCu(cb, gio.GetUtcNow()) : null;
    }

    /// <summary>Cảnh báo của lớp trong <paramref name="trong"/> gần nhất, mới trước, tối đa <paramref name="toiDa"/>.</summary>
    public List<CanhBaoAi> DanhSach(Guid lopId, TimeSpan trong, int toiDa = 200)
    {
        var now = gio.GetUtcNow();
        var tu = (now - trong).UtcDateTime;
        var ds = new List<CanhBaoAi>();
        lock (_ghi)
            for (var ngay = tu.Date; ngay <= now.UtcDateTime.Date; ngay = ngay.AddDays(1))
                ds.AddRange(DocFile(Path.Combine(ThuMucCanhBao(lopId), ngay.ToString("yyyy-MM-dd") + ".jsonl")).Values.Where(c => c.Luc >= tu)
                    .Select(c => SuaChoAnhCu(c, now)));
        return [.. ds.OrderByDescending(c => c.Luc).ThenByDescending(c => c.Id, StringComparer.Ordinal).Take(toiDa)];
    }

    public string? DuongDanAnh(Guid lopId, string ten)
    {
        if (!TenFileAnToan.HopLe(ten, ".jpg")) return null;
        var p = Path.Combine(ThuMucBangChung(lopId), ten);
        return File.Exists(p) ? p : null;
    }

    /// <summary>Nhãn mẫu: đúng → nhãn của cảnh báo (không có thì loại); sai → nhãn người dạy chọn.</summary>
    public static string NhanMau(CanhBaoAi cb, bool dung, string? nhanDung) => dung ? cb.Nhan ?? cb.Loai : nhanDung!;

    /// <summary>
    /// Đánh giá cảnh báo (mục 28.2): ghi dòng mới cùng id có danhGia; có ảnh thì chép bằng chứng sang nhan/{nhãn}/ (đánh giá lại khác
    /// nhãn thì chuyển file), thêm dòng manifest. null = không có cảnh báo.
    /// </summary>
    public CanhBaoAi? DanhGia(Guid lopId, string id, bool dung, string? nhanDung, NguoiDanhGia boi)
    {
        lock (_ghi)
        {
            if (TimCanhBao(lopId, id) is not { } cb) return null;
            var now = gio.GetUtcNow().UtcDateTime;
            var nhan = NhanMau(cb, dung, nhanDung);
            var cuNhan = cb.DanhGia is { } dg ? NhanMau(cb, dg.Dung, dg.NhanDung) : null;
            var tenMau = $"{lopId:N}-{id}.jpg";
            var dich = Path.Combine(ThuMucNhan, nhan, tenMau);
            string? tep = null;
            try
            {
                var cu = cuNhan is not null ? Path.Combine(ThuMucNhan, cuNhan, tenMau) : null;
                if (cu is not null && File.Exists(cu))
                {
                    if (cu != dich)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
                        File.Move(cu, dich, overwrite: true);
                    }
                    tep = $"{nhan}/{tenMau}";
                }
                else if (cb.Anh is { } a && DuongDanAnh(lopId, a) is { } bc)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
                    File.Copy(bc, dich, overwrite: true);
                    tep = $"{nhan}/{tenMau}";
                }
            }
            catch (IOException e) { log?.LogWarning(e, "Lưu mẫu có nhãn lỗi"); }
            var moi = cb with { DanhGia = new DanhGiaAi(dung, dung ? null : nhanDung, now, boi) };
            GhiDong(moi);
            Directory.CreateDirectory(ThuMucNhan);
            var dong = new DongManifest(tep, nhan, cb.Nhan, cb.DoTinCay, cb.Luat, cb.TuKhoa, dung, cb.Loai, lopId, cb.DanhTinh, cb.Luc, now,
                boi.DanhTinh, cb.MoHinh);
            File.AppendAllText(Path.Combine(ThuMucNhan, "manifest.jsonl"), JsonSerializer.Serialize(dong, Json) + "\n", Utf8KhongBom);
            return moi;
        }
    }

    /// <summary>Chép ảnh của cảnh báo đã đánh giá sang nhan/{nhãn}/ và thêm dòng manifest. Gọi khi giữ khoá.</summary>
    void ChepMauNhan(CanhBaoAi cb, DanhGiaAi dg)
    {
        if (cb.Anh is not { } a || DuongDanAnh(cb.LopId, a) is not { } bc) return;
        var nhan = NhanMau(cb, dg.Dung, dg.NhanDung);
        var tenMau = $"{cb.LopId:N}-{cb.Id}.jpg";
        try
        {
            var dich = Path.Combine(ThuMucNhan, nhan, tenMau);
            Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
            File.Copy(bc, dich, overwrite: true);
        }
        catch (IOException e) { log?.LogWarning(e, "Lưu mẫu có nhãn lỗi"); return; }
        var dong = new DongManifest($"{nhan}/{tenMau}", nhan, cb.Nhan, cb.DoTinCay, cb.Luat, cb.TuKhoa, dg.Dung, cb.Loai, cb.LopId, cb.DanhTinh,
            cb.Luc, dg.Luc, dg.Boi.DanhTinh, cb.MoHinh);
        File.AppendAllText(Path.Combine(ThuMucNhan, "manifest.jsonl"), JsonSerializer.Serialize(dong, Json) + "\n", Utf8KhongBom);
    }

    // ---------- Dọn ----------

    /// <summary>Xoá bằng chứng và file cảnh báo cũ hơn GiuBangChungNgay, giữ mỗi lớp ≤ BangChungToiDaMb. Không đụng nhan/.</summary>
    public int DonDep()
    {
        var han = gio.GetUtcNow().UtcDateTime - TimeSpan.FromDays(o.GiuBangChungNgay);
        var xoa = 0;
        lock (_ghi)
        {
            var bc = Path.Combine(thuMuc, "bang-chung");
            if (Directory.Exists(bc))
                foreach (var dir in Directory.EnumerateDirectories(bc))
                {
                    foreach (var f in new DirectoryInfo(dir).EnumerateFiles("*.jpg"))
                        if (LucCuaFile(f) < han) xoa += Xoa(f);
                    if (Guid.TryParseExact(Path.GetFileName(dir), "N", out var lop)) xoa += DonTheoCo(lop, null);
                }
            var cbDir = Path.Combine(thuMuc, "canh-bao");
            if (Directory.Exists(cbDir))
                foreach (var dir in Directory.EnumerateDirectories(cbDir))
                    foreach (var f in new DirectoryInfo(dir).EnumerateFiles("*.jsonl"))
                        if (DateTime.TryParseExact(Path.GetFileNameWithoutExtension(f.Name), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var ngay)
                            && ngay.AddDays(1) <= han)
                            xoa += Xoa(f);
        }
        return xoa;
    }

    /// <summary>Giờ của ảnh bằng chứng theo tên (id), không đọc được thì giờ sửa file.</summary>
    static DateTime LucCuaFile(FileInfo f) =>
        DateTime.TryParseExact(Path.GetFileNameWithoutExtension(f.Name)[..Math.Min(19, Path.GetFileNameWithoutExtension(f.Name).Length)],
            "yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var d)
            ? d : f.LastWriteTimeUtc;

    /// <summary>Bằng chứng của lớp quá BangChungToiDaMb: xoá cũ nhất (trừ <paramref name="giu"/>). Gọi khi giữ khoá.</summary>
    int DonTheoCo(Guid lopId, string? giu)
    {
        var dir = ThuMucBangChung(lopId);
        if (!Directory.Exists(dir)) return 0;
        var toiDa = (long)(o.BangChungToiDaMb * 1024 * 1024);
        var ds = new DirectoryInfo(dir).EnumerateFiles("*.jpg").OrderBy(LucCuaFile).ThenBy(f => f.Name, StringComparer.Ordinal).ToList();
        var tong = ds.Sum(f => f.Length);
        var xoa = 0;
        foreach (var f in ds)
        {
            if (tong <= toiDa) break;
            if (f.Name == giu) continue;
            tong -= f.Length;
            xoa += Xoa(f);
        }
        return xoa;
    }

    int Xoa(FileInfo f)
    {
        try { f.Delete(); return 1; }
        catch (IOException e) { log?.LogDebug(e, "Xoá {File} lỗi", f.FullName); return 0; }
    }
}
