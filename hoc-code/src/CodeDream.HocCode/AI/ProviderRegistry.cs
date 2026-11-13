namespace CodeDream.HocCode.AI;

public interface IProviderRegistry
{
    /// <summary>Nhà cung cấp theo tên; chưa có API key thì trả model chế độ thử.</summary>
    IModelProvider Lay(string ten);
    /// <summary>Nhà cung cấp này đã có ít nhất một API key chưa.</summary>
    bool CoKey(string ten);
}

/// <summary>
/// Đọc "AI:NhaCungCap" trong cấu hình. API key gộp từ ba nơi:
/// file api-keys.json, ApiKeys trong appsettings, và biến môi trường &lt;TEN&gt;_API_KEYS
/// (nhiều key cách nhau bằng dấu phẩy).
/// </summary>
public sealed class ProviderRegistry : IProviderRegistry
{
    readonly Dictionary<string, IModelProvider> _providers = new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<string> _coKey = new(StringComparer.OrdinalIgnoreCase);

    public ProviderRegistry(IConfiguration config, IHttpClientFactory httpFactory, ApiKeyFile fileKey, ILogger<ProviderRegistry> log)
    {
        var dsCauHinh = config.GetSection("AI:NhaCungCap").Get<Dictionary<string, NhaCungCapOptions>>() ?? [];
        foreach (var (ten, opt) in dsCauHinh)
        {
            var keys = fileKey.KeyCua(ten).Concat(opt.ApiKeys).Concat(KeyTuMoiTruong(ten))
                .Where(k => !string.IsNullOrWhiteSpace(k)).Distinct().ToList();
            if (opt.Loai == "mock" || keys.Count == 0)
            {
                _providers[ten] = new MockProvider(ten);
                continue;
            }

            _coKey.Add(ten);
            var pool = new KeyPool(keys);
            var http = httpFactory.CreateClient("ai");
            _providers[ten] = opt.Loai switch
            {
                "gemini" => new GeminiProvider(ten, http, opt, pool),
                "anthropic" => new ClaudeProvider(ten, opt, pool),
                "openai" => new OpenAiCompatProvider(ten, http, opt, pool),
                _ => throw new InvalidOperationException($"Loại nhà cung cấp không hỗ trợ: {opt.Loai}"),
            };
            log.LogInformation("Nhà cung cấp {Ten} ({Loai}) với {SoKey} API key.", ten, opt.Loai, keys.Count);
        }
    }

    static IEnumerable<string> KeyTuMoiTruong(string ten) =>
        (Environment.GetEnvironmentVariable($"{ten.ToUpperInvariant()}_API_KEYS") ?? "")
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    public IModelProvider Lay(string ten) =>
        _providers.TryGetValue(ten, out var p) ? p : throw new InvalidOperationException($"Chưa cấu hình nhà cung cấp '{ten}' trong AI:NhaCungCap.");

    public bool CoKey(string ten) => _coKey.Contains(ten);
}
