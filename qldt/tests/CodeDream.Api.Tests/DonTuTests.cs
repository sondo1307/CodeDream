using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeDream.Api.Tests;

/// <summary>Đơn từ chung: kiểm tra dữ liệu theo loại, phạm vi xem, máy trạng thái duyệt / từ chối / huỷ.</summary>
public class DonTuTests
{
    private static AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static async Task<NguoiDung> Them(AppDb db, string vaiTro, string ten = "Người")
    {
        var u = new NguoiDung { Id = Guid.NewGuid(), HoTen = ten, TrangThai = UserStatus.Active, VaiTros = [new VaiTro { Id = Guid.NewGuid(), Ma = vaiTro }] };
        db.NguoiDungs.Add(u);
        await db.SaveChangesAsync();
        return u;
    }

    private static TaoDonTuInput NghiNs() => new()
    {
        Loai = LoaiDonTu.NghiNhanSu, TuNgay = new DateOnly(2026, 12, 10), DenNgay = new DateOnly(2026, 12, 11),
        LoaiNghi = LoaiNghiNhanSu.Phep, LyDo = "Việc gia đình",
    };

    [Fact]
    public void ChuanHoa_NghiNhanSu_NuaNgayChiMotNgay()
    {
        var input = NghiNs();
        input.NuaNgay = NuaNgayNghi.Sang;
        Assert.Throws<ApiException>(() => DonTuService.ChuanHoa(input));

        input.DenNgay = input.TuNgay;
        var d = DonTuService.ChuanHoa(input);
        Assert.Equal(NuaNgayNghi.Sang, d.NuaNgay);
        Assert.Equal(DonNghiGvStatus.ChoDuyet, d.TrangThai);
    }

    [Fact]
    public void ChuanHoa_KiemTraTruongBatBuoc()
    {
        Assert.Throws<ApiException>(() => DonTuService.ChuanHoa(new TaoDonTuInput { Loai = "la" }));
        Assert.Throws<ApiException>(() => DonTuService.ChuanHoa(new TaoDonTuInput { Loai = LoaiDonTu.TamUng, SoTien = 0, Thang = "2026-12", LyDo = "x" }));
        Assert.Throws<ApiException>(() => DonTuService.ChuanHoa(new TaoDonTuInput { Loai = LoaiDonTu.MuonSom, TuNgay = new DateOnly(2026, 12, 1), KieuGio = KieuMuonSom.DiMuon, Gio = "25:00", LyDo = "x" }));
        Assert.Throws<ApiException>(() => DonTuService.ChuanHoa(new TaoDonTuInput { Loai = LoaiDonTu.Khac, LyDo = "x" }));

        var tu = DonTuService.ChuanHoa(new TaoDonTuInput { Loai = LoaiDonTu.TamUng, SoTien = 1_500_000, Thang = "2026-12", LyDo = "Ốm", TieuDe = "bỏ" });
        Assert.Equal(1_500_000, tu.SoTien);
        Assert.Null(tu.TieuDe); // trường không thuộc loại bị bỏ
        var ms = DonTuService.ChuanHoa(new TaoDonTuInput { Loai = LoaiDonTu.MuonSom, TuNgay = new DateOnly(2026, 12, 1), KieuGio = KieuMuonSom.VeSom, Gio = "16:30", LyDo = "Đón con" });
        Assert.Equal("16:30", ms.Gio);
    }

    [Fact]
    public async Task NhanSuThuong_ChiThayDonCuaMinh_QuanLyThayTatCa()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var a = await Them(db, Roles.Sale, "A");
        var b = await Them(db, Roles.GiaoVien, "B");
        var ql = await Them(db, Roles.QuanLy, "QL");
        await svc.Tao(a, NghiNs());
        await svc.Tao(b, NghiNs());

