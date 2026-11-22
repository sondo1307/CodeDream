using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using CodeDream.HocCode.AI;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.TroGiang;

/// <summary>Các trường nhỏ của một phiên (không gồm tin nhắn). Ghi xuống file mỗi khi đổi.</summary>
public sealed record TrangThaiPhien(
    int SoLanGoiYThem,
    string? MaBaiNop,
    DateTimeOffset? LanGoiYThemCuoi,
    int SoLanSoanSan,
    string? LoaiLoiSoanSan,
    string? MaCodeSoanSan,
    DateTimeOffset? LanSoanSanCuoi,
    string? MaKetQuaPhanTich,
    string? MaCodePhanTich,
    string? PhanTichCuoi,
    int SoLuotPhanTich);

/// <summary>Cách hiện một câu của Robo trong khung chat (nhãn bậc, soạn sẵn, thời gian...).</summary>
public sealed record TinHienThi(
    int Bac,
    string NhaCungCap,
    bool SoanSan,
    bool TuBoNho,
    bool CheDoThu,
    bool ChuyenGiaoVien,
    bool PhanTich,
    ThoiGianTraLoi? ThoiGian);

/// <summary>Một tin trong khung chat đã lưu: của học sinh (Hien = null) hoặc của Robo.</summary>
public sealed record TinDaLuu(bool LaHocSinh, string NoiDung, DateTimeOffset Luc, TinHienThi? Hien);

/// <summary>Trạng thái một phiên chat: một học viên, một bài. Giữ trong bộ nhớ và ghi xuống file qua <see cref="PhienStore"/>.</summary>
public sealed class Phien
{
    public required string BaiId { get; init; }
    /// <summary>Hội thoại gửi kèm cho model (xoá khi học sinh nộp code mới).</summary>
    public List<TinNhan> LichSu { get; } = [];
    /// <summary>Mọi tin đã hiện trong khung chat, để mở lại bài vẫn thấy.</summary>
    public List<TinDaLuu> DaHien { get; } = [];
    public int SoLanGoiYThem { get; set; }
    public string? MaBaiNop { get; set; }
    public DateTimeOffset? LanGoiYThemCuoi { get; set; }
    // Nút "Gợi ý" (soạn sẵn): bậc giữ qua các lần sửa code, chỉ reset khi đổi loại lỗi.
    public int SoLanSoanSan { get; set; }
    public string? LoaiLoiSoanSan { get; set; }
    public string? MaCodeSoanSan { get; set; }
    public DateTimeOffset? LanSoanSanCuoi { get; set; }
    // Nút "Phân tích lỗi sai": lần phân tích gần nhất. Kết quả chạy (ngôn ngữ + kết quả chấm + thông báo lỗi)
    // y hệt lần trước thì trả lại phân tích cũ, không gọi model.
    public string? MaKetQuaPhanTich { get; set; }
    public string? MaCodePhanTich { get; set; }
    public string? PhanTichCuoi { get; set; }
    /// <summary>Số lần phân tích mới đã dùng ở bài này (giới hạn SoLanPhanTichMoiBai).</summary>
    public int SoLuotPhanTich { get; set; }
    public Lock Khoa { get; } = new();

    public TrangThaiPhien ChupLai() => new(SoLanGoiYThem, MaBaiNop, LanGoiYThemCuoi, SoLanSoanSan, LoaiLoiSoanSan,
        MaCodeSoanSan, LanSoanSanCuoi, MaKetQuaPhanTich, MaCodePhanTich, PhanTichCuoi, SoLuotPhanTich);

    public void ApDung(TrangThaiPhien t)
    {
        SoLanGoiYThem = t.SoLanGoiYThem; MaBaiNop = t.MaBaiNop; LanGoiYThemCuoi = t.LanGoiYThemCuoi;
        SoLanSoanSan = t.SoLanSoanSan; LoaiLoiSoanSan = t.LoaiLoiSoanSan; MaCodeSoanSan = t.MaCodeSoanSan; LanSoanSanCuoi = t.LanSoanSanCuoi;
        MaKetQuaPhanTich = t.MaKetQuaPhanTich; MaCodePhanTich = t.MaCodePhanTich; PhanTichCuoi = t.PhanTichCuoi;
        SoLuotPhanTich = t.SoLuotPhanTich;
    }
}

/// <summary>Một dòng trong file phiên của học viên.</summary>
/// <param name="Loai">tin | xoa-lich-su | trang-thai | han-muc</param>
public sealed record SuKienPhien(
    string Loai,
    DateTimeOffset Luc,
    string? BaiId = null,
    TinDaLuu? Tin = null,
    bool? VaoLichSu = null,       // tin này nằm trong hội thoại gửi cho model
    TrangThaiPhien? TrangThai = null,
    int? Them = null);            // han-muc: +1 khi hỏi, -1 khi hoàn lại (lỗi phía nhà cung cấp)

