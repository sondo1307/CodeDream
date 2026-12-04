using System.Text.Json;
using CodeDream.HocCode.Models;

namespace CodeDream.HocCode.Services;

/// <summary>Vị trí của một bài sau khi thầy cô kéo thả: chương và thứ tự trong chương (từ 1).</summary>
public sealed record ViTriBai(string Chuong, int ThuTu);

/// <summary>
/// Bài học: bài lẻ trong Data/bai-hoc.json và bài theo chương trong Data/chuong/&lt;id&gt;/.
/// Mỗi chương: chuong.json (tên, code mẫu chung), bai/&lt;id&gt;.json (đề + ví dụ công khai),
/// test-an/&lt;id&gt;.json (test chỉ máy chủ giữ, không gửi xuống trình duyệt),
/// goi-y/&lt;id&gt;.json (gợi ý soạn sẵn theo bậc, Robo trả không cần gọi model).
/// Bản soạn của thầy cô (trang Soạn bài, <see cref="CodeDream.HocCode.SoanBai.SoanBaiStore"/>) phủ lên kho đọc từ đĩa: <see cref="PhuBanSoan"/> thay bài
/// và test ẩn ngay lúc chạy (an toàn luồng), <see cref="BoBanSoan"/> trả về bản gốc trong repo. File trong Data không bị ghi.
/// </summary>
public sealed class BaiHocStore
{
    readonly Dictionary<string, BaiHoc> _bai;
    // Bài như trong file (chưa lấy code mẫu, khái niệm của chương): trang soạn bài sửa đúng những gì bài tự ghi.
    readonly Dictionary<string, BaiHoc> _tho;
    // Bản soạn phủ lên: id → (bài đã ghép chương, bài thô, test ẩn). Nhiều request đọc/ghi cùng lúc.
    readonly System.Collections.Concurrent.ConcurrentDictionary<string, (BaiHoc Bai, BaiHoc Tho, IReadOnlyList<TestCongKhai> TestAn)> _soan = new();
    readonly Dictionary<string, IReadOnlyList<TestCongKhai>> _testAn;
    // Test ẩn nằm trên đĩa (nén gzip, có thể vài MB mỗi bài): chỉ đọc khi chấm, không giữ cả kho trong bộ nhớ.
    readonly Dictionary<string, (string File, int SoLuong)> _fileTestAn = [];
    readonly List<ChuongHoc> _chuong;
    readonly Dictionary<string, string> _kiemTra = [];
    // Thứ tự bài thầy cô kéo thả trên trang Soạn bài: id → (chương, thứ tự). Phủ lên thứ tự trong file và bản soạn; thay cả bảng một lần.
    volatile IReadOnlyDictionary<string, ViTriBai> _thuTu = new Dictionary<string, ViTriBai>();

    public BaiHocStore(IEnumerable<BaiHoc> bai, IReadOnlyDictionary<string, IReadOnlyList<TestCongKhai>>? testAn = null,
        IEnumerable<ChuongHoc>? chuong = null)
    {
        _bai = bai.ToDictionary(b => b.Id);
        _tho = new(_bai);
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
        var tho = new Dictionary<string, BaiHoc>();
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
                    var b = Doc<BaiHoc>(f) with { Chuong = ch.Id };
                    var fileGoiY = Path.Combine(dir, "goi-y", Path.GetFileName(f));
                    if (File.Exists(fileGoiY))
                        b = b with { GoiYSoanSan = [.. b.GoiYSoanSan ?? [], .. Doc<List<GoiYSoanSan>>(fileGoiY)] };
                    tho[b.Id] = b;
                    b = GhepChuong(b, ch);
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
        foreach (var (k, v) in tho) s._tho[k] = v;
        foreach (var (k, v) in kiemTra) s._kiemTra[k] = v;
        foreach (var (k, v) in fileTestAn) s._fileTestAn[k] = v;
        return s;
    }

    /// <summary>Bài trong chương lấy code mẫu, khái niệm chưa dạy, nhóm tuổi, bậc gợi ý của chương nếu tự nó không ghi.</summary>
    public static BaiHoc GhepChuong(BaiHoc b, ChuongHoc ch) => b with
    {
        Chuong = ch.Id,
        NhomTuoi = string.IsNullOrEmpty(b.NhomTuoi) ? ch.NhomTuoi : b.NhomTuoi,
        CodeMau = b.CodeMau is { Count: > 0 } ? b.CodeMau : ch.CodeMau,
        KhaiNiemChuaDay = b.KhaiNiemChuaDay is { Count: > 0 } ? b.KhaiNiemChuaDay : ch.KhaiNiemChuaDay,
        BacGoiYToiDa = b.BacGoiYToiDa > 0 ? b.BacGoiYToiDa : ch.BacGoiYToiDa,
        Tests = b.Tests ?? [],
        SoHienThi = ch.SoBaiDau is int dau && b.ThuTu > 0 ? dau + b.ThuTu - 1 : b.ThuTu,
    };

