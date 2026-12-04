using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;

namespace CodeDream.HocOnline.Lop;

/// <summary>
/// (mục 57) Người dạy tạo câu hỏi nhanh. <c>LuaChon</c>: 2–6 lựa chọn; <c>DapAnDung</c>: chỉ số lựa chọn đúng (0..n-1; rỗng / null =
/// bình chọn, không có đáp án); <c>HenGiay</c>: null / 0 = không hẹn giờ, còn lại 10–600; <c>AnKetQua</c>: học sinh không thấy số liệu cả lớp.
/// (mục 59) <c>TinhDiem</c>: câu thi đua kiểu Kahoot — đúng thì được điểm theo tốc độ, mỗi em gửi một lần; cần đáp án đúng và hẹn giờ.
/// </summary>
public sealed record YeuCauTaoCauHoi(string? NoiDung, List<string?>? LuaChon, bool? NhieuDapAn, List<int>? DapAnDung, int? HenGiay,
    bool? AnKetQua, bool? TinhDiem = null);

/// <summary>Học sinh chọn (chỉ số lựa chọn). Gửi lại là đổi đáp án (tới khi câu hỏi đóng).</summary>
public sealed record YeuCauTraLoi(List<int>? Chon);

/// <summary>Một học sinh trả lời (chỉ người dạy thấy họ tên). <c>Diem</c>: điểm thi đua (null = câu không thi đua).</summary>
public sealed record TraLoiCauHoi(string DanhTinh, string HoTen, IReadOnlyList<int> Chon, DateTime Luc, int? Diem = null);

/// <summary>(mục 59) Một dòng bảng xếp hạng thi đua của buổi. Hạng bằng nhau khi cùng điểm và cùng số câu đúng.</summary>
public sealed record DongXepHang(int Hang, string DanhTinh, string HoTen, int Diem, int SoDung);

/// <summary>Dòng bảng xếp hạng học sinh thấy về bạn khác: không có danh tính.</summary>
public sealed record TopXepHang(int Hang, string HoTen, int Diem);

/// <summary>
/// (mục 59) Bảng xếp hạng gửi học sinh khi đóng câu thi đua: <c>Top</c> (null khi người dạy ẩn kết quả), <c>SoNguoi</c> có điểm,
/// <c>SoCau</c> câu thi đua đã đóng, <c>Toi</c> dòng của chính em (chỉ GET / POST của em; tin phát cả lớp luôn null).
/// </summary>
public sealed record BangXepHangHs(IReadOnlyList<TopXepHang>? Top, int SoNguoi, int SoCau, DongXepHang? Toi);

/// <summary>Số liệu cả lớp: số em đã trả lời, số em chọn từng lựa chọn.</summary>
public sealed record KetQuaCauHoi(int SoTraLoi, IReadOnlyList<int> Dem);

/// <summary>
/// Câu hỏi gửi cho học sinh (và tin <c>cau-hoi</c> phát cả lớp). Đang mở: KHÔNG có đáp án đúng, không số liệu.
/// Đã đóng: có <c>DapAnDung</c> (null = bình chọn) và <c>KetQua</c> (null khi người dạy ẩn kết quả).
/// <c>CuaToi</c> / <c>Dung</c>: chỉ có trong GET / POST của chính học sinh đó (tin phát cả lớp luôn null).
/// (mục 59) <c>ThiDua</c>: câu tính điểm; <c>Diem</c>: điểm của em (chỉ khi đã đóng, phần riêng); <c>BangXepHang</c>: khi đóng câu thi đua.
/// </summary>
public sealed record CauHoiHsDto(string Id, int Stt, string NoiDung, IReadOnlyList<string> LuaChon, bool NhieuDapAn, bool BinhChon,
    DateTime MoLuc, DateTime? HetLuc, bool Dong, DateTime? DongLuc, bool TuDong, IReadOnlyList<int>? DapAnDung, KetQuaCauHoi? KetQua,
    IReadOnlyList<int>? CuaToi, bool? Dung, bool ThiDua = false, int? Diem = null, BangXepHangHs? BangXepHang = null);

