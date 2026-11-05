namespace CodeDream.HocCode.AI;

public interface IProviderRegistry
{
    /// <summary>Nhà cung cấp theo tên; chưa có API key thì trả model chế độ thử.</summary>
    IModelProvider Lay(string ten);
}

/// <summary>
/// Đọc "AI:NhaCungCap" trong cấu hình. API key lấy từ ApiKeys trong cấu hình
/// hoặc biến môi trường &lt;TEN&gt;_API_KEYS (nhiều key cách nhau bằng dấu phẩy),
/// ví dụ GEMINI_API_KEYS=key1,key2.
/// </summary>
public sealed class ProviderRegistry : IProviderRegistry
{
    readonly Dictionary<string, IModelProvider> _providers = new(StringComparer.OrdinalIgnoreCase);
    readonly ILogger<ProviderRegistry> _log;

    public ProviderRegistry(IConfiguration config, IHttpClientFactory httpFactory, ILogger<ProviderRegistry> log)
    {
        _log = log;
        var dsCauHinh = config.GetSection("AI:NhaCungCap").Get<Dictionary<string, NhaCungCapOptions>>() ?? [];
        foreach (var (ten, opt) in dsCauHinh)
        {
            var keys = opt.ApiKeys.Concat(KeyTuMoiTruong(ten)).Where(k => !string.IsNullOrWhiteSpace(k)).Distinct().ToList();
            if (opt.Loai != "mock" && keys.Count == 0)
            {
                _log.LogWarning("Nhà cung cấp {Ten} chưa có API key: dùng model chế độ thử.", ten);
                _providers[ten] = new MockProvider(ten);
                continue;
            }

            var pool = new KeyPool(keys);
            var http = httpFactory.CreateClient("ai");
            _providers[ten] = opt.Loai switch
            {
                "gemini" => new GeminiProvider(ten, http, opt, pool),
                "anthropic" => new ClaudeProvider(ten, opt, pool),
                "openai" => new OpenAiCompatProvider(ten, http, opt, pool),
                "mock" => new MockProvider(ten),
                _ => throw new InvalidOperationException($"Loại nhà cung cấp không hỗ trợ: {opt.Loai}"),
            };
            _log.LogInformation("Nhà cung cấp {Ten} ({Loai}) với {SoKey} API key.", ten, opt.Loai, keys.Count);
        }
    }

    static IEnumerable<string> KeyTuMoiTruong(string ten) =>
        (Environment.GetEnvironmentVariable($"{ten.ToUpperInvariant()}_API_KEYS") ?? "")
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    public IModelProvider Lay(string ten) =>
        _providers.TryGetValue(ten, out var p) ? p : throw new InvalidOperationException($"Chưa cấu hình nhà cung cấp '{ten}' trong AI:NhaCungCap.");
}
