using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Services;

public class TaiChinhService(AppDb db, ThongBaoService thongBao, LuongService? luongSvc = null)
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
        // Số hoàn được = đã đóng ròng (tính cả tiền bảo lưu chuyển đến / chuyển đi).
        if (input.SoTien > await DaDongRong(db, gdId)) throw ApiException.BadRequest("Số tiền hoàn vượt quá số đã thu");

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
        if (await db.GhiDanhs.FirstOrDefaultAsync(x => x.Id == gdId) is { } gd)
        {
            gd.TrangThai = GhiDanhStatus.BaoLuu;
            await db.SaveChangesAsync();
        }
        await tx.CommitAsync();
        return tt;
    }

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

    /// <summary>
    /// Công nợ = học phí (học phí chốt của ghi danh nếu có, không thì học phí khoá) − (đã thu − đã hoàn + tiền bảo lưu chuyển đến − chuyển đi).
    /// </summary>
    public async Task<CongNo> TinhCongNo(GhiDanh gd)
    {
        var hocPhi = F(gd.HocPhiChot ?? gd.LopHoc?.KhoaHoc?.HocPhi);
        var tong = await TongTheoLoai(db, gd.Id);
        var daThu = F(tong.DaThu);
        var daHoan = F(tong.DaHoan);
        var chuyen = F(tong.ChuyenDen - tong.ChuyenDi);
        return new CongNo
        {
            GhiDanhId = gd.Id,
            HocVienId = gd.HocVienId,
            HocVien = gd.HocVien?.HoTen ?? "",
            LopHoc = gd.LopHoc?.Ten ?? "",
            HocPhi = hocPhi,
            DaThanhToan = daThu,
            DaHoan = daHoan,
            DaChuyenBaoLuu = chuyen,
            ConNo = hocPhi - (daThu - daHoan + chuyen),
        };
    }

    /// <summary>Tổng tiền theo từng trạng thái thanh toán của một ghi danh (thu, hoàn, chuyển bảo lưu đến / đi).</summary>
    public static async Task<(decimal DaThu, decimal DaHoan, decimal ChuyenDen, decimal ChuyenDi)> TongTheoLoai(AppDb db, Guid ghiDanhId)
    {
        var ds = await db.ThanhToans.AsNoTracking().Where(x => x.GhiDanhId == ghiDanhId)
            .GroupBy(x => x.TrangThai).Select(g => new { g.Key, Tong = g.Sum(x => x.SoTien) }).ToListAsync();
        decimal Lay(string tt) => ds.Where(x => x.Key == tt).Sum(x => x.Tong);
        return (Lay(ThanhToanStatus.DaThanhToan), Lay(ThanhToanStatus.Hoan), Lay(ThanhToanStatus.ChuyenDen), Lay(ThanhToanStatus.ChuyenDi));
    }

    /// <summary>Đã đóng ròng của ghi danh = đã thu − đã hoàn + chuyển đến − chuyển đi.</summary>
    public static async Task<decimal> DaDongRong(AppDb db, Guid ghiDanhId)
    {
        var t = await TongTheoLoai(db, ghiDanhId);
        return t.DaThu - t.DaHoan + t.ChuyenDen - t.ChuyenDi;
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

        // Lương GV phải trả: cùng cách tính với bảng lương (theo bậc, mỗi người dạy trong buổi, + khoản cộng − khoản trừ).
        var luong = await (luongSvc ?? new LuongService(db)).BaoCaoThang(tu, den, "") ?? [];
        tq.SoBuoiDay = await db.BuoiHocs.LongCountAsync(x => x.NgayGio >= tu && x.NgayGio < den
            && (x.TrangThai == BuoiStatus.DaDay || x.TrangThai == BuoiStatus.DayBu));

        var daTraIds = (await db.TraLuongs.Where(x => x.Thang == tq.Thang).Select(x => x.NguoiDungId).ToListAsync())
            .Select(x => x.ToString()).ToHashSet();
        GanLuong(tq, luong, daTraIds, await TraLuongService.TongDaTra(db, tq.Thang));

        // Công nợ phải thu hiện tại (toàn trung tâm).
        await GanCongNo(tq);
        return tq;
    }

    /// <summary>
    /// Phần lương GV của tổng quan: chi lương trước trừ (theo buổi), khoản cộng, thu từ trừ lương; thực chi = trước trừ + cộng − trừ
    /// (= Σ lương thực nhận, như bảng lương / mã QR). Đã chuyển trả (nút "Thanh toán") là tiền ra của khoản chi đó — không cộng thêm vào chi.
    /// </summary>
    public static void GanLuong(TongQuanTaiChinh tq, List<LuongGiaoVien> luong, HashSet<string> daTraIds, decimal daTra)
    {
        tq.TongChiLuong = luong.Sum(g => g.LuongThucNhan);
        tq.ChiLuongTruocTru = luong.Sum(g => g.LuongTruocTru);
        tq.ChiKhoanCong = luong.Sum(g => g.TongCong);
        tq.ThuTruLuong = luong.Sum(g => g.TongTru);
        tq.DaTraLuong = F(daTra);
        tq.ConPhaiTraLuong = F(luong.Where(g => !daTraIds.Contains(g.GiaoVienId)).Sum(g => TraLuongService.SoTienTra(g.LuongThucNhan)));
        tq.TongChi = tq.TongChiLuong;
        tq.LoiNhuan = tq.ThucThu - tq.TongChi;
    }

    private async Task GanCongNo(TongQuanTaiChinh tq)
    {
        var hp = await db.Database.SqlQuery<decimal>($"""
            SELECT COALESCE(SUM(COALESCE(gd.hoc_phi_chot, kh.hoc_phi)),0) AS "Value"
            FROM ghi_danh gd
            JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
            JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id
            WHERE gd.deleted_at IS NULL AND gd.trang_thai IN ({GhiDanhStatus.DangHoc}, {GhiDanhStatus.BaoLuu})
            """).ToListAsync();
        var daThu = F(await db.ThanhToans.Where(x => x.TrangThai == ThanhToanStatus.DaThanhToan).SumAsync(x => (decimal?)x.SoTien));
        var daHoan = F(await db.ThanhToans.Where(x => x.TrangThai == ThanhToanStatus.Hoan).SumAsync(x => (decimal?)x.SoTien));
        // Tiền bảo lưu chuyển đến / chuyển đi bù trừ nhau trên toàn trung tâm nên không cần cộng.
        tq.TongCongNo = F(hp[0]) - (daThu - daHoan);
        if (tq.TongCongNo < 0) tq.TongCongNo = 0;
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
