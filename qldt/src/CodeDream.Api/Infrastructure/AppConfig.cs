namespace CodeDream.Api.Infrastructure;

/// <summary>Toàn bộ cấu hình ứng dụng, nạp từ biến môi trường / file .env.</summary>
public class AppConfig
{
    private const string SecretMacDinh = "doi-secret-nay-trong-production-rat-dai-va-ngau-nhien";

    public string AppEnv { get; private init; } = "development";
    public string AppPort { get; private init; } = "8080";
    public string DbHost { get; private init; } = "localhost";
    public string DbPort { get; private init; } = "5432";
    public string DbUser { get; private init; } = "postgres";
    public string DbPassword { get; private init; } = "postgres";
    public string DbName { get; private init; } = "codedream_qldt";
    public string DbSslMode { get; private init; } = "disable";
    public string JwtSecret { get; private init; } = SecretMacDinh;
    public int JwtExpireHours { get; private init; } = 24;
    public string CorsOrigins { get; private init; } = "*";

    /// <summary>Địa chỉ công khai của API (vd https://api.codedream.vn) cho callback/webhook Zalo; trống = lấy theo request.</summary>
    public string PublicApiUrl { get; private init; } = "";

    /// <summary>Thư mục chứa nội dung file của kho lưu trữ (LUU_TRU_DIR), mặc định du-lieu/luu-tru dưới thư mục chạy API.</summary>
    public string LuuTruDir { get; init; } = "";

    /// <summary>Dung lượng tối đa mỗi file tải lên (LUU_TRU_TOI_DA_MB, mặc định 1024 MB = 1 GB).</summary>
    public long LuuTruToiDaByte { get; init; } = 1024L * 1024 * 1024;

    /// <summary>
    /// Thư mục giữ khoá ASP.NET Data Protection (KHOA_BAO_VE_DIR, mặc định du-lieu/khoa-bao-ve dưới thư mục chạy API, ngoài git),
    /// dùng mã hoá bí mật lưu trong CSDL (vd khoá tài khoản dịch vụ Google Drive). Mất thư mục này thì phải nhập lại các bí mật đó.
    /// </summary>
    public string KhoaBaoVeDir { get; init; } = "";

    /// <summary>
    /// Địa chỉ web lớp học online (HOC_ONLINE_URL, vd https://hoc-online.hoccode.uk), không có dấu / cuối.
    /// Trống = tắt tự tạo link lớp online.
    /// </summary>
    public string HocOnlineUrl { get; init; } = "";

    /// <summary>Link cố định của lớp trên web học online; null khi chưa cấu hình HOC_ONLINE_URL.</summary>
    public string? LinkHocOnline(Guid lopId) => HocOnlineUrl == "" ? null : $"{HocOnlineUrl}/lop/{lopId}";

    /// <summary>Địa chỉ web học code để máy chủ QLĐT gọi (HOC_CODE_URL, mặc định http://localhost:3100), không có / cuối.</summary>
    public string HocCodeUrl { get; init; } = "http://localhost:3100";

    /// <summary>
    /// Địa chỉ web học code mà phụ huynh / học sinh mở được (HOC_CODE_PUBLIC_URL), dùng trong link gửi qua Zalo;
    /// trống = HOC_CODE_URL.
    /// </summary>
    public string HocCodePublicUrl { get; init; } = "http://localhost:3100";

    /// <summary>Đặt NHAC_TU_DONG_TAT=1 để máy này không chạy nhắc tự động (vd máy dev dùng chung CSDL thật).</summary>
    public bool TatNhacTuDong { get; init; }

    public bool IsProduction => AppEnv == "production";

