using System.Text.Json;
using CodeDream.HocCode.Models;

namespace CodeDream.HocCode.Services;

/// <summary>
/// Bài học: bài lẻ trong Data/bai-hoc.json và bài theo chương trong Data/chuong/&lt;id&gt;/.
/// Mỗi chương: chuong.json (tên, code mẫu chung), bai/&lt;id&gt;.json (đề + ví dụ công khai),
/// test-an/&lt;id&gt;.json (test chỉ máy chủ giữ, không gửi xuống trình duyệt),
/// goi-y/&lt;id&gt;.json (gợi ý soạn sẵn theo bậc, Robo trả không cần gọi model).
/// </summary>
public sealed class BaiHocStore
{
    readonly Dictionary<string, BaiHoc> _bai;
    readonly Dictionary<string, IReadOnlyList<TestCongKhai>> _testAn;
    // Test ẩn nằm trên đĩa (nén gzip, có thể vài MB mỗi bài): chỉ đọc khi chấm, không giữ cả kho trong bộ nhớ.
    readonly Dictionary<string, (string File, int SoLuong)> _fileTestAn = [];
    readonly List<ChuongHoc> _chuong;
    readonly Dictionary<string, string> _kiemTra = [];

    public BaiHocStore(IEnumerable<BaiHoc> bai, IReadOnlyDictionary<string, IReadOnlyList<TestCongKhai>>? testAn = null,
        IEnumerable<ChuongHoc>? chuong = null)
    {
        _bai = bai.ToDictionary(b => b.Id);
        _testAn = testAn?.ToDictionary(k => k.Key, k => k.Value) ?? [];
        _chuong = chuong?.OrderBy(c => c.ThuTu).ToList() ?? [];
    }

