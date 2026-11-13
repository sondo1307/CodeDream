using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Tra nhanh giáo viên còn trống ở một khung giờ lặp theo tuần (vd T2, T4 18:00–19:30 trong 8 tuần tới)
/// để xếp lớp mới. Bận = có buổi học trùng giờ (dạy chính, dạy thay hoặc dạy kèm), hoặc lớp sắp mở/đang học
/// có lịch tuần trùng mà chưa sinh buổi trong khoảng tra.
/// </summary>
public class LichTrongService(AppDb db)
{
    public const int SoTuanToiDa = 26;

    public async Task<KetQuaLichTrong> Tim(List<int> thus, int bdPhut, int ktPhut, DateOnly tuNgay, int soTuan)
    {
        if (thus.Count == 0 || thus.Any(t => t is < 1 or > 7)) throw ApiException.BadRequest("Chọn ít nhất một thứ (2 → CN)");
        if (ktPhut <= bdPhut) throw ApiException.BadRequest("Giờ kết thúc phải sau giờ bắt đầu");
        if (soTuan is < 1 or > SoTuanToiDa) throw ApiException.BadRequest($"Số tuần từ 1 đến {SoTuanToiDa}");
        thus = thus.Distinct().Order().ToList();

        var denNgay = tuNgay.AddDays(soTuan * 7);
        var tu = Vn.Date(tuNgay.Year, tuNgay.Month, tuNgay.Day);
        var den = Vn.Date(denNgay.Year, denNgay.Month, denNgay.Day);

        // Buổi trong khoảng (bỏ buổi hủy), kèm lớp để biết GV chính.
        var buois = await db.BuoiHocs.AsNoTracking()
            .Where(b => b.TrangThai != BuoiStatus.Huy && b.NgayGio >= tu && b.NgayGio < den)
            .Join(db.LopHocs, b => b.LopHocId, l => l.Id, (b, l) => new
            {
                b.Id, b.NgayGio, b.ThoiLuong, b.Phong, b.LopHocId, b.GiaoVienThayId, l.GiaoVienId, TenLop = l.Ten, Mau = l.KhoaHoc!.Mau,
            })
            .ToListAsync();
        var buoiIds = buois.Select(b => b.Id).ToList();
        var gvKem = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId))
            .Select(x => new { x.BuoiHocId, x.NguoiDungId }).ToListAsync()).ToLookup(x => x.BuoiHocId, x => x.NguoiDungId);

        var giaoViens = await db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien))
            .OrderBy(u => u.HoTen)
            .Select(u => new { u.Id, u.HoTen, u.SoDienThoai, u.BacGiaoVienId })
            .ToListAsync();
        var bacs = await db.BacGiaoViens.AsNoTracking().ToDictionaryAsync(b => b.Id, b => b.Ten);

        // Trùng theo (người, lớp, thứ, giờ) để gộp nhiều tuần thành một dòng "n buổi".
        var trungGv = new Dictionary<Guid, Dictionary<(Guid Lop, int Thu, string Gio), TrungLich>>();
        var trungPhong = new Dictionary<string, Dictionary<(Guid Lop, int Thu, string Gio), TrungLich>>(StringComparer.OrdinalIgnoreCase);
        var soBuoiDay = new Dictionary<Guid, int>();
        var lopCoBuoi = new HashSet<Guid>();

        static TrungLich Gop(Dictionary<(Guid, int, string), TrungLich> d, Guid lop, string ten, string? mau, int thu, string gio, string? phong)
        {
            if (!d.TryGetValue((lop, thu, gio), out var t))
                d[(lop, thu, gio)] = t = new TrungLich { LopHocId = lop, TenLop = ten, KhoaHocMau = mau, Thu = thu, Gio = gio, Phong = phong };
            return t;
        }

        foreach (var b in buois)
        {
            lopCoBuoi.Add(b.LopHocId);
            var nguoi = new HashSet<Guid>();
            if ((b.GiaoVienThayId ?? b.GiaoVienId) is { } chinh) nguoi.Add(chinh);
            foreach (var k in gvKem[b.Id]) nguoi.Add(k);
            foreach (var n in nguoi) soBuoiDay[n] = soBuoiDay.GetValueOrDefault(n) + 1;

            var t = b.NgayGio.ToOffset(Vn.Offset);
            var thu = ThuSrs(t.DayOfWeek);
            if (!thus.Contains(thu)) continue;
            var bd = t.Hour * 60 + t.Minute;
            var kt = bd + (b.ThoiLuong ?? 90);
            if (!(bd < ktPhut && bdPhut < kt)) continue;

            var gio = $"{Gio(bd)}–{Gio(kt)}";
            foreach (var n in nguoi)
            {
                if (!trungGv.TryGetValue(n, out var d)) trungGv[n] = d = [];
                Gop(d, b.LopHocId, b.TenLop, b.Mau, thu, gio, b.Phong).SoBuoi++;
            }
            if (!string.IsNullOrWhiteSpace(b.Phong))
            {
                if (!trungPhong.TryGetValue(b.Phong.Trim(), out var d)) trungPhong[b.Phong.Trim()] = d = [];
                Gop(d, b.LopHocId, b.TenLop, b.Mau, thu, gio, b.Phong).SoBuoi++;
            }
        }

        // Lớp chưa sinh buổi trong khoảng: xét theo lịch lặp tuần.
        var lops = await db.LopHocs.AsNoTracking()
            .Where(l => (l.TrangThai == LopStatus.SapMo || l.TrangThai == LopStatus.DangHoc) && l.Lich != null)
            .Where(l => (l.NgayBatDau == null || l.NgayBatDau < den) && (l.NgayKetThuc == null || l.NgayKetThuc >= tu))
            .Select(l => new { l.Id, l.Ten, l.GiaoVienId, l.Phong, l.Lich, Mau = l.KhoaHoc!.Mau })
            .ToListAsync();
        foreach (var l in lops.Where(l => !lopCoBuoi.Contains(l.Id)))
        {
            foreach (var k in l.Lich!)
            {
                if (!thus.Contains(k.Thu) || !Phut(k.GioBatDau, out var bd)) continue;
                var kt = Phut(k.GioKetThuc, out var x) && x > bd ? x : bd + 90;
                if (!(bd < ktPhut && bdPhut < kt)) continue;
                var gio = $"{Gio(bd)}–{Gio(kt)}";
                if (l.GiaoVienId is { } gv)
                {
                    if (!trungGv.TryGetValue(gv, out var d)) trungGv[gv] = d = [];
                    Gop(d, l.Id, l.Ten, l.Mau, k.Thu, gio, l.Phong);
                }
                if (!string.IsNullOrWhiteSpace(l.Phong))
                {
                    if (!trungPhong.TryGetValue(l.Phong.Trim(), out var d)) trungPhong[l.Phong.Trim()] = d = [];
                    Gop(d, l.Id, l.Ten, l.Mau, k.Thu, gio, l.Phong);
                }
            }
        }

        var soLop = await db.LopHocs.AsNoTracking()
            .Where(l => (l.TrangThai == LopStatus.SapMo || l.TrangThai == LopStatus.DangHoc) && l.GiaoVienId != null)
            .GroupBy(l => l.GiaoVienId!.Value).Select(g => new { g.Key, N = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.N);

        static List<TrungLich> Sap(Dictionary<(Guid, int, string), TrungLich>? d) =>
            d is null ? [] : d.Values.OrderBy(t => t.Thu).ThenBy(t => t.Gio, StringComparer.Ordinal).ThenBy(t => t.TenLop).ToList();

        var kq = new KetQuaLichTrong
        {
            Thu = thus, GioBatDau = Gio(bdPhut), GioKetThuc = Gio(ktPhut), TuNgay = tuNgay, DenNgay = denNgay.AddDays(-1),
            GiaoViens = giaoViens.Select(g => new GvTrong
            {
                Id = g.Id, HoTen = g.HoTen, SoDienThoai = g.SoDienThoai,
                Bac = g.BacGiaoVienId is { } b ? bacs.GetValueOrDefault(b) : null,
                SoLopDangDay = soLop.GetValueOrDefault(g.Id),
                BuoiMoiTuan = Math.Round(soBuoiDay.GetValueOrDefault(g.Id) / (double)soTuan, 1),
                Trung = Sap(trungGv.GetValueOrDefault(g.Id)),
            })
            // Trống trước, rồi ít trùng, rồi ít tải.
            .OrderBy(g => g.Trung.Count).ThenBy(g => g.BuoiMoiTuan).ThenBy(g => g.HoTen).ToList(),
            PhongBan = trungPhong.Select(p => new PhongBan { Phong = p.Key, Lops = Sap(p.Value) }).OrderBy(p => p.Phong).ToList(),
        };
        return kq;
    }

    /// <summary>DayOfWeek (CN=0) → quy ước SRS 1=T2..7=CN.</summary>
    private static int ThuSrs(DayOfWeek d) => d == DayOfWeek.Sunday ? 7 : (int)d;

    private static string Gio(int phut) => $"{phut / 60:00}:{phut % 60:00}";

    public static bool Phut(string? s, out int phut)
    {
        phut = 0;
        var p = (s ?? "").Trim().Split(':');
        if (p.Length < 2 || !int.TryParse(p[0], out var h) || !int.TryParse(p[1], out var m) || h is < 0 or > 23 || m is < 0 or > 59) return false;
        phut = h * 60 + m;
        return true;
    }
}
