using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.ChayCode;

public sealed record KetQuaChay(string DauRa, string? LoaiLoi, string? ThongBaoLoi, int ThoiGianMs);

public sealed record NgonNguThongTin(string Id, string Ten, string CheDo, string CodeMirror, bool CoSan, string? LyDo);

/// <summary>
/// Biên dịch một lần, chạy lần lượt với từng đầu vào, có giới hạn thời gian, bộ nhớ và độ dài đầu ra.
/// Có Docker (đang chạy, đã build image chấm bài) thì mọi bước chạy trong container cách ly (<see cref="HopDocker"/>)
/// và học sinh ở máy khác dùng được. Không có Docker thì chạy thẳng trên máy: chỉ cho chính máy chủ dùng.
/// </summary>
public sealed class BoChayCode
{
    readonly ChayCodeOptions _opt;
    readonly SemaphoreSlim _hang;
    readonly string _path;
    readonly Dictionary<string, (NgonNguOptions Opt, bool CoSan, string? LyDo)> _ngonNgu;
    readonly HopDocker? _docker;
    readonly MaySql? _sql;

    /// <summary>Code chạy trong container cách ly: cho phép học sinh ở máy khác chạy/nộp bài.</summary>
    public bool CoCachLy => _docker?.SanSang == true;

    public BoChayCode(IOptions<ChayCodeOptions> options, MaySql? sql = null)
    {
        _opt = options.Value;
        _sql = sql;
        _hang = new SemaphoreSlim(Math.Max(1, _opt.SoLanChayCungLuc));
        var nha = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var them = _opt.ThuMucTimLenh.Select(d => d.StartsWith('~') ? nha + d[1..] : d);
        _path = string.Join(Path.PathSeparator, them.Append(Environment.GetEnvironmentVariable("PATH") ?? ""));
        if (_opt.CachLy is "docker" or "tu-dong" or "" && TimLenh(OperatingSystem.IsWindows() ? "docker.exe" : "docker") is { } docker)
            _docker = new HopDocker(docker, _opt);

        // Ngôn ngữ có sẵn khi chạy thẳng trên máy (khi có Docker thì image có đủ mọi ngôn ngữ).
        _ngonNgu = _opt.NgonNgu.ToDictionary(n => n.Id, n =>
        {
            if (n.CheDo is "trinh-duyet" or "sql") return (n, true, (string?)null);
            if (!_opt.ChoPhepChayTrenMay) return (n, false, "Máy chủ chưa bật chạy code.");
            var lenh = new[] { n.BienDich.FirstOrDefault(), n.Chay.FirstOrDefault() }
                .Where(l => l is not null && !l.StartsWith("./")).Select(l => l!).Distinct();
            var thieu = lenh.FirstOrDefault(l => TimLenh(l) is null);
            return (n, thieu is null, thieu is null ? null : $"Máy chưa cài '{thieu}'.");
        }, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<NgonNguThongTin> DanhSach()
    {
        var docker = CoCachLy;
        return _ngonNgu.Values.Select(v => v.Opt.CheDo == "sql"
            ? new NgonNguThongTin(v.Opt.Id, v.Opt.Ten, v.Opt.CheDo, v.Opt.CodeMirror, _sql?.SanSang == true, _sql is null ? "Máy chủ chưa bật SQL." : _sql.LyDo)
            : new NgonNguThongTin(v.Opt.Id, v.Opt.Ten, v.Opt.CheDo, v.Opt.CodeMirror, docker || v.CoSan, docker ? null : v.LyDo)).ToList();
    }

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
    /// <param name="batBuocCachLy">Chỉ chạy trong Docker: không có hộp cách ly thì từ chối (không chạy thẳng trên máy).</param>
    public async Task<IReadOnlyList<KetQuaChay>> ChayAsync(string ngonNgu, string code, IReadOnlyList<string> dauVao, CancellationToken ct,
        bool choPhepTrinhDuyet = false, int toiDaTest = 20, bool batBuocCachLy = false)
    {
        if (!_ngonNgu.TryGetValue(ngonNgu, out var nn)) throw new ArgumentException($"Không hỗ trợ ngôn ngữ '{ngonNgu}'.");
        // SQL chạy trong MySQL với tài khoản tạm chỉ thấy đúng một CSDL (không đụng máy chủ).
        if (nn.Opt.CheDo == "sql")
        {
            if (code.Length > 50_000) throw new ArgumentException("Code quá dài.");
            if (dauVao.Count > toiDaTest) throw new ArgumentException("Quá nhiều test.");
            return _sql is null ? throw new InvalidOperationException("Máy chủ chưa bật SQL.") : await _sql.ChayAsync(code, dauVao, ct, choPhepAn: choPhepTrinhDuyet);
        }
        // Đọc CoCachLy đúng một lần và kiểm ngay tại đây (tránh Docker vừa dừng giữa lúc nơi gọi kiểm và lúc chạy).
        var docker = CoCachLy;
        if (batBuocCachLy && !docker) throw new InvalidOperationException("Máy chấm chưa bật hộp cách ly Docker.");
        if (nn.Opt.CheDo == "trinh-duyet")
        {
            if (!choPhepTrinhDuyet || nn.Opt.Chay.Count == 0) throw new ArgumentException($"{nn.Opt.Ten} chạy trên trình duyệt.");
            if (!docker && !_opt.ChoPhepChayTrenMay) throw new InvalidOperationException("Máy chủ chưa bật chạy code.");
            if (!docker && TimLenh(nn.Opt.Chay[0]) is null) throw new InvalidOperationException($"Máy chưa cài '{nn.Opt.Chay[0]}'.");
        }
        else if (!docker && !nn.CoSan) throw new InvalidOperationException(nn.LyDo);
        if (code.Length > 50_000) throw new ArgumentException("Code quá dài.");
        if (dauVao.Count > toiDaTest) throw new ArgumentException("Quá nhiều test.");

        await _hang.WaitAsync(ct);
        var thuMuc = Directory.CreateTempSubdirectory("codedream-").FullName;
        try
        {
            await File.WriteAllTextAsync(Path.Combine(thuMuc, nn.Opt.TenFile), code, ct);
            return docker ? await ChayTrongDockerAsync(nn.Opt, thuMuc, dauVao, ct) : await ChayTrenMayAsync(nn.Opt, thuMuc, dauVao, ct);
        }
        finally
        {
            _hang.Release();
            try { Directory.Delete(thuMuc, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    // ---------- Trong Docker ----------

    /// <summary>
    /// Chạy chương trình nhiều file với lệnh biên dịch, lệnh chạy riêng (Robo phiêu lưu: code học sinh + thư viện robo +
    /// luật chơi). Như <see cref="ChayAsync"/>: có Docker thì biên dịch và chạy trong hộp cách ly, không thì chạy thẳng trên
    /// máy (chỉ khi cho phép). Một đầu vào, chạy tối đa <paramref name="giayChay"/> giây. Lỗi biên dịch: LoaiLoi "CE".
    /// </summary>
    /// <param name="tepSauBienDich">
    /// File chỉ ghi vào SAU khi biên dịch xong (luật chơi): bước biên dịch chạy với thư mục ghi được, nên không để nó thấy
    /// hay sửa được những file này. File cùng tên do bước biên dịch tạo ra (kể cả liên kết tượng trưng) bị xoá trước.
    /// </param>
    public async Task<KetQuaChay> ChayTepAsync(IReadOnlyDictionary<string, string> tep, IReadOnlyList<string> bienDich, int? giayBienDich,
        IReadOnlyList<string> chay, string dauVao, int giayChay, CancellationToken ct, bool batBuocCachLy = false,
        IReadOnlyDictionary<string, string>? tepSauBienDich = null)
    {
        var docker = CoCachLy;
        if (batBuocCachLy && !docker) throw new InvalidOperationException("Máy chấm chưa bật hộp cách ly Docker.");
        if (!docker && !_opt.ChoPhepChayTrenMay) throw new InvalidOperationException("Máy chủ chưa bật chạy code.");
        if (tep.Sum(t => t.Value.Length) > 400_000) throw new ArgumentException("Code quá dài.");
        var nn = new NgonNguOptions { Id = "tep", Ten = "tep", BienDich = [.. bienDich], Chay = [.. chay], GiayBienDichToiDa = giayBienDich };
        if (!docker)
            foreach (var l in new[] { nn.BienDich.FirstOrDefault(), nn.Chay.FirstOrDefault() })
                if (l is not null && !l.StartsWith("./") && TimLenh(l) is null) throw new InvalidOperationException($"Máy chưa cài '{l}'.");

        await _hang.WaitAsync(ct);
        var thuMuc = Directory.CreateTempSubdirectory("codedream-").FullName;
        try
        {
            static void KiemTen(string ten)
            {
                if (ten.Contains('/') || ten.Contains('\\') || ten.StartsWith('.')) throw new ArgumentException("Tên file không hợp lệ.");
            }
            foreach (var (ten, noiDung) in tep)
            {
                KiemTen(ten);
                await File.WriteAllTextAsync(Path.Combine(thuMuc, ten), noiDung, ct);
            }
            void GhiSauBienDich()
            {
                foreach (var (ten, noiDung) in tepSauBienDich ?? new Dictionary<string, string>())
                {
                    KiemTen(ten);
                    var f = Path.Combine(thuMuc, ten);
                    var fi = new FileInfo(f);
                    if (fi.Exists || fi.LinkTarget is not null) File.Delete(f);              // xoá file/liên kết (không theo liên kết)
                    if (Directory.Exists(f)) throw new InvalidOperationException("Bước biên dịch tạo thư mục trùng tên file chấm.");
                    using var ghi = new FileStream(f, FileMode.CreateNew, FileAccess.Write);  // CreateNew: không ghi qua liên kết
                    ghi.Write(new System.Text.UTF8Encoding(false).GetBytes(noiDung));
                }
            }
            var kq = docker ? await ChayTrongDockerAsync(nn, thuMuc, [dauVao], ct, giayChay, GhiSauBienDich)
                : await ChayTrenMayAsync(nn, thuMuc, [dauVao], ct, giayChay, GhiSauBienDich);
            return kq.Count > 0 ? kq[0] : new KetQuaChay("", "RE", "Không chạy được.", 0);
        }
        finally
        {
            _hang.Release();
            try { Directory.Delete(thuMuc, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    async Task<IReadOnlyList<KetQuaChay>> ChayTrongDockerAsync(NgonNguOptions nn, string thuMuc, IReadOnlyList<string> dauVao, CancellationToken ct,
        int? giayChay = null, Action? sauBienDich = null)
    {
        var giay = giayChay ?? _opt.GiayChayToiDa;
        var d = _docker!;
        if (nn.BienDich.Count > 0)
        {
            var tenBd = HopDocker.TenMoi("bd");
            var giayBd = nn.GiayBienDichToiDa ?? _opt.GiayBienDichToiDa;
            KetQuaLenh bd;
            try { bd = await ChayTienTrinhAsync(d.LenhBienDich(tenBd, thuMuc, nn.BienDich), null, "", giayBd + 15, ct); }
            finally { await XoaContainerAsync(tenBd); }
            if (bd.HetGio) return [new("", "CE", "Biên dịch quá lâu.", bd.Ms)];
            if (bd.MaThoat != 0) return [new("", "CE", LamGon(bd.Loi + bd.Ra, thuMuc), bd.Ms)];
        }
        sauBienDich?.Invoke();

        var ten = HopDocker.TenMoi("chay");
        try
        {
            var mo = await ChayTienTrinhAsync(d.LenhMoHop(ten, thuMuc), null, "", 60, ct);
            if (mo.MaThoat != 0) throw new InvalidOperationException("Không mở được hộp chạy bài: " + (mo.Loi + mo.Ra).Trim());
            var ketQua = new List<KetQuaChay>();
            foreach (var vao in dauVao)
            {
                // "timeout" trong container dừng đúng giờ; bên ngoài chờ thêm chút cho docker exec.
                var r = await ChayTienTrinhAsync(d.LenhChay(ten, nn.Chay, giay), null, vao, giay + 10, ct);
                ketQua.Add(r switch
                {
                    { HetGio: true } or { MaThoat: 124 } => new(r.Ra, "TLE", $"Chương trình chạy quá {giay} giây.", r.Ms),
                    // 137 = bị KILL: chạy hết giờ (không chịu dừng) thì là quá giờ, còn sớm hơn thì là bị giết vì quá RAM.
                    { MaThoat: 137 } when r.Ms >= giay * 1000 => new(r.Ra, "TLE", $"Chương trình chạy quá {giay} giây.", r.Ms),
                    { MaThoat: 137 } => new(r.Ra, "RE", $"Chương trình dùng quá {_opt.MbBoNhoToiDa} MB bộ nhớ.", r.Ms),
                    { MaThoat: not 0 } => new(r.Ra, "RE", LamGon(string.IsNullOrWhiteSpace(r.Loi) ? $"Chương trình dừng với mã lỗi {r.MaThoat}." : r.Loi, thuMuc), r.Ms),
                    _ => new(r.Ra, null, null, r.Ms),
                });
            }
            return ketQua;
        }
        finally { await XoaContainerAsync(ten); }
    }

    async Task XoaContainerAsync(string ten)
    {
        try { await ChayTienTrinhAsync(_docker!.LenhXoa(ten), null, "", 30, CancellationToken.None); }
        catch (Exception) { }
    }

    /// <summary>
    /// Bộ chấm riêng của bài nhiều đáp án (Python): chạy `python3 kiem-tra.py vao ra dap-an`, thoát 0 là đúng.
    /// Có Docker thì chạy trong container (máy chủ không cần cài Python).
    /// </summary>
    public async Task<bool> KiemTraAsync(string fileKiemTra, string dauVao, string dauRa, string mongDoi, CancellationToken ct)
    {
        var thuMuc = Directory.CreateTempSubdirectory("codedream-kt-").FullName;
        try
        {
            File.Copy(fileKiemTra, Path.Combine(thuMuc, "kt.py"));
            await File.WriteAllTextAsync(Path.Combine(thuMuc, "vao.txt"), dauVao, ct);
            await File.WriteAllTextAsync(Path.Combine(thuMuc, "ra.txt"), dauRa, ct);
            await File.WriteAllTextAsync(Path.Combine(thuMuc, "dap-an.txt"), mongDoi, ct);
            if (CoCachLy)
            {
                var ten = HopDocker.TenMoi("kt");
                try { return (await ChayTienTrinhAsync(_docker!.LenhKiemTra(ten, thuMuc, "kt.py"), null, "", 30, ct)).MaThoat == 0; }
                finally { await XoaContainerAsync(ten); }
            }
            var r = await ChayTienTrinhAsync(["python3", "-I", "kt.py", "vao.txt", "ra.txt", "dap-an.txt"], thuMuc, "", 10, ct);
            return !r.HetGio && r.MaThoat == 0;
        }
        finally { try { Directory.Delete(thuMuc, true); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
    }

    // ---------- Thẳng trên máy (không cách ly, chỉ cho chính máy chủ) ----------

    async Task<IReadOnlyList<KetQuaChay>> ChayTrenMayAsync(NgonNguOptions nn, string thuMuc, IReadOnlyList<string> dauVao, CancellationToken ct,
        int? giayChay = null, Action? sauBienDich = null)
    {
        var giay = giayChay ?? _opt.GiayChayToiDa;
        List<string> Lenh(List<string> l) => [l[0].StartsWith("./") ? Path.Combine(thuMuc, l[0][2..]) : TimLenh(l[0]) ?? l[0], .. l.Skip(1)];
        if (nn.BienDich.Count > 0)
        {
            var bd = await ChayTienTrinhAsync(Lenh(nn.BienDich), thuMuc, "", nn.GiayBienDichToiDa ?? _opt.GiayBienDichToiDa, ct);
            if (bd.HetGio) return [new("", "CE", "Biên dịch quá lâu.", bd.Ms)];
            if (bd.MaThoat != 0) return [new("", "CE", LamGon(bd.Loi + bd.Ra, thuMuc), bd.Ms)];
        }
        sauBienDich?.Invoke();
        var ketQua = new List<KetQuaChay>();
        foreach (var vao in dauVao)
        {
            var r = await ChayTienTrinhAsync(Lenh(nn.Chay), thuMuc, vao, giay, ct);
            if (r.HetGio) ketQua.Add(new(r.Ra, "TLE", $"Chương trình chạy quá {giay} giây.", r.Ms));
            else if (r.MaThoat != 0)
                ketQua.Add(new(r.Ra, "RE", LamGon(string.IsNullOrWhiteSpace(r.Loi) ? $"Chương trình dừng với mã lỗi {r.MaThoat}." : r.Loi, thuMuc), r.Ms));
            else ketQua.Add(new(r.Ra, null, null, r.Ms));
        }
        return ketQua;
    }

    // ---------- Chạy một tiến trình: đưa đầu vào, đọc đầu ra có giới hạn, dừng khi quá giờ ----------

    sealed record KetQuaLenh(int MaThoat, string Ra, string Loi, bool HetGio, int Ms);

    async Task<KetQuaLenh> ChayTienTrinhAsync(List<string> day, string? thuMuc, string dauVao, int giay, CancellationToken ct)
    {
        var psi = new ProcessStartInfo(day[0])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            StandardInputEncoding = new UTF8Encoding(false),
        };
        if (thuMuc is not null) psi.WorkingDirectory = thuMuc;
        foreach (var a in day.Skip(1)) psi.ArgumentList.Add(a);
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
            await p.StandardInput.WriteAsync(dauVao.EndsWith('\n') || dauVao.Length == 0 ? dauVao : dauVao + "\n");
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

    /// <summary>Bỏ đường dẫn thư mục bài làm (trên máy hoặc /bai trong container) khỏi thông báo lỗi và cắt bớt cho dễ đọc.</summary>
    static string LamGon(string s, string thuMuc)
    {
        // macOS: /var/... là symlink của /private/var/..., trình biên dịch có thể in cả hai dạng.
        foreach (var d in new[] { "/private" + thuMuc, thuMuc, "/bai" })
            s = s.Replace(d + "/", "").Replace(d + Path.DirectorySeparatorChar, "").Replace(d, "");
        s = s.Trim();
        return s.Length > 4000 ? s[..4000] + "\n…" : s;
    }
}
