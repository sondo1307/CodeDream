using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.NhanDien;

public sealed record YeuCauCam(DateTimeOffset? Tu, DateTimeOffset? Den, int? SoMau, int? CoMat, int? NhieuMat, int? NhinNgoai, int? NhamMat,
    int? SoMauDienThoai, int? DienThoai, double? MsTrungVi, string? Tat, string? Bac = null, int? SoMauMat = null, string[]? Thieu = null);
public sealed record YeuCauCaiDatAi(bool? GiamSat, bool? LamGame, bool? BaoChat = null);
public sealed record YeuCauDanhGiaAi(bool? Dung, string? NhanDung);
/// <summary>Phản hồi POST /ai/man-hinh (mục 43.1): không trả nhãn cho học sinh.</summary>
public sealed record KetQuaMauManHinh(string XuLy, bool CanAnh);

/// <summary>
/// Điều phối giám sát AI (mục 27–28, v6 mục 43–46). (v6) Máy chủ KHÔNG chạy mô hình: học sinh gửi nhãn + số do trình duyệt tự phân loại,
/// máy chủ kiểm hợp lệ, hợp nhất (<see cref="HopNhatAi"/>), lưu cảnh báo (<see cref="KhoAi"/>), xin ảnh bằng chứng của đúng mẫu khi đã có
/// cảnh báo (mục 44), gửi tin <c>ai</c> / <c>ai-canh-bao</c> / <c>ai-cai-dat</c> cho người dạy và gộp cảnh báo vào chat chỉ người dạy thấy
/// (<see cref="BaoChatAi"/>). Chạy nền mỗi giây: tính lại, hết hạn ảnh chờ, gửi tin chat AI, gửi các dòng đã đổi (gộp 1 tin / 2 s / lớp).
/// Các hàm ném <see cref="LoiApi"/> đúng mã của mục 28 / 43 / 44 (endpoint chỉ gọi lại).
/// </summary>
public sealed partial class DieuPhoiAi : BackgroundService
{
    public const string LoiTat = "Tính năng giám sát AI đang tắt.";
    public const string LoiMau = "Kết quả AI không hợp lệ.";
    public const string LoiKhongCanAnh = "Máy chủ không cần ảnh này.";
    const string LoiMauLon = "Kết quả AI quá lớn (tối đa 4096 byte).";
    const string LoiAnhLon = "Ảnh quá lớn (tối đa 1 MB).";
    static readonly TimeSpan GopTin = TimeSpan.FromSeconds(2);
    static readonly TimeSpan DoanTrongTin = TimeSpan.FromMinutes(30);
    const int DongMotTin = 10;
    const double DoTreToiDa = 600_000;
    const int MoHinhToiDa = 64;
    const int TuKhoaToiDa = 5;

    readonly NhanDienOptions _o;
    readonly KhoAi _kho;
    readonly HopNhatAi _hop;
    readonly KhoTrangThaiLop _khoLop;
    readonly DieuPhoiLop? _dp;
    readonly KhoChat? _chat;
    readonly TuKhoaAi _tuKhoa;
    readonly TimeProvider _gio;
    readonly ILogger<DieuPhoiAi> _log;
    readonly ConcurrentDictionary<(Guid, string), DateTimeOffset> _mauCuoi = new();
    readonly ConcurrentDictionary<(Guid, string), DateTimeOffset> _camCuoi = new();
    /// <summary>Lớp mà lần phát metadata sau khi đổi cài đặt bị lỗi: chu kỳ nền phát lại tới khi được.</summary>
    readonly ConcurrentDictionary<Guid, byte> _phatLai = new();

    public DieuPhoiAi(NhanDienOptions o, KhoAi kho, HopNhatAi hop, KhoTrangThaiLop khoLop, DieuPhoiLop? dp, KhoChat? chat, TuKhoaAi tuKhoa,
        TimeProvider gio, ILogger<DieuPhoiAi> log)
    {
        (_o, _kho, _hop, _khoLop, _dp, _chat, _tuKhoa, _gio, _log) = (o, kho, hop, khoLop, dp, chat, tuKhoa, gio, log);
    }

    [GeneratedRegex("^[0-9a-fA-F]{16}$")]
    private static partial Regex MauMaMau();

    public bool Bat => _o.Bat;

    /// <summary>Toàn cục tắt → 404.</summary>
    public void BatBuoc() { if (!_o.Bat) throw new LoiApi(404, LoiTat); }

    bool GiamSat(Guid lopId) => _o.Bat && _kho.CaiDat(lopId).GiamSat;

    NguCanhAi NguCanh(LopDangHoc l)
    {
        HashSet<string> trong;
        lock (l.Khoa) trong = [.. l.DangTrongPhong];
        var ai = TrangThai(l);
        DateTimeOffset gs;
        lock (ai.Khoa) gs = ai.GiamSatTu ??= _gio.GetUtcNow();
        return new NguCanhAi(_kho.CaiDat(l.LopId).LamGame, trong, gs);
    }

    static TrangThaiAiLop TrangThai(LopDangHoc l)
    {
        lock (l.Khoa) return l.GiamSatAi;
    }

    /// <summary>Nhớ người dạy của lớp (theo danh sách QLĐT của yêu cầu) để gửi tin lúc chạy nền.</summary>
    static void NhoNguoiDay(LopDangHoc l, LopTruyCap t)
    {
        var ds = DieuPhoiLop.NguoiDay(l, t.Lop);
        var ai = TrangThai(l);
        lock (ai.Khoa) ai.NguoiDay = ds;
    }

    /// <summary>Người dạy của lớp (mọi tin AI chỉ gửi những người này).</summary>
    static IReadOnlyCollection<string> NguoiNhan(LopDangHoc l)
    {
        var ai = TrangThai(l);
        var ds = new HashSet<string>();
        lock (ai.Khoa) ds.UnionWith(ai.NguoiDay);
        lock (l.Khoa) ds.UnionWith(l.NguoiDayDaVao);
        return ds;
    }

