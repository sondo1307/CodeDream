using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.ChayCode;

public sealed record KetQuaChay(string DauRa, string? LoaiLoi, string? ThongBaoLoi, int ThoiGianMs);

public sealed record NgonNguThongTin(string Id, string Ten, string CheDo, string CodeMirror, bool CoSan, string? LyDo);

/// <summary>
/// Biên dịch một lần, chạy lần lượt với từng đầu vào trong thư mục tạm, có giới hạn thời gian và độ dài đầu ra.
/// KHÔNG phải sandbox: chỉ an toàn khi người chạy là chính chủ máy.
/// </summary>
public sealed class BoChayCode
{
    readonly ChayCodeOptions _opt;
    readonly SemaphoreSlim _hang;
    readonly string _path;
    readonly Dictionary<string, (NgonNguOptions Opt, bool CoSan, string? LyDo)> _ngonNgu;

    public BoChayCode(IOptions<ChayCodeOptions> options)
    {
        _opt = options.Value;
        _hang = new SemaphoreSlim(Math.Max(1, _opt.SoLanChayCungLuc));
        var nha = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var them = _opt.ThuMucTimLenh.Select(d => d.StartsWith('~') ? nha + d[1..] : d);
        _path = string.Join(Path.PathSeparator, them.Append(Environment.GetEnvironmentVariable("PATH") ?? ""));

        _ngonNgu = _opt.NgonNgu.ToDictionary(n => n.Id, n =>
        {
            if (n.CheDo == "trinh-duyet") return (n, true, (string?)null);
            if (!_opt.ChoPhepChayTrenMay) return (n, false, "Máy chủ chưa bật chạy code (cần sandbox).");
            var lenh = new[] { n.BienDich.FirstOrDefault(), n.Chay.FirstOrDefault() }
                .Where(l => l is not null && !l.StartsWith("./")).Select(l => l!).Distinct();
            var thieu = lenh.FirstOrDefault(l => TimLenh(l) is null);
            return (n, thieu is null, thieu is null ? null : $"Máy chưa cài '{thieu}'.");
        }, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<NgonNguThongTin> DanhSach() =>
        _ngonNgu.Values.Select(v => new NgonNguThongTin(v.Opt.Id, v.Opt.Ten, v.Opt.CheDo, v.Opt.CodeMirror, v.CoSan, v.LyDo)).ToList();

    public bool CoNgonNgu(string id) => _ngonNgu.ContainsKey(id);

    string? TimLenh(string ten)
    {
        if (Path.IsPathRooted(ten)) return File.Exists(ten) ? ten : null;
        foreach (var d in _path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var p = Path.Combine(d, ten);
            if (File.Exists(p)) return p;
        }
        return null;
    }

    /// <param name="choPhepTrinhDuyet">
    /// Chấm bài có test ẩn: ngôn ngữ thường chạy trên trình duyệt (Python) cũng chạy ở máy chủ nếu có cấu hình <c>Chay</c>.
    /// </param>
    public async Task<IReadOnlyList<KetQuaChay>> ChayAsync(string ngonNgu, string code, IReadOnlyList<string> dauVao, CancellationToken ct,
        bool choPhepTrinhDuyet = false, int toiDaTest = 20)
    {
        if (!_ngonNgu.TryGetValue(ngonNgu, out var nn)) throw new ArgumentException($"Không hỗ trợ ngôn ngữ '{ngonNgu}'.");
        if (nn.Opt.CheDo == "trinh-duyet")
        {
            if (!choPhepTrinhDuyet || nn.Opt.Chay.Count == 0) throw new ArgumentException($"{nn.Opt.Ten} chạy trên trình duyệt.");
            if (!_opt.ChoPhepChayTrenMay) throw new InvalidOperationException("Máy chủ chưa bật chạy code (cần sandbox).");
            if (TimLenh(nn.Opt.Chay[0]) is null) throw new InvalidOperationException($"Máy chưa cài '{nn.Opt.Chay[0]}'.");
        }
        else if (!nn.CoSan) throw new InvalidOperationException(nn.LyDo);
        if (code.Length > 50_000) throw new ArgumentException("Code quá dài.");
        if (dauVao.Count > toiDaTest) throw new ArgumentException("Quá nhiều test.");

        await _hang.WaitAsync(ct);
        var thuMuc = Directory.CreateTempSubdirectory("codedream-").FullName;
        try
        {
            await File.WriteAllTextAsync(Path.Combine(thuMuc, nn.Opt.TenFile), code, ct);

            if (nn.Opt.BienDich.Count > 0)
            {
                var bd = await ChayLenhAsync(nn.Opt.BienDich, thuMuc, "", nn.Opt.GiayBienDichToiDa ?? _opt.GiayBienDichToiDa, ct);
                if (bd.HetGio) return [new("", "CE", "Biên dịch quá lâu.", bd.Ms)];
                if (bd.MaThoat != 0) return [new("", "CE", LamGon(bd.Loi + bd.Ra, thuMuc), bd.Ms)];
            }

            var ketQua = new List<KetQuaChay>();
            foreach (var vao in dauVao)
            {
                var r = await ChayLenhAsync(nn.Opt.Chay, thuMuc, vao, _opt.GiayChayToiDa, ct);
                if (r.HetGio) ketQua.Add(new(r.Ra, "TLE", $"Chương trình chạy quá {_opt.GiayChayToiDa} giây.", r.Ms));
                else if (r.MaThoat != 0)
                    ketQua.Add(new(r.Ra, "RE", LamGon(string.IsNullOrWhiteSpace(r.Loi) ? $"Chương trình dừng với mã lỗi {r.MaThoat}." : r.Loi, thuMuc), r.Ms));
                else ketQua.Add(new(r.Ra, null, null, r.Ms));
            }
            return ketQua;
        }
        finally
        {
            _hang.Release();
            try { Directory.Delete(thuMuc, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    sealed record KetQuaLenh(int MaThoat, string Ra, string Loi, bool HetGio, int Ms);

    async Task<KetQuaLenh> ChayLenhAsync(List<string> lenh, string thuMuc, string dauVao, int giay, CancellationToken ct)
    {
        var dau = lenh[0].StartsWith("./") ? Path.Combine(thuMuc, lenh[0][2..]) : TimLenh(lenh[0]) ?? lenh[0];
        var psi = new ProcessStartInfo(dau)
        {
            WorkingDirectory = thuMuc,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            StandardInputEncoding = new UTF8Encoding(false),
        };
        foreach (var a in lenh.Skip(1)) psi.ArgumentList.Add(a);
        psi.Environment["PATH"] = _path;
        psi.Environment["LANG"] = "en_US.UTF-8";
        psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        psi.Environment["DOTNET_NOLOGO"] = "1";

        var dongHo = Stopwatch.StartNew();
        using var p = Process.Start(psi)!;
        using var hetGio = CancellationTokenSource.CreateLinkedTokenSource(ct);
        hetGio.CancelAfter(TimeSpan.FromSeconds(giay));

        var docRa = DocCoGioiHanAsync(p.StandardOutput, p, hetGio.Token);
        var docLoi = DocCoGioiHanAsync(p.StandardError, p, hetGio.Token);
        try
        {
            await p.StandardInput.WriteAsync(dauVao.EndsWith('\n') ? dauVao : dauVao + "\n");
            p.StandardInput.Close();
        }
        catch (IOException) { } // chương trình thoát trước khi đọc hết đầu vào

        bool quaGio = false;
        try { await p.WaitForExitAsync(hetGio.Token); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            quaGio = true;
            try { p.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
        }
        var ra = await docRa;
        var loi = await docLoi;
        return new KetQuaLenh(quaGio ? -1 : p.ExitCode, ra, loi, quaGio, (int)dongHo.ElapsedMilliseconds);
    }

    /// <summary>Đọc stream nhưng dừng chương trình nếu in quá nhiều (ví dụ in trong vòng lặp vô hạn).</summary>
    async Task<string> DocCoGioiHanAsync(StreamReader r, Process p, CancellationToken ct)
    {
        var sb = new StringBuilder();
        var buf = new char[4096];
        try
        {
            int n;
            while ((n = await r.ReadAsync(buf, ct)) > 0)
            {
                sb.Append(buf, 0, n);
                if (sb.Length > _opt.SoKyTuDauRaToiDa)
                {
                    try { p.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
                    sb.Length = _opt.SoKyTuDauRaToiDa;
                    sb.Append("\n…(đầu ra quá dài, đã cắt)");
                    break;
                }
            }
        }
        catch (OperationCanceledException) { }
        return sb.ToString();
    }

    /// <summary>Bỏ đường dẫn thư mục tạm khỏi thông báo lỗi và cắt bớt cho dễ đọc.</summary>
    static string LamGon(string s, string thuMuc)
    {
        // macOS: /var/... là symlink của /private/var/..., trình biên dịch có thể in cả hai dạng.
        foreach (var d in new[] { "/private" + thuMuc, thuMuc })
            s = s.Replace(d + Path.DirectorySeparatorChar, "").Replace(d, "");
        s = s.Trim();
        return s.Length > 4000 ? s[..4000] + "\n…" : s;
    }
}
