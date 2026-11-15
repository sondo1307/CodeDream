using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace CodeDream.HocCode.ChayCode;

/// <summary>Mục "Sql" trong appsettings: máy chấm bài SQL (MySQL).</summary>
public sealed class SqlOptions
{
    /// <summary>Tắt thì ngôn ngữ SQL hiện "chưa có".</summary>
    public bool BatTat { get; set; } = true;
    /// <summary>
    /// Rỗng: web tự bật một MySQL riêng (thư mục dữ liệu <see cref="ThuMucDuLieu"/>, chỉ nghe 127.0.0.1:<see cref="Cong"/>).
    /// Điền chuỗi kết nối tài khoản quản trị (vd. "Server=127.0.0.1;Port=3306;User=root;Password=...") để dùng MySQL có sẵn.
    /// </summary>
    public string ChuoiKetNoiQuanTri { get; set; } = "";
    public int Cong { get; set; } = 3398;
    /// <summary>Thư mục chứa bin/mysqld. Rỗng: tự tìm (/usr/local/mysql, Homebrew, PATH).</summary>
    public string ThuMucCaiDat { get; set; } = "";
    /// <summary>Tương đối với thư mục web. Nằm trong du-lieu/ (không đưa lên git).</summary>
    public string ThuMucDuLieu { get; set; } = "du-lieu/mysql";
    public int GiayChayToiDa { get; set; } = 3;
    public int SoLanChayCungLuc { get; set; } = 4;
    public int SoDongToiDa { get; set; } = 5000;
    /// <summary>"Hôm nay" của máy chấm: NOW()/CURDATE() luôn trả mốc này để đáp án không đổi theo ngày chấm.</summary>
    public string HomNay { get; set; } = "2025-11-20 09:00:00";
}

/// <summary>
/// Chạy SQL của học sinh trên MySQL. Mỗi CSDL mẫu (Data/sql/csdl/&lt;ten&gt;.sql) được nạp một lần thành <c>mau_&lt;ten&gt;</c>;
/// bài chỉ đọc (SELECT) chạy thẳng trên đó bằng tài khoản chỉ có quyền SELECT. Bài thay đổi dữ liệu (DDL/DML, test có
/// <c>@kiemtra</c>) chạy trên một bản sao tạm <c>t_xxx</c>, chạy xong câu kiểm tra thì xoá.
/// Tài khoản học sinh không có quyền FILE, không đụng được CSDL khác, mỗi câu lệnh có giới hạn thời gian.
/// </summary>
public sealed partial class MaySql(IOptions<SqlOptions> options, IHostEnvironment env, ILogger<MaySql> log) : IHostedService, IDisposable
{
    readonly SqlOptions _opt = options.Value;
    readonly string _thuMucCsdl = Path.Combine(env.ContentRootPath, "Data", "sql", "csdl");
    readonly ConcurrentDictionary<string, Lazy<Task>> _mau = new();
    readonly ConcurrentDictionary<string, object> _cauTruc = new();
    SemaphoreSlim _hang = new(4);
    Process? _mysqld;
    string _quanTri = "";
    volatile string? _lyDo = "Máy chấm SQL đang khởi động…";

    public bool SanSang => _lyDo is null;
    public string? LyDo => _lyDo;

    // ---------- Khởi động ----------

    public Task StartAsync(CancellationToken ct)
    {
        if (!_opt.BatTat) { _lyDo = "Máy chủ chưa bật SQL."; return Task.CompletedTask; }
        _hang = new SemaphoreSlim(Math.Max(1, _opt.SoLanChayCungLuc));
        _ = Task.Run(async () =>
        {
            try { await KhoiDongAsync(); _lyDo = null; log.LogInformation("Máy chấm SQL sẵn sàng."); }
            catch (Exception e) { _lyDo = "Máy chấm SQL chưa chạy được: " + e.Message; log.LogWarning(e, "Không bật được MySQL"); }
        }, CancellationToken.None);
        return Task.CompletedTask;
    }

