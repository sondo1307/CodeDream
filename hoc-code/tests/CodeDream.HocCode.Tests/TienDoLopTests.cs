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
    public async Task HocHaiLop_ChiTinhBaiCuaKhoaHocLopDangXem()
    {
        static CodeDream.HocCode.Models.BaiHoc Bai(string id, string chuong) =>
            new(id, id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, [], Chuong: chuong);
        var baiHoc = new CodeDream.HocCode.Services.BaiHocStore([Bai("py1", "newbie-c1"), Bai("sql1", "sql-c01"), Bai("sql2", "sql-c01")]);
        var lopSql = Lop with { Id = Guid.NewGuid(), Ten = "SQL 1", MucHocCode = ["sql-c01"] };
        var qldt = new QldtGia();
        qldt.LopNguoiDay[Gv] = [Lop, lopSql];
        var nop = new BaiNopStore(null);
        var phien = new CodeDream.HocCode.TroGiang.PhienStore(TimeProvider.System);
        var svc = new TienDoLopService(qldt, nop, phien, baiHoc);
        nop.Ghi(HsAn, "py1", "python", "x", "AC", 3, 3, 10);
        nop.Ghi(HsAn, "py1", "python", "x", "AC", 3, 3, 10);
        nop.Ghi(HsAn, "sql1", "sql", "x", "AC", 3, 3, 10);
        nop.Ghi(HsAn, "sql2", "sql", "x", "WA", 1, 3, 10);

        var sql = (await svc.LopAsync(CoHang, lopSql.Id)).HocVien.Single(h => h.UserId == HsAn);
        var tatCa = (await svc.LopAsync(CoHang, Lop.Id)).HocVien.Single(h => h.UserId == HsAn);   // khoá mở mọi chương

        Assert.Equal((1, 1, 2), (sql.SoDung, sql.SoSai, sql.SoLanNop));
        Assert.Equal(["sql1", "sql2"], sql.Bai.Keys.Order());
        Assert.Equal((2, 1, 4), (tatCa.SoDung, tatCa.SoSai, tatCa.SoLanNop));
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

public class TienDoLopKetThucTests
{
    static readonly Guid Gv = Guid.NewGuid(), Admin = Guid.NewGuid(), HsAn = Guid.NewGuid();
    static readonly LopQldt LopCu = new(Guid.NewGuid(), "Python cũ", "PY0", "hoan_thanh", null, new(Gv, "Cô Hằng"), null, null,
        [new(Guid.NewGuid(), "Nguyễn An", HsAn, null)]);

    static (TienDoLopService Svc, BaiNopStore Nop) Tao()
    {
        var qldt = new QldtGia();
        qldt.LopKetThuc[Gv] = [LopCu];      // QLĐT chỉ trả lớp đã kết thúc khi có cờ (và chỉ cho admin)
        qldt.LopKetThuc[Admin] = [LopCu];
        var nop = new BaiNopStore(null);
        return (new TienDoLopService(qldt, nop, new CodeDream.HocCode.TroGiang.PhienStore(TimeProvider.System)), nop);
    }

    [Fact]
    public async Task QuanTri_XemDuocTienDoVaLichSuLopDaKetThuc()
    {
        var (svc, nop) = Tao();
        nop.Ghi(HsAn, "b1", "python", "print(1)", "AC", 3, 3, 10);
        var admin = new NguoiDungHienTai(Admin, "Admin", VaiTroHocCode.QuanTri, null);

        var kq = await svc.LopAsync(admin, LopCu.Id);
        Assert.Equal(1, kq.HocVien.Single().SoDung);
        Assert.Single(await svc.LichSuAsync(admin, LopCu.Id, HsAn, "b1"));
    }

    [Fact]
    public async Task ThayCoThuong_KhongXemLopDaKetThuc_QuanTriLopKhongCo_Bao404()
    {
        var (svc, _) = Tao();
        var co = new NguoiDungHienTai(Gv, "Cô Hằng", VaiTroHocCode.ThayCo, null);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LopAsync(co, LopCu.Id))).Status);
        var admin = new NguoiDungHienTai(Admin, "Admin", VaiTroHocCode.QuanTri, null);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiHoiDap>(() => svc.LopAsync(admin, Guid.NewGuid()))).Status);
    }
}
