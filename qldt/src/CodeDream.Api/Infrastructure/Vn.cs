namespace CodeDream.Api.Infrastructure;

/// <summary>Thời gian theo múi giờ Việt Nam (UTC+7), không phụ thuộc múi giờ máy chủ.</summary>
public static class Vn
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(7);

    public static DateTimeOffset Now => DateTimeOffset.UtcNow.ToOffset(Offset);

    public static DateTimeOffset Date(int y, int m, int d, int hh = 0, int mm = 0) => new(y, m, d, hh, mm, 0, Offset);

    /// <summary>00:00 cùng ngày.</summary>
    public static DateTimeOffset DauNgay(DateTimeOffset t)
    {
        var v = t.ToOffset(Offset);
        return new DateTimeOffset(v.Year, v.Month, v.Day, 0, 0, 0, Offset);
    }

    /// <summary>00:00 ngày đầu tháng.</summary>
    public static DateTimeOffset DauThang(DateTimeOffset t)
    {
        var v = t.ToOffset(Offset);
        return new DateTimeOffset(v.Year, v.Month, 1, 0, 0, 0, Offset);
    }
}
