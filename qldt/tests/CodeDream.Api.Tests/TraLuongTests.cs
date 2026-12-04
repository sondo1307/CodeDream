using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeDream.Api.Tests;

/// <summary>Mã VietQR (EMVCo/NAPAS) dựng tại chỗ: TLV, CRC, khớp tên ngân hàng.</summary>
public class VietQrTests
{
    [Fact]
    public void Crc16_CcittFalse_DungGiaTriKiemTraChuan()
    {
        // Giá trị kiểm tra chuẩn của CRC-16/CCITT-FALSE cho "123456789".
        Assert.Equal(0x29B1, VietQr.Crc16("123456789"));
        Assert.Equal(0xFFFF, VietQr.Crc16(""));
    }

    [Fact]
    public void TaoChuoi_DungCauTrucTlv_VaCrc()
    {
        var s = VietQr.TaoChuoi("970436", "0011000123456", 1_500_000m, "Thanh toan luong Thang 11/2026");

        const string ThanTruocCrc =
            "000201" + "010212"
            + "3857" + "0010A000000727" + "0127" + "0006970436" + "01130011000123456" + "0208QRIBFTTA"
            + "5303704" + "5407" + "1500000" + "5802VN"
            + "6234" + "0830Thanh toan luong Thang 11/2026"
            + "6304";
        Assert.StartsWith(ThanTruocCrc, s);
        Assert.Equal(ThanTruocCrc.Length + 4, s.Length);
        Assert.Equal(VietQr.Crc16(ThanTruocCrc).ToString("X4"), s[^4..]);
        Assert.Matches("^[0-9A-F]{4}$", s[^4..]);

        // Tách lại được, đúng thứ tự trường, CRC là trường cuối.
        var tlv = VietQr.TachTlv(s);
        Assert.Equal(["00", "01", "38", "53", "54", "58", "62", "63"], tlv.Select(x => x.Ma));
        var nguoiNhan = VietQr.TachTlv(tlv[2].GiaTri);
        Assert.Equal(("00", "A000000727"), nguoiNhan[0]);
        Assert.Equal(("02", "QRIBFTTA"), nguoiNhan[2]);
        Assert.Equal([("00", "970436"), ("01", "0011000123456")], VietQr.TachTlv(nguoiNhan[1].GiaTri));
        Assert.Equal(("08", "Thanh toan luong Thang 11/2026"), VietQr.TachTlv(tlv[6].GiaTri)[0]);
    }

    [Fact]
    public void TaoChuoi_SoTienLamTronDong_NoiDungBoDau()
    {
        var s = VietQr.TaoChuoi("970422", "123456789", 2_345_678.5m, "Thanh toán lương Tháng 01/2027 – Đỗ");
        var tlv = VietQr.TachTlv(s);
        Assert.Equal("2345679", tlv.Single(x => x.Ma == "54").GiaTri);
        Assert.Equal("Thanh toan luong Thang 01/2027 Do", VietQr.TachTlv(tlv.Single(x => x.Ma == "62").GiaTri)[0].GiaTri);
    }

    [Theory]
    [InlineData("", "123", 1000)]
    [InlineData("970436", "", 1000)]
    [InlineData("970436", "12 34", 1000)]
    [InlineData("970436", "123456", 0)]
    [InlineData("970436", "123456", 0.4)]
    public void TaoChuoi_DauVaoSai_BaoLoi(string bin, string stk, double tien) =>
        Assert.Throws<ArgumentException>(() => VietQr.TaoChuoi(bin, stk, (decimal)tien, "x"));

    [Fact]
    public void NoiDung_QuaDai_BiCat()
    {
        var nd = VietQr.NoiDungAnToan(new string('a', 80));
        Assert.Equal(VietQr.NoiDungToiDa, nd.Length);
    }

