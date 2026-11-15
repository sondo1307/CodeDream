using System.Text.Json;

namespace CodeDream.HocCode.HoiDap;

public static class TrangThaiCauHoi
{
    public const string Moi = "moi";                 // thầy cô chưa trả lời
    public const string DangTraoDoi = "dang-trao-doi";
    public const string DaXong = "da-xong";
    public static readonly string[] TatCa = [Moi, DangTraoDoi, DaXong];
}

public sealed class TinNhanHoiDap
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];
    public string Tu { get; set; } = "hoc-sinh";      // hoc-sinh | thay-co
    public Guid NguoiGuiId { get; set; }
    public string TenNguoiGui { get; set; } = "";
    public string NoiDung { get; set; } = "";
    /// <summary>Học sinh gửi kèm code mới khi nhắn tiếp (tuỳ chọn).</summary>
    public string? Code { get; set; }
    public DateTimeOffset Luc { get; set; }
}

/// <summary>Một test trong lần chạy/nộp gần nhất của học sinh (để thầy cô thấy đầu vào, đáp án, đầu ra của em).</summary>
public sealed class TestDaChay
{
    public string Ten { get; set; } = "";
    public string? DauVao { get; set; }
    public string? MongDoi { get; set; }
    public string? DauRa { get; set; }
    public string Loai { get; set; } = "";     // AC, WA, TLE, RE, CE, OK (chưa so được)
    public string? ThongBaoLoi { get; set; }
    public bool An { get; set; }               // test ẩn của bài
}

public sealed class CauHoiThayCo
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..12];
    public Guid HocSinhUserId { get; set; }
    public Guid HocVienId { get; set; }
    public string HocSinhTen { get; set; } = "";
    public Guid LopId { get; set; }
    public string LopTen { get; set; } = "";
    /// <summary>Giáo viên, trợ giảng, quản lý của lớp lúc gửi: những người được xem và trả lời.</summary>
    public List<Guid> NguoiDayIds { get; set; } = [];
    public string BaiId { get; set; } = "";
    public string BaiTen { get; set; } = "";
    public string NgonNgu { get; set; } = "";
    public string Code { get; set; } = "";
    public string KetQuaCham { get; set; } = "";
    public string? ThongBaoLoi { get; set; }
    /// <summary>Các test của lần chạy/nộp gần nhất (cập nhật khi em gửi kèm code mới).</summary>
    public List<TestDaChay> Tests { get; set; } = [];
    /// <summary>Vài lượt Robo đã gợi ý trước khi hỏi thầy cô (để thầy cô biết em đã được gợi ý gì).</summary>
    public List<string> GoiYCuaRobo { get; set; } = [];
    public string TrangThai { get; set; } = TrangThaiCauHoi.Moi;
    public DateTimeOffset TaoLuc { get; set; }
    public DateTimeOffset CapNhatLuc { get; set; }
    public DateTimeOffset HocSinhDocLuc { get; set; }
    public DateTimeOffset ThayCoDocLuc { get; set; }
    public List<TinNhanHoiDap> TinNhan { get; set; } = [];

    public int ChuaDocCuaHocSinh => TinNhan.Count(t => t.Tu == "thay-co" && t.Luc > HocSinhDocLuc);
    public int ChuaDocCuaThayCo => TinNhan.Count(t => t.Tu == "hoc-sinh" && t.Luc > ThayCoDocLuc);
}

/// <summary>
/// Lưu câu hỏi gửi thầy cô vào một file JSON (bản thử nghiệm; quy mô lớn thì chuyển sang database).
/// Ghi file mới rồi đổi tên, để mất điện giữa chừng không làm hỏng file cũ.
/// </summary>
public sealed class HoiDapStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    readonly string? _duongDan;
    readonly Lock _lock = new();
    readonly Dictionary<string, CauHoiThayCo> _ds;

    /// <param name="duongDan">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public HoiDapStore(string? duongDan)
    {
        _duongDan = duongDan;
        _ds = duongDan is not null && File.Exists(duongDan)
            ? (JsonSerializer.Deserialize<List<CauHoiThayCo>>(File.ReadAllText(duongDan), Json) ?? []).ToDictionary(c => c.Id)
            : [];
    }

    public List<CauHoiThayCo> Loc(Func<CauHoiThayCo, bool> dk)
    {
        lock (_lock) return _ds.Values.Where(dk).OrderByDescending(c => c.CapNhatLuc).Select(Sao).ToList();
    }

    public CauHoiThayCo? Lay(string id)
    {
        lock (_lock) return _ds.TryGetValue(id, out var c) ? Sao(c) : null;
    }

    public CauHoiThayCo Them(CauHoiThayCo c)
    {
        lock (_lock) { _ds[c.Id] = Sao(c); Luu(); return Sao(c); }
    }

    /// <summary>Sửa một câu hỏi trong khoá; trả bản sau khi sửa, hoặc null nếu không có.</summary>
    public CauHoiThayCo? Sua(string id, Action<CauHoiThayCo> sua)
    {
        lock (_lock)
        {
            if (!_ds.TryGetValue(id, out var c)) return null;
            sua(c);
            Luu();
            return Sao(c);
        }
    }

    // Bản sao: bên ngoài không sửa được dữ liệu đang giữ mà không qua khoá.
    static CauHoiThayCo Sao(CauHoiThayCo c) => JsonSerializer.Deserialize<CauHoiThayCo>(JsonSerializer.Serialize(c, Json), Json)!;

    void Luu()
    {
        if (_duongDan is null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(_duongDan)!);
        var tam = _duongDan + ".tmp";
        File.WriteAllText(tam, JsonSerializer.Serialize(_ds.Values.ToList(), Json));
        File.Move(tam, _duongDan, overwrite: true);
    }
}
