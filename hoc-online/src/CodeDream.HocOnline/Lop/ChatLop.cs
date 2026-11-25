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
/// Lịch sử chat theo lớp: giữ trong bộ nhớ, ghi thêm vào du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl.
/// Lần đầu hỏi tới một lớp thì đọc lại file của ngày gần nhất (khởi động lại máy chủ không mất tin trong buổi).
/// </summary>
public sealed class KhoChat(string thuMuc, TimeProvider gio)
{
    public const int GiuToiDa = 2000;
    public const int TraToiDa = 300;
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    sealed class ChatMotLop { public readonly List<TinNhan> Tin = []; }
    readonly ConcurrentDictionary<Guid, Lazy<ChatMotLop>> _lop = new();

    string ThuMucLop(Guid lopId) => Path.Combine(thuMuc, lopId.ToString());

    // PublicationOnly: đọc file lỗi (IOException...) thì không giữ lỗi đó mãi, lần sau đọc lại.
    ChatMotLop Lay(Guid lopId) => _lop.GetOrAdd(lopId, id => new Lazy<ChatMotLop>(() => Doc(id), LazyThreadSafetyMode.PublicationOnly)).Value;

    ChatMotLop Doc(Guid lopId)
    {
        var c = new ChatMotLop();
        var dir = ThuMucLop(lopId);
        if (!Directory.Exists(dir)) return c;
        var file = Directory.GetFiles(dir, "*.jsonl").OrderDescending(StringComparer.Ordinal).FirstOrDefault();
        if (file is null) return c;
        foreach (var dong in File.ReadLines(file))
        {
            try { if (JsonSerializer.Deserialize<TinNhan>(dong, Json) is { } t) c.Tin.Add(t); }
            catch (JsonException) { /* dòng hỏng: bỏ qua */ }
        }
        if (c.Tin.Count > GiuToiDa) c.Tin.RemoveRange(0, c.Tin.Count - GiuToiDa);
        return c;
    }

    public void Them(Guid lopId, TinNhan t)
    {
        var c = Lay(lopId);
        lock (c)
        {
            c.Tin.Add(t);
            if (c.Tin.Count > GiuToiDa) c.Tin.RemoveRange(0, c.Tin.Count - GiuToiDa);
            var dir = Directory.CreateDirectory(ThuMucLop(lopId)).FullName;
            File.AppendAllText(Path.Combine(dir, $"{gio.GetLocalNow():yyyy-MM-dd}.jsonl"),
                JsonSerializer.Serialize(t, Json) + "\n", Encoding.UTF8);
        }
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
        // Tên file theo ngày giờ địa phương của máy chủ: ngày D kết thúc lúc (D + 1) 00:00 giờ địa phương.
        var mocDiaPhuong = TimeZoneInfo.ConvertTime(moc, gio.LocalTimeZone).DateTime;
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
