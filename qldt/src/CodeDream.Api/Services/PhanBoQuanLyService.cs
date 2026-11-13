using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Phân bổ lớp cho quản lý: mỗi quản lý phụ trách tối đa N lớp đang hoạt động (sắp mở, đang học).
/// Lớp mới tự giao cho quản lý ít lớp nhất; quản lý có thể chuyển lớp hoặc áp dụng gợi ý chia đều.
/// </summary>
public class PhanBoQuanLyService(AppDb db, ThongBaoService thongBao, ILogger<PhanBoQuanLyService> log)
{
    private static readonly string[] DangHoatDong = [LopStatus.SapMo, LopStatus.DangHoc];

    public async Task<int> SoLopToiDa()
    {
        var v = await db.CauHinhs.AsNoTracking().Where(x => x.Ma == CauHinhMa.SoLopToiDaMoiQl).Select(x => x.GiaTri).FirstOrDefaultAsync();
        return int.TryParse(v, out var n) && n > 0 ? n : CauHinhMa.SoLopToiDaMoiQlMacDinh;
    }

    public async Task DatSoLopToiDa(int soLop)
    {
        if (soLop is < 1 or > 500) throw ApiException.BadRequest("Số lớp tối đa phải từ 1 đến 500");
        var x = await db.CauHinhs.FirstOrDefaultAsync(c => c.Ma == CauHinhMa.SoLopToiDaMoiQl);
        if (x is null) db.CauHinhs.Add(x = new CauHinh { Ma = CauHinhMa.SoLopToiDaMoiQl });
        x.GiaTri = soLop.ToString(CultureInfo.InvariantCulture);
        await db.SaveChangesAsync();
    }

