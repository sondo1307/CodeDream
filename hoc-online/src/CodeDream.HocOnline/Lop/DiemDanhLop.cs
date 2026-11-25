using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

// ======================= File buổi (mục 18.2) =======================

public sealed class DaGuiDiemDanh
{
    public string TrangThai { get; set; } = "";
    public DateTimeOffset? GioVao { get; set; }
}

public sealed class HocVienBuoi
{
    /// <summary>UTC (Z). Lần đầu tiên máy chủ thấy em trong buổi; không bao giờ đổi về muộn hơn.</summary>
    public DateTime? VaoLuc { get; set; }
    public bool CoPhepGv { get; set; }
    /// <summary>Yêu cầu gần nhất QLĐT đã nhận (thành công).</summary>
    public DaGuiDiemDanh? DaGui { get; set; }
    public bool CanGui { get; set; }
    /// <summary>cho-ghi | da-ghi | giu-qldt | loi | null.</summary>
    public string? DongBo { get; set; }
    public string? Loi { get; set; }
    public int LanThu { get; set; }
    public DateTime? ThuLaiLuc { get; set; }
}

public sealed class ChotBuoi
{
    public bool CanChot { get; set; }
    public DateTime? ChotLuc { get; set; }
    public string? Loi { get; set; }
    public int LanThu { get; set; }
    public DateTime? ThuLaiLuc { get; set; }
}

public sealed class GhiHinhBuoi
{
    public bool GvDaDung { get; set; }
    public int SoLanTuGhi { get; set; }
    public DateTime? LoiCuoiLuc { get; set; }
}

/// <summary>Trạng thái một buổi, lưu ở du-lieu/buoi/{lopId:N}/{buoiId:N}.json. Mọi thao tác giữ <see cref="Khoa"/>.</summary>
public sealed class FileBuoi
{
    [JsonIgnore] public object Khoa { get; } = new();

    public int PhienBanFile { get; set; } = 1;
    public Guid LopId { get; set; }
    public Guid BuoiId { get; set; }
    public DateTimeOffset BatDau { get; set; }
    public DateTimeOffset KetThuc { get; set; }
    public DateTimeOffset TuDongLuc { get; set; }
    public DateTime? BatDauOnlineLuc { get; set; }
    public Dictionary<string, HocVienBuoi> HocVien { get; set; } = [];
    public ChotBuoi Chot { get; set; } = new();
    public bool DaCanhBao { get; set; }
    public GhiHinhBuoi GhiHinh { get; set; } = new();
    public DateTime? KetThucLuc { get; set; }
    /// <summary>UTC (Z). Lần đầu máy chủ thấy người dạy ở một phòng của lớp từ giờ bắt đầu S (null = buổi chưa có thầy cô).</summary>
    public DateTime? GvCoMatLuc { get; set; }
    /// <summary>(v5) Giờ vào lớp của người dạy theo userId:N (mục 35.2). File cũ không có trường này = rỗng.</summary>
    public Dictionary<string, GvVaoBuoi> GvVao { get; set; } = [];

    /// <summary>Số lần chụp trạng thái để ghi (tăng dưới <see cref="Khoa"/>); bản cũ hơn bản đã ghi thì bỏ, không đè.</summary>
    [JsonIgnore] internal long PhienBanChup;
    /// <summary>Bản chụp mới nhất đã ghi ra đĩa (chỉ đọc / ghi khi giữ khoá ghi của <see cref="KhoBuoi"/>).</summary>
    [JsonIgnore] internal long PhienBanDaGhi;

    public HocVienBuoi Dong(Guid hocVienId)
    {
        var k = hocVienId.ToString("N");
        if (!HocVien.TryGetValue(k, out var d)) HocVien[k] = d = new HocVienBuoi();
        return d;
    }

    public HocVienBuoi? TimDong(Guid hocVienId) => HocVien.TryGetValue(hocVienId.ToString("N"), out var d) ? d : null;
}

