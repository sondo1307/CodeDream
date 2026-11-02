using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class DanhGiaService(AppDb db, ThongBaoService thongBao)
{
    public async Task<BaiTapDanhGia> Tao(TaoDanhGiaInput input, NguoiDung user)
    {
        await db.KiemTraLop(user, Guid.Parse(input.LopHocId!));
        var dg = new BaiTapDanhGia
        {
            HocVienId = Guid.Parse(input.HocVienId!),
            LopHocId = Guid.Parse(input.LopHocId!),
            Loai = input.Loai!,
            TieuDe = input.TieuDe ?? "",
            NoiDung = input.NoiDung ?? "",
            Diem = input.Diem,
            Link = input.Link ?? "",
            HanNop = input.HanNop,
            DaNop = false,
        };
        if (user.Id != Guid.Empty) dg.GiaoVienId = user.Id;
        if (!string.IsNullOrEmpty(input.BuoiHocId)) dg.BuoiHocId = Guid.Parse(input.BuoiHocId);
        db.BaiTapDanhGias.Add(dg);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            db.Entry(dg).State = EntityState.Detached;
            throw ApiException.ServerError("Không tạo được đánh giá");
        }
        return dg;
    }

    public async Task<BaiTapDanhGia> LayTheoId(Guid id)
    {
        var dg = await db.BaiTapDanhGias.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy đánh giá");
        await NapHocVienLop([dg]);
        return dg;
    }

    /// <summary>Lọc theo học viên / lớp / loại.</summary>
    public async Task<List<BaiTapDanhGia>> DanhSach(NguoiDung user, string hocVienId, string lopId, string loai)
    {
        var q = db.BaiTapDanhGias.AsNoTracking();
        if (db.LopIds(user) is { } lopIds) q = q.Where(x => lopIds.Contains(x.LopHocId));
        if (hocVienId != "")
        {
            var id = DbLoi.IdLoc(hocVienId, "Không lấy được danh sách");
            q = q.Where(x => x.HocVienId == id);
        }
        if (lopId != "")
        {
            var id = DbLoi.IdLoc(lopId, "Không lấy được danh sách");
            q = q.Where(x => x.LopHocId == id);
        }
        if (loai != "") q = q.Where(x => x.Loai == loai);
        var ds = await q.OrderByDescending(x => x.CreatedAt).ToListAsync();
        await NapHocVienLop(ds);
        return ds;
    }

    private async Task NapHocVienLop(List<BaiTapDanhGia> ds)
    {
        await db.Preload<BaiTapDanhGia, HocVien>(ds, x => x.HocVienId, (x, p) => x.HocVien = p);
        await db.Preload<BaiTapDanhGia, LopHoc>(ds, x => x.LopHocId, (x, p) => x.LopHoc = p);
    }

    public async Task<BaiTapDanhGia> CapNhat(Guid id, CapNhatDanhGiaInput input, NguoiDung user)
    {
        var dg = await db.BaiTapDanhGias.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy đánh giá");
        await db.KiemTraLop(user, dg.LopHocId);
        var co = false;
        if (input.TieuDe is not null) { dg.TieuDe = input.TieuDe; co = true; }
        if (input.NoiDung is not null) { dg.NoiDung = input.NoiDung; co = true; }
        if (input.Diem is not null) { dg.Diem = input.Diem; co = true; }
        if (input.Link is not null) { dg.Link = input.Link; co = true; }
        if (input.HanNop is not null) { dg.HanNop = input.HanNop; co = true; }
        if (input.DaNop is not null)
        {
            dg.DaNop = input.DaNop;
            if (input.DaNop == true) dg.NgayNop = Vn.Now;
            co = true;
        }
        if (co) dg.UpdatedAt = Vn.Now; // GORM luôn đổi updated_at khi có Updates, kể cả giá trị như cũ
        await db.SaveChangesAsync();
        return await LayTheoId(id);
    }

    public async Task Xoa(Guid id, NguoiDung user)
    {
        var dg = await db.BaiTapDanhGias.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy đánh giá");
        await db.KiemTraLop(user, dg.LopHocId);
        db.BaiTapDanhGias.Remove(dg);
        await db.SaveChangesAsync();
    }

    /// <summary>Gửi báo cáo tiến độ cho phụ huynh của học viên (FR-DG-05).</summary>
    public async Task<int> GuiBaoCaoTienDo(BaoCaoTienDoInput input, NguoiDung user)
    {
        var hvId = Guid.Parse(input.HocVienId!);
        if (!await db.HocViens.AnyAsync(x => x.Id == hvId)) throw ApiException.NotFound("Không tìm thấy học viên");
        if (db.LopIds(user) is { } lopIds && !await db.GhiDanhs.AnyAsync(g => g.HocVienId == hvId && lopIds.Contains(g.LopHocId)))
            throw ApiException.Forbidden("Học viên không thuộc lớp bạn phụ trách");
        return await thongBao.GuiChoPhuHuynhCuaHocVien(hvId, LoaiThongBao.TienDo, input.TieuDe!, input.NoiDung!,
            new Dictionary<string, object?> { ["loai"] = "tien_do", ["hoc_vien_id"] = input.HocVienId });
    }
}