    [Theory]
    [InlineData("Vietcombank", "970436")]
    [InlineData("VCB", "970436")]
    [InlineData("Ngân hàng TMCP Ngoại thương Việt Nam (Vietcombank)", "970436")]
    [InlineData("MBBank - Ngân hàng Quân Đội", "970422")]
    [InlineData("MB", "970422")]
    [InlineData("mb bank", "970422")]
    [InlineData("Techcombank", "970407")]
    [InlineData("TCB", "970407")]
    [InlineData("ACB", "970416")]
    [InlineData("BIDV chi nhánh Hà Nội", "970418")]
    [InlineData("VietinBank", "970415")]
    [InlineData("CTG", "970415")]
    [InlineData("VPBank", "970432")]
    [InlineData("Cake by VPBank", "546034")]
    [InlineData("TPBank", "970423")]
    [InlineData("Sacombank", "970403")]
    [InlineData("Agribank", "970405")]
    [InlineData("HDBank", "970437")]
    [InlineData("VIB", "970441")]
    [InlineData("SHB", "970443")]
    [InlineData("Shinhan Bank", "970424")]
    [InlineData("OCB", "970448")]
    [InlineData("MSB", "970426")]
    [InlineData("SeABank", "970440")]
    [InlineData("Eximbank", "970431")]
    [InlineData("LPBank", "970449")]
    [InlineData("LienVietPostBank", "970449")]
    [InlineData("Nam A Bank", "970428")]
    [InlineData("Bac A Bank", "970409")]
    [InlineData("Bắc Á", "970409")]
    [InlineData("PVcomBank", "970412")]
    [InlineData("ABBANK", "970425")]
    [InlineData("VietABank", "970427")]
    [InlineData("VietBank", "970433")]
    [InlineData("Kienlongbank", "970452")]
    [InlineData("BaoViet Bank", "970438")]
    [InlineData("NCB", "970419")]
    [InlineData("SCB", "970429")]
    [InlineData("Saigonbank", "970400")]
    [InlineData("Woori", "970457")]
    [InlineData("UOB", "970458")]
    [InlineData("Standard Chartered", "970410")]
    [InlineData("Timo", "963388")]
    [InlineData("970436", "970436")]
    public void TimNganHang_KhopTenTuGo(string ten, string bin) => Assert.Equal(bin, VietQr.TimNganHang(ten)?.Bin);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("MoMo")]
    [InlineData("Ngân hàng gì đó")]
    public void TimNganHang_KhongNhanRa_TraNull(string? ten) => Assert.Null(VietQr.TimNganHang(ten));

    [Fact]
    public void AnhPng_LaDataUrlPng()
    {
        var anh = VietQr.AnhPng(VietQr.TaoChuoi("970436", "0011000123456", 1000m, "abc"));
        Assert.StartsWith("data:image/png;base64,", anh);
        var png = Convert.FromBase64String(anh["data:image/png;base64,".Length..]);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, png[..4]);
    }
}

/// <summary>Trả lương tháng: thông tin chuyển khoản, đánh dấu đã trả / huỷ, không trả hai lần, phân quyền.</summary>
public class TraLuongTests
{
    /// <summary>Lương cố định cho mọi người (bảng lương thật dùng SQL thô của Postgres, không chạy được trên InMemory).</summary>
    private sealed class LuongCoDinh(AppDb db) : LuongService(db)
    {
        public double Luong { get; set; }

        public override Task<LuongNhanVien?> LuongMotNguoi(Guid userId, DateTimeOffset tu, DateTimeOffset den) =>
            Task.FromResult<LuongNhanVien?>(new LuongNhanVien { NguoiDungId = userId.ToString(), Luong = Luong });
    }

    private static AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static readonly NguoiDung Admin = new() { Id = Guid.NewGuid(), HoTen = "Quản trị", VaiTros = [new VaiTro { Ma = Roles.Admin }] };
    private static readonly NguoiDung QuanLy = new() { Id = Guid.NewGuid(), HoTen = "Quản lý", VaiTros = [new VaiTro { Ma = Roles.QuanLy }] };

    private static async Task<NguoiDung> ThemGv(AppDb db, string? nganHang = "MBBank - Ngân hàng Quân Đội", string? stk = "0123456789")
    {
        var gv = new NguoiDung { Id = Guid.NewGuid(), HoTen = "ĐỖ TUẤN SƠN", NganHang = nganHang, SoTaiKhoan = stk, ChuTaiKhoan = "DO TUAN SON" };
        db.NguoiDungs.Add(gv);
        await db.SaveChangesAsync();
        return gv;
    }

    private static (TraLuongService Svc, LuongCoDinh Luong) Tao(AppDb db, double luong)
    {
        var l = new LuongCoDinh(db) { Luong = luong };
        return (new TraLuongService(db, l), l);
    }

