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
        if (coKey.Count > 1 && opt.NhaCungCap == TuDong)
            log.LogInformation("api-keys.json có key cho cả {DanhSach}; nhà cung cấp mặc định là {Ten}. " +
                "Muốn ghép thì ghi model kèm tên bên kia trong TroGiang, ví dụ \"ModelKiemTra\": \"claude:claude-haiku-5-5\".",
                string.Join(", ", coKey), coKey[0]);

        if (opt.NhaCungCap == TuDong) opt.NhaCungCap = Chon(registry.CoKey);
        var tuFile = fileKey.Cua(opt.NhaCungCap);
        var macDinh = ApiKeyFile.MacDinh(opt.NhaCungCap);
        static string Lay(params string?[] ds) => ds.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))?.Trim() ?? "";
        opt.ModelRe = Lay(opt.ModelRe, tuFile?.ModelRe, macDinh.ModelRe);
        opt.ModelVua = Lay(opt.ModelVua, tuFile?.ModelVua, macDinh.ModelVua);
        opt.ModelManh = Lay(opt.ModelManh, tuFile?.ModelManh, macDinh.ModelManh);

        log.LogInformation(registry.CoKey(opt.NhaCungCap)
            ? "Robo dùng {Ten}: rẻ {Re}, vừa {Vua}, mạnh {Manh}, kiểm tra {KiemTra}."
            : "Chưa có API key trong api-keys.json: Robo chạy chế độ thử ({Ten}: rẻ {Re}, vừa {Vua}, mạnh {Manh}, kiểm tra {KiemTra}).",
            opt.NhaCungCap, opt.ModelRe, opt.ModelVua, opt.ModelManh, string.IsNullOrWhiteSpace(opt.ModelKiemTra) ? "= nấc rẻ" : opt.ModelKiemTra);

        // Ô model ghi kèm nhà cung cấp chưa có key thì sẽ chạy chế độ thử (trả lời giả): báo ngay khi khởi động.
        foreach (var (o, chon) in new[] { ("ModelRe", opt.Chon(NacModel.Re)), ("ModelVua", opt.Chon(NacModel.Vua)),
                     ("ModelManh", opt.Chon(NacModel.Manh)), ("ModelKiemTra", opt.ChonKiemTra()) })
            if (!string.Equals(chon.NhaCungCap, opt.NhaCungCap, StringComparison.OrdinalIgnoreCase) && !registry.CoKey(chon.NhaCungCap))
                log.LogWarning("TroGiang:{O} dùng nhà cung cấp \"{Ten}\" nhưng bên này chưa có API key (hoặc sai tên, xem AI:NhaCungCap): lượt đó sẽ không gọi model thật.", o, chon.NhaCungCap);
    }
}
