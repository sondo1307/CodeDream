using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;

namespace CodeDream.HocOnline.Lop;

public sealed record NguoiGuiTin(string DanhTinh, string Ten, string VaiTro);
public sealed record NguoiNhanTin(string DanhTinh, string Ten);

/// <summary>(v6, mục 45.1) Một cảnh báo AI nhắc trong tin chat của Trợ lý AI (không ảnh, không chữ OCR).</summary>
public sealed record CanhBaoTrongTin(string Id, string DanhTinh, string HoTen, string Loai, string LyDo);

/// <summary>
/// Pham: "ca-lop" | "rieng" | (v6) "nguoi-day". Tin riêng của học sinh có Toi = null (gửi mọi người dạy).
/// <c>CanhBao</c>: chỉ tin "nguoi-day" của Trợ lý AI (dòng jsonl cũ thiếu trường → null).
/// </summary>
public sealed record TinNhan(string Id, DateTime Luc, NguoiGuiTin Tu, string NoiDung, string Pham, NguoiNhanTin? Toi,
    IReadOnlyList<CanhBaoTrongTin>? CanhBao = null);

public sealed record YeuCauChat(string? NoiDung, string? Toi);

/// <summary>Luật chat: ai gửi được gì, ai xem được tin nào.</summary>
public static class LuatChat
{
    public const string CaLop = "ca-lop";
    public const string Rieng = "rieng";
    /// <summary>(v6, mục 45.1) Chỉ người dạy thấy. Chỉ máy chủ tạo (Trợ lý AI); <see cref="Tao"/> không bao giờ ra phạm vi này.</summary>
    public const string NguoiDay = "nguoi-day";
    /// <summary>Người gửi tin cảnh báo AI.</summary>
    public static readonly NguoiGuiTin TroLyAi = new("tro-ly-ai", "Trợ lý AI", "he-thong");
    /// <summary>(mục 56) Người gửi tin nhắc học sinh tắt camera / chia sẻ màn hình (phạm vi <see cref="NguoiDay"/>).</summary>
    public static readonly NguoiGuiTin NhacThietBi = new("nhac-thiet-bi", "Nhắc thiết bị", "he-thong");
    public const int DaiToiDa = 1000;

    /// <summary>Tạo tin theo chế độ chat của lớp. <paramref name="tenHocVien"/>: tên học sinh trong lớp theo danh tính (null = không thuộc lớp).</summary>
    public static TinNhan Tao(NguoiDung nd, string cheDoChat, YeuCauChat yc, Func<string, string?> tenHocVien, DateTimeOffset luc)
    {
        var noiDung = (yc.NoiDung ?? "").Trim();
        if (noiDung.Length == 0) throw LoiApi.SaiDuLieu("Tin nhắn trống.");
        if (noiDung.Length > DaiToiDa) throw LoiApi.SaiDuLieu($"Tin nhắn tối đa {DaiToiDa} ký tự.");

        var tu = new NguoiGuiTin(nd.DanhTinh, nd.HoTen, nd.VaiTro);
        string pham;
        NguoiNhanTin? toi = null;
        if (nd.LaHocSinh)
        {
            pham = cheDoChat switch
            {
                CheDoChat.Tat => throw LoiApi.KhongCoQuyen("Giáo viên đã tắt chat."),
                CheDoChat.ChiGv => Rieng,
                _ => CaLop,
            };
        }
        else if (string.IsNullOrWhiteSpace(yc.Toi)) pham = CaLop;
        else
        {
            var d = yc.Toi.Trim();
            var ten = d.StartsWith("hv-", StringComparison.Ordinal) ? tenHocVien(d) : null;
            if (ten is null) throw LoiApi.SaiDuLieu("Không có học sinh này trong lớp.");
            pham = Rieng;
            toi = new NguoiNhanTin(d, ten);
        }
        var id = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8));
        return new TinNhan(id, luc.UtcDateTime, tu, noiDung, pham, toi);
    }

    /// <summary>
    /// Tin "nguoi-day": chỉ người dạy (xét TRƯỚC mọi luật khác: người gửi / người nhận trùng danh tính cũng không xem được).
    /// Tin cả lớp: ai cũng xem. Tin riêng: người gửi, học sinh nhận (nếu có) và mọi người dạy.
    /// </summary>
    public static bool XemDuoc(TinNhan t, string danhTinh, bool laNguoiDay) =>
        t.Pham == NguoiDay ? laNguoiDay
            : t.Pham == CaLop || laNguoiDay || t.Tu.DanhTinh == danhTinh || t.Toi?.DanhTinh == danhTinh;

    /// <summary>
    /// Danh tính nhận tin qua LiveKit; null = cả phòng. Tin "nguoi-day": đúng tập người dạy (không bao giờ null, không thêm người gửi;
    /// tập rỗng thì không gửi cho ai).
    /// </summary>
    public static IReadOnlyCollection<string>? NguoiNhan(TinNhan t, IEnumerable<string> nguoiDay)
    {
        // Phòng hờ: danh tính học sinh (hv-…) không bao giờ nhận tin chỉ người dạy thấy.
        if (t.Pham == NguoiDay) return new HashSet<string>(nguoiDay.Where(d => !d.StartsWith("hv-", StringComparison.Ordinal)));
        if (t.Pham == CaLop) return null;
        var ds = new HashSet<string>(nguoiDay) { t.Tu.DanhTinh };
        if (t.Toi is { } toi) ds.Add(toi.DanhTinh);
        return ds;
    }
}

