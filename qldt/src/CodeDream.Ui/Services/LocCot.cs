namespace CodeDream.Ui.Services;

/// <summary>Một cột trong bảng lọc: Chon = chọn trong danh sách giá trị, còn lại là ô gõ để tìm.</summary>
public sealed record CotLoc<T>(string Key, string Label, Func<T, string?> GiaTri, bool Chon = false);

public static class LocCot
{
    /// <summary>Khoá của ô tìm chung (BoLoc TimChung): tìm không dấu trong mọi cột.</summary>
    public const string KhoaTim = "__tim";

    /// <summary>Giữ các dòng khớp mọi ô lọc: cột chọn so khớp đúng, cột gõ tìm không dấu; ô tìm chung khớp bất kỳ cột nào.</summary>
    public static List<T> Ap<T>(IEnumerable<T> ds, IEnumerable<CotLoc<T>> cots, IReadOnlyDictionary<string, string> loc)
    {
        var dsCot = cots.ToList();
        var dangLoc = dsCot.Where(c => !string.IsNullOrEmpty(loc.GetValueOrDefault(c.Key))).ToList();
        // Không gọi SapXep.Chu với chuỗi rỗng: nó trả "￿" (để ô trống xếp cuối), khiến ô tìm trống
        // thành "tìm ￿" và chỉ giữ lại dòng có một cột trống.
        var timGo = (loc.GetValueOrDefault(KhoaTim) ?? "").Trim();
        var tim = timGo == "" ? "" : SapXep.Chu(timGo);
        return ds.Where(x => (tim == "" || dsCot.Any(c => SapXep.Chu(c.GiaTri(x) ?? "").Contains(tim))) && dangLoc.All(c =>
        {
            var v = loc[c.Key];
            var gt = c.GiaTri(x) ?? "";
            return c.Chon ? gt == v : SapXep.Chu(gt).Contains(SapXep.Chu(v));
        })).ToList();
    }
}
