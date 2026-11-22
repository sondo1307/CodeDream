using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class GhiDanhService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy ghi danh";

    /// <summary>Ghi danh học viên vào lớp, kiểm tra sĩ số &amp; trùng (FR-LH-03). Mọi lỗi → 400.</summary>
    public async Task<GhiDanh> Tao(GhiDanhInput input)
    {
        var hvId = Guid.Parse(input.HocVienId);
        var lopId = Guid.Parse(input.LopHocId);

        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId)
            ?? throw ApiException.BadRequest("lớp học không tồn tại");

        if (await db.GhiDanhs.AnyAsync(g => g.HocVienId == hvId && g.LopHocId == lopId))
            throw ApiException.BadRequest("học viên đã ghi danh lớp này");
        // Ghi danh cũ đã bị bỏ khỏi lớp (xoá mềm) vẫn giữ chỗ trong chỉ mục duy nhất: xoá hẳn trước khi ghi lại.
        if (await db.GhiDanhs.IgnoreQueryFilters().FirstOrDefaultAsync(g => g.HocVienId == hvId && g.LopHocId == lopId && g.DeletedAt != null) is { } cu)
            await db.GhiDanhs.IgnoreQueryFilters().Where(g => g.Id == cu.Id).ExecuteDeleteAsync();

        if (lop.SiSoToiDa > 0)
        {
            var siSo = await db.GhiDanhs.CountAsync(g => g.LopHocId == lopId && g.TrangThai == GhiDanhStatus.DangHoc);
            if (siSo >= lop.SiSoToiDa) throw ApiException.BadRequest("lớp đã đủ sĩ số tối đa");
        }

        var gd = new GhiDanh
        {
            Id = Guid.NewGuid(), HocVienId = hvId, LopHocId = lopId, NgayGhiDanh = input.NgayGhiDanh ?? Vn.Now,
            TrangThai = GhiDanhStatus.DangHoc, GhiChu = input.GhiChu ?? "",
        };
        db.GhiDanhs.Add(gd);
        await db.Luu(ApiException.BadRequest);

        // Ghi danh vào lớp nghĩa là học viên (kể cả đang bảo lưu / đã nghỉ hẳn) quay lại học → đang học.
        if (await db.HocViens.FirstOrDefaultAsync(h => h.Id == hvId && h.TrangThai != HocVienStatus.DangHoc) is { } hv)
        {
            hv.TrangThai = HocVienStatus.DangHoc;
            await db.SaveChangesAsync();
        }

        return await LayTheoId(gd.Id);
    }

    public async Task<GhiDanh> LayTheoId(Guid id)
    {
        var gd = await db.GhiDanhs.AsNoTracking().Include(x => x.ThanhToans).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        foreach (var tt in gd.ThanhToans ?? []) tt.GhiDanh = null; // bỏ nav ngược do EF tự gán
        gd.ThanhToans = gd.ThanhToans.Gon();
        gd.HocVien = await db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.Id == gd.HocVienId);
        gd.LopHoc = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == gd.LopHocId);
        if (gd.LopHoc is not null)
            gd.LopHoc.KhoaHoc = await db.KhoaHocs.AsNoTracking().FirstOrDefaultAsync(k => k.Id == gd.LopHoc.KhoaHocId);
        return gd;
    }

    /// <summary>Liệt kê học viên trong một lớp.</summary>
    public async Task<List<GhiDanh>> DanhSachTheoLop(Guid lopId)
    {
        var ds = await db.GhiDanhs.AsNoTracking().Where(g => g.LopHocId == lopId).OrderBy(g => g.CreatedAt).ToListAsync();
        await db.Preload<GhiDanh, HocVien>(ds, g => g.HocVienId, (g, h) => g.HocVien = h);
        return ds;
    }

    /// <summary>Chuyển học viên sang lớp khác (FR-LH-03).</summary>
    public async Task<GhiDanh> ChuyenLop(Guid id, Guid lopMoiId, NguoiDung user)
    {
        var gd = await db.GhiDanhs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await db.KiemTraLop(user, gd.LopHocId);
        var lopMoi = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopMoiId)
            ?? throw ApiException.BadRequest("lớp mới không tồn tại");
        if (lopMoiId != gd.LopHocId && lopMoi.SiSoToiDa > 0)
        {
            var siSo = await db.GhiDanhs.CountAsync(g => g.LopHocId == lopMoiId && g.TrangThai == GhiDanhStatus.DangHoc);
            if (siSo >= lopMoi.SiSoToiDa) throw ApiException.BadRequest("lớp đã đủ sĩ số tối đa");
        }
        gd.LopHocId = lopMoiId;
        gd.UpdatedAt = Vn.Now;
        await db.Luu(ApiException.BadRequest);
        return await LayTheoId(id);
    }

    /// <summary>Bỏ học viên khỏi lớp (ghi nhầm). Có thanh toán học phí thì không cho xoá.</summary>
    public async Task Xoa(Guid id, NguoiDung user)
    {
        var gd = await db.GhiDanhs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await db.KiemTraLop(user, gd.LopHocId);
        if (await db.ThanhToans.AnyAsync(t => t.GhiDanhId == id))
            throw ApiException.BadRequest("Ghi danh này đã có thanh toán học phí nên không bỏ khỏi lớp được. Hãy đổi trạng thái sang Nghỉ.");
        db.GhiDanhs.Remove(gd);
        await db.Luu(_ => ApiException.ServerError("Không xoá được"));
    }

    /// <summary>Đổi trạng thái ghi danh (bảo lưu/nghỉ/hoàn thành) — FR-HV-05.</summary>
    public async Task<GhiDanh> CapNhatTrangThai(Guid id, string trangThai, NguoiDung user)
    {
        if (trangThai is not (GhiDanhStatus.DangHoc or GhiDanhStatus.HoanThanh or GhiDanhStatus.BaoLuu or GhiDanhStatus.Nghi))
            throw ApiException.BadRequest("Trạng thái không hợp lệ");
        var gd = await db.GhiDanhs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await db.KiemTraLop(user, gd.LopHocId);
        gd.TrangThai = trangThai;
        gd.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không cập nhật được"));
        return await LayTheoId(id);
    }
}