    [Fact]
    public void NoiDung_VaSoTien()
    {
        Assert.Equal("Thanh toan luong Thang 11/2026", TraLuongService.NoiDungChuyenKhoan("2026-11"));
        Assert.Equal("Thanh toán lương Tháng 11/2026", TraLuongService.NoiDungHienThi("2026-11"));
        Assert.Equal(1_234_568m, TraLuongService.SoTienTra(1_234_567.5));
        Assert.Equal(1_234_567m, TraLuongService.SoTienTra(1_234_567.49));
        Assert.Equal(0m, TraLuongService.SoTienTra(-50_000));
        Assert.Equal(0m, TraLuongService.SoTienTra(0));
        Assert.Equal(0m, TraLuongService.SoTienTra(double.NaN));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2026-13")]
    [InlineData("11/2026")]
    public void ChuanThang_Sai_400(string? thang) =>
        Assert.Equal(400, Assert.Throws<ApiException>(() => TraLuongService.ChuanThang(thang)).Status);

    [Fact]
    public async Task ThongTin_DungTaiKhoanCuaGv_SoTienVaNoiDungDienSan()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, _) = Tao(db, 3_600_000.4);

        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");

        Assert.Equal(3_600_000m, tt.SoTien);
        Assert.Equal("Thanh toan luong Thang 11/2026", tt.NoiDung);
        Assert.Equal("Thanh toán lương Tháng 11/2026", tt.NoiDungHienThi);
        Assert.Equal("970422", tt.MaBin);
        Assert.Equal("MBBank", tt.TenNganHang);
        Assert.Equal("0123456789", tt.SoTaiKhoan);
        Assert.Equal("DO TUAN SON", tt.ChuTaiKhoan);
        Assert.Null(tt.LyDoKhongQr);
        Assert.Null(tt.DaTra);
        Assert.StartsWith("data:image/png;base64,", tt.AnhQr);
        Assert.Equal(VietQr.TaoChuoi("970422", "0123456789", 3_600_000m, "Thanh toan luong Thang 11/2026"), tt.MaQr);
        var tlv = VietQr.TachTlv(tt.MaQr!);
        Assert.Equal("3600000", tlv.Single(x => x.Ma == "54").GiaTri);
    }

    [Fact]
    public async Task ThongTin_KhongNhanRaNganHang_BaoLyDo_VaGuiQrTinh()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db, nganHang: "MoMo");
        db.AnhQrNganHangs.Add(new AnhQrNganHang { NguoiDungId = gv.Id, DuLieu = "data:image/png;base64,AAAA" });
        await db.SaveChangesAsync();
        var (svc, _) = Tao(db, 500_000);

        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");

        Assert.Null(tt.AnhQr);
        Assert.Null(tt.MaQr);
        Assert.Contains("Không nhận ra ngân hàng", tt.LyDoKhongQr);
        Assert.Equal("data:image/png;base64,AAAA", tt.AnhQrNganHang);
        Assert.Equal(500_000m, tt.SoTien);
    }

    [Fact]
    public async Task ThongTin_ThieuSoTaiKhoan_BaoLyDo()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db, stk: null);
        var (svc, _) = Tao(db, 500_000);

        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");

        Assert.Null(tt.AnhQr);
        Assert.Contains("số tài khoản", tt.LyDoKhongQr);
    }

    [Fact]
    public async Task ThongTin_LuongBangKhong_KhongDungQr()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, _) = Tao(db, -20_000);

        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");

        Assert.Equal(0m, tt.SoTien);
        Assert.Null(tt.AnhQr);
        Assert.NotNull(tt.LyDoKhongQr);
        await Assert.ThrowsAsync<ApiException>(() => svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 0 }));
    }

    [Fact]
    public async Task DanhDau_GhiNhan_KhongChoTraHaiLan_HuyRoiTraLaiDuoc()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, _) = Tao(db, 2_000_000);

        var t = await svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 2_000_000 });
        Assert.Equal(2_000_000m, t.SoTien);
        Assert.Equal("Quản trị", t.TenNguoiTra);
        Assert.Equal("Thanh toan luong Thang 11/2026", t.NoiDung);
        Assert.Equal("0123456789", t.SoTaiKhoan);

        // Đã trả: không dựng mã QR nữa, trả về bản ghi đã trả.
        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");
        Assert.NotNull(tt.DaTra);
        Assert.Null(tt.AnhQr);
        Assert.Equal(2_000_000m, tt.SoTien);

        // Không trả hai lần.
        var lap = await Assert.ThrowsAsync<ApiException>(() =>
            svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 2_000_000 }));
        Assert.Equal(409, lap.Status);

        // Tháng khác độc lập; tổng đã trả theo tháng.
        await svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-10", SoTien = 2_000_000 });
        Assert.Equal(2_000_000m, await TraLuongService.TongDaTra(db, "2026-11"));

        // Huỷ (xoá mềm) rồi trả lại được.
        await svc.Huy(Admin, gv.Id, "2026-11");
        Assert.Null((await svc.ThongTin(Admin, gv.Id, "2026-11")).DaTra);
        Assert.Equal(0m, await TraLuongService.TongDaTra(db, "2026-11"));
        Assert.Equal(1, await db.TraLuongs.IgnoreQueryFilters().CountAsync(x => x.Thang == "2026-11" && x.DeletedAt != null));
        await svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 2_000_000 });
        Assert.Equal(2_000_000m, await TraLuongService.TongDaTra(db, "2026-11"));

        // Huỷ khi chưa trả → 404.
        await svc.Huy(Admin, gv.Id, "2026-10");
        Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => svc.Huy(Admin, gv.Id, "2026-10"))).Status);
    }

    [Fact]
    public async Task DanhDau_LuongDoiSauKhiChuyen_412_XacNhanThiGhiSoDaChuyen()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, luong) = Tao(db, 3_450_000);
        var tt = await svc.ThongTin(Admin, gv.Id, "2026-11");

        luong.Luong = 3_500_000; // miễn một khoản trừ trong lúc người trả đang chuyển theo mã cũ
        var e = await Assert.ThrowsAsync<ApiException>(() =>
            svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = tt.SoTien }));
        Assert.Equal(412, e.Status);
        Assert.Contains("ĐỪNG chuyển lại", e.Message);
        Assert.Equal(0, await db.TraLuongs.CountAsync());

        // Xác nhận: ghi đúng số THỰC ĐÃ CHUYỂN (không phải lương mới) → bảng lương thấy lệch 50.000đ để bù.
        var t = await svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = tt.SoTien, ChapNhanLech = true });
        Assert.Equal(3_450_000m, t.SoTien);
        Assert.Equal(3_450_000m, (await db.TraLuongs.SingleAsync()).SoTien);

        // Vẫn không cho trả lần hai.
        var e2 = await Assert.ThrowsAsync<ApiException>(() =>
            svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 3_500_000 }));
        Assert.Equal(409, e2.Status);
    }

    [Fact]
    public async Task DanhDau_SoTienKhongDuong_400()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, _) = Tao(db, 2_000_000);
        var e = await Assert.ThrowsAsync<ApiException>(() =>
            svc.DanhDau(Admin, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 0, ChapNhanLech = true }));
        Assert.Equal(400, e.Status);
    }

    [Fact]
    public void TimNganHang_ShbVn_LaShb_KhongPhaiShinhan()
    {
        Assert.Equal("970443", VietQr.TimNganHang("SHB VN")?.Bin);
        Assert.Equal("970424", VietQr.TimNganHang("Shinhan Bank")?.Bin);
    }

    [Fact]
    public async Task GanTrangThai_VaoBangLuong()
    {
        await using var db = TaoDb();
        var a = await ThemGv(db);
        var b = await ThemGv(db);
        var (svc, _) = Tao(db, 1_000_000);
        await svc.DanhDau(Admin, a.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 1_000_000 });
        List<LuongNhanVien> ds = [new() { NguoiDungId = a.Id.ToString() }, new() { NguoiDungId = b.Id.ToString() }];

        await svc.GanTrangThai(ds, "2026-11");

        Assert.Equal(1_000_000m, ds[0].DaTra?.SoTien);
        Assert.Null(ds[1].DaTra);
    }

    [Fact]
    public async Task KhongPhaiAdmin_KhongThayTaiKhoan_KhongGhiDuoc()
    {
        await using var db = TaoDb();
        var gv = await ThemGv(db);
        var (svc, _) = Tao(db, 1_000_000);

        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.ThongTin(QuanLy, gv.Id, "2026-11"))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.ThongTin(gv, gv.Id, "2026-11"))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() =>
            svc.DanhDau(QuanLy, gv.Id, new DanhDauTraLuongInput { Thang = "2026-11", SoTien = 1_000_000 }))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<ApiException>(() => svc.Huy(QuanLy, gv.Id, "2026-11"))).Status);
        Assert.Equal(0, await db.TraLuongs.CountAsync());
    }

    [Fact]
    public async Task NhanVienKhongTonTai_404()
    {
        await using var db = TaoDb();
        var (svc, _) = Tao(db, 1_000_000);
        Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => svc.ThongTin(Admin, Guid.NewGuid(), "2026-11"))).Status);
    }
}