    /// <summary>Mọi bài đang dùng: bản soạn của thầy cô thay bài cùng id trong kho.</summary>
    IEnumerable<BaiHoc> TatCa()
    {
        var soDau = SoDauHienTai();
        return TatCaChuaDanhSo().Select(b => DanhSo(b, soDau));
    }

    IEnumerable<BaiHoc> TatCaChuaDanhSo()
    {
        var ds = _soan.IsEmpty ? _bai.Values
            : _bai.Values.Where(b => !_soan.ContainsKey(b.Id)).Concat(_soan.Values.Select(v => v.Bai));
        var thuTu = _thuTu;
        return thuTu.Count == 0 ? ds : ds.Select(b => ApThuTu(b, thuTu));
    }

    // Số bài đầu của từng chương đánh số như sách, tính lại theo số bài hiện có (thêm, nhân bản, kéo thả sang chương khác) để số
    // liên tục qua cả khoá. Tính lười, xoá khi kho thay đổi.
    volatile Dictionary<string, int>? _soDau;
    int _lanDoi;   // tăng mỗi lần kho đổi: bảng tính dở lúc kho vừa đổi thì không giữ lại

    void BoSoDau() { Interlocked.Increment(ref _lanDoi); _soDau = null; }

    Dictionary<string, int> SoDauHienTai()
    {
        if (_soDau is { } s) return s;
        var lan = Volatile.Read(ref _lanDoi);
        var dem = TatCaChuaDanhSo().Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!).ToDictionary(g => g.Key, g => g.Count());
        var demGoc = _tho.Values.Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!).ToDictionary(g => g.Key, g => g.Count());
        var kq = new Dictionary<string, int>();
        foreach (var nhom in _chuong.Where(c => c.SoBaiDau is not null).GroupBy(c => LienKet.ChuongTichHop.NhomCua(c.Ten)))
        {
            ChuongHoc? truoc = null;
            var dau = 0;
            foreach (var c in nhom.OrderBy(c => c.ThuTu))
            {
                // Chương nối tiếp chương trước trong repo (số đầu = số đầu trước + số bài trước): nối tiếp theo số bài hiện có.
                // Chương cố ý để cách số (sách bỏ bớt bài) giữ đúng số đầu đã ghi.
                dau = truoc is not null && truoc.SoBaiDau + demGoc.GetValueOrDefault(truoc.Id) == c.SoBaiDau
                    ? dau + dem.GetValueOrDefault(truoc.Id) : c.SoBaiDau!.Value;
                kq[c.Id] = dau;
                truoc = c;
            }
        }
        if (Volatile.Read(ref _lanDoi) == lan) _soDau = kq;
        return kq;
    }

    static BaiHoc DanhSo(BaiHoc b, Dictionary<string, int> soDau) =>
        b.Chuong is { } c && soDau.TryGetValue(c, out var dau) && b.ThuTu > 0 && b.SoHienThi != dau + b.ThuTu - 1
            ? b with { SoHienThi = dau + b.ThuTu - 1 } : b;

    /// <summary>Số của bài thứ nhất trong chương (đã tính lại khi các chương trước thêm, bớt bài); null nếu chương không đánh số như sách.</summary>
    public int? SoBaiDau(string chuong) => SoDauHienTai().TryGetValue(chuong, out var d) ? d : null;

    /// <summary>Bài thô chưa xét thứ tự kéo thả: bản soạn nếu có, không thì bản trong kho.</summary>
    BaiHoc? ThoGoc(string id) => _soan.TryGetValue(id, out var s) ? s.Tho : _tho.GetValueOrDefault(id);

    /// <summary>Đặt bài vào chương, thứ tự đã kéo thả (ghép lại với chương mới nếu bài chuyển chương).</summary>
    BaiHoc ApThuTu(BaiHoc b, IReadOnlyDictionary<string, ViTriBai> thuTu)
    {
        if (!thuTu.TryGetValue(b.Id, out var vt) || LayChuong(vt.Chuong) is not { } ch || ThoGoc(b.Id) is not { } tho) return b;
        if (b.Chuong == vt.Chuong && b.ThuTu == vt.ThuTu) return b;
        return GhepChuong(tho with { Chuong = vt.Chuong, ThuTu = vt.ThuTu }, ch);
    }

    /// <summary>Thứ tự kéo thả đang dùng (id → chương, thứ tự).</summary>
    public IReadOnlyDictionary<string, ViTriBai> ThuTuPhu => _thuTu;

    /// <summary>Thay toàn bộ thứ tự kéo thả (bỏ vị trí trỏ vào chương không còn). Có hiệu lực ngay cho mọi request sau.</summary>
    public void DatThuTu(IReadOnlyDictionary<string, ViTriBai> thuTu)
    {
        _thuTu = thuTu.Where(kv => LayChuong(kv.Value.Chuong) is not null && kv.Value.ThuTu > 0).ToDictionary(kv => kv.Key, kv => kv.Value);
        BoSoDau();
    }

    /// <summary>Chương của bài trong kho đọc từ đĩa (thư mục NguonBai/&lt;chương&gt;), không xét kéo thả hay bản soạn.</summary>
    public string? ChuongTrongKho(string id) => _tho.GetValueOrDefault(id)?.Chuong;

    public IReadOnlyList<BaiHocTomTat> DanhSach() =>
        TatCa().OrderBy(b => b.Chuong is null ? 0 : 1).ThenBy(b => b.Chuong).ThenBy(b => b.ThuTu).ThenBy(b => b.Id, StringComparer.Ordinal)
            .Select(b => new BaiHocTomTat(b.Id, b.TieuDe, b.MoTaNgan, b.NhomTuoi, b.Chuong, b.ThuTu, b.DoKho, b.MaGoc,
                b.SoHienThi > 0 ? b.SoHienThi : b.ThuTu)).ToList();

    public IReadOnlyList<ChuongTomTat> DanhSachChuong()
    {
        var dem = TatCa().Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!).ToDictionary(g => g.Key, g => g.Count());
        return _chuong.Select(c => new ChuongTomTat(c.Id, c.Ten, c.ThuTu, dem.GetValueOrDefault(c.Id), c.GioiThieu)).ToList();
    }

    public BaiHoc? Lay(string id)
    {
        var b = _soan.TryGetValue(id, out var s) ? s.Bai : _bai.GetValueOrDefault(id);
        var thuTu = _thuTu;
        if (b is not null && thuTu.Count > 0) b = ApThuTu(b, thuTu);
        return b is null ? null : DanhSo(b, SoDauHienTai());
    }

    /// <summary>Chương theo id (code mẫu, khái niệm chung của chương).</summary>
    public ChuongHoc? LayChuong(string id) => _chuong.FirstOrDefault(c => c.Id == id);

    /// <summary>Bài đúng như thầy cô soạn (chưa ghép code mẫu, khái niệm của chương): bản soạn nếu có, không thì bản trong kho.</summary>
    public BaiHoc? LayTho(string id) =>
        ThoGoc(id) is { } tho && _thuTu.TryGetValue(id, out var vt) && LayChuong(vt.Chuong) is not null
            ? tho with { Chuong = vt.Chuong, ThuTu = vt.ThuTu } : ThoGoc(id);

    /// <summary>Bài có trong kho đọc từ đĩa không (bài thêm trên trang soạn bài thì không).</summary>
    public bool CoBanGoc(string id) => _bai.ContainsKey(id);

    /// <summary>Bài này đang dùng bản soạn của thầy cô.</summary>
    public bool CoBanSoan(string id) => _soan.ContainsKey(id);

    /// <summary>
    /// Thay bài (hoặc thêm bài mới) bằng bản thầy cô soạn, có hiệu lực ngay cho mọi request sau. <paramref name="tho"/> là bài
    /// như trong file bai/&lt;id&gt;.json (gợi ý soạn sẵn đã gộp vào), <paramref name="testAn"/> thay toàn bộ test ẩn.
    /// </summary>
    public void PhuBanSoan(BaiHoc tho, IReadOnlyList<TestCongKhai> testAn)
    {
        var ch = tho.Chuong is { } c ? LayChuong(c) ?? throw new ArgumentException($"Không có chương '{c}'.") : null;
        var bai = ch is null ? tho with { Tests = tho.Tests ?? [] } : GhepChuong(tho, ch);
        _soan[tho.Id] = (bai, tho, testAn.ToList());
        BoSoDau();
    }

    /// <summary>Bỏ bản soạn: bài trong kho trở về bản gốc, bài thêm mới thì không còn nữa.</summary>
    public bool BoBanSoan(string id)
    {
        var co = _soan.TryRemove(id, out _);
        BoSoDau();
        return co;
    }

    /// <summary>
    /// Chương trình kiểm tra riêng (Python) cho bài nhiều đáp án đúng: chạy `python3 kiem-tra.py vao ra dapAn`,
    /// thoát 0 là đúng. Null nếu bài so đáp án bình thường.
    /// </summary>
    public string? ChuongTrinhKiemTra(string id) => _kiemTra.GetValueOrDefault(id);

    /// <summary>Test ẩn của bài (chỉ dùng khi chấm ở máy chủ).</summary>
    public IReadOnlyList<TestCongKhai> TestAn(string id)
    {
        if (_soan.TryGetValue(id, out var s)) return s.TestAn;
        if (_testAn.TryGetValue(id, out var t)) return t;
        if (!_fileTestAn.TryGetValue(id, out var f)) return [];
        using var gz = new System.IO.Compression.GZipStream(File.OpenRead(f.File), System.IO.Compression.CompressionMode.Decompress);
        return JsonSerializer.Deserialize<List<TestCongKhai>>(gz, JsonSerializerOptions.Web) ?? [];
    }

    /// <summary>Số test ẩn (đọc từ test-an/_so-luong.json, không phải giải nén).</summary>
    public int SoTestAn(string id) =>
        _soan.TryGetValue(id, out var s) ? s.TestAn.Count
        : _testAn.TryGetValue(id, out var t) ? t.Count
        : _fileTestAn.TryGetValue(id, out var f) ? (f.SoLuong >= 0 ? f.SoLuong : TestAn(id).Count) : 0;
}