/// <summary>
/// Lịch sử chat theo lớp, CHỈ TRONG MỘT BUỔI: giữ trong bộ nhớ, ghi thêm vào du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl (ngày giờ VN) để
/// khởi động lại máy chủ giữa buổi không mất tin. Kết thúc lớp (<see cref="XoaLop"/>) là xoá hết; tin tới sau khi lớp đã kết thúc
/// (<paramref name="daKetThuc"/>) bị bỏ. Buổi không kết thúc đúng cách (máy chủ tắt): tin cũ hơn <see cref="GiuBuoiDo"/> không đọc lại và
/// bị dọn (<see cref="DonNgayCu"/>), nên không hiện lại ở buổi sau. Buổi học qua nửa đêm không mất tin (xét theo giờ tin cuối, không theo ngày).
/// </summary>
public sealed class KhoChat(string thuMuc, TimeProvider gio, Func<Guid, bool>? dangMo = null, Func<Guid, bool>? daKetThuc = null)
{
    public const int GiuToiDa = 2000;
    public const int TraToiDa = 300;
    /// <summary>Tin cuối của lớp cũ hơn chừng này (và lớp không đang mở) thì coi là buổi đã qua: không đọc lại, dọn đi.</summary>
    public static readonly TimeSpan GiuBuoiDo = TimeSpan.FromHours(6);
    static readonly TimeSpan Vn = TimeSpan.FromHours(7);
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    sealed class ChatMotLop { public readonly List<TinNhan> Tin = []; }
    readonly ConcurrentDictionary<Guid, Lazy<ChatMotLop>> _lop = new();

    string ThuMucLop(Guid lopId) => Path.Combine(thuMuc, lopId.ToString());
    string TenFileHomNay() => $"{gio.GetUtcNow().ToOffset(Vn):yyyy-MM-dd}.jsonl";

    // PublicationOnly: đọc file lỗi (IOException...) thì không giữ lỗi đó mãi, lần sau đọc lại.
    ChatMotLop Lay(Guid lopId) => _lop.GetOrAdd(lopId, id => new Lazy<ChatMotLop>(() => Doc(id), LazyThreadSafetyMode.PublicationOnly)).Value;

    static List<TinNhan> DocFile(string f)
    {
        var ds = new List<TinNhan>();
        foreach (var dong in File.ReadLines(f))
        {
            if (string.IsNullOrWhiteSpace(dong)) continue;
            try { if (JsonSerializer.Deserialize<TinNhan>(dong, Json) is { } t) ds.Add(t); }
            catch (JsonException) { /* dòng hỏng: bỏ qua */ }
        }
        return ds;
    }

    /// <summary>Giờ tin cuối trong thư mục lớp (null = không có tin đọc được).</summary>
    static DateTime? TinCuoi(IEnumerable<List<TinNhan>> cacFile) =>
        cacFile.SelectMany(x => x).Select(t => (DateTime?)t.Luc).DefaultIfEmpty(null).Max();

