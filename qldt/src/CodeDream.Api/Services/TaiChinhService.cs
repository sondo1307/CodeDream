using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Services;

public class TaiChinhService(AppDb db, ThongBaoService thongBao)
{
    /// <summary>Ghi nhận thu học phí cho một ghi danh (FR-TC-03).</summary>
    public async Task<ThanhToan> GhiNhanThanhToan(GhiNhanThanhToanInput input, Guid nguoiThuId)
    {
        var gdId = Guid.Parse(input.GhiDanhId!);
        if (!await db.GhiDanhs.AnyAsync(x => x.Id == gdId)) throw ApiException.BadRequest("ghi danh không tồn tại");
        var tt = new ThanhToan
        {
            GhiDanhId = gdId,
            SoTien = input.SoTien,
            Ngay = input.Ngay ?? Vn.Now,
            PhuongThuc = input.PhuongThuc!,
            TrangThai = ThanhToanStatus.DaThanhToan,
            MaGiaoDich = input.MaGiaoDich ?? "",
            GhiChu = input.GhiChu ?? "",
        };
        if (nguoiThuId != Guid.Empty) tt.NguoiThuId = nguoiThuId;
        await Luu(tt);
        return tt;
    }

    /// <summary>Ghi nhận hoàn học phí (FR-TC-05).</summary>
    public async Task<ThanhToan> HoanPhi(HoanPhiInput input)
    {
        var gdId = Guid.Parse(input.GhiDanhId!);
        if (input.SoTien <= 0) throw ApiException.BadRequest("Số tiền hoàn phải lớn hơn 0");

        // Khóa dòng ghi danh để hai lần hoàn đồng thời không vượt số đã thu.
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM ghi_danh WHERE id = {gdId} FOR UPDATE");
        var daThu = await TongTheoTrangThai(gdId, ThanhToanStatus.DaThanhToan);
        var daHoan = await TongTheoTrangThai(gdId, ThanhToanStatus.Hoan);
        if (input.SoTien > daThu - daHoan) throw ApiException.BadRequest("Số tiền hoàn vượt quá số đã thu");

        var tt = new ThanhToan
        {
            GhiDanhId = gdId,
            SoTien = input.SoTien,
            Ngay = Vn.Now,
            PhuongThuc = PhuongThucTT.TienMat,
            TrangThai = ThanhToanStatus.Hoan,
            MaGiaoDich = "",
            GhiChu = input.GhiChu ?? "",
        };
        await Luu(tt);
        // Đánh dấu ghi danh bảo lưu.
        var now = Vn.Now;
        await db.GhiDanhs.Where(x => x.Id == gdId).ExecuteUpdateAsync(s => s
            .SetProperty(x => x.TrangThai, GhiDanhStatus.BaoLuu)
            .SetProperty(x => x.UpdatedAt, now));
        await tx.CommitAsync();
        return tt;
    }

    private async Task<decimal> TongTheoTrangThai(Guid ghiDanhId, string trangThai) =>
        await db.ThanhToans.Where(x => x.GhiDanhId == ghiDanhId && x.TrangThai == trangThai).SumAsync(x => (decimal?)x.SoTien) ?? 0;

