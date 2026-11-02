using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Cổng phụ huynh &amp; học sinh (SRS mục 5): PH chỉ thấy con mình, HS thấy chính mình.</summary>
public class CongPhService(AppDb db, DiemDanhService diemDanh, TaiChinhService taiChinh)
{
    private static ApiException KhongCoQuyen() => ApiException.Forbidden("bạn không có quyền xem thông tin học viên này");

    /// <summary>Danh sách hoc_vien_id mà user này được phép xem.</summary>
    private async Task<List<Guid>> IdsConCuaUser(Guid userId)
    {
        // Qua phụ huynh (như Go: không lọc ph.deleted_at).
        var ids = await db.Database.SqlQuery<Guid>($"""
            SELECT hv.id AS "Value"
            FROM hoc_vien hv
            JOIN hocvien_phuhuynh hp ON hp.hoc_vien_id = hv.id
            JOIN phu_huynh ph ON ph.id = hp.phu_huynh_id
            WHERE ph.user_id = {userId} AND hv.deleted_at IS NULL
            """).ToListAsync();
        // Bản thân học sinh (nếu user là tài khoản học sinh).
        var hv = await db.HocViens.AsNoTracking().Where(x => x.UserId == userId).OrderBy(x => x.Id)
            .Select(x => (Guid?)x.Id).FirstOrDefaultAsync();
        if (hv is { } id) ids.Add(id);
        return ids;
    }

    private async Task KiemTraQuyen(Guid userId, Guid hvId)
    {
        if (!(await IdsConCuaUser(userId)).Contains(hvId)) throw KhongCoQuyen();
    }

    /// <summary>Hồ sơ các con (hoặc chính học sinh) — FR-PH-01.</summary>
    public async Task<List<HocVien>> DanhSachCon(Guid userId)
    {
        var ids = await IdsConCuaUser(userId);
        if (ids.Count == 0) return [];
        return await db.HocViens.AsNoTracking().Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    /// <summary>Các buổi học của 1 con trong khoảng ngày (FR-PH-01).</summary>
    public async Task<List<BuoiHoc>> LichCon(Guid userId, Guid hvId, DateTimeOffset? tu, DateTimeOffset? den)
    {
        await KiemTraQuyen(userId, hvId);
        var lopIds = db.GhiDanhs.Where(gd => gd.HocVienId == hvId).Select(gd => gd.LopHocId);
        var q = db.BuoiHocs.AsNoTracking().Where(b => lopIds.Contains(b.LopHocId));
        if (tu is { } t) q = q.Where(b => b.NgayGio >= t);
        if (den is { } d) q = q.Where(b => b.NgayGio <= d);
        var ds = await q.OrderBy(b => b.NgayGio).ToListAsync();
        await db.Preload<BuoiHoc, LopHoc>(ds, x => x.LopHocId, (x, p) => x.LopHoc = p, l => l.Include(v => v.GiaoVien));
        var lops = ds.Where(x => x.LopHoc is not null).Select(x => x.LopHoc!).ToList();
        await db.Preload<LopHoc, KhoaHoc>(lops, x => x.KhoaHocId, (x, p) => x.KhoaHoc = p);
        return ds;
    }

    /// <summary>Lịch sử điểm danh + chuyên cần của 1 con (FR-PH-02).</summary>
    public async Task<DiemDanhConKetQua> DiemDanhCon(Guid userId, Guid hvId)
    {
        await KiemTraQuyen(userId, hvId);
        var ds = await db.DiemDanhs.AsNoTracking().Where(x => x.HocVienId == hvId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
        await db.Preload<DiemDanh, BuoiHoc>(ds, x => x.BuoiHocId, (x, p) => x.BuoiHoc = p);
        var buois = ds.Where(x => x.BuoiHoc is not null).Select(x => x.BuoiHoc!).ToList();
        await db.Preload<BuoiHoc, LopHoc>(buois, x => x.LopHocId, (x, p) => x.LopHoc = p);
        var tk = await diemDanh.ThongKeTheoHocVien(hvId, null);
        return new DiemDanhConKetQua { ChuyenCan = tk, DiemDanh = ds };
    }

    /// <summary>Bài tập/nhận xét/điểm/sản phẩm của con (FR-PH-03).</summary>
    public async Task<List<BaiTapDanhGia>> TienDoCon(Guid userId, Guid hvId)
    {
        await KiemTraQuyen(userId, hvId);
        var ds = await db.BaiTapDanhGias.AsNoTracking().Where(x => x.HocVienId == hvId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
        await db.Preload<BaiTapDanhGia, LopHoc>(ds, x => x.LopHocId, (x, p) => x.LopHoc = p);
        return ds;
    }

    /// <summary>Công nợ học phí của con (FR-PH-04). Không có ghi danh → null (slice nil của Go).</summary>
    public async Task<List<CongNo>?> HocPhiCon(Guid userId, Guid hvId)
    {
        await KiemTraQuyen(userId, hvId);
        var gds = await db.GhiDanhs.AsNoTracking().Where(x => x.HocVienId == hvId).ToListAsync();
        await taiChinh.NapChoCongNo(gds);
        List<CongNo>? ketQua = null;
        foreach (var gd in gds) (ketQua ??= []).Add(await taiChinh.TinhCongNo(gd));
        return ketQua;
    }

    /// <summary>Tạo đơn báo nghỉ/xin phép cho 1 buổi của con (FR-PH-06).</summary>
    public async Task<DonBaoNghi> BaoNghi(Guid userId, Guid hvId, Guid buoiId, string lyDo)
    {
        await KiemTraQuyen(userId, hvId);
        // Handler Go đổi mọi lỗi khác lỗi quyền thành 500 kèm thông điệp.
        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == buoiId)
            ?? throw ApiException.ServerError("buổi học không tồn tại");
        if (!await db.GhiDanhs.AnyAsync(g => g.HocVienId == hvId && g.LopHocId == buoi.LopHocId))
            throw ApiException.BadRequest("Học viên không học lớp của buổi này");
        if (await db.DonBaoNghis.AnyAsync(d => d.HocVienId == hvId && d.BuoiHocId == buoiId
                && (d.TrangThai == BaoNghiStatus.ChoDuyet || d.TrangThai == BaoNghiStatus.DaDuyet)))
            throw ApiException.BadRequest("Buổi này đã có đơn báo nghỉ");
        var don = new DonBaoNghi
        {
            HocVienId = hvId, BuoiHocId = buoiId, LyDo = lyDo,
            TrangThai = BaoNghiStatus.ChoDuyet, NguoiGuiId = userId,
        };
        db.DonBaoNghis.Add(don);
        await db.SaveChangesAsync();
        return don;
    }

    /// <summary>Các đơn báo nghỉ của con, mới nhất trước.</summary>
    public async Task<List<DonBaoNghi>> DanhSachBaoNghi(Guid userId, Guid hvId)
    {
        await KiemTraQuyen(userId, hvId);
        var ds = await db.DonBaoNghis.AsNoTracking().Where(d => d.HocVienId == hvId).OrderByDescending(d => d.CreatedAt).ToListAsync();
        await db.Preload<DonBaoNghi, BuoiHoc>(ds, d => d.BuoiHocId, (d, b) => d.BuoiHoc = b);
        var buois = ds.Select(d => d.BuoiHoc).OfType<BuoiHoc>().ToList();
        await db.Preload<BuoiHoc, LopHoc>(buois, b => b.LopHocId, (b, l) => b.LopHoc = l);
        return ds;
    }
}
