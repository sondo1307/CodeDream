using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public record NhatKyQuery(Guid? NguoiId = null, string Bang = "", string HanhDong = "", Guid? DoiTuongId = null,
    DateTimeOffset? Tu = null, DateTimeOffset? Den = null, string Tim = "");

public class NhatKyService(AppDb db)
{
    public async Task<NhatKyTrang> DanhSach(NhatKyQuery f, PhanTrang p)
    {
        var q = db.NhatKyThaoTacs.AsNoTracking();
        if (f.NguoiId is { } nguoi) q = q.Where(x => x.NguoiDungId == nguoi);
        if (f.Bang != "") q = q.Where(x => x.Bang == f.Bang);
        if (f.HanhDong != "") q = q.Where(x => x.HanhDong == f.HanhDong);
        if (f.DoiTuongId is { } dt) q = q.Where(x => x.DoiTuongId == dt);
        if (f.Tu is { } tu) q = q.Where(x => x.CreatedAt >= tu);
        if (f.Den is { } den) q = q.Where(x => x.CreatedAt < den);
        if (f.Tim != "")
        {
            var mau = "%" + f.Tim.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.TenDoiTuong ?? "", mau) || EF.Functions.ILike(x.TenNguoi ?? "", mau));
        }

        var tong = await q.LongCountAsync();
        var rows = await q.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        var ds = rows.Select(x => new NhatKyDong
        {
            Id = x.Id, CreatedAt = x.CreatedAt, NguoiDungId = x.NguoiDungId, TenNguoi = x.TenNguoi, HanhDong = x.HanhDong,
            Bang = x.Bang, DoiTuongId = x.DoiTuongId, TenDoiTuong = x.TenDoiTuong, DuongDan = x.DuongDan, Ip = x.Ip,
            ThayDoi = DocThayDoi(x.ThayDoi),
        }).ToList();
        return new NhatKyTrang { Ds = ds, Tong = tong, TenTheoId = await TenCacId(ds) };
    }

    private static Dictionary<string, JsonElement[]>? DocThayDoi(string? json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try { return JsonSerializer.Deserialize<Dictionary<string, JsonElement[]>>(json); }
        catch (JsonException) { return null; }
    }

    /// <summary>Đổi các id khóa ngoại trong phần thay đổi (và đối tượng chưa có tên) ra tên dễ đọc.</summary>
    private async Task<Dictionary<Guid, string>> TenCacId(List<NhatKyDong> ds)
    {
        var ids = new HashSet<Guid>();
        foreach (var d in ds)
        {
            if (d.TenDoiTuong is null) ids.Add(d.DoiTuongId);
            if (d.ThayDoi is null) continue;
            foreach (var (cot, gt) in d.ThayDoi)
            {
                if (!cot.EndsWith("_id")) continue;
                foreach (var v in gt)
                    if (v.ValueKind == JsonValueKind.String && Guid.TryParse(v.GetString(), out var g)) ids.Add(g);
            }
        }
        if (ids.Count == 0) return [];
        var map = new Dictionary<Guid, string>();
        void Them(IEnumerable<(Guid Id, string Ten)> xs) { foreach (var (id, ten) in xs) map.TryAdd(id, ten); }

        var ls = ids.ToList();
        Them((await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.HoTen }).ToListAsync()).Select(x => (x.Id, x.HoTen)));
        Them((await db.HocViens.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.HoTen }).ToListAsync()).Select(x => (x.Id, x.HoTen)));
        Them((await db.LopHocs.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.Ten }).ToListAsync()).Select(x => (x.Id, "Lớp " + x.Ten)));
        Them((await db.KhoaHocs.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.Ten }).ToListAsync()).Select(x => (x.Id, x.Ten)));
        Them((await db.CoSos.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.Ten }).ToListAsync()).Select(x => (x.Id, x.Ten)));
        Them((await db.PhuHuynhs.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.HoTen }).ToListAsync()).Select(x => (x.Id, x.HoTen)));
        var buois = await db.BuoiHocs.IgnoreQueryFilters().AsNoTracking().Where(x => ls.Contains(x.Id)).Select(x => new { x.Id, x.NgayGio }).ToListAsync();
        Them(buois.Select(x => (x.Id, "Buổi " + x.NgayGio.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy"))));
        return map;
    }
}
