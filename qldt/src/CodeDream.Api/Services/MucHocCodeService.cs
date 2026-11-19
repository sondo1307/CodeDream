using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Ma trận "Quyền học code": khoá học nào được học chương nào trên web học code (repo CodeDream-HocCode, cổng 3100).
/// Danh sách chương lấy từ HocCode (GET /api/tich-hop/qldt/chuong, khoá X-Tich-Hop-Key = TICH_HOP_HOC_CODE_KEY);
/// địa chỉ web học code đặt ở HOC_CODE_URL (mặc định http://localhost:3100).
/// </summary>
public class MucHocCodeService(AppDb db, IHttpClientFactory httpFactory, ILogger<MucHocCodeService> log)
{
    private const int SoMucToiDa = 500, DoDaiIdToiDa = 100, DoDaiGhiChuToiDa = 500;

    // HocCode trả JSON camelCase (tenDayDu, thuTu...): đọc không phân biệt hoa thường là khớp tên thuộc tính C#.
    private static readonly JsonSerializerOptions JsonHocCode = new(JsonSerializerDefaults.Web);

    public async Task<MucHocCodeDto> Lay(CancellationToken ct = default)
    {
        var khoa = await db.KhoaHocs.AsNoTracking().OrderBy(k => k.Ten)
            .Select(k => new KhoaMucHocCode { Id = k.Id, Ten = k.Ten, Mon = k.Mon, KichHoat = k.KichHoat, MucHocCode = k.MucHocCode })
            .ToListAsync(ct);
        var (chuong, loi) = await LayChuong(ct);
        var hvThem = await db.HocViens.AsNoTracking().Where(h => h.MucHocCodeThem != null).ToListAsync(ct);
        hvThem = hvThem.Where(h => h.MucHocCodeThem!.Count > 0).ToList();
        var them = await RutGonHocVien(hvThem, ct);
        return new MucHocCodeDto { Chuong = chuong, LoiHocCode = loi, Khoa = khoa, HocVienThem = them };
    }

    /// <summary>Gọi web học code lấy danh sách chương; lỗi thì trả câu báo tiếng Việt thay vì ném lỗi.</summary>
    private async Task<(List<ChuongHocCode>? Chuong, string? Loi)> LayChuong(CancellationToken ct)
    {
        var khoa = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");
        if (string.IsNullOrWhiteSpace(khoa))
            return (null, "Chưa cấu hình khoá tích hợp web học code (TICH_HOP_HOC_CODE_KEY) nên không lấy được danh sách chương.");
        var goc = Environment.GetEnvironmentVariable("HOC_CODE_URL");
        if (string.IsNullOrWhiteSpace(goc)) goc = "http://localhost:3100";

        try
        {
            var http = httpFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(5);
            using var req = new HttpRequestMessage(HttpMethod.Get, goc.TrimEnd('/') + "/api/tich-hop/qldt/chuong");
            req.Headers.Add("X-Tich-Hop-Key", khoa);
            using var res = await http.SendAsync(req, ct);
            if (!res.IsSuccessStatusCode)
            {
                log.LogWarning("Web học code trả {Status} khi lấy danh sách chương", (int)res.StatusCode);
                return (null, (int)res.StatusCode switch
                {
                    401 => "Web học code từ chối khoá tích hợp (TICH_HOP_HOC_CODE_KEY hai bên chưa giống nhau).",
                    503 => "Web học code chưa bật tích hợp với QLĐT (chưa đặt khoá tích hợp bên web học code).",
                    var s => $"Web học code trả lỗi {s} khi lấy danh sách chương.",
                });
            }
            var ds = await res.Content.ReadFromJsonAsync<List<ChuongHocCode>>(JsonHocCode, ct) ?? [];
            return (ds.Where(c => !string.IsNullOrWhiteSpace(c.Id)).OrderBy(c => c.ThuTu).ToList(), null);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException or UriFormatException)
        {
            if (ct.IsCancellationRequested) throw;
            log.LogWarning(e, "Không kết nối được web học code ({Url})", goc);
            return (null, $"Không kết nối được web học code ({goc}). Hãy bật web học code rồi tải lại trang.");
        }
    }

