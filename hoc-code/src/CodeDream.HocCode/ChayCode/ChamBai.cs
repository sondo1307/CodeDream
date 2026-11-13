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
        var ca = bai.Tests.Select((t, i) => (Ten: $"Ví dụ {i + 1}", An: false, t.DauVao, t.MongDoi))
            .Concat(baiHoc.TestAn(baiId).Select((t, i) => (Ten: $"Test ẩn {i + 1}", An: true, t.DauVao, t.MongDoi)))
            .ToList();
        var kq = await chay.ChayAsync(ngonNgu, code, ca.Select(c => c.DauVao).ToList(), ct, choPhepTrinhDuyet: true, toiDaTest: 300);

        var ds = new List<KetQuaTest>();
        for (int i = 0; i < ca.Count; i++)
        {
            var c = ca[i];
            // Lỗi biên dịch: một kết quả dùng cho mọi test.
            var r = i < kq.Count ? kq[i] : kq.Count == 1 && kq[0].LoaiLoi == "CE" ? kq[0] : new KetQuaChay("", "RE", "Không chạy được.", 0);
            var loai = r.LoaiLoi ?? (await DungAsync(baiId, bai.SoSanh, c.DauVao, r.DauRa, c.MongDoi, ct) ? "AC" : "WA");
            ds.Add(c.An
                ? new(c.Ten, true, loai, r.ThoiGianMs, Cat(c.DauVao), Cat(r.DauRa), Cat(c.MongDoi), r.ThongBaoLoi)
                : new(c.Ten, false, loai, r.ThoiGianMs, c.DauVao, r.DauRa, c.MongDoi, r.ThongBaoLoi));
        }
        return new(ds, TomTat(ds));
    }

    async Task<bool> DungAsync(string baiId, string soSanh, string dauVao, string dauRa, string mongDoi, CancellationToken ct)
    {
        if (baiHoc.ChuongTrinhKiemTra(baiId) is not { } kiem) return Khop(dauRa, mongDoi, soSanh);
        // Bài nhiều đáp án đúng: chương trình kiểm tra đọc 3 file (đầu vào, đầu ra của em, đáp án mẫu).
        var thuMuc = Directory.CreateTempSubdirectory("codedream-kt-").FullName;
        try
        {
            string F(string ten, string nd) { var p = Path.Combine(thuMuc, ten); File.WriteAllText(p, nd); return p; }
            var psi = new System.Diagnostics.ProcessStartInfo("python3") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (var a in new[] { "-I", kiem, F("vao.txt", dauVao), F("ra.txt", dauRa), F("dap-an.txt", mongDoi) }) psi.ArgumentList.Add(a);
            using var p = System.Diagnostics.Process.Start(psi)!;
            using var het = CancellationTokenSource.CreateLinkedTokenSource(ct);
            het.CancelAfter(TimeSpan.FromSeconds(10));
            try { await p.WaitForExitAsync(het.Token); }
            catch (OperationCanceledException) { try { p.Kill(true); } catch (InvalidOperationException) { } return false; }
            return p.ExitCode == 0;
        }
        finally { try { Directory.Delete(thuMuc, true); } catch (IOException) { } }
    }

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

    static readonly char[] KhoangTrang = [' ', '\t', '\r', '\n'];

    /// <summary>So từng từ (bỏ qua khoảng trắng thừa, dòng trống cuối); so-thuc: số lệch ≤ 1e-6 (tuyệt đối hoặc tương đối) vẫn đúng.</summary>
    public static bool Khop(string? dauRa, string? mongDoi, string soSanh)
    {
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