/// <summary>Câu hỏi cho người dạy: đủ đáp án đúng, số liệu, ai chọn gì (cả khi đang mở).</summary>
public sealed record CauHoiGvDto(string Id, int Stt, string NoiDung, IReadOnlyList<string> LuaChon, bool NhieuDapAn, bool BinhChon,
    IReadOnlyList<int> DapAnDung, int? HenGiay, bool AnKetQua, string NguoiTao, DateTime MoLuc, DateTime? HetLuc, bool Dong,
    DateTime? DongLuc, bool TuDong, KetQuaCauHoi KetQua, IReadOnlyList<TraLoiCauHoi> TraLoi, bool ThiDua = false);

/// <summary>Một câu hỏi của buổi. Mọi đọc / sửa giữ khoá của lớp (<see cref="KhoCauHoi"/>).</summary>
public sealed class CauHoi
{
    public required string Id { get; init; }
    public required int Stt { get; init; }
    public required string NoiDung { get; init; }
    public required IReadOnlyList<string> LuaChon { get; init; }
    public required bool NhieuDapAn { get; init; }
    /// <summary>Rỗng = bình chọn.</summary>
    public required IReadOnlyList<int> DapAnDung { get; init; }
    public int? HenGiay { get; init; }
    public bool AnKetQua { get; init; }
    /// <summary>(mục 59) Câu thi đua: điểm theo tốc độ, trả lời một lần.</summary>
    public bool TinhDiem { get; init; }
    public required string NguoiTao { get; init; }
    public required DateTime MoLuc { get; init; }
    public DateTime? HetLuc { get; init; }
    public DateTime? DongLuc { get; set; }
    public bool TuDong { get; set; }
    /// <summary>Danh tính học sinh → câu trả lời cuối (thứ tự chèn = thứ tự trả lời lần đầu).</summary>
    public Dictionary<string, TraLoiCauHoi> TraLoi { get; } = [];

    public bool Dong => DongLuc is not null;
    public bool BinhChon => DapAnDung.Count == 0;
}

/// <summary>Luật câu hỏi nhanh (hàm thuần): kiểm dữ liệu, chấm, dựng DTO, CSV.</summary>
public static class LuatCauHoi
{
    public const int NoiDungToiDa = 300;
    public const int LuaChonToiDa = 100;
    public const int SoLuaChonItNhat = 2;
    public const int SoLuaChonNhieuNhat = 6;
    public const int HenGiayItNhat = 10;
    public const int HenGiayNhieuNhat = 600;
    /// <summary>Mỗi buổi tối đa chừng này câu (giữ trong bộ nhớ).</summary>
    public const int ToiDaMoiBuoi = 100;
    /// <summary>(mục 59) Điểm câu thi đua trả lời đúng ngay lúc mở; đúng lúc hết giờ được một nửa.</summary>
    public const int DiemToiDa = 1000;
    /// <summary>Số dòng đầu bảng xếp hạng gửi cả lớp.</summary>
    public const int TopHocSinh = 5;

