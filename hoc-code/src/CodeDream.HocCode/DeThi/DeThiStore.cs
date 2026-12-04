using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using CodeDream.HocCode.SoanBai;

namespace CodeDream.HocCode.DeThi;

/// <summary>Lỗi trả về trang đề thi kèm mã HTTP.</summary>
public sealed class LoiDeThi(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;
}

/// <summary>
/// Lớp được giao đề (tên lưu lại lúc giao để vẫn hiện được khi QLĐT không trả lớp này nữa). <see cref="NguoiGiaoId"/>: thầy cô đã giao
/// lớp này (null = lớp giao trước khi có trường này, coi như chủ đề giao). Thầy cô không sửa được đề chỉ bỏ giao được lớp do chính mình giao.
/// </summary>
public sealed record LopDuocGiao(Guid Id, string Ten, Guid? NguoiGiaoId = null);

/// <summary>Một bài trong đề: bài trong ngân hàng (kho bài) hoặc bài riêng soạn cho đề (<see cref="Rieng"/>), kèm điểm tối đa.</summary>
public sealed record BaiTrongDe(string BaiId, decimal Diem, bool Rieng = false);

/// <summary>
/// Một đề thi / bài kiểm tra (du-lieu/de-thi/&lt;id&gt;.json). Bài riêng của đề (<see cref="BaiRieng"/>, cùng dạng bản soạn của trang
/// Soạn bài: bài, test ẩn, lời giải mẫu) chỉ nằm trong file này, không vào kho bài nên không hiện ở danh sách bài thường.
/// <see cref="CongKhai"/>: đề trong ngân hàng đề mà mọi thầy cô thấy và thêm được vào lớp mình dạy (không sửa được nội dung);
/// false (mặc định, kể cả file đề cũ chưa có trường này) = đề riêng của người tạo.
/// <see cref="PhienBan"/>: phiên bản nội dung (tên, giờ, bài, điểm, chế độ); <see cref="PhienBanLop"/>: phiên bản tập lớp được giao,
/// tách riêng để thầy cô khác thêm / bỏ lớp mình không làm trang sửa đề của chủ đề báo "người khác vừa sửa".
/// </summary>
public sealed record DeKiemTra(
    string Id,
    string Ten,
    string? MoTa,
    IReadOnlyList<BaiTrongDe> Bai,
    int ThoiGianPhut,
    DateTimeOffset MoLuc,
    DateTimeOffset DongLuc,
    IReadOnlyList<LopDuocGiao> Lop,
    IReadOnlyList<BanSoanBai> BaiRieng,
    Guid NguoiTaoId,
    string NguoiTao,
    DateTimeOffset TaoLuc,
    Guid NguoiSuaId,
    string NguoiSua,
    DateTimeOffset LucSua,
    int PhienBan,
    bool CongKhai = false,
    int PhienBanLop = 0)
{
    [JsonIgnore] public decimal TongDiem => Bai.Sum(b => b.Diem);

    public BanSoanBai? LayBaiRieng(string id) => BaiRieng.FirstOrDefault(b => b.Bai.Id == id);
}

/// <summary>Một lần nộp trong lúc thi (kèm code để thầy cô xem lại). Điểm tính lúc xem theo điểm hiện tại của bài trong đề.</summary>
public sealed record LanNopThi(string Id, string BaiId, DateTimeOffset Luc, string NgonNgu, string Code, string Loai, int SoDung, int Tong, int ThoiGianMs);

/// <summary>
/// Lượt làm đề của một học sinh (du-lieu/de-thi/lam/&lt;đề&gt;/&lt;user&gt;.json). Giờ bắt đầu do máy chủ ghi lúc em bấm "Bắt đầu";
/// hạn nộp không lưu mà tính lại mỗi lần (<see cref="LuatDeThi.HetHan"/>) để thầy cô gia hạn / đóng sớm có hiệu lực ngay.
/// </summary>
public sealed record LuotThi(string DeId, Guid UserId, string HoTen, DateTimeOffset BatDauLuc, DateTimeOffset? KetThucLuc, IReadOnlyList<LanNopThi> LanNop);

