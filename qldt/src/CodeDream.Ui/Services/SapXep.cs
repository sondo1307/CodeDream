using System.Text;

namespace CodeDream.Ui.Services;

/// <summary>Cột đang sắp xếp của một bảng; bấm lại cùng cột thì đảo chiều.</summary>
public sealed record SapXep(string Cot, bool Giam = false)
{
    public SapXep Doi(string cot) => cot == Cot ? this with { Giam = !Giam } : new SapXep(cot);

    /// <summary>Sắp xếp danh sách theo khóa của cột đang chọn; giữ thứ tự cũ khi trùng khóa.</summary>
    public IEnumerable<T> Ap<T>(IEnumerable<T> ds, Func<T, string, IComparable?> khoa) =>
        Giam ? ds.OrderByDescending(x => khoa(x, Cot)) : ds.OrderBy(x => khoa(x, Cot));

    // Bản đồ tường minh: web chạy InvariantGlobalization nên string.Normalize không tách được dấu.
    private const string CoDau = "àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ";
    private const string KhongDau = "aaaaaaaaaaaaaaaaaeeeeeeeeeeeiiiiiooooooooooooooooouuuuuuuuuuuyyyyyd";

    /// <summary>Khóa so sánh tên tiếng Việt: bỏ dấu, không phân biệt hoa thường, ô trống xếp cuối.</summary>
    public static string Chu(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "￿";
        var sb = new StringBuilder(s.Length);
        foreach (var c in s.ToLowerInvariant())
        {
            var i = CoDau.IndexOf(c);
            sb.Append(i >= 0 ? KhongDau[i] : c);
        }
        return sb.ToString();
    }
}
