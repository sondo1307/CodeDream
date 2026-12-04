using System.Text;
using System.Text.Json;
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
/// Tự lưu file đánh giá vào thư mục lớp: cây "Lớp học / &lt;tên lớp&gt; / 4 thư mục con" trong Lưu trữ máy chủ,
/// thay bản cũ khi lưu lại, chế độ lưu (máy chủ / Google Drive / cả hai) và phân quyền.
/// Kho lưu trữ chạy thật trên InMemory + thư mục tạm (không đụng thư mục lưu trữ thật).
/// </summary>
public sealed class LuuFileLopTests : IDisposable
{
    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "cd-test-luu-tru-" + Guid.NewGuid().ToString("N"));
    private readonly string _tenDb = Guid.NewGuid().ToString();
    private readonly AppConfig _cfg;

    public LuuFileLopTests() => _cfg = new AppConfig { LuuTruDir = _thuMuc, LuuTruToiDaByte = 5 * 1024 * 1024 };

    public void Dispose()
    {
        try { if (Directory.Exists(_thuMuc)) Directory.Delete(_thuMuc, true); } catch (IOException) { }
    }

    private AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(_tenDb)
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private LuuTruService LuuTru(AppDb db) => new(db, _cfg, NullLogger<LuuTruService>.Instance);
    private static ThuMucLopService ThuMuc(AppDb db) => new(db, NullLogger<ThuMucLopService>.Instance);

    private LuuFileLopService LuuFile(AppDb db, params IKhoNgoai[] ngoai) =>
        new(db, LuuTru(db), ThuMuc(db), ngoai, NullLogger<LuuFileLopService>.Instance);

    private static async Task<LopHoc> ThemLop(AppDb db, string ten = "Python cơ bản 1", Guid? gv = null, Guid? ql = null)
    {
        var lop = new LopHoc { Id = Guid.NewGuid(), Ten = ten, KhoaHocId = Guid.NewGuid(), GiaoVienId = gv, QuanLyId = ql };
        db.LopHocs.Add(lop);
        await db.SaveChangesAsync();
        return lop;
    }

    private static NguoiDung Nguoi(params string[] vaiTro) =>
        new() { Id = Guid.NewGuid(), HoTen = "Người thử", VaiTros = vaiTro.Select(v => new VaiTro { Ma = v }).ToList() };

    private static MemoryStream Noi(string s) => new(Encoding.UTF8.GetBytes(s));

    private static YeuCauLuuFileLop YcDanhGia(Guid lopId, string ten, Guid nguon, string loai = LoaiFileDanhGia.CuoiBuoi) =>
        new(lopId, LoaiFileDanhGia.ThuMuc(loai), ten, "image/png", loai, nguon);

    private async Task<string> NoiDungFile(AppDb db, Guid tepId)
    {
        var (noi, _) = await LuuTru(db).MoFile(tepId, false);
        using var r = new StreamReader(noi);
        return await r.ReadToEndAsync();
    }

    private static Task<List<TepLuuTru>> Con(AppDb db, Guid? cha) =>
        db.TepLuuTrus.AsNoTracking().Where(x => x.ThuMucChaId == cha && x.VaoThungRacLuc == null).OrderBy(x => x.Ten).ToListAsync();

    // ===== Cây thư mục lớp =====

    [Fact]
    public async Task DungCay_DungTenVaCauTruc_GoiLaiKhongTaoThem()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db);

        var a = await lf.ThuMucMayChu(lop.Id);
        var b = await lf.ThuMucMayChu(lop.Id);

        Assert.Equal(a.ThuMucLopId, b.ThuMucLopId);
        Assert.Equal(a.ThuMucCon, b.ThuMucCon);
        var goc = Assert.Single(await Con(db, null));
        Assert.Equal("Lớp học", goc.Ten);
        var thuMucLop = Assert.Single(await Con(db, goc.Id));
        Assert.Equal("Python cơ bản 1", thuMucLop.Ten);
        Assert.Equal(a.ThuMucLopId, thuMucLop.Id);
        Assert.Equal(new[] { "Đánh giá cuối giờ", "Đánh giá định kì", "Đánh giá học thử", "Video + ảnh" }.Order(StringComparer.Ordinal),
            (await Con(db, thuMucLop.Id)).Select(x => x.Ten).Order(StringComparer.Ordinal));
        Assert.Equal(6, await db.TepLuuTrus.CountAsync());   // chỉ thư mục, chưa có file
        Assert.Equal(6, await db.ThuMucLopKhos.CountAsync());   // gốc + lớp + 4 con
    }

    [Fact]
    public async Task HaiLop_DungChungGocLopHoc_TrungTenThiTachThuMuc()
    {
        await using var db = TaoDb();
        var lop1 = await ThemLop(db, "Scratch");
        var lop2 = await ThemLop(db, "Scratch");
        var lf = LuuFile(db);

        var a = await lf.ThuMucMayChu(lop1.Id);
        var b = await lf.ThuMucMayChu(lop2.Id);

        Assert.NotEqual(a.ThuMucLopId, b.ThuMucLopId);
        var goc = Assert.Single(await Con(db, null));
        Assert.Equal(["Scratch", "Scratch (1)"], (await Con(db, goc.Id)).Select(x => x.Ten));
    }

    [Fact]
    public async Task NhanThuMucLopHocAdminTaoSan()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var san = await LuuTru(db).TaoThuMuc(new TaoThuMucInput { Ten = "Lớp học" }, Guid.Empty);

        await LuuFile(db).ThuMucMayChu(lop.Id);

        var goc = Assert.Single(await Con(db, null));
        Assert.Equal(san.Id, goc.Id);
    }

    [Fact]
    public async Task DoiTenLop_DoiTenThuMuc_KhongTaoMoi()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db, "Lớp A");
        var lf = LuuFile(db);
        var cay = await lf.ThuMucMayChu(lop.Id);

        var l = await db.LopHocs.FirstAsync(x => x.Id == lop.Id);
        l.Ten = "Lớp A / nâng cao";   // có ký tự cấm trong tên thư mục
        await db.SaveChangesAsync();
        await lf.DoiTenLop(lop.Id);

        var tm = await db.TepLuuTrus.AsNoTracking().FirstAsync(x => x.Id == cay.ThuMucLopId);
        Assert.Equal("Lớp A - nâng cao", tm.Ten);
        Assert.Equal(cay.ThuMucLopId, (await lf.ThuMucMayChu(lop.Id)).ThuMucLopId);

        // Đổi tên lần nữa mà không gọi DoiTenLop: lần dựng cây sau tự đổi theo.
        l.Ten = "Lớp B";
        await db.SaveChangesAsync();
        var cay2 = await lf.ThuMucMayChu(lop.Id);
        Assert.Equal(cay.ThuMucLopId, cay2.ThuMucLopId);
        Assert.Equal("Lớp B", (await db.TepLuuTrus.AsNoTracking().FirstAsync(x => x.Id == cay.ThuMucLopId)).Ten);
        Assert.Equal(6, await db.TepLuuTrus.CountAsync(x => x.LaThuMuc));
    }

    [Fact]
    public async Task ThuMucBiXoaBangTay_TuTaoLai()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db);
        var cay = await lf.ThuMucMayChu(lop.Id);

        // Xoá thư mục con "Video + ảnh" → tạo lại riêng nó.
        await LuuTru(db).VaoThungRac(cay.ThuMucCon[ThuMucLop.VideoAnh]);
        var cay2 = await lf.ThuMucMayChu(lop.Id);
        Assert.NotEqual(cay.ThuMucCon[ThuMucLop.VideoAnh], cay2.ThuMucCon[ThuMucLop.VideoAnh]);
        Assert.Equal(cay.ThuMucCon[ThuMucLop.CuoiGio], cay2.ThuMucCon[ThuMucLop.CuoiGio]);

        // Xoá cả "Lớp học" → dựng lại cả cây, ánh xạ trỏ sang thư mục mới.
        var goc = (await Con(db, null)).Single();
        await LuuTru(db).VaoThungRac(goc.Id);
        var cay3 = await lf.ThuMucMayChu(lop.Id);
        Assert.NotEqual(cay.ThuMucLopId, cay3.ThuMucLopId);
        var gocMoi = Assert.Single(await Con(db, null));
        Assert.NotEqual(goc.Id, gocMoi.Id);
        Assert.Equal(cay3.ThuMucLopId, Assert.Single(await Con(db, gocMoi.Id)).Id);
        Assert.Equal(6, await db.ThuMucLopKhos.CountAsync());
    }

    [Fact]
    public async Task HaiYeuCauDongThoi_KhongTaoThuMucTrung()
    {
        Guid lopId;
        await using (var db = TaoDb()) lopId = (await ThemLop(db)).Id;

        var viec = Enumerable.Range(0, 6).Select(async i =>
        {
            await using var db = TaoDb();
            var lf = LuuFile(db);
            await lf.Luu(new YeuCauLuuFileLop(lopId, ThuMucLop.VideoAnh, $"anh-{i}.png", "image/png"), Noi("x" + i));
        });
        await Task.WhenAll(viec);

        await using var kt = TaoDb();
        Assert.Single(await Con(kt, null));
        Assert.Equal(6, await kt.TepLuuTrus.CountAsync(x => x.LaThuMuc));
        Assert.Equal(6, await kt.TepLuuTrus.CountAsync(x => !x.LaThuMuc));
        Assert.Equal(6, await kt.ThuMucLopKhos.CountAsync());
    }

    // ===== Ghi file đánh giá =====

    [Theory]
    [InlineData(LoaiFileDanhGia.CuoiBuoi, ThuMucLop.CuoiGio)]
    [InlineData(LoaiFileDanhGia.CuoiKhoa, ThuMucLop.DinhKi)]
    [InlineData(LoaiFileDanhGia.HocThu, ThuMucLop.HocThu)]
    public void AnhXa_LoaiDanhGia_SangThuMuc(string loai, string thuMuc) => Assert.Equal(thuMuc, LoaiFileDanhGia.ThuMuc(loai));

    [Fact]
    public void AnhXa_LoaiPhieu_SangLoaiFile()
    {
        Assert.Equal(LoaiFileDanhGia.CuoiKhoa, LoaiFileDanhGia.TuPhieu(LoaiPhieuDanhGia.CuoiKhoa));
        Assert.Equal(LoaiFileDanhGia.HocThu, LoaiFileDanhGia.TuPhieu(LoaiPhieuDanhGia.HocThu));
    }

    [Fact]
    public async Task LuuLaiCungDanhGia_ThayBanCu_KhongDeBanTrung()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db);
        var buoi = Guid.NewGuid();

        var a = await lf.Luu(YcDanhGia(lop.Id, "2026-12-01 Buổi 5 - Python cơ bản 1.png", buoi), Noi("ban 1"));
        var b = await lf.Luu(YcDanhGia(lop.Id, "2026-12-01 Buổi 5 - Python cơ bản 1.png", buoi), Noi("ban 2 dai hon"));

        Assert.Equal(a.TepId, b.TepId);
        Assert.Equal(a.ThuMucId, b.ThuMucId);
        var tep = Assert.Single(await Con(db, a.ThuMucId));
        Assert.Equal("2026-12-01 Buổi 5 - Python cơ bản 1.png", tep.Ten);
        Assert.Equal(13, tep.KichThuoc);
        Assert.Equal("ban 2 dai hon", await NoiDungFile(db, tep.Id));
        Assert.Contains("Đánh giá cuối giờ", b.ThongBao);

        // Đánh giá khác cùng tên file: file riêng, tự thêm (1).
        var c = await lf.Luu(YcDanhGia(lop.Id, "2026-12-01 Buổi 5 - Python cơ bản 1.png", Guid.NewGuid()), Noi("buoi khac"));
        Assert.NotEqual(a.TepId, c.TepId);
        Assert.Equal(2, (await Con(db, a.ThuMucId)).Count);
        Assert.Equal("ban 2 dai hon", await NoiDungFile(db, a.TepId!.Value));
    }

    [Fact]
    public async Task LuuLai_SauKhiFileCuVaoThungRac_TaoFileMoi()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db);
        var phieu = Guid.NewGuid();
        var a = await lf.Luu(YcDanhGia(lop.Id, "Phiếu cuối khoá - An.pdf", phieu, LoaiFileDanhGia.CuoiKhoa), Noi("1"));
        await LuuTru(db).VaoThungRac(a.TepId!.Value);

        var b = await lf.Luu(YcDanhGia(lop.Id, "Phiếu cuối khoá - An.pdf", phieu, LoaiFileDanhGia.CuoiKhoa), Noi("2"));

        Assert.NotEqual(a.TepId, b.TepId);
        Assert.Equal("Phiếu cuối khoá - An.pdf", Assert.Single(await Con(db, b.ThuMucId)).Ten);
        Assert.Equal(b.TepId!.Value.ToString(), (await db.TepDanhGiaKhos.SingleAsync()).MaTep);
    }

    [Fact]
    public async Task LuuLai_FileCuBiChuyenDi_DuaVeDungThuMuc()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db);
        var nguon = Guid.NewGuid();
        var a = await lf.Luu(YcDanhGia(lop.Id, "a.png", nguon), Noi("1"));
        await LuuTru(db).DiChuyen(a.TepId!.Value, new DiChuyenInput { ThuMucChaId = null });

        var b = await lf.Luu(YcDanhGia(lop.Id, "a.png", nguon), Noi("2"));

        Assert.Equal(a.TepId, b.TepId);
        Assert.Equal(a.ThuMucId, (await db.TepLuuTrus.AsNoTracking().FirstAsync(x => x.Id == b.TepId)).ThuMucChaId);
    }

    [Fact]
    public async Task ChuanHoaTen_BoKyTuCam()
    {
        Assert.Equal("a-b-c", LuuTruService.ChuanHoaTen("a/b\\c"));
        Assert.Equal("Không tên", LuuTruService.ChuanHoaTen("  "));
        Assert.Equal("x y", LuuTruService.ChuanHoaTen("x\ny"));
        Assert.EndsWith(".png", LuuTruService.ChuanHoaTen(new string('a', 400) + ".png"));
        await Task.CompletedTask;
    }

    // ===== Chế độ lưu và kho ngoài =====

    /// <summary>Kho ngoài giả: ghi lại các file được xếp hàng.</summary>
    private sealed class KhoNgoaiGia(bool sanSang, bool loi = false) : IKhoNgoai
    {
        public List<(YeuCauLuuFileLop Yc, string NoiDung)> DaNhan { get; } = [];
        public List<Guid> DoiTen { get; } = [];
        public string Ma => KhoLuu.Drive;

        public Task<TrangThaiKhoNgoai> TrangThai(CancellationToken ct = default) =>
            Task.FromResult(new TrangThaiKhoNgoai(sanSang, sanSang ? "tk-dich-vu@du-an.iam.gserviceaccount.com" : "Chưa có khoá"));

        public async Task XepHang(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default)
        {
            if (loi) throw new IOException("đĩa đầy");
            using var r = new StreamReader(noiDung);
            DaNhan.Add((yc, await r.ReadToEndAsync(ct)));
        }

        Task IKhoNgoai.DoiTenLop(Guid lopId, CancellationToken ct)
        {
            DoiTen.Add(lopId);
            return Task.CompletedTask;
        }
    }

    private static async Task DatCheDo(LuuFileLopService lf, string cheDo) =>
        await lf.LuuCauHinh(new LuuCauHinhLuuTruInput { CheDo = cheDo });

    [Fact]
    public async Task MacDinh_ChiMayChu_KhongGuiDrive()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var drive = new KhoNgoaiGia(true);
        var lf = LuuFile(db, drive);

        Assert.Equal(CheDoLuuTru.MayChu, await lf.CheDo());
        var kq = await lf.Luu(YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("x"));

        Assert.NotNull(kq.TepId);
        Assert.False(kq.DaXepHangDrive);
        Assert.Null(kq.CanhBao);
        Assert.Empty(drive.DaNhan);
    }

    [Fact]
    public async Task CaHai_MayChuGhiNgay_DriveXepHangCungNoiDung()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var drive = new KhoNgoaiGia(true);
        var lf = LuuFile(db, drive);
        await DatCheDo(lf, CheDoLuuTru.CaHai);

        var kq = await lf.Luu(YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("noi dung"));

        Assert.NotNull(kq.TepId);
        Assert.True(kq.DaXepHangDrive);
        var (yc, nd) = Assert.Single(drive.DaNhan);
        Assert.Equal("noi dung", nd);
        Assert.Equal(ThuMucLop.CuoiGio, yc.ThuMuc);
    }

    [Fact]
    public async Task ChiDrive_SanSang_KhongGhiMayChu()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var drive = new KhoNgoaiGia(true);
        var lf = LuuFile(db, drive);
        await DatCheDo(lf, CheDoLuuTru.Drive);

        var kq = await lf.Luu(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("video"));

        Assert.Null(kq.TepId);
        Assert.True(kq.DaXepHangDrive);
        Assert.Equal("video", Assert.Single(drive.DaNhan).NoiDung);
        Assert.False(await db.TepLuuTrus.AnyAsync(x => !x.LaThuMuc));
    }

    [Fact]
    public async Task ChiDrive_ChuaCauHinh_LuuTamMayChuVaCanhBao()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        foreach (var lf in new[] { LuuFile(db), LuuFile(db, new KhoNgoaiGia(false)) })
        {
            await DatCheDo(lf, CheDoLuuTru.Drive);
            var kq = await lf.Luu(new YeuCauLuuFileLop(lop.Id, ThuMucLop.VideoAnh, "v.mp4", "video/mp4"), Noi("video"));
            Assert.NotNull(kq.TepId);
            Assert.False(kq.DaXepHangDrive);
            Assert.Contains("Google Drive chưa cấu hình", kq.CanhBao);
        }
    }

    // ===== Phạm vi xem Lưu trữ theo lớp =====

    [Fact]
    public async Task BoLoc_GiaoVienLopKhac_KhongThayFileDanhGiaCuaLop()
    {
        await using var db = TaoDb();
        var gvA = Nguoi(Roles.GiaoVien);
        var tgB = Nguoi(Roles.TroGiang);
        var lopA = await ThemLop(db, "Lớp A", gv: gvA.Id);
        var lopB = await ThemLop(db, "Lớp B");
        (await db.LopHocs.FirstAsync(l => l.Id == lopB.Id)).TroGiangId = tgB.Id;
        await db.SaveChangesAsync();
        var lf = LuuFile(db);
        var a = await lf.Luu(YcDanhGia(lopA.Id, "a.png", Guid.NewGuid()), Noi("a"));
        var b = await lf.Luu(YcDanhGia(lopB.Id, "Phiếu cuối khoá - An.pdf", Guid.NewGuid(), LoaiFileDanhGia.CuoiKhoa), Noi("b"));
        var chung = await LuuTru(db).TaoThuMuc(new TaoThuMucInput { Ten = "Tài liệu chung" }, Guid.Empty);
        var cayB = await lf.ThuMucMayChu(lopB.Id);
        var goc = (await Con(db, null)).Single(x => x.Ten == "Lớp học");

        var loc = await lf.BoLoc(gvA);
        Assert.NotNull(loc);
        Assert.True(loc.DuocXem(a.TepId!.Value, false, a.ThuMucId));
        Assert.False(loc.DuocXem(b.TepId!.Value, false, b.ThuMucId));   // phiếu của lớp B
        Assert.False(loc.DuocXemThuMuc(cayB.ThuMucLopId));
        Assert.False(loc.DuocXemThuMuc(cayB.ThuMucCon[ThuMucLop.VideoAnh]));
        Assert.True(loc.DuocXemThuMuc(goc.Id));   // "Lớp học" vẫn mở được, chỉ lọc lớp con
        Assert.True(loc.DuocXemThuMuc(null));
        Assert.True(loc.DuocXemThuMuc(chung.Id));

        // Trợ giảng lớp B xem được lớp B, không xem được lớp A.
        var locTg = await lf.BoLoc(tgB);
        Assert.True(locTg!.DuocXem(b.TepId!.Value, false, b.ThuMucId));
        Assert.False(locTg.DuocXem(a.TepId!.Value, false, a.ThuMucId));

        // Admin, văn phòng, quản lý: không giới hạn (như khi xem lớp).
        Assert.Null(await lf.BoLoc(Nguoi(Roles.Admin)));
        Assert.Null(await lf.BoLoc(Nguoi(Roles.LeTanKeToan, Roles.GiaoVien)));
        Assert.Null(await lf.BoLoc(Nguoi(Roles.QuanLy)));
    }

    /// <summary>Kho ngoài giả: lần xếp hàng đầu tiên dừng lại tới khi được thả (giả lập lần lưu trước còn đang chạy).</summary>
    private sealed class KhoNgoaiCham : IKhoNgoai
    {
        public TaskCompletionSource DangCho { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Tha { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public List<string> ThuTu { get; } = [];
        private int _lan;
        public string Ma => KhoLuu.Drive;

        public Task<TrangThaiKhoNgoai> TrangThai(CancellationToken ct = default) =>
            Task.FromResult(new TrangThaiKhoNgoai(true, "ok"));

        public async Task XepHang(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default)
        {
            using var r = new StreamReader(noiDung);
            var nd = await r.ReadToEndAsync(ct);
            if (Interlocked.Increment(ref _lan) == 1)
            {
                DangCho.SetResult();
                await Tha.Task;
            }
            lock (ThuTu) ThuTu.Add(nd);
        }

        Task IKhoNgoai.DoiTenLop(Guid lopId, CancellationToken ct) => Task.CompletedTask;
    }

    [Fact]
    public async Task HaiLanLuuChongNhau_CungDanhGia_MayChuVaDriveGiuCungBanCuoi()
    {
        Guid lopId;
        var drive = new KhoNgoaiCham();
        await using (var db = TaoDb())
        {
            lopId = (await ThemLop(db)).Id;
            await DatCheDo(LuuFile(db, drive), CheDoLuuTru.CaHai);
        }
        var nguon = Guid.NewGuid();

        var dbA = TaoDb();
        var dbB = TaoDb();
        var a = LuuFile(dbA, drive).Luu(YcDanhGia(lopId, "a.png", nguon), Noi("ban 1"));
        await drive.DangCho.Task;   // lần A đã ghi máy chủ, đang xếp hàng Drive
        var b = LuuFile(dbB, drive).Luu(YcDanhGia(lopId, "a.png", nguon), Noi("ban 2"));
        await Task.Delay(200);
        Assert.False(b.IsCompleted);   // B phải đợi A xếp hàng xong
        drive.Tha.SetResult();
        var kqA = await a;
        var kqB = await b;

        Assert.Equal(["ban 1", "ban 2"], drive.ThuTu);   // bản cuối trong hàng đợi là bản mới
        await using var kt = TaoDb();
        Assert.Equal(kqA.TepId, kqB.TepId);
        Assert.Equal("ban 2", await NoiDungFile(kt, kqB.TepId!.Value));
        await dbA.DisposeAsync();
        await dbB.DisposeAsync();
    }

    [Fact]
    public async Task CaHai_XepHangDriveLoi_VanLuuMayChu()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var lf = LuuFile(db, new KhoNgoaiGia(true, loi: true));
        await DatCheDo(lf, CheDoLuuTru.CaHai);

        var kq = await lf.Luu(YcDanhGia(lop.Id, "a.png", Guid.NewGuid()), Noi("x"));

        Assert.NotNull(kq.TepId);
        Assert.False(kq.DaXepHangDrive);
        Assert.Contains("Chưa gửi được lên Google Drive", kq.CanhBao);
    }

    [Fact]
    public async Task DoiTenLop_BaoKhoNgoaiKhiDungDrive()
    {
        await using var db = TaoDb();
        var lop = await ThemLop(db);
        var drive = new KhoNgoaiGia(true);
        var lf = LuuFile(db, drive);
        await lf.DoiTenLop(lop.Id);
        Assert.Empty(drive.DoiTen);   // chế độ chỉ máy chủ
        await DatCheDo(lf, CheDoLuuTru.CaHai);
        await lf.DoiTenLop(lop.Id);
        Assert.Equal([lop.Id], drive.DoiTen);
    }

    [Fact]
    public async Task CauHinh_CheDoSai_BaoLoi_VaKhongLoBiMat()
    {
        await using var db = TaoDb();
        var lf = LuuFile(db, new KhoNgoaiGia(true));
        await Assert.ThrowsAsync<ApiException>(() => lf.LuuCauHinh(new LuuCauHinhLuuTruInput { CheDo = "ftp" }));

        var ch = await lf.LuuCauHinh(new LuuCauHinhLuuTruInput { CheDo = CheDoLuuTru.CaHai });
        Assert.Equal(CheDoLuuTru.CaHai, ch.CheDo);
        Assert.True(ch.CoDrive && ch.DriveSanSang);
        // DTO cấu hình chỉ có các trường công khai (không có trường khoá / private_key).
        var json = JsonSerializer.Serialize(ch, CodeDream.Shared.Json.Options);
        Assert.DoesNotContain("private", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("khoa", json, StringComparison.OrdinalIgnoreCase);

        var khongDrive = await LuuFile(db).LayCauHinh();
        Assert.False(khongDrive.CoDrive);
        Assert.False(khongDrive.DriveSanSang);
    }

    // ===== Giới hạn file và phân quyền =====

    [Theory]
    [InlineData("anh.PNG")]
    [InlineData("buoi 3.jpg")]
    [InlineData("quay-lop.mp4")]
    [InlineData("bai.pdf")]
    public async Task FileTaiLen_LoaiChoPhep(string ten)
    {
        await using var db = TaoDb();
        Assert.Equal(ten, LuuFile(db).KiemTraFileTaiLen(ten, 100));
    }

    [Theory]
    [InlineData("virus.exe", 100)]
    [InlineData("trang.html", 100)]
    [InlineData("khong-duoi", 100)]
    [InlineData("anh.png", 0)]
    [InlineData("to.mp4", 6 * 1024 * 1024)]
    public async Task FileTaiLen_BiTuChoi(string ten, long kichThuoc)
    {
        await using var db = TaoDb();
        var e = await Assert.ThrowsAsync<ApiException>(() => Task.FromResult(LuuFile(db).KiemTraFileTaiLen(ten, kichThuoc)));
        Assert.Equal(400, e.Status);
    }

    [Fact]
    public async Task QuyenGhiFileLop()
    {
        await using var db = TaoDb();
        var gv = Nguoi(Roles.GiaoVien);
        var ql = Nguoi(Roles.QuanLy);
        var lop = await ThemLop(db, gv: gv.Id, ql: ql.Id);
        var tg = Nguoi(Roles.GiaoVien);
        (await db.LopHocs.FirstAsync(x => x.Id == lop.Id)).TroGiangId = tg.Id;
        await db.SaveChangesAsync();

        Assert.True(await db.DuocGhiFileLop(Nguoi(Roles.Admin), lop.Id));
        Assert.True(await db.DuocGhiFileLop(gv, lop.Id));
        Assert.True(await db.DuocGhiFileLop(tg, lop.Id));
        Assert.True(await db.DuocGhiFileLop(ql, lop.Id));
        Assert.False(await db.DuocGhiFileLop(Nguoi(Roles.GiaoVien), lop.Id));
        Assert.False(await db.DuocGhiFileLop(Nguoi(Roles.QuanLy), lop.Id));
        Assert.False(await db.DuocGhiFileLop(Nguoi(Roles.Admin), Guid.NewGuid()));
    }

    // ===== Ảnh đánh giá cuối buổi =====

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4];

    private static async Task<(LopHoc Lop, BuoiHoc Buoi)> ThemBuoi(AppDb db, NguoiDung gv, bool coDanhGia)
    {
        var lop = await ThemLop(db, "Python 2", gv: gv.Id);
        var dau = new DateTimeOffset(2026, 11, 3, 18, 0, 0, Vn.Offset);
        BuoiHoc? buoi = null;
        for (var i = 0; i < 3; i++)
        {
            var b = new BuoiHoc { Id = Guid.NewGuid(), LopHocId = lop.Id, NgayGio = dau.AddDays(7 * i), TrangThai = i == 0 ? BuoiStatus.Huy : BuoiStatus.DaDay };
            db.BuoiHocs.Add(b);
            buoi = b;
        }
        if (coDanhGia) db.DanhGiaBuois.Add(new DanhGiaBuoi { BuoiHocId = buoi!.Id, HocVienId = Guid.NewGuid(), DanhGiaBuoiHoc = "Tốt" });
        await db.SaveChangesAsync();
        return (lop, buoi!);
    }

    [Fact]
    public async Task AnhCuoiBuoi_LuuVaoCuoiGio_TenDeDoc_LuuLaiThayBanCu()
    {
        await using var db = TaoDb();
        var gv = Nguoi(Roles.GiaoVien);
        var (_, buoi) = await ThemBuoi(db, gv, coDanhGia: true);
        var svc = new DanhGiaBuoiService(db);
        var lf = LuuFile(db);

        var a = await svc.LuuAnh(gv, buoi.Id, new MemoryStream(Png), lf);
        var b = await svc.LuuAnh(gv, buoi.Id, new MemoryStream(Png), lf);

        // Buổi thứ 3 của lớp nhưng buổi đầu đã huỷ → "Buổi 2".
        Assert.Equal("2026-11-17 Buổi 2 - Python 2.png", a.TenFile);
        Assert.Equal(a.TepId, b.TepId);
        var tep = Assert.Single(await Con(db, a.ThuMucId));
        Assert.Equal("image/png", tep.LoaiNoiDung);
        Assert.Equal("Đánh giá cuối giờ", (await db.TepLuuTrus.FirstAsync(x => x.Id == a.ThuMucId)).Ten);
        Assert.Equal(LoaiFileDanhGia.CuoiBuoi, (await db.TepDanhGiaKhos.SingleAsync()).LoaiDanhGia);
    }

    [Fact]
    public async Task AnhCuoiBuoi_ChuaLuuDanhGia_HoacKhongPhaiPng_BaoLoi()
    {
        await using var db = TaoDb();
        var gv = Nguoi(Roles.GiaoVien);
        var (_, chuaCo) = await ThemBuoi(db, gv, coDanhGia: false);
        var svc = new DanhGiaBuoiService(db);
        var e = await Assert.ThrowsAsync<ApiException>(() => svc.LuuAnh(gv, chuaCo.Id, new MemoryStream(Png), LuuFile(db)));
        Assert.Equal(400, e.Status);

        var (_, coDanhGia) = await ThemBuoi(db, gv, coDanhGia: true);
        e = await Assert.ThrowsAsync<ApiException>(() => svc.LuuAnh(gv, coDanhGia.Id, Noi("<html>"), LuuFile(db)));
        Assert.Equal(400, e.Status);
        Assert.False(await db.TepLuuTrus.AnyAsync(x => !x.LaThuMuc));
    }

    [Fact]
    public async Task AnhCuoiBuoi_NguoiKhongDayBuoi_BiChan()
    {
        await using var db = TaoDb();
        var (_, buoi) = await ThemBuoi(db, Nguoi(Roles.GiaoVien), coDanhGia: true);
        var e = await Assert.ThrowsAsync<ApiException>(() =>
            new DanhGiaBuoiService(db).LuuAnh(Nguoi(Roles.GiaoVien), buoi.Id, new MemoryStream(Png), LuuFile(db)));
        Assert.Equal(403, e.Status);
    }

    // ===== Phiếu đánh giá PDF =====

    [Fact]
    public void PhieuPdf_DungTiengViet_RaFilePdf()
    {
        var nd = new Dictionary<string, string> { ["hoc_sinh"] = "Nguyễn Văn Ấn", ["chuyen_can"] = "Tốt", ["lam_tot"] = "Dòng 1\nDòng 2 — đủ dấu" };
        var pdf = PhieuDanhGiaPdf.Tao("Code Dream", "Python 1", LoaiPhieuDanhGia.CuoiKhoa, o => nd.GetValueOrDefault(o.Ma, ""), DateTimeOffset.Now);
        Assert.True(pdf.Length > 1000);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
        var hocThu = PhieuDanhGiaPdf.Tao("DeepCode", "Lớp thử", LoaiPhieuDanhGia.HocThu, _ => "", DateTimeOffset.Now);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(hocThu, 0, 4));
    }

    [Fact]
    public async Task PhieuCuoiKhoa_LuuVaoDinhKi_LuuLaiThayBanCu_NguoiNgoaiBiChan()
    {
        await using var db = TaoDb();
        var gv = Nguoi(Roles.GiaoVien);
        var lop = await ThemLop(db, "Python 3", gv: gv.Id);
        var hv = new HocVien { Id = Guid.NewGuid(), HoTen = "Trần Bình" };
        db.HocViens.Add(hv);
        db.GhiDanhs.Add(new GhiDanh { HocVienId = hv.Id, LopHocId = lop.Id, TrangThai = GhiDanhStatus.DangHoc });
        await db.SaveChangesAsync();
        var svc = new CuoiKhoaService(db, null!);
        var lf = LuuFile(db);

        var e = await Assert.ThrowsAsync<ApiException>(() => svc.LuuFilePhieu(gv, lop.Id, hv.Id, LoaiPhieuDanhGia.CuoiKhoa, "Code Dream", lf));
        Assert.Equal(400, e.Status);   // chưa lưu phiếu

        db.PhieuDanhGias.Add(new PhieuDanhGia { LopHocId = lop.Id, HocVienId = hv.Id, Loai = LoaiPhieuDanhGia.CuoiKhoa, NoiDung = """{"hoc_sinh":"Trần Bình"}""" });
        await db.SaveChangesAsync();

        var a = await svc.LuuFilePhieu(gv, lop.Id, hv.Id, LoaiPhieuDanhGia.CuoiKhoa, "Code Dream", lf);
        var b = await svc.LuuFilePhieu(gv, lop.Id, hv.Id, LoaiPhieuDanhGia.CuoiKhoa, "Code Dream", lf);

        Assert.Equal("Phiếu cuối khoá - Trần Bình.pdf", a.TenFile);
        Assert.Equal(a.TepId, b.TepId);
        Assert.Equal("Đánh giá định kì", (await db.TepLuuTrus.FirstAsync(x => x.Id == a.ThuMucId)).Ten);
        var tep = Assert.Single(await Con(db, a.ThuMucId));
        Assert.Equal("application/pdf", tep.LoaiNoiDung);

        e = await Assert.ThrowsAsync<ApiException>(() => svc.LuuFilePhieu(Nguoi(Roles.GiaoVien), lop.Id, hv.Id, LoaiPhieuDanhGia.CuoiKhoa, null, lf));
        Assert.Equal(403, e.Status);
    }
}
