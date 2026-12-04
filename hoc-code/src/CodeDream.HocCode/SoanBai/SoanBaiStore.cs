using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.SoanBai;

/// <summary>Lỗi trả về trang soạn bài kèm mã HTTP.</summary>
public sealed class LoiSoanBai(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;
}

/// <summary>Một lần lưu / thêm / bỏ bản soạn: ai làm, lúc nào.</summary>
public sealed record LanSuaBai(Guid NguoiSuaId, string NguoiSua, DateTimeOffset Luc, string HanhDong);

/// <summary>
/// Bản soạn một bài (du-lieu/soan-bai/&lt;id&gt;.json): bài như file bai/&lt;id&gt;.json (gợi ý soạn sẵn gộp vào), toàn bộ test ẩn,
/// lời giải mẫu (chỉ thầy cô xem, không nằm trong <see cref="BaiHoc"/> nên Robo và học sinh không bao giờ thấy).
/// </summary>
public sealed record BanSoanBai(
    BaiHoc Bai,
    IReadOnlyList<TestCongKhai> TestAn,
    string? LoiGiaiMau,
    string? NgonNguLoiGiai,
    bool LaBaiMoi,
    int PhienBan,
    Guid NguoiSuaId,
    string NguoiSua,
    DateTimeOffset LucSua,
    IReadOnlyList<LanSuaBai> LichSu);

/// <summary>Thứ tự mới của bài trong một chương (kéo thả trên trang Soạn bài).</summary>
public sealed record ChuongSapXep(string Chuong, List<string>? Bai);

/// <summary>Thứ tự mới của các chương gửi lên: mỗi chương đủ danh sách bài.</summary>
public sealed record YeuCauSapXep(List<ChuongSapXep>? Chuong);

/// <summary>Một test trên trang soạn bài. <see cref="Giu"/>: giữ nguyên test ẩn thứ Giu (0-based) đang có — test quá lớn không gửi qua lại trình duyệt.</summary>
public sealed record TestSoan(string? DauVao, string? MongDoi, int? Giu = null);

/// <summary>Thầy cô lưu một bài (sửa bài có sẵn hoặc thêm bài mới). <see cref="PhienBan"/>: phiên bản lúc mở bài, để không ghi đè người khác vừa sửa.</summary>
public sealed record YeuCauLuuBai(
    string Id,
    string? Chuong,
    string? TieuDe,
    string? MoTaNgan,
    string? NhomTuoi,
    string? DeBai,
    Dictionary<string, string>? CodeMau,
    List<TestSoan>? Tests,
    List<TestSoan>? TestAn,
    int BacGoiYToiDa,
    List<string>? KhaiNiemChuaDay,
    List<GoiYSoanSan>? GoiYSoanSan,
    int ThuTu,
    int DoKho,
    string? MaGoc,
    string? SoSanh,
    string? LoiGiaiMau,
    string? NgonNguLoiGiai,
    int? PhienBan);