        Assert.Single(await svc.DanhSach(a, "", "", false));
        Assert.Equal(2, (await svc.DanhSach(ql, "", "", false)).Count);
        Assert.Empty(await svc.DanhSach(ql, "", "", true));
        Assert.Equal(2, (await svc.DanhSach(ql, LoaiDonTu.NghiNhanSu, DonNghiGvStatus.ChoDuyet, false)).Count);
        Assert.Empty(await svc.DanhSach(ql, LoaiDonTu.TamUng, "", false));
    }

    [Fact]
    public async Task PhuHuynh_KhongDungDuocDonTu()
    {
        await using var db = TaoDb();
        var ph = await Them(db, Roles.PhuHuynh);
        var e = await Assert.ThrowsAsync<ApiException>(() => new DonTuService(db).Tao(ph, NghiNs()));
        Assert.Equal(403, e.Status);
    }

    [Fact]
    public async Task Duyet_ChiAdminQuanLy_QuanLyKhongTuDuyet_KhongDuyetHaiLan()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var nv = await Them(db, Roles.LeTanKeToan);
        var ql = await Them(db, Roles.QuanLy);
        var ad = await Them(db, Roles.Admin);
        var don = await svc.Tao(nv, NghiNs());
        var donQl = await svc.Tao(ql, NghiNs());

        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(nv, don.Id, new DuyetDonTuInput { DongY = true }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(ql, donQl.Id, new DuyetDonTuInput { DongY = true }))).Status);

        // Từ chối phải có lý do.
        await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(ql, don.Id, new DuyetDonTuInput { DongY = false }));

        var kq = await svc.Duyet(ql, don.Id, new DuyetDonTuInput { DongY = true, GhiChu = "Ok" });
        Assert.Equal(DonNghiGvStatus.DaDuyet, kq.TrangThai);
        Assert.Equal(ql.Id, kq.NguoiDuyetId);
        Assert.Equal("Ok", kq.GhiChuDuyet);

        await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(ad, don.Id, new DuyetDonTuInput { DongY = false, GhiChu = "Không" }));
        await Assert.ThrowsAsync<ApiException>(() => svc.Huy(nv, don.Id));

        // Admin tự duyệt đơn của Quản lý được.
        Assert.Equal(DonNghiGvStatus.TuChoi, (await svc.Duyet(ad, donQl.Id, new DuyetDonTuInput { DongY = false, GhiChu = "Trùng lịch" })).TrangThai);
    }

    [Fact]
    public async Task Huy_ChiNguoiTao_KhiChoDuyet()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var nv = await Them(db, Roles.Sale);
        var khac = await Them(db, Roles.Sale);
        var ad = await Them(db, Roles.Admin);
        var don = await svc.Tao(nv, new TaoDonTuInput { Loai = LoaiDonTu.Khac, TieuDe = "Xin đổi ca", LyDo = "Đổi sang ca chiều" });

        Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => svc.Huy(khac, don.Id))).Status);
        Assert.Equal(DonNghiGvStatus.DaHuy, (await svc.Huy(nv, don.Id)).TrangThai);
        await Assert.ThrowsAsync<ApiException>(() => svc.Huy(nv, don.Id));
        await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(ad, don.Id, new DuyetDonTuInput { DongY = true }));
    }

    [Fact]
    public async Task Tao_NguoiBanGiaoPhaiLaNguoiKhac()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var nv = await Them(db, Roles.Sale, "Nhân viên");
        var bg = await Them(db, Roles.Sale, "Bàn giao");
        var input = NghiNs();
        input.NguoiBanGiaoId = nv.Id.ToString();
        await Assert.ThrowsAsync<ApiException>(() => svc.Tao(nv, input));
        input.NguoiBanGiaoId = bg.Id.ToString();
        var d = await svc.Tao(nv, input);
        Assert.Equal("Bàn giao", d.TenNguoiBanGiao);
        Assert.Contains("2 ngày", d.MoTa);
    }

    [Fact]
    public async Task Tao_NguoiBanGiaoPhaiLaNhanSu()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var nv = await Them(db, Roles.Sale);
        var ph = await Them(db, Roles.PhuHuynh);
        var hs = await Them(db, Roles.HocSinh);
        foreach (var u in new[] { ph, hs })
        {
            var input = NghiNs();
            input.NguoiBanGiaoId = u.Id.ToString();
            Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => svc.Tao(nv, input))).Status);
        }
        Assert.Empty(db.DonTus);
    }

    [Fact]
    public async Task Admin_KhongTuDuyetDonTien_CuaMinh()
    {
        await using var db = TaoDb();
        var svc = new DonTuService(db);
        var ad = await Them(db, Roles.Admin);
        var ad2 = await Them(db, Roles.Admin);
        var tamUng = await svc.Tao(ad, new TaoDonTuInput { Loai = LoaiDonTu.TamUng, SoTien = 2_000_000, Thang = "2026-12", LyDo = "Việc riêng" });
        var nghi = await svc.Tao(ad, NghiNs());

        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Duyet(ad, tamUng.Id, new DuyetDonTuInput { DongY = true }))).Status);
        Assert.Equal(DonNghiGvStatus.DaDuyet, (await svc.Duyet(ad, nghi.Id, new DuyetDonTuInput { DongY = true })).TrangThai);
        Assert.Equal(DonNghiGvStatus.DaDuyet, (await svc.Duyet(ad2, tamUng.Id, new DuyetDonTuInput { DongY = true })).TrangThai);

        Assert.False(LoaiDonTu.DuocDuyet(true, false, true, LoaiDonTu.MuaSam));
        Assert.False(LoaiDonTu.DuocDuyet(false, true, true, LoaiDonTu.NghiNhanSu));
        Assert.True(LoaiDonTu.DuocDuyet(false, true, false, LoaiDonTu.TamUng));
        Assert.False(LoaiDonTu.DuocDuyet(false, false, false, LoaiDonTu.Khac));
    }
}