    static string Ma() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6));

    /// <summary>Kiểm yêu cầu tạo câu hỏi (sai → 400). <paramref name="stt"/>: số thứ tự trong buổi.</summary>
    public static CauHoi Tao(YeuCauTaoCauHoi? yc, NguoiDung nguoiTao, int stt, DateTimeOffset luc)
    {
        if (yc is null) throw LoiApi.SaiDuLieu("Thiếu nội dung câu hỏi.");
        var noiDung = (yc.NoiDung ?? "").Trim();
        if (noiDung.Length == 0) throw LoiApi.SaiDuLieu("Câu hỏi trống.");
        if (noiDung.Length > NoiDungToiDa) throw LoiApi.SaiDuLieu($"Câu hỏi tối đa {NoiDungToiDa} ký tự.");
        var luaChon = (yc.LuaChon ?? []).Select(x => (x ?? "").Trim()).ToList();
        if (luaChon.Count is < SoLuaChonItNhat or > SoLuaChonNhieuNhat)
            throw LoiApi.SaiDuLieu($"Cần {SoLuaChonItNhat}–{SoLuaChonNhieuNhat} lựa chọn.");
        if (luaChon.Any(x => x.Length == 0)) throw LoiApi.SaiDuLieu("Có lựa chọn trống.");
        if (luaChon.Any(x => x.Length > LuaChonToiDa)) throw LoiApi.SaiDuLieu($"Mỗi lựa chọn tối đa {LuaChonToiDa} ký tự.");
        if (luaChon.Distinct(StringComparer.CurrentCultureIgnoreCase).Count() != luaChon.Count)
            throw LoiApi.SaiDuLieu("Có hai lựa chọn giống nhau.");
        var nhieu = yc.NhieuDapAn == true;
        var dung = (yc.DapAnDung ?? []).ToList();
        if (dung.Any(i => i < 0 || i >= luaChon.Count)) throw LoiApi.SaiDuLieu("Đáp án đúng không có trong các lựa chọn.");
        if (dung.Distinct().Count() != dung.Count) throw LoiApi.SaiDuLieu("Đáp án đúng bị lặp.");
        if (!nhieu && dung.Count > 1) throw LoiApi.SaiDuLieu("Câu chọn một đáp án chỉ có một đáp án đúng.");
        int? hen = yc.HenGiay is null or 0 ? null : yc.HenGiay;
        if (hen is { } h && (h < HenGiayItNhat || h > HenGiayNhieuNhat))
            throw LoiApi.SaiDuLieu($"Hẹn giờ {HenGiayItNhat}–{HenGiayNhieuNhat} giây (hoặc không hẹn giờ).");
        var thiDua = yc.TinhDiem == true;
        if (thiDua && dung.Count == 0) throw LoiApi.SaiDuLieu("Câu thi đua cần chọn đáp án đúng.");
        if (thiDua && hen is null) throw LoiApi.SaiDuLieu("Câu thi đua cần hẹn giờ (điểm tính theo thời gian trả lời).");
        var mo = luc.UtcDateTime;
        return new CauHoi
        {
            Id = Ma(), Stt = stt, NoiDung = noiDung, LuaChon = luaChon, NhieuDapAn = nhieu, DapAnDung = [.. dung.Order()],
            HenGiay = hen, AnKetQua = yc.AnKetQua == true, TinhDiem = thiDua, NguoiTao = nguoiTao.HoTen, MoLuc = mo,
            HetLuc = hen is { } g ? mo.AddSeconds(g) : null,
        };
    }

    /// <summary>Kiểm lựa chọn của học sinh (sai → 400; câu đã đóng / hết giờ → 409). Trả chỉ số đã sắp xếp.</summary>
    public static IReadOnlyList<int> KiemTraLoi(CauHoi c, YeuCauTraLoi? yc, DateTimeOffset luc)
    {
        if (c.Dong || HetGio(c, luc)) throw new LoiApi(409, "Câu hỏi đã đóng.");
        var chon = (yc?.Chon ?? []).ToList();
        if (chon.Count == 0) throw LoiApi.SaiDuLieu("Chưa chọn đáp án.");
        if (chon.Any(i => i < 0 || i >= c.LuaChon.Count)) throw LoiApi.SaiDuLieu("Lựa chọn không hợp lệ.");
        if (chon.Distinct().Count() != chon.Count) throw LoiApi.SaiDuLieu("Lựa chọn bị lặp.");
        if (!c.NhieuDapAn && chon.Count > 1) throw LoiApi.SaiDuLieu("Câu này chỉ chọn một đáp án.");
        return [.. chon.Order()];
    }

    /// <summary>Có hẹn giờ và đã tới giờ (chưa chắc đã đóng).</summary>
    public static bool HetGio(CauHoi c, DateTimeOffset luc) => c.HetLuc is { } h && luc.UtcDateTime >= h;

    /// <summary>Đúng khi chọn đúng y tập đáp án đúng; bình chọn → null.</summary>
    public static bool? Cham(CauHoi c, IReadOnlyList<int>? chon) =>
        c.BinhChon || chon is null ? null : chon.Count == c.DapAnDung.Count && chon.Order().SequenceEqual(c.DapAnDung);

    /// <summary>
    /// (mục 59) Điểm thi đua: sai / thiếu → 0; đúng → <see cref="DiemToiDa"/> × (1 − t / (2 × hẹn giờ)), t = giây từ lúc mở tới lúc máy chủ
    /// nhận (giới hạn 0..hẹn giờ), làm tròn: đúng ngay được 1000, đúng sát giờ được 500. Câu không thi đua → null.
    /// </summary>
    public static int? Diem(CauHoi c, IReadOnlyList<int> chon, DateTime luc)
    {
        if (!c.TinhDiem || c.HenGiay is not { } hen) return null;
        if (Cham(c, chon) != true) return 0;
        var giay = Math.Clamp((luc - c.MoLuc).TotalSeconds, 0, hen);
        return (int)Math.Round(DiemToiDa * (1 - giay / (2.0 * hen)), MidpointRounding.AwayFromZero);
    }

    static readonly StringComparer SoTen = StringComparer.Create(new CultureInfo("vi-VN"), true);

    /// <summary>
    /// (mục 59) Bảng xếp hạng của buổi: cộng điểm các câu thi đua ĐÃ ĐÓNG (câu đang mở không tính, để không lộ đúng / sai). Chỉ em đã trả lời
    /// ít nhất một câu thi đua. Xếp theo điểm, rồi số câu đúng (cùng cả hai = cùng hạng), rồi tên.
    /// </summary>
    public static List<DongXepHang> BangXepHang(IEnumerable<CauHoi> ds)
    {
        var tong = new Dictionary<string, (string HoTen, int Diem, int SoDung)>();
        foreach (var c in ds.Where(x => x.TinhDiem && x.Dong))
            foreach (var t in c.TraLoi.Values)
            {
                var (_, diem, soDung) = tong.GetValueOrDefault(t.DanhTinh);
                tong[t.DanhTinh] = (t.HoTen, diem + (t.Diem ?? 0), soDung + (Cham(c, t.Chon) == true ? 1 : 0));
            }
        var xep = tong.OrderByDescending(kv => kv.Value.Diem).ThenByDescending(kv => kv.Value.SoDung)
            .ThenBy(kv => kv.Value.HoTen, SoTen).ToList();
        var kq = new List<DongXepHang>(xep.Count);
        for (var i = 0; i < xep.Count; i++)
        {
            var (d, (ten, diem, soDung)) = (xep[i].Key, xep[i].Value);
            var hang = i > 0 && kq[^1].Diem == diem && kq[^1].SoDung == soDung ? kq[^1].Hang : i + 1;
            kq.Add(new DongXepHang(hang, d, ten, diem, soDung));
        }
        return kq;
    }

    public static KetQuaCauHoi KetQua(CauHoi c)
    {
        var dem = new int[c.LuaChon.Count];
        foreach (var t in c.TraLoi.Values) foreach (var i in t.Chon) dem[i]++;
        return new KetQuaCauHoi(c.TraLoi.Count, dem);
    }

    /// <summary>
    /// DTO cho học sinh <paramref name="danhTinh"/> (null = tin phát cả lớp, không có phần riêng). <paramref name="caBuoi"/>: mọi câu của buổi,
    /// để dựng bảng xếp hạng khi đóng câu thi đua (tính tới câu này).
    /// </summary>
    public static CauHoiHsDto ChoHocSinh(CauHoi c, string? danhTinh, IReadOnlyList<CauHoi>? caBuoi = null)
    {
        var t = danhTinh is not null ? c.TraLoi.GetValueOrDefault(danhTinh) : null;
        BangXepHangHs? bxh = null;
        if (c.Dong && c.TinhDiem)
        {
            var cac = (caBuoi ?? [c]).Where(x => x.Stt <= c.Stt).ToList();
            var bang = BangXepHang(cac);
            bxh = new BangXepHangHs(
                c.AnKetQua ? null : [.. bang.Take(TopHocSinh).Select(x => new TopXepHang(x.Hang, x.HoTen, x.Diem))],
                bang.Count, cac.Count(x => x.TinhDiem && x.Dong),
                danhTinh is null ? null : bang.FirstOrDefault(x => x.DanhTinh == danhTinh));
        }
        return new CauHoiHsDto(c.Id, c.Stt, c.NoiDung, c.LuaChon, c.NhieuDapAn, c.BinhChon, c.MoLuc, c.HetLuc, c.Dong, c.DongLuc, c.TuDong,
            DapAnDung: c.Dong && !c.BinhChon ? c.DapAnDung : null,
            KetQua: c.Dong && !c.AnKetQua ? KetQua(c) : null,
            CuaToi: t?.Chon,
            Dung: c.Dong && danhTinh is not null ? Cham(c, t?.Chon) : null,   // chưa trả lời → null
            ThiDua: c.TinhDiem,
            Diem: c.Dong ? t?.Diem : null,                                      // đang mở: điểm lộ đúng / sai
            BangXepHang: bxh);
    }

    public static CauHoiGvDto ChoNguoiDay(CauHoi c) =>
        new(c.Id, c.Stt, c.NoiDung, c.LuaChon, c.NhieuDapAn, c.BinhChon, c.DapAnDung, c.HenGiay, c.AnKetQua, c.NguoiTao, c.MoLuc, c.HetLuc,
            c.Dong, c.DongLuc, c.TuDong, KetQua(c), [.. c.TraLoi.Values], c.TinhDiem);

    static readonly TimeSpan Vn = TimeSpan.FromHours(7);

    /// <summary>
    /// CSV kết quả các câu trong buổi (UTF-8 có BOM để Excel đọc đúng tiếng Việt). Mỗi câu × mỗi học sinh trong danh sách lớp
    /// (<paramref name="hocVien"/>: danh tính → họ tên) + em đã trả lời mà không có trong danh sách. Ô bắt đầu bằng = + - @ được thêm
    /// dấu ' (chống chèn công thức).
    /// </summary>
    public static byte[] Csv(IEnumerable<CauHoi> ds, IReadOnlyDictionary<string, string> hocVien)
    {
        var sb = new StringBuilder();
        Dong(sb, "Câu", "Nội dung câu hỏi", "Loại", "Đáp án đúng", "Học sinh", "Trả lời", "Kết quả", "Lúc trả lời (giờ VN)", "Điểm thi đua");
        string Ten(CauHoi c, IEnumerable<int> chon) => string.Join("; ", chon.Select(i => $"{(char)('A' + i)}. {c.LuaChon[i]}"));
        foreach (var c in ds)
        {
            var loai = (c.TinhDiem ? "Thi đua · " : "") + (c.BinhChon ? "Bình chọn" : c.NhieuDapAn ? "Nhiều đáp án" : "Một đáp án");
            var dapAn = c.BinhChon ? "" : Ten(c, c.DapAnDung);
            var nguoi = hocVien.Select(kv => (kv.Key, kv.Value))
                .Concat(c.TraLoi.Values.Where(t => !hocVien.ContainsKey(t.DanhTinh)).Select(t => (t.DanhTinh, t.HoTen)))
                .OrderBy(x => x.Item2, SoTen);
            foreach (var (d, ten) in nguoi)
            {
                c.TraLoi.TryGetValue(d, out var t);
                var kq = t is null ? "Chưa trả lời" : Cham(c, t.Chon) switch { true => "Đúng", false => "Sai", null => "" };
                Dong(sb, c.Stt.ToString(CultureInfo.InvariantCulture), c.NoiDung, loai, dapAn, ten, t is null ? "" : Ten(c, t.Chon), kq,
                    t is null ? "" : new DateTimeOffset(t.Luc, TimeSpan.Zero).ToOffset(Vn).ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                    !c.TinhDiem ? "" : (t?.Diem ?? 0).ToString(CultureInfo.InvariantCulture));
            }
        }
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())];
    }

    static void Dong(StringBuilder sb, params string[] o) => sb.Append(string.Join(",", o.Select(O))).Append("\r\n");

    /// <summary>Một ô CSV: chống chèn công thức, bọc ngoặc kép khi cần.</summary>
    public static string O(string s)
    {
        if (s.Length > 0 && s[0] is '=' or '+' or '-' or '@' or '\t' or '\r') s = "'" + s;
        return s.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}

