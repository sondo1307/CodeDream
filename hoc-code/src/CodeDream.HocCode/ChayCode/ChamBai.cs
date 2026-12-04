using System.Globalization;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.ChayCode;

/// <summary>
/// Kết quả một test. Test ẩn (không có trong đề) vẫn trả đầu vào, đáp án và đầu ra của em sau khi nộp, giống trang
/// kết quả chấm của oj.codedream; dữ liệu dài thì cắt bớt và thêm "..." ở cuối.
/// </summary>
public sealed record KetQuaTest(string Ten, bool An, string Loai, int ThoiGianMs,
    string? DauVao, string? DauRa, string? MongDoi, string? ThongBaoLoi);

/// <summary>Loai: AC/WA/CE/RE/TLE. Text: tóm tắt gửi cho Robo (dữ liệu test dài được cắt ngắn).</summary>
public sealed record TomTatCham(string Loai, string Text, string? Loi, int SoDung, int Tong);

public sealed record KetQuaNop(IReadOnlyList<KetQuaTest> Tests, TomTatCham TomTat);

/// <summary>Chấm bài ở máy chủ với cả ví dụ công khai và test ẩn, giống cách oj.codedream chấm.</summary>
public sealed class ChamBai(BoChayCode chay, BaiHocStore baiHoc)
{
    public async Task<KetQuaNop> NopAsync(string baiId, string ngonNgu, string code, CancellationToken ct)
    {
        var bai = baiHoc.Lay(baiId) ?? throw new ArgumentException("Không có bài học này.");
        return await ChamAsync(baiId, bai.SoSanh, bai.Tests, baiHoc.TestAn(baiId), ngonNgu, code, ct);
    }

    /// <summary>
    /// Chấm code với bộ test cho sẵn (trang soạn bài: thầy cô chạy thử lời giải với các test đang soạn, chưa lưu).
    /// <paramref name="baiIdKiemTra"/>: bài có chương trình kiểm tra riêng (nhiều đáp án đúng) thì dùng chương trình đó.
    /// </summary>
    public async Task<KetQuaNop> ChamAsync(string? baiIdKiemTra, string soSanh, IReadOnlyList<TestCongKhai> tests,
        IReadOnlyList<TestCongKhai> testAn, string ngonNgu, string code, CancellationToken ct)
    {
        var baiId = baiIdKiemTra ?? "";
        var ca = tests.Select((t, i) => (Ten: $"Ví dụ {i + 1}", An: false, t.DauVao, t.MongDoi))
            .Concat(testAn.Select((t, i) => (Ten: $"Test ẩn {i + 1}", An: true, t.DauVao, t.MongDoi)))
            .ToList();
        var kq = await chay.ChayAsync(ngonNgu, code, ca.Select(c => c.DauVao).ToList(), ct, choPhepTrinhDuyet: true, toiDaTest: 300);

        var ds = new List<KetQuaTest>();
        for (int i = 0; i < ca.Count; i++)
        {
            var c = ca[i];
            // Lỗi biên dịch: một kết quả dùng cho mọi test.
            var r = i < kq.Count ? kq[i] : kq.Count == 1 && kq[0].LoaiLoi == "CE" ? kq[0] : new KetQuaChay("", "RE", "Không chạy được.", 0);
            var loai = r.LoaiLoi ?? (await DungAsync(baiId, soSanh, c.DauVao, r.DauRa, c.MongDoi, ct) ? "AC" : "WA");
            ds.Add(c.An
                ? new(c.Ten, true, loai, r.ThoiGianMs, Cat(c.DauVao), Cat(r.DauRa), Cat(c.MongDoi), r.ThongBaoLoi)
                : new(c.Ten, false, loai, r.ThoiGianMs, c.DauVao, r.DauRa, c.MongDoi, r.ThongBaoLoi));
        }
        return new(ds, TomTat(ds));
    }

    async Task<bool> DungAsync(string baiId, string soSanh, string dauVao, string dauRa, string mongDoi, CancellationToken ct) =>
        // Bài nhiều đáp án đúng: bộ chấm riêng đọc 3 file (đầu vào, đầu ra của em, đáp án mẫu); có Docker thì chạy trong container.
        baiHoc.ChuongTrinhKiemTra(baiId) is { } kiem
            ? await chay.KiemTraAsync(kiem, dauVao, dauRa, mongDoi, ct)
            : Khop(dauRa, mongDoi, soSanh);

