using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeDream.Api.Tests;

/// <summary>Ghi danh nhiều học viên một lần: mỗi em theo đúng luật ghi danh đơn, báo kết quả từng em.</summary>
public class GhiDanhNhieuTests
{
    private static AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static async Task<LopHoc> ThemLop(AppDb db, int? siSo = null)
    {
        var lop = new LopHoc { Id = Guid.NewGuid(), Ten = "Lớp thử", KhoaHocId = Guid.NewGuid(), SiSoToiDa = siSo };
        db.LopHocs.Add(lop);
        await db.SaveChangesAsync();
        return lop;
    }

    private static async Task<HocVien> ThemHv(AppDb db, string ten, string trangThai = HocVienStatus.DangHoc)
    {
        var hv = new HocVien { Id = Guid.NewGuid(), HoTen = ten, TrangThai = trangThai };
        db.HocViens.Add(hv);
        await db.SaveChangesAsync();
        return hv;
    }

    private static GhiDanhNhieuInput Input(LopHoc lop, params object[] hvs) => new()
    {
        LopHocId = lop.Id.ToString(),
        HocVienIds = hvs.Select(x => x is HocVien h ? h.Id.ToString() : (string)x).ToList(),
    };

    [Fact]
    public async Task GhiDanhDuCacEm_VaKeoTrangThaiVeDangHoc()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var a = await ThemHv(db, "An");
        var b = await ThemHv(db, "Bình", HocVienStatus.BaoLuu);
        var c = await ThemHv(db, "Chi", HocVienStatus.Nghi);

        var kq = await new GhiDanhService(db).TaoNhieu(Input(lop, a, b, c));

        Assert.Equal(3, kq.SoThanhCong);
        Assert.Equal(0, kq.SoLoi);
        Assert.All(kq.KetQua, x => Assert.True(x.ThanhCong && x.GhiDanhId is not null && x.LyDo == ""));
        Assert.Equal(["An", "Bình", "Chi"], kq.KetQua.Select(x => x.HoTen));
        db.ChangeTracker.Clear();
        Assert.Equal(3, await db.GhiDanhs.CountAsync(g => g.LopHocId == lop.Id && g.TrangThai == GhiDanhStatus.DangHoc));
        Assert.True(await db.HocViens.AllAsync(h => h.TrangThai == HocVienStatus.DangHoc));
    }

    [Fact]
    public async Task LopDay_EmSauBaoLoiSiSo_EmTruocVanVao()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db, siSo: 2);
        var cu = await ThemHv(db, "Cũ");
        var svc = new GhiDanhService(db);
        await svc.Tao(new GhiDanhInput { HocVienId = cu.Id.ToString(), LopHocId = lop.Id.ToString() });
        var a = await ThemHv(db, "An");
        var b = await ThemHv(db, "Bình");
        var c = await ThemHv(db, "Chi");

        var kq = await svc.TaoNhieu(Input(lop, a, b, c));

        Assert.Equal(1, kq.SoThanhCong);
        Assert.Equal(2, kq.SoLoi);
        Assert.True(kq.KetQua[0].ThanhCong);
        Assert.All(kq.KetQua.Skip(1), x => Assert.Equal("lớp đã đủ sĩ số tối đa", x.LyDo));
        db.ChangeTracker.Clear();
        Assert.Equal(2, await db.GhiDanhs.CountAsync(g => g.LopHocId == lop.Id));
    }

    [Fact]
    public async Task BaoLyDoTungEm_DaOLop_KhongTonTai_SaiMa_BoTrung()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var daCo = await ThemHv(db, "Đã có");
        var moi = await ThemHv(db, "Mới");
        var svc = new GhiDanhService(db);
        await svc.Tao(new GhiDanhInput { HocVienId = daCo.Id.ToString(), LopHocId = lop.Id.ToString() });
        var khongCo = Guid.NewGuid().ToString();

        var kq = await svc.TaoNhieu(Input(lop, daCo, khongCo, "abc", moi, moi.Id.ToString().ToUpperInvariant()));

        Assert.Equal(4, kq.KetQua.Count); // em "Mới" gửi hai lần chỉ tính một
        Assert.Equal(1, kq.SoThanhCong);
        Assert.Equal(3, kq.SoLoi);
        Assert.Equal("học viên đã ghi danh lớp này", kq.KetQua[0].LyDo);
        Assert.Equal("Đã có", kq.KetQua[0].HoTen);
        Assert.Equal("học viên không tồn tại", kq.KetQua[1].LyDo);
        Assert.Equal("mã học viên không hợp lệ", kq.KetQua[2].LyDo);
        Assert.True(kq.KetQua[3].ThanhCong);
        Assert.Equal(moi.Id.ToString(), kq.KetQua[3].HocVienId);
    }

    [Fact]
    public async Task LopKhongTonTai_HoacChuaChonAi_Bao400()
    {
        await using var db = TaoDb();
        var svc = new GhiDanhService(db);
        var hv = await ThemHv(db, "An");

        var e1 = await Assert.ThrowsAsync<ApiException>(() => svc.TaoNhieu(new GhiDanhNhieuInput
        {
            LopHocId = Guid.NewGuid().ToString(), HocVienIds = [hv.Id.ToString()],
        }));
        Assert.Equal(400, e1.Status);

        var lop = await ThemLop(db);
        var e2 = await Assert.ThrowsAsync<ApiException>(() => svc.TaoNhieu(Input(lop, "", " ")));
        Assert.Equal(400, e2.Status);

        var qua = Enumerable.Range(0, GhiDanhNhieuInput.ToiDa + 1).Select(_ => (object)Guid.NewGuid().ToString()).ToArray();
        var e3 = await Assert.ThrowsAsync<ApiException>(() => svc.TaoNhieu(Input(lop, qua)));
        Assert.Equal(400, e3.Status);
        Assert.Equal(0, await db.GhiDanhs.CountAsync());
    }

    [Fact]
    public async Task GhiDanhDon_VanGiuLuatCu()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db, siSo: 1);
        var a = await ThemHv(db, "An", HocVienStatus.BaoLuu);
        var b = await ThemHv(db, "Bình");
        var svc = new GhiDanhService(db);

        var gd = await svc.Tao(new GhiDanhInput { HocVienId = a.Id.ToString(), LopHocId = lop.Id.ToString() });
        Assert.Equal(a.Id, gd.HocVienId);
        Assert.Equal("An", gd.HocVien?.HoTen);
        Assert.Equal(HocVienStatus.DangHoc, gd.HocVien?.TrangThai);

        var trung = await Assert.ThrowsAsync<ApiException>(() =>
            svc.Tao(new GhiDanhInput { HocVienId = a.Id.ToString(), LopHocId = lop.Id.ToString() }));
        Assert.Equal("học viên đã ghi danh lớp này", trung.Message);
        var day = await Assert.ThrowsAsync<ApiException>(() =>
            svc.Tao(new GhiDanhInput { HocVienId = b.Id.ToString(), LopHocId = lop.Id.ToString() }));
        Assert.Equal("lớp đã đủ sĩ số tối đa", day.Message);
    }
}