    async Task KhoiDongAsync()
    {
        if (!string.IsNullOrWhiteSpace(_opt.ChuoiKetNoiQuanTri)) _quanTri = _opt.ChuoiKetNoiQuanTri;
        else await BatMySqlRiengAsync();

        await using var c = await MoAsync(_quanTri);
        // Bản sao tạm và tài khoản tạm còn sót từ lần chạy trước (server tắt ngang).
        foreach (var db in await DanhSachAsync(c, "SELECT SCHEMA_NAME FROM information_schema.SCHEMATA WHERE SCHEMA_NAME LIKE 't\\_%'"))
            await LenhAsync(c, $"DROP DATABASE `{db}`");
        foreach (var u in await DanhSachAsync(c, "SELECT User FROM mysql.user WHERE User LIKE 'u\\_%'"))
            await LenhAsync(c, $"DROP USER '{u}'@'%'");
    }

    async Task BatMySqlRiengAsync()
    {
        var duLieu = Path.GetFullPath(Path.Combine(env.ContentRootPath, _opt.ThuMucDuLieu));
        var fileMk = Path.Combine(duLieu, "mat-khau-quan-tri.txt");
        var data = Path.Combine(duLieu, "data");
        string KetNoi(string mk) => new MySqlConnectionStringBuilder
        {
            Server = "127.0.0.1", Port = (uint)_opt.Cong, UserID = "root", Password = mk, ConnectionTimeout = 3,
        }.ConnectionString;

        // MySQL riêng còn chạy từ lần trước: dùng luôn.
        if (File.Exists(fileMk) && await ThuKetNoiAsync(KetNoi(File.ReadAllText(fileMk).Trim()))) { _quanTri = KetNoi(File.ReadAllText(fileMk).Trim()); return; }

        var mysqld = TimMysqld() ?? throw new InvalidOperationException("máy chưa cài MySQL (không tìm thấy mysqld).");
        var coSan = Directory.Exists(data);
        if (!coSan)
        {
            Directory.CreateDirectory(duLieu);
            var kq = await ChayLenhAsync(mysqld, ["--no-defaults", "--initialize-insecure", $"--datadir={data}"], 120);
            if (kq != 0) throw new InvalidOperationException("khởi tạo thư mục dữ liệu MySQL lỗi (xem " + Path.Combine(duLieu, "mysql.log") + ").");
        }
        // Đường dẫn socket phải ngắn (< 104 ký tự trên macOS).
        var socket = Path.Combine(Path.GetTempPath().Length < 60 ? Path.GetTempPath() : "/tmp", $"codedream-sql-{_opt.Cong}.sock");
        _mysqld = Process.Start(new ProcessStartInfo(mysqld)
        {
            ArgumentList =
            {
                "--no-defaults", $"--datadir={data}", "--bind-address=127.0.0.1", $"--port={_opt.Cong}", $"--socket={socket}",
                "--mysqlx=OFF", "--secure-file-priv=NULL", "--local-infile=0", "--max-connections=80",
                "--character-set-server=utf8mb4", $"--log-error={Path.Combine(duLieu, "mysql.log")}",
                $"--pid-file={Path.Combine(duLieu, "mysqld.pid")}", "--skip-log-bin",
            },
            UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
        }) ?? throw new InvalidOperationException("không bật được mysqld.");

        var mk = coSan && File.Exists(fileMk) ? File.ReadAllText(fileMk).Trim() : "";
        for (int i = 0; ; i++)
        {
            if (await ThuKetNoiAsync(KetNoi(mk))) break;
            if (_mysqld.HasExited || i > 60) throw new InvalidOperationException("mysqld không lên (xem " + Path.Combine(duLieu, "mysql.log") + ").");
            await Task.Delay(500);
        }
        if (mk == "")
        {
            // Lần đầu: đặt mật khẩu quản trị ngẫu nhiên, lưu trong du-lieu/ (không đưa lên git).
            var moi = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            await using var c = await MoAsync(KetNoi(""));
            await LenhAsync(c, $"ALTER USER 'root'@'localhost' IDENTIFIED BY '{moi}'");
            await File.WriteAllTextAsync(fileMk, moi);
            mk = moi;
        }
        _quanTri = KetNoi(mk);
    }

