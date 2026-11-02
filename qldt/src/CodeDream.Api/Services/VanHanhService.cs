using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class VanHanhService(AppDb db)
{
    private const string Khac = "Khác";

    /// <summary>Tổng hợp vận hành của tháng. Admin xem toàn trung tâm; Quản lý chỉ các lớp mình phụ trách.</summary>
    public async Task<BaoCaoVanHanh> BaoCao(DateTimeOffset tu, DateTimeOffset den, NguoiDung user)
    {
        var lopIds = db.LopIds(user);
        var qLop = db.LopHocs.AsNoTracking();
        if (lopIds is not null) qLop = qLop.Where(l => lopIds.Contains(l.Id));
        var lops = await qLop.Select(l => new { l.Id, l.GiaoVienId, l.TroGiangId, l.CoSoId, l.HinhThuc, l.Phong }).ToListAsync();
        var lopTheoId = lops.ToDictionary(l => l.Id);

        // Chỉ tính buổi của lớp còn tồn tại và trong phạm vi.
        var buois = (await db.BuoiHocs.AsNoTracking().Where(b => b.NgayGio >= tu && b.NgayGio < den)
                .Select(b => new { b.Id, b.LopHocId, b.TrangThai, b.ThoiLuong, b.Phong, b.GiaoVienThayId, b.NgayGioGoc, b.LyDoNghi, b.TinhTrang, b.LaBasicAdv, b.GvRaDeId, b.TienHoTro })
                .ToListAsync())
            .Where(b => lopTheoId.ContainsKey(b.LopHocId))
            .Select(b => new { Buoi = b, Hieu = TinhTrangBuoi.Hieu(b.TinhTrang, b.TrangThai, b.LyDoNghi, b.GiaoVienThayId, b.NgayGioGoc) })
            .ToList();
        var buoiIds = buois.Select(x => x.Buoi.Id).ToList();
        var nguoiDayCuaBuoi = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId))
                .Select(x => new { x.BuoiHocId, x.NguoiDungId }).ToListAsync())
            .ToLookup(x => x.BuoiHocId, x => x.NguoiDungId);

        var dong = new Dictionary<Guid, VanHanhGiaoVien>();
        VanHanhGiaoVien Dong(Guid id)
        {
            if (!dong.TryGetValue(id, out var d)) dong[id] = d = new VanHanhGiaoVien { GiaoVienId = id.ToString() };
            return d;
        }

        var coDay = buois.Where(x => !TinhTrangBuoi.LaNghi(x.Hieu)).ToList();
        foreach (var x in coDay)
        {
            var b = x.Buoi;
            var lop = lopTheoId[b.LopHocId];
            var gio = (b.ThoiLuong ?? 90) / 60.0;
            // Mỗi người dạy được tính đủ giờ của buổi, không chia. Một người giữ hai vai chỉ tính một lần.
            var nguois = nguoiDayCuaBuoi.Contains(b.Id)
                ? nguoiDayCuaBuoi[b.Id].Distinct().ToList()
                : new[] { b.GiaoVienThayId ?? lop.GiaoVienId, lop.TroGiangId }.OfType<Guid>().Distinct().ToList();
            foreach (var n in nguois)
            {
                var d = Dong(n);
                d.BuoiTheoTkb++;
                d.GioTheoTkb += gio;
                if (b.LaBasicAdv == true) d.GioBasicAdvOnThi += gio;
                d.TienHoTro += b.TienHoTro ?? 0;
                if (x.Hieu == TinhTrangBuoi.ThayDoiGv) d.DayThay++;
            }
            // Người ra đề có thể không dạy buổi đó.
            if (b.GvRaDeId is { } raDe) Dong(raDe).GioTuRaDe += gio;
        }

        var coTatCa = lopIds is null;
        var lois = await db.LoiGiamSats.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay < den)
            .Select(x => new { x.NguoiDungId, x.TruGioDay, x.TruGioTichLuy, x.TienPhat }).ToListAsync();

        // Admin thấy đủ giáo viên, trợ giảng đang hoạt động và mọi người có số liệu trong tháng.
        var ids = dong.Keys.Concat(coTatCa ? lois.Select(x => x.NguoiDungId) : []).Distinct().ToList();
        var nguoiDungs = await db.NguoiDungs.AsNoTracking()
            .Where(u => ids.Contains(u.Id) || (coTatCa && u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)))
            .Select(u => new { u.Id, u.HoTen, u.MaNhanVien, u.PhongBan, u.ChucVu, VaiTros = u.VaiTros!.Select(v => v.Ma).ToList() })
            .ToListAsync();
        foreach (var g in nguoiDungs)
        {
            var d = Dong(g.Id);
            d.HoTen = g.HoTen;
            d.MaNv = g.MaNhanVien ?? "";
            d.PhongBan = g.PhongBan ?? "";
            d.ChucVu = g.ChucVu ?? "";
            d.VaiTro = g.VaiTros.Contains(Roles.GiaoVien) ? Roles.GiaoVien : g.VaiTros.Contains(Roles.TroGiang) ? Roles.TroGiang : "";
        }

        // Lỗi giám sát chỉ tính cho những người có mặt trong báo cáo.
        var hienThi = nguoiDungs.Select(g => g.Id).ToHashSet();
        foreach (var x in lois.Where(x => hienThi.Contains(x.NguoiDungId)))
        {
            var d = Dong(x.NguoiDungId);
            d.SoLoi++;
            d.TruGioDay += (double)x.TruGioDay;
            d.TruGioTichLuy += (double)x.TruGioTichLuy;
            d.TienPhat += x.TienPhat;
        }
        foreach (var d in dong.Values)
        {
            d.GioThucTe = d.GioTheoTkb - d.TruGioDay;
            d.GioTichLuy = d.GioThucTe - d.TruGioTichLuy;
        }

        int Dem(params string[] tinhTrang) => buois.Count(x => tinhTrang.Contains(x.Hieu));
        return new BaoCaoVanHanh
        {
            Thang = GoCompat.ThangStr(tu),
            TongBuoi = buois.Count,
            BuoiHuy = buois.Count(x => x.Buoi.TrangThai == BuoiStatus.Huy),
            NghiLe = Dem(TinhTrangBuoi.NghiLe),
            Nghi1Buoi = Dem(TinhTrangBuoi.Nghi1Buoi),
            LopKetThuc = Dem(TinhTrangBuoi.LopKetThuc),
            ThayDoiGv = Dem(TinhTrangBuoi.ThayDoiGv),
            ThayDoiLich = Dem(TinhTrangBuoi.ThayDoiGio, TinhTrangBuoi.ThayDoiLich),
            LichBoSung = Dem(TinhTrangBuoi.LichBoSung),
            TheoCoSo = await TheoCoSo(buois.Select(x => lopTheoId[x.Buoi.LopHocId].CoSoId).ToList(), coTatCa),
            TheoPhong = coDay
                .GroupBy(x => lopTheoId[x.Buoi.LopHocId].HinhThuc == HinhThuc.Online ? "Online"
                    : !string.IsNullOrEmpty(x.Buoi.Phong) ? x.Buoi.Phong
                    : !string.IsNullOrEmpty(lopTheoId[x.Buoi.LopHocId].Phong) ? lopTheoId[x.Buoi.LopHocId].Phong! : "Chưa xếp phòng")
                .Select(g => new VanHanhTheoPhong { Phong = g.Key, SoBuoi = g.Count() })
                .OrderByDescending(p => p.SoBuoi).ThenBy(p => p.Phong).ToList(),
            // Bỏ người đã xóa (không còn tên) nhưng vẫn có buổi cũ.
            GiaoViens = dong.Values.Where(d => d.HoTen != "").OrderBy(d => d.HoTen).ToList(),
        };
    }

    /// <summary>Số buổi theo cơ sở; lớp chưa gán cơ sở vào "Khác". Admin thấy đủ cơ sở đang hoạt động kể cả 0 buổi.</summary>
    private async Task<List<VanHanhTheoCoSo>> TheoCoSo(List<Guid?> coSoCuaBuoi, bool coTatCa)
    {
        var coSos = await db.CoSos.AsNoTracking().OrderBy(c => c.Ten).ToListAsync();
        var biet = coSos.Select(c => c.Id).ToHashSet();
        var dem = coSoCuaBuoi.Where(id => id is { } g && biet.Contains(g)).GroupBy(id => id!.Value).ToDictionary(g => g.Key, g => g.Count());
        var ds = coSos
            .Where(c => dem.ContainsKey(c.Id) || (coTatCa && c.KichHoat == true))
            .Select(c => new VanHanhTheoCoSo { Ma = c.Ma, Ten = c.Ten, SoBuoi = dem.GetValueOrDefault(c.Id) })
            .ToList();
        var khac = coSoCuaBuoi.Count - dem.Values.Sum();
        // Nếu trung tâm có cơ sở tên "Khác" thì gộp buổi của lớp chưa gán vào đó, không tách hai dòng.
        if (ds.FirstOrDefault(c => c.Ten == Khac || c.Ma == Khac) is { } dongKhac)
        {
            dongKhac.SoBuoi += khac;
            ds.Remove(dongKhac);
            ds.Add(dongKhac);
        }
        else if (coTatCa || khac > 0)
        {
            ds.Add(new VanHanhTheoCoSo { Ten = Khac, SoBuoi = khac });
        }
        return ds;
    }
}
