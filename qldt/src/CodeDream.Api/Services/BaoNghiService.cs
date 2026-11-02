using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Nhân viên duyệt đơn báo nghỉ do phụ huynh gửi từ cổng PH (FR-PH-06).</summary>
public class BaoNghiService(AppDb db, ThongBaoService thongBao, ILogger<BaoNghiService> log)
{
    /// <summary>
    /// Admin thấy mọi đơn; Quản lý chỉ lớp mình quản lý; Giáo viên chỉ lớp mình dạy hoặc buổi mình dạy thay.
    /// Xét từng vai trò thay vì PhamViLop.XemTatCa: PhamViLop coi Sale/Lễ tân là xem tất cả,
    /// nên tài khoản vừa GV vừa Sale sẽ thấy đơn của mọi lớp. Buổi/lớp đã xóa mềm thì ngoài phạm vi.
    /// </summary>
    private IQueryable<DonBaoNghi> TrongPhamVi(IQueryable<DonBaoNghi> q, NguoiDung user)
    {
        if (user.CoVaiTro(Roles.Admin)) return q;
        var uid = user.Id;
        var laQl = user.CoVaiTro(Roles.QuanLy);
        var laGv = user.CoVaiTro(Roles.GiaoVien);
        return q.Where(d => db.BuoiHocs.Any(b => b.Id == d.BuoiHocId && db.LopHocs.Any(l => l.Id == b.LopHocId
            && ((laQl && l.QuanLyId == uid) || (laGv && (l.GiaoVienId == uid || b.GiaoVienThayId == uid))))));
    }

    public async Task<(List<DonBaoNghi> Ds, long Tong)> DanhSach(NguoiDung user, string trangThai, PhanTrang p)
    {
        var q = TrongPhamVi(db.DonBaoNghis.AsNoTracking(), user);
        if (trangThai != "") q = q.Where(d => d.TrangThai == trangThai);
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        await NapQuanHe(ds);
        return (ds, tong);
    }

    private async Task NapQuanHe(List<DonBaoNghi> ds)
    {
        await db.Preload<DonBaoNghi, HocVien>(ds, d => d.HocVienId, (d, p) => d.HocVien = p);
        await db.Preload<DonBaoNghi, BuoiHoc>(ds, d => d.BuoiHocId, (d, p) => d.BuoiHoc = p);
        var buois = ds.Where(d => d.BuoiHoc is not null).Select(d => d.BuoiHoc!).ToList();
        await db.Preload<BuoiHoc, LopHoc>(buois, b => b.LopHocId, (b, p) => b.LopHoc = p);
    }

    public async Task<DonBaoNghi> Duyet(Guid id, bool dongY, NguoiDung user)
    {
        var don = await db.DonBaoNghis.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy đơn báo nghỉ");
        // Xét phạm vi trước trạng thái để người ngoài phạm vi không dò được tình trạng đơn.
        if (!await TrongPhamVi(db.DonBaoNghis.AsNoTracking(), user).AnyAsync(d => d.Id == id))
            throw ApiException.Forbidden("Bạn không có quyền duyệt đơn báo nghỉ này");
        if (don.TrangThai != BaoNghiStatus.ChoDuyet) throw ApiException.BadRequest("Đơn báo nghỉ đã được xử lý");

        if (dongY)
        {
            var lopId = await db.BuoiHocs.AsNoTracking().Where(b => b.Id == don.BuoiHocId).Select(b => (Guid?)b.LopHocId).FirstOrDefaultAsync()
                ?? throw ApiException.BadRequest("Buổi học không còn tồn tại");
            // API gửi đơn không kiểm tra buổi có thuộc lớp của con không; không ghi điểm danh sai lớp.
            if (!await db.GhiDanhs.AnyAsync(g => g.HocVienId == don.HocVienId && g.LopHocId == lopId))
                throw ApiException.BadRequest("Học viên không thuộc lớp của buổi học này");
        }

        var now = Vn.Now;
        var uid = user.Id;
        var trangThai = dongY ? BaoNghiStatus.DaDuyet : BaoNghiStatus.TuChoi;
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            // Cập nhật có điều kiện: hai người duyệt cùng lúc thì chỉ một người thành công.
            var soDong = await db.DonBaoNghis.Where(d => d.Id == id && d.TrangThai == BaoNghiStatus.ChoDuyet).ExecuteUpdateAsync(s => s
                .SetProperty(d => d.TrangThai, trangThai)
                .SetProperty(d => d.NguoiDuyetId, (Guid?)uid)
                .SetProperty(d => d.NgayDuyet, (DateTimeOffset?)now)
                .SetProperty(d => d.UpdatedAt, now));
            if (soDong == 0) throw ApiException.BadRequest("Đơn báo nghỉ đã được xử lý");

            if (dongY)
            {
                var utc = now.ToUniversalTime();
                var ghiChu = string.IsNullOrEmpty(don.LyDo) ? "Báo nghỉ" : "Báo nghỉ: " + don.LyDo;
                // Dòng cũ đã xóa mềm được khôi phục, nếu không trạng thái có phép sẽ không có hiệu lực.
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO diem_danh (id, created_at, updated_at, buoi_hoc_id, hoc_vien_id, trang_thai, ghi_chu)
                    VALUES ({Guid.NewGuid()}, {utc}, {utc}, {don.BuoiHocId}, {don.HocVienId}, {DiemDanhStatus.CoPhep}, {ghiChu})
                    ON CONFLICT (buoi_hoc_id, hoc_vien_id) DO UPDATE SET
                        trang_thai = excluded.trang_thai, ghi_chu = excluded.ghi_chu,
                        gio_vao = NULL, updated_at = excluded.updated_at, deleted_at = NULL
                    """);
            }
            await tx.CommitAsync();
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            log.LogError(e, "Không duyệt được đơn báo nghỉ {Id}", id);
            throw ApiException.ServerError("Không xử lý được đơn báo nghỉ");
        }

        var ketQua = await db.DonBaoNghis.AsNoTracking().FirstAsync(d => d.Id == id);
        await NapQuanHe([ketQua]);
        await BaoNguoiGui(ketQua, dongY);
        return ketQua;
    }

    /// <summary>Báo người gửi đơn, ngoài transaction: lỗi gửi thông báo không làm mất kết quả duyệt.</summary>
    private async Task BaoNguoiGui(DonBaoNghi don, bool dongY)
    {
        var buoi = don.BuoiHoc is { } b ? $"buổi {b.NgayGio:HH:mm dd/MM/yyyy}" : "buổi học";
        var lop = don.BuoiHoc?.LopHoc is { } l ? $" lớp {l.Ten}" : "";
        var ten = don.HocVien?.HoTen ?? "học viên";
        try
        {
            await thongBao.Gui(don.NguoiGuiId, LoaiThongBao.Lich,
                dongY ? "Đơn báo nghỉ đã được duyệt" : "Đơn báo nghỉ bị từ chối",
                $"Đơn báo nghỉ của {ten} cho {buoi}{lop} {(dongY ? "đã được duyệt" : "không được chấp nhận")}.",
                new Dictionary<string, object?> { ["loai"] = "bao_nghi", ["hoc_vien_id"] = don.HocVienId, ["don_id"] = don.Id });
        }
        catch (DbUpdateException e)
        {
            log.LogWarning(e, "Không gửi được thông báo đơn báo nghỉ {Id}", don.Id);
        }
    }
}