    private Task<List<NguoiDung>> QuanLys() =>
        db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.QuanLy))
            .OrderBy(u => u.HoTen).ToListAsync();

    public async Task<PhanBoQuanLy> Lay()
    {
        var qls = await QuanLys();
        var lops = await db.LopHocs.AsNoTracking().Where(l => DangHoatDong.Contains(l.TrangThai))
            .OrderBy(l => l.Ten)
            .Select(l => new
            {
                l.QuanLyId,
                Lop = new LopPhanBo
                {
                    Id = l.Id, Ten = l.Ten, MaLop = l.MaLop, TrangThai = l.TrangThai,
                    KhoaHoc = l.KhoaHoc!.Ten, KhoaHocMau = l.KhoaHoc!.Mau, GiaoVien = l.GiaoVien!.HoTen,
                },
            }).ToListAsync();
        var theoQl = lops.Where(x => x.QuanLyId is not null).ToLookup(x => x.QuanLyId!.Value, x => x.Lop);
        var toiDa = await SoLopToiDa();
        var ketQua = new PhanBoQuanLy
        {
            SoLopToiDa = toiDa,
            QuanLys = qls.Select(q => new TaiQuanLy { QuanLyId = q.Id, HoTen = q.HoTen, Lops = theoQl[q.Id].ToList() }).ToList(),
            // Lớp của quản lý đã nghỉ/khóa tài khoản cũng coi như chưa có người quản lý.
            ChuaGan = lops.Where(x => x.QuanLyId is not { } id || qls.All(q => q.Id != id)).Select(x => x.Lop).ToList(),
        };
        ketQua.CanThemQl = Math.Max(0, (int)Math.Ceiling(lops.Count / (double)toiDa) - qls.Count);
        return ketQua;
    }

    /// <summary>Quản lý ít lớp đang hoạt động nhất (cùng số thì theo tên); null khi chưa có quản lý nào.</summary>
    public async Task<Guid?> ChonQuanLy()
    {
        var pb = await Lay();
        return pb.QuanLys.OrderBy(q => q.SoLop).ThenBy(q => q.HoTen).Select(q => (Guid?)q.QuanLyId).FirstOrDefault();
    }

    /// <summary>
    /// Gợi ý chia đều với ít lần chuyển nhất: mỗi quản lý nhận phần bằng nhau (chênh nhau tối đa 1 lớp).
    /// Lớp chưa có quản lý được giao trước; thiếu thì lấy bớt từ người đang quá phần, ưu tiên lớp sắp mở.
    /// </summary>
    public async Task<List<ChuyenLopQl>> GoiYChiaDeu()
    {
        var pb = await Lay();
        var n = pb.QuanLys.Count;
        if (n == 0) return [];
        var tong = pb.QuanLys.Sum(q => q.SoLop) + pb.ChuaGan.Count;

        // Phần dư +1 dành cho người đang nhiều lớp nhất để ít phải chuyển.
        var thuTu = pb.QuanLys.OrderByDescending(q => q.SoLop).ThenBy(q => q.HoTen).ToList();
        var muc = thuTu.Select((q, i) => (Ql: q, Muc: tong / n + (i < tong % n ? 1 : 0))).ToList();

        var cho = new List<(LopPhanBo Lop, TaiQuanLy? Tu)>(pb.ChuaGan.Select(l => (l, (TaiQuanLy?)null)));
        foreach (var (ql, m) in muc.Where(x => x.Ql.SoLop > x.Muc))
            cho.AddRange(ql.Lops.OrderBy(l => l.TrangThai == LopStatus.SapMo ? 0 : 1).ThenByDescending(l => l.Ten)
                .Take(ql.SoLop - m).Select(l => (l, (TaiQuanLy?)ql)));

        var ketQua = new List<ChuyenLopQl>();
        var i = 0;
        foreach (var (ql, m) in muc.OrderBy(x => x.Ql.SoLop).ThenBy(x => x.Ql.HoTen))
        {
            for (var thieu = m - ql.SoLop; thieu > 0 && i < cho.Count; thieu--, i++)
            {
                var (lop, tu) = cho[i];
                ketQua.Add(new ChuyenLopQl
                {
                    LopHocId = lop.Id, TenLop = lop.Ten, TuQuanLyId = tu?.QuanLyId, TuTen = tu?.HoTen,
                    DenQuanLyId = ql.QuanLyId, DenTen = ql.HoTen,
                });
            }
        }
        return ketQua;
    }

    /// <summary>Đổi quản lý một lớp (null = bỏ quản lý), báo người nhận và người bàn giao.</summary>
    public async Task GanQuanLy(NguoiDung user, Guid lopId, Guid? quanLyId) =>
        await ApDung(user, [(lopId, quanLyId)]);

    public async Task<int> ApDungChiaDeu(NguoiDung user, List<ChuyenLopQl>? chuyen)
    {
        if (chuyen is not { Count: > 0 }) throw ApiException.BadRequest("Không có lớp nào cần chuyển");
        return await ApDung(user, chuyen.Select(c => (c.LopHocId, (Guid?)c.DenQuanLyId)).ToList());
    }

    private async Task<int> ApDung(NguoiDung user, List<(Guid LopId, Guid? QlId)> ds)
    {
        var qls = (await QuanLys()).ToDictionary(q => q.Id);
        foreach (var (_, ql) in ds)
            if (ql is { } id && !qls.ContainsKey(id)) throw ApiException.BadRequest("Người nhận không phải quản lý đang hoạt động");

        var ids = ds.Select(x => x.LopId).Distinct().ToList();
        var lops = await db.LopHocs.Where(l => ids.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
        if (lops.Count != ids.Count) throw ApiException.NotFound("Không tìm thấy lớp học");

        var doi = new List<(LopHoc Lop, Guid? Cu, Guid? Moi)>();
        foreach (var (lopId, ql) in ds)
        {
            var lop = lops[lopId];
            if (lop.QuanLyId == ql) continue;
            doi.Add((lop, lop.QuanLyId, ql));
            lop.QuanLyId = ql;
            lop.UpdatedAt = Vn.Now;
        }
        await db.SaveChangesAsync();

        foreach (var g in doi.Where(x => x.Moi is not null && x.Moi != user.Id).GroupBy(x => x.Moi!.Value))
            await GuiAnToan(g.Key, "Phân công quản lý lớp",
                $"{user.HoTen} đã giao bạn quản lý {g.Count()} lớp: {string.Join(", ", g.Select(x => x.Lop.Ten))}.");
        foreach (var g in doi.Where(x => x.Cu is not null && x.Cu != user.Id && qls.ContainsKey(x.Cu.Value)).GroupBy(x => x.Cu!.Value))
            await GuiAnToan(g.Key, "Bàn giao lớp cho quản lý khác",
                $"{user.HoTen} đã chuyển {g.Count()} lớp của bạn sang quản lý khác: " +
                string.Join(", ", g.Select(x => $"{x.Lop.Ten} → {(x.Moi is { } m ? qls[m].HoTen : "chưa có quản lý")}")) + ".");
        return doi.Count;
    }

    /// <summary>Báo quản lý được hệ thống tự giao lớp mới.</summary>
    public Task BaoTuDongGiao(Guid quanLyId, string tenLop) =>
        GuiAnToan(quanLyId, "Phân công quản lý lớp", $"Hệ thống đã tự giao bạn quản lý lớp mới {tenLop} (quản lý đang ít lớp nhất).");

    private async Task GuiAnToan(Guid nguoiNhan, string tieuDe, string noiDung)
    {
        try
        {
            await thongBao.Gui(nguoiNhan, LoaiThongBao.Chung, tieuDe, noiDung,
                new Dictionary<string, object?> { ["loai"] = "phan_bo_quan_ly" });
        }
        catch (DbUpdateException e)
        {
            log.LogWarning(e, "Không gửi được thông báo phân bổ quản lý tới {User}", nguoiNhan);
        }
    }
}
