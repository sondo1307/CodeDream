using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeDream.Api.Tests;

/// <summary>Bảo lưu (tính tiền, học lại không tính phí hai lần, huỷ), tái tục (danh sách, chăm sóc, tỉ lệ) và phân quyền.</summary>
public class BaoLuuTaiTucTests
{
    private sealed class Bo
    {
        public required AppDb Db { get; init; }
        public required BaoLuuTaiTucService Svc { get; init; }
        public required TaiChinhService TaiChinh { get; init; }
    }

    private static Bo TaoBo()
    {
        var db = new AppDb(new DbContextOptionsBuilder<AppDb>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        var thongBao = new ThongBaoService(db);
        return new Bo { Db = db, Svc = new BaoLuuTaiTucService(db, new GhiDanhService(db), thongBao), TaiChinh = new TaiChinhService(db, thongBao) };
    }

    private static readonly List<VaiTro> VaiTroMacDinh = Quyen.DanhSachVaiTroMacDinh();

    private static async Task<NguoiDung> ThemNguoi(AppDb db, string vaiTro, string ten = "Người")
    {
        var vt = VaiTroMacDinh.First(v => v.Ma == vaiTro);
        var daCo = await db.VaiTros.FirstOrDefaultAsync(v => v.Ma == vaiTro);
        if (daCo is null)
        {
            daCo = new VaiTro { Id = Guid.NewGuid(), Ma = vt.Ma, Ten = vt.Ten, Quyen = vt.Quyen };
            db.VaiTros.Add(daCo);
        }
        var u = new NguoiDung { Id = Guid.NewGuid(), HoTen = ten, SoDienThoai = Guid.NewGuid().ToString()[..10], TrangThai = UserStatus.Active, VaiTros = [daCo] };
        db.NguoiDungs.Add(u);
        await db.SaveChangesAsync();
        return u;
    }

    private static async Task<KhoaHoc> ThemKhoa(AppDb db, string ten, decimal hocPhi, int soBuoi, Guid? tienQuyet = null)
    {
        var k = new KhoaHoc { Id = Guid.NewGuid(), Ten = ten, HocPhi = hocPhi, SoBuoi = soBuoi, KhoaTienQuyetId = tienQuyet };
        db.KhoaHocs.Add(k);
        await db.SaveChangesAsync();
        return k;
    }

    /// <summary>Lớp có <paramref name="soBuoiQua"/> buổi đã qua (mỗi tuần một buổi) và <paramref name="soBuoiToi"/> buổi sắp tới.</summary>
    private static async Task<LopHoc> ThemLop(AppDb db, KhoaHoc khoa, string ten, int soBuoiQua, int soBuoiToi,
        string trangThai = LopStatus.DangHoc, Guid? quanLyId = null, DateTimeOffset? ngayKetThuc = null, int? siSo = null)
    {
        var lop = new LopHoc
        {
            Id = Guid.NewGuid(), KhoaHocId = khoa.Id, Ten = ten, TrangThai = trangThai, QuanLyId = quanLyId,
            NgayKetThuc = ngayKetThuc, SiSoToiDa = siSo,
        };
        db.LopHocs.Add(lop);
        var now = Vn.Now;
        for (var i = 0; i < soBuoiQua; i++)
            db.BuoiHocs.Add(new BuoiHoc { Id = Guid.NewGuid(), LopHocId = lop.Id, NgayGio = now.AddDays(-7 * (soBuoiQua - i)), TrangThai = BuoiStatus.DaDay });
        for (var i = 0; i < soBuoiToi; i++)
            db.BuoiHocs.Add(new BuoiHoc { Id = Guid.NewGuid(), LopHocId = lop.Id, NgayGio = now.AddDays(7 * (i + 1)) });
        await db.SaveChangesAsync();
        return lop;
    }

    private static async Task<HocVien> ThemHv(AppDb db, string ten)
    {
        var hv = new HocVien { Id = Guid.NewGuid(), HoTen = ten, TrangThai = HocVienStatus.DangHoc };
        db.HocViens.Add(hv);
        await db.SaveChangesAsync();
        return hv;
    }

    private static async Task<GhiDanh> GhiDanh(AppDb db, HocVien hv, LopHoc lop, DateTimeOffset? ngay = null, string trangThai = GhiDanhStatus.DangHoc)
    {
        var gd = new GhiDanh { Id = Guid.NewGuid(), HocVienId = hv.Id, LopHocId = lop.Id, NgayGhiDanh = ngay ?? Vn.Now.AddDays(-200), TrangThai = trangThai };
        db.GhiDanhs.Add(gd);
        await db.SaveChangesAsync();
        return gd;
    }

    private static async Task Thu(AppDb db, GhiDanh gd, decimal soTien)
    {
        db.ThanhToans.Add(new ThanhToan { Id = Guid.NewGuid(), GhiDanhId = gd.Id, SoTien = soTien, Ngay = Vn.Now, PhuongThuc = PhuongThucTT.TienMat });
        await db.SaveChangesAsync();
    }

    private static DateOnly HomNay => DateOnly.FromDateTime(Vn.Now.DateTime);

    // ===================== Tính tiền =====================

    [Fact]
    public void TinhTienBaoLuu_ChiaDeuTheoBuoi_KhongAm_TronNghin()
    {
        Assert.Equal((300_000m, 900_000m), BaoLuuTaiTucService.TinhTienBaoLuu(1_200_000, 12, 3, 1_200_000));
        Assert.Equal((300_000m, 0m), BaoLuuTaiTucService.TinhTienBaoLuu(1_200_000, 12, 3, 200_000)); // đóng thiếu → không dư
        Assert.Equal((0m, 500_000m), BaoLuuTaiTucService.TinhTienBaoLuu(1_200_000, 0, 0, 500_000)); // chưa có buổi nào
        Assert.Equal((333_000m, 667_000m), BaoLuuTaiTucService.TinhTienBaoLuu(1_000_000, 3, 1, 1_000_000));
        Assert.Equal((1_200_000m, 0m), BaoLuuTaiTucService.TinhTienBaoLuu(1_200_000, 12, 15, 1_200_000)); // học quá số buổi khoá
    }

    [Fact]
    public async Task BaoLuu_GhiLaiSoBuoi_TienDu_ChuyenTrangThai_KhongConNo()
    {
        var b = TaoBo();
        var admin = await ThemNguoi(b.Db, Roles.Admin);
        var khoa = await ThemKhoa(b.Db, "Scratch 1", 1_200_000, 12);
        var lop = await ThemLop(b.Db, khoa, "S1-A", soBuoiQua: 3, soBuoiToi: 9);
        var hv = await ThemHv(b.Db, "An");
        var gd = await GhiDanh(b.Db, hv, lop);
        await Thu(b.Db, gd, 1_200_000);

        var goiY = await b.Svc.GoiY(admin, gd.Id, null);
        Assert.Equal((12, 3, 9), (goiY.TongSoBuoi, goiY.SoBuoiDaHoc, goiY.SoBuoiConLai));
        Assert.Equal(900_000m, goiY.SoTienGoiY);
        Assert.True(goiY.SuaDuocSoTien);

        var bl = await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = "Ôn thi học kỳ" });
        Assert.Equal(BaoLuuStatus.DangBaoLuu, bl.TrangThai);
        Assert.Equal(HomNay.AddDays(90), bl.HanBaoLuu);
        Assert.Equal(900_000m, bl.SoTienBaoLuu);
        Assert.Equal(3, bl.SoBuoiDaHoc);

