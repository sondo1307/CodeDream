using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.Api.Tests;

/// <summary>
/// Khoản cộng lương (thưởng / phụ cấp / điều chỉnh tăng) và khoản trừ lương chỉ số tiền &gt; 0:
/// lương thực nhận = theo buổi + cộng − trừ, nhất quán ở bảng lương, mã QR trả lương và tổng quan tài chính.
/// </summary>
public class CongLuongTests
{
    /// <summary>Buổi dạy giả (truy vấn buổi dạy thật là SQL thô của Postgres); phần khoản cộng / trừ chạy thật trên InMemory.</summary>
    private sealed class LuongBuoiGia(AppDb db) : LuongService(db)
    {
        public List<RowLuong> Buoi { get; } = [];

        protected override Task<List<RowLuong>> DocBuoiDay(DateTimeOffset tu, DateTimeOffset den, Guid? giaoVienId) =>
            Task.FromResult(Buoi.Where(r => r.NgayGio >= tu && r.NgayGio < den && (giaoVienId is null || r.GvId == giaoVienId)).ToList());

        public void ThemBuoi(NguoiDung gv, DateTimeOffset ngay) => Buoi.Add(new RowLuong
        {
            GvId = gv.Id, GvTen = gv.HoTen, GvRate = gv.LuongMoiBuoi, BuoiId = Guid.NewGuid(), NgayGio = ngay, ThoiLuong = 90,
            TrangThai = BuoiStatus.DaDay, LopId = Guid.NewGuid(), LopTen = "Python T3", KhoaTen = "Python", Mon = "Python",
        });
    }

    private const string Thang = "2026-12";
    private static readonly DateTimeOffset NgayTrongThang = Vn.Date(2026, 12, 5);

    private static AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static readonly NguoiDung Admin = new() { Id = Guid.NewGuid(), HoTen = "Quản trị", VaiTros = [new VaiTro { Ma = Roles.Admin }] };
    private static readonly NguoiDung QuanLy = new() { Id = Guid.NewGuid(), HoTen = "Quản lý", VaiTros = [new VaiTro { Ma = Roles.QuanLy }] };

    private static async Task<NguoiDung> ThemNguoi(AppDb db, string vaiTro = Roles.GiaoVien, decimal luongMoiBuoi = 200_000)
    {
        var u = new NguoiDung
        {
            Id = Guid.NewGuid(), HoTen = "ĐỖ TUẤN SƠN", LuongMoiBuoi = luongMoiBuoi, VaiTros = [new VaiTro { Id = Guid.NewGuid(), Ma = vaiTro }],
            NganHang = "MBBank", SoTaiKhoan = "0123456789", ChuTaiKhoan = "DO TUAN SON",
        };
        db.NguoiDungs.Add(u);
        await db.SaveChangesAsync();
        return u;
    }

    private static Task<KhoanCongItem> Cong(CongLuongService svc, NguoiDung gv, decimal soTien, string thang = Thang, string loai = LoaiKhoanCong.Thuong) =>
        svc.Them(Admin, new LuuKhoanCongInput { NguoiDungId = gv.Id.ToString(), Thang = thang, Loai = loai, LyDo = "Thưởng tháng", SoTien = soTien });

    private static async Task ThemTru(AppDb db, NguoiDung gv, decimal soTien, string lyDo = "Vào lớp muộn")
    {
        db.KhoanTruLuongs.Add(new KhoanTruLuong
        {
            NguoiDungId = gv.Id, Ngay = NgayTrongThang, MaLoi = MaLoiTruLuong.Khac, LyDo = lyDo, SoTien = soTien,
            TrangThai = TrangThaiKhoanTru.ApDung, Nguon = NguonKhoanTru.ThuCong,
        });
        await db.SaveChangesAsync();
    }

    private static Task<List<LuongGiaoVien>?> BangLuong(LuongService l)
    {
        var (tu, den) = GoCompat.KhoangThang(Thang);
        return l.BaoCaoThang(tu, den, "");
    }

    [Fact]
    public async Task LuongCoBuoiDay_CongThemKhoanCong_TruKhoanTru()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var luong = new LuongBuoiGia(db);
        luong.ThemBuoi(gv, NgayTrongThang);
        luong.ThemBuoi(gv, NgayTrongThang.AddDays(2));
        var svc = new CongLuongService(db);
        await Cong(svc, gv, 500_000);
        await Cong(svc, gv, 150_000, loai: LoaiKhoanCong.PhuCap);
        await Cong(svc, gv, 999_000, thang: "2026-11"); // tháng khác: không tính
        await ThemTru(db, gv, 100_000);

        var g = Assert.Single((await BangLuong(luong))!);