    // ---------- Học sinh ----------

    /// <summary>GET /ai/cau-hinh (mục 46).</summary>
    public object CauHinh(Guid lopId) => !_o.Bat ? new { bat = false } : new
    {
        bat = GiamSat(lopId),
        chuKyManHinhGiay = _o.ChuKyManHinhGiay, chuKyNheGiay = _o.ChuKyNheGiay, rongAnh = _o.RongAnh, chatLuongAnh = _o.ChatLuongAnh,
        mauCamGiay = _o.MauCamGiay, chuKyCamGiay = _o.ChuKyCamGiay,
        nguongYawDo = _o.NguongYawDo, nguongCuiDo = _o.NguongCuiDo, nguongNgangDo = _o.NguongNgangDo,
        camMocChuanGiay = _o.CamMocChuanGiay, heSoMayYeu = _o.HeSoMayYeu,
    };

    /// <summary>
    /// POST /ai/man-hinh (v6, mục 43.1): mẫu JSON nhãn + số do trình duyệt học sinh tự phân loại. 429 kiểm TRƯỚC khi đọc thân (giữ chỗ;
    /// lỗi sau đó thì trả chỗ). Trả <c>canAnh: true</c> khi máy chủ cần ảnh bằng chứng của đúng mẫu này (mục 44).
    /// </summary>
    public async Task<KetQuaMauManHinh> NhanManHinh(LopTruyCap t, LopDangHoc l, long? doDai, string? kieu, Stream than, CancellationToken ct)
    {
        BatBuoc();
        if (!GiamSat(l.LopId)) throw new LoiApi(409, "Lớp không bật giám sát AI");
        if (kieu?.Split(';')[0].Trim().ToLowerInvariant() != "application/json") throw new LoiApi(415, "Chỉ nhận JSON.");
        if (doDai > NhanDienOptions.ThanMauToiDa) throw new LoiApi(413, LoiMauLon);
        var d = t.Nguoi.DanhTinh;
        var now = _gio.GetUtcNow();
        var khoa = (l.LopId, d);
        var cach = TimeSpan.FromSeconds(0.5 * _o.ChuKyManHinhGiay);
        DateTimeOffset? truoc;
        lock (_mauCuoi)
        {
            truoc = _mauCuoi.TryGetValue(khoa, out var cuoi) ? cuoi : null;
            if (truoc is { } c0 && now - c0 < cach) throw new LoiApi(429, "Gửi kết quả AI nhanh quá.");
            _mauCuoi[khoa] = now;
        }
        MauManHinh mau;
        try { mau = KiemMau(await DocThan(than, NhanDienOptions.ThanMauToiDa, LoiMauLon, ct), _o, _tuKhoa); }
        catch
        {
            lock (_mauCuoi)
            {
                if (_mauCuoi.TryGetValue(khoa, out var v) && v == now)
                {
                    if (truoc is { } t0) _mauCuoi[khoa] = t0; else _mauCuoi.TryRemove(khoa, out _);
                }
            }
            throw;
        }
        NhoNguoiDay(l, t);
        var ai = TrangThai(l);
        if (!ConHieuLuc(l, ai)) return new KetQuaMauManHinh("bo-qua", false);
        var moi = _hop.NhanManHinh(ai, d, t.Nguoi.HoTen, mau, NguCanh(l));
        var luu = await LuuVaGui(l, ai, moi);
        if (!ConHieuLuc(l, ai))
        {
            // Lớp vừa tắt giám sát trong lúc lưu / gửi: không còn ai xin ảnh cho các cảnh báo này → báo "không có ảnh" ngay.
            await HetChoAnh(l, [.. luu.Select(c => c.Id)]);
            return new KetQuaMauManHinh("bo-qua", false);
        }
        bool canAnh;
        List<string> het;
        lock (ai.Khoa) (canAnh, het) = XinAnh(ai.HocVien[d], mau, luu, _gio.GetUtcNow());
        // Tắt giám sát chen vào giữa ConHieuLuc và XinAnh: trạng thái cũ không còn ai xử lý → hết chờ hết.
        if (!ConHieuLuc(l, ai)) { het.AddRange(LayHetChoAnh(ai, null)); canAnh = false; }
        await HetChoAnh(l, het);
        return new KetQuaMauManHinh("da-nhan", canAnh);
    }

    /// <summary>Lớp vẫn giám sát và trạng thái AI vẫn là <paramref name="ai"/> (chưa bị tắt / thay).</summary>
    bool ConHieuLuc(LopDangHoc l, TrangThaiAiLop ai) => GiamSat(l.LopId) && ReferenceEquals(TrangThai(l), ai);

    static readonly string[] TruongMau =
        ["maMau", "tab", "bac", "lyDo", "chuKyGiay", "nhan", "doTinCay", "luat", "xacSuat", "tuKhoa", "coOcr", "doTre", "moHinh"];
    static readonly string[] TruongDoTre = ["anhMs", "ocrMs", "tongMs"];