/// <summary>
/// (mục 57) Câu hỏi nhanh theo lớp, CHỈ TRONG MỘT BUỔI và chỉ trong bộ nhớ (như chat: kết thúc lớp là xoá, <see cref="XoaLop"/>).
/// Không ghi đĩa: máy chủ khởi động lại giữa buổi thì mất các câu của buổi đó. Lớp không được kết thúc đúng cách: lớp không đang mở và
/// câu cuối cũ hơn <see cref="KhoChat.GiuBuoiDo"/> thì coi là buổi đã qua, bỏ khi đọc lại. Tối đa một câu đang mở mỗi lớp.
/// </summary>
public sealed class KhoCauHoi(TimeProvider gio, Func<Guid, bool>? dangMo = null, Func<Guid, bool>? daKetThuc = null)
{
    sealed class CauHoiMotLop
    {
        public readonly List<CauHoi> Ds = [];
        public DateTime HoatDongCuoi;
    }
    readonly ConcurrentDictionary<Guid, CauHoiMotLop> _lop = new();

    CauHoiMotLop Lay(Guid lopId)
    {
        var c = _lop.GetOrAdd(lopId, _ => new CauHoiMotLop { HoatDongCuoi = gio.GetUtcNow().UtcDateTime });
        lock (c)
            if (c.Ds.Count > 0 && dangMo?.Invoke(lopId) != true && gio.GetUtcNow().UtcDateTime - c.HoatDongCuoi > KhoChat.GiuBuoiDo)
                c.Ds.Clear();
        return c;
    }

