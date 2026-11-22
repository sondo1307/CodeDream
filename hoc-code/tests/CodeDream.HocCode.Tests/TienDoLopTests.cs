using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class TienDoLopTests
{
    static readonly Guid Gv = Guid.NewGuid(), GvKhac = Guid.NewGuid(), Admin = Guid.NewGuid();
    static readonly Guid HsAn = Guid.NewGuid(), HsNgoai = Guid.NewGuid();
    static readonly LopQldt Lop = new(Guid.NewGuid(), "Python 1", "PY1", "dang_hoc", null, new(Gv, "Cô Hằng"), null, null,
        [new(Guid.NewGuid(), "Nguyễn An", HsAn, null), new(Guid.NewGuid(), "Trần Bình", null, null)]);

    static readonly NguoiDungHienTai CoHang = new(Gv, "Cô Hằng", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai ThayKhac = new(GvKhac, "Thầy Bảo", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai An = new(HsAn, "Nguyễn An", VaiTroHocCode.HocSinh, Guid.NewGuid());

    static (TienDoLopService Svc, BaiNopStore Nop) Tao() => Tao(new CodeDream.HocCode.TroGiang.PhienStore(TimeProvider.System));

    static (TienDoLopService Svc, BaiNopStore Nop) Tao(CodeDream.HocCode.TroGiang.PhienStore phien)
    {
        var qldt = new QldtGia();
        qldt.LopNguoiDay[Gv] = [Lop];
        qldt.LopNguoiDay[Admin] = [Lop];
        var nop = new BaiNopStore(null);
        return (new TienDoLopService(qldt, nop, phien), nop);
    }

    [Fact]
    public async Task DemSoLanAiPhanTichTheoBai()
    {
        var phien = new CodeDream.HocCode.TroGiang.PhienStore(TimeProvider.System);
        var (svc, nop) = Tao(phien);
        nop.Ghi(HsAn, "b1", "python", "x", "WA", 1, 3, 10);
        CodeDream.HocCode.TroGiang.TinDaLuu Robo(bool phanTich) =>
            new(false, "...", DateTimeOffset.UtcNow, new(2, "mock", false, false, false, false, phanTich, null));
        var p1 = phien.LayHoacTao(HsAn.ToString(), "b1");
        p1.DaHien.AddRange([Robo(true), Robo(true), Robo(false)]);   // câu hỏi thường không tính
        phien.LayHoacTao(HsAn.ToString(), "b2").DaHien.Add(Robo(true)); // bài chưa nộp vẫn đếm

        var an = (await svc.LopAsync(CoHang, Lop.Id)).HocVien.Single(h => h.UserId == HsAn);

        Assert.Equal(3, an.SoLanPhanTich);
        Assert.Equal(2, an.PhanTich["b1"]);
        Assert.Equal(1, an.PhanTich["b2"]);
    }

    [Fact]
    public async Task TongHopCaLop_DemDungSaiVaLanNop()
    {
        var (svc, nop) = Tao();
        nop.Ghi(HsAn, "b1", "python", "print(1)", "WA", 1, 3, 10);
        nop.Ghi(HsAn, "b1", "python", "print(2)", "AC", 3, 3, 10);
        nop.Ghi(HsAn, "b2", "python", "x", "CE", 0, 2, 0);
        nop.Ghi(HsNgoai, "b1", "python", "bí mật", "AC", 3, 3, 10);   // không ở lớp: không được tính

        var kq = await svc.LopAsync(CoHang, Lop.Id);

        Assert.Equal(2, kq.HocVien.Count);
        var an = kq.HocVien.Single(h => h.UserId == HsAn);
        Assert.Equal((1, 1, 3), (an.SoDung, an.SoSai, an.SoLanNop));
        Assert.Equal("dung", an.Bai["b1"].TrangThai);
        Assert.NotNull(an.LanCuoi);
        var binh = kq.HocVien.Single(h => h.HoTen == "Trần Bình");   // chưa có tài khoản: vẫn hiện, không có bài
        Assert.Equal((0, 0, 0), (binh.SoDung, binh.SoSai, binh.SoLanNop));
        Assert.Null(binh.LanCuoi);
    }

    [Fact]
    public async Task LichSu_KemCode_MoiNhatTruoc()
    {
        var (svc, nop) = Tao();
        nop.Ghi(HsAn, "b1", "python", "lan1", "WA", 1, 3, 10);
        nop.Ghi(HsAn, "b1", "python", "lan2", "AC", 3, 3, 10);

        var ds = await svc.LichSuAsync(CoHang, Lop.Id, HsAn, "b1");

        Assert.Equal(["lan2", "lan1"], ds.Select(n => n.Code));
    }

    [Fact]
    public async Task ThayCoLopKhac_HocSinh_HocSinhNgoaiLop_DeuBiChan()
    {
        var (svc, nop) = Tao();
        nop.Ghi(HsNgoai, "b1", "python", "bí mật", "AC", 3, 3, 10);

        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LopAsync(ThayKhac, Lop.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LopAsync(An, Lop.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LichSuAsync(ThayKhac, Lop.Id, HsAn, "b1"))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LichSuAsync(CoHang, Lop.Id, HsNgoai, "b1"))).Status);
    }

    [Fact]
    public async Task Admin_XemDuoc()
    {
        var (svc, _) = Tao();
        var admin = new NguoiDungHienTai(Admin, "Admin", VaiTroHocCode.QuanTri, null);
        Assert.Equal(Lop.Id, (await svc.LopAsync(admin, Lop.Id)).LopId);
    }
}