/// <summary>
/// Giữ file buổi trong bộ nhớ và ghi ra đĩa (ghi file tạm rồi đổi tên). Khởi động: xoá file &gt; 30 ngày,
/// nạp file có tuDongLuc trong 48 giờ gần đây.
/// </summary>
public sealed class KhoBuoi
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    public static readonly TimeSpan NapTrong = TimeSpan.FromHours(48);
    static readonly TimeSpan XoaSau = TimeSpan.FromDays(30);

    readonly string _thuMuc;
    readonly TimeProvider _gio;
    readonly ILogger? _log;
    readonly ConcurrentDictionary<(Guid, Guid), FileBuoi> _buoi = new();
    readonly Lock _ghi = new();

    public KhoBuoi(string thuMuc, TimeProvider gio, ILogger<KhoBuoi>? log = null)
    {
        _thuMuc = thuMuc;
        _gio = gio;
        _log = log;
        Nap();
    }

    string DuongDan(Guid lopId, Guid buoiId) => Path.Combine(_thuMuc, lopId.ToString("N"), buoiId.ToString("N") + ".json");

    void Nap()
    {
        if (!Directory.Exists(_thuMuc)) return;
        var now = _gio.GetUtcNow();
        foreach (var f in Directory.EnumerateFiles(_thuMuc, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                if (now - File.GetLastWriteTimeUtc(f) > XoaSau) { File.Delete(f); continue; }
                var b = JsonSerializer.Deserialize<FileBuoi>(File.ReadAllText(f), Json);
                if (b is null || b.BuoiId == Guid.Empty) continue;
                if (now - b.TuDongLuc > NapTrong) continue;
                _buoi[(b.LopId, b.BuoiId)] = b;
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
                _log?.LogWarning(e, "Đọc file buổi {File} lỗi", f);
            }
        }
    }

    public FileBuoi? Tim(Guid lopId, Guid buoiId) => _buoi.TryGetValue((lopId, buoiId), out var b) ? b : null;

    /// <summary>Lấy file buổi, chưa có thì tạo (và ghi ra đĩa). Có rồi thì cập nhật mốc giờ theo <paramref name="m"/> (QLĐT đổi giờ).</summary>
    public FileBuoi LayHoacTao(Guid lopId, MocBuoi m)
    {
        var moi = false;
        var b = _buoi.GetOrAdd((lopId, m.Id), _ =>
        {
            moi = true;
            return new FileBuoi
            {
                LopId = lopId, BuoiId = m.Id, BatDau = m.S, KetThuc = m.E, TuDongLuc = m.D,
                BatDauOnlineLuc = _gio.GetUtcNow().UtcDateTime,
            };
        });
        if (moi) Luu(b);
        else CapNhatMoc(b, m);
        return b;
    }

    /// <summary>QLĐT đổi giờ buổi: chép S / E / D mới vào file (xem <see cref="LuatDiemDanh.DoiMoc"/>) rồi ghi. true = đã đổi.</summary>
    public bool CapNhatMoc(FileBuoi f, MocBuoi m)
    {
        bool doi;
        lock (f.Khoa) doi = LuatDiemDanh.DoiMoc(f, m);
        if (doi)
        {
            _log?.LogInformation("Buổi {Buoi} lớp {Lop} đổi giờ: {S} – {E}", f.BuoiId, f.LopId, m.S, m.E);
            Luu(f);
        }
        return doi;
    }

    /// <summary>Mọi file buổi đang giữ (chưa quá 48 giờ sau lúc tự kết thúc).</summary>
    public List<FileBuoi> TatCa()
    {
        var now = _gio.GetUtcNow();
        return [.. _buoi.Values.Where(b => now - b.TuDongLuc <= NapTrong)];
    }

    /// <summary>
    /// Ghi thay nguyên file (file tạm rồi đổi tên). Gọi được khi đang giữ hoặc không giữ khoá của buổi.
    /// Hai lần lưu chen nhau: bản chụp cũ hơn bản đã ghi thì bỏ (không đè bản mới bằng bản cũ).
    /// </summary>
    public void Luu(FileBuoi b)
    {
        string json;
        long phienBan;
        lock (b.Khoa)
        {
            phienBan = ++b.PhienBanChup;
            json = JsonSerializer.Serialize(b, Json);
        }
        var p = DuongDan(b.LopId, b.BuoiId);
        lock (_ghi)
        {
            if (phienBan <= b.PhienBanDaGhi) return;
            b.PhienBanDaGhi = phienBan;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(p)!);
                var tam = p + ".tam";
                File.WriteAllText(tam, json);
                File.Move(tam, p, overwrite: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                _log?.LogWarning(e, "Ghi file buổi {File} lỗi", p);
            }
        }
    }
}

// ======================= Luật điểm danh (hàm thuần, mục 14) =======================

public sealed record QldtDong(string TrangThai, string? GhiChu, bool TuLopOnline);

/// <summary>DongDiemDanh (mục 14.4).</summary>
public sealed record DongDiemDanh(string DanhTinh, Guid HocVienId, string HoTen, string TrangThai, DateTime? VaoLuc, int? PhutMuon,
    string? CoPhep, bool DangTrongLop, QldtDong? Qldt, string? DongBo, string? Loi);

public static class LuatDiemDanh
{
    public const string CoMat = "co_mat", Tre = "tre", CoPhep = "co_phep", BoCoPhep = "bo_co_phep", Vang = "vang";
    public const string HetHan = "Hết hạn ghi sang QLĐT";
    public static readonly TimeSpan HanGhi = TimeSpan.FromHours(48);

    /// <summary>max(0, ⌊(vaoLuc − S) / 1 phút⌋).</summary>
    public static int PhutMuon(DateTimeOffset vaoLuc, DateTimeOffset s) =>
        vaoLuc <= s ? 0 : (int)Math.Floor((vaoLuc - s).TotalMinutes);