    string? TimMysqld()
    {
        var ds = new List<string>();
        if (_opt.ThuMucCaiDat != "") ds.Add(Path.Combine(_opt.ThuMucCaiDat, "bin", "mysqld"));
        ds.AddRange(["/usr/local/mysql/bin/mysqld", "/opt/homebrew/opt/mysql/bin/mysqld", "/opt/homebrew/bin/mysqld", "/usr/local/bin/mysqld", "/usr/sbin/mysqld"]);
        ds.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator).Select(d => Path.Combine(d, "mysqld")));
        if (OperatingSystem.IsWindows())
        {
            // Windows: file là mysqld.exe. Tìm theo ThuMucCaiDat, bộ cài MySQL (C:\Program Files\MySQL\MySQL Server 8.x),
            // Laragon, XAMPP, rồi PATH. Trên Mac/Linux nhánh này không chạy, giữ nguyên cách tìm ở trên.
            if (_opt.ThuMucCaiDat != "") ds.Add(Path.Combine(_opt.ThuMucCaiDat, "bin", "mysqld.exe"));
            foreach (var goc in new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "MySQL"), @"C:\laragon\bin\mysql" })
                if (Directory.Exists(goc))
                    ds.AddRange(Directory.GetDirectories(goc, "mysql*").OrderByDescending(d => d).Select(d => Path.Combine(d, "bin", "mysqld.exe")));
            ds.Add(@"C:\xampp\mysql\bin\mysqld.exe");
            ds.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator).Where(d => d != "").Select(d => Path.Combine(d, "mysqld.exe")));
        }
        return ds.FirstOrDefault(File.Exists);
    }

    static async Task<int> ChayLenhAsync(string lenh, string[] thamSo, int giay)
    {
        var psi = new ProcessStartInfo(lenh) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var t in thamSo) psi.ArgumentList.Add(t);
        using var p = Process.Start(psi)!;
        using var het = new CancellationTokenSource(TimeSpan.FromSeconds(giay));
        await p.WaitForExitAsync(het.Token);
        return p.ExitCode;
    }

    static async Task<bool> ThuKetNoiAsync(string ketNoi)
    {
        try { await using var c = await MoAsync(ketNoi); return true; }
        catch (MySqlException) { return false; }
    }

    public async Task StopAsync(CancellationToken ct)
    {
        if (_mysqld is null || _mysqld.HasExited) return;
        try
        {
            await using var c = await MoAsync(_quanTri);
            await LenhAsync(c, "SHUTDOWN");
            await _mysqld.WaitForExitAsync(ct).WaitAsync(TimeSpan.FromSeconds(20), ct);
        }
        catch (Exception e) when (e is MySqlException or TimeoutException or OperationCanceledException) { _mysqld.Kill(); }
    }

    public void Dispose() => _mysqld?.Dispose();

    // ---------- CSDL mẫu ----------

    [GeneratedRegex("^[a-z0-9_]{1,40}$")]
    private static partial Regex TenHopLe();

    public bool CoCsdl(string ten) => TenHopLe().IsMatch(ten) && File.Exists(Path.Combine(_thuMucCsdl, ten + ".sql"));

    /// <summary>CSDL công khai (học sinh xem được cấu trúc và dữ liệu): tên không có "_an".</summary>
    public static bool CongKhai(string ten) => !ten.Contains("_an");

    /// <summary>Nạp CSDL mẫu thành mau_&lt;ten&gt; (một lần; file đổi thì nạp lại theo mã băm).</summary>
    Task NapMauAsync(string ten)
    {
        var file = Path.Combine(_thuMucCsdl, ten + ".sql");
        var script = File.ReadAllText(file);
        var bam = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(script)))[..16];
        return _mau.GetOrAdd(ten + "|" + bam, _ => new Lazy<Task>(async () =>
        {
            await using var c = await MoAsync(_quanTri);
            var db = "mau_" + ten;
            var cu = await DanhSachAsync(c, $"SELECT TABLE_COMMENT FROM information_schema.TABLES WHERE TABLE_SCHEMA='{db}' AND TABLE_NAME='_phien_ban'");
            if (cu.Count == 1 && cu[0] == bam) return;
            await LenhAsync(c, $"DROP DATABASE IF EXISTS `{db}`; CREATE DATABASE `{db}`; USE `{db}`;");
            await ChayScriptAsync(c, script);
            await LenhAsync(c, $"CREATE TABLE `_phien_ban` (x INT) COMMENT '{bam}'");
            _cauTruc.TryRemove(ten, out object? _);
        })).Value;
    }

    // ---------- Chạy bài ----------

    /// <summary>
    /// Đầu vào của một test SQL: các dòng "@csdl ten", (bài thay đổi dữ liệu) "@kiemtra SELECT ..." đến hết,
    /// hoặc "@ghi" (sân chơi: được sửa dữ liệu trên bản sao tạm, in kết quả của chính câu lệnh).
    /// </summary>
    public sealed record DauVaoSql(string Csdl, string? KiemTra, bool Ghi = false)
    {
        public bool BanSao => KiemTra is not null || Ghi;
    }

    public static DauVaoSql DocDauVao(string dauVao)
    {
        string? csdl = null, kiemTra = null;
        var ghi = false;
        var dong = dauVao.Replace("\r\n", "\n").Split('\n');
        for (int i = 0; i < dong.Length; i++)
        {
            var d = dong[i].Trim();
            if (d.StartsWith("@csdl ")) csdl = d[6..].Trim();
            else if (d == "@ghi") ghi = true;
            else if (d.StartsWith("@kiemtra")) { kiemTra = string.Join('\n', dong[i..]).Trim()[8..].Trim(); break; }
        }
        return new(csdl ?? throw new ArgumentException("Test SQL thiếu dòng @csdl."), string.IsNullOrWhiteSpace(kiemTra) ? null : kiemTra, ghi);
    }

    // Lệnh chọn/tạo CSDL: máy chấm đã chọn sẵn CSDL cho em, nên bỏ qua (học sinh hay chép cả "USE ThuVien;" từ bài trên lớp).
    [GeneratedRegex(@"^\s*(USE\s+`?\w+`?|(CREATE|DROP)\s+(DATABASE|SCHEMA)\b[^;]*)\s*;", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex LenhChonCsdl();

    /// <param name="choPhepAn">Chỉ máy chấm (nộp bài) được chạy trên CSDL ẩn; nút Chạy chỉ dùng CSDL công khai.</param>
    public async Task<IReadOnlyList<KetQuaChay>> ChayAsync(string code, IReadOnlyList<string> dsDauVao, CancellationToken ct, bool choPhepAn = false)
    {
        if (!SanSang) throw new InvalidOperationException(_lyDo);
        code = LenhChonCsdl().Replace(code, "");
        if (string.IsNullOrWhiteSpace(code)) return dsDauVao.Select(_ => new KetQuaChay("", "CE", "Em chưa viết câu lệnh SQL nào.", 0)).ToList();
        var kq = new List<KetQuaChay>();
        foreach (var v in dsDauVao)
        {
            var dv = DocDauVao(v);
            if (!CoCsdl(dv.Csdl) || (!choPhepAn && !CongKhai(dv.Csdl))) throw new ArgumentException($"Không có CSDL '{dv.Csdl}'.");
            await NapMauAsync(dv.Csdl);
            await _hang.WaitAsync(ct);
            try { kq.Add(await ChayMotAsync(code, dv, ct)); }
            finally { _hang.Release(); }
            if (kq[^1].LoaiLoi == "CE") break;   // lỗi cú pháp: mọi test như nhau
        }
        return kq;
    }

    /// <summary>
    /// Mỗi lần chạy dùng một tài khoản MySQL tạm chỉ thấy đúng một CSDL: bài chỉ đọc được SELECT trên mau_&lt;ten&gt;,
    /// bài thay đổi dữ liệu được toàn quyền trên bản sao tạm t_xxx. Học sinh không đọc được CSDL ẩn hay bài của bạn khác.
    /// </summary>
    async Task<KetQuaChay> ChayMotAsync(string code, DauVaoSql dv, CancellationToken ct)
    {
        var ma = Guid.NewGuid().ToString("N")[..16];
        var user = "u_" + ma;
        var mk = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
        var db = dv.BanSao ? "t_" + ma : "mau_" + dv.Csdl;
        await using (var qt = await MoAsync(_quanTri))
        {
            if (dv.BanSao)
            {
                // Bài thay đổi dữ liệu: chép CSDL mẫu ra bản tạm (nạp lại script để giữ nguyên khoá ngoại).
                await LenhAsync(qt, $"CREATE DATABASE `{db}`; USE `{db}`;");
                await ChayScriptAsync(qt, await File.ReadAllTextAsync(Path.Combine(_thuMucCsdl, dv.Csdl + ".sql"), ct));
            }
            var quyen = dv.BanSao ? "ALL" : "SELECT, SHOW VIEW";
            await LenhAsync(qt, $"CREATE USER '{user}'@'%' IDENTIFIED BY '{mk}' WITH MAX_USER_CONNECTIONS 2; " +
                $"GRANT {quyen} ON `{db.Replace("_", "\\_")}`.* TO '{user}'@'%';");
        }
        var sw = Stopwatch.StartNew();
        try
        {
            var b = new MySqlConnectionStringBuilder(_quanTri)
            {
                UserID = user, Password = mk, Database = db, AllowUserVariables = true, TreatTinyAsBoolean = false,
                ConvertZeroDateTime = true, DefaultCommandTimeout = (uint)(_opt.GiayChayToiDa + 2), Pooling = false,
            };
            await using var c = new MySqlConnection(b.ConnectionString);
            await c.OpenAsync(ct);
            await LenhAsync(c, $"SET TIMESTAMP = UNIX_TIMESTAMP('{_opt.HomNay}'); SET SESSION max_execution_time = {_opt.GiayChayToiDa * 1000};" +
                (dv.BanSao ? "" : " SET SESSION TRANSACTION READ ONLY;"));
            var ra = await KetQuaCuoiAsync(c, code, ct);
            if (dv.KiemTra is not null) ra = await KetQuaCuoiAsync(c, dv.KiemTra, ct);
            // SLEEP() bị cắt ở giới hạn thời gian nhưng không báo lỗi: vẫn tính là quá thời gian.
            if (sw.Elapsed.TotalSeconds >= _opt.GiayChayToiDa)
                return new("", "TLE", $"Câu lệnh chạy quá {_opt.GiayChayToiDa} giây.", (int)sw.ElapsedMilliseconds);
            return new(ra ?? "", null, null, (int)sw.ElapsedMilliseconds);
        }
        catch (MySqlException e) when (e.Number == 3024 || e.ErrorCode is MySqlErrorCode.QueryInterrupted or MySqlErrorCode.CommandTimeoutExpired
                                        || e.InnerException is TimeoutException)
        {
            return new("", "TLE", $"Câu lệnh chạy quá {_opt.GiayChayToiDa} giây.", (int)sw.ElapsedMilliseconds);
        }
        catch (MySqlException e)
        {
            return new("", e.Number == 1064 ? "CE" : "RE", GiaiThichLoi(e), (int)sw.ElapsedMilliseconds);
        }
        catch (MyLoiQuaNhieuDong e)
        {
            return new("", "RE", e.Message, (int)sw.ElapsedMilliseconds);
        }
        finally
        {
            try
            {
                await using var qt = await MoAsync(_quanTri);
                await LenhAsync(qt, $"DROP USER IF EXISTS '{user}'@'%'" + (dv.BanSao ? $"; DROP DATABASE IF EXISTS `{db}`" : ""));
            }
            catch (MySqlException e) { log.LogWarning(e, "Không dọn được tài khoản/CSDL tạm {Ma}", ma); }
        }
    }

    sealed class MyLoiQuaNhieuDong(string m) : Exception(m);

    /// <summary>Chạy (nhiều) câu lệnh, trả bảng kết quả CUỐI CÙNG có cột: dòng tiêu đề rồi từng dòng, ngăn bằng TAB.</summary>
    async Task<string?> KetQuaCuoiAsync(MySqlConnection c, string sql, CancellationToken ct)
    {
        await using var cmd = new MySqlCommand(sql, c);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        string? cuoi = null;
        do
        {
            if (r.FieldCount == 0) continue;
            var sb = new StringBuilder();
            sb.AppendJoin('\t', Enumerable.Range(0, r.FieldCount).Select(r.GetName));
            var kieu = Enumerable.Range(0, r.FieldCount).Select(r.GetDataTypeName).ToArray();
            int n = 0;
            while (await r.ReadAsync(ct))
            {
                if (++n > _opt.SoDongToiDa) throw new MyLoiQuaNhieuDong($"Kết quả có hơn {_opt.SoDongToiDa} dòng, em kiểm tra lại điều kiện lọc hoặc phép nối nhé.");
                sb.Append('\n');
                for (int i = 0; i < r.FieldCount; i++)
                {
                    if (i > 0) sb.Append('\t');
                    sb.Append(DinhDang(r.IsDBNull(i) ? null : r.GetValue(i), kieu[i]));
                }
            }
            cuoi = sb.ToString();
        } while (await r.NextResultAsync(ct));
        return cuoi;
    }

    /// <summary>Định dạng một ô giống công cụ soạn bài (tools/chay_sql.py) để đáp án và bài của em so được với nhau.</summary>
    public static string DinhDang(object? v, string kieu) => v switch
    {
        null => "NULL",
        bool x => x ? "1" : "0",
        decimal x => x.ToString(CultureInfo.InvariantCulture),
        DateTime x when kieu.Equals("DATE", StringComparison.OrdinalIgnoreCase) => x.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime x => x.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        DateOnly x => x.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        TimeSpan x => (x < TimeSpan.Zero ? "-" : "") + $"{(int)Math.Abs(x.TotalHours):00}:{Math.Abs(x.Minutes):00}:{Math.Abs(x.Seconds):00}",
        double x => x.ToString("R", CultureInfo.InvariantCulture),
        float x => ((double)x).ToString("R", CultureInfo.InvariantCulture),
        byte[] x => Encoding.UTF8.GetString(x),
        IFormattable x => x.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? "",
    };

    static string GiaiThichLoi(MySqlException e)
    {
        var goc = $"Lỗi {e.Number}: {e.Message}";
        var giai = e.Number switch
        {
            1064 => "Câu lệnh sai cú pháp: em xem lại từ khoá, dấu phẩy, dấu nháy, dấu ngoặc ở gần chỗ MySQL chỉ ra.",
            1054 => "Không có cột này: em kiểm tra lại tên cột (đúng chính tả) và bảng chứa cột đó đã có trong FROM/JOIN chưa.",
            1146 => "Không có bảng này: em kiểm tra lại tên bảng trong phần Cơ sở dữ liệu của đề.",
            1052 => "Tên cột bị mập mờ: cột này có ở nhiều bảng, em ghi rõ tên_bảng.tên_cột (hoặc bí danh.tên_cột).",
            1055 => "Cột trong SELECT không nằm trong GROUP BY và cũng không nằm trong hàm gộp (COUNT, SUM...).",
            1111 => "Dùng hàm gộp (COUNT, SUM, AVG...) sai chỗ: điều kiện trên hàm gộp phải đặt ở HAVING, không phải WHERE.",
            1062 => "Trùng khoá chính hoặc giá trị UNIQUE: giá trị này đã có trong bảng.",
            1452 => "Vi phạm khoá ngoại: giá trị em nhập ở bảng con chưa có ở bảng cha. Nhập bảng cha trước nhé.",
            1451 => "Vi phạm khoá ngoại: dòng này đang được bảng khác tham chiếu nên chưa xoá/sửa được.",
            1048 => "Cột này không được để trống (NOT NULL) nhưng em chưa đưa giá trị.",
            1136 => "Số giá trị trong VALUES không khớp số cột.",
            1222 => "Hai câu SELECT trong UNION phải có cùng số cột.",
            1242 => "Truy vấn con trả về nhiều hơn 1 dòng, nhưng chỗ này chỉ nhận 1 giá trị (thử IN thay cho =).",
            1050 => "Bảng này đã tồn tại.",
            1792 or 1142 or 1044 or 1227 => "Câu lệnh này không được phép ở bài này (bài chỉ cho đọc dữ liệu, hoặc lệnh cần quyền quản trị).",
            _ => null,
        };
        return giai is null ? goc : goc + "\n→ " + giai;
    }

    /// <summary>Tên các CSDL công khai (sân chơi SQL).</summary>
    public IReadOnlyList<string> DanhSachCongKhai() =>
        Directory.Exists(_thuMucCsdl)
            ? Directory.GetFiles(_thuMucCsdl, "*.sql").Select(f => Path.GetFileNameWithoutExtension(f)).Where(t => TenHopLe().IsMatch(t) && CongKhai(t)).Order().ToList()
            : [];

    // ---------- Cấu trúc CSDL công khai (hiện trong đề, gợi ý tên bảng/cột trong trình soạn) ----------

    public async Task<object> CauTrucAsync(string ten, CancellationToken ct)
    {
        if (!SanSang) throw new InvalidOperationException(_lyDo);
        if (!CongKhai(ten) || !CoCsdl(ten)) throw new ArgumentException("Không có CSDL này.");
        await NapMauAsync(ten);
        if (_cauTruc.TryGetValue(ten, out var daCo)) return daCo;
        var db = "mau_" + ten;
        await using var c = await MoAsync(_quanTri);
        var cot = new List<(string Bang, string Cot, string Kieu, bool CoNull, string Khoa)>();
        await using (var cmd = new MySqlCommand($"""
            SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE = 'YES', COLUMN_KEY FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = '{db}' AND TABLE_NAME <> '_phien_ban' ORDER BY TABLE_NAME, ORDINAL_POSITION
            """, c))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) cot.Add((r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3) == 1, r.GetString(4)));
        var ngoai = new Dictionary<(string, string), string>();
        await using (var cmd = new MySqlCommand($"""
            SELECT TABLE_NAME, COLUMN_NAME, REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE
            WHERE TABLE_SCHEMA = '{db}' AND REFERENCED_TABLE_NAME IS NOT NULL
            """, c))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) ngoai[(r.GetString(0), r.GetString(1))] = $"{r.GetString(2)}.{r.GetString(3)}";
        // Thứ tự bảng: theo thứ tự tạo trong file (bảng cha trước) thay vì ABC.
        var script = await File.ReadAllTextAsync(Path.Combine(_thuMucCsdl, ten + ".sql"), ct);
        var thuTu = cot.Select(x => x.Bang).Distinct()
            .OrderBy(t => { var m = Regex.Match(script, $@"CREATE\s+TABLE\s+`?{Regex.Escape(t)}`?\s*\(", RegexOptions.IgnoreCase); return m.Success ? m.Index : int.MaxValue; })
            .ToList();
        var bang = new List<object>();
        foreach (var t in thuTu)
        {
            var dsCot = cot.Where(x => x.Bang == t).ToList();
            var dong = new List<string[]>();
            int soDong;
            await using (var cmd = new MySqlCommand($"SELECT COUNT(*) FROM `{db}`.`{t}`", c)) soDong = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
            await using (var cmd = new MySqlCommand($"SELECT * FROM `{db}`.`{t}` LIMIT 200", c))
            await using (var r = await cmd.ExecuteReaderAsync(ct))
            {
                var kieu = Enumerable.Range(0, r.FieldCount).Select(r.GetDataTypeName).ToArray();
                while (await r.ReadAsync(ct))
                    dong.Add(Enumerable.Range(0, r.FieldCount).Select(i => DinhDang(r.IsDBNull(i) ? null : r.GetValue(i), kieu[i])).ToArray());
            }
            bang.Add(new
            {
                ten = t, soDong,
                cot = dsCot.Select(x => new { ten = x.Cot, kieu = x.Kieu, coNull = x.CoNull, khoaChinh = x.Khoa == "PRI", thamChieu = ngoai.GetValueOrDefault((t, x.Cot)) }),
                dong,
            });
        }
        var kq = new { ten, bang };
        _cauTruc[ten] = kq;
        return kq;
    }

    // ---------- Tiện ích ----------

    static async Task<MySqlConnection> MoAsync(string ketNoi)
    {
        var c = new MySqlConnection(ketNoi);
        await c.OpenAsync();
        return c;
    }

    static async Task LenhAsync(MySqlConnection c, string sql, int giay = 30)
    {
        await using var cmd = new MySqlCommand(sql, c) { CommandTimeout = giay };
        await cmd.ExecuteNonQueryAsync();
    }

    // Chú thích SQL: "-- ...", "# ..." đến hết dòng, và "/* ... */".
    [GeneratedRegex(@"--[^\n]*|#[^\n]*|/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex ChuThichSql();

    /// <summary>Script CSDL mẫu chỉ có chú thích (vd. CSDL "trong") thì bỏ qua: MySQL báo lỗi 1065 "Query was empty".</summary>
    static Task ChayScriptAsync(MySqlConnection c, string script) =>
        ChuThichSql().Replace(script, "").Trim().Trim(';').Trim() == "" ? Task.CompletedTask : LenhAsync(c, script, 120);

    static async Task<List<string>> DanhSachAsync(MySqlConnection c, string sql)
    {
        var ds = new List<string>();
        await using var cmd = new MySqlCommand(sql, c);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) ds.Add(r.GetString(0));
        return ds;
    }
}
