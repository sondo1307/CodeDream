using System.Text.Json;
using System.Text.Json.Nodes;

namespace CodeDream.HocCode.AI;

public sealed class KeyVaModel
{
    /// <summary>Có thể điền nhiều key, cách nhau bằng dấu phẩy.</summary>
    public string ApiKey { get; set; } = "";
    /// <summary>Nấc Rẻ: lỗi cú pháp, gợi ý bậc 1, kiểm tra lộ đáp án.</summary>
    public string ModelRe { get; set; } = "";
    /// <summary>Nấc Vừa: gợi ý bậc 2–3.</summary>
    public string ModelVua { get; set; } = "";
    /// <summary>Nấc Mạnh: gợi ý bậc 4 và lỗi quá thời gian.</summary>
    public string ModelManh { get; set; } = "";
}

/// <summary>Khoá bí mật chung với QLĐT (QLĐT đặt cùng giá trị ở biến môi trường TICH_HOP_HOC_CODE_KEY).</summary>
public sealed class KhoaQldt
{
    public string KhoaTichHop { get; set; } = "";
}

/// <summary>
/// Khoá bí mật chung với web tư vấn tuyển sinh (CodeDream.TuyenSinh đặt cùng giá trị ở ô HocCode:KhoaTichHop).
/// Web tuyển sinh gửi code bài test đầu vào sang đây để chấm. Để trống = tắt.
/// </summary>
public sealed class KhoaTuyenSinh
{
    public string KhoaTichHop { get; set; } = "";

    /// <summary>
    /// Cho chấm bài test khi máy chưa có hộp cách ly Docker (code chạy thẳng trên máy chủ). CHỈ bật khi thử trên máy cá nhân:
    /// bài test là trang công khai, người lạ nộp code được.
    /// </summary>
    public bool ChoChamKhongCachLy { get; set; }
}

/// <summary>
/// File api-keys.json để điền API key và model bằng tay (không commit lên git).
/// Chỉ điền key cho MỘT bên; bên nào có key thì Robo dùng bên đó, với 3 nấc model của bên đó.
/// </summary>
public sealed class ApiKeyFile
{
    public const string TenFile = "api-keys.json";

    public KeyVaModel Gemini { get; set; } = MacDinh("gemini");
    public KeyVaModel Claude { get; set; } = MacDinh("claude");
    public KhoaQldt Qldt { get; set; } = new();
    public KhoaTuyenSinh TuyenSinh { get; set; } = new();

    /// <summary>
    /// Model mặc định theo nấc, chọn cho ít tiền nhất mà không kém chất lượng (bộ kiểm thử 18/11/2026: Gemini Pro, Claude Opus
    /// đắt gấp 2–3 lần nhưng không đạt cao hơn). Gemini: Vừa và Mạnh cùng 3.8 Flash, TLE vẫn được nghĩ nhiều hơn (effort high).
    /// </summary>
    public static KeyVaModel MacDinh(string nhaCungCap) => nhaCungCap.ToLowerInvariant() switch
    {
        "claude" => new() { ModelRe = "claude-haiku-5-5", ModelVua = "claude-haiku-5-5", ModelManh = "claude-sonnet-5-5" },
        _ => new() { ModelRe = "gemini-3.1-flash-lite", ModelVua = "gemini-3.8-flash", ModelManh = "gemini-3.8-flash" },
    };

    // Model mặc định của định dạng 2 model trước đây.
    static readonly HashSet<string> MacDinhCu = ["gemini-3.8-flash", "gemini-3.1-flash-lite", "claude-opus-5-5", "claude-haiku-5-5"];

    public KeyVaModel? Cua(string nhaCungCap) => nhaCungCap.ToLowerInvariant() switch
    {
        "gemini" => Gemini,
        "claude" => Claude,
        _ => null,
    };

    public IReadOnlyList<string> KeyCua(string nhaCungCap) =>
        (Cua(nhaCungCap)?.ApiKey ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Đọc file; chưa có thì tạo file với ô key trống và model mặc định. File định dạng cũ được chuyển sang mới, giữ key.</summary>
    public static ApiKeyFile DocHoacTao(string duongDan)
    {
        if (!File.Exists(duongDan)) return Ghi(duongDan, new ApiKeyFile());

        var node = JsonNode.Parse(File.ReadAllText(duongDan)) as JsonObject ?? [];
        var moi = new ApiKeyFile();
        var canGhiLai = false;
        foreach (var (ten, dich) in new[] { ("Gemini", moi.Gemini), ("Claude", moi.Claude) })
        {
            switch (node[ten])
            {
                case JsonValue v: // dạng đầu tiên: "Gemini": "key"
                    dich.ApiKey = v.GetValue<string>();
                    canGhiLai = true;
                    break;
                case JsonObject o:
                    dich.ApiKey = o["ApiKey"]?.GetValue<string>() ?? "";
                    if (o["ModelRe"] is null && (o["Model"] is not null || o["ModelKiemTra"] is not null))
                    {
                        // dạng 2 model: Model → nấc Vừa, ModelKiemTra → nấc Rẻ (model mặc định cũ thì lấy mặc định mới)
                        if (o["Model"]?.GetValue<string>() is { Length: > 0 } m && !MacDinhCu.Contains(m)) dich.ModelVua = m;
                        if (o["ModelKiemTra"]?.GetValue<string>() is { Length: > 0 } k && !MacDinhCu.Contains(k)) dich.ModelRe = k;
                        canGhiLai = true;
                    }
                    else
                    {
                        dich.ModelRe = o["ModelRe"]?.GetValue<string>() ?? "";
                        dich.ModelVua = o["ModelVua"]?.GetValue<string>() ?? "";
                        dich.ModelManh = o["ModelManh"]?.GetValue<string>() ?? "";
                    }
                    break;
            }
        }
        if (node["Qldt"] is JsonObject q) moi.Qldt.KhoaTichHop = q["KhoaTichHop"]?.GetValue<string>() ?? "";
        else canGhiLai = true; // thêm ô khoá QLĐT để người dùng thấy
        if (node["TuyenSinh"] is JsonObject ts)
        {
            moi.TuyenSinh.KhoaTichHop = ts["KhoaTichHop"]?.GetValue<string>() ?? "";
            moi.TuyenSinh.ChoChamKhongCachLy = ts["ChoChamKhongCachLy"]?.GetValue<bool>() ?? false;
        }
        else canGhiLai = true;
        return canGhiLai ? Ghi(duongDan, moi) : moi;
    }

    static ApiKeyFile Ghi(string duongDan, ApiKeyFile f)
    {
        File.WriteAllText(duongDan, JsonSerializer.Serialize(f, Json) + "\n");
        return f;
    }
}
