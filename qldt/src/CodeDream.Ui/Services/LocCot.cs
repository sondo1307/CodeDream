namespace CodeDream.Ui.Services;

/// <summary>Một cột trong bảng lọc: Chon = chọn trong danh sách giá trị, còn lại là ô gõ để tìm.</summary>
public sealed record CotLoc<T>(string Key, string Label, Func<T, string?> GiaTri, bool Chon = false);

public static class LocCot
{
    /// <summary>Giữ các dòng khớp mọi ô lọc: cột chọn so khớp đúng, cột gõ tìm không dấu.</summary>
    public static List<T> Ap<T>(IEnumerable<T> ds, IEnumerable<CotLoc<T>> cots, IReadOnlyDictionary<string, string> loc)
    {
        var dangLoc = cots.Where(c => !string.IsNullOrEmpty(loc.GetValueOrDefault(c.Key))).ToList();
        return ds.Where(x => dangLoc.All(c =>
        {
            var v = loc[c.Key];
            var gt = c.GiaTri(x) ?? "";
            return c.Chon ? gt == v : SapXep.Chu(gt).Contains(SapXep.Chu(v));
        })).ToList();
    }
}