/// <summary>Luật thời gian và chấm điểm của đề thi (hàm thuần, dễ kiểm thử).</summary>
public static class LuatDeThi
{
    public const string SapMo = "sap-mo", DangMo = "dang-mo", DaDong = "da-dong";

    /// <summary>Đề sắp mở / đang mở (bắt đầu làm được) / đã đóng.</summary>
    public static string TrangThai(DeKiemTra de, DateTimeOffset bayGio) =>
        bayGio < de.MoLuc ? SapMo : bayGio < de.DongLuc ? DangMo : DaDong;

    /// <summary>Hạn nộp của lượt: đủ thời gian làm bài tính từ lúc bắt đầu, nhưng không quá giờ đóng đề.</summary>
    public static DateTimeOffset HetHan(DeKiemTra de, LuotThi luot)
    {
        var het = luot.BatDauLuc.AddMinutes(de.ThoiGianPhut);
        return het < de.DongLuc ? het : de.DongLuc;
    }

    /// <summary>Lượt còn làm được: chưa bấm kết thúc và chưa quá hạn.</summary>
    public static bool DangLam(DeKiemTra de, LuotThi luot, DateTimeOffset bayGio) => luot.KetThucLuc is null && bayGio < HetHan(de, luot);

    /// <summary>Lúc lượt kết thúc (bấm kết thúc sớm hoặc hết giờ); null = đang làm.</summary>
    public static DateTimeOffset? LucKetThuc(DeKiemTra de, LuotThi luot, DateTimeOffset bayGio) =>
        luot.KetThucLuc is { } k ? (k < HetHan(de, luot) ? k : HetHan(de, luot)) : bayGio < HetHan(de, luot) ? null : HetHan(de, luot);

    /// <summary>Điểm một lần nộp: điểm tối đa của bài × số test đúng / tổng số test, làm tròn 2 chữ số.</summary>
    public static decimal DiemLan(decimal diemToiDa, int soDung, int tong) =>
        tong <= 0 ? 0 : Math.Round(diemToiDa * soDung / tong, 2, MidpointRounding.AwayFromZero);

    /// <summary>Điểm của bài: lần nộp cao điểm nhất (null = chưa nộp lần nào).</summary>
    public static decimal? DiemBai(BaiTrongDe bai, LuotThi? luot)
    {
        var ds = luot?.LanNop.Where(l => l.BaiId == bai.BaiId).ToList() ?? [];
        return ds.Count == 0 ? null : ds.Max(l => DiemLan(bai.Diem, l.SoDung, l.Tong));
    }

    /// <summary>Tổng điểm của lượt theo các bài đang có trong đề.</summary>
    public static decimal TongDiem(DeKiemTra de, LuotThi? luot) => de.Bai.Sum(b => DiemBai(b, luot) ?? 0);
}