        b.Db.ChangeTracker.Clear();
        var gdSau = await b.Db.GhiDanhs.FirstAsync(x => x.Id == gd.Id);
        Assert.Equal(GhiDanhStatus.BaoLuu, gdSau.TrangThai);
        Assert.Equal(300_000m, gdSau.HocPhiChot);
        Assert.Equal(HocVienStatus.BaoLuu, (await b.Db.HocViens.FirstAsync(x => x.Id == hv.Id)).TrangThai);
        // Đang bảo lưu: không còn nợ (tiền dư là khoản giữ lại), không bị nhắc phí.
        var cn = await b.TaiChinh.CongNoGhiDanh(gd.Id);
        Assert.True(cn.ConNo <= 0);
        Assert.Null(await b.TaiChinh.DanhSachCongNo(true, null, null));

        // Ghi danh không còn đang học → không bảo lưu lần nữa.
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = "x" }));
    }

    [Fact]
    public async Task BaoLuu_KiemTraDauVao()
    {
        var b = TaoBo();
        var admin = await ThemNguoi(b.Db, Roles.Admin);
        var khoa = await ThemKhoa(b.Db, "K", 1_000_000, 10);
        var lop = await ThemLop(b.Db, khoa, "L", 2, 8);
        var gd = await GhiDanh(b.Db, await ThemHv(b.Db, "An"), lop);
        await Thu(b.Db, gd, 500_000);

        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = " " }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(admin, new TaoBaoLuuInput
            { GhiDanhId = gd.Id.ToString(), LyDo = "x", NgayBatDau = HomNay, HanBaoLuu = HomNay }));
        // Không bảo lưu quá số đã đóng.
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(admin, new TaoBaoLuuInput
            { GhiDanhId = gd.Id.ToString(), LyDo = "x", SoTienBaoLuu = 600_000 }));

        var bl = await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = "x", HanBaoLuu = HomNay.AddDays(30), SoTienBaoLuu = 400_000 });
        Assert.Equal(300_000m, bl.SoTienGoiY);
        Assert.Equal(400_000m, bl.SoTienBaoLuu);
        Assert.Equal(HomNay.AddDays(30), bl.HanBaoLuu);
    }

    [Fact]
    public async Task HocLai_LopKhac_ChuyenTien_KhongTinhPhiHaiLan()
    {
        var b = TaoBo();
        var lt = await ThemNguoi(b.Db, Roles.LeTanKeToan);
        var khoaA = await ThemKhoa(b.Db, "Scratch 1", 1_200_000, 12);
        var khoaB = await ThemKhoa(b.Db, "Scratch 2", 1_500_000, 12);
        var lopA = await ThemLop(b.Db, khoaA, "S1-A", 3, 9);
        var lopB = await ThemLop(b.Db, khoaB, "S2-B", 0, 12, LopStatus.SapMo);
        var hv = await ThemHv(b.Db, "An");
        var gd = await GhiDanh(b.Db, hv, lopA);
        await Thu(b.Db, gd, 1_200_000);
        var bl = await b.Svc.Tao(lt, new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = "Ốm" });

        var sau = await b.Svc.HocLai(lt, bl.Id, new HocLaiInput { LopHocId = lopB.Id.ToString() });
        Assert.Equal(BaoLuuStatus.DaHocLai, sau.TrangThai);
        Assert.Equal(lopB.Id, sau.LopMoiId);
        Assert.NotNull(sau.GhiDanhMoiId);

        b.Db.ChangeTracker.Clear();
        var moi = await b.TaiChinh.CongNoGhiDanh(sau.GhiDanhMoiId!.Value);
        Assert.Equal(1_500_000, moi.HocPhi);
        Assert.Equal(900_000, moi.DaChuyenBaoLuu);
        Assert.Equal(600_000, moi.ConNo); // học phí khoá mới − tiền bảo lưu
        var cu = await b.TaiChinh.CongNoGhiDanh(gd.Id);
        Assert.Equal(0, cu.ConNo); // ghi danh cũ chốt bằng phần đã học, không còn nợ / dư
        Assert.Equal(GhiDanhStatus.Nghi, (await b.Db.GhiDanhs.FirstAsync(x => x.Id == gd.Id)).TrangThai);
        Assert.Equal(GhiDanhStatus.DangHoc, (await b.Db.GhiDanhs.FirstAsync(x => x.Id == sau.GhiDanhMoiId)).TrangThai);
        Assert.Equal(HocVienStatus.DangHoc, (await b.Db.HocViens.FirstAsync(x => x.Id == hv.Id)).TrangThai);

        // Doanh thu không tăng vì tiền chuyển; tổng nợ của học viên đúng bằng phần chênh.
        var dt = await b.TaiChinh.DoanhThuTheoKy(Vn.Now.AddDays(-1), Vn.Now.AddDays(1));
        Assert.Equal(1_200_000, dt.TongDoanhThu);
        Assert.Equal(0, dt.TongHoan);
        var no = await b.TaiChinh.DanhSachCongNo(true, null, null);
        Assert.Equal(600_000, Assert.Single(no!).ConNo);

        // Bảo lưu đã đóng: không học lại / huỷ lần nữa.
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.HocLai(lt, bl.Id, new HocLaiInput { LopHocId = lopB.Id.ToString() }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Huy(lt, bl.Id, new HuyBaoLuuInput()));
    }

    [Fact]
    public async Task HocLai_LopCu_VaHuy_TraVeHocPhiKhoa()
    {
        var b = TaoBo();
        var admin = await ThemNguoi(b.Db, Roles.Admin);
        var khoa = await ThemKhoa(b.Db, "K", 1_200_000, 12);
        var lop = await ThemLop(b.Db, khoa, "L", 3, 9);
        var hv1 = await ThemHv(b.Db, "An");
        var hv2 = await ThemHv(b.Db, "Bình");
        var gd1 = await GhiDanh(b.Db, hv1, lop);
        var gd2 = await GhiDanh(b.Db, hv2, lop);
        await Thu(b.Db, gd1, 1_200_000);
        await Thu(b.Db, gd2, 600_000);

        var bl1 = await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd1.Id.ToString(), LyDo = "x" });
        var bl2 = await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gd2.Id.ToString(), LyDo = "y" });

        var quay = await b.Svc.HocLai(admin, bl1.Id, new HocLaiInput { LopHocId = lop.Id.ToString() });
        Assert.Equal(BaoLuuStatus.DaHocLai, quay.TrangThai);
        Assert.Null(quay.GhiDanhMoiId);
        var huy = await b.Svc.Huy(admin, bl2.Id, new HuyBaoLuuInput { LyDo = "Nhầm" });
        Assert.Equal(BaoLuuStatus.DaHuy, huy.TrangThai);

        b.Db.ChangeTracker.Clear();
        foreach (var (id, no) in new[] { (gd1.Id, 0d), (gd2.Id, 600_000d) })
        {
            var g = await b.Db.GhiDanhs.FirstAsync(x => x.Id == id);
            Assert.Equal(GhiDanhStatus.DangHoc, g.TrangThai);
            Assert.Null(g.HocPhiChot);
            Assert.Equal(no, (await b.TaiChinh.CongNoGhiDanh(id)).ConNo);
        }
        Assert.Empty(await b.Db.ThanhToans.Where(t => t.TrangThai == ThanhToanStatus.ChuyenDi || t.TrangThai == ThanhToanStatus.ChuyenDen).ToListAsync());
        Assert.True(await b.Db.HocViens.AllAsync(h => h.TrangThai == HocVienStatus.DangHoc));
    }

    [Fact]
    public async Task DanhSachBaoLuu_SapHetHan_HetHan_VaNhacQuanLyMotLan()
    {
        var b = TaoBo();
        var admin = await ThemNguoi(b.Db, Roles.Admin);
        var ql = await ThemNguoi(b.Db, Roles.QuanLy, "QL");
        var khoa = await ThemKhoa(b.Db, "K", 1_000_000, 10);
        var lop = await ThemLop(b.Db, khoa, "L", 2, 8, quanLyId: ql.Id);
        var gds = new List<GhiDanh>();
        foreach (var t in new[] { "A", "B", "C" }) gds.Add(await GhiDanh(b.Db, await ThemHv(b.Db, t), lop));

        var batDau = HomNay.AddDays(-60);
        await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gds[0].Id.ToString(), LyDo = "x", NgayBatDau = batDau, HanBaoLuu = HomNay.AddDays(30) });
        await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gds[1].Id.ToString(), LyDo = "x", NgayBatDau = batDau, HanBaoLuu = HomNay.AddDays(3) });
        await b.Svc.Tao(admin, new TaoBaoLuuInput { GhiDanhId = gds[2].Id.ToString(), LyDo = "x", NgayBatDau = batDau, HanBaoLuu = HomNay.AddDays(-1) });

        Assert.Equal(3, (await b.Svc.DanhSach(null, "")).Count);
        Assert.Single(await b.Svc.DanhSach(null, BaoLuuStatus.SapHetHan));
        var het = Assert.Single(await b.Svc.DanhSach(null, BaoLuuStatus.HetHan));
        Assert.True(het.SoNgayConLai < 0);
        Assert.Equal(BaoLuuStatus.DangBaoLuu, het.TrangThai); // hết hạn chỉ là trạng thái hiệu lực, tiền vẫn giữ

        var tk = await b.Svc.ThongKe(null);
        Assert.Equal((3, 1, 1), (tk.DangBaoLuu, tk.BaoLuuSapHetHan, tk.BaoLuuHetHan));

        Assert.Equal(2, await b.Svc.NhacSapHetHan(Vn.Now));
        Assert.Equal(2, await b.Db.ThongBaos.CountAsync(t => t.NguoiNhanId == ql.Id));
        Assert.Equal(0, await b.Svc.NhacSapHetHan(Vn.Now)); // mỗi hạn nhắc một lần
    }

    // ===================== Phân quyền =====================

    [Fact]
    public void QuyenMacDinh_ChamSocHocVien_ChiAdminQuanLyLeTan()
    {
        bool Duoc(string vt) => VaiTroMacDinh.First(v => v.Ma == vt).Quyen.ChoPhep(Modules.HocVien, Actions.Update);
        Assert.True(Duoc(Roles.Admin));
        Assert.True(Duoc(Roles.QuanLy));
        Assert.True(Duoc(Roles.LeTanKeToan));
        Assert.False(Duoc(Roles.Sale));
        Assert.False(Duoc(Roles.GiaoVien));
        Assert.False(Duoc(Roles.PhuHuynh));
    }

    [Fact]
    public async Task PhamVi_QuanLyChiLopMinh_GiaoVienBiChan_SuaTienCanQuyenHocPhi()
    {
        var b = TaoBo();
        var ql = await ThemNguoi(b.Db, Roles.QuanLy, "QL");
        var qlKhac = await ThemNguoi(b.Db, Roles.QuanLy, "QL khác");
        var gv = await ThemNguoi(b.Db, Roles.GiaoVien);
        var lt = await ThemNguoi(b.Db, Roles.LeTanKeToan);
        var khoa = await ThemKhoa(b.Db, "K", 1_200_000, 12);
        var lop = await ThemLop(b.Db, khoa, "L", 3, 9, quanLyId: ql.Id);
        var gd = await GhiDanh(b.Db, await ThemHv(b.Db, "An"), lop);
        await Thu(b.Db, gd, 1_200_000);
        var input = new TaoBaoLuuInput { GhiDanhId = gd.Id.ToString(), LyDo = "x" };

        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(gv, input))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(qlKhac, input))).Status);
        // Quản lý (chỉ xem học phí) không được đổi số tiền khác gợi ý.
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.Tao(ql, new TaoBaoLuuInput
            { GhiDanhId = gd.Id.ToString(), LyDo = "x", SoTienBaoLuu = 100_000 }))).Status);
        Assert.False((await b.Svc.GoiY(ql, gd.Id, null)).SuaDuocSoTien);

        var bl = await b.Svc.Tao(ql, input);
        Assert.Single(await b.Svc.DanhSach(BaoLuuTaiTucService.PhamViQuanLy(ql), ""));
        Assert.Empty(await b.Svc.DanhSach(BaoLuuTaiTucService.PhamViQuanLy(qlKhac), ""));
        Assert.Throws<ApiException>(() => BaoLuuTaiTucService.PhamViQuanLy(gv));
        Assert.Null(BaoLuuTaiTucService.PhamViQuanLy(lt));

        await Assert.ThrowsAsync<ApiException>(() => b.Svc.Sua(ql, bl.Id, new SuaBaoLuuInput { SoTienBaoLuu = 500_000 }));
        var sua = await b.Svc.Sua(lt, bl.Id, new SuaBaoLuuInput { SoTienBaoLuu = 500_000, HanBaoLuu = HomNay.AddDays(120) });
        Assert.Equal(500_000m, sua.SoTienBaoLuu);
        Assert.Equal(HomNay.AddDays(120), sua.HanBaoLuu);
        b.Db.ChangeTracker.Clear();
        Assert.Equal(700_000m, (await b.Db.GhiDanhs.FirstAsync(x => x.Id == gd.Id)).HocPhiChot);
    }

    // ===================== Tái tục =====================

    [Fact]
    public async Task DanhSachTaiTuc_SapKetThuc_VuaKetThuc_BoNguoiDaCoLop()
    {
        var b = TaoBo();
        var admin = await ThemNguoi(b.Db, Roles.Admin);
        var khoaA = await ThemKhoa(b.Db, "Scratch 1", 1_200_000, 10);
        var khoaB = await ThemKhoa(b.Db, "Scratch 2", 1_500_000, 10, tienQuyet: khoaA.Id);
        var sapHet = await ThemLop(b.Db, khoaA, "A-sắp hết", 8, 2);
        var conDai = await ThemLop(b.Db, khoaA, "A-còn dài", 2, 8);
        var vuaXong = await ThemLop(b.Db, khoaA, "A-vừa xong", 10, 0, LopStatus.HoanThanh, ngayKetThuc: Vn.Now.AddDays(-10));
        var xongLau = await ThemLop(b.Db, khoaA, "A-xong lâu", 10, 0, LopStatus.HoanThanh, ngayKetThuc: Vn.Now.AddDays(-100));
        var lopMoi = await ThemLop(b.Db, khoaB, "B-sắp mở", 0, 10, LopStatus.SapMo);

        var an = await ThemHv(b.Db, "An");        // lớp sắp hết → cần tái tục
        var binh = await ThemHv(b.Db, "Bình");    // lớp sắp hết nhưng đã có lớp sắp mở → không
        var chi = await ThemHv(b.Db, "Chi");      // lớp còn dài → không
        var dung = await ThemHv(b.Db, "Dũng");    // lớp vừa xong → cần
        var em = await ThemHv(b.Db, "Em");        // lớp xong lâu → không
        await GhiDanh(b.Db, an, sapHet);
        await GhiDanh(b.Db, binh, sapHet);
        await GhiDanh(b.Db, binh, lopMoi, Vn.Now);
        await GhiDanh(b.Db, chi, conDai);
        var gdDung = await GhiDanh(b.Db, dung, vuaXong);
        await GhiDanh(b.Db, em, xongLau);

        var ds = await b.Svc.DanhSachTaiTuc(null, "");
        Assert.Equal(["An", "Dũng"], ds.Select(d => d.HoTen));
        Assert.Equal(LyDoTaiTuc.SapKetThuc, ds[0].LyDo);
        Assert.Equal(2, ds[0].SoBuoiConLai);
        Assert.Equal(LyDoTaiTuc.VuaKetThuc, ds[1].LyDo);
        Assert.All(ds, d => Assert.Equal(ChamSocStatus.ChuaLienHe, d.TrangThaiChamSoc));

        // Chăm sóc: không tái tục cần lý do; danh sách mặc định ẩn, "tat_ca" vẫn thấy.
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.GhiChamSoc(admin, gdDung.Id, new ChamSocInput { TrangThai = ChamSocStatus.KhongTaiTuc }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.GhiChamSoc(admin, gdDung.Id, new ChamSocInput { TrangThai = ChamSocStatus.Hen }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.GhiChamSoc(admin, gdDung.Id, new ChamSocInput { TrangThai = ChamSocStatus.DaTaiTuc }));
        await b.Svc.GhiChamSoc(admin, gdDung.Id, new ChamSocInput { TrangThai = ChamSocStatus.KhongTaiTuc, LyDo = "Chuyển nhà" });
        Assert.Equal(["An"], (await b.Svc.DanhSachTaiTuc(null, "")).Select(d => d.HoTen));
        var tatCa = await b.Svc.DanhSachTaiTuc(null, "tat_ca");
        Assert.Equal("Chuyển nhà", tatCa.Single(d => d.HoTen == "Dũng").LyDoKhongTaiTuc);
        Assert.Single(await b.Svc.DanhSachTaiTuc(null, ChamSocStatus.KhongTaiTuc));

        // Ngưỡng buổi cấu hình được: 1 buổi → lớp còn 2 buổi không còn trong danh sách.
        await b.Svc.LuuCauHinh(new CauHinhBaoLuuTaiTuc { NguongBuoi = 1 });
        Assert.Empty(await b.Svc.DanhSachTaiTuc(null, ""));
    }

    [Fact]
    public async Task TaiTuc_GoiYKhoaTiepTheo_TaoGhiDanhVaCongNoTheoKhoaMoi()
    {
        var b = TaoBo();
        var ql = await ThemNguoi(b.Db, Roles.QuanLy, "QL");
        var khoaA = await ThemKhoa(b.Db, "Scratch 1", 1_200_000, 10);
        var khoaB = await ThemKhoa(b.Db, "Scratch 2", 1_500_000, 10, tienQuyet: khoaA.Id);
        var khoaKhac = await ThemKhoa(b.Db, "Python", 2_000_000, 10);
        var lopA = await ThemLop(b.Db, khoaA, "A", 9, 1, quanLyId: ql.Id);
        var lopB = await ThemLop(b.Db, khoaB, "B-sắp mở", 0, 10, LopStatus.SapMo);
        var lopBDay = await ThemLop(b.Db, khoaB, "B-đầy", 0, 10, LopStatus.SapMo, siSo: 1);
        await ThemLop(b.Db, khoaKhac, "Python-1", 0, 10, LopStatus.SapMo);
        await GhiDanh(b.Db, await ThemHv(b.Db, "Khác"), lopBDay);
        var hv = await ThemHv(b.Db, "An");
        var gd = await GhiDanh(b.Db, hv, lopA);
        await Thu(b.Db, gd, 1_200_000);

        var goiY = await b.Svc.GoiYTaiTuc(ql, gd.Id);
        Assert.Equal("Scratch 2", Assert.Single(goiY.KhoaGoiY).Ten);
        Assert.Equal([lopB.Id], goiY.Lop.Select(l => l.Id)); // chỉ khoá tiếp theo, bỏ lớp đầy

        var moi = await b.Svc.TaiTuc(ql, new TaiTucInput { GhiDanhId = gd.Id.ToString(), LopHocId = lopB.Id.ToString() });
        Assert.Equal(GhiDanhStatus.DangHoc, moi.TrangThai);
        Assert.Equal(lopB.Id, moi.LopHocId);
        b.Db.ChangeTracker.Clear();
        Assert.Equal(1_500_000, (await b.TaiChinh.CongNoGhiDanh(moi.Id)).ConNo); // khoản phải thu như ghi danh thường
        Assert.Equal(ChamSocStatus.DaTaiTuc, (await b.Db.ChamSocTaiTucs.SingleAsync(c => c.GhiDanhId == gd.Id)).TrangThai);
        Assert.Empty(await b.Svc.DanhSachTaiTuc(null, "tat_ca")); // đã có lớp sắp học → rời danh sách
        // Đã tái tục thì không ghi chăm sóc đè.
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.GhiChamSoc(ql, gd.Id, new ChamSocInput { TrangThai = ChamSocStatus.DaLienHe }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.TaiTuc(ql, new TaiTucInput { GhiDanhId = gd.Id.ToString(), LopHocId = lopA.Id.ToString() }));
    }

    [Fact]
    public async Task ThongKe_TyLeTaiTuc_TheoLopKetThucTrongKy()
    {
        var b = TaoBo();
        var khoaA = await ThemKhoa(b.Db, "A", 1_000_000, 10);
        var khoaB = await ThemKhoa(b.Db, "B", 1_000_000, 10);
        var xong = await ThemLop(b.Db, khoaA, "A-xong", 10, 0, LopStatus.HoanThanh, ngayKetThuc: Vn.Now.AddDays(-20));
        var lopB = await ThemLop(b.Db, khoaB, "B", 2, 8);
        var an = await ThemHv(b.Db, "An");
        var binh = await ThemHv(b.Db, "Bình");
        await GhiDanh(b.Db, an, xong, Vn.Now.AddDays(-100));
        await GhiDanh(b.Db, binh, xong, Vn.Now.AddDays(-100));
        await GhiDanh(b.Db, an, lopB, Vn.Now.AddDays(-15));

        var tk = await b.Svc.ThongKe(null);
        Assert.Equal((2, 1), (tk.SoKetThucKy, tk.SoDaTaiTucKy));
        Assert.Equal(50.0, tk.TyLeTaiTuc);
        Assert.Equal(1, tk.CanTaiTuc); // Bình chưa có lớp mới
        Assert.Equal(1, tk.ChuaLienHe);
    }
}