    // Handler Go trả nguyên lỗi DB (vd. vi phạm khóa ngoại ghi_danh_id) với status 400.
    private async Task Luu(ThanhToan tt)
    {
        db.ThanhToans.Add(tt);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e)
        {
            db.Entry(tt).State = EntityState.Detached;
            throw ApiException.BadRequest(DbLoi.Msg(e));
        }
    }

    /// <summary>Lịch sử thanh toán của 1 ghi danh.</summary>
    public Task<List<ThanhToan>> LichSuThanhToan(Guid ghiDanhId) =>
        db.ThanhToans.AsNoTracking().Where(x => x.GhiDanhId == ghiDanhId).OrderByDescending(x => x.Ngay).ToListAsync();

    /// <summary>Công nợ 1 ghi danh = học phí khóa − (đã thu − đã hoàn).</summary>
    public async Task<CongNo> CongNoGhiDanh(Guid ghiDanhId)
    {
        var gd = await db.GhiDanhs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == ghiDanhId)
            ?? throw ApiException.NotFound("Không tìm thấy ghi danh");
        await NapChoCongNo([gd]);
        return await TinhCongNo(gd);
    }

    /// <summary>Tương đương Preload("HocVien").Preload("LopHoc.KhoaHoc").</summary>
    public async Task NapChoCongNo(List<GhiDanh> gds)
    {
        await db.Preload<GhiDanh, HocVien>(gds, x => x.HocVienId, (x, p) => x.HocVien = p);
        await db.Preload<GhiDanh, LopHoc>(gds, x => x.LopHocId, (x, p) => x.LopHoc = p);
        var lops = gds.Where(x => x.LopHoc is not null).Select(x => x.LopHoc!).ToList();
        await db.Preload<LopHoc, KhoaHoc>(lops, x => x.KhoaHocId, (x, p) => x.KhoaHoc = p);
    }

    public async Task<CongNo> TinhCongNo(GhiDanh gd)
    {
        var hocPhi = F(gd.LopHoc?.KhoaHoc?.HocPhi);
        var daThu = F(await db.ThanhToans.Where(x => x.GhiDanhId == gd.Id && x.TrangThai == ThanhToanStatus.DaThanhToan)
            .SumAsync(x => (decimal?)x.SoTien));
        var daHoan = F(await db.ThanhToans.Where(x => x.GhiDanhId == gd.Id && x.TrangThai == ThanhToanStatus.Hoan)
            .SumAsync(x => (decimal?)x.SoTien));
        return new CongNo
        {
            GhiDanhId = gd.Id,
            HocVienId = gd.HocVienId,
            HocVien = gd.HocVien?.HoTen ?? "",
            LopHoc = gd.LopHoc?.Ten ?? "",
            HocPhi = hocPhi,
            DaThanhToan = daThu,
            DaHoan = daHoan,
            ConNo = hocPhi - (daThu - daHoan),
        };
    }

    /// <summary>
    /// Liệt kê công nợ (FR-TC-04). quanLyId/giaoVienId null = toàn trung tâm; có giá trị = chỉ lớp của người đó.
    /// Không có dòng nào → null (slice nil của Go, JSON null).
    /// </summary>
    public async Task<List<CongNo>?> DanhSachCongNo(bool chiConNo, Guid? quanLyId, Guid? giaoVienId)
    {
        var q = db.GhiDanhs.AsNoTracking().Where(x => x.TrangThai == GhiDanhStatus.DangHoc || x.TrangThai == GhiDanhStatus.BaoLuu);
        // JOIN lop_hoc của Go không lọc deleted_at nên bỏ global filter trong subquery.
        if (quanLyId is { } ql)
            q = q.Where(x => db.LopHocs.IgnoreQueryFilters().Where(l => l.QuanLyId == ql).Select(l => l.Id).Contains(x.LopHocId));
        if (giaoVienId is { } gv)
            q = q.Where(x => db.LopHocs.IgnoreQueryFilters().Where(l => l.GiaoVienId == gv).Select(l => l.Id).Contains(x.LopHocId));
        var gds = await q.ToListAsync();
        await NapChoCongNo(gds);

        List<CongNo>? ketQua = null;
        foreach (var gd in gds)
        {
            var cn = await TinhCongNo(gd);
            if (chiConNo && cn.ConNo <= 0) continue;
            (ketQua ??= []).Add(cn);
        }
        return ketQua;
    }

    /// <summary>Gửi nhắc phí tới phụ huynh các ghi danh còn nợ (FR-TC-04).</summary>
    public async Task<int> NhacPhiTuDong()
    {
        var dem = 0;
        foreach (var cn in await DanhSachCongNo(true, null, null) ?? [])
        {
            var n = await thongBao.GuiChoPhuHuynhCuaHocVien(cn.HocVienId, LoaiThongBao.NhacPhi, "Nhắc học phí",
                $"Lớp {cn.LopHoc} còn nợ học phí {FormatTien(cn.ConNo)}₫. Vui lòng thanh toán giúp trung tâm.",
                new Dictionary<string, object?> { ["loai"] = "nhac_phi", ["ghi_danh_id"] = cn.GhiDanhId.ToString() });
            if (n > 0) dem++;
        }
        return dem;
    }

    public async Task<BaoCaoDoanhThu> DoanhThuTheoKy(DateTimeOffset tu, DateTimeOffset den)
    {
        var bc = new BaoCaoDoanhThu { Tu = tu, Den = den };
        var ky = db.ThanhToans.Where(x => x.Ngay >= tu && x.Ngay <= den);
        bc.TongDoanhThu = F(await ky.Where(x => x.TrangThai == ThanhToanStatus.DaThanhToan).SumAsync(x => (decimal?)x.SoTien));
        bc.TongHoan = F(await ky.Where(x => x.TrangThai == ThanhToanStatus.Hoan).SumAsync(x => (decimal?)x.SoTien));
        bc.SoGiaoDich = await ky.LongCountAsync();
        bc.ThucThu = bc.TongDoanhThu - bc.TongHoan;
        return bc;
    }

    public async Task<TongQuanTaiChinh> TongQuanThang(DateTimeOffset tu, DateTimeOffset den)
    {
        var dt = await DoanhThuTheoKy(tu, den);
        var tq = new TongQuanTaiChinh
        {
            Thang = ThangStr(tu), TongThu = dt.TongDoanhThu, TongHoan = dt.TongHoan,
            ThucThu = dt.ThucThu, SoGiaoDich = dt.SoGiaoDich,
        };

        // Lương GV phải trả = tổng đơn giá của GV hiệu lực trên các buổi đã dạy trong tháng.
        var luong = await db.Database.SqlQuery<decimal>($"""
            SELECT COALESCE(SUM(nd.luong_moi_buoi),0) AS "Value"
            FROM buoi_hoc bh
            JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id
            JOIN nguoi_dung nd ON nd.id = COALESCE(bh.giao_vien_thay_id, lh.giao_vien_id)
            WHERE bh.deleted_at IS NULL AND bh.ngay_gio >= {Utc(tu)} AND bh.ngay_gio < {Utc(den)}
              AND bh.trang_thai IN ({BuoiStatus.DaDay}, {BuoiStatus.DayBu})
            """).ToListAsync();
        tq.TongChiLuong = F(luong[0]);
        tq.SoBuoiDay = await db.BuoiHocs.LongCountAsync(x => x.NgayGio >= tu && x.NgayGio < den
            && (x.TrangThai == BuoiStatus.DaDay || x.TrangThai == BuoiStatus.DayBu));

        tq.TongChi = tq.TongChiLuong;
        tq.LoiNhuan = tq.ThucThu - tq.TongChi;

        // Công nợ phải thu hiện tại (toàn trung tâm).
        var hp = await db.Database.SqlQuery<decimal>($"""
            SELECT COALESCE(SUM(kh.hoc_phi),0) AS "Value"
            FROM ghi_danh gd
            JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
            JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id
            WHERE gd.deleted_at IS NULL AND gd.trang_thai IN ({GhiDanhStatus.DangHoc}, {GhiDanhStatus.BaoLuu})
            """).ToListAsync();
        var daThu = F(await db.ThanhToans.Where(x => x.TrangThai == ThanhToanStatus.DaThanhToan).SumAsync(x => (decimal?)x.SoTien));
        var daHoan = F(await db.ThanhToans.Where(x => x.TrangThai == ThanhToanStatus.Hoan).SumAsync(x => (decimal?)x.SoTien));
        tq.TongCongNo = F(hp[0]) - (daThu - daHoan);
        if (tq.TongCongNo < 0) tq.TongCongNo = 0;
        return tq;
    }

    /// <summary>Các giao dịch thu trong tháng (cho tab Thu).</summary>
    public async Task<List<ThanhToan>> DanhSachThanhToanThang(DateTimeOffset tu, DateTimeOffset den)
    {
        var ds = await db.ThanhToans.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay < den)
            .OrderByDescending(x => x.Ngay).ToListAsync();
        await db.Preload<ThanhToan, GhiDanh>(ds, x => x.GhiDanhId, (x, p) => x.GhiDanh = p);
        var gds = ds.Where(x => x.GhiDanh is not null).Select(x => x.GhiDanh!).ToList();
        await db.Preload<GhiDanh, HocVien>(gds, x => x.HocVienId, (x, p) => x.HocVien = p);
        await db.Preload<GhiDanh, LopHoc>(gds, x => x.LopHocId, (x, p) => x.LopHoc = p);
        return ds;
    }
}