/// <summary>
/// Phiên chat và hạn mức câu hỏi của học viên. Giống bài nộp: mỗi học viên một file JSON Lines
/// (du-lieu/phien/&lt;mã học viên&gt;.jsonl), mọi thay đổi ghi thêm một dòng, không ghi đè.
/// Lần đầu học viên hỏi sau khi server chạy lại thì đọc lại file để dựng lại phiên.
/// </summary>
public sealed partial class PhienStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    readonly TimeProvider _clock;
    readonly string? _thuMuc;
    readonly ConcurrentDictionary<string, Phien> _phien = new();
    readonly ConcurrentDictionary<string, int> _demNgay = new();
    readonly ConcurrentDictionary<string, Lock> _khoa = new();
    readonly ConcurrentDictionary<string, bool> _daNap = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public PhienStore(TimeProvider clock, string? thuMuc = null)
    {
        _clock = clock;
        _thuMuc = thuMuc;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    public DateTimeOffset BayGio => _clock.GetUtcNow();

    public Phien LayHoacTao(string hocVienId, string baiId)
    {
        NapNeuCan(hocVienId);
        return _phien.GetOrAdd($"{hocVienId}|{baiId}", _ => new Phien { BaiId = baiId });
    }

    /// <summary>Phiên đã có (không tạo mới), hoặc null.</summary>
    public Phien? Lay(string hocVienId, string baiId)
    {
        NapNeuCan(hocVienId);
        return _phien.GetValueOrDefault($"{hocVienId}|{baiId}");
    }

    /// <summary>Số lần học viên bấm "Phân tích lỗi sai" ở từng bài (kể cả lần Robo nhắc lại phân tích cũ), để thầy cô xem.</summary>
    public IReadOnlyDictionary<string, int> DemPhanTich(string hocVienId)
    {
        NapNeuCan(hocVienId);
        var dau = hocVienId + "|";
        var kq = new Dictionary<string, int>();
        foreach (var (khoa, p) in _phien)
        {
            if (!khoa.StartsWith(dau, StringComparison.Ordinal)) continue;
            int n;
            lock (p.Khoa) n = p.DaHien.Count(t => t.Hien?.PhanTich == true);
            if (n > 0) kq[p.BaiId] = n;
        }
        return kq;
    }

    /// <summary>Ghi thêm một dòng vào file của học viên.</summary>
    public void Ghi(string hocVienId, SuKienPhien s)
    {
        if (File(hocVienId) is not { } f) return;
        lock (_khoa.GetOrAdd(hocVienId, _ => new Lock()))
            BaiNopStore.GhiDong(f, JsonSerializer.Serialize(s, Json));
    }

    /// <summary>Tăng bộ đếm câu hỏi trong ngày; false nếu đã vượt hạn mức. Khoá "hv|…" được ghi xuống file.</summary>
    public bool ConHanMuc(string khoa, int gioiHan)
    {
        var hv = HocVienTuKhoa(khoa);
        if (hv is not null) NapNeuCan(hv);
        var dem = _demNgay.AddOrUpdate($"{Ngay(BayGio)}|{khoa}", 1, (_, c) => c + 1);
        if (hv is not null) Ghi(hv, new SuKienPhien("han-muc", BayGio, Them: 1));
        return dem <= gioiHan;
    }

    public void HoanLai(string khoa)
    {
        var hv = HocVienTuKhoa(khoa);
        if (hv is not null) NapNeuCan(hv);
        _demNgay.AddOrUpdate($"{Ngay(BayGio)}|{khoa}", 0, (_, c) => Math.Max(0, c - 1));
        if (hv is not null) Ghi(hv, new SuKienPhien("han-muc", BayGio, Them: -1));
    }

    static string Ngay(DateTimeOffset luc) => luc.ToUniversalTime().AddHours(7).ToString("yyyy-MM-dd"); // ngày theo giờ Việt Nam
    static string? HocVienTuKhoa(string khoa) => khoa.StartsWith("hv|", StringComparison.Ordinal) ? khoa[3..] : null;

    // Mã học viên là Guid tài khoản hoặc mã cookie; lạ thì băm để tên file luôn an toàn.
    string? File(string hocVienId) => _thuMuc is null ? null : Path.Combine(_thuMuc,
        (TenAnToan().IsMatch(hocVienId) ? hocVienId : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hocVienId)))[..32]) + ".jsonl");

    [GeneratedRegex("^[A-Za-z0-9-]{1,64}$")]
    private static partial Regex TenAnToan();

    /// <summary>Lần đầu gặp học viên: đọc file và dựng lại mọi phiên + bộ đếm câu hỏi hôm nay.</summary>
    void NapNeuCan(string hocVienId)
    {
        if (_daNap.ContainsKey(hocVienId)) return;
        lock (_khoa.GetOrAdd(hocVienId, _ => new Lock()))
        {
            if (_daNap.ContainsKey(hocVienId)) return;
            if (File(hocVienId) is { } f && System.IO.File.Exists(f))
            {
                var homNay = Ngay(BayGio);
                int hoiHomNay = 0;
                foreach (var dong in System.IO.File.ReadLines(f))
                {
                    if (string.IsNullOrWhiteSpace(dong)) continue;
                    SuKienPhien? s;
                    try { s = JsonSerializer.Deserialize<SuKienPhien>(dong, Json); }
                    catch (JsonException) { continue; } // dòng cuối ghi dở khi mất điện: bỏ qua
                    if (s is null) continue;
                    if (s.Loai == "han-muc") { if (Ngay(s.Luc) == homNay) hoiHomNay = Math.Max(0, hoiHomNay + (s.Them ?? 0)); continue; }
                    if (s.BaiId is null) continue;
                    var p = _phien.GetOrAdd($"{hocVienId}|{s.BaiId}", _ => new Phien { BaiId = s.BaiId });
                    switch (s.Loai)
                    {
                        case "tin" when s.Tin is { } t:
                            p.DaHien.Add(t);
                            if (s.VaoLichSu == true) p.LichSu.Add(new TinNhan(t.LaHocSinh, t.NoiDung));
                            break;
                        case "xoa-lich-su":
                            p.LichSu.Clear();
                            break;
                        case "trang-thai" when s.TrangThai is { } tt:
                            p.ApDung(tt);
                            break;
                    }
                }
                if (hoiHomNay > 0) _demNgay[$"{homNay}|hv|{hocVienId}"] = hoiHomNay;
            }
            _daNap[hocVienId] = true;
        }
    }
}