        Assert.Equal(2, g.SoBuoiDay);
        Assert.Equal(400_000, g.LuongTruocTru);
        Assert.Equal(650_000, g.TongCong);
        Assert.Equal(100_000, g.TongTru);
        Assert.Equal(950_000, g.LuongThucNhan);
        Assert.Equal(2, g.KhoanCong!.Count);
        Assert.Equal(["Thưởng", "Phụ cấp"], g.KhoanCong.Select(k => k.TenLoai));

        // Bảng lương nhân viên / Lương của tôi cùng số.
        var (tu, den) = GoCompat.KhoangThang(Thang);
        var nv = await luong.LuongMotNguoi(gv.Id, tu, den);
        Assert.Equal(950_000, nv!.Luong);
        Assert.Equal(650_000, nv.TongCong);
        Assert.Equal(400_000, nv.LuongTruocTru);
        Assert.Equal(2, nv.KhoanCong!.Count);
    }

    [Fact]
    public async Task KhongCoBuoiDay_ChiCoKhoanCong_VanCoDongLuong()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var luong = new LuongBuoiGia(db);
        await Cong(new CongLuongService(db), gv, 3_500_000);

        var g = Assert.Single((await BangLuong(luong))!);

        Assert.Equal(gv.Id.ToString(), g.GiaoVienId);
        Assert.Equal(0, g.SoBuoiDay);
        Assert.Equal(0, g.LuongTruocTru);
        Assert.Equal(3_500_000, g.LuongThucNhan);

        var (tu, den) = GoCompat.KhoangThang(Thang);
        var ds = await luong.LuongNhanVienThang(tu, den, Roles.GiaoVien);
        Assert.Equal(3_500_000, Assert.Single(ds!).Luong);
    }

    [Fact]
    public async Task ThanhToanQr_DungSoTienCoKhoanCong_DoiKhoanCongThiLech412()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var luong = new LuongBuoiGia(db);
        luong.ThemBuoi(gv, NgayTrongThang);
        var cong = new CongLuongService(db);
        await Cong(cong, gv, 3_500_000);
        var tra = new TraLuongService(db, luong);

        var tt = await tra.ThongTin(Admin, gv.Id, Thang);

        Assert.Equal(3_700_000m, tt.SoTien);
        Assert.Null(tt.LyDoKhongQr);
        Assert.Equal("3700000", VietQr.TachTlv(tt.MaQr!).Single(x => x.Ma == "54").GiaTri);

        // Thêm khoản cộng sau khi mở mã: ghi nhận theo mã cũ bị chặn 412 (dòng lương sẽ "lệch").
        await Cong(cong, gv, 100_000, loai: LoaiKhoanCong.DieuChinh);
        var e = await Assert.ThrowsAsync<ApiException>(() =>
            tra.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = Thang, SoTien = tt.SoTien }));
        Assert.Equal(412, e.Status);
        var t = await tra.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = Thang, SoTien = 3_800_000 });
        Assert.Equal(3_800_000m, t.SoTien);
    }

    [Fact]
    public async Task KhoanCong_KiemDauVao()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var hs = await ThemNguoi(db, Roles.QuanLy);
        var svc = new CongLuongService(db);

        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Cong(svc, gv, 0))).Status);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Cong(svc, gv, -3_500_000))).Status);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Cong(svc, gv, 100_000, loai: "phat"))).Status);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Cong(svc, gv, 100_000, thang: "12/2026"))).Status);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() => Cong(svc, hs, 100_000))).Status);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() =>
            svc.Them(Admin, new LuuKhoanCongInput { NguoiDungId = gv.Id.ToString(), Thang = Thang, SoTien = 100_000, LyDo = " " }))).Status);
        Assert.Equal(0, await db.KhoanCongLuongs.CountAsync());
    }

    [Fact]
    public async Task KhoanCong_SuaXoa_LuongDoiTheo()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var luong = new LuongBuoiGia(db);
        luong.ThemBuoi(gv, NgayTrongThang);
        var svc = new CongLuongService(db);
        var k = await Cong(svc, gv, 300_000);
        Assert.Null(k.NguoiTao); // Admin thử không có trong DB nên không có tên người tạo

        var sua = await svc.Sua(Admin, k.Id, new LuuKhoanCongInput { Loai = LoaiKhoanCong.PhuCap, LyDo = "Phụ cấp xăng xe", SoTien = 250_000 });
        Assert.Equal(250_000m, sua.SoTien);
        Assert.Equal("Phụ cấp", sua.TenLoai);
        Assert.Equal(450_000, Assert.Single((await BangLuong(luong))!).LuongThucNhan);
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() =>
            svc.Sua(Admin, k.Id, new LuuKhoanCongInput { LyDo = "x", SoTien = -1 }))).Status);

        Assert.Single(await svc.DanhSach(Admin, Thang, ""));
        Assert.Single(await svc.DanhSach(Admin, Thang, gv.Id.ToString()));
        Assert.Empty(await svc.DanhSach(Admin, "2026-11", ""));

        await svc.Xoa(Admin, k.Id);
        Assert.Equal(200_000, Assert.Single((await BangLuong(luong))!).LuongThucNhan);
        Assert.Equal(1, await db.KhoanCongLuongs.IgnoreQueryFilters().CountAsync(x => x.DeletedAt != null));
        Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => svc.Xoa(Admin, k.Id))).Status);
    }

    [Fact]
    public async Task KhoanCong_KhongPhaiAdmin_403()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var svc = new CongLuongService(db);
        var k = await Cong(svc, gv, 100_000);
        var input = new LuuKhoanCongInput { NguoiDungId = gv.Id.ToString(), Thang = Thang, Loai = LoaiKhoanCong.Thuong, LyDo = "x", SoTien = 1_000 };

        foreach (var nguoi in new[] { QuanLy, gv })
        {
            Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.DanhSach(nguoi, Thang, ""))).Status);
            Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Them(nguoi, input))).Status);
            Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Sua(nguoi, k.Id, input))).Status);
            Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Xoa(nguoi, k.Id))).Status);
        }
        Assert.Equal(100_000m, (await db.KhoanCongLuongs.SingleAsync()).SoTien);
    }

    [Fact]
    public async Task KhoanTru_SoTienKhongDuong_BiTuChoi_VaBiBoQuaTrongDanhSachVaTong()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db);
        var tru = new TruLuongService(db, new ThongBaoService(db), NullLogger<TruLuongService>.Instance);

        foreach (var soTien in new[] { 0m, 0.4m, -3_500_000m }) // 0,4 làm tròn thành 0 → cũng bị từ chối
        {
            var e = await Assert.ThrowsAsync<ApiException>(() => tru.ThemTay(Admin, new ThemKhoanTruInput
            {
                NguoiDungId = gv.Id.ToString(), Ngay = "2026-12-05", SoTien = soTien, LyDo = "TEST lương thử",
            }));
            Assert.Equal(400, e.Status);
        }

        // Dữ liệu cũ: khoản "trừ âm" nhập thẳng vào DB để tạo lương thử + một khoản trừ thật.
        await ThemTru(db, gv, -3_500_000, "TEST lương thử thanh toán QR (xoá sau)");
        await ThemTru(db, gv, 0, "Khoản 0đ");
        await ThemTru(db, gv, 50_000);

        var ds = await tru.DanhSach(Admin, Thang, "", "", "");
        var k = Assert.Single(ds.Ds);
        Assert.Equal(50_000m, k.SoTien);
        Assert.Equal(50_000m, ds.TongApDung);

        // Bảng lương & tổng quan cũng bỏ qua: trừ âm không còn "cộng" lương.
        var luong = new LuongBuoiGia(db);
        luong.ThemBuoi(gv, NgayTrongThang);
        var g = Assert.Single((await BangLuong(luong))!);
        Assert.Equal(50_000, g.TongTru);
        Assert.Equal(150_000, g.LuongThucNhan);
        Assert.Single(g.KhoanTru!);
    }

    [Fact]
    public async Task TongQuanTaiChinh_GomKhoanCong_KhongTinhHaiLanDaTra()
    {
        await using var db = TaoDb();
        var a = await ThemNguoi(db);
        var b = await ThemNguoi(db);
        var luong = new LuongBuoiGia(db);
        luong.ThemBuoi(a, NgayTrongThang);          // a: 200k theo buổi
        luong.ThemBuoi(a, NgayTrongThang.AddDays(1)); // a: 400k
        var cong = new CongLuongService(db);
        await Cong(cong, a, 100_000);
        await Cong(cong, b, 3_500_000);              // b: chỉ có khoản cộng
        await ThemTru(db, a, 50_000);
        await ThemTru(db, b, -3_500_000, "TEST lương thử"); // dữ liệu cũ: bỏ qua

        var ds = (await BangLuong(luong))!;
        var tq = new TongQuanTaiChinh { Thang = Thang, ThucThu = 10_000_000 };
        TaiChinhService.GanLuong(tq, ds, [b.Id.ToString()], 3_500_000m);

        Assert.Equal(400_000, tq.ChiLuongTruocTru);
        Assert.Equal(3_600_000, tq.ChiKhoanCong);
        Assert.Equal(50_000, tq.ThuTruLuong);
        Assert.Equal(3_950_000, tq.TongChiLuong);   // 400k + 3,6tr − 50k
        Assert.Equal(tq.TongChiLuong, tq.TongChi);  // đã trả không cộng thêm vào chi
        Assert.Equal(3_500_000, tq.DaTraLuong);
        Assert.Equal(450_000, tq.ConPhaiTraLuong);  // chỉ a chưa trả: 400k + 100k − 50k
        Assert.Equal(10_000_000 - 3_950_000, tq.LoiNhuan);
    }
}