    bool CoiLaBuoiDaQua(Guid lopId, DateTime? tinCuoi) =>
        dangMo?.Invoke(lopId) != true && (tinCuoi is null || gio.GetUtcNow().UtcDateTime - tinCuoi.Value > GiuBuoiDo);

    ChatMotLop Doc(Guid lopId)
    {
        var c = new ChatMotLop();
        var dir = ThuMucLop(lopId);
        if (!Directory.Exists(dir)) return c;
        var cacFile = Directory.GetFiles(dir, "*.jsonl").Order(StringComparer.Ordinal).Select(f => (f, ds: DocFile(f))).ToList();
        if (CoiLaBuoiDaQua(lopId, TinCuoi(cacFile.Select(x => x.ds))))
        {
            foreach (var (f, _) in cacFile) XoaFile(f);
            return c;
        }
        // Buổi còn dở (vd. qua nửa đêm): đọc lại mọi file, cũ trước mới sau.
        foreach (var (_, ds) in cacFile) c.Tin.AddRange(ds);
        if (c.Tin.Count > GiuToiDa) c.Tin.RemoveRange(0, c.Tin.Count - GiuToiDa);
        return c;
    }

    static void XoaFile(string f)
    {
        try { File.Delete(f); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    /// <summary>Thêm tin. Lớp đã kết thúc (tin tới trễ sau khi bấm kết thúc) thì bỏ, trả false.</summary>
    public bool Them(Guid lopId, TinNhan t)
    {
        if (daKetThuc?.Invoke(lopId) == true) return false;
        var c = Lay(lopId);
        lock (c)
        {
            c.Tin.Add(t);
            if (c.Tin.Count > GiuToiDa) c.Tin.RemoveRange(0, c.Tin.Count - GiuToiDa);
            var dong = JsonSerializer.Serialize(t, Json) + "\n";
            for (var lan = 0; ; lan++)
            {
                try
                {
                    var dir = Directory.CreateDirectory(ThuMucLop(lopId)).FullName;
                    File.AppendAllText(Path.Combine(dir, TenFileHomNay()), dong, Encoding.UTF8);
                    break;
                }
                catch (DirectoryNotFoundException) when (lan == 0) { /* thư mục vừa bị dọn: tạo lại, ghi lại một lần */ }
            }
        }
        return true;
    }

    /// <summary>Lớp kết thúc: xoá thư mục chat của lớp rồi bỏ hết tin trong bộ nhớ. Trả số tin đã bỏ khỏi bộ nhớ.</summary>
    public int XoaLop(Guid lopId)
    {
        var c = Lay(lopId);
        lock (c)
        {
            var dir = ThuMucLop(lopId);
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); // lỗi thì giữ bộ nhớ khớp với đĩa, lần dọn sau xoá tiếp
            var n = c.Tin.Count;
            c.Tin.Clear();
            return n;
        }
    }

    /// <summary>
    /// Dọn chat của các buổi đã qua mà lớp không được kết thúc đúng cách (vd. máy chủ tắt giữa buổi): lớp không đang mở và tin cuối cũ
    /// hơn <see cref="GiuBuoiDo"/> thì xoá file và bỏ tin trong bộ nhớ. Trả số file đã xoá.
    /// </summary>
    public int DonNgayCu()
    {
        var xoa = 0;
        var daXet = new HashSet<Guid>();
        foreach (var (id, lz) in _lop)
        {
            if (!lz.IsValueCreated) continue;
            daXet.Add(id);
            var c = lz.Value;
            lock (c)
            {
                if (!CoiLaBuoiDaQua(id, c.Tin.Count > 0 ? c.Tin[^1].Luc : null)) continue;
                c.Tin.Clear();
                xoa += XoaThuMuc(ThuMucLop(id));
            }
        }
        if (!Directory.Exists(thuMuc)) return xoa;
        foreach (var dir in Directory.EnumerateDirectories(thuMuc).ToList())
        {
            if (Guid.TryParse(Path.GetFileName(dir), out var id))
            {
                if (daXet.Contains(id)) continue;
                // Lớp chưa nạp: nạp qua Lay (Doc tự xoá file của buổi đã qua), cùng khoá với Them.
                try { Lay(id); } catch (IOException) { }
                continue;
            }
            xoa += XoaThuMuc(dir);
        }
        return xoa;
    }

    static int XoaThuMuc(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return 0;
            var n = Directory.GetFiles(dir, "*.jsonl").Length;
            Directory.Delete(dir, recursive: true);
            return n;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return 0; }
    }