    /// <summary>tre khi phút muộn &gt; ngưỡng (mặc định 0, tức muộn từ 1 phút), không thì co_mat.</summary>
    public static string TrangThaiVao(DateTimeOffset vaoLuc, DateTimeOffset s, double nguong) =>
        PhutMuon(vaoLuc, s) > nguong ? Tre : CoMat;

    /// <summary>Giờ vào ghi nhận: không sớm hơn lúc mở lớp M (em còn ở phòng từ buổi trước).</summary>
    public static DateTimeOffset GioVaoGhiNhan(DateTimeOffset thay, DateTimeOffset m) => thay < m ? m : thay;

    /// <summary>
    /// QLĐT đổi giờ buổi (mục 18.2): chép S / E / D mới vào file. Đổi S: dòng có giờ vào gửi lại (phút muộn tính theo S mới);
    /// giờ vào sớm hơn lúc mở lớp mới (em vào theo giờ cũ) thì bỏ, quét phòng ghi lại nếu em còn trong lớp.
    /// Đổi D: báo sắp kết thúc lại; lần chốt lỗi (chưa chốt được) được thử lại ở D mới. true = có đổi.
    /// </summary>
    public static bool DoiMoc(FileBuoi f, MocBuoi m)
    {
        if (f.BatDau == m.S && f.KetThuc == m.E && f.TuDongLuc == m.D) return false;
        var doiS = f.BatDau != m.S;
        var doiD = f.TuDongLuc != m.D;
        f.BatDau = m.S;
        f.KetThuc = m.E;
        f.TuDongLuc = m.D;
        if (doiD) f.DaCanhBao = false;
        if (f.Chot.ChotLuc is null && f.Chot.Loi is not null) { f.Chot.Loi = null; f.Chot.LanThu = 0; f.Chot.ThuLaiLuc = null; }
        if (!doiS) return true;
        LuatVaoLopGv.DoiMoc(f, m);
        foreach (var d in f.HocVien.Values)
        {
            if (d.VaoLuc is { } v && v < m.M.UtcDateTime) d.VaoLuc = null;
            if (d.VaoLuc is null && d.DaGui is null && !d.CoPhepGv) continue;
            if (d.DongBo == "giu-qldt") continue;
            d.CanGui = true;
            d.LanThu = 0;
            d.ThuLaiLuc = null;
            d.Loi = null;
            d.DongBo = "cho-ghi";
        }
        return true;
    }

    /// <summary>Ghi nhận một lần thấy em vào lớp: giữ giờ vào sớm nhất. true = đổi (cần gửi QLĐT).</summary>
    public static bool GhiVao(HocVienBuoi d, DateTimeOffset luc)
    {
        if (d.VaoLuc is { } cu && cu <= luc.UtcDateTime) return false;
        d.VaoLuc = luc.UtcDateTime;
        d.CanGui = true;
        d.LanThu = 0;
        d.ThuLaiLuc = null;
        if (d.DongBo != "giu-qldt") d.DongBo = "cho-ghi";
        d.Loi = null;
        return true;
    }

    /// <summary>Yêu cầu nên gửi QLĐT cho dòng này lúc này (null = không gì để gửi).</summary>
    public static MucDiemDanhOnline? Muc(Guid hocVienId, HocVienBuoi d, DateTimeOffset s, double nguong)
    {
        if (d.VaoLuc is { } v)
        {
            var vao = Vn.Gio(new DateTimeOffset(DateTime.SpecifyKind(v, DateTimeKind.Utc)));
            return new MucDiemDanhOnline(hocVienId, TrangThaiVao(vao, s, nguong), vao);
        }
        if (d.CoPhepGv) return new MucDiemDanhOnline(hocVienId, CoPhep, null);
        if (d.DaGui?.TrangThai == CoPhep) return new MucDiemDanhOnline(hocVienId, BoCoPhep, null);
        return null;
    }

    /// <summary>Thời gian đợi trước lần thử lại thứ <paramref name="lanThu"/> (1 = lần lỗi đầu): 5 s, 15 s, 60 s, rồi 120 s.</summary>
    public static TimeSpan ThuLaiSau(int lanThu) => lanThu switch
    {
        <= 1 => TimeSpan.FromSeconds(5),
        2 => TimeSpan.FromSeconds(15),
        3 => TimeSpan.FromSeconds(60),
        _ => TimeSpan.FromSeconds(120),
    };

    static bool DenHan(DateTime? thuLai, DateTimeOffset now) => thuLai is null || thuLai <= now.UtcDateTime;

