using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Lỗi giám sát. Admin ghi cho mọi người; Quản lý chỉ cho người dạy/trợ giảng lớp mình quản lý.</summary>
public class GiamSatService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy lỗi giám sát";
    private const string NgoaiPhamVi = "Bạn không phụ trách người này";
    private const decimal TruToiDa = 9999.99m; // numeric(6,2)

    public async Task<List<LoiGiamSatOutput>> DanhSach(NguoiDung user, string nguoiDungId, DateTimeOffset tu, DateTimeOffset den)
    {
        var q = db.LoiGiamSats.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay < den);
        if (nguoiDungId != "")
        {
            if (!Guid.TryParse(nguoiDungId, out var id)) throw ApiException.BadRequest("nguoi_dung_id không hợp lệ");
            await KiemTraPhamVi(user, id);
            q = q.Where(x => x.NguoiDungId == id);
        }
        else if (!user.CoVaiTro(Roles.Admin))
        {
            var uid = user.Id;
            q = q.Where(x => db.LopHocs.Any(l => l.QuanLyId == uid && (l.GiaoVienId == x.NguoiDungId || l.TroGiangId == x.NguoiDungId)));
        }
        var ds = await q.OrderByDescending(x => x.Ngay).ThenByDescending(x => x.CreatedAt).ToListAsync();
        return await Xuat(ds);
    }

    public async Task<LoiGiamSatOutput> Tao(NguoiDung user, TaoLoiGiamSatInput input)
    {
        if (!Guid.TryParse(input.NguoiDungId, out var nguoiId)) throw ApiException.BadRequest("nguoi_dung_id không hợp lệ");
        await KiemTraPhamVi(user, nguoiId);
        if (!await db.NguoiDungs.AnyAsync(u => u.Id == nguoiId && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)))
            throw ApiException.BadRequest("Người này không phải giáo viên hoặc trợ giảng");
        if (input.Ngay is null) throw ApiException.BadRequest("Vui lòng chọn ngày");
        if (string.IsNullOrWhiteSpace(input.NoiDung)) throw ApiException.BadRequest("Vui lòng nhập nội dung lỗi");
        KiemTraTru(input.TruGioDay);
        KiemTraTru(input.TruGioTichLuy);
        DbExtensions.KiemTraTien(input.TienPhat);

        var x = new LoiGiamSat
        {
            NguoiDungId = nguoiId, Ngay = input.Ngay.Value, NoiDung = input.NoiDung.Trim(),
            TruGioDay = input.TruGioDay, TruGioTichLuy = input.TruGioTichLuy, TienPhat = input.TienPhat, NguoiGhiId = user.Id,
        };
        if (!string.IsNullOrEmpty(input.LopHocId)) await GanLop(user, x, input.LopHocId);
        if (!string.IsNullOrEmpty(input.BuoiHocId)) x.BuoiHocId = await BuoiHopLe(user, nguoiId, input.BuoiHocId);
        db.LoiGiamSats.Add(x);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat([x]))[0];
    }

    public async Task<LoiGiamSatOutput> CapNhat(NguoiDung user, Guid id, CapNhatLoiGiamSatInput input)
    {
        var x = await LayTrongPhamVi(user, id);
        if (input.NoiDung is not null)
        {
            if (string.IsNullOrWhiteSpace(input.NoiDung)) throw ApiException.BadRequest("Vui lòng nhập nội dung lỗi");
            x.NoiDung = input.NoiDung.Trim();
        }
        if (input.Ngay is not null) x.Ngay = input.Ngay.Value;
        if (input.TruGioDay is { } gd)
        {
            KiemTraTru(gd);
            x.TruGioDay = gd;
        }
        if (input.TruGioTichLuy is { } tl)
        {
            KiemTraTru(tl);
            x.TruGioTichLuy = tl;
        }
        if (input.TienPhat is { } tp)
        {
            DbExtensions.KiemTraTien(tp);
            x.TienPhat = tp;
        }
        if (input.LopHocId is not null && input.LopHocId != "") await GanLop(user, x, input.LopHocId);
        else if (input.LopHocId == "" && x.LopHocId is not null)
        {
            // Dòng chỉ có tên lớp đã ghi (chưa khớp lớp nào) thì giữ nguyên tên.
            x.LopHocId = null;
            x.TenLop = null;
        }
        if (input.BuoiHocId is not null)
            x.BuoiHocId = input.BuoiHocId == "" ? null : await BuoiHopLe(user, x.NguoiDungId, input.BuoiHocId);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat([x]))[0];
    }

    public async Task Xoa(NguoiDung user, Guid id)
    {
        db.LoiGiamSats.Remove(await LayTrongPhamVi(user, id));
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
    }

    /// <summary>Quản lý chỉ được gắn lớp mình quản lý.</summary>
    private async Task GanLop(NguoiDung user, LoiGiamSat x, string lopHocId)
    {
        if (!Guid.TryParse(lopHocId, out var id)) throw ApiException.BadRequest("lop_hoc_id không hợp lệ");
        var lop = await db.LopHocs.AsNoTracking().Where(l => l.Id == id).Select(l => new { l.Ten, l.QuanLyId }).FirstOrDefaultAsync()
            ?? throw ApiException.BadRequest("Lớp học không tồn tại");
        if (!user.CoVaiTro(Roles.Admin) && lop.QuanLyId != user.Id) throw ApiException.Forbidden("Bạn không phụ trách lớp này");
        x.LopHocId = id;
        x.TenLop = lop.Ten;
    }

    private async Task<LoiGiamSat> LayTrongPhamVi(NguoiDung user, Guid id)
    {
        var x = await db.LoiGiamSats.FirstOrDefaultAsync(l => l.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await KiemTraPhamVi(user, x.NguoiDungId);
        return x;
    }

    private async Task KiemTraPhamVi(NguoiDung user, Guid nguoiId)
    {
        if (user.CoVaiTro(Roles.Admin)) return;
        var uid = user.Id;
        if (!await db.LopHocs.AnyAsync(l => l.QuanLyId == uid && (l.GiaoVienId == nguoiId || l.TroGiangId == nguoiId)))
            throw ApiException.Forbidden(NgoaiPhamVi);
    }

    private static void KiemTraTru(decimal v)
    {
        if (v < 0) throw ApiException.BadRequest("Số giờ trừ không được âm");
        if (v > TruToiDa) throw ApiException.BadRequest("Số giờ trừ quá lớn");
    }

    /// <summary>Buổi gắn với lỗi phải là buổi của người bị ghi; Quản lý chỉ được gắn buổi thuộc lớp mình quản lý.</summary>
    private async Task<Guid> BuoiHopLe(NguoiDung user, Guid nguoiId, string buoiHocId)
    {
        if (!Guid.TryParse(buoiHocId, out var id)) throw ApiException.BadRequest("buoi_hoc_id không hợp lệ");
        var b = await db.BuoiHocs.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.LopHocId, x.GiaoVienThayId }).FirstOrDefaultAsync()
            ?? throw ApiException.BadRequest("Buổi học không tồn tại");
        var lop = await db.LopHocs.AsNoTracking().Where(l => l.Id == b.LopHocId).Select(l => new { l.GiaoVienId, l.TroGiangId, l.QuanLyId }).FirstOrDefaultAsync()
            ?? throw ApiException.BadRequest("Buổi học không tồn tại");
        if (!user.CoVaiTro(Roles.Admin) && lop.QuanLyId != user.Id) throw ApiException.Forbidden("Bạn không phụ trách lớp này");
        if (lop.GiaoVienId != nguoiId && lop.TroGiangId != nguoiId && b.GiaoVienThayId != nguoiId
            && !await db.BuoiHocGiaoViens.AnyAsync(g => g.BuoiHocId == id && g.NguoiDungId == nguoiId))
            throw ApiException.BadRequest("Buổi học này không thuộc người được ghi lỗi");
        return id;
    }

    private async Task<List<LoiGiamSatOutput>> Xuat(List<LoiGiamSat> ds)
    {
        var nguoiIds = ds.Select(x => x.NguoiDungId).Concat(ds.Where(x => x.NguoiGhiId is not null).Select(x => x.NguoiGhiId!.Value)).Distinct().ToList();
        var ten = await db.NguoiDungs.AsNoTracking().Where(u => nguoiIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        var buoiIds = ds.Where(x => x.BuoiHocId is not null).Select(x => x.BuoiHocId!.Value).Distinct().ToList();
        var buois = await db.BuoiHocs.AsNoTracking().Where(b => buoiIds.Contains(b.Id)).Select(b => new { b.Id, b.NgayGio, b.LopHocId }).ToDictionaryAsync(b => b.Id);
        var lopIds = buois.Values.Select(b => b.LopHocId).Concat(ds.Where(x => x.LopHocId is not null).Select(x => x.LopHocId!.Value)).Distinct().ToList();
        var tenLop = await db.LopHocs.AsNoTracking().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, l => l.Ten);
        return ds.Select(x =>
        {
            var b = x.BuoiHocId is { } bid ? buois.GetValueOrDefault(bid) : null;
            return new LoiGiamSatOutput
            {
                Id = x.Id.ToString(), NguoiDungId = x.NguoiDungId.ToString(), HoTen = ten.GetValueOrDefault(x.NguoiDungId, ""),
                BuoiHocId = x.BuoiHocId?.ToString(), LopHocId = x.LopHocId?.ToString(), NgayGioBuoi = b?.NgayGio,
                TenLop = (b is not null ? tenLop.GetValueOrDefault(b.LopHocId)
                    : x.LopHocId is { } lid ? tenLop.GetValueOrDefault(lid) : null) ?? x.TenLop ?? "",
                Ngay = x.Ngay, NoiDung = x.NoiDung, TruGioDay = x.TruGioDay, TruGioTichLuy = x.TruGioTichLuy, TienPhat = x.TienPhat,
                NguoiGhi = x.NguoiGhiId is { } g ? ten.GetValueOrDefault(g, "") : "",
            };
        }).ToList();
    }
}
