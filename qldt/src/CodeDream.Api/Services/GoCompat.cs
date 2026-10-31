using System.Globalization;
using System.Text.RegularExpressions;
using CodeDream.Api.Infrastructure;

namespace CodeDream.Api.Services;

/// <summary>Các tiện ích giữ đúng hành vi Go: float64, parse thời gian, thông báo lỗi Postgres.</summary>
public static partial class GoCompat
{
    /// <summary>numeric → float64 theo cách Go quét chuỗi số (làm tròn gần nhất).</summary>
    public static double F(decimal? v) => v is { } d ? double.Parse(d.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) : 0;

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})$")]
    private static partial Regex Rfc3339Regex();

    /// <summary>time.Parse(time.RFC3339, s).</summary>
    public static bool TryRfc3339(string s, out DateTimeOffset t)
    {
        t = default;
        return Rfc3339Regex().IsMatch(s) && DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out t);
    }

    /// <summary>khoangNgay: tu/den (RFC3339 hoặc YYYY-MM-DD theo UTC); mặc định 30 ngày gần nhất.</summary>
    public static (DateTimeOffset Tu, DateTimeOffset Den) KhoangNgay(string tuStr, string denStr)
    {
        var den = Vn.Now;
        var tu = den.AddDays(-30);
        if (ParseNgay(tuStr, out var a)) tu = a;
        if (ParseNgay(denStr, out var b)) den = b;
        return (tu, den);
    }

    private static bool ParseNgay(string s, out DateTimeOffset t) =>
        TryRfc3339(s, out t) || DateTimeOffset.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out t);

    /// <summary>khoangThang: [đầu tháng, đầu tháng sau) cho YYYY-MM (mặc định tháng này).</summary>
    public static (DateTimeOffset Tu, DateTimeOffset Den) KhoangThang(string? s)
    {
        var now = Vn.Now;
        var (y, m) = (now.Year, now.Month);
        if (DateTime.TryParseExact(s, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            (y, m) = (t.Year, t.Month);
        var tu = Vn.Date(y, m, 1);
        return (tu, tu.AddMonths(1));
    }

    public static string ThangStr(DateTimeOffset tu) => tu.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>Tham số raw SQL: Npgsql chỉ nhận DateTimeOffset offset 0 cho timestamptz.</summary>
    public static DateTimeOffset Utc(DateTimeOffset t) => t.ToUniversalTime();

    /// <summary>Định dạng số tiền nguyên với dấu chấm ngăn cách hàng nghìn.</summary>
    public static string FormatTien(double v)
    {
        var n = (long)v;
        var s = Math.Abs(n).ToString(CultureInfo.InvariantCulture);
        var parts = new List<string>();
        while (s.Length > 3)
        {
            parts.Insert(0, s[^3..]);
            s = s[..^3];
        }
        parts.Insert(0, s);
        return (n < 0 ? "-" : "") + string.Join(".", parts);
    }
}