    /// <summary>
    /// Dựng yêu cầu A3 từ file buổi (gộp mọi dòng đang chờ tới hạn). Chốt (chot.canChot tới hạn): items = mọi em có vaoLuc
    /// + mọi em coPhepGv + dòng đang chờ bỏ có phép; ket_thuc = true. Trả null khi không có gì để gửi.
    /// <paramref name="dongGui"/>: những dòng đang chờ được gửi trong yêu cầu này.
    /// </summary>
    public static YeuCauDiemDanhOnline? DungYeuCau(FileBuoi f, DateTimeOffset now, double nguong, bool batBuoc, out List<Guid> dongGui)
    {
        dongGui = [];
        var items = new List<MucDiemDanhOnline>();
        var chot = f.Chot.CanChot && (batBuoc || DenHan(f.Chot.ThuLaiLuc, now));
        foreach (var (k, d) in f.HocVien.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            var id = Guid.ParseExact(k, "N");
            var muc = Muc(id, d, f.BatDau, nguong);
            var cho = d.CanGui && (batBuoc || DenHan(d.ThuLaiLuc, now));
            if (d.CanGui && muc is null) { d.CanGui = false; if (d.DongBo == "cho-ghi") d.DongBo = null; continue; }
            if (muc is null) continue;
            if (cho) dongGui.Add(id);
            if (cho || chot && muc.TrangThai != BoCoPhep) items.Add(muc);
        }
        if (items.Count == 0 && !chot) return null;
        return new YeuCauDiemDanhOnline(items, chot);
    }

    /// <summary>Áp kết quả A3 thành công vào file buổi. <paramref name="daGui"/>: yêu cầu vừa gửi.</summary>
    public static void ApKetQua(FileBuoi f, YeuCauDiemDanhOnline daGui, IReadOnlyCollection<Guid> dongGui, KetQuaDiemDanhOnline kq,
        DateTimeOffset now, double nguong)
    {
        var theoHv = kq.KetQua.Where(k => k.YeuCau != Vang).GroupBy(k => k.HocVienId).ToDictionary(g => g.Key, g => g.Last());
        foreach (var muc in daGui.Items)
        {
            var d = f.TimDong(muc.HocVienId);
            if (d is null) continue;
            var conChoGui = d.CanGui && !dongGui.Contains(muc.HocVienId);
            theoHv.TryGetValue(muc.HocVienId, out var k);
            if (k is { KetQua: "bo_qua" })
            {
                d.DongBo = "loi";
                d.Loi = "Học sinh không thuộc lớp này trong QLĐT";
                d.CanGui = false;
                continue;
            }
            if (k is { KetQua: "giu_nguyen", LyDo: "nguoi_da_ghi" }) d.DongBo = "giu-qldt";
            else
            {
                d.DaGui = new DaGuiDiemDanh { TrangThai = muc.TrangThai, GioVao = muc.GioVao };
                d.DongBo = "da-ghi";
            }
            d.Loi = null;
            d.LanThu = 0;
            d.ThuLaiLuc = null;
            // Dòng đổi trong lúc chờ QLĐT (vd thầy cô bỏ tích) thì vẫn còn phải gửi.
            var hienTai = Muc(muc.HocVienId, d, f.BatDau, nguong);
            d.CanGui = conChoGui || hienTai is not null && hienTai != muc && d.DongBo != "giu-qldt";
            if (d.CanGui) d.DongBo = d.DongBo == "giu-qldt" ? d.DongBo : "cho-ghi";
        }
        if (daGui.KetThuc)
        {
            f.Chot.CanChot = false;
            f.Chot.ChotLuc = now.UtcDateTime;
            f.Chot.Loi = null;
            f.Chot.LanThu = 0;
            f.Chot.ThuLaiLuc = null;
        }
    }

    /// <summary>A3 lỗi. <paramref name="coDinh"/> (400/404/409): không thử lại. Quá E + 48 giờ: thôi, ghi "Hết hạn".</summary>
    public static void ApLoi(FileBuoi f, YeuCauDiemDanhOnline daGui, IReadOnlyCollection<Guid> dongGui, string loi, bool coDinh, DateTimeOffset now)
    {
        var hetHan = now > f.KetThuc + HanGhi;
        foreach (var id in dongGui)
        {
            var d = f.TimDong(id);
            if (d is null) continue;
            if (coDinh || hetHan)
            {
                d.CanGui = false;
                d.DongBo = "loi";
                d.Loi = hetHan ? HetHan : loi;
            }
            else
            {
                d.LanThu++;
                d.ThuLaiLuc = (now + ThuLaiSau(d.LanThu)).UtcDateTime;
                d.DongBo = "cho-ghi";
            }
        }
        if (!daGui.KetThuc) return;
        if (coDinh || hetHan)
        {
            f.Chot.CanChot = false;
            f.Chot.Loi = hetHan ? HetHan : loi;
        }
        else
        {
            f.Chot.LanThu++;
            f.Chot.ThuLaiLuc = (now + ThuLaiSau(f.Chot.LanThu)).UtcDateTime;
        }
    }

