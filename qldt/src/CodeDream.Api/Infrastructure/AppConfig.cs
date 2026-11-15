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
    public string LuuTruDir { get; private init; } = "";

    /// <summary>Dung lượng tối đa mỗi file tải lên (LUU_TRU_TOI_DA_MB, mặc định 1024 MB = 1 GB).</summary>
    public long LuuTruToiDaByte { get; private init; } = 1024L * 1024 * 1024;

    public bool IsProduction => AppEnv == "production";

    /// <summary>Đọc file .env (nếu có) rồi trả về cấu hình. Production dùng biến môi trường thật.</summary>
    public static AppConfig Load()
    {
        NapEnvFile(".env");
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
            LuuTruToiDaByte = (long.TryParse(Environment.GetEnvironmentVariable("LUU_TRU_TOI_DA_MB"), out var mb) && mb > 0 ? mb : 1024) * 1024 * 1024,
        };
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

    private static void NapEnvFile(string path)
    {
        if (!File.Exists(path)) return;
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
