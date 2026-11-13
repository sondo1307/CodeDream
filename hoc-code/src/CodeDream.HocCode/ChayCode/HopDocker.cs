namespace CodeDream.HocCode.ChayCode;

/// <summary>
/// Hộp cách ly bằng Docker, dùng chung cho macOS, Windows và Linux. Mỗi lần chạy/nộp:
///   - container BIÊN DỊCH: không mạng, thư mục bài làm (ghi được) + volume cache trình biên dịch, rồi xoá;
///   - container CHẠY: không mạng, ổ gốc chỉ đọc, thư mục bài làm chỉ đọc, /tmp nhỏ, giới hạn RAM / CPU / số tiến trình,
///     không quyền đặc biệt; mỗi test là một lần docker exec có "timeout" bên trong; xong thì xoá container.
/// Container không thấy file nào của máy chủ ngoài thư mục bài làm. Image: trien-khai/docker/Dockerfile.
/// </summary>
public sealed class HopDocker
{
    readonly string _docker;
    readonly ChayCodeOptions _opt;
    readonly string _nguoi;               // uid:gid chạy trong container (file tạo ra thuộc về người chạy web)
    readonly Lock _khoa = new();
    DateTime _lanKiem = DateTime.MinValue;
    bool _sanSang;
    string? _lyDo = "Chưa kiểm tra Docker.";

    public HopDocker(string docker, ChayCodeOptions opt)
    {
        _docker = docker;
        _opt = opt;
        _nguoi = OperatingSystem.IsWindows() ? "1000:1000"
            : $"{HopDocker.ChayLay("id", "-u") ?? "1000"}:{HopDocker.ChayLay("id", "-g") ?? "1000"}";
    }

    string Image => _opt.ImageDocker;

    /// <summary>Docker đang chạy và đã có image chấm bài (kiểm tra lại mỗi 20 giây).</summary>
    public bool SanSang { get { KiemTra(); return _sanSang; } }
    public string? LyDo { get { KiemTra(); return _lyDo; } }

    void KiemTra()
    {
        lock (_khoa)
        {
            if (DateTime.UtcNow - _lanKiem < TimeSpan.FromSeconds(_sanSang ? 60 : 20)) return;
            _lanKiem = DateTime.UtcNow;
            if (ChayLay(_docker, "image", "inspect", "--format", "{{.Id}}", Image) is not null) { _sanSang = true; _lyDo = null; return; }
            _sanSang = false;
            _lyDo = ChayLay(_docker, "info", "--format", "{{.ServerVersion}}") is null
                ? "Docker chưa chạy trên máy chủ."
                : $"Chưa có image chấm bài '{Image}' (chạy: docker build -t {Image} trien-khai/docker).";
        }
    }

    static readonly string[] MoiTruongBienDich =
    [
        "HOME=/tmp", "TMPDIR=/tmp", "LANG=C.UTF-8",
        "DOTNET_CLI_HOME=/tmp", "NUGET_PACKAGES=/cache/nuget", "DOTNET_CLI_TELEMETRY_OPTOUT=1",
        "DOTNET_NOLOGO=1", "DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1", "DOTNET_CLI_USE_MSBUILD_SERVER=0", "MSBUILDDISABLENODEREUSE=1",
        "DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1", "DOTNET_EnableDiagnostics=0",
        "GOCACHE=/cache/go-build", "GOPATH=/cache/gopath", "GOTELEMETRY=off", "GOFLAGS=-mod=mod", "GOTOOLCHAIN=local",
    ];
    static readonly string[] MoiTruongChay =
        ["HOME=/tmp", "TMPDIR=/tmp", "LANG=C.UTF-8", "DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1", "DOTNET_EnableDiagnostics=0"];

    // --mount thay cho -v: đường dẫn Windows có dấu ":" (C:\...) không bị hiểu nhầm.
    static string[] GanThuMuc(string thuMuc, string dich, bool chiDoc) =>
        ["--mount", $"type=bind,source={thuMuc},target={dich}" + (chiDoc ? ",readonly" : "")];