    /// <summary>Ghi lại sang QLĐT (nút "Ghi lại"): đưa dòng lỗi / đang chờ và lần chốt lỗi vào hàng đợi ngay.</summary>
    public static void GhiLai(FileBuoi f)
    {
        foreach (var d in f.HocVien.Values.Where(d => d.DongBo is "loi" or "cho-ghi" || d.CanGui))
        {
            d.CanGui = true;
            d.LanThu = 0;
            d.ThuLaiLuc = null;
            d.Loi = null;
            d.DongBo = "cho-ghi";
        }
        if (f.Chot.CanChot || f.Chot.Loi is not null && f.Chot.ChotLuc is null)
        {
            f.Chot.CanChot = true;
            f.Chot.Loi = null;
            f.Chot.LanThu = 0;
            f.Chot.ThuLaiLuc = null;
        }
    }

    /// <summary>Thầy cô tích / bỏ tích "Có phép". Bỏ tích sau khi đã chốt → chốt lại (để em lại thành vắng).</summary>
    public static void DatCoPhep(FileBuoi f, Guid hocVienId, bool coPhep)
    {
        var d = f.Dong(hocVienId);
        d.CoPhepGv = coPhep;
        d.CanGui = true;
        d.LanThu = 0;
        d.ThuLaiLuc = null;
        d.Loi = null;
        d.DongBo = "cho-ghi";
        if (!coPhep && f.Chot.ChotLuc is not null) { f.Chot.CanChot = true; f.Chot.ThuLaiLuc = null; f.Chot.LanThu = 0; }
    }

    /// <summary>Dòng hiện trên bảng Điểm danh (mục 14.1, 14.4).</summary>
    public static DongDiemDanh Dong(Guid hocVienId, string hoTen, HocVienBuoi? d, QldtDong? q, bool daChot, bool dangTrongLop,
        DateTimeOffset s, double nguong)
    {
        string trangThai;
        int? phut = null;
        if (d?.VaoLuc is { } v)
        {
            phut = PhutMuon(new DateTimeOffset(DateTime.SpecifyKind(v, DateTimeKind.Utc)), s);
            trangThai = phut > nguong ? "muon" : "co-mat";
        }
        else if (d?.CoPhepGv == true || q?.TrangThai == CoPhep) trangThai = "co-phep";
        else if (daChot || q?.TrangThai == Vang) trangThai = "vang";
        else trangThai = "chua-vao";
        var coPhep = d?.CoPhepGv == true ? "gv" : q?.TrangThai == CoPhep ? "qldt" : null;
        var dongBo = d?.DongBo ?? (q is { TuLopOnline: false } ? "giu-qldt" : null);
        return new DongDiemDanh(NguoiDung.DanhTinhHocSinh(hocVienId), hocVienId, hoTen, trangThai,
            d?.VaoLuc is { } vl ? DateTime.SpecifyKind(vl, DateTimeKind.Utc) : null, phut, coPhep, dangTrongLop, q, dongBo, d?.Loi);
    }
}

// ======================= Dịch vụ điểm danh =======================

