using System.Text.Json;

namespace CodeDream.HocOnline.NhanDien;

/// <summary>
/// (v6, mục 43.1) Danh sách từ khoá học sinh được phép gửi trong <c>tuKhoa</c>: mọi từ của <c>tuKhoa</c> + <c>giaoDien</c> trong
/// <c>wwwroot/nhan-dien/cau-hinh.json</c> (bản chuẩn duy nhất, trình duyệt cũng đọc). Từ lạ → 400: chữ OCR thô không bao giờ tới máy chủ.
/// Thiếu / hỏng file → log cảnh báo và coi mọi <c>tuKhoa</c> là rỗng (<see cref="DaNap"/> false: bỏ từ, không trả 400).
/// </summary>
public sealed class TuKhoaAi(IReadOnlySet<string> tu, bool daNap = true)
{
    public static readonly TuKhoaAi ChuaNap = new(new HashSet<string>(), false);

    public IReadOnlySet<string> Tu { get; } = tu;
    public bool DaNap { get; } = daNap;
    public bool CoTu(string tu) => Tu.Contains(tu);

    /// <summary>Đọc từ JSON cau-hinh.json (đối tượng <c>tuKhoa</c>, <c>giaoDien</c>: nhãn → mảng từ).</summary>
    public static TuKhoaAi TuJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var ds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var muc in new[] { "tuKhoa", "giaoDien" })
            if (doc.RootElement.TryGetProperty(muc, out var o) && o.ValueKind == JsonValueKind.Object)
                foreach (var nhan in o.EnumerateObject())
                    if (nhan.Value.ValueKind == JsonValueKind.Array)
                        foreach (var t in nhan.Value.EnumerateArray())
                            if (t.ValueKind == JsonValueKind.String && t.GetString() is { Length: > 0 } s) ds.Add(s);
        return new TuKhoaAi(ds);
    }

    public static TuKhoaAi Doc(string duongDan, ILogger? log = null)
    {
        try
        {
            var kq = TuJson(File.ReadAllText(duongDan));
            log?.LogInformation("Giám sát AI: {So} từ khoá được phép (từ {File})", kq.Tu.Count, duongDan);
            return kq;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            log?.LogWarning("Không đọc được {File} ({Loi}): bỏ mọi từ khoá AI học sinh gửi", duongDan, e.Message);
            return ChuaNap;
        }
    }
}