    /// <summary>
    /// (v6, mục 29 + 45) Xoá tin "nguoi-day" (cảnh báo của Trợ lý AI: có họ tên học sinh + lý do) cũ hơn <paramref name="giu"/>, cùng hạn
    /// với file cảnh báo AI. File của ngày đã quá hạn hẳn (ngày + 1 ≤ mốc) được ghi lại không còn dòng "nguoi-day" (file rỗng thì xoá);
    /// bộ nhớ bỏ các tin "nguoi-day" có Luc &lt; mốc. Tin chat thường không đụng tới. Trả số dòng đã bỏ khỏi đĩa.
    /// </summary>
    public int DonTinNguoiDay(TimeSpan giu)
    {
        var moc = gio.GetUtcNow() - giu;
        var bo = 0;
        foreach (var (_, lz) in _lop)
        {
            if (!lz.IsValueCreated) continue;
            var c = lz.Value;
            lock (c) c.Tin.RemoveAll(t => t.Pham == LuatChat.NguoiDay && t.Luc < moc.UtcDateTime);
        }
        if (!Directory.Exists(thuMuc)) return 0;
        // Tên file theo ngày giờ VN (+07:00): ngày D kết thúc lúc (D + 1) 00:00 giờ VN.
        var mocDiaPhuong = moc.ToOffset(Vn).DateTime;
        foreach (var dir in Directory.EnumerateDirectories(thuMuc))
        {
            var lopId = Guid.TryParse(Path.GetFileName(dir), out var g) ? g : (Guid?)null;
            foreach (var f in Directory.EnumerateFiles(dir, "*.jsonl"))
            {
                if (!DateTime.TryParseExact(Path.GetFileNameWithoutExtension(f), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out var ngay) || ngay.AddDays(1) > mocDiaPhuong) continue;
                // Khoá theo lớp (cùng khoá với Them) để không ghi đè dòng vừa thêm.
                object khoa = lopId is { } id && _lop.TryGetValue(id, out var lz) && lz.IsValueCreated ? lz.Value : new object();
                lock (khoa)
                {
                    var giuLai = new List<string>();
                    var bot = 0;
                    foreach (var dong in File.ReadLines(f))
                    {
                        if (LaDongNguoiDay(dong)) { bot++; continue; }
                        giuLai.Add(dong);
                    }
                    if (bot == 0) continue;
                    bo += bot;
                    if (giuLai.All(string.IsNullOrWhiteSpace)) { File.Delete(f); continue; }
                    var tam = f + ".tmp";
                    File.WriteAllText(tam, string.Join("\n", giuLai.Where(d => !string.IsNullOrWhiteSpace(d))) + "\n", new UTF8Encoding(false));
                    File.Move(tam, f, overwrite: true);
                }
            }
        }
        return bo;
    }

    /// <summary>Dòng jsonl là tin "nguoi-day"? Dòng hỏng (không đọc được) mà có nhắc phạm vi này cũng coi là có (xoá cho chắc).</summary>
    static bool LaDongNguoiDay(string dong)
    {
        if (string.IsNullOrWhiteSpace(dong)) return false;
        try { return JsonSerializer.Deserialize<TinNhan>(dong, Json)?.Pham == LuatChat.NguoiDay; }
        catch (JsonException) { return dong.Contains("\"" + LuatChat.NguoiDay + "\"", StringComparison.Ordinal); }
    }

    /// <summary>Tối đa 300 tin gần nhất người này được xem, cũ trước mới sau.</summary>
    public List<TinNhan> LichSu(Guid lopId, string danhTinh, bool laNguoiDay)
    {
        var c = Lay(lopId);
        lock (c)
        {
            var kq = new List<TinNhan>();
            for (var i = c.Tin.Count - 1; i >= 0 && kq.Count < TraToiDa; i--)
                if (LuatChat.XemDuoc(c.Tin[i], danhTinh, laNguoiDay)) kq.Add(c.Tin[i]);
            kq.Reverse();
            return kq;
        }
    }
}