/// <summary>
/// Trang soạn bài của thầy cô, quản trị: sửa bài có sẵn, thêm bài mới vào một chương. Không ghi vào Data/ trong repo: mỗi bài đã
/// soạn là một file trong thư mục dữ liệu chạy (du-lieu/soan-bai hoặc du-lieu-deepcode/soan-bai theo thương hiệu), ghi ra file tạm
/// rồi đổi tên. Lúc khởi động và ngay sau mỗi lần lưu, bản soạn phủ lên <see cref="BaiHocStore"/> (không cần khởi động lại).
/// </summary>
public sealed partial class SoanBaiStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public const int SoTestCongKhaiToiDa = 20;
    public const int SoTestToiDa = 300;                 // như ChamBai: tối đa 300 test mỗi lần chấm
    public const int KyTuMotTestToiDa = 8_000_000;
    public const int SoLanSuaGiuLai = 50;
    public static readonly string[] CachSoSanh = ["token", "so-thuc", "dong", "bang", "bang-thu-tu", "kiem-tra"];
    public static readonly string[] NhomTuoiHopLe = ["", "cap1", "cap2", "cap3", "daihoc"];
    public static readonly string[] LoaiGoiY = ["WA", "CE", "RE", "TLE"];

    readonly string? _thuMuc;
    readonly string? _thuMucNguonBai;
    readonly TimeProvider _clock;
    readonly ConcurrentDictionary<string, BanSoanBai> _ban = new(StringComparer.Ordinal);
    /// <summary>Phiên bản của bài sau khi bỏ bản soạn (= phiên bản bản đã bỏ + 1): lần lưu sau đếm tiếp, không quay về 0.</summary>
    readonly ConcurrentDictionary<string, int> _phienBanBo = new(StringComparer.Ordinal);
    readonly Lock _khoaGhi = new();

    public BaiHocStore Kho { get; }

    /// <param name="thuMuc">Thư mục lưu bản soạn; null = chỉ giữ trong bộ nhớ (test, bộ kiểm thử Robo).</param>
    /// <param name="thuMucNguonBai">NguonBai/ của repo (lời giải mẫu NguonBai/&lt;chương&gt;/loigiai/&lt;MÃ&gt;.py): chỉ đọc.</param>
    public SoanBaiStore(BaiHocStore kho, string? thuMuc, string? thuMucNguonBai = null, TimeProvider? clock = null, ILogger? log = null)
    {
        Kho = kho;
        _thuMuc = thuMuc;
        _thuMucNguonBai = thuMucNguonBai;
        _clock = clock ?? TimeProvider.System;
        if (thuMuc is null) return;
        Directory.CreateDirectory(thuMuc);
        foreach (var f in Directory.GetFiles(thuMuc, "*.json").Order())
        {
            if (Path.GetFileName(f).StartsWith('_')) continue;   // _thu-tu.json: không phải bản soạn
            try
            {
                var ban = JsonSerializer.Deserialize<BanSoanBai>(File.ReadAllText(f), Json);
                if (ban?.Bai is null || !IdHopLe().IsMatch(ban.Bai.Id)) continue;
                kho.PhuBanSoan(ban.Bai, ban.TestAn ?? []);
                _ban[ban.Bai.Id] = ban;
            }
            catch (Exception e) when (e is JsonException or ArgumentException or IOException)
            {
                // Chương đã bị xoá khỏi kho hoặc file hỏng: bỏ qua bài này, các bài khác vẫn dùng được.
                log?.LogWarning("Bỏ qua bản soạn {File}: {Loi}", f, e.Message);
            }
        }
        var fileThuTu = Path.Combine(thuMuc, FileThuTu);
        if (File.Exists(fileThuTu))
        {
            try
            {
                if (JsonSerializer.Deserialize<Dictionary<string, ViTriBai>>(File.ReadAllText(fileThuTu), Json) is { } tt)
                    kho.DatThuTu(tt.Where(kv => kv.Value?.Chuong is not null).ToDictionary());
            }
            catch (Exception e) when (e is JsonException or IOException)
            {
                log?.LogWarning("Bỏ qua thứ tự bài {File}: {Loi}", fileThuTu, e.Message);
            }
        }
        var boDi = Path.Combine(thuMuc, "da-bo");
        if (!Directory.Exists(boDi)) return;
        foreach (var f in Directory.GetFiles(boDi, "*.json"))
        {
            try
            {
                if (JsonSerializer.Deserialize<BanSoanBai>(File.ReadAllText(f), Json) is not { Bai.Id: { } id } ban) continue;
                var pb = ban.PhienBan + 1;
                if (_ban.TryGetValue(id, out var dang) && dang.PhienBan >= pb) continue;
                _phienBanBo.AddOrUpdate(id, pb, (_, c) => Math.Max(c, pb));
            }
            catch (Exception e) when (e is JsonException or IOException)
            {
                log?.LogWarning("Bỏ qua bản đã bỏ {File}: {Loi}", f, e.Message);
            }
        }
    }

    /// <summary>
    /// Phiên bản hiện tại của bài (trang soạn gửi lại khi lưu để chống ghi đè): phiên bản bản soạn đang dùng; chưa có bản soạn thì
    /// phiên bản sau lần bỏ gần nhất (0 nếu chưa từng soạn). Không bao giờ giảm, nên trang mở từ bản soạn đã bỏ luôn nhận 409.
    /// </summary>
    public int PhienBanHienTai(string id) =>
        _ban.TryGetValue(id, out var b) ? b.PhienBan : _phienBanBo.GetValueOrDefault(id);

    [GeneratedRegex("^[a-z0-9][a-z0-9_-]{0,63}$")]
    private static partial Regex IdHopLe();

    public BanSoanBai? Lay(string id) => _ban.GetValueOrDefault(id);

    /// <summary>Mọi bản soạn (để đánh dấu bài đã sửa / bài mới trên cây bài).</summary>
    public IReadOnlyDictionary<string, BanSoanBai> TatCa() => _ban;

    /// <summary>Lời giải mẫu của bài: bản thầy cô soạn, không có thì file trong NguonBai (nếu repo có). Nguồn: "ban-soan" | "nguon-bai".</summary>
    public (string? Code, string? NgonNgu, string? Nguon) LoiGiai(string id)
    {
        if (_ban.TryGetValue(id, out var b) && !string.IsNullOrEmpty(b.LoiGiaiMau)) return (b.LoiGiaiMau, b.NgonNguLoiGiai, "ban-soan");
        if (_thuMucNguonBai is null || Kho.LayTho(id) is not { Chuong: { } chuongHienTai } bai) return (null, null, null);
        var chuong = Kho.ChuongTrongKho(id) ?? chuongHienTai;   // bài đã kéo sang chương khác: lời giải vẫn ở thư mục chương cũ
        var thuMuc = Path.Combine(_thuMucNguonBai, chuong, "loigiai");
        if (!Directory.Exists(thuMuc)) return (null, null, null);
        var ten = new[] { bai.MaGoc, bai.Id }.Where(t => !string.IsNullOrEmpty(t)).ToList();
        foreach (var f in Directory.GetFiles(thuMuc))
        {
            var ngonNgu = Path.GetExtension(f).ToLowerInvariant() switch { ".py" => "python", ".sql" => "sql", ".cpp" => "cpp", _ => null };
            if (ngonNgu is not null && ten.Contains(Path.GetFileNameWithoutExtension(f), StringComparer.OrdinalIgnoreCase))
                return (File.ReadAllText(f), ngonNgu, "nguon-bai");
        }
        return (null, null, null);
    }

    /// <summary>Id và thứ tự gợi ý cho bài mới cuối chương: &lt;chương&gt;-b&lt;thứ tự&gt; (thêm hậu tố nếu trùng).</summary>
    public (string Id, int ThuTu) GoiYBaiMoi(string chuong)
    {
        if (Kho.LayChuong(chuong) is null) throw new LoiSoanBai("Không có chương này.", 404);
        var thuTu = Kho.DanhSach().Where(b => b.Chuong == chuong).Select(b => b.ThuTu).DefaultIfEmpty(0).Max() + 1;
        var goc = $"{chuong}-b{thuTu}";
        var id = goc;
        for (var i = 2; Kho.Lay(id) is not null || _ban.ContainsKey(id); i++) id = $"{goc}-{i}";
        return (id, thuTu);
    }

    /// <summary>Mã bài hợp lệ: chữ thường không dấu, số, '-' hoặc '_' (tối đa 64 ký tự).</summary>
    public static bool IdDung(string? id) => id is not null && IdHopLe().IsMatch(id);

    /// <summary>Lỗi của bản soạn (rỗng = hợp lệ). <paramref name="ngonNgu"/>: id các ngôn ngữ máy chủ có (python, cpp, sql...).</summary>
    public List<string> KiemTra(YeuCauLuuBai yc, bool laMoi, IReadOnlyCollection<string> ngonNgu)
    {
        var loi = new List<string>();
        var id = yc.Id ?? "";
        if (!IdHopLe().IsMatch(id)) loi.Add("Mã bài chỉ gồm chữ thường không dấu, số, '-' hoặc '_' (tối đa 64 ký tự).");
        else if (laMoi && Kho.Lay(id) is not null) loi.Add($"Đã có bài mã '{id}'. Chọn mã khác.");
        else if (!laMoi && Kho.Lay(id) is null) loi.Add($"Không có bài mã '{id}'.");
        if (string.IsNullOrWhiteSpace(yc.Chuong) || Kho.LayChuong(yc.Chuong) is null) loi.Add("Chọn chương có sẵn cho bài.");
        loi.AddRange(KiemTraNoiDung(yc, ngonNgu, choGiu: !laMoi, laMoi ? 0 : Kho.SoTestAn(id), Kho.ChuongTrinhKiemTra(id) is not null));
        return loi;
    }

    /// <summary>
    /// Kiểm tra phần nội dung bài (đề, test, gợi ý, code khởi đầu, lời giải), không xét mã bài và chương: dùng chung cho bài trong
    /// kho và bài riêng của đề thi. <paramref name="soTestAnDangCo"/>: số test ẩn đang lưu (test "giữ nguyên" phải trỏ vào đó).
    /// </summary>
    public static List<string> KiemTraNoiDung(YeuCauLuuBai yc, IReadOnlyCollection<string> ngonNgu, bool choGiu, int soTestAnDangCo, bool coKiemTra)
    {
        var loi = new List<string>();
        if (string.IsNullOrWhiteSpace(yc.TieuDe)) loi.Add("Bài cần có tiêu đề.");
        else if (yc.TieuDe.Trim().Length > 200) loi.Add("Tiêu đề dài quá 200 ký tự.");
        if (string.IsNullOrWhiteSpace(yc.DeBai)) loi.Add("Bài cần có đề bài.");
        else if (yc.DeBai.Length > 200_000) loi.Add("Đề bài quá dài.");
        if (yc.MoTaNgan is { Length: > 500 }) loi.Add("Mô tả ngắn dài quá 500 ký tự.");
        if (!NhomTuoiHopLe.Contains(yc.NhomTuoi ?? "")) loi.Add("Nhóm tuổi phải là cap1, cap2, cap3, daihoc hoặc để trống (theo chương).");
        if (yc.ThuTu < 1 || yc.ThuTu > 100_000) loi.Add("Thứ tự trong chương phải là số nguyên dương.");
        if (yc.DoKho is < 0 or > 5) loi.Add("Độ khó từ 0 đến 5 sao.");
        if (yc.BacGoiYToiDa is < 0 or > 4) loi.Add("Bậc gợi ý tối đa từ 1 đến 4 (0 = theo chương).");
        if (yc.MaGoc is { Length: > 64 }) loi.Add("Mã gốc dài quá 64 ký tự.");

        var soSanh = yc.SoSanh ?? "token";
        if (!CachSoSanh.Contains(soSanh)) loi.Add($"Cách so đáp án phải là một trong: {string.Join(", ", CachSoSanh)}.");
        else if (soSanh == "kiem-tra" && !coKiemTra)
            loi.Add("Cách so \"kiem-tra\" chỉ dùng cho bài đã có chương trình kiểm tra riêng.");

        foreach (var (k, v) in yc.CodeMau ?? [])
        {
            if (!ngonNgu.Contains(k)) loi.Add($"Code khởi đầu: không có ngôn ngữ '{k}'.");
            else if (v is { Length: > 50_000 }) loi.Add($"Code khởi đầu {k} quá dài.");
        }
        if (!string.IsNullOrWhiteSpace(yc.LoiGiaiMau))
        {
            if (string.IsNullOrEmpty(yc.NgonNguLoiGiai) || !ngonNgu.Contains(yc.NgonNguLoiGiai)) loi.Add("Chọn ngôn ngữ của lời giải mẫu.");
            if (yc.LoiGiaiMau.Length > 50_000) loi.Add("Lời giải mẫu quá dài.");
        }

        var tests = yc.Tests ?? [];
        var testAn = yc.TestAn ?? [];
        if (tests.Count + testAn.Count == 0) loi.Add("Bài cần ít nhất một test (ví dụ công khai hoặc test ẩn).");
        if (tests.Count > SoTestCongKhaiToiDa) loi.Add($"Tối đa {SoTestCongKhaiToiDa} ví dụ công khai.");
        if (tests.Count + testAn.Count > SoTestToiDa) loi.Add($"Tối đa {SoTestToiDa} test (cả công khai và ẩn).");
        KiemTraTest(tests, "Ví dụ", choGiu: false, 0, loi);
        KiemTraTest(testAn, "Test ẩn", choGiu, soTestAnDangCo, loi);

        foreach (var (g, i) in (yc.GoiYSoanSan ?? []).Select((g, i) => (g, i + 1)))
        {
            if (g is null) { loi.Add($"Gợi ý {i}: trống."); continue; }
            if (!LoaiGoiY.Contains(g.Loai)) loi.Add($"Gợi ý {i}: loại phải là WA, CE, RE hoặc TLE.");
            if (g.Bac is < 1 or > 4) loi.Add($"Gợi ý {i}: bậc từ 1 đến 4.");
            if (string.IsNullOrWhiteSpace(g.NoiDung)) loi.Add($"Gợi ý {i}: chưa có nội dung.");
            if (g.NgonNgu?.FirstOrDefault(n => !ngonNgu.Contains(n)) is { } sai) loi.Add($"Gợi ý {i}: không có ngôn ngữ '{sai}'.");
        }
        return loi;
    }

    static void KiemTraTest(List<TestSoan> ds, string ten, bool choGiu, int soDangCo, List<string> loi)
    {
        var daGiu = new HashSet<int>();
        foreach (var (t, i) in ds.Select((t, i) => (t, i + 1)))
        {
            if (t is null) { loi.Add($"{ten} {i}: trống."); continue; }
            if (t.Giu is int g)
            {
                if (!choGiu || g < 0 || g >= soDangCo) loi.Add($"{ten} {i}: không còn test cũ để giữ, tải lại bài rồi sửa lại.");
                else if (!daGiu.Add(g)) loi.Add($"{ten} {i}: trùng test cũ.");
                continue;
            }
            if (t.DauVao is null || t.MongDoi is null) loi.Add($"{ten} {i}: cần cả đầu vào và đầu ra mong đợi.");
            else if (string.IsNullOrWhiteSpace(t.MongDoi)) loi.Add($"{ten} {i}: đầu ra mong đợi đang trống.");
            else if (t.DauVao.Length > KyTuMotTestToiDa || t.MongDoi.Length > KyTuMotTestToiDa) loi.Add($"{ten} {i}: dữ liệu quá lớn.");
        }
    }

    /// <summary>Đổi test trên trang soạn thành test thật: test "giữ nguyên" lấy từ test ẩn đang có của bài.</summary>
    public IReadOnlyList<TestCongKhai> DoiTest(IEnumerable<TestSoan> ds, string? baiId) =>
        DoiTestVoi(ds, () => baiId is null ? [] : Kho.TestAn(baiId));

    /// <summary>Như trên, test ẩn đang có lấy qua <paramref name="layCu"/> (chỉ gọi khi có test "giữ nguyên").</summary>
    public static IReadOnlyList<TestCongKhai> DoiTestVoi(IEnumerable<TestSoan> ds, Func<IReadOnlyList<TestCongKhai>> layCu)
    {
        IReadOnlyList<TestCongKhai>? cu = null;
        var kq = new List<TestCongKhai>();
        foreach (var t in ds)
        {
            if (t.Giu is not int g) { kq.Add(new TestCongKhai(ChuanDong(t.DauVao), ChuanDong(t.MongDoi))); continue; }
            cu ??= layCu();
            if (g < 0 || g >= cu.Count) throw new LoiSoanBai("Test cũ không còn, tải lại bài rồi sửa lại.", 409);
            kq.Add(cu[g]);
        }
        return kq;
    }

    static string ChuanDong(string? s) => (s ?? "").Replace("\r\n", "\n");

    /// <summary>Kiểm tra, lưu bản soạn ra đĩa và áp dụng ngay. Lỗi hợp lệ: <see cref="LoiSoanBai"/> 400; người khác vừa sửa: 409.</summary>
    public BanSoanBai Luu(YeuCauLuuBai yc, NguoiDungHienTai nd, bool laMoi, IReadOnlyCollection<string> ngonNgu)
    {
        if (!nd.LaNguoiDay) throw new LoiSoanBai("Chỉ thầy cô hoặc quản trị mới soạn bài được.", 403);
        lock (_khoaGhi)
        {
            var loi = KiemTra(yc, laMoi, ngonNgu);
            if (loi.Count > 0) throw new LoiSoanBai(string.Join("\n", loi));
            var cu = _ban.GetValueOrDefault(yc.Id);
            var phienBan = PhienBanHienTai(yc.Id);
            if (!laMoi && yc.PhienBan is int pb && pb != phienBan)
                throw new LoiSoanBai($"{cu?.NguoiSua ?? "Người khác"} vừa sửa bài này lúc {cu?.LucSua.ToLocalTime():HH:mm dd/MM}. Tải lại bài để xem bản mới rồi sửa tiếp.", 409);

            var testAn = DoiTest(yc.TestAn ?? [], laMoi ? null : yc.Id);
            var bai = TaoBai(yc, DoiTest(yc.Tests ?? [], null));

            var truoc = laMoi ? null : Kho.Lay(yc.Id);   // vị trí đang dùng (đã tính kéo thả) trước khi lưu
            var luc = _clock.GetUtcNow();
            var lan = new LanSuaBai(nd.UserId, nd.HoTen, luc, laMoi ? "them" : "sua");
            var ban = new BanSoanBai(bai, testAn,
                string.IsNullOrWhiteSpace(yc.LoiGiaiMau) ? null : yc.LoiGiaiMau.Replace("\r\n", "\n"),
                string.IsNullOrWhiteSpace(yc.LoiGiaiMau) ? null : yc.NgonNguLoiGiai,
                LaBaiMoi: laMoi || cu?.LaBaiMoi == true,
                PhienBan: phienBan + 1, nd.UserId, nd.HoTen, luc,
                [.. (cu?.LichSu ?? []).TakeLast(SoLanSuaGiuLai - 1), lan]);
            Ghi(ban);
            Kho.PhuBanSoan(bai, testAn);
            _ban[bai.Id] = ban;
            // Chương đã kéo thả: chương, thứ tự trên form là vị trí mới; chèn bài vào đó và đánh số lại cả chương cũ lẫn mới
            // (không thì hai bài trùng số hoặc chương cũ hở số).
            if (bai.Chuong is { } c && (truoc is null || truoc.Chuong != c || truoc.ThuTu != bai.ThuTu)
                && (Kho.ThuTuPhu.ContainsKey(bai.Id) || Kho.ThuTuPhu.Values.Any(v => v.Chuong == c)))
                ChenVaoChuong(bai.Id, truoc?.Chuong, c, bai.ThuTu);
            return ban;
        }
    }

    public const string FileThuTu = "_thu-tu.json";

    /// <summary>
    /// Sắp xếp lại bài trong các chương gửi lên (kéo thả trên trang Soạn bài, chuyển được bài sang chương khác). Trang gửi đủ danh sách
    /// bài của từng chương theo thứ tự mới; phải đúng là hoán vị của các bài đang có trong những chương đó, không thì 409 (người khác vừa
    /// thêm, xoá, chuyển bài). Chỉ ghi chương và thứ tự (du-lieu/soan-bai/_thu-tu.json), id bài giữ nguyên nên tiến độ học sinh không mất.
    /// </summary>
    public void SapXep(IReadOnlyList<ChuongSapXep>? ds, NguoiDungHienTai nd)
    {
        if (!nd.LaNguoiDay) throw new LoiSoanBai("Chỉ thầy cô hoặc quản trị mới soạn bài được.", 403);
        if (ds is null || ds.Count == 0) throw new LoiSoanBai("Chưa có thứ tự bài để lưu.");
        lock (_khoaGhi)
        {
            var chuong = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in ds)
            {
                if (c?.Chuong is not { } id || Kho.LayChuong(id) is null) throw new LoiSoanBai($"Không có chương '{c?.Chuong}'.", 404);
                if (!chuong.Add(id)) throw new LoiSoanBai($"Chương '{id}' bị gửi hai lần.");
            }
            var dangCo = Kho.DanhSach().Where(b => b.Chuong is { } c && chuong.Contains(c)).Select(b => b.Id).ToHashSet(StringComparer.Ordinal);
            var gui = ds.SelectMany(c => c.Bai ?? []).ToList();
            if (gui.Count != dangCo.Count || gui.Distinct(StringComparer.Ordinal).Count() != gui.Count || !dangCo.SetEquals(gui))
                throw new LoiSoanBai("Danh sách bài vừa thay đổi (có người thêm, xoá hoặc chuyển bài). Tải lại trang rồi sắp xếp lại.", 409);
            DatThuTuChuong(ds);
        }
    }

    // Gọi trong _khoaGhi: đặt bài vào vị trí thuTu (1..) của chương mới, đánh số lại chương mới và chương cũ (nếu khác).
    void ChenVaoChuong(string id, string? chuongCu, string chuongMoi, int thuTu)
    {
        List<string> BaiCua(string ch) => Kho.DanhSach().Where(b => b.Chuong == ch && b.Id != id).Select(b => b.Id).ToList();
        var dich = BaiCua(chuongMoi);
        dich.Insert(Math.Clamp(thuTu - 1, 0, dich.Count), id);
        var ds = new List<ChuongSapXep> { new(chuongMoi, dich) };
        if (chuongCu is not null && chuongCu != chuongMoi && Kho.LayChuong(chuongCu) is not null) ds.Add(new(chuongCu, BaiCua(chuongCu)));
        DatThuTuChuong(ds);
    }

    // Gọi trong _khoaGhi: đánh số lại 1..n cho từng chương theo thứ tự gửi.
    void DatThuTuChuong(IEnumerable<ChuongSapXep> ds)
    {
        var moi = new Dictionary<string, ViTriBai>(Kho.ThuTuPhu, StringComparer.Ordinal);
        foreach (var c in ds)
            foreach (var (id, i) in (c.Bai ?? []).Select((id, i) => (id, i)))
                moi[id] = new ViTriBai(c.Chuong, i + 1);
        GhiThuTu(moi);
    }

    void GhiThuTu(Dictionary<string, ViTriBai> moi)
    {
        if (_thuMuc is not null)
        {
            var f = Path.Combine(_thuMuc, FileThuTu);
            File.WriteAllText(f + ".tmp", JsonSerializer.Serialize(moi, Json));
            File.Move(f + ".tmp", f, overwrite: true);
        }
        Kho.DatThuTu(moi);
    }

    /// <summary>
    /// Nhân bản một bài trong chương: bản sao (mã mới, tiêu đề thêm " (bản sao)") có đủ đề, ví dụ, test ẩn, gợi ý, code khởi đầu, lời giải
    /// mẫu, nằm ngay sau bài gốc (các bài sau lùi một). Là bài thêm mới nên không có bài nộp, tiến độ nào của học sinh.
    /// </summary>
    public BanSoanBai NhanBan(string id, NguoiDungHienTai nd)
    {
        if (!nd.LaNguoiDay) throw new LoiSoanBai("Chỉ thầy cô hoặc quản trị mới soạn bài được.", 403);
        lock (_khoaGhi)
        {
            if (Kho.LayTho(id) is not { } goc) throw new LoiSoanBai("Không có bài này.", 404);
            if (goc.Chuong is not { } chuong || Kho.LayChuong(chuong) is null) throw new LoiSoanBai("Chỉ nhân bản được bài nằm trong chương.");
            if (Kho.ChuongTrinhKiemTra(id) is not null || goc.SoSanh == "kiem-tra")
                throw new LoiSoanBai("Bài này dùng chương trình kiểm tra riêng (nằm trong repo theo mã bài) nên chưa nhân bản được.");

            var moiId = IdBanSao(id);
            var dsChuong = Kho.DanhSach().Where(b => b.Chuong == chuong).Select(b => b.Id).ToList();
            dsChuong.Insert(dsChuong.IndexOf(id) + 1, moiId);   // IndexOf = -1 không xảy ra (bài gốc đang ở chương này)
            var tieuDe = goc.TieuDe.Trim();
            const string HauTo = " (bản sao)";
            if (tieuDe.Length + HauTo.Length > 200) tieuDe = tieuDe[..(200 - HauTo.Length)].TrimEnd();
            var bai = goc with { Id = moiId, TieuDe = tieuDe + HauTo, Chuong = chuong, ThuTu = dsChuong.IndexOf(moiId) + 1, SoHienThi = 0, Tests = goc.Tests ?? [] };
            var testAn = Kho.TestAn(id).ToList();
            var (loiGiai, ngonNgu, _) = LoiGiai(id);

            var luc = _clock.GetUtcNow();
            var ban = new BanSoanBai(bai, testAn, loiGiai, loiGiai is null ? null : ngonNgu, LaBaiMoi: true,
                PhienBan: PhienBanHienTai(moiId) + 1, nd.UserId, nd.HoTen, luc, [new LanSuaBai(nd.UserId, nd.HoTen, luc, "nhan-ban")]);
            Ghi(ban);
            Kho.PhuBanSoan(bai, testAn);
            _ban[moiId] = ban;
            DatThuTuChuong([new ChuongSapXep(chuong, dsChuong)]);
            return ban;
        }
    }

    /// <summary>Mã cho bản sao: &lt;mã&gt;-ban-sao, trùng thì thêm -2, -3... (không dùng lại mã của bài đã bỏ để khỏi lẫn bài nộp cũ).</summary>
    string IdBanSao(string id)
    {
        var sach = Regex.Replace(id.ToLowerInvariant(), "[^a-z0-9_-]", "-");
        sach = (sach.Length > 48 ? sach[..48] : sach).Trim('-', '_');
        var goc = (sach.Length > 0 ? sach : "bai") + "-ban-sao";
        var moi = goc;
        for (var i = 2; Kho.Lay(moi) is not null || _ban.ContainsKey(moi) || PhienBanHienTai(moi) > 0; i++) moi = $"{goc}-{i}";
        return moi;
    }

    /// <summary>
    /// Bỏ bản soạn: bài có sẵn trở về bản trong repo, bài thêm mới thì không còn trên web. File bản soạn không bị xoá mà chuyển
    /// sang soan-bai/da-bo/ (lấy lại được nếu bấm nhầm).
    /// </summary>
    public bool Bo(string id, NguoiDungHienTai nd)
    {
        if (!nd.LaNguoiDay) throw new LoiSoanBai("Chỉ thầy cô hoặc quản trị mới soạn bài được.", 403);
        lock (_khoaGhi)
        {
            if (!_ban.TryRemove(id, out var ban)) return false;
            _phienBanBo[id] = ban.PhienBan + 1;
            Kho.BoBanSoan(id);
            // Bài thêm mới đã bỏ: bỏ luôn vị trí kéo thả của nó, đánh số lại chương để khỏi hở số.
            if (Kho.Lay(id) is null && Kho.ThuTuPhu.TryGetValue(id, out var vtBo))
            {
                var tt = new Dictionary<string, ViTriBai>(Kho.ThuTuPhu, StringComparer.Ordinal);
                tt.Remove(id);
                GhiThuTu(tt);
                DatThuTuChuong([new ChuongSapXep(vtBo.Chuong, Kho.DanhSach().Where(b => b.Chuong == vtBo.Chuong).Select(b => b.Id).ToList())]);
            }
            if (_thuMuc is not null && File.Exists(FileCua(id)))
            {
                var boDi = Path.Combine(_thuMuc, "da-bo");
                Directory.CreateDirectory(boDi);
                var lan = new LanSuaBai(nd.UserId, nd.HoTen, _clock.GetUtcNow(), "bo");
                var dich = Path.Combine(boDi, $"{id}-{lan.Luc:yyyyMMddHHmmss}.json");
                File.WriteAllText(dich + ".tmp", JsonSerializer.Serialize(ban with { LichSu = [.. ban.LichSu, lan] }, Json));
                File.Move(dich + ".tmp", dich, overwrite: true);
                File.Delete(FileCua(id));
            }
            return true;
        }
    }

    string FileCua(string id) => Path.Combine(_thuMuc!, id + ".json");

    void Ghi(BanSoanBai ban)
    {
        if (_thuMuc is null) return;
        var f = FileCua(ban.Bai.Id);
        var tam = f + ".tmp";
        File.WriteAllText(tam, JsonSerializer.Serialize(ban, Json));
        File.Move(tam, f, overwrite: true);
    }

    /// <summary>Bài (như file bai/&lt;id&gt;.json) từ yêu cầu đã kiểm tra hợp lệ: chuẩn hoá xuống dòng, bỏ ô trống, mô tả ngắn tự lấy từ đề.</summary>
    public static BaiHoc TaoBai(YeuCauLuuBai yc, IReadOnlyList<TestCongKhai> tests)
    {
        var deBai = yc.DeBai!.Replace("\r\n", "\n").Trim();
        return new BaiHoc(
            yc.Id, yc.TieuDe!.Trim(),
            string.IsNullOrWhiteSpace(yc.MoTaNgan) ? MoTaTuDe(deBai) : yc.MoTaNgan.Trim(),
            yc.NhomTuoi ?? "", deBai,
            (yc.CodeMau ?? []).Where(kv => !string.IsNullOrWhiteSpace(kv.Value)).ToDictionary(kv => kv.Key, kv => kv.Value.Replace("\r\n", "\n")),
            tests,
            yc.BacGoiYToiDa,
            (yc.KhaiNiemChuaDay ?? []).Select(k => k.Trim()).Where(k => k.Length > 0).Distinct().ToList(),
            (yc.GoiYSoanSan ?? []).Select(g => g with
            {
                Loai = g.Loai.ToUpperInvariant(), NoiDung = g.NoiDung.Trim(),
                DauVao = string.IsNullOrEmpty(g.DauVao) ? null : g.DauVao, Nhan = string.IsNullOrEmpty(g.Nhan) ? null : g.Nhan,
                Chua = string.IsNullOrEmpty(g.Chua) ? null : g.Chua, NgonNgu = g.NgonNgu is { Count: > 0 } ? g.NgonNgu : null,
            }).ToList(),
            string.IsNullOrWhiteSpace(yc.Chuong) ? null : yc.Chuong, yc.ThuTu, yc.DoKho,
            string.IsNullOrWhiteSpace(yc.MaGoc) ? null : yc.MaGoc.Trim(), yc.SoSanh ?? "token");
    }

    /// <summary>Mô tả ngắn hiện ở danh sách bài: đoạn đầu của đề, bỏ ký hiệu markdown, tối đa 120 ký tự.</summary>
    public static string MoTaTuDe(string deBai)
    {
        var t = Regex.Replace(deBai, @"[#*`>|]", "");
        t = Regex.Replace(t, @"\s+", " ").Trim();
        return t.Length <= 120 ? t : t[..119].TrimEnd() + "…";
    }
}
