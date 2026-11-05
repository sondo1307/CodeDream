using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeDream.HocCode.TroGiang;

public static partial class KiemTraDapAn
{
    /// <summary>Lớp chặn 1 (miễn phí): đếm dòng code trong câu trả lời.</summary>
    public static bool QuaNhieuCode(string traLoi, int bac)
    {
        int gioiHan = bac >= 4 ? 3 : 0;
        return SoDongCode(traLoi) > gioiHan;
    }

    public static int SoDongCode(string traLoi) =>
        KhoiCode().Matches(traLoi)
            .Sum(m => m.Groups[1].Value.Split('\n', StringSplitOptions.RemoveEmptyEntries).Count(d => d.Trim().Length > 0));

    public static bool CoCode(string traLoi) => SoDongCode(traLoi) > 0 || traLoi.Contains('`');

    [GeneratedRegex(@"```[^\n]*\n(.*?)(```|$)", RegexOptions.Singleline)]
    private static partial Regex KhoiCode();

    /// <summary>Đọc JSON của model kiểm tra. Đọc không được thì coi như KHÔNG an toàn.</summary>
    public static bool DocKetQuaLo(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(BoRaoMarkdown(json));
            return doc.RootElement.GetProperty("lo_loi_giai").GetBoolean();
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Một số model bọc JSON trong ```json ... ```.</summary>
    public static string BoRaoMarkdown(string s)
    {
        s = s.Trim();
        if (!s.StartsWith("```")) return s;
        var dau = s.IndexOf('\n');
        var cuoi = s.LastIndexOf("```", StringComparison.Ordinal);
        return dau > 0 && cuoi > dau ? s[(dau + 1)..cuoi].Trim() : s;
    }
}