/// <summary>
/// Điểm danh lớp online (mục 14): ghi nhận học sinh vào lớp, có phép, chốt, hàng đợi gửi QLĐT (một yêu cầu A3 mỗi buổi một lúc).
/// </summary>
public sealed class DiemDanhLop(IQldtClient qldt, KhoBuoi khoBuoi, KhoTrangThaiLop kho, DieuPhoiLop dp, LichHocOptions o,
    TimeProvider gio, ILogger<DiemDanhLop> log)
{
    static readonly TimeSpan GiuA2 = TimeSpan.FromSeconds(20);

    sealed class HangDoi
    {
        public readonly SemaphoreSlim Cua = new(1, 1);
        public volatile bool ChayLai;
    }

    readonly ConcurrentDictionary<Guid, HangDoi> _hangDoi = new();
    /// <summary>A2 theo buổi: dòng QLĐT theo học viên, lỗi gần nhất.</summary>
    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, Dictionary<Guid, QldtDong> Dong, string? Loi)> _qldt = new();
    /// <summary>Tên học viên theo lớp (từ danh sách lớp của người dạy, A2).</summary>
    readonly ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, string>> _ten = new();

    public KhoBuoi KhoBuoi => khoBuoi;

    public void NhoTen(Guid lopId, IEnumerable<(Guid Id, string HoTen)> ds)
    {
        var t = _ten.GetOrAdd(lopId, _ => new());
        foreach (var (id, ten) in ds) t[id] = ten;
    }

    string Ten(Guid lopId, Guid hv) => _ten.TryGetValue(lopId, out var t) && t.TryGetValue(hv, out var s) ? s : "";

    /// <summary>Ghi nhận học sinh vào lớp lúc <paramref name="luc"/> (giữ lần sớm nhất). Trả dòng của em.</summary>
    public DongDiemDanh GhiVao(Guid lopId, MocBuoi b, Guid hocVienId, DateTimeOffset luc)
    {
        var f = khoBuoi.LayHoacTao(lopId, b);
        bool doi;
        lock (f.Khoa) doi = LuatDiemDanh.GhiVao(f.Dong(hocVienId), LuatDiemDanh.GioVaoGhiNhan(luc, b.M));
        if (doi)
        {
            khoBuoi.Luu(f); // lưu trước, rồi mới gửi QLĐT
            KichHoat(f);
            _ = BaoNguoiDay(lopId, f, [hocVienId]);
        }
        return DongCua(f, hocVienId, Ten(lopId, hocVienId));
    }

    DongDiemDanh DongCua(FileBuoi f, Guid hv, string ten)
    {
        var q = DongQldt(f.BuoiId, hv);
        var trong = kho.Tim(f.LopId) is { } l && DangTrong(l, hv);
        lock (f.Khoa)
            return LuatDiemDanh.Dong(hv, ten, f.TimDong(hv), q, f.Chot.ChotLuc is not null, trong, f.BatDau, o.NguongMuonPhut);
    }

    static bool DangTrong(LopDangHoc l, Guid hv)
    {
        lock (l.Khoa) return l.DangTrongPhong.Contains(NguoiDung.DanhTinhHocSinh(hv));
    }

    QldtDong? DongQldt(Guid buoiId, Guid hv) =>
        _qldt.TryGetValue(buoiId, out var c) && c.Dong.TryGetValue(hv, out var q) ? q : null;

    void NhoQldt(Guid buoiId, IEnumerable<DiemDanhTichHop> ds, string? loi = null) =>
        _qldt[buoiId] = (gio.GetUtcNow(), ds.GroupBy(d => d.HocVienId)
            .ToDictionary(g => g.Key, g => new QldtDong(g.Last().TrangThai, g.Last().GhiChu, g.Last().TuLopOnline)), loi);

    /// <summary>Đọc A2 (giữ 20 giây). Lỗi: trả lời lỗi, giữ dòng cũ.</summary>
    async Task<string?> NapQldt(Guid lopId, Guid buoiId, bool boQuaBoNho, CancellationToken ct)
    {
        if (!boQuaBoNho && _qldt.TryGetValue(buoiId, out var c) && gio.GetUtcNow() - c.Luc < GiuA2) return c.Loi;
        try
        {
            var a2 = await qldt.DiemDanhBuoiAsync(buoiId, ct);
            NhoTen(lopId, a2.HocVien.Select(h => (h.Id, h.HoTen)));
            NhoQldt(buoiId, a2.DiemDanh);
            return null;
        }
        catch (QldtException e)
        {
            _qldt[buoiId] = (gio.GetUtcNow(), _qldt.TryGetValue(buoiId, out var cu) ? cu.Dong : [], e.Message);
            return e.Message;
        }
    }

    /// <summary>GET /diem-danh (mục 14.4).</summary>
    public async Task<object> BangDiemDanh(LopTruyCap t, LopDangHoc l, CancellationToken ct)
    {
        var hocVien = (t.Lop.HocVien ?? []).GroupBy(h => h.Id).Select(g => g.First()).ToList();
        NhoTen(t.Lop.Id, hocVien.Select(h => (h.Id, h.HoTen)));
        MocBuoi? b;
        lock (l.Khoa) b = l.Buoi;
        if (b is null)
        {
            var rong = hocVien.OrderBy(h => h.HoTen, StringComparer.CurrentCulture).Select(h => new DongDiemDanh(
                NguoiDung.DanhTinhHocSinh(h.Id), h.Id, h.HoTen, "chua-vao", null, null, null, DangTrong(l, h.Id), null, null, null)).ToList();
            return new
            {
                buoi = (BuoiDto?)null, lyDo = o.Bat ? "khong-co-buoi" : "tat", nguongMuonPhut = o.NguongMuonPhut, daChot = false,
                chotLuc = (DateTime?)null, tomTat = TomTat(rong), hocVien = rong, loiQldt = (string?)null,
            };
        }
        var loiQldt = await NapQldt(t.Lop.Id, b.Id, false, ct);
        var f = khoBuoi.Tim(t.Lop.Id, b.Id);
        var ds = hocVien.OrderBy(h => h.HoTen, StringComparer.CurrentCulture)
            .Select(h => f is null
                ? LuatDiemDanh.Dong(h.Id, h.HoTen, null, DongQldt(b.Id, h.Id), false, DangTrong(l, h.Id), b.S, o.NguongMuonPhut)
                : DongCua(f, h.Id, h.HoTen)).ToList();
        DateTime? chotLuc = null;
        if (f is not null) lock (f.Khoa) chotLuc = f.Chot.ChotLuc;
        return new
        {
            buoi = (BuoiDto?)TinhLich.Dto(b), lyDo = (string?)null, nguongMuonPhut = o.NguongMuonPhut, daChot = chotLuc is not null,
            chotLuc, tomTat = TomTat(ds), hocVien = ds, loiQldt,
        };
    }

    static object TomTat(List<DongDiemDanh> ds) => new
    {
        coMat = ds.Count(d => d.TrangThai == "co-mat"),
        muon = ds.Count(d => d.TrangThai == "muon"),
        chuaVao = ds.Count(d => d.TrangThai == "chua-vao"),
        coPhep = ds.Count(d => d.TrangThai == "co-phep"),
        vang = ds.Count(d => d.TrangThai == "vang"),
    };

    /// <summary>POST /diem-danh/co-phep (mục 14.4).</summary>
    public async Task<DongDiemDanh> DatCoPhep(LopTruyCap t, LopDangHoc l, string danhTinh, bool coPhep, CancellationToken ct)
    {
        var hv = t.HocVien().TryGetValue(danhTinh, out var h) ? h : throw LoiApi.SaiDuLieu("Không có học sinh này trong lớp.");
        MocBuoi? b;
        lock (l.Khoa) b = l.Buoi;
        if (b is null) throw new LoiApi(409, "Không có buổi học trong QLĐT lúc này");
        NhoTen(t.Lop.Id, [(hv.Id, hv.HoTen)]);
        var f0 = khoBuoi.Tim(t.Lop.Id, b.Id);
        if (f0 is not null) lock (f0.Khoa) if (f0.TimDong(hv.Id)?.VaoLuc is not null) throw new LoiApi(409, "Học sinh đã vào lớp");
        await NapQldt(t.Lop.Id, b.Id, false, ct);
        if (DongQldt(b.Id, hv.Id) is { TuLopOnline: false })
            throw new LoiApi(409, "QLĐT đã có điểm danh do thầy cô ghi, sửa trong QLĐT");
        var f = khoBuoi.LayHoacTao(t.Lop.Id, b);
        lock (f.Khoa)
        {
            if (f.TimDong(hv.Id)?.VaoLuc is not null) throw new LoiApi(409, "Học sinh đã vào lớp");
            LuatDiemDanh.DatCoPhep(f, hv.Id, coPhep);
        }
        khoBuoi.Luu(f);
        await Task.WhenAny(GuiNgay(f), Task.Delay(TimeSpan.FromSeconds(5), gio));
        var dong = DongCua(f, hv.Id, hv.HoTen);
        _ = BaoNguoiDay(t.Lop.Id, f, [hv.Id]);
        return dong;
    }

    /// <summary>POST /diem-danh/dong-bo: gửi ngay mọi dòng đang chờ / lỗi.</summary>
    public async Task<List<DongDiemDanh>> DongBo(LopTruyCap t, LopDangHoc l)
    {
        MocBuoi? b;
        lock (l.Khoa) b = l.Buoi;
        if (b is null || khoBuoi.Tim(t.Lop.Id, b.Id) is not { } f) return [];
        NhoTen(t.Lop.Id, (t.Lop.HocVien ?? []).Select(h => (h.Id, h.HoTen)));
        lock (f.Khoa) LuatDiemDanh.GhiLai(f);
        khoBuoi.Luu(f);
        await Task.WhenAny(GuiNgay(f, batBuoc: true), Task.Delay(TimeSpan.FromSeconds(8), gio));
        List<Guid> ids;
        lock (f.Khoa) ids = [.. f.HocVien.Keys.Select(k => Guid.ParseExact(k, "N"))];
        return [.. ids.Select(id => DongCua(f, id, Ten(t.Lop.Id, id))).OrderBy(d => d.HoTen, StringComparer.CurrentCulture)];
    }

    /// <summary>
    /// Chốt điểm danh (mục 14.3): đặt chot.canChot rồi gửi ngay, đợi tối đa <paramref name="doi"/>. Trả (daChot, loi).
    /// </summary>
    public async Task<(bool DaChot, string? Loi)> Chot(FileBuoi f, TimeSpan doi)
    {
        lock (f.Khoa)
        {
            f.Chot.CanChot = true;
            f.Chot.Loi = null;
            f.Chot.LanThu = 0;
            f.Chot.ThuLaiLuc = null;
        }
        khoBuoi.Luu(f);
        await Task.WhenAny(GuiNgay(f, batBuoc: true), Task.Delay(doi, gio));
        lock (f.Khoa) return (f.Chot.ChotLuc is not null && !f.Chot.CanChot, f.Chot.Loi);
    }

    /// <summary>Có dòng / lần chốt đang chờ tới hạn gửi.</summary>
    public bool CoViecCho(FileBuoi f)
    {
        var now = gio.GetUtcNow().UtcDateTime;
        lock (f.Khoa)
            return f.Chot.CanChot && (f.Chot.ThuLaiLuc is null || f.Chot.ThuLaiLuc <= now)
                || f.HocVien.Values.Any(d => d.CanGui && (d.ThuLaiLuc is null || d.ThuLaiLuc <= now));
    }

    /// <summary>Gửi hàng đợi của buổi ở nền (không đợi).</summary>
    public void KichHoat(FileBuoi f) => _ = GuiNgay(f);

    /// <summary>
    /// Gửi hàng đợi của buổi: mỗi buổi một yêu cầu A3 một lúc. Đang có lần gửi khác thì đánh dấu chạy lại và đợi lần đó xong.
    /// </summary>
    public async Task GuiNgay(FileBuoi f, bool batBuoc = false)
    {
        var h = _hangDoi.GetOrAdd(f.BuoiId, _ => new HangDoi());
        h.ChayLai = true;
        await h.Cua.WaitAsync();
        try
        {
            for (var vong = 0; vong < 5 && (batBuoc || h.ChayLai || CoViecCho(f)); vong++)
            {
                h.ChayLai = false;
                if (!await GuiMotLan(f, batBuoc)) break;
                batBuoc = false;
            }
        }
        catch (Exception e) { log.LogWarning(e, "Gửi điểm danh buổi {Buoi} lỗi", f.BuoiId); }
        finally { h.Cua.Release(); }
    }

    /// <summary>Một yêu cầu A3. true = đã gửi (thành công hay lỗi).</summary>
    async Task<bool> GuiMotLan(FileBuoi f, bool batBuoc)
    {
        var now = gio.GetUtcNow();
        YeuCauDiemDanhOnline? yc;
        List<Guid> dongGui;
        lock (f.Khoa) yc = LuatDiemDanh.DungYeuCau(f, now, o.NguongMuonPhut, batBuoc, out dongGui);
        if (yc is null) return false;
        if (now > f.KetThuc + LuatDiemDanh.HanGhi)
        {
            lock (f.Khoa) LuatDiemDanh.ApLoi(f, yc, dongGui, LuatDiemDanh.HetHan, true, now);
            khoBuoi.Luu(f);
            await BaoNguoiDay(f.LopId, f, dongGui);
            return true;
        }
        try
        {
            var kq = await qldt.GhiDiemDanhOnlineAsync(f.BuoiId, yc);
            NhoQldt(f.BuoiId, kq.DiemDanh);
            lock (f.Khoa) LuatDiemDanh.ApKetQua(f, yc, dongGui, kq, gio.GetUtcNow(), o.NguongMuonPhut);
            khoBuoi.Luu(f);
            if (yc.KetThuc) log.LogInformation("Đã chốt điểm danh buổi {Buoi} lớp {Lop}", f.BuoiId, f.LopId);
            var doi = new HashSet<Guid>(yc.Items.Select(i => i.HocVienId));
            doi.UnionWith(kq.KetQua.Select(k => k.HocVienId));
            await BaoNguoiDay(f.LopId, f, doi, yc.KetThuc ? kq.DiemDanh.Select(d => d.HocVienId) : null);
        }
        catch (QldtException e)
        {
            var coDinh = e.Status is 400 or 404 or 409;
            log.LogWarning("Ghi điểm danh buổi {Buoi} sang QLĐT lỗi ({Ma}): {Loi}", f.BuoiId, e.Status, e.Message);
            lock (f.Khoa) LuatDiemDanh.ApLoi(f, yc, dongGui, e.Message, coDinh, gio.GetUtcNow());
            khoBuoi.Luu(f);
            await BaoNguoiDay(f.LopId, f, dongGui);
        }
        return true;
    }

    /// <summary>Gửi dữ liệu diem-danh cho người dạy đang trong lớp (các dòng vừa đổi).</summary>
    async Task BaoNguoiDay(Guid lopId, FileBuoi f, IEnumerable<Guid> hocVien, IEnumerable<Guid>? them = null)
    {
        try
        {
            if (kho.Tim(lopId) is not { } l) return;
            List<string> nguoiDay;
            lock (l.Khoa) nguoiDay = [.. l.NguoiDayDaVao];
            if (nguoiDay.Count == 0) return;
            var ids = hocVien.Concat(them ?? []).Distinct().ToList();
            if (ids.Count == 0) return;
            bool daChot;
            lock (f.Khoa) daChot = f.Chot.ChotLuc is not null;
            var dong = ids.Select(id => DongCua(f, id, Ten(lopId, id))).ToList();
            await dp.Gui(l, "diem-danh", new { hocVien = dong, daChot }, nguoiDay, CancellationToken.None);
        }
        catch (Exception e) { log.LogDebug(e, "Báo điểm danh cho người dạy lớp {Lop} lỗi", lopId); }
    }
}
