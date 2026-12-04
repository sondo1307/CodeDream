using System.Net;
using System.Text;
using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Google;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Requests;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.Api.Tests;

/// <summary>
/// Google Drive làm kho ngoài: cây thư mục lớp trên Drive (bản giả của client Drive, không gọi Google thật), thay file cũ,
/// hàng đợi gửi nền (thành công, lỗi tạm thời → thử lại, lỗi vĩnh viễn, lỗi cấu hình), cấu hình không lộ khoá.
/// </summary>
public sealed class DriveLuuTruTests : IDisposable
{
    private const string Email = "qldt-luu-tru@du-an.iam.gserviceaccount.com";
    private const string BiMat = "KHOA-GIA-KHONG-PHAI-KHOA-THAT";

    private static readonly string KhoaJson = JsonSerializer.Serialize(new Dictionary<string, string>
    {
        ["type"] = "service_account",
        ["client_email"] = Email,
        ["private_key"] = $"-----BEGIN PRIVATE KEY-----\n{BiMat}\n-----END PRIVATE KEY-----\n",
    });

    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "cd-test-drive-" + Guid.NewGuid().ToString("N"));
    private readonly string _tenDb = Guid.NewGuid().ToString();
    private readonly AppConfig _cfg;
    private readonly IDataProtectionProvider _baoVe = new EphemeralDataProtectionProvider();
    private readonly DriveGia _drive = new();
    private readonly FactoryGia _factory;

    public DriveLuuTruTests()
    {
        _cfg = new AppConfig { LuuTruDir = _thuMuc, LuuTruToiDaByte = 5 * 1024 * 1024 };
        _factory = new FactoryGia(_drive);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_thuMuc)) Directory.Delete(_thuMuc, true); } catch (IOException) { }
    }

    // ===== Dựng sẵn =====

    private AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(_tenDb)
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private LuuTruService LuuTru(AppDb db) => new(db, _cfg, NullLogger<LuuTruService>.Instance);
    private static ThuMucLopService ThuMuc(AppDb db) => new(db, NullLogger<ThuMucLopService>.Instance);

    private DriveLuuTruService Drive(AppDb db) =>
        new(db, _cfg, _baoVe, _factory, ThuMuc(db), LuuTru(db), new TinHieuHangDoiDrive(), NullLogger<DriveLuuTruService>.Instance);

    private LuuFileLopService LuuFile(AppDb db) =>
        new(db, LuuTru(db), ThuMuc(db), [Drive(db)], NullLogger<LuuFileLopService>.Instance);

    private KhoDrive Kho() => new(_drive, DriveGia.Goc);

    private static async Task<LopHoc> ThemLop(AppDb db, string ten = "Python cơ bản 1")
    {
        var lop = new LopHoc { Id = Guid.NewGuid(), Ten = ten, KhoaHocId = Guid.NewGuid() };
        db.LopHocs.Add(lop);
        await db.SaveChangesAsync();
        return lop;
    }

    private async Task CauHinhDrive(AppDb db) =>
        await Drive(db).LuuCauHinh(new LuuCauHinhDriveInput { ThuMucGoc = DriveGia.Goc, KhoaJson = KhoaJson });

    private static MemoryStream Noi(string s) => new(Encoding.UTF8.GetBytes(s));

    private static YeuCauLuuFileLop YcDanhGia(Guid lopId, string ten, Guid nguon, string loai = LoaiFileDanhGia.CuoiBuoi) =>
        new(lopId, LoaiFileDanhGia.ThuMuc(loai), ten, "image/png", loai, nguon);

    /// <summary>Đưa mọi việc trong hàng đợi về "tới hạn" (bỏ qua giãn cách) để test không phải đợi.</summary>
    private static async Task ToiHanNgay(AppDb db)
    {
        foreach (var x in await db.HangDoiKhoNgoais.ToListAsync()) x.LanThuTiep = Vn.Now.AddSeconds(-1);
        await db.SaveChangesAsync();
    }

    // ===== Cây thư mục lớp trên Drive =====

    [Fact]
    public async Task DungCay_TrongThuMucGoc_DungCauTruc_GoiLaiKhongTaoThem()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var tml = ThuMuc(db);

        var a = await tml.DamBaoCay(Kho(), lop.Id);
        var b = await tml.DamBaoCay(Kho(), lop.Id);

        Assert.Equal(a, b);
        var lopHoc = Assert.Single(_drive.Con(DriveGia.Goc));
        Assert.Equal("Lớp học", lopHoc.Ten);
        var tmLop = Assert.Single(_drive.Con(lopHoc.Id));
        Assert.Equal("Python cơ bản 1", tmLop.Ten);
        Assert.Equal(a[ThuMucLop.Lop], tmLop.Id);
        Assert.Equal(new[] { "Video + ảnh", "Đánh giá cuối giờ", "Đánh giá định kì", "Đánh giá học thử" }.Order(StringComparer.Ordinal),
            _drive.Con(tmLop.Id).Select(x => x.Ten).Order(StringComparer.Ordinal));
        Assert.Equal(6, _drive.SoLanTaoThuMuc);
        Assert.Equal(6, await db.ThuMucLopKhos.CountAsync(x => x.Kho == KhoLuu.Drive));
    }

    [Fact]
    public async Task HaiLopTrungTen_ThuMucSauCoHauTo()
    {
        await using var db = TaoDb();
        var l1 = await ThemLop(db, "Scratch");
        var l2 = await ThemLop(db, "Scratch");
        await ThuMuc(db).DamBaoCay(Kho(), l1.Id);
        await ThuMuc(db).DamBaoCay(Kho(), l2.Id);

        var lopHoc = Assert.Single(_drive.Con(DriveGia.Goc));
        Assert.Equal(["Scratch", "Scratch (1)"], _drive.Con(lopHoc.Id).Select(x => x.Ten).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task DoiTenLop_DoiTenThuMucDrive_KhongTaoMoi()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db, "Lớp A");
        var cay = await ThuMuc(db).DamBaoCay(Kho(), lop.Id);
        var truoc = _drive.SoLanTaoThuMuc;

        (await db.LopHocs.FirstAsync(x => x.Id == lop.Id)).Ten = "Lớp A nâng cao";
        await db.SaveChangesAsync();
        await ThuMuc(db).DoiTenLop(Kho(), lop.Id);

        Assert.Equal("Lớp A nâng cao", _drive.Muc[cay[ThuMucLop.Lop]].Ten);
        Assert.Equal(truoc, _drive.SoLanTaoThuMuc);
    }

    [Fact]
    public async Task ThuMucBiXoaTrenDrive_TuTaoLai()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var cay = await ThuMuc(db).DamBaoCay(Kho(), lop.Id);
        _drive.Muc[cay[ThuMucLop.CuoiGio]].DaXoa = true;   // vào thùng rác Drive
        _drive.Muc.Remove(cay[ThuMucLop.VideoAnh]);         // xoá hẳn

        var moi = await ThuMuc(db).DamBaoCay(Kho(), lop.Id);

        Assert.NotEqual(cay[ThuMucLop.CuoiGio], moi[ThuMucLop.CuoiGio]);
        Assert.NotEqual(cay[ThuMucLop.VideoAnh], moi[ThuMucLop.VideoAnh]);
        Assert.Equal(cay[ThuMucLop.Lop], moi[ThuMucLop.Lop]);
        Assert.Equal(4, _drive.Con(cay[ThuMucLop.Lop]).Count);
    }

    [Fact]
    public async Task DongThoi_KhongTaoThuMucTrungTrenDrive()
    {
        Guid lopId;
        await using (var db = TaoDb()) lopId = (await ThemLop(db)).Id;

        await Task.WhenAll(Enumerable.Range(0, 6).Select(async i =>
        {
            await using var db = TaoDb();
            await ThuMuc(db).LuuFile(Kho(), new YeuCauLuuFileLop(lopId, ThuMucLop.VideoAnh, $"anh-{i}.png", "image/png"), Noi("x" + i));
        }));

        Assert.Equal(6, _drive.SoLanTaoThuMuc);
        Assert.Equal(6, _drive.Muc.Values.Count(x => !x.LaThuMuc));
    }

    [Fact]
    public async Task LuuLaiCungDanhGia_CapNhatFileCu_KhongTaoBanTrung()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var nguon = Guid.NewGuid();
        var tml = ThuMuc(db);

        var (id1, thuMuc) = await tml.LuuFile(Kho(), YcDanhGia(lop.Id, "2026-12-01 Buổi 5 - Lớp.png", nguon), Noi("ban 1"));
        // Ai đó chuyển file đi chỗ khác trên Drive: lưu lại thì đưa về đúng thư mục.
        _drive.Muc[id1].Cha = [DriveGia.Goc];
        var (id2, _) = await tml.LuuFile(Kho(), YcDanhGia(lop.Id, "2026-12-01 Buổi 5 - Lớp mới.png", nguon), Noi("ban 2"));

        Assert.Equal(id1, id2);
        Assert.Equal(1, _drive.SoLanTaoFile);
        Assert.Equal(1, _drive.SoLanCapNhat);
        var f = _drive.Muc[id1];
        Assert.Equal("ban 2", f.NoiDung);
        Assert.Equal("2026-12-01 Buổi 5 - Lớp mới.png", f.Ten);
        Assert.Equal([thuMuc], f.Cha);
        Assert.Equal("Đánh giá cuối giờ", _drive.Muc[thuMuc].Ten);

        // File cũ đã vào thùng rác Drive: tạo file mới.
        f.DaXoa = true;
        var (id3, _) = await tml.LuuFile(Kho(), YcDanhGia(lop.Id, "x.png", nguon), Noi("ban 3"));
        Assert.NotEqual(id1, id3);
        Assert.Equal(id3, (await db.TepDanhGiaKhos.SingleAsync(x => x.Kho == KhoLuu.Drive)).MaTep);
    }

    // ===== Hàng đợi =====

    [Fact]
    public async Task HangDoi_ThanhCong_GuiLenDungThuMucXoaDongVaFileTam()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);

        await d.XepHang(YcDanhGia(lop.Id, "phieu.pdf", Guid.NewGuid(), LoaiFileDanhGia.HocThu), Noi("pdf"));
        var dong = await db.HangDoiKhoNgoais.SingleAsync();
        Assert.True(File.Exists(Path.Combine(d.ThuMucHangDoi, dong.TepTam!)));

        Assert.Equal(1, await d.XuLyMotLuot());

        Assert.False(await db.HangDoiKhoNgoais.AnyAsync());
        Assert.Empty(Directory.GetFiles(d.ThuMucHangDoi));
        var f = Assert.Single(_drive.Muc.Values, x => !x.LaThuMuc);
        Assert.Equal("pdf", f.NoiDung);
        Assert.Equal("Đánh giá học thử", _drive.Muc[f.Cha.Single()].Ten);
    }

    [Fact]
    public async Task HangDoi_ChuaCauHinh_KhongGuiVaGiuNguyen()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var d = Drive(db);
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("v"));

        Assert.Equal(0, await d.XuLyMotLuot());
        var dong = await db.HangDoiKhoNgoais.SingleAsync();
        Assert.Equal(TrangThaiHangDoi.Cho, dong.TrangThai);
        Assert.Equal(0, dong.SoLanThu);
        Assert.Equal(0, _factory.SoLanTao);
    }

    [Fact]
    public async Task HangDoi_LoiTamThoi_ThuLaiCoGianCach_RoiThanhCong()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("video"));
        _drive.LoiSap.Enqueue(new LoiDrive("Google Drive đang quá tải", LoaiLoiDrive.TamThoi));

        Assert.Equal(0, await d.XuLyMotLuot());
        var dong = await db.HangDoiKhoNgoais.AsNoTracking().SingleAsync();
        Assert.Equal(TrangThaiHangDoi.Cho, dong.TrangThai);
        Assert.Equal(1, dong.SoLanThu);
        Assert.Contains("quá tải", dong.LoiCuoi);
        Assert.True(dong.LanThuTiep > Vn.Now.AddSeconds(20));

        Assert.Equal(0, await d.XuLyMotLuot());   // chưa tới hạn: không gửi
        await ToiHanNgay(db);
        Assert.Equal(1, await d.XuLyMotLuot());
        Assert.False(await db.HangDoiKhoNgoais.AnyAsync());
        Assert.Equal("video", Assert.Single(_drive.Muc.Values, x => !x.LaThuMuc).NoiDung);
    }

    [Fact]
    public void GianCach_GapDoi_ToiDaMotGio()
    {
        Assert.Equal(TimeSpan.FromSeconds(30), DriveLuuTruService.GianCach(1));
        Assert.Equal(TimeSpan.FromSeconds(60), DriveLuuTruService.GianCach(2));
        Assert.Equal(TimeSpan.FromSeconds(120), DriveLuuTruService.GianCach(3));
        Assert.Equal(TimeSpan.FromHours(1), DriveLuuTruService.GianCach(20));
    }

    [Fact]
    public async Task HangDoi_QuaSoLanThu_DungLai()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("v"));

        for (var i = 0; i < DriveLuuTruService.SoLanThuToiDa; i++)
        {
            _drive.LoiSap.Enqueue(new LoiDrive("Lỗi mạng", LoaiLoiDrive.TamThoi));
            await ToiHanNgay(db);
            await d.XuLyMotLuot();
        }

        var dong = await db.HangDoiKhoNgoais.AsNoTracking().SingleAsync();
        Assert.Equal(TrangThaiHangDoi.Loi, dong.TrangThai);
        Assert.Equal(DriveLuuTruService.SoLanThuToiDa, dong.SoLanThu);
    }

    [Fact]
    public async Task HangDoi_LoiVinhVien_DungNgay_AdminGuiLaiThanhCong()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("v"));
        _drive.LoiSap.Enqueue(new LoiDrive("Google Drive từ chối yêu cầu (400).", LoaiLoiDrive.VinhVien));

        await d.XuLyMotLuot();
        var ds = await d.DanhSach();
        var m = Assert.Single(ds);
        Assert.Equal(TrangThaiHangDoi.Loi, m.TrangThai);
        Assert.Equal(1, m.SoLanThu);
        Assert.Equal("Video + ảnh", m.ThuMuc);
        Assert.Equal("Python cơ bản 1", m.TenLop);
        Assert.Equal(1, (await d.TrangThai()).SoLoi);

        await d.XuLyMotLuot();   // đã dừng: không tự thử nữa
        Assert.Equal(TrangThaiHangDoi.Loi, (await db.HangDoiKhoNgoais.AsNoTracking().SingleAsync()).TrangThai);

        Assert.Equal(1, await d.GuiLai(null));
        Assert.Equal(1, await d.XuLyMotLuot());
        Assert.Empty(await d.DanhSach());
    }

    [Fact]
    public async Task HangDoi_LoiCauHinh_DungLuot_KhongDungFileSau()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "a.mp4", "video/mp4"), Noi("a"));
        await d.XepHang(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "b.mp4", "video/mp4"), Noi("b"));
        _drive.LoiSap.Enqueue(new LoiDrive("Tài khoản dịch vụ không có quyền ghi", LoaiLoiDrive.CauHinh));

        await d.XuLyMotLuot();

        var ds = await db.HangDoiKhoNgoais.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync();
        Assert.Equal([1, 0], ds.Select(x => x.SoLanThu));
        Assert.All(ds, x => Assert.Equal(TrangThaiHangDoi.Cho, x.TrangThai));
    }

    [Fact]
    public async Task HangDoi_FileDanhGiaLuuLai_BanMoiThayBanCuTrongHangDoi()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var d = Drive(db);
        var nguon = Guid.NewGuid();
        await d.XepHang(YcDanhGia(lop.Id, "a.png", nguon), Noi("cu"));
        await d.XepHang(YcDanhGia(lop.Id, "a.png", nguon), Noi("moi"));

        Assert.Equal(1, await db.HangDoiKhoNgoais.CountAsync());
        Assert.Single(Directory.GetFiles(d.ThuMucHangDoi));
        await d.XuLyMotLuot();
        Assert.Equal("moi", Assert.Single(_drive.Muc.Values, x => !x.LaThuMuc).NoiDung);
    }

    [Fact]
    public async Task HangDoi_DoiTenLop_DoiTenThuMucDrive()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db, "Cũ");
        await CauHinhDrive(db);
        var d = Drive(db);
        var cay = await ThuMuc(db).DamBaoCay(Kho(), lop.Id);

        (await db.LopHocs.FirstAsync(x => x.Id == lop.Id)).Ten = "Mới";
        await db.SaveChangesAsync();
        await d.DoiTenLop(lop.Id);
        await d.DoiTenLop(lop.Id);   // trùng: chỉ một việc
        Assert.Equal(1, await db.HangDoiKhoNgoais.CountAsync());

        await d.XuLyMotLuot();
        Assert.Equal("Mới", _drive.Muc[cay[ThuMucLop.Lop]].Ten);
    }

    [Fact]
    public async Task HangDoi_LuuVaoMayChu_KhongMatFile()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var d = Drive(db);
        await d.XepHang(YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("anh"));
        var id = (await db.HangDoiKhoNgoais.SingleAsync()).Id;

        await d.LuuVaoMayChu(id);

        Assert.False(await db.HangDoiKhoNgoais.AnyAsync());
        var tep = await db.TepLuuTrus.SingleAsync(x => !x.LaThuMuc);
        Assert.Equal("a.png", tep.Ten);
        Assert.Equal("Đánh giá cuối giờ", (await db.TepLuuTrus.SingleAsync(x => x.Id == tep.ThuMucChaId)).Ten);
    }

    [Fact]
    public async Task CaHai_MayChuGhiNgay_DriveQuaHangDoi()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var lf = LuuFile(db);
        await lf.LuuCauHinh(new LuuCauHinhLuuTruInput { CheDo = CheDoLuuTru.CaHai });

        var kq = await lf.Luu(YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("anh"));

        Assert.NotNull(kq.TepId);
        Assert.True(kq.DaXepHangDrive);
        Assert.Empty(_drive.Muc.Values.Where(x => !x.LaThuMuc));   // chưa gửi: không chặn người dùng
        await Drive(db).XuLyMotLuot();
        Assert.Equal("anh", Assert.Single(_drive.Muc.Values, x => !x.LaThuMuc).NoiDung);
    }

    [Fact]
    public async Task ChiDrive_KhongGhiMayChu_GiuFileTamToiKhiGuiXong()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        var lf = LuuFile(db);
        await lf.LuuCauHinh(new LuuCauHinhLuuTruInput { CheDo = CheDoLuuTru.Drive });

        var kq = await lf.Luu(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("video"));

        Assert.Null(kq.TepId);
        Assert.False(await db.TepLuuTrus.AnyAsync(x => !x.LaThuMuc));
        var d = Drive(db);
        Assert.Single(Directory.GetFiles(d.ThuMucHangDoi));
        await d.XuLyMotLuot();
        Assert.Empty(Directory.GetFiles(d.ThuMucHangDoi));
        Assert.Equal("video", Assert.Single(_drive.Muc.Values, x => !x.LaThuMuc).NoiDung);
    }

    // ===== Cấu hình =====

    [Fact]
    public async Task CauHinh_KhoaMaHoaTrongCsdl_KhongTraRaApi()
    {
        await using var db = TaoDb();
        var d = Drive(db);
        Assert.False((await d.TrangThai()).SanSang);

        await CauHinhDrive(db);

        var luu = await db.CauHinhs.AsNoTracking().SingleAsync(x => x.Ma == CauHinhMa.DriveKhoaSecret);
        Assert.DoesNotContain(BiMat, luu.GiaTri);
        Assert.DoesNotContain("private_key", luu.GiaTri);
        var dto = await LuuFile(db).LayCauHinh();
        Assert.True(dto.CoDrive && dto.DriveSanSang);
        Assert.Equal(Email, dto.DriveEmail);
        Assert.Equal(DriveGia.Goc, dto.DriveThuMucGoc);
        var json = JsonSerializer.Serialize(dto, CodeDream.Shared.Json.Options);
        Assert.DoesNotContain(BiMat, json);
        Assert.DoesNotContain("private", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("khoa", json, StringComparison.OrdinalIgnoreCase);

        // Lưu lại folder id mà không gửi khoá: giữ khoá cũ.
        await d.LuuCauHinh(new LuuCauHinhDriveInput { ThuMucGoc = DriveGia.Goc });
        Assert.True((await d.TrangThai()).SanSang);

        // Xoá khoá: không còn sẵn sàng.
        await d.LuuCauHinh(new LuuCauHinhDriveInput { XoaKhoa = true });
        var tt = await d.TrangThai();
        Assert.False(tt.SanSang);
        Assert.Null(tt.Email);
    }

    [Fact]
    public async Task CauHinh_KhoaDoMayKhacMaHoa_BaoTaiLai()
    {
        await using var db = TaoDb();
        await CauHinhDrive(db);
        var mayKhac = new DriveLuuTruService(db, _cfg, new EphemeralDataProtectionProvider(), _factory, ThuMuc(db), LuuTru(db),
            new TinHieuHangDoiDrive(), NullLogger<DriveLuuTruService>.Instance);

        var tt = await mayKhac.TrangThai();
        Assert.False(tt.SanSang);
        Assert.Contains("tải lại file khoá", tt.MoTa);
    }

    [Theory]
    [InlineData("không phải json")]
    [InlineData("{\"type\":\"authorized_user\",\"client_email\":\"a@b.c\",\"private_key\":\"x\"}")]
    [InlineData("{\"type\":\"service_account\",\"client_email\":\"a@b.c\"}")]
    public async Task CauHinh_FileKhoaSai_400(string khoa)
    {
        await using var db = TaoDb();
        var e = await Assert.ThrowsAsync<ApiException>(() => Drive(db).LuuCauHinh(new LuuCauHinhDriveInput { ThuMucGoc = DriveGia.Goc, KhoaJson = khoa }));
        Assert.Equal(400, e.Status);
        Assert.False(await db.CauHinhs.AnyAsync(x => x.Ma == CauHinhMa.DriveKhoaSecret));
    }

    [Theory]
    [InlineData("1AbC-d_EfGhIjK", "1AbC-d_EfGhIjK")]
    [InlineData("https://drive.google.com/drive/folders/1AbC-d_EfGhIjK?usp=sharing", "1AbC-d_EfGhIjK")]
    [InlineData("https://drive.google.com/drive/u/0/folders/1AbC-d_EfGhIjK", "1AbC-d_EfGhIjK")]
    [InlineData("https://drive.google.com/open?id=1AbC-d_EfGhIjK", "1AbC-d_EfGhIjK")]
    public void FolderId_DocTuIdHoacLink(string vao, string ra) => Assert.Equal(ra, DriveLuuTruService.DocFolderId(vao));

    [Theory]
    [InlineData("abc")]
    [InlineData("1AbC' or name='x")]
    public void FolderId_Sai_400(string vao) => Assert.Throws<ApiException>(() => DriveLuuTruService.DocFolderId(vao));

    [Fact]
    public async Task DoiThuMucGoc_QuenIdDriveCu()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        await CauHinhDrive(db);
        await ThuMuc(db).LuuFile(Kho(), YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("a"));
        Assert.True(await db.ThuMucLopKhos.AnyAsync(x => x.Kho == KhoLuu.Drive));

        await Drive(db).LuuCauHinh(new LuuCauHinhDriveInput { ThuMucGoc = "thu-muc-goc-moi" });

        Assert.False(await db.ThuMucLopKhos.AnyAsync(x => x.Kho == KhoLuu.Drive));
        Assert.False(await db.TepDanhGiaKhos.AnyAsync(x => x.Kho == KhoLuu.Drive));
    }

    [Fact]
    public async Task KiemTraKetNoi_TaoVaXoaFileThu()
    {
        await using var db = TaoDb();
        await CauHinhDrive(db);

        var tb = await Drive(db).KiemTraKetNoi();

        Assert.Contains("Kết nối tốt", tb);
        Assert.Contains(Email, tb);
        Assert.Equal(1, _drive.SoLanTaoFile);
        Assert.All(_drive.Muc.Values.Where(x => !x.LaThuMuc), x => Assert.True(x.DaXoa));   // file thử đã vào thùng rác
        Assert.Contains("thùng rác", tb);
    }

    /// <summary>Content manager trên Shared Drive: tạo được file nhưng không dọn được file thử → vẫn báo kết nối tốt, kèm nhắc xoá tay.</summary>
    [Fact]
    public async Task KiemTraKetNoi_KhongDonDuocFileThu_VanBaoThanhCong()
    {
        await using var db = TaoDb();
        await CauHinhDrive(db);
        _drive.KhongChoVaoThungRac = true;

        var tb = await Drive(db).KiemTraKetNoi();

        Assert.Contains("Kết nối tốt", tb);
        Assert.Contains("xoá tay", tb);
        Assert.Equal(1, _drive.SoLanTaoFile);
    }

    [Fact]
    public async Task KiemTraKetNoi_ChuaChiaSe_BaoLoiTiengViet()
    {
        await using var db = TaoDb();
        await Drive(db).LuuCauHinh(new LuuCauHinhDriveInput { ThuMucGoc = "thu-muc-chua-chia-se", KhoaJson = KhoaJson });

        var e = await Assert.ThrowsAsync<ApiException>(() => Drive(db).KiemTraKetNoi());
        Assert.Contains("chưa được chia sẻ", e.Message);
        Assert.Contains(Email, e.Message);

        await using var db2 = TaoDb();
        var chuaCauHinh = await Assert.ThrowsAsync<ApiException>(() => Drive(db2).KiemTraKetNoi());
        Assert.Equal(400, chuaCauHinh.Status);
    }

    [Fact]
    public async Task KiemTraKetNoi_KhongCoQuyenGhi_BaoLoi()
    {
        await using var db = TaoDb();
        await CauHinhDrive(db);
        _drive.LoiSap.Enqueue(new LoiDrive("Tài khoản dịch vụ không có quyền ghi vào thư mục", LoaiLoiDrive.CauHinh));

        var e = await Assert.ThrowsAsync<ApiException>(() => Drive(db).KiemTraKetNoi());
        Assert.Contains("không có quyền ghi", e.Message);
    }

    // ===== Phân loại lỗi Google =====

    private static GoogleApiException LoiGoogle(HttpStatusCode ma, string lyDo = "", string thongBao = "") =>
        new("drive", thongBao) { HttpStatusCode = ma, Error = new RequestError { Code = (int)ma, Message = thongBao, Errors = [new SingleError { Reason = lyDo }] } };

    [Fact]
    public void PhanLoaiLoiGoogle()
    {
        Assert.Equal(LoaiLoiDrive.TamThoi, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.TooManyRequests))!.Loai);
        Assert.Equal(LoaiLoiDrive.TamThoi, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.ServiceUnavailable))!.Loai);
        Assert.Equal(LoaiLoiDrive.TamThoi, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.Forbidden, "userRateLimitExceeded"))!.Loai);
        Assert.Equal(LoaiLoiDrive.CauHinh, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.Forbidden, "insufficientFilePermissions"))!.Loai);
        Assert.Contains("Shared Drive", DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.Forbidden, "storageQuotaExceeded"))!.Message);
        Assert.Contains("Drive API", DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.Forbidden, "accessNotConfigured"))!.Message);
        Assert.Equal(LoaiLoiDrive.CauHinh, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.Unauthorized))!.Loai);
        Assert.Equal(LoaiLoiDrive.CauHinh, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.NotFound))!.Loai);
        Assert.Equal(LoaiLoiDrive.VinhVien, DriveApiGoogle.DoiLoi(LoiGoogle(HttpStatusCode.BadRequest))!.Loai);
        Assert.Equal(LoaiLoiDrive.CauHinh, DriveApiGoogle.DoiLoi(new TokenResponseException(new TokenErrorResponse { Error = "invalid_grant" }))!.Loai);
        Assert.Equal(LoaiLoiDrive.TamThoi, DriveApiGoogle.DoiLoi(new HttpRequestException("mất mạng"))!.Loai);
        Assert.Null(DriveApiGoogle.DoiLoi(new OperationCanceledException()));
        Assert.Equal(LoaiLoiDrive.VinhVien, DriveLuuTruService.PhanLoai(ApiException.NotFound("Không tìm thấy lớp")).Loai);
    }

    [Fact]
    public void KhoaDichVu_DocEmail() => Assert.Equal(Email, KhoaDichVu.DocEmail(KhoaJson));

    /// <summary>Client Drive thật dựng được từ file khoá (khoá RSA sinh tại chỗ, không gọi Google); khoá hỏng thì báo lỗi cấu hình.</summary>
    [Fact]
    public void DriveApiGoogle_DungTuKhoaJson()
    {
        using var rsa = System.Security.Cryptography.RSA.Create(2048);
        string Json(string pem) => JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["type"] = "service_account", ["client_email"] = Email, ["private_key"] = pem,
            ["private_key_id"] = "abc", ["client_id"] = "123", ["token_uri"] = "https://oauth2.googleapis.com/token",
        });

        var api = new DriveApiGoogle(Json(rsa.ExportPkcs8PrivateKeyPem()));
        Assert.Equal(Email, api.Email);

        var e = Assert.Throws<LoiDrive>(() => new DriveApiGoogle(Json("-----BEGIN PRIVATE KEY-----\nhong\n-----END PRIVATE KEY-----\n")));
        Assert.Equal(LoaiLoiDrive.CauHinh, e.Loai);
    }

    [Fact]
    public void ThoatChuoiTruyVan() => Assert.Equal("a\\'b\\\\c", DriveApiGoogle.ThoatChuoi("a'b\\c"));

    // ===== Bản giả =====

    private sealed class FactoryGia(DriveGia drive) : IDriveApiFactory
    {
        public int SoLanTao { get; private set; }

        public IDriveApi Tao(string khoaJson)
        {
            SoLanTao++;
            Assert.Contains(BiMat, khoaJson);   // nhận đúng khoá đã giải mã
            return drive;
        }
    }

    /// <summary>Google Drive giả trong bộ nhớ: cây thư mục, file, thùng rác; LoiSap = lỗi ném ở lần ghi kế tiếp.</summary>
    private sealed class DriveGia : IDriveApi
    {
        public const string Goc = "goc-drive";

        public sealed class MucGia
        {
            public string Id = "";
            public string Ten = "";
            public bool LaThuMuc;
            public bool DaXoa;
            public List<string> Cha = [];
            public string? NoiDung;
        }

        private readonly object _khoa = new();
        private int _dem;
        public Dictionary<string, MucGia> Muc { get; } = new();
        public System.Collections.Concurrent.ConcurrentQueue<LoiDrive> LoiSap { get; } = new();
        public int SoLanTaoThuMuc;
        public int SoLanTaoFile;
        public int SoLanCapNhat;
        public bool KhongChoVaoThungRac;

        public DriveGia() => Muc[Goc] = new MucGia { Id = Goc, Ten = "QLĐT", LaThuMuc = true };

        public string Email => DriveLuuTruTests.Email;

        public List<MucGia> Con(string cha)
        {
            lock (_khoa) return Muc.Values.Where(x => x.Cha.Contains(cha) && !x.DaXoa).ToList();
        }

        private void NemLoi()
        {
            if (LoiSap.TryDequeue(out var e)) throw e;
        }

        private static DriveMuc Sang(MucGia m) => new(m.Id, m.Ten, m.LaThuMuc, m.DaXoa, m.Cha.ToList());

        public async Task<DriveMuc?> Lay(string id, CancellationToken ct = default)
        {
            await Task.Yield();
            lock (_khoa) return Muc.TryGetValue(id, out var m) ? Sang(m) : null;
        }

        public async Task<List<DriveMuc>> TimThuMuc(string chaId, string ten, CancellationToken ct = default)
        {
            await Task.Yield();
            lock (_khoa)
            {
                if (!Muc.ContainsKey(chaId)) throw new LoiDrive("Không thấy thư mục", LoaiLoiDrive.CauHinh);
                return Muc.Values.Where(x => x.Cha.Contains(chaId) && x.LaThuMuc && !x.DaXoa && x.Ten == ten).Select(Sang).ToList();
            }
        }

        public async Task<string> TaoThuMuc(string chaId, string ten, CancellationToken ct = default)
        {
            await Task.Yield();
            NemLoi();
            lock (_khoa)
            {
                SoLanTaoThuMuc++;
                var id = $"tm-{++_dem}";
                Muc[id] = new MucGia { Id = id, Ten = ten, LaThuMuc = true, Cha = [chaId] };
                return id;
            }
        }

        public async Task DoiTen(string id, string ten, CancellationToken ct = default)
        {
            await Task.Yield();
            NemLoi();
            lock (_khoa) Muc[id].Ten = ten;
        }

        public async Task<string> TaoFile(string chaId, string ten, string loaiNoiDung, Stream noiDung, CancellationToken ct = default)
        {
            NemLoi();
            var nd = await new StreamReader(noiDung).ReadToEndAsync(ct);
            lock (_khoa)
            {
                if (!Muc.ContainsKey(chaId)) throw new LoiDrive("Không thấy thư mục", LoaiLoiDrive.CauHinh);
                SoLanTaoFile++;
                var id = $"f-{++_dem}";
                Muc[id] = new MucGia { Id = id, Ten = ten, Cha = [chaId], NoiDung = nd };
                return id;
            }
        }

        public async Task CapNhatFile(string id, string ten, string loaiNoiDung, Stream noiDung, string? themCha, IReadOnlyList<string> boCha, CancellationToken ct = default)
        {
            NemLoi();
            var nd = await new StreamReader(noiDung).ReadToEndAsync(ct);
            lock (_khoa)
            {
                SoLanCapNhat++;
                var m = Muc[id];
                m.Ten = ten;
                m.NoiDung = nd;
                m.Cha.RemoveAll(boCha.Contains);
                if (themCha is not null) m.Cha.Add(themCha);
            }
        }

        public async Task VaoThungRac(string id, CancellationToken ct = default)
        {
            await Task.Yield();
            NemLoi();
            if (KhongChoVaoThungRac) throw new LoiDrive("Tài khoản dịch vụ không có quyền ghi vào thư mục", LoaiLoiDrive.CauHinh);
            lock (_khoa) Muc[id].DaXoa = true;
        }
    }
}
