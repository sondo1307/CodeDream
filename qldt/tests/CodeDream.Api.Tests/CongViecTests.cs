using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeDream.Api.Tests;

/// <summary>Bảng công việc kanban: quyền theo vai trò, kéo thẻ / cột và đánh số lại thứ tự.</summary>
public class CongViecTests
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

    private sealed record Bo(AppDb Db, CongViecService Svc, NguoiDung Ql, CotCongViecDto CanLam, CotCongViecDto DangLam, CotCongViecDto Xong);

    private static async Task<Bo> TaoBang()
    {
        var db = TaoDb();
        var svc = new CongViecService(db);
        var ql = await Them(db, Roles.QuanLy, "Quản lý");
        var a = await svc.ThemCot(ql, new LuuCotCongViecInput { Ten = "Cần làm" });
        var b = await svc.ThemCot(ql, new LuuCotCongViecInput { Ten = "Đang làm" });
        var c = await svc.ThemCot(ql, new LuuCotCongViecInput { Ten = "Hoàn thành", LaCotXong = true, Mau = "#059669" });
        return new Bo(db, svc, ql, a, b, c);
    }

    private static Task<TheCongViecDto> The(Bo b, CotCongViecDto cot, string ten, NguoiDung? giao = null) =>
        b.Svc.ThemThe(b.Ql, new LuuTheCongViecInput { TieuDe = ten, CotId = cot.Id.ToString(), NguoiDuocGiaoId = giao?.Id.ToString() });

    private static async Task<List<string>> Cot(Bo b, CotCongViecDto cot) =>
        (await b.Svc.Bang(b.Ql)).Thes.Where(t => t.CotId == cot.Id).OrderBy(t => t.ThuTu).Select(t => t.TieuDe).ToList();

    [Fact]
    public async Task ThemThe_ThemVaoCuoiCot()
    {
        var b = await TaoBang();
        await The(b, b.CanLam, "A");
        await The(b, b.CanLam, "B");
        Assert.Equal(["A", "B"], await Cot(b, b.CanLam));
        var bang = await b.Svc.Bang(b.Ql);
        Assert.Equal(["Cần làm", "Đang làm", "Hoàn thành"], bang.Cots.Select(c => c.Ten));
        Assert.True(bang.DuocQuanLy);
    }

    [Fact]
    public async Task KeoTrongCot_DanhSoLai()
    {
        var b = await TaoBang();
        var a = await The(b, b.CanLam, "A");
        await The(b, b.CanLam, "B");
        await The(b, b.CanLam, "C");
        await b.Svc.DiChuyenThe(b.Ql, a.Id, new DiChuyenTheInput { CotId = b.CanLam.Id.ToString(), ViTri = 2 });
        Assert.Equal(["B", "C", "A"], await Cot(b, b.CanLam));
        var thuTu = (await b.Svc.Bang(b.Ql)).Thes.Where(t => t.CotId == b.CanLam.Id).Select(t => t.ThuTu).Order().ToList();
        Assert.Equal([0, 1, 2], thuTu);
    }

    [Fact]
    public async Task KeoSangCotKhac_DanhSoCaHaiCot_ViTriNgoaiKhoangBiKep()
    {
        var b = await TaoBang();
        var a = await The(b, b.CanLam, "A");
        await The(b, b.CanLam, "B");
        await The(b, b.DangLam, "X");
        await The(b, b.DangLam, "Y");

        await b.Svc.DiChuyenThe(b.Ql, a.Id, new DiChuyenTheInput { CotId = b.DangLam.Id.ToString(), ViTri = 1 });
        Assert.Equal(["B"], await Cot(b, b.CanLam));
        Assert.Equal(["X", "A", "Y"], await Cot(b, b.DangLam));

        await b.Svc.DiChuyenThe(b.Ql, a.Id, new DiChuyenTheInput { CotId = b.Xong.Id.ToString(), ViTri = 99 });
        Assert.Equal(["A"], await Cot(b, b.Xong));
        await b.Svc.DiChuyenThe(b.Ql, a.Id, new DiChuyenTheInput { CotId = b.CanLam.Id.ToString(), ViTri = -5 });
        Assert.Equal(["A", "B"], await Cot(b, b.CanLam));
        Assert.Equal(["X", "Y"], await Cot(b, b.DangLam));
    }

    [Fact]
    public async Task NhanSu_ChiKeoTheDuocGiaoChoMinh()
    {
        var b = await TaoBang();
        var nv = await Them(b.Db, Roles.Sale, "Nhân viên");
        var gv = await Them(b.Db, Roles.GiaoVien, "Giáo viên");
        var cuaNv = await The(b, b.CanLam, "Việc NV", nv);
        var cuaGv = await The(b, b.CanLam, "Việc GV", gv);
        var chuaGiao = await The(b, b.CanLam, "Chưa giao");

        await b.Svc.DiChuyenThe(nv, cuaNv.Id, new DiChuyenTheInput { CotId = b.DangLam.Id.ToString(), ViTri = 0 });
        Assert.Equal(["Việc NV"], await Cot(b, b.DangLam));

        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() =>
            b.Svc.DiChuyenThe(nv, cuaGv.Id, new DiChuyenTheInput { CotId = b.DangLam.Id.ToString() }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() =>
            b.Svc.DiChuyenThe(nv, chuaGiao.Id, new DiChuyenTheInput { CotId = b.DangLam.Id.ToString() }))).Status);

        // Nhân sự xem được bảng nhưng không sửa.
        var bang = await b.Svc.Bang(nv);
        Assert.False(bang.DuocQuanLy);
        Assert.Equal(3, bang.Thes.Count);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.ThemThe(nv, new LuuTheCongViecInput { TieuDe = "x", CotId = b.CanLam.Id.ToString() }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.SuaThe(nv, cuaNv.Id, new LuuTheCongViecInput { TieuDe = "y" }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.XoaThe(nv, cuaNv.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.ThemCot(nv, new LuuCotCongViecInput { Ten = "Mới" }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.DiChuyenCot(gv, b.Xong.Id, 0))).Status);
    }

    [Fact]
    public async Task PhuHuynh_KhongXemDuocBang()
    {
        var b = await TaoBang();
        var ph = await Them(b.Db, Roles.PhuHuynh);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => b.Svc.Bang(ph))).Status);
    }

    [Fact]
    public async Task Admin_SapXepCot_XoaCotChiKhiRong()
    {
        var b = await TaoBang();
        var ad = await Them(b.Db, Roles.Admin);
        var ds = await b.Svc.DiChuyenCot(ad, b.Xong.Id, 0);
        Assert.Equal(["Hoàn thành", "Cần làm", "Đang làm"], ds.Select(c => c.Ten));
        Assert.Equal([0, 1, 2], ds.Select(c => c.ThuTu));

        var t = await The(b, b.DangLam, "A");
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.XoaCot(ad, b.DangLam.Id));
        await b.Svc.XoaThe(ad, t.Id);
        await b.Svc.XoaCot(ad, b.DangLam.Id);
        Assert.Equal(2, (await b.Svc.Bang(ad)).Cots.Count);
    }

    [Fact]
    public async Task GiaoViec_ChiChoNhanSuDangHoatDong_KiemTraDuLieu()
    {
        var b = await TaoBang();
        var ph = await Them(b.Db, Roles.PhuHuynh);
        await Assert.ThrowsAsync<ApiException>(() => The(b, b.CanLam, "x", ph));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.ThemThe(b.Ql, new LuuTheCongViecInput { TieuDe = " ", CotId = b.CanLam.Id.ToString() }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.ThemThe(b.Ql, new LuuTheCongViecInput { TieuDe = "x", CotId = b.CanLam.Id.ToString(), UuTien = "gap" }));
        await Assert.ThrowsAsync<ApiException>(() => b.Svc.ThemThe(b.Ql, new LuuTheCongViecInput { TieuDe = "x", CotId = b.CanLam.Id.ToString(), MauNhan = "red" }));

        var t = await b.Svc.ThemThe(b.Ql, new LuuTheCongViecInput
        {
            TieuDe = "Gọi phụ huynh", CotId = b.CanLam.Id.ToString(), UuTien = UuTienCongViec.Cao, HanChot = new DateOnly(2026, 12, 20), Nhan = "Tuyển sinh", MauNhan = "#FF0000",
        });
        Assert.Equal("#ff0000", t.MauNhan);
        Assert.Equal(UuTienCongViec.Cao, t.UuTien);
    }

    [Fact]
    public void ChenVaDanhSo_KepViTri()
    {
        var ds = new List<string> { "a", "b", "c" };
        var so = new Dictionary<string, int>();
        CongViecService.ChenVaDanhSo(ds, "d", 10, (x, i) => so[x] = i);
        Assert.Equal(["a", "b", "c", "d"], ds);
        CongViecService.ChenVaDanhSo(ds, "c", 0, (x, i) => so[x] = i);
        Assert.Equal(["c", "a", "b", "d"], ds);
        Assert.Equal(0, so["c"]);
        Assert.Equal(3, so["d"]);
    }
}
