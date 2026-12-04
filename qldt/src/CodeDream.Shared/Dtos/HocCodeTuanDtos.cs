using System.Text;

namespace CodeDream.Shared.Dtos;

/// <summary>
/// Tiến độ làm bài trên web học code theo tuần của một học sinh (lấy từ hoc-code POST /api/tich-hop/qldt/tien-do-tuan).
/// <see cref="SoNop"/>, <see cref="SoDungMoi"/> cùng độ dài, cùng thứ tự với danh sách tuần đi kèm.
/// </summary>
public class TienDoTuanHocSinh
{
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";

    /// <summary>Học viên chưa có tài khoản đăng nhập (web học code dùng tài khoản QLĐT) thì không có số liệu.</summary>
    public bool CoTaiKhoan { get; set; }

    /// <summary>Số lần nộp bài từng tuần; rỗng = không có số liệu.</summary>
    public List<int> SoNop { get; set; } = [];

    /// <summary>Số bài khác nhau lần đầu làm đúng trong từng tuần; rỗng = không có số liệu.</summary>
    public List<int> SoDungMoi { get; set; } = [];
}

/// <summary>Tiến độ học code theo tuần của một học viên (cổng phụ huynh / học sinh).</summary>
public class TienDoTuanCon
{
    /// <summary>Thứ Hai đầu mỗi tuần ("yyyy-MM-dd", giờ Việt Nam), cũ → mới, cuối là tuần này.</summary>
    public List<string> Tuan { get; set; } = [];
    public TienDoTuanHocSinh? HocSinh { get; set; }

    /// <summary>Không lấy được từ web học code (trang vẫn hiện phần khác, chỉ ẩn biểu đồ).</summary>
    public string? Loi { get; set; }
}

/// <summary>Tóm tắt theo tuần của cả lớp (trang chi tiết lớp, tab "Học code").</summary>
public class TienDoTuanLop
{
    public Guid LopId { get; set; }
    public string TenLop { get; set; } = "";
    public List<string> Tuan { get; set; } = [];

    /// <summary>Học viên đang học của lớp, theo tên.</summary>
    public List<TienDoTuanHocSinh> HocVien { get; set; } = [];

    /// <summary>Cộng cả lớp từng tuần.</summary>
    public List<int> TongNop { get; set; } = [];
    public List<int> TongDungMoi { get; set; } = [];

    /// <summary>Số học viên có nộp ít nhất một lần trong từng tuần.</summary>
    public List<int> SoHocVienCoNop { get; set; } = [];

    public string? Loi { get; set; }
}

/// <summary>Xuất tóm tắt theo tuần của lớp ra CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt).</summary>
public static class TienDoTuanCsv
{
    /// <summary>
    /// Một ô CSV: chặn CSV injection (ô bắt đầu bằng = + - @ tab, CR thì thêm dấu ' phía trước để Excel không coi là công thức),
    /// rồi bọc ngoặc kép khi có dấu phẩy, ngoặc kép hoặc xuống dòng.
    /// </summary>
    public static string O(string? giaTri)
    {
        var s = giaTri ?? "";
        if (s.Length > 0 && s[0] is '=' or '+' or '-' or '@' or '\t' or '\r') s = "'" + s;
        return s.IndexOfAny([',', '"', '\n', '\r', ';']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }

    /// <summary>
    /// Bảng: mỗi học viên một dòng; mỗi tuần hai cột "Đúng mới" và "Lượt nộp"; cuối cùng là tổng của học viên.
    /// Dòng cuối "Cả lớp". Học viên không có số liệu để trống các ô số.
    /// </summary>
    public static string Tao(TienDoTuanLop t)
    {
        var sb = new StringBuilder();
        var tieuDe = new List<string> { "Học viên" };
        foreach (var w in t.Tuan)
        {
            var nhan = NhanTuan(w);
            tieuDe.Add($"Đúng mới tuần {nhan}");
            tieuDe.Add($"Lượt nộp tuần {nhan}");
        }
        tieuDe.Add("Tổng đúng mới");
        tieuDe.Add("Tổng lượt nộp");
        Dong(sb, tieuDe);

        foreach (var hv in t.HocVien)
        {
            var dong = new List<string> { hv.HoTen };
            var coSo = hv.SoNop.Count == t.Tuan.Count && hv.SoDungMoi.Count == t.Tuan.Count;
            for (var i = 0; i < t.Tuan.Count; i++)
            {
                dong.Add(coSo ? hv.SoDungMoi[i].ToString() : "");
                dong.Add(coSo ? hv.SoNop[i].ToString() : "");
            }
            dong.Add(coSo ? hv.SoDungMoi.Sum().ToString() : "");
            dong.Add(coSo ? hv.SoNop.Sum().ToString() : "");
            Dong(sb, dong);
        }

        var tong = new List<string> { "Cả lớp" };
        for (var i = 0; i < t.Tuan.Count; i++)
        {
            tong.Add(i < t.TongDungMoi.Count ? t.TongDungMoi[i].ToString() : "");
            tong.Add(i < t.TongNop.Count ? t.TongNop[i].ToString() : "");
        }
        tong.Add(t.TongDungMoi.Sum().ToString());
        tong.Add(t.TongNop.Sum().ToString());
        Dong(sb, tong);
        return sb.ToString();
    }

    /// <summary>Nội dung file: BOM UTF-8 + <see cref="Tao"/>.</summary>
    public static byte[] TaoFile(TienDoTuanLop t) => [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(Tao(t))];

    /// <summary>"2026-11-30" → "30/11/2026" (sai dạng thì giữ nguyên).</summary>
    public static string NhanTuan(string tuan) =>
        DateOnly.TryParseExact(tuan, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d)
            ? d.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : tuan;

    private static void Dong(StringBuilder sb, IEnumerable<string> o) => sb.Append(string.Join(',', o.Select(O))).Append("\r\n");
}