    /// <summary>Chạy <paramref name="viec"/> trong khoá của lớp (danh sách câu của buổi, cũ trước mới sau).</summary>
    public T Doc<T>(Guid lopId, Func<List<CauHoi>, T> viec)
    {
        var c = Lay(lopId);
        lock (c) return viec(c.Ds);
    }

    /// <summary>Tạo câu mới. Lớp đã kết thúc → 410; còn câu đang mở (chưa hết giờ) → 409; quá <see cref="LuatCauHoi.ToiDaMoiBuoi"/> → 409.</summary>
    public CauHoi Tao(Guid lopId, YeuCauTaoCauHoi? yc, NguoiDung nd)
    {
        if (daKetThuc?.Invoke(lopId) == true) throw new LoiApi(410, "Lớp học đã kết thúc.");
        var now = gio.GetUtcNow();
        var c = Lay(lopId);
        lock (c)
        {
            if (c.Ds.Any(x => !x.Dong && !LuatCauHoi.HetGio(x, now))) throw new LoiApi(409, "Đang có câu hỏi mở. Đóng câu đó trước đã.");
            if (c.Ds.Count >= LuatCauHoi.ToiDaMoiBuoi) throw new LoiApi(409, $"Mỗi buổi tối đa {LuatCauHoi.ToiDaMoiBuoi} câu hỏi.");
            var cau = LuatCauHoi.Tao(yc, nd, c.Ds.Count + 1, now);
            c.Ds.Add(cau);
            c.HoatDongCuoi = now.UtcDateTime;
            return cau;
        }
    }

