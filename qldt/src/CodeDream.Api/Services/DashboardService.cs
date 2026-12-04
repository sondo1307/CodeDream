using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Services;

public class DashboardService(AppDb db)
{
    /// <summary>
    /// Số liệu tổng quan (FR-BC-01), scope theo vai trò: quản lý/GV chỉ thấy các lớp của mình
    /// (null = toàn trung tâm). SQL giữ nguyên các JOIN của Go, kể cả chỗ không lọc deleted_at.
    /// </summary>
    public async Task<TongQuan> TongQuan(Guid? quanLyId, Guid? giaoVienId)
    {
        var tq = new TongQuan();
        var scopeId = quanLyId ?? giaoVienId;
        var cond = quanLyId is not null ? "lh.quan_ly_id" : "lh.giao_vien_id";

        async Task<T> Q<T>(string sql, params object[] args)
        {
            if (scopeId is { } id)
            {
                sql += $" AND {cond} = {{{args.Length}}}";
                args = [.. args, id];
            }
            return (await db.Database.SqlQueryRaw<T>(sql, args).ToListAsync())[0];
        }

        var now = Vn.Now;
        var dauThang = Vn.DauThang(now);
        var dauNgay = Vn.DauNgay(now);
        var cuoiNgay = dauNgay.AddHours(24);

        tq.LopDangHoc = await Q<long>("""
            SELECT COUNT(*) AS "Value" FROM lop_hoc lh WHERE lh.deleted_at IS NULL AND lh.trang_thai = {0}
            """, LopStatus.DangHoc);

        tq.BuoiHomNay = await Q<long>("""
            SELECT COUNT(*) AS "Value" FROM buoi_hoc bh JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id
            WHERE bh.deleted_at IS NULL AND bh.ngay_gio >= {0} AND bh.ngay_gio < {1}
            """, Utc(dauNgay), Utc(cuoiNgay));

        if (scopeId is not null)
        {
            tq.TongHocVien = await Q<long>("""
                SELECT COUNT(DISTINCT gd.hoc_vien_id) AS "Value" FROM ghi_danh gd JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
                WHERE gd.deleted_at IS NULL
                """);
            tq.HocVienDangHoc = await Q<long>("""
                SELECT COUNT(DISTINCT gd.hoc_vien_id) AS "Value" FROM ghi_danh gd
                JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
                JOIN hoc_vien hv ON hv.id = gd.hoc_vien_id
                WHERE gd.deleted_at IS NULL AND hv.deleted_at IS NULL AND hv.trang_thai = {0}
                """, HocVienStatus.DangHoc);
        }
        else
        {
            tq.TongHocVien = await db.HocViens.LongCountAsync();
            tq.HocVienDangHoc = await db.HocViens.LongCountAsync(x => x.TrangThai == HocVienStatus.DangHoc);
        }

        // Doanh thu tháng (qua ghi_danh -> lớp).
        tq.DoanhThuThang = F(await Q<decimal>("""
            SELECT COALESCE(SUM(tt.so_tien),0) AS "Value" FROM thanh_toan tt
            JOIN ghi_danh gd ON gd.id = tt.ghi_danh_id
            JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
            WHERE tt.ngay >= {0} AND tt.trang_thai = {1}
            """, Utc(dauThang), ThanhToanStatus.DaThanhToan));

        // Tổng công nợ = tổng học phí khóa (ghi danh đang học/bảo lưu) − đã thu ròng.
        var tongHp = F(await Q<decimal>("""
            SELECT COALESCE(SUM(COALESCE(gd.hoc_phi_chot, kh.hoc_phi)),0) AS "Value" FROM ghi_danh gd
            JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
            JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id
            WHERE gd.deleted_at IS NULL AND gd.trang_thai IN ({0}, {1})
            """, GhiDanhStatus.DangHoc, GhiDanhStatus.BaoLuu));
        const string tongTheoTrangThai = """
            SELECT COALESCE(SUM(tt.so_tien),0) AS "Value" FROM thanh_toan tt
            JOIN ghi_danh gd ON gd.id = tt.ghi_danh_id
            JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
            WHERE tt.trang_thai = {0}
            """;
        var daThu = F(await Q<decimal>(tongTheoTrangThai, ThanhToanStatus.DaThanhToan));
        var daHoan = F(await Q<decimal>(tongTheoTrangThai, ThanhToanStatus.Hoan));
        // Tiền bảo lưu chuyển giữa hai lớp: trong phạm vi một quản lý không bù trừ hết nên phải tính.
        var chuyenDen = F(await Q<decimal>(tongTheoTrangThai, ThanhToanStatus.ChuyenDen));
        var chuyenDi = F(await Q<decimal>(tongTheoTrangThai, ThanhToanStatus.ChuyenDi));
        tq.TongCongNo = tongHp - (daThu - daHoan + chuyenDen - chuyenDi);
        if (tq.TongCongNo < 0) tq.TongCongNo = 0;

        // Lead (CRM) — toàn trung tâm (không gắn với lớp).
        if (CodeDream.Shared.TinhNang.Sale)
        {
            tq.LeadMoiThang = await db.Leads.LongCountAsync(x => x.CreatedAt >= dauThang);
            var tongLead = await db.Leads.LongCountAsync();
            var daChot = await db.Leads.LongCountAsync(x => x.TrangThai == LeadStatus.Chot);
            if (tongLead > 0) tq.TyLeChuyenDoi = (double)daChot / tongLead * 100;
        }

        return tq;
    }

    /// <summary>Báo cáo tuyển sinh theo nguồn (FR-BC-03).</summary>
    public async Task<List<TuyenSinhNguon>> TuyenSinhTheoNguon()
    {
        var rows = await db.Database.SqlQuery<TuyenSinhNguon>($"""
            SELECT nguon AS "Nguon", COUNT(*) AS "SoLead",
                   COUNT(*) FILTER (WHERE trang_thai = {LeadStatus.Chot}) AS "DaChot"
            FROM lead WHERE deleted_at IS NULL GROUP BY nguon
            """).ToListAsync();
        foreach (var r in rows) r.Nguon ??= "";
        return rows;
    }
}
