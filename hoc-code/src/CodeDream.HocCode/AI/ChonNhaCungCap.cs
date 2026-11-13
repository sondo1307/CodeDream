using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Khi NhaCungCap = "tu-dong": dùng bên đã điền API key trong api-keys.json. Model của từng nấc lấy theo thứ tự:
/// appsettings (ModelRe/ModelVua/ModelManh) → api-keys.json → mặc định. Chưa có key nào thì dùng Gemini ở chế độ thử.
/// </summary>
public sealed class ChonNhaCungCap(IProviderRegistry registry, ApiKeyFile fileKey, ILogger<ChonNhaCungCap> log)
    : IPostConfigureOptions<TroGiangOptions>
{
    public const string TuDong = "tu-dong";
    static readonly string[] HoTro = ["gemini", "claude"];

    /// <summary>Bên đầu tiên đã có key; không có thì "gemini" (chế độ thử).</summary>
    public static string Chon(Func<string, bool> coKey) => HoTro.FirstOrDefault(coKey) ?? "gemini";

    public void PostConfigure(string? name, TroGiangOptions opt)
    {
        var coKey = HoTro.Where(registry.CoKey).ToList();
        if (coKey.Count > 1)
            log.LogWarning("api-keys.json có key cho cả {DanhSach}; đang dùng {Ten}. Chỉ nên điền một bên.", string.Join(", ", coKey), coKey[0]);

        if (opt.NhaCungCap == TuDong) opt.NhaCungCap = Chon(registry.CoKey);
        var tuFile = fileKey.Cua(opt.NhaCungCap);
        var macDinh = ApiKeyFile.MacDinh(opt.NhaCungCap);
        static string Lay(params string?[] ds) => ds.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))?.Trim() ?? "";
        opt.ModelRe = Lay(opt.ModelRe, tuFile?.ModelRe, macDinh.ModelRe);
        opt.ModelVua = Lay(opt.ModelVua, tuFile?.ModelVua, macDinh.ModelVua);
        opt.ModelManh = Lay(opt.ModelManh, tuFile?.ModelManh, macDinh.ModelManh);

        log.LogInformation(registry.CoKey(opt.NhaCungCap)
            ? "Robo dùng {Ten}: rẻ {Re}, vừa {Vua}, mạnh {Manh}."
            : "Chưa có API key trong api-keys.json: Robo chạy chế độ thử ({Ten}: rẻ {Re}, vừa {Vua}, mạnh {Manh}).",
            opt.NhaCungCap, opt.ModelRe, opt.ModelVua, opt.ModelManh);
    }
}