/// <summary>
/// Kho đề thi và lượt làm bài, lưu trong thư mục dữ liệu chạy (du-lieu/de-thi hoặc du-lieu-deepcode/de-thi theo thương hiệu):
/// mỗi đề một file, mỗi lượt làm một file; ghi file tạm rồi đổi tên. Đọc ghi an toàn khi nhiều người dùng cùng lúc.
/// </summary>
public sealed partial class DeThiStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    readonly string? _thuMuc;
    readonly ConcurrentDictionary<string, DeKiemTra> _de = new(StringComparer.Ordinal);
    readonly ConcurrentDictionary<(string DeId, Guid UserId), LuotThi> _luot = new();
    readonly Lock _khoa = new();

    /// <param name="thuMuc">Thư mục lưu; null = chỉ giữ trong bộ nhớ (test).</param>
    public DeThiStore(string? thuMuc, ILogger? log = null)
    {
        _thuMuc = thuMuc;
        if (thuMuc is null) return;
        Directory.CreateDirectory(thuMuc);
        foreach (var f in Directory.GetFiles(thuMuc, "*.json"))
        {
            try
            {
                if (JsonSerializer.Deserialize<DeKiemTra>(File.ReadAllText(f), Json) is { } de && IdDung(de.Id)) _de[de.Id] = de;
            }
            catch (Exception e) when (e is JsonException or IOException) { log?.LogWarning("Bỏ qua đề thi {File}: {Loi}", f, e.Message); }
        }
        var lam = Path.Combine(thuMuc, "lam");
        if (!Directory.Exists(lam)) return;
        foreach (var f in Directory.GetFiles(lam, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                if (JsonSerializer.Deserialize<LuotThi>(File.ReadAllText(f), Json) is { } l && IdDung(l.DeId)) _luot[(l.DeId, l.UserId)] = l;
            }
            catch (Exception e) when (e is JsonException or IOException) { log?.LogWarning("Bỏ qua lượt làm {File}: {Loi}", f, e.Message); }
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{0,40}$")]
    private static partial Regex IdHopLe();

    /// <summary>Mã đề hợp lệ (chặn đường dẫn lạ trước khi đụng tới file).</summary>
    public static bool IdDung(string? id) => id is not null && IdHopLe().IsMatch(id);

    public static string TaoId() => "dt" + Guid.NewGuid().ToString("N")[..8];

    public DeKiemTra? Lay(string id) => IdDung(id) ? _de.GetValueOrDefault(id) : null;

    public IReadOnlyList<DeKiemTra> TatCa() => _de.Values.ToList();

    /// <summary>
    /// Sửa đề trong khoá ghi: <paramref name="sua"/> nhận bản đang có (null nếu đề mới) và trả bản mới; trả null hoặc chính bản cũ
    /// thì không ghi gì. Lỗi ném ra trong <paramref name="sua"/> thì không có gì bị ghi.
    /// </summary>
    public DeKiemTra? CapNhat(string id, Func<DeKiemTra?, DeKiemTra?> sua)
    {
        lock (_khoa)
        {
            var cu = _de.GetValueOrDefault(id);
            var moi = sua(cu);
            if (moi is null || ReferenceEquals(moi, cu)) return cu;
            GhiFile(Path.Combine(_thuMuc ?? "", moi.Id + ".json"), moi);
            _de[moi.Id] = moi;
            return moi;
        }
    }

    /// <summary>Xoá đề: file chuyển sang de-thi/da-bo/ (lấy lại được), lượt làm bài vẫn giữ.</summary>
    public bool Xoa(string id)
    {
        lock (_khoa)
        {
            if (!IdDung(id) || !_de.TryRemove(id, out var de)) return false;
            if (_thuMuc is null) return true;
            var boDi = Path.Combine(_thuMuc, "da-bo");
            Directory.CreateDirectory(boDi);
            GhiFile(Path.Combine(boDi, $"{id}-{DateTime.UtcNow:yyyyMMddHHmmss}.json"), de);
            File.Delete(Path.Combine(_thuMuc, id + ".json"));
            return true;
        }
    }

    public LuotThi? LayLuot(string deId, Guid userId) => _luot.GetValueOrDefault((deId, userId));

    public IReadOnlyList<LuotThi> LuotCua(string deId) => _luot.Values.Where(l => l.DeId == deId).ToList();

    public IReadOnlyList<LuotThi> LuotCuaHocSinh(Guid userId) => _luot.Values.Where(l => l.UserId == userId).ToList();

    /// <summary>Sửa lượt làm trong khoá ghi (như <see cref="CapNhat"/>).</summary>
    public LuotThi? CapNhatLuot(string deId, Guid userId, Func<LuotThi?, LuotThi?> sua)
    {
        lock (_khoa)
        {
            var cu = _luot.GetValueOrDefault((deId, userId));
            var moi = sua(cu);
            if (moi is null || ReferenceEquals(moi, cu)) return cu;
            if (_thuMuc is not null)
            {
                var thuMuc = Path.Combine(_thuMuc, "lam", deId);
                Directory.CreateDirectory(thuMuc);
                GhiFile(Path.Combine(thuMuc, userId.ToString("N") + ".json"), moi);
            }
            _luot[(deId, userId)] = moi;
            return moi;
        }
    }

    void GhiFile<T>(string f, T giaTri)
    {
        if (_thuMuc is null) return;
        var tam = f + ".tmp";
        File.WriteAllText(tam, JsonSerializer.Serialize(giaTri, Json));
        File.Move(tam, f, overwrite: true);
    }
}