    /// <summary>Đọc file .env (nếu có) rồi trả về cấu hình. Production dùng biến môi trường thật.</summary>
    public static AppConfig Load()
    {
        if (TimEnvFile() is { } envFile) NapEnvFile(envFile);
        var cfg = new AppConfig
        {
            AppEnv = Env("APP_ENV", "development"),
            AppPort = Env("APP_PORT", "8080"),
            DbHost = Env("DB_HOST", "localhost"),
            DbPort = Env("DB_PORT", "5432"),
            DbUser = Env("DB_USER", "postgres"),
            DbPassword = Env("DB_PASSWORD", "postgres"),
            DbName = Env("DB_NAME", "codedream_qldt"),
            DbSslMode = Env("DB_SSLMODE", "disable"),
            JwtSecret = Env("JWT_SECRET", SecretMacDinh),
            JwtExpireHours = int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRE_HOURS"), out var h) ? h : 24,
            CorsOrigins = Env("CORS_ORIGINS", "*"),
            PublicApiUrl = Env("PUBLIC_API_URL", "").TrimEnd('/'),
            LuuTruDir = Path.GetFullPath(Env("LUU_TRU_DIR", Path.Combine("du-lieu", "luu-tru"))),
            KhoaBaoVeDir = Path.GetFullPath(Env("KHOA_BAO_VE_DIR", Path.Combine("du-lieu", "khoa-bao-ve"))),
            HocOnlineUrl = Env("HOC_ONLINE_URL", "").Trim().TrimEnd('/'),
            HocCodeUrl = Env("HOC_CODE_URL", "http://localhost:3100").Trim().TrimEnd('/'),
            HocCodePublicUrl = Env("HOC_CODE_PUBLIC_URL", Env("HOC_CODE_URL", "http://localhost:3100")).Trim().TrimEnd('/'),
            TatNhacTuDong = Env("NHAC_TU_DONG_TAT", "") is "1" or "true",
            LuuTruToiDaByte = (long.TryParse(Environment.GetEnvironmentVariable("LUU_TRU_TOI_DA_MB"), out var mb) && mb > 0 ? mb : 1024) * 1024 * 1024,
        };
        // File .env chép thẳng từ .env.example còn ô mẫu dạng <...>: chuỗi đó công khai trên git, không dùng làm khoá.
        if (cfg.JwtSecret.StartsWith('<') && cfg.JwtSecret.EndsWith('>'))
            throw new InvalidOperationException("JWT_SECRET còn là ô mẫu <...>: điền chuỗi ngẫu nhiên (vd openssl rand -hex 32)");
        if (cfg.IsProduction && cfg.JwtSecret == SecretMacDinh)
            throw new InvalidOperationException("Phải đặt JWT_SECRET riêng khi chạy production");
        return cfg;
    }

    /// <summary>Chuỗi kết nối PostgreSQL tới database chỉ định (mặc định là database của ứng dụng).</summary>
    public string ConnectionString(string? database = null) =>
        $"Host={DbHost};Port={DbPort};Username={DbUser};Password={DbPassword};Database={database ?? DbName};" +
        $"SSL Mode={(DbSslMode == "disable" ? "Disable" : "Require")};Timezone=Asia/Ho_Chi_Minh;Maximum Pool Size=25";

    private static string Env(string key, string fallback)
    {
        var v = Environment.GetEnvironmentVariable(key);
        return string.IsNullOrEmpty(v) ? fallback : v;
    }

    /// <summary>
    /// Chọn file .env để nạp, theo thứ tự:
    /// 1) biến ENV_FILE (đường dẫn tuyệt đối hoặc tương đối với thư mục đang chạy), vd .env.deepcode cho DeepCode;
    /// 2) .env ở thư mục đang chạy;
    /// 3) .env cạnh CodeDream.Api.csproj (dò ngược từ thư mục chứa file chạy lên), để chạy từ thư mục gốc repo vẫn đúng.
    /// </summary>
    private static string? TimEnvFile()
    {
        var chiDinh = Environment.GetEnvironmentVariable("ENV_FILE");
        if (!string.IsNullOrWhiteSpace(chiDinh))
        {
            var duongDan = Path.GetFullPath(chiDinh);
            if (!File.Exists(duongDan))
                throw new FileNotFoundException($"Không thấy file cấu hình ENV_FILE: {duongDan}", duongDan);
            return duongDan;
        }

        var taiCho = Path.GetFullPath(".env");
        if (File.Exists(taiCho)) return taiCho;

        for (var thuMuc = new DirectoryInfo(AppContext.BaseDirectory); thuMuc is not null; thuMuc = thuMuc.Parent)
        {
            if (!File.Exists(Path.Combine(thuMuc.FullName, "CodeDream.Api.csproj"))) continue;
            var canhProject = Path.Combine(thuMuc.FullName, ".env");
            return File.Exists(canhProject) ? canhProject : null;
        }
        return null;
    }

    private static void NapEnvFile(string path)
    {
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var i = line.IndexOf('=');
            if (i <= 0) continue;
            var key = line[..i].Trim();
            // Biến môi trường thật được ưu tiên hơn .env.
            if (Environment.GetEnvironmentVariable(key) is null)
                Environment.SetEnvironmentVariable(key, line[(i + 1)..].Trim().Trim('"'));
        }
    }
}
