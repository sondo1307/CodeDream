using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.HocCode.Models;

namespace CodeDream.HocCode.Services;

public sealed partial class GoiYSoanSanStore(IReadOnlyList<GoiYSoanSan> chung)
{
    public static GoiYSoanSanStore TuFile(string duongDan) =>
        new(File.Exists(duongDan)
            ? JsonSerializer.Deserialize<List<GoiYSoanSan>>(File.ReadAllText(duongDan), JsonSerializerOptions.Web) ?? []
            : []);

    /// <summary>
    /// Gợi ý khớp nhiều điều kiện nhất thắng (vd. gợi ý chung cho đúng thông báo lỗi CE thắng gợi ý WA/TLE chung của bài);
    /// bằng nhau thì gợi ý của bài trước, rồi tới gợi ý chung cho mọi bài.
    /// </summary>
    public GoiYSoanSan? Tim(BaiHoc bai, string ngonNgu, string ketQuaCham, string? thongBaoLoi, int bac)
    {
        var loai = ketQuaCham.Split(' ', 2)[0].ToUpperInvariant();
        var dauVao = DauVao().Match(ketQuaCham) is { Success: true } a ? a.Groups[1].Value.Trim() : null;
        var nhan = Nhan().Match(ketQuaCham) is { Success: true } b ? b.Groups[1].Value : null;

        bool Khop(GoiYSoanSan g) =>
            g.Bac == bac
            && string.Equals(g.Loai, loai, StringComparison.OrdinalIgnoreCase)
            && (g.NgonNgu is null || g.NgonNgu.Contains(ngonNgu, StringComparer.OrdinalIgnoreCase))
            && (g.DauVao is null || g.DauVao == dauVao)
            && (g.Nhan is null || g.Nhan == nhan)
            && (g.Chua is null || (thongBaoLoi ?? "").Contains(g.Chua, StringComparison.OrdinalIgnoreCase));

        static int SoDieuKien(GoiYSoanSan g) =>
            (g.DauVao is null ? 0 : 1) + (g.Nhan is null ? 0 : 1) + (g.Chua is null ? 0 : 1) + (g.NgonNgu is null ? 0 : 1);
        return (bai.GoiYSoanSan ?? []).Concat(chung).Where(Khop)
            .Select((g, i) => (g, i)).OrderByDescending(x => SoDieuKien(x.g)).ThenBy(x => x.i)
            .Select(x => x.g).FirstOrDefault();
    }

    // Định dạng do trang làm bài tạo: WA test 1: đầu vào 5, mong đợi "15", nhận "10"
    [GeneratedRegex(@"đầu vào (.*?)(?:, mong đợi|$)")]
    private static partial Regex DauVao();

    [GeneratedRegex(@"nhận ""(.*)""$", RegexOptions.Singleline)]
    private static partial Regex Nhan();
}