    /// <summary>
    /// Học sinh trả lời / đổi đáp án. Không có câu → 404; đã đóng / hết giờ → 409; câu thi đua đã gửi rồi → 409 (mục 59: không đổi được,
    /// điểm tính theo lần gửi đầu). Trả DTO của chính em.
    /// </summary>
    public (CauHoiHsDto Cua, TraLoiCauHoi TraLoi) TraLoi(Guid lopId, string cauHoiId, NguoiDung hs, YeuCauTraLoi? yc)
    {
        if (!hs.LaHocSinh) throw LoiApi.KhongCoQuyen("Chỉ học sinh trả lời câu hỏi.");
        var now = gio.GetUtcNow();
        var c = Lay(lopId);
        lock (c)
        {
            var cau = c.Ds.FirstOrDefault(x => x.Id == cauHoiId) ?? throw LoiApi.KhongThay("Không có câu hỏi này.");
            var chon = LuatCauHoi.KiemTraLoi(cau, yc, now);
            if (cau.TinhDiem && cau.TraLoi.ContainsKey(hs.DanhTinh))
                throw new LoiApi(409, "Câu thi đua chỉ gửi một lần, không đổi đáp án được.");
            // Danh tính lấy từ cookie (không nhận từ thân yêu cầu): không ai trả lời hộ người khác được.
            var t = new TraLoiCauHoi(hs.DanhTinh, hs.HoTen, chon, now.UtcDateTime, LuatCauHoi.Diem(cau, chon, now.UtcDateTime));
            cau.TraLoi[hs.DanhTinh] = t;
            c.HoatDongCuoi = now.UtcDateTime;
            return (LuatCauHoi.ChoHocSinh(cau, hs.DanhTinh, c.Ds), t);
        }
    }

    /// <summary>Đóng câu (người dạy bấm, hoặc hẹn giờ: <paramref name="tuDong"/>). Đã đóng thì null (không phát lại).</summary>
    public CauHoi? Dong(Guid lopId, string cauHoiId, bool tuDong)
    {
        var now = gio.GetUtcNow();
        if (!_lop.TryGetValue(lopId, out var c)) return tuDong ? null : throw LoiApi.KhongThay("Không có câu hỏi này.");
        lock (c)
        {
            var cau = c.Ds.FirstOrDefault(x => x.Id == cauHoiId);
            if (cau is null) return tuDong ? null : throw LoiApi.KhongThay("Không có câu hỏi này.");
            if (cau.Dong) return null;
            // Tự đóng: đúng giờ hẹn (đóng muộn vì chu kỳ thì vẫn ghi giờ hẹn, để "đã đóng lúc" khớp đếm ngược).
            cau.DongLuc = tuDong && cau.HetLuc is { } h && h < now.UtcDateTime ? h : now.UtcDateTime;
            cau.TuDong = tuDong;
            c.HoatDongCuoi = now.UtcDateTime;
            return cau;
        }
    }

