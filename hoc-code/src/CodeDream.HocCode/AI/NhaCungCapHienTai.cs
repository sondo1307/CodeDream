using System.Text.Json;
using CodeDream.HocCode.TroGiang;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Nhà cung cấp Robo đang dùng (Gemini hoặc Claude), đổi được ngay trên web (dropdown ở thanh trên cùng) không cần khởi động lại.
/// Mỗi bên có sẵn bộ cấu hình riêng với 3 nấc model của bên đó. Lựa chọn lưu ở du-lieu/nha-cung-cap.json; chưa chọn bao giờ thì là Gemini.
/// </summary>
public sealed class NhaCungCapHienTai
{
    static readonly string[] HoTro = ["gemini", "claude"];

    readonly Dictionary<string, TroGiangOptions> _theoBen = new(StringComparer.OrdinalIgnoreCase);
    readonly string? _duongDan;
    readonly object _khoa = new();
    readonly ILogger? _log;
    volatile TroGiangOptions _dangDung;

    /// <param name="goc">Cấu hình đã qua <see cref="ChonNhaCungCap"/> (model đã điền cho nhà cung cấp lúc khởi động).</param>
    public NhaCungCapHienTai(TroGiangOptions goc, ApiKeyFile fileKey, string? duongDan, ILogger? log = null, Func<string, bool>? coKey = null)
    {
        _duongDan = duongDan;
        _log = log;
        _theoBen[goc.NhaCungCap] = goc;
        foreach (var ten in HoTro)
            if (!_theoBen.ContainsKey(ten)) _theoBen[ten] = ChoBen(goc, ten, fileKey);
        DanhSach = [.. _theoBen.Keys];

        // Chưa chọn bao giờ: bên lúc khởi động ("tu-dong" = Gemini nếu Gemini có key).
        // Bên đã chọn nay hết key (hoặc không còn trong cấu hình) thì cũng quay về bên lúc khởi động, tránh trả lời giả.
        _dangDung = goc;
        if (DocFile() is { } daLuu && _theoBen.TryGetValue(daLuu, out var o))
        {
            if (coKey is null || coKey(o.NhaCungCap) || !coKey(goc.NhaCungCap)) _dangDung = o;
            else log?.LogWarning("Lựa chọn đã lưu là {DaLuu} nhưng bên này chưa có API key: Robo dùng {Ten}.", o.NhaCungCap, goc.NhaCungCap);
        }
    }

    /// <summary>Các bên chọn được trên dropdown (Gemini, Claude, và bên trong appsettings nếu khác).</summary>
    public IReadOnlyList<string> DanhSach { get; }

    /// <summary>Cấu hình Robo dùng cho câu hỏi tiếp theo.</summary>
    public TroGiangOptions CauHinh => _dangDung;
    public string Ten => _dangDung.NhaCungCap;

    /// <summary>Đổi nhà cung cấp. Sai tên thì trả false.</summary>
    public bool Doi(string ten)
    {
        if (!_theoBen.TryGetValue(ten, out var moi)) return false;
        lock (_khoa)
        {
            _dangDung = moi;
            GhiFile(moi.NhaCungCap);
        }
        _log?.LogInformation("Đổi nhà cung cấp Robo sang {Ten}: rẻ {Re}, vừa {Vua}, mạnh {Manh}.", moi.NhaCungCap, moi.ModelRe, moi.ModelVua, moi.ModelManh);
        return true;
    }

    /// <summary>
    /// Bản cấu hình cho bên <paramref name="ten"/>: model lấy từ api-keys.json → mặc định của bên đó.
    /// Ô model ghi kèm nhà cung cấp ("claude:claude-haiku-5-5") giữ nguyên vì đã chỉ rõ bên; ô không ghi kèm là của bên lúc khởi động nên bỏ.
    /// </summary>
    public static TroGiangOptions ChoBen(TroGiangOptions goc, string ten, ApiKeyFile fileKey)
    {
        var o = goc.Sao();
        o.NhaCungCap = ten;
        var tuFile = fileKey.Cua(ten);
        var macDinh = ApiKeyFile.MacDinh(ten);
        static string Lay(params string?[] ds) => ds.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))?.Trim() ?? "";
        string Giu(string giaTri) => goc.CoTienTo(giaTri) ? giaTri : "";
        o.ModelRe = Lay(Giu(goc.ModelRe), tuFile?.ModelRe, macDinh.ModelRe);
        o.ModelVua = Lay(Giu(goc.ModelVua), tuFile?.ModelVua, macDinh.ModelVua);
        o.ModelManh = Lay(Giu(goc.ModelManh), tuFile?.ModelManh, macDinh.ModelManh);
        o.ModelKiemTra = Giu(goc.ModelKiemTra);
        return o;
    }

    sealed record FileLuu(string NhaCungCap);

    string? DocFile()
    {
        if (_duongDan is null || !File.Exists(_duongDan)) return null;
        try { return JsonSerializer.Deserialize<FileLuu>(File.ReadAllText(_duongDan))?.NhaCungCap; }
        catch (Exception e) when (e is JsonException or IOException)
        {
            _log?.LogWarning(e, "Không đọc được {File}, dùng nhà cung cấp lúc khởi động.", _duongDan);
            return null;
        }
    }

    void GhiFile(string ten)
    {
        if (_duongDan is null) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_duongDan)!);
            var tam = _duongDan + ".tmp";
            File.WriteAllText(tam, JsonSerializer.Serialize(new FileLuu(ten)));
            File.Move(tam, _duongDan, overwrite: true);
        }
        catch (IOException e) { _log?.LogWarning(e, "Không lưu được lựa chọn nhà cung cấp vào {File}.", _duongDan); }
    }
}