    static T Doc<T>(string duongDan) =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(duongDan), JsonSerializerOptions.Web)
        ?? throw new InvalidOperationException($"Không đọc được {duongDan}");

    public static BaiHocStore TuFile(string duongDan) => new(Doc<List<BaiHoc>>(duongDan));

    /// <summary>
    /// Đọc mọi chương trong Data/chuong (và Data/bai-hoc.json nếu có bài lẻ).
    /// <paramref name="themBai"/>: file bài lẻ đọc thêm, vd. bài riêng của bộ kiểm thử Robo (không hiện trên web).
    /// </summary>
    public static BaiHocStore TuThuMuc(string thuMucData, string? themBai = null)
    {
        var bai = new List<BaiHoc>();
        foreach (var f in new[] { Path.Combine(thuMucData, "bai-hoc.json"), themBai })
            if (f is not null && File.Exists(f)) bai.AddRange(Doc<List<BaiHoc>>(f));
        var testAn = new Dictionary<string, IReadOnlyList<TestCongKhai>>();
        var dsChuong = new List<ChuongHoc>();
        var kiemTra = new Dictionary<string, string>();
        var fileTestAn = new Dictionary<string, (string, int)>();
        var goc = Path.Combine(thuMucData, "chuong");
        if (Directory.Exists(goc))
        {
            foreach (var dir in Directory.GetDirectories(goc).Order())
            {
                var fileChuong = Path.Combine(dir, "chuong.json");
                if (!File.Exists(fileChuong)) continue;
                var ch = Doc<ChuongHoc>(fileChuong);
                dsChuong.Add(ch);
                var fileSo = Path.Combine(dir, "test-an", "_so-luong.json");
                var soLuong = File.Exists(fileSo) ? Doc<Dictionary<string, int>>(fileSo) : [];
                var thuMucBai = Path.Combine(dir, "bai");
                if (!Directory.Exists(thuMucBai)) continue;
                foreach (var f in Directory.GetFiles(thuMucBai, "*.json").Order())
                {
                    var b = Doc<BaiHoc>(f);
                    // Bài trong chương lấy code mẫu, khái niệm chưa dạy, nhóm tuổi của chương nếu tự nó không ghi.
                    b = b with
                    {
                        Chuong = ch.Id,
                        NhomTuoi = string.IsNullOrEmpty(b.NhomTuoi) ? ch.NhomTuoi : b.NhomTuoi,
                        CodeMau = b.CodeMau is { Count: > 0 } ? b.CodeMau : ch.CodeMau,
                        KhaiNiemChuaDay = b.KhaiNiemChuaDay is { Count: > 0 } ? b.KhaiNiemChuaDay : ch.KhaiNiemChuaDay,
                        BacGoiYToiDa = b.BacGoiYToiDa > 0 ? b.BacGoiYToiDa : ch.BacGoiYToiDa,
                        Tests = b.Tests ?? [],
                        SoHienThi = ch.SoBaiDau is int dau && b.ThuTu > 0 ? dau + b.ThuTu - 1 : b.ThuTu,
                    };
                    var fileGoiY = Path.Combine(dir, "goi-y", Path.GetFileName(f));
                    if (File.Exists(fileGoiY))
                        b = b with { GoiYSoanSan = [.. b.GoiYSoanSan ?? [], .. Doc<List<GoiYSoanSan>>(fileGoiY)] };
                    bai.Add(b);
                    var fileTest = Path.Combine(dir, "test-an", Path.GetFileName(f));
                    if (File.Exists(fileTest + ".gz"))
                        fileTestAn[b.Id] = (fileTest + ".gz", soLuong.GetValueOrDefault(b.Id, -1));
                    else if (File.Exists(fileTest)) testAn[b.Id] = Doc<List<TestCongKhai>>(fileTest);
                    var fileKiem = Path.Combine(dir, "kiem-tra", b.Id + ".py");
                    if (File.Exists(fileKiem)) kiemTra[b.Id] = fileKiem;
                }
            }
        }
        var s = new BaiHocStore(bai, testAn, dsChuong);
        foreach (var (k, v) in kiemTra) s._kiemTra[k] = v;
        foreach (var (k, v) in fileTestAn) s._fileTestAn[k] = v;
        return s;
    }

    public IReadOnlyList<BaiHocTomTat> DanhSach() =>
        _bai.Values.OrderBy(b => b.Chuong is null ? 0 : 1).ThenBy(b => b.Chuong).ThenBy(b => b.ThuTu)
            .Select(b => new BaiHocTomTat(b.Id, b.TieuDe, b.MoTaNgan, b.NhomTuoi, b.Chuong, b.ThuTu, b.DoKho, b.MaGoc,
                b.SoHienThi > 0 ? b.SoHienThi : b.ThuTu)).ToList();

    public IReadOnlyList<ChuongTomTat> DanhSachChuong() =>
        _chuong.Select(c => new ChuongTomTat(c.Id, c.Ten, c.ThuTu, _bai.Values.Count(b => b.Chuong == c.Id), c.GioiThieu)).ToList();

    public BaiHoc? Lay(string id) => _bai.GetValueOrDefault(id);

    /// <summary>
    /// Chương trình kiểm tra riêng (Python) cho bài nhiều đáp án đúng: chạy `python3 kiem-tra.py vao ra dapAn`,
    /// thoát 0 là đúng. Null nếu bài so đáp án bình thường.
    /// </summary>
    public string? ChuongTrinhKiemTra(string id) => _kiemTra.GetValueOrDefault(id);

    /// <summary>Test ẩn của bài (chỉ dùng khi chấm ở máy chủ).</summary>
    public IReadOnlyList<TestCongKhai> TestAn(string id)
    {
        if (_testAn.TryGetValue(id, out var t)) return t;
        if (!_fileTestAn.TryGetValue(id, out var f)) return [];
        using var gz = new System.IO.Compression.GZipStream(File.OpenRead(f.File), System.IO.Compression.CompressionMode.Decompress);
        return JsonSerializer.Deserialize<List<TestCongKhai>>(gz, JsonSerializerOptions.Web) ?? [];
    }

    /// <summary>Số test ẩn (đọc từ test-an/_so-luong.json, không phải giải nén).</summary>
    public int SoTestAn(string id) =>
        _testAn.TryGetValue(id, out var t) ? t.Count
        : _fileTestAn.TryGetValue(id, out var f) ? (f.SoLuong >= 0 ? f.SoLuong : TestAn(id).Count) : 0;
}