    /// <summary>Các câu đã tới giờ hẹn mà chưa đóng (mọi lớp): đóng tự động, trả để phát.</summary>
    public List<(Guid LopId, CauHoi Cau)> DongHetGio()
    {
        var now = gio.GetUtcNow();
        var kq = new List<(Guid, CauHoi)>();
        foreach (var (id, c) in _lop)
        {
            List<string> het;
            lock (c) het = [.. c.Ds.Where(x => !x.Dong && LuatCauHoi.HetGio(x, now)).Select(x => x.Id)];
            foreach (var cid in het) if (Dong(id, cid, tuDong: true) is { } cau) kq.Add((id, cau));
        }
        return kq;
    }

    /// <summary>Lớp kết thúc: bỏ mọi câu của buổi. Trả số câu đã bỏ.</summary>
    public int XoaLop(Guid lopId) => _lop.TryRemove(lopId, out var c) ? Doc(c) : 0;

    static int Doc(CauHoiMotLop c) { lock (c) { var n = c.Ds.Count; c.Ds.Clear(); return n; } }
}

/// <summary>
/// (mục 57) Câu hỏi nhanh: kiểm quyền, lưu (<see cref="KhoCauHoi"/>), phát qua LiveKit (<see cref="DieuPhoiLop.Gui"/>: mọi phòng của lớp,
/// cả phòng nhóm). Tin: <c>cau-hoi</c> (cả lớp, <see cref="CauHoiHsDto"/> không phần riêng), <c>cau-hoi-gv</c> (chỉ người dạy,
/// <see cref="CauHoiGvDto"/>), <c>cau-hoi-tl</c> (chỉ người dạy, <c>{id, traLoi}</c> mỗi lần học sinh trả lời).
/// </summary>
public sealed class DieuPhoiCauHoi(KhoCauHoi kho, KhoTrangThaiLop khoLop, DieuPhoiLop dp, TimeProvider gio, ILogger<DieuPhoiCauHoi> log)
{
    /// <summary>Học sinh trả lời / đổi đáp án: tối đa 10 lần / 10 giây / người.</summary>
    readonly GioiHanTanSuat _gioiHan = new(gio, 10, TimeSpan.FromSeconds(10));
    /// <summary>Tắt hẹn giờ chạy nền (thử đơn vị gọi <see cref="DongHetGio"/> trực tiếp).</summary>
    public bool HenGioNen { get; init; } = true;

    /// <summary>
    /// GET: học sinh nhận câu mới nhất của buổi (đang mở hoặc vừa đóng; null = chưa có); người dạy nhận cả buổi và (mục 59) bảng xếp hạng
    /// thi đua đầy đủ của buổi.
    /// </summary>
    public async Task<object> Xem(LopTruyCap t, LopDangHoc l)
    {
        await DongHetGio();
        var lopId = t.Lop.Id;
        if (t.Nguoi.LaNguoiDay)
            return kho.Doc(lopId, ds => new { ds = ds.Select(LuatCauHoi.ChoNguoiDay).ToList(), bangXepHang = LuatCauHoi.BangXepHang(ds) });
        return new { hienTai = kho.Doc(lopId, ds => ds.Count == 0 ? null : LuatCauHoi.ChoHocSinh(ds[^1], t.Nguoi.DanhTinh, ds)) };
    }

    public async Task<CauHoiGvDto> Tao(LopTruyCap t, YeuCauTaoCauHoi? yc)
    {
        t.ChiNguoiDay();
        await DongHetGio();
        var lopId = t.Lop.Id;
        var cau = kho.Tao(lopId, yc, t.Nguoi);
        var l = khoLop.Lay(lopId);
        var (hs, gv) = kho.Doc(lopId, ds => (LuatCauHoi.ChoHocSinh(cau, null, ds), LuatCauHoi.ChoNguoiDay(cau)));
        await Phat(l, t, hs, gv);
        if (cau.HetLuc is { } het && HenGioNen) HenDong(lopId, cau.Id, het);
        return gv;
    }

