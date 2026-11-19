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

        // Mỗi thao tác (mã thao tác) là một mục; lọc theo dòng bất kỳ trong thao tác, hiện cả thao tác.
        var tong = await q.Select(x => x.MaThaoTac).Distinct().LongCountAsync();
        var trang = await q.GroupBy(x => x.MaThaoTac).Select(g => new { Ma = g.Key, Cuoi = g.Max(x => x.Stt) })
            .OrderByDescending(x => x.Cuoi).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        var mas = trang.Select(x => x.Ma).ToList();
        var rows = await db.NhatKyThaoTacs.AsNoTracking().Where(x => mas.Contains(x.MaThaoTac)).OrderBy(x => x.Stt).ToListAsync();
        var dong = rows.Select(x => new NhatKyDong
        {
            Id = x.Id, Stt = x.Stt, CreatedAt = x.CreatedAt, NguoiDungId = x.NguoiDungId, TenNguoi = x.TenNguoi, HanhDong = x.HanhDong,
            Bang = x.Bang, DoiTuongId = x.DoiTuongId, TenDoiTuong = x.TenDoiTuong, DuongDan = x.DuongDan, Ip = x.Ip,
            ThayDoi = DocThayDoi(x.ThayDoi),
        }).ToList();
        var theoMa = rows.Zip(dong).GroupBy(t => t.First.MaThaoTac).ToDictionary(g => g.Key, g => g.ToList());

        var nhom = new List<NhatKyNhom>();
        foreach (var ma in mas)
        {
            if (!theoMa.TryGetValue(ma, out var ds)) continue;
            var dau = ds[0].First;
            var chinh = DongChinh(ds.Select(t => t.Second).ToList(), dau.DuongDan);
            nhom.Add(new NhatKyNhom
            {
                MaThaoTac = ma,
                TenThaoTac = ds.Select(t => t.First.TenThaoTac).FirstOrDefault(t => t is not null) ?? TenThaoTac.TuDuongDan(dau.DuongDan),
                CreatedAt = dau.CreatedAt, NguoiDungId = dau.NguoiDungId, TenNguoi = dau.TenNguoi, DuongDan = dau.DuongDan, Ip = dau.Ip,
                Chinh = chinh,
                KemTheo = ds.Select(t => t.Second).Where(d => d != chinh)
                    .OrderBy(d => d.Bang).ThenBy(d => d.HanhDong).ThenBy(d => d.TenDoiTuong).ThenBy(d => d.Stt).ToList(),
            });
        }
        return new NhatKyTrang { Nhom = nhom, Tong = tong, TenTheoId = await TenCacId(dong) };
    }

    /// <summary>
    /// Dòng chính của một thao tác, chọn ổn định (không phụ thuộc thứ tự ghi trong cùng một lần lưu):
    /// 1) đối tượng có id trong đường dẫn (vd /lop-hoc/{id}/dong-lop); 2) dòng thuộc bảng của tài nguyên trong đường dẫn
    /// (/lop-hoc → lop_hoc); 3) theo thứ tự hành động Tạo → Xoá → Sửa → còn lại, rồi theo Stt.
    /// </summary>
    private static NhatKyDong DongChinh(List<NhatKyDong> ds, string? duongDan)
    {
        if (ds.Count == 1) return ds[0];
        var path = duongDan ?? "";
        var theoId = ds.Where(d => d.DoiTuongId != Guid.Empty && path.Contains(d.DoiTuongId.ToString(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.Stt).FirstOrDefault();
        if (theoId is not null) return theoId;
        var phan = path.Split(' ').LastOrDefault()?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];
        var taiNguyen = phan.Length > 2 && phan[0] == "api" ? phan[2].Replace('-', '_') : null;
        int UuTien(NhatKyDong d) => d.HanhDong switch { "tao" => 0, "xoa" => 1, "sua" => 2, _ => 3 };
        return ds.OrderBy(d => d.Bang == taiNguyen ? 0 : 1).ThenBy(UuTien).ThenBy(d => d.Stt).First();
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