    static TomTatCham TomTat(List<KetQuaTest> ds)
    {
        var dung = ds.Count(t => t.Loai == "AC");
        var sai = ds.FirstOrDefault(t => t.Loai != "AC");
        if (sai is null) return new("AC", "AC", null, dung, ds.Count);
        var text = sai.Loai switch
        {
            "CE" => "CE",
            "WA" => $"WA {sai.Ten}: đầu vào {Ngan(sai.DauVao)}, mong đợi \"{Ngan(ChuanHoa(sai.MongDoi))}\", nhận \"{Ngan(ChuanHoa(sai.DauRa))}\"",
            _ => $"{sai.Loai} {sai.Ten}: đầu vào {Ngan(sai.DauVao)}",
        };
        return new(sai.Loai, text, sai.ThongBaoLoi, dung, ds.Count);
    }

    /// <summary>Số ký tự tối đa mỗi ô dữ liệu test trả về trình duyệt (oj.codedream cũng cắt bớt test lớn khi hiển thị).</summary>
    public const int KyTuHienToiDa = 2000;

    static string? Cat(string? s) => s is null || s.Length <= KyTuHienToiDa ? s : s[..KyTuHienToiDa] + "...";

    // Gửi cho Robo: ngắn hơn nữa để không tốn token.
    static string Ngan(string? s) => s is null ? "" : s.Length <= 300 ? s : s[..300] + "...";

    static string ChuanHoa(string? s) =>
        string.Join('\n', (s ?? "").Replace("\r\n", "\n").Split('\n').Select(d => d.TrimEnd())).Trim();

    static string ChuanHoaDong(string? s) =>
        string.Join('\n', (s ?? "").Replace("\r\n", "\n").Split('\n').Select(d => d.TrimEnd())).TrimEnd('\n');

    /// <summary>
    /// Bài SQL: kết quả là bảng (dòng đầu tên cột, mỗi dòng sau một bản ghi, ô ngăn bằng TAB). Không so tên cột,
    /// chỉ so số cột và giá trị; số so theo giá trị (2.5 = 2.5000). "bang": thứ tự dòng tuỳ ý (đề không yêu cầu ORDER BY);
    /// "bang-thu-tu": phải đúng thứ tự.
    /// </summary>
    public static bool KhopBang(string? dauRa, string? mongDoi, bool thuTu)
    {
        static List<string>? Doc(string? s, out int soCot)
        {
            soCot = -1;
            var dong = (s ?? "").Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
            if (dong.Length == 0 || dong[0].Length == 0) return null;
            soCot = dong[0].Split('\t').Length;
            return dong.Skip(1).Select(d => string.Join('\t', d.Split('\t').Select(ChuanHoaO))).ToList();
        }
        var a = Doc(dauRa, out var cotA);
        var b = Doc(mongDoi, out var cotB);
        if (a is null || b is null || cotA != cotB || a.Count != b.Count) return false;
        if (!thuTu) { a.Sort(StringComparer.Ordinal); b.Sort(StringComparer.Ordinal); }
        return a.SequenceEqual(b);
    }

    /// <summary>Ô số đưa về dạng chuẩn (bỏ số 0 thừa sau dấu chấm) để 45000 = 45000.00.</summary>
    public static string ChuanHoaO(string o)
    {
        o = o.TrimEnd();
        if (o.Length > 0 && (char.IsDigit(o[0]) || o[0] is '-' or '.')
            && decimal.TryParse(o, NumberStyles.Float, CultureInfo.InvariantCulture, out var x))
            return x.ToString("0.############################", CultureInfo.InvariantCulture);
        return o;
    }

    static readonly char[] KhoangTrang = [' ', '\t', '\r', '\n'];

    /// <summary>So từng từ (bỏ qua khoảng trắng thừa, dòng trống cuối); so-thuc: số lệch ≤ 1e-6 (tuyệt đối hoặc tương đối) vẫn đúng.</summary>
    public static bool Khop(string? dauRa, string? mongDoi, string soSanh)
    {
        if (soSanh is "bang" or "bang-thu-tu") return KhopBang(dauRa, mongDoi, soSanh == "bang-thu-tu");
        // Bài vẽ hình: khoảng trắng đầu và giữa dòng có nghĩa, chỉ bỏ khoảng trắng cuối dòng và dòng trống cuối.
        if (soSanh == "dong") return ChuanHoaDong(dauRa) == ChuanHoaDong(mongDoi);
        var a = (dauRa ?? "").Split(KhoangTrang, StringSplitOptions.RemoveEmptyEntries);
        var b = (mongDoi ?? "").Split(KhoangTrang, StringSplitOptions.RemoveEmptyEntries);
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] == b[i]) continue;
            if (soSanh == "so-thuc"
                && double.TryParse(a[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                && double.TryParse(b[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
                && Math.Abs(x - y) <= 1e-6 * Math.Max(1, Math.Abs(y)))
                continue;
            return false;
        }
        return true;
    }
}