    public async Task<CauHoiHsDto> TraLoi(LopTruyCap t, LopDangHoc l, string cauHoiId, YeuCauTraLoi? yc)
    {
        t.ChiHocSinh();
        await DongHetGio();
        if (!_gioiHan.Thu(t.Nguoi.DanhTinh)) throw new LoiApi(429, "Bạn đổi đáp án nhanh quá, đợi vài giây nhé.");
        var (cua, traLoi) = kho.TraLoi(t.Lop.Id, cauHoiId, t.Nguoi, yc);
        await GuiAnToan(l, "cau-hoi-tl", new { id = cauHoiId, traLoi }, DieuPhoiLop.NguoiDay(l, t.Lop));
        return cua;
    }

    public async Task<CauHoiGvDto> Dong(LopTruyCap t, string cauHoiId)
    {
        t.ChiNguoiDay();
        var lopId = t.Lop.Id;
        var cau = kho.Dong(lopId, cauHoiId, tuDong: false);
        // Đã đóng (bấm hai lần / hẹn giờ vừa đóng): trả trạng thái hiện tại, không phát lại.
        if (cau is null) return kho.Doc(lopId, ds => LuatCauHoi.ChoNguoiDay(ds.First(x => x.Id == cauHoiId)));
        var (hs, gv) = kho.Doc(lopId, ds => (LuatCauHoi.ChoHocSinh(cau, null, ds), LuatCauHoi.ChoNguoiDay(cau)));
        if (khoLop.Tim(lopId) is { } l) await Phat(l, t, hs, gv);
        return gv;
    }

    /// <summary>CSV kết quả các câu trong buổi (chỉ người dạy). Danh sách học sinh theo QLĐT để có cả em chưa trả lời.</summary>
    public byte[] Csv(LopTruyCap t)
    {
        t.ChiNguoiDay();
        var hocVien = t.HocVien().ToDictionary(kv => kv.Key, kv => kv.Value.HoTen);
        return kho.Doc(t.Lop.Id, ds => LuatCauHoi.Csv(ds, hocVien));
    }

    /// <summary>Đóng các câu đã hết giờ (mọi lớp) và phát kết quả. Gọi từ hẹn giờ và trước mỗi thao tác (phòng hẹn giờ lỡ).</summary>
    public async Task<int> DongHetGio()
    {
        var ds = kho.DongHetGio();
        foreach (var (lopId, cau) in ds)
        {
            if (khoLop.Tim(lopId) is not { } l) continue;
            var (hs, gv) = kho.Doc(lopId, ds => (LuatCauHoi.ChoHocSinh(cau, null, ds), LuatCauHoi.ChoNguoiDay(cau)));
            await GuiAnToan(l, "cau-hoi", hs, null);
            await GuiAnToan(l, "cau-hoi-gv", gv, NguoiDayDaVao(l));
        }
        return ds.Count;
    }

    async Task Phat(LopDangHoc l, LopTruyCap t, CauHoiHsDto hs, CauHoiGvDto gv)
    {
        // Tin cả lớp (học sinh mọi phòng, kể cả phòng nhóm): không có đáp án đúng khi đang mở (ChoHocSinh lo).
        await GuiAnToan(l, "cau-hoi", hs, null);
        await GuiAnToan(l, "cau-hoi-gv", gv, DieuPhoiLop.NguoiDay(l, t.Lop));
    }

    static IReadOnlyCollection<string> NguoiDayDaVao(LopDangHoc l)
    {
        lock (l.Khoa) return [.. l.NguoiDayDaVao];
    }

    /// <summary>Đã lưu: LiveKit lỗi thì chỉ ghi log (người nhận thấy khi tải lại GET /cau-hoi).</summary>
    async Task GuiAnToan(LopDangHoc l, string topic, object noiDung, IReadOnlyCollection<string>? toi)
    {
        try { await dp.Gui(l, topic, noiDung, toi, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
        {
            log.LogWarning(e, "Gửi tin {Topic} lớp {Lop} qua LiveKit lỗi", topic, l.LopId);
        }
    }

    void HenDong(Guid lopId, string cauHoiId, DateTime het)
    {
        var doi = het - gio.GetUtcNow().UtcDateTime;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(doi > TimeSpan.Zero ? doi : TimeSpan.Zero, gio);
                await DongHetGio();
            }
            catch (Exception e) { log.LogWarning(e, "Tự đóng câu hỏi {CauHoi} lớp {Lop} lỗi", cauHoiId, lopId); }
        });
    }
}