    /// <summary>Lưu quyền cho các khoá gửi lên (chỉ khoá có trong danh sách mới bị đổi).</summary>
    public async Task Luu(LuuMucHocCodeInput input)
    {
        var ds = input.Khoa ?? [];
        if (ds.Count == 0) return;
        if (ds.Any(k => k is null)) throw ApiException.BadRequest("Dữ liệu khoá học không hợp lệ");
        var ids = ds.Select(k => k.Id).Distinct().ToList();
        if (ids.Count != ds.Count) throw ApiException.BadRequest("Một khoá học bị gửi trùng");
        var khoa = await db.KhoaHocs.Where(k => ids.Contains(k.Id)).ToDictionaryAsync(k => k.Id);
        if (ids.Any(id => !khoa.ContainsKey(id))) throw ApiException.NotFound("Không tìm thấy khóa học");

        foreach (var k in ds) khoa[k.Id].MucHocCode = ChuanMuc(k.MucHocCode, khoa[k.Id].Ten);
        await db.SaveChangesAsync();
    }

    /// <summary>Quyền mở thêm của một học viên (kể cả học viên chưa mở thêm gì).</summary>
    public async Task<HocVienMucHocCodeThem> LayHocVien(Guid id, CancellationToken ct = default)
    {
        var hv = await db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw ApiException.NotFound("Không tìm thấy học viên");
        return (await RutGonHocVien([hv], ct))[0];
    }

    /// <summary>Lưu nhóm bài mở thêm cho một học viên; danh sách rỗng = bỏ mở thêm (xoá cả hạn và ghi chú).</summary>
    public async Task<HocVienMucHocCodeThem> LuuHocVien(Guid id, LuuMucHocCodeHocVienInput input)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(h => h.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy học viên");
        var muc = ChuanMuc(input.MucHocCodeThem ?? [], hv.HoTen, "Học viên") ?? [];
        var ghiChu = string.IsNullOrWhiteSpace(input.GhiChu) ? null : input.GhiChu.Trim();
        if (ghiChu?.Length > DoDaiGhiChuToiDa) throw ApiException.BadRequest($"Ghi chú tối đa {DoDaiGhiChuToiDa} ký tự");

        if (muc.Count == 0)
        {
            hv.MucHocCodeThem = null;
            hv.HanMucHocCodeThem = null;
            hv.GhiChuMucHocCodeThem = null;
        }
        else
        {
            hv.MucHocCodeThem = muc;
            hv.HanMucHocCodeThem = input.Han;
            hv.GhiChuMucHocCodeThem = ghiChu;
        }
        await db.SaveChangesAsync(); // nhật ký thao tác tự ghi qua SaveChanges
        return (await RutGonHocVien([hv], default))[0];
    }

    /// <summary>Ngày hôm nay theo giờ Việt Nam.</summary>
    private static DateOnly HomNay => DateOnly.FromDateTime(Vn.Now.DateTime);

    /// <summary>Mở thêm còn hiệu lực: có nhóm và chưa quá hạn (hạn tính cả ngày cuối).</summary>
    public static bool ConHieuLuc(HocVien hv, DateOnly homNay) =>
        hv.MucHocCodeThem is { Count: > 0 } && (hv.HanMucHocCodeThem is null || hv.HanMucHocCodeThem >= homNay);