    static IEnumerable<string> E(IEnumerable<string> ds) => ds.SelectMany(e => new[] { "-e", e });

    // Chung cho mọi container: không mạng, không quyền đặc biệt, ổ gốc chỉ đọc, chạy bằng người dùng thường.
    IEnumerable<string> Chung(string ten) =>
        ["run", "--name", ten, "--network", "none", "--cap-drop", "ALL", "--security-opt", "no-new-privileges",
         "--read-only", "--user", _nguoi, "--init"];

    /// <summary>Biên dịch trong container riêng (có volume cache), tự xoá khi xong.</summary>
    public List<string> LenhBienDich(string ten, string thuMuc, IReadOnlyList<string> lenh) =>
        [_docker, .. Chung(ten), "--rm", "--memory", "2g", "--memory-swap", "2g", "--pids-limit", "512", "--cpus", "2",
         "--tmpfs", "/tmp:rw,exec,size=1g", .. GanThuMuc(thuMuc, "/bai", false), "--mount", $"type=volume,source={_opt.VolumeCacheDocker},target=/cache", "-w", "/bai",
         .. E(MoiTruongBienDich), Image, .. lenh];

    /// <summary>Mở container chạy bài (chờ sẵn); các test chạy bằng <see cref="LenhChay"/>.</summary>
    public List<string> LenhMoHop(string ten, string thuMuc) =>
        [_docker, .. Chung(ten), "-d", "--rm", "--memory", $"{_opt.MbBoNhoToiDa}m", "--memory-swap", $"{_opt.MbBoNhoToiDa}m",
         "--pids-limit", "64", "--cpus", "1", "--tmpfs", "/tmp:rw,noexec,size=16m", .. GanThuMuc(thuMuc, "/bai", true), "-w", "/bai",
         .. E(MoiTruongChay), Image, "sleep", "infinity"];

    /// <summary>
    /// Chạy một test: "timeout" bên trong container dừng chương trình đúng giờ (TERM, thoát 124; không chịu dừng thì KILL
    /// sau 1 giây, thoát 137). Bị giết vì quá RAM cũng thoát 137 — BoChayCode phân biệt bằng thời gian chạy.
    /// </summary>
    public List<string> LenhChay(string ten, IReadOnlyList<string> lenh, int giay) =>
        [_docker, "exec", "-i", "-w", "/bai", .. E(MoiTruongChay), ten, "timeout", "-k", "1s", $"{giay}s", .. lenh];

    public List<string> LenhXoa(string ten) => [_docker, "rm", "-f", ten];

    /// <summary>Bộ chấm riêng (Python, của thầy cô) chạy trong container: thư mục chứa bộ chấm + 3 file dữ liệu, chỉ đọc.</summary>
    public List<string> LenhKiemTra(string ten, string thuMuc, string tenFileKiemTra) =>
        [_docker, .. Chung(ten), "--rm", "-i", "--memory", "512m", "--memory-swap", "512m", "--pids-limit", "64",
         "--tmpfs", "/tmp:rw,noexec,size=16m", .. GanThuMuc(thuMuc, "/k", true), "-w", "/k", .. E(MoiTruongChay), Image,
         "timeout", "-s", "KILL", "10s", "python3", "-I", tenFileKiemTra, "vao.txt", "ra.txt", "dap-an.txt"];

    public static string TenMoi(string loai) => $"codedream-{loai}-{Guid.NewGuid():N}"[..40];

    /// <summary>Chạy một lệnh (ngoài hộp) và lấy kết quả; lỗi thì null.</summary>
    internal static string? ChayLay(string lenh, params string[] thamSo)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(lenh) { RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var t in thamSo) psi.ArgumentList.Add(t);
            using var p = System.Diagnostics.Process.Start(psi)!;
            var ra = p.StandardOutput.ReadToEnd().Trim();
            if (!p.WaitForExit(15000)) { try { p.Kill(true); } catch (InvalidOperationException) { } return null; }
            return p.ExitCode == 0 && ra.Length > 0 ? ra : null;
        }
        catch (Exception) { return null; }
    }
}