    /// <summary>
    /// Kiểm mẫu màn hình (mục 43.1). Sai → 400 "Kết quả AI không hợp lệ." (chi tiết trong <c>chiTiet</c>): thiếu / sai kiểu, trường lạ, nhãn /
    /// luật lạ, số ngoài [0, 1], xacSuat thiếu nhãn hoặc tổng ngoài [0,97; 1,03], từ khoá ngoài danh sách, chu kỳ ngoài
    /// [ChuKyManHinhGiay, ChuKyNheGiay], doTre âm / quá 600 000, moHinh quá 64 ký tự.
    /// </summary>
    public static MauManHinh KiemMau(byte[] json, NhanDienOptions o, TuKhoaAi tuKhoa)
    {
        static LoiApi Sai(string s) => new(400, LoiMau) { Them = new() { ["chiTiet"] = s } };
        JsonDocument doc;
        try { doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 4 }); }
        catch (JsonException) { throw Sai("không đọc được JSON"); }
        using (doc)
        {
            var r = doc.RootElement;
            if (r.ValueKind != JsonValueKind.Object) throw Sai("phải là đối tượng JSON");
            var f = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            foreach (var p in r.EnumerateObject())
            {
                if (!TruongMau.Contains(p.Name)) throw Sai($"trường lạ \"{p.Name}\"");
                if (!f.TryAdd(p.Name, p.Value)) throw Sai($"trường lặp \"{p.Name}\"");
            }
            bool Co(string ten) => f.TryGetValue(ten, out var v) && v.ValueKind != JsonValueKind.Null;
            string Chuoi(string ten) =>
                f.TryGetValue(ten, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : throw Sai($"thiếu / sai kiểu {ten}");
            double So(JsonElement v, string ten, double tu, double den)
            {
                if (v.ValueKind != JsonValueKind.Number || !v.TryGetDouble(out var x) || !double.IsFinite(x)) throw Sai($"sai kiểu {ten}");
                if (x < tu || x > den) throw Sai($"{ten} ngoài khoảng");
                return x;
            }

            var maMau = Chuoi("maMau");
            if (!MauMaMau().IsMatch(maMau)) throw Sai("maMau phải là 16 chữ số hex");
            var tab = Chuoi("tab") switch { "an" => true, "hien" => false, _ => throw Sai("tab phải là an / hien") };
            var bac = Chuoi("bac");
            if (!BacAi.ManHinh.Contains(bac)) throw Sai("bac");
            if (!f.TryGetValue("chuKyGiay", out var ck)) throw Sai("thiếu chuKyGiay");
            var chuKy = So(ck, "chuKyGiay", Math.Min(o.ChuKyManHinhGiay, o.ChuKyNheGiay) - 1e-6,
                Math.Max(o.ChuKyManHinhGiay, o.ChuKyNheGiay) + 1e-6);

            string? lyDo = null, nhan = null, luat = null;
            double? doTinCay = null;
            Dictionary<string, double>? xacSuat = null;
            if (bac == BacAi.Tat)
            {
                lyDo = Chuoi("lyDo");
                if (!BacAi.LyDoTat.Contains(lyDo)) throw Sai("lyDo");
                foreach (var ten in new[] { "nhan", "doTinCay", "luat", "xacSuat" })
                    if (Co(ten)) throw Sai($"bac tat thì {ten} phải null");
            }
            else
            {
                if (Co("lyDo")) throw Sai("lyDo phải null khi AI đang chạy");
                nhan = Chuoi("nhan");
                if (!NhanAi.TatCa.Contains(nhan)) throw Sai("nhan");
                luat = Chuoi("luat");
                if (!BacAi.Luat.Contains(luat)) throw Sai("luat");
                if (!f.TryGetValue("doTinCay", out var dtc)) throw Sai("thiếu doTinCay");
                doTinCay = So(dtc, "doTinCay", 0, 1);
                if (!f.TryGetValue("xacSuat", out var xs) || xs.ValueKind != JsonValueKind.Object) throw Sai("thiếu / sai kiểu xacSuat");
                xacSuat = new Dictionary<string, double>(StringComparer.Ordinal);
                foreach (var p in xs.EnumerateObject())
                {
                    if (!NhanAi.TatCa.Contains(p.Name) || xacSuat.ContainsKey(p.Name)) throw Sai($"xacSuat có nhãn lạ \"{p.Name}\"");
                    xacSuat[p.Name] = So(p.Value, "xacSuat", 0, 1);
                }
                if (xacSuat.Count != NhanAi.TatCa.Length) throw Sai("xacSuat thiếu nhãn");
                var tong = xacSuat.Values.Sum();
                if (tong < 0.97 || tong > 1.03) throw Sai("tổng xacSuat phải khoảng 1");
            }

            var tuKhoaMau = new List<string>();
            if (Co("tuKhoa"))
            {
                var tk = f["tuKhoa"];
                if (tk.ValueKind != JsonValueKind.Array) throw Sai("sai kiểu tuKhoa");
                if (tk.GetArrayLength() > TuKhoaToiDa) throw Sai("tuKhoa tối đa 5 từ");
                foreach (var x in tk.EnumerateArray())
                {
                    if (x.ValueKind != JsonValueKind.String) throw Sai("sai kiểu tuKhoa");
                    var tu = x.GetString()!;
                    // Chỉ từ trong danh sách cau-hinh.json: chữ OCR thô không bao giờ tới máy chủ.
                    if (tuKhoa.DaNap && !tuKhoa.CoTu(tu)) throw Sai("tuKhoa có từ không thuộc danh sách");
                    if (!tuKhoaMau.Contains(tu)) tuKhoaMau.Add(tu);
                }
                if (bac == BacAi.Tat && tuKhoaMau.Count > 0) throw Sai("bac tat thì tuKhoa phải rỗng");
                // Chưa nạp được danh sách (thiếu cau-hinh.json): coi mọi tuKhoa là rỗng (mục 43.1).
                if (!tuKhoa.DaNap) tuKhoaMau.Clear();
            }

            var coOcr = false;
            if (Co("coOcr"))
                coOcr = f["coOcr"].ValueKind switch
                {
                    JsonValueKind.True => true, JsonValueKind.False => false, _ => throw Sai("sai kiểu coOcr"),
                };

            DoTreMau? doTre = null;
            if (Co("doTre"))
            {
                var dt = f["doTre"];
                if (dt.ValueKind != JsonValueKind.Object) throw Sai("sai kiểu doTre");
                var ms = new Dictionary<string, double?>(StringComparer.Ordinal);
                foreach (var p in dt.EnumerateObject())
                {
                    if (!TruongDoTre.Contains(p.Name) || ms.ContainsKey(p.Name)) throw Sai($"doTre có trường lạ \"{p.Name}\"");
                    ms[p.Name] = p.Value.ValueKind == JsonValueKind.Null ? null : So(p.Value, "doTre", 0, DoTreToiDa);
                }
                doTre = new DoTreMau(ms.GetValueOrDefault("anhMs"), ms.GetValueOrDefault("ocrMs"), ms.GetValueOrDefault("tongMs"));
            }

            string? moHinh = null;
            if (Co("moHinh"))
            {
                moHinh = Chuoi("moHinh");
                if (moHinh.Length > MoHinhToiDa) throw Sai("moHinh quá dài");
            }

            return new MauManHinh(maMau.ToLowerInvariant(), tab, bac, lyDo, chuKy, nhan, doTinCay, luat, xacSuat, tuKhoaMau, coOcr, doTre,
                moHinh);
        }
    }

    /// <summary>Đọc thân (≤ <paramref name="toiDa"/> byte) vào bộ nhớ; dài hơn → 413.</summary>
    static async Task<byte[]> DocThan(Stream than, int toiDa, string loiLon, CancellationToken ct)
    {
        var buf = new byte[toiDa + 1];
        var co = 0;
        int doc;
        while (co < buf.Length && (doc = await than.ReadAsync(buf.AsMemory(co), ct)) > 0) co += doc;
        if (co == buf.Length) throw new LoiApi(413, loiLon);
        return buf[..co];
    }

    /// <summary>Đọc ảnh (≤ 1 MB, cấp bộ đệm theo Content-Length đã kiểm) vào bộ nhớ, phải bắt đầu FF D8 FF.</summary>
    static async Task<byte[]> DocAnh(Stream than, int doDai, CancellationToken ct)
    {
        var buf = new byte[Math.Min(Math.Max(doDai, 0), NhanDienOptions.AnhToiDa) + 1];
        var co = 0;
        int doc;
        while (co < buf.Length && (doc = await than.ReadAsync(buf.AsMemory(co), ct)) > 0) co += doc;
        if (co == buf.Length) throw new LoiApi(413, LoiAnhLon);   // thân dài hơn độ dài khai báo / 1 MB
        if (co < 3 || buf[0] != 0xFF || buf[1] != 0xD8 || buf[2] != 0xFF) throw new LoiApi(415, "Chỉ nhận ảnh JPEG.");
        return buf[..co];
    }

    /// <summary>Chiều rộng ảnh JPEG theo khung SOF (null: không tìm thấy SOF trước SOS / dữ liệu hỏng).</summary>
    public static int? RongJpeg(ReadOnlySpan<byte> j) => KichThuocJpeg(j)?.Rong;

    /// <summary>(Rộng, cao) ảnh JPEG theo khung SOF (null: không tìm thấy SOF trước SOS / dữ liệu hỏng).</summary>
    public static (int Rong, int Cao)? KichThuocJpeg(ReadOnlySpan<byte> j)
    {
        var i = 2;
        while (i + 3 < j.Length)
        {
            if (j[i] != 0xFF) return null;
            var m = j[i + 1];
            if (m == 0xFF) { i++; continue; }                                       // byte đệm
            if (m is 0x01 or >= 0xD0 and <= 0xD7) { i += 2; continue; }             // không có độ dài
            if (m is 0xD9 or 0xDA) return null;                                     // hết ảnh / bắt đầu dữ liệu nén trước SOF
            var dai = (j[i + 2] << 8) | j[i + 3];
            if (dai < 2) return null;
            if (m is >= 0xC0 and <= 0xCF and not 0xC4 and not 0xC8 and not 0xCC)
                return i + 8 < j.Length ? ((j[i + 7] << 8) | j[i + 8], (j[i + 5] << 8) | j[i + 6]) : null;
            i += 2 + dai;
        }
        return null;
    }

    /// <summary>
    /// POST /ai/man-hinh/{maMau}/anh (mục 44): ảnh bằng chứng của đúng mẫu máy chủ đã xin. Không đang chờ / của học sinh khác / đã nhận /
    /// quá HanAnhGiay → 404. Trả id các cảnh báo được gắn ảnh.
    /// </summary>
    public async Task<object> NhanAnhBangChung(LopTruyCap t, LopDangHoc l, string maMau, long? doDai, string? kieu, Stream than,
        CancellationToken ct)
    {
        BatBuoc();
        if (!MauMaMau().IsMatch(maMau)) throw LoiApi.SaiDuLieu("Mã mẫu không hợp lệ.");
        maMau = maMau.ToLowerInvariant();
        if (!GiamSat(l.LopId)) throw new LoiApi(409, "Lớp không bật giám sát AI");
        if (doDai is null) throw new LoiApi(411, "Thiếu độ dài ảnh.");
        if (doDai > NhanDienOptions.AnhToiDa) throw new LoiApi(413, LoiAnhLon);
        if (kieu?.Split(';')[0].Trim() != "image/jpeg") throw new LoiApi(415, "Chỉ nhận ảnh JPEG.");
        var d = t.Nguoi.DanhTinh;
        var ai = TrangThai(l);
        var now = _gio.GetUtcNow();
        YeuCauAnhAi y;
        HocVienAi? hv;
        lock (ai.Khoa)
        {
            if (!ai.HocVien.TryGetValue(d, out hv) || hv.YeuCauAnh is not { } yy || yy.MaMau != maMau || yy.DangNhan || now > yy.HetLuc)
                throw LoiApi.KhongThay(LoiKhongCanAnh);
            yy.DangNhan = true;
            y = yy;
        }
        byte[] anh;
        try
        {
            anh = await DocAnh(than, (int)doDai.Value, ct);
            var (rong, cao) = KichThuocJpeg(anh) ?? throw new LoiApi(415, "Chỉ nhận ảnh JPEG.");
            if (rong > NhanDienOptions.RongAnhToiDa) throw new LoiApi(413, $"Ảnh rộng quá (tối đa {NhanDienOptions.RongAnhToiDa} điểm ảnh).");
            // Cao cũng giới hạn: ảnh 1280×65500 một màu nén còn vài KB nhưng giải nén ra ~335 MB trên trang người dạy.
            if (cao is 0 || cao > NhanDienOptions.CaoAnhToiDa || rong is 0)
                throw new LoiApi(413, $"Ảnh cao quá (tối đa {NhanDienOptions.CaoAnhToiDa} điểm ảnh).");
        }
        catch
        {
            lock (ai.Khoa) y.DangNhan = false;   // đọc lỗi: trả chỗ (vẫn trong hạn thì gửi lại được)
            throw;
        }
        List<string> ids;
        lock (ai.Khoa)
        {
            ids = [.. y.CanhBao.Distinct()];
            if (ReferenceEquals(hv.YeuCauAnh, y)) hv.YeuCauAnh = null;
        }
        if (!ConHieuLuc(l, ai)) throw new LoiApi(409, "Lớp không bật giám sát AI");
        List<CanhBaoAi> ds;
        try { ds = _kho.CapNhatAnh(l.LopId, ids, anh); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _log.LogWarning(e, "Cập nhật ảnh bằng chứng lớp {Lop} lỗi", l.LopId);
            ds = [];
        }
        NhoNguoiDay(l, t);
        foreach (var cb in ds) await Gui(l, "ai-canh-bao", cb);
        return new { canhBao = ids };
    }

    /// <summary>Kiểm tín hiệu cam (mục 28.1 + 43.2); sai → 400.</summary>
    public static TinHieuCam KiemCam(YeuCauCam? yc)
    {
        static LoiApi Sai(string s) => LoiApi.SaiDuLieu("Tín hiệu camera không hợp lệ: " + s);
        if (yc is null) throw Sai("thiếu dữ liệu");
        if (yc.Tu is not { } tu || yc.Den is not { } den) throw Sai("thiếu tu / den");
        if (den < tu || den - tu > HopNhatAi.CuaSoCamToiDa) throw Sai("cửa sổ phải dài 0–60 giây");
        if (yc.SoMau is not { } soMau || soMau is < 0 or > 60) throw Sai("soMau phải 0–60");
        int So(int? x, int toiDa, string ten) => x is null ? 0 : x is >= 0 && x <= toiDa ? x.Value : throw Sai($"{ten} phải 0–{toiDa}");
        var soMauDt = So(yc.SoMauDienThoai, soMau, "soMauDienThoai");
        if (yc.Tat is not null && !TinHieuCam.CacTat.Contains(yc.Tat)) throw Sai("tat");
        var bac = yc.Bac ?? BacAi.DayDu;
        if (!BacAi.Cam.Contains(bac)) throw Sai("bac");
        var soMauMat = yc.SoMauMat is null ? soMau : So(yc.SoMauMat, soMau, "soMauMat");
        var nhamMat = So(yc.NhamMat, soMauMat, "nhamMat");
        var thieu = yc.Thieu ?? [];
        if (thieu.Any(x => !BacAi.Thieu.Contains(x)) || thieu.Distinct().Count() != thieu.Length) throw Sai("thieu");
        return new TinHieuCam(tu, den, soMau, So(yc.CoMat, soMau, "coMat"), So(yc.NhieuMat, soMau, "nhieuMat"),
            So(yc.NhinNgoai, soMau, "nhinNgoai"), nhamMat, soMauDt, So(yc.DienThoai, soMauDt, "dienThoai"),
            yc.MsTrungVi is { } ms && double.IsFinite(ms) ? ms : null, yc.Tat, bac, yc.SoMauMat, thieu);
    }

    /// <summary>Khoảng tối thiểu giữa hai lần gửi cam: 3 s (nhỏ hơn khi ChuKyCamGiay nhỏ, cho bộ thử).</summary>
    TimeSpan CachCam => TimeSpan.FromSeconds(Math.Min(3, 0.5 * _o.ChuKyCamGiay));

    /// <summary>POST /ai/cam.</summary>
    public async Task NhanCam(LopTruyCap t, LopDangHoc l, YeuCauCam? yc)
    {
        BatBuoc();
        var cam = KiemCam(yc);
        if (!GiamSat(l.LopId)) throw new LoiApi(409, "Lớp không bật giám sát AI");
        var d = t.Nguoi.DanhTinh;
        var now = _gio.GetUtcNow();
        lock (_camCuoi)
        {
            if (_camCuoi.TryGetValue((l.LopId, d), out var cuoi) && now - cuoi < CachCam) throw new LoiApi(429, "Gửi tín hiệu camera nhanh quá.");
            _camCuoi[(l.LopId, d)] = now;
        }
        NhoNguoiDay(l, t);
        var ai = TrangThai(l);
        await XuLyCanhBao(l, ai, _hop.NhanCam(ai, d, t.Nguoi.HoTen, cam, NguCanh(l)));
    }

    /// <summary>POST /trang-thai {tab}: ghi tab vào trạng thái AI (lớp tắt giám sát thì bỏ qua).</summary>
    public async Task NhanTab(LopTruyCap t, LopDangHoc l, bool an)
    {
        if (!GiamSat(l.LopId)) return;
        NhoNguoiDay(l, t);
        var ai = TrangThai(l);
        await XuLyCanhBao(l, ai, _hop.NhanTab(ai, t.Nguoi.DanhTinh, t.Nguoi.HoTen, an, NguCanh(l)));
    }

    // ---------- Người dạy ----------

    /// <summary>GET /ai (mục 46).</summary>
    public object DuLieuNguoiDay(LopTruyCap t, Guid lopId)
    {
        t.ChiNguoiDay();
        if (!_o.Bat) return new { bat = false };
        var c = _kho.CaiDat(lopId);
        List<DongAi> hocVien = [];
        if (c.GiamSat && _khoLop.Tim(lopId) is { } l)
        {
            NhoNguoiDay(l, t);
            var ai = TrangThai(l);
            lock (ai.Khoa) hocVien = [.. ai.HocVien.Values.Where(h => h.TrangThai is not null).Select(h => HopNhatAi.Dong(h))];
        }
        return new
        {
            bat = true,
            lop = new { giamSat = c.GiamSat, lamGame = c.LamGame, baoChat = c.BaoChat },
            hocVien,
            canhBao = _kho.DanhSach(lopId, TimeSpan.FromHours(24), 200),
        };
    }

    /// <summary>
    /// PUT /ai/cai-dat {giamSat?, lamGame?, baoChat?}: lưu, cập nhật TrangThaiLop.ai; tắt giám sát → bỏ trạng thái AI (dòng thời gian, ảnh
    /// đang chờ, hàng chờ chat); tắt baoChat → bỏ hàng chờ chat. Mọi lần đổi → topic <c>ai-cai-dat</c> tới người dạy.
    /// </summary>
    public async Task<object> DatCaiDat(LopTruyCap t, Guid lopId, YeuCauCaiDatAi? yc)
    {
        t.ChiNguoiDay();
        BatBuoc();
        if (yc is null || yc.GiamSat is null && yc.LamGame is null && yc.BaoChat is null)
            throw LoiApi.SaiDuLieu("Thiếu giamSat, lamGame hoặc baoChat.");
        var c = _kho.DatCaiDat(lopId, yc.GiamSat, yc.LamGame, t.Nguoi.HoTen, yc.BaoChat);
        string? canhBao = null;
        _log.LogInformation("Lớp {Lop}: giám sát AI {GiamSat}, làm game {LamGame}, báo chat {BaoChat} ({Nguoi})", lopId, c.GiamSat, c.LamGame,
            c.BaoChat, t.Nguoi.DanhTinh);
        if (_khoLop.Tim(lopId) is { } l)
        {
            bool doi;
            TrangThaiAiLop? cu = null;
            lock (l.Khoa)
            {
                var moi = new AiLop(c.GiamSat, c.LamGame);
                doi = l.Ai != moi;
                l.Ai = moi;
                if (!c.GiamSat) { cu = l.GiamSatAi; l.GiamSatAi = new TrangThaiAiLop(); }
            }
            if (!c.BaoChat) BaoChatAi.Bo(TrangThai(l));
            NhoNguoiDay(l, t);
            if ((doi || _phatLai.ContainsKey(lopId)) && _dp is not null && !await PhatTrangThai(l))
                canhBao = "Đã lưu cài đặt nhưng chưa báo được tới học sinh trong lớp; máy chủ sẽ tự gửi lại.";
            // Ảnh còn đang chờ của trạng thái cũ: không còn ai gửi nữa → "không có ảnh".
            if (cu is not null) await HetChoAnh(l, LayHetChoAnh(cu, null));
            await Gui(l, "ai-cai-dat", new { giamSat = c.GiamSat, lamGame = c.LamGame, baoChat = c.BaoChat });
        }
        return canhBao is null ? new { giamSat = c.GiamSat, lamGame = c.LamGame, baoChat = c.BaoChat }
            : new { giamSat = c.GiamSat, lamGame = c.LamGame, baoChat = c.BaoChat, canhBao };
    }

    /// <summary>Phát metadata lớp; lỗi → nhớ để chu kỳ nền phát lại. Trả true nếu phát được.</summary>
    async Task<bool> PhatTrangThai(LopDangHoc l)
    {
        try
        {
            await _dp!.PhatTrangThai(l);
            _phatLai.TryRemove(l.LopId, out _);
            return true;
        }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
        {
            _log.LogWarning(e, "Phát trạng thái lớp {Lop} lỗi (sẽ phát lại)", l.LopId);
            _phatLai[l.LopId] = 0;
            return false;
        }
    }

    /// <summary>POST /ai/canh-bao/{id}/danh-gia (không tạo tin chat).</summary>
    public async Task<CanhBaoAi> DanhGia(LopTruyCap t, Guid lopId, string canhBaoId, YeuCauDanhGiaAi? yc)
    {
        t.ChiNguoiDay();
        BatBuoc();
        if (yc?.Dung is not { } dung) throw LoiApi.SaiDuLieu("Thiếu dung.");
        var nhanDung = dung ? null : yc.NhanDung;
        if (!dung && (nhanDung is null || !(NhanAi.TatCa.Contains(nhanDung) || nhanDung == NhanAi.Hoc)))
            throw LoiApi.SaiDuLieu("Chọn nhãn đúng cho ảnh này.");
        var cb = (KhoAi.IdHopLe(canhBaoId) ? _kho.DanhGia(lopId, canhBaoId, dung, nhanDung, new NguoiDanhGia(t.Nguoi.DanhTinh, t.Nguoi.HoTen)) : null)
            ?? throw LoiApi.KhongThay("Không có cảnh báo này.");
        if (_khoLop.Tim(lopId) is { } l)
        {
            NhoNguoiDay(l, t);
            await Gui(l, "ai-canh-bao", cb);
        }
        return cb;
    }

    /// <summary>GET /ai/anh/{ten}: đường dẫn ảnh bằng chứng (người dạy).</summary>
    public string DuongDanAnh(LopTruyCap t, Guid lopId, string ten)
    {
        t.ChiNguoiDay();
        BatBuoc();
        return _kho.DuongDanAnh(lopId, ten) ?? throw LoiApi.KhongThay("Không có ảnh này (có thể đã hết hạn).");
    }

    // ---------- Cảnh báo, ảnh bằng chứng ----------

    /// <summary>
    /// Lưu cảnh báo mới (<c>choAnh: true</c>, mục 44), gửi <c>ai-canh-bao</c> cho người dạy, thêm vào hàng chờ chat (khi lớp bật baoChat).
    /// Bỏ hết nếu lớp vừa tắt giám sát (trạng thái <paramref name="ai"/> đã bị thay).
    /// </summary>
    async Task<List<CanhBaoAi>> LuuVaGui(LopDangHoc l, TrangThaiAiLop ai, List<CanhBaoMoi> moi)
    {
        var luu = new List<CanhBaoAi>();
        foreach (var m in moi)
        {
            if (!ConHieuLuc(l, ai)) break;
            CanhBaoAi cb;
            try { cb = _kho.LuuCanhBao(l.LopId, m, choAnh: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                _log.LogWarning(e, "Lưu cảnh báo AI lớp {Lop} lỗi", l.LopId);
                continue;
            }
            luu.Add(cb);
            _log.LogInformation("Cảnh báo AI lớp {Lop}: {DanhTinh} {Loai}", l.LopId, cb.DanhTinh, cb.Loai);
            if (_kho.CaiDat(l.LopId).BaoChat) BaoChatAi.Them(ai, cb, _gio.GetUtcNow());
            await Gui(l, "ai-canh-bao", cb);
        }
        return luu;
    }

    /// <summary>Cảnh báo phát sinh ngoài mẫu màn hình (cam, tab, chu kỳ nền): lưu, gửi, chờ ảnh của mẫu màn hình kế tiếp.</summary>
    async Task XuLyCanhBao(LopDangHoc l, TrangThaiAiLop ai, List<CanhBaoMoi> moi)
    {
        var luu = await LuuVaGui(l, ai, moi);
        if (luu.Count == 0) return;
        if (!ConHieuLuc(l, ai)) { await HetChoAnh(l, [.. luu.Select(c => c.Id)]); return; }
        var now = _gio.GetUtcNow();
        lock (ai.Khoa)
            foreach (var cb in luu)
                if (ai.HocVien.TryGetValue(cb.DanhTinh, out var hv)) ChoAnhSau(hv, cb.Id, now);
        if (!ConHieuLuc(l, ai)) await HetChoAnh(l, LayHetChoAnh(ai, null));
    }

    /// <summary>Cảnh báo cần ảnh của mẫu kế (hoặc dùng chung ảnh đang chờ). Gọi khi giữ khoá.</summary>
    void ChoAnhSau(HocVienAi hv, string id, DateTimeOffset now)
    {
        if (hv.YeuCauAnh is { } y && (y.DangNhan || now <= y.HetLuc)) { y.CanhBao.Add(id); return; }
        var han = now + _hop.HanMauKe(hv);
        if (hv.ChoMauKe is { } k) { if (k.HetLuc < han) k.HetLuc = han; }
        else hv.ChoMauKe = new ChoMauKeAi(han);
        hv.ChoMauKe.CanhBao.Add(id);
    }

    /// <summary>
    /// Mẫu màn hình vừa nhận (mục 44): có cảnh báo chơi từ chính mẫu này, hoặc cảnh báo đang chờ mẫu kế → xin ảnh của mẫu này
    /// (<c>canAnh: true</c>); mọi cảnh báo đang chờ dùng chung. Mỗi học sinh tối đa một mã mẫu đang chờ ảnh. Gọi khi giữ khoá.
    /// Trả (canAnh, id cảnh báo đã quá hạn chờ ảnh).
    /// </summary>
    (bool, List<string>) XinAnh(HocVienAi hv, MauManHinh mau, List<CanhBaoAi> luu, DateTimeOffset now)
    {
        var het = new List<string>();
        var ids = luu.Select(c => c.Id).ToList();
        if (hv.YeuCauAnh is { } y)
        {
            if (y.DangNhan || now <= y.HetLuc) { y.CanhBao.AddRange(ids); return (false, het); }
            het.AddRange(y.CanhBao);
            hv.YeuCauAnh = null;
        }
        var cho = new List<string>();
        if (hv.ChoMauKe is { } k)
        {
            (now <= k.HetLuc ? cho : het).AddRange(k.CanhBao);
            hv.ChoMauKe = null;
        }
        if (luu.Any(c => c.Loai == LoaiCanhBao.ManHinhChoi) || cho.Count > 0)
        {
            hv.YeuCauAnh = new YeuCauAnhAi(mau.MaMau, now + TimeSpan.FromSeconds(_o.HanAnhGiay), [.. cho, .. ids]);
            return (true, het);
        }
        if (ids.Count > 0)
        {
            hv.ChoMauKe = new ChoMauKeAi(now + _hop.HanMauKe(hv));
            hv.ChoMauKe.CanhBao.AddRange(ids);
        }
        return (false, het);
    }

    /// <summary>Lấy (và bỏ) các chờ ảnh đã quá hạn; <paramref name="now"/> null = lấy hết (trạng thái bị bỏ).</summary>
    static List<string> LayHetChoAnh(TrangThaiAiLop ai, DateTimeOffset? now)
    {
        var ids = new List<string>();
        lock (ai.Khoa)
            foreach (var hv in ai.HocVien.Values)
            {
                if (hv.YeuCauAnh is { } y && (now is null || !y.DangNhan && now > y.HetLuc)) { ids.AddRange(y.CanhBao); hv.YeuCauAnh = null; }
                if (hv.ChoMauKe is { } k && (now is null || now > k.HetLuc)) { ids.AddRange(k.CanhBao); hv.ChoMauKe = null; }
            }
        return ids;
    }

    /// <summary>Cảnh báo hết chờ ảnh: <c>choAnh: false</c>, <c>anh: null</c>, gửi lại <c>ai-canh-bao</c>.</summary>
    async Task HetChoAnh(LopDangHoc l, List<string> ids)
    {
        if (ids.Count == 0) return;
        List<CanhBaoAi> ds;
        try { ds = _kho.CapNhatAnh(l.LopId, [.. ids.Distinct()], null); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _log.LogWarning(e, "Cập nhật cảnh báo hết chờ ảnh lớp {Lop} lỗi", l.LopId);
            return;
        }
        foreach (var cb in ds) await Gui(l, "ai-canh-bao", cb);
    }

    // ---------- Gửi tin, chạy nền ----------

    async Task Gui(LopDangHoc l, string topic, object noiDung, IReadOnlyCollection<string>? toi = null)
    {
        if (_dp is null) return;
        toi ??= NguoiNhan(l);
        if (toi.Count == 0) return;
        try { await _dp.Gui(l, topic, noiDung, toi, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
        { _log.LogWarning(e, "Gửi {Topic} lớp {Lop} lỗi", topic, l.LopId); }
    }

    /// <summary>Hàng chờ chat đủ điều kiện → một tin "Trợ lý AI" (chỉ người dạy): lưu lịch sử chat rồi gửi topic <c>chat</c>.</summary>
    async Task GuiChatAi(LopDangHoc l, TrangThaiAiLop ai, DateTimeOffset now)
    {
        if (!_kho.CaiDat(l.LopId).BaoChat) { BaoChatAi.Bo(ai); return; }
        if (BaoChatAi.LayTin(ai, _o, now) is not { } tin) return;
        try { _chat?.Them(l.LopId, tin); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { _log.LogWarning(e, "Lưu tin chat AI lớp {Lop} lỗi", l.LopId); }
        // NguoiNhan của tin "nguoi-day" là đúng tập người dạy (không bao giờ null = cả phòng).
        var toi = LuatChat.NguoiNhan(tin, NguoiNhan(l)) ?? [];
        await Gui(l, "chat", tin, toi);
    }

    /// <summary>Một chu kỳ nền: tính lại mọi lớp đang giám sát, hết hạn ảnh chờ, tin chat AI, gửi các dòng đã đổi (internal để thử).</summary>
    internal async Task MotChuKy()
    {
        var now = _gio.GetUtcNow();
        foreach (var id in _phatLai.Keys) if (_khoLop.Tim(id) is null) _phatLai.TryRemove(id, out _);
        foreach (var l in _khoLop.TatCa())
        {
            if (_khoLop.Tim(l.LopId) != l) continue;
            if (_dp is not null && _phatLai.ContainsKey(l.LopId)) await PhatTrangThai(l);
            if (!GiamSat(l.LopId)) continue;
            var ai = TrangThai(l);
            await XuLyCanhBao(l, ai, _hop.TinhLai(ai, NguCanh(l)));
            await HetChoAnh(l, LayHetChoAnh(ai, now));
            await GuiChatAi(l, ai, now);
            List<DongAi> doi;
            lock (ai.Khoa)
            {
                if (ai.GuiAiLuc is { } g && now - g < GopTin) continue;
                var ds = ai.HocVien.Values.Where(h => h.Doi).ToList();
                if (ds.Count == 0) continue;
                foreach (var h in ds) h.Doi = false;
                ai.GuiAiLuc = now;
                doi = [.. ds.Select(h => HopNhatAi.Dong(h, now - DoanTrongTin))];
            }
            foreach (var phan in doi.Chunk(DongMotTin)) await Gui(l, "ai", new { hocVien = phan });
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        if (!_o.Bat) return;
        while (!stop.IsCancellationRequested)
        {
            try { await MotChuKy(); }
            catch (Exception e) when (!stop.IsCancellationRequested) { _log.LogWarning(e, "Chu kỳ giám sát AI lỗi"); }
            try { await Task.Delay(TimeSpan.FromSeconds(1), _gio, stop); }
            catch (TaskCanceledException) { return; }
        }
    }
}

/// <summary>Dọn bằng chứng / cảnh báo hết hạn (mục 29): lúc khởi động rồi mỗi giờ.</summary>
/// <summary>
/// Cùng hạn đó, xoá tin chat "nguoi-day" của Trợ lý AI (họ tên học sinh + lý do, mục 45) khỏi lịch sử chat của lớp: tên học sinh gắn với
/// kết luận AI không được sống lâu hơn file cảnh báo.
/// </summary>
public sealed class DonDepNhanDien(KhoAi kho, NhanDienOptions o, TimeProvider gio, ILogger<DonDepNhanDien> log, KhoChat? chat = null)
    : BackgroundService
{
    /// <summary>Một lần dọn (internal để thử). Trả (số file AI đã xoá, số tin chat AI đã bỏ).</summary>
    internal (int File, int TinChat) MotLan()
    {
        var n = kho.DonDep();
        var tin = chat?.DonTinNguoiDay(TimeSpan.FromDays(o.GiuBangChungNgay)) ?? 0;
        // Chat chỉ trong buổi: file chat của ngày trước (lớp không kết thúc đúng cách) cũng xoá luôn.
        try { chat?.DonNgayCu(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log.LogWarning(e, "Dọn chat ngày cũ lỗi"); }
        return (n, tin);
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                var (n, tin) = MotLan();
                if (n > 0 || tin > 0) log.LogInformation("Dọn giám sát AI: xoá {So} file hết hạn, {Tin} tin chat AI", n, tin);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log.LogWarning(e, "Dọn giám sát AI lỗi"); }
            try { await Task.Delay(TimeSpan.FromHours(1), gio, stop); }
            catch (TaskCanceledException) { return; }
        }
    }
}