    /// <summary>Đổi học viên sang dạng trả API, kèm khoá của các lớp đang học. Giữ thứ tự theo họ tên.</summary>
    private async Task<List<HocVienMucHocCodeThem>> RutGonHocVien(List<HocVien> ds, CancellationToken ct)
    {
        var ids = ds.Select(h => h.Id).ToList();
        var khoaCuaHv = await (
            from g in db.GhiDanhs.AsNoTracking()
            join l in db.LopHocs.AsNoTracking() on g.LopHocId equals l.Id
            join k in db.KhoaHocs.AsNoTracking() on l.KhoaHocId equals k.Id
            where ids.Contains(g.HocVienId) && g.TrangThai == GhiDanhStatus.DangHoc
            select new { g.HocVienId, k.Id, k.Ten }).Distinct().ToListAsync(ct);
        var homNay = HomNay;
        return ds.OrderBy(h => h.HoTen).Select(h => new HocVienMucHocCodeThem
        {
            Id = h.Id,
            HoTen = h.HoTen,
            TrangThai = h.TrangThai,
            Khoa = khoaCuaHv.Where(x => x.HocVienId == h.Id).OrderBy(x => x.Ten)
                .Select(x => new KhoaRutGon { Id = x.Id, Ten = x.Ten }).ToList(),
            MucHocCodeThem = h.MucHocCodeThem ?? [],
            Han = h.HanMucHocCodeThem,
            GhiChu = h.GhiChuMucHocCodeThem,
            HetHan = h.MucHocCodeThem is { Count: > 0 } && h.HanMucHocCodeThem is { } han && han < homNay,
        }).ToList();
    }

    /// <summary>Cắt khoảng trắng, bỏ trùng, kiểm tra độ dài id chương; null giữ nguyên = không giới hạn.</summary>
    private static List<string>? ChuanMuc(List<string>? muc, string tenKhoa, string loai = "Khoá")
    {
        if (muc is null) return null;
        var kq = new List<string>();
        var daCo = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in muc)
        {
            var id = m?.Trim() ?? "";
            if (id.Length is 0 or > DoDaiIdToiDa) throw ApiException.BadRequest($"{loai} {tenKhoa}: mã chương phải dài 1 đến {DoDaiIdToiDa} ký tự");
            if (daCo.Add(id)) kq.Add(id);
        }
        if (kq.Count > SoMucToiDa) throw ApiException.BadRequest($"{loai} {tenKhoa}: tối đa {SoMucToiDa} chương");
        return kq;
    }

    /// <summary>
    /// Chương web học code học sinh được học, theo các khoá của lớp đang học (ghi danh dang_hoc).
    /// Chưa vào lớp nào đang học = rỗng (học viên mới thấy web học code trống); thêm vào lớp nào thì thấy nhóm bài khoá đó mở.
    /// null = không giới hạn: chỉ khi có khoá đang học được tick đủ mọi nhóm (lưu null). Khoá đã xoá thì bỏ qua.
    /// </summary>
    public static async Task<List<string>?> CuaHocSinh(AppDb db, IReadOnlyCollection<Guid> lopIdsDangHoc)
    {
        if (lopIdsDangHoc.Count == 0) return [];
        var khoaIds = await db.LopHocs.AsNoTracking().Where(l => lopIdsDangHoc.Contains(l.Id))
            .Select(l => l.KhoaHocId).Distinct().ToListAsync();
        if (khoaIds.Count == 0) return [];
        var muc = await db.KhoaHocs.AsNoTracking().Where(k => khoaIds.Contains(k.Id))
            .Select(k => new { k.Id, k.MucHocCode }).ToListAsync();
        if (muc.Any(k => k.MucHocCode is null)) return null;
        return muc.SelectMany(k => k.MucHocCode!).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
    }

    /// <summary>
    /// Quyền theo khoá (CuaHocSinh) cộng thêm nhóm mở riêng cho học viên khi còn hạn. Chỉ cộng, không bớt;
    /// quyền theo khoá đã là null (không giới hạn) thì giữ null.
    /// </summary>
    public static async Task<List<string>?> CuaHocSinh(AppDb db, HocVien hv, IReadOnlyCollection<Guid> lopIdsDangHoc)
    {
        var goc = await CuaHocSinh(db, lopIdsDangHoc);
        if (goc is null || !ConHieuLuc(hv, HomNay)) return goc;
        return goc.Concat(hv.MucHocCodeThem!).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
    }
}
