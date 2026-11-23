using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;

namespace CodeDream.HocOnline.Lop;

public sealed record NguoiGuiTin(string DanhTinh, string Ten, string VaiTro);
public sealed record NguoiNhanTin(string DanhTinh, string Ten);

/// <summary>Pham: "ca-lop" | "rieng". Tin riêng của học sinh có Toi = null (gửi mọi người dạy).</summary>
public sealed record TinNhan(string Id, DateTime Luc, NguoiGuiTin Tu, string NoiDung, string Pham, NguoiNhanTin? Toi);

public sealed record YeuCauChat(string? NoiDung, string? Toi);

/// <summary>Luật chat: ai gửi được gì, ai xem được tin nào.</summary>
public static class LuatChat
{
    public const string CaLop = "ca-lop";
    public const string Rieng = "rieng";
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

    /// <summary>Tin cả lớp: ai cũng xem. Tin riêng: người gửi, học sinh nhận (nếu có) và mọi người dạy.</summary>
    public static bool XemDuoc(TinNhan t, string danhTinh, bool laNguoiDay) =>
        t.Pham == CaLop || laNguoiDay || t.Tu.DanhTinh == danhTinh || t.Toi?.DanhTinh == danhTinh;

    /// <summary>Danh tính nhận tin qua LiveKit; null = cả phòng.</summary>
    public static IReadOnlyCollection<string>? NguoiNhan(TinNhan t, IEnumerable<string> nguoiDay)
    {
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
