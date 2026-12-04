using System.Text.Json;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.DeThi;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.SoanBai;
using Microsoft.AspNetCore.Http;

namespace CodeDream.HocCode.Tests;

/// <summary>Đề thi / bài kiểm tra: luật thời gian (máy chủ tính giờ), phân quyền, chấm điểm, bài riêng của đề, lưu trữ.</summary>
public sealed class DeThiTests : IDisposable
{
    sealed class DongHo(DateTimeOffset bayGio) : TimeProvider
    {
        public DateTimeOffset BayGio { get; set; } = bayGio;
        public override DateTimeOffset GetUtcNow() => BayGio;
    }

    static readonly string[] NgonNgu = ["python", "cpp", "sql"];
    static readonly DateTimeOffset Mo = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
    static readonly DateTimeOffset Dong = Mo.AddHours(2);

    static readonly Guid GvA = Guid.NewGuid(), GvB = Guid.NewGuid(), Admin = Guid.NewGuid();
    static readonly Guid UidAn = Guid.NewGuid(), UidBinh = Guid.NewGuid(), UidChi = Guid.NewGuid();
    static readonly LopQldt LopA = new(Guid.NewGuid(), "Python 1", "PY1", "dang_hoc", null, new(GvA, "Cô Hằng"), null, null,
        [new(Guid.NewGuid(), "Nguyễn An", UidAn, null), new(Guid.NewGuid(), "Trần Bình", UidBinh, null)]);
    static readonly LopQldt LopB = new(Guid.NewGuid(), "Python 2", "PY2", "dang_hoc", null, new(GvB, "Thầy Bảo"), null, null,
        [new(Guid.NewGuid(), "Lê Chi", UidChi, null)]);

    static readonly NguoiDungHienTai CoHang = new(GvA, "Cô Hằng", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai ThayBao = new(GvB, "Thầy Bảo", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai QuanTri = new(Admin, "Quản trị", VaiTroHocCode.QuanTri, null);
    static readonly NguoiDungHienTai An = new(UidAn, "Nguyễn An", VaiTroHocCode.HocSinh, Guid.NewGuid());
    static readonly NguoiDungHienTai Binh = new(UidBinh, "Trần Bình", VaiTroHocCode.HocSinh, Guid.NewGuid());
    static readonly NguoiDungHienTai Chi = new(UidChi, "Lê Chi", VaiTroHocCode.HocSinh, Guid.NewGuid());

    readonly string _goc = Path.Combine(Path.GetTempPath(), "de-thi-" + Guid.NewGuid().ToString("N"));
    readonly DongHo _gio = new(Mo.AddMinutes(-30));
    readonly QldtGia _qldt = new();
    readonly BaiHocStore _kho;

    public DeThiTests()
    {
        var ch = new ChuongHoc("c1", "Basic · Chương 1", 1, "cap2", new Dictionary<string, string> { ["python"] = "# code chung\n" }, []);
        var tong = new BaiHoc("tong", "Tổng hai số", "Cộng", "", "Tính a + b.", new Dictionary<string, string> { ["python"] = "# code chung\n" },
            [new("1 2", "3")], 3, [], Chuong: "c1", ThuTu: 1);
        var hieu = new BaiHoc("hieu", "Hiệu hai số", "Trừ", "", "Tính a - b.", new Dictionary<string, string> { ["python"] = "" },
            [new("5 2", "3")], 3, [], Chuong: "c1", ThuTu: 2);
        _kho = new BaiHocStore([tong, hieu],
            new Dictionary<string, IReadOnlyList<TestCongKhai>> { ["tong"] = [new("40 2", "BI-MAT-42"), new("1 1", "2"), new("0 0", "0")] }, [ch]);
        _qldt.LopNguoiDay[GvA] = [LopA];
        _qldt.LopNguoiDay[GvB] = [LopB];
        _qldt.LopNguoiDay[Admin] = [LopA, LopB];
        _qldt.HocSinh[UidAn] = new(Guid.NewGuid(), "Nguyễn An", [LopA]);
        _qldt.HocSinh[UidBinh] = new(Guid.NewGuid(), "Trần Bình", [LopA]);
        _qldt.HocSinh[UidChi] = new(Guid.NewGuid(), "Lê Chi", [LopB]);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_goc)) Directory.Delete(_goc, true); } catch (IOException) { }
    }

    string ThuMuc => Path.Combine(_goc, "de-thi");
    DeThiDichVu Tao(string? thuMuc = null) => new(new DeThiStore(thuMuc), _kho, _qldt, _gio);

    static YeuCauLuuDe YeuCau(List<BaiTrongDe>? bai = null, List<Guid>? lop = null, int phut = 45, DateTimeOffset? mo = null, DateTimeOffset? dong = null,
        int? phienBan = null, string ten = "Kiểm tra chương 1") =>
        new(ten, "Không dùng tài liệu.", bai ?? [new("tong", 6), new("hieu", 4)], phut, mo ?? Mo, dong ?? Dong, lop ?? [LopA.Id], phienBan);

    /// <summary>Chấm giả: code "dung" đúng mọi test, "nua" đúng test đầu, còn lại sai hết (không chạy code thật).</summary>
    static DeThiDichVu.HamCham Cham(string code) => (bai, testAn, _) =>
    {
        var ca = bai.Tests.Select((t, i) => (Ten: $"Ví dụ {i + 1}", An: false, t))
            .Concat(testAn.Select((t, i) => (Ten: $"Test ẩn {i + 1}", An: true, t))).ToList();
        var tests = ca.Select((c, i) => new KetQuaTest(c.Ten, c.An, code == "dung" || code == "nua" && i == 0 ? "AC" : "WA", 5,
            c.t.DauVao, "sai", c.t.MongDoi, c.An ? "Traceback: " + c.t.DauVao : null)).ToList();
        var sai = tests.FirstOrDefault(t => t.Loai != "AC");
        var tomTat = new TomTatCham(sai?.Loai ?? "AC", sai is null ? "AC" : $"WA {sai.Ten}: đầu vào {sai.DauVao}, mong đợi \"{sai.MongDoi}\"",
            sai?.ThongBaoLoi, tests.Count(t => t.Loai == "AC"), tests.Count);
        return Task.FromResult(new KetQuaNop(tests, tomTat));
    };

    async Task<(DeThiDichVu Dv, DeKiemTra De)> TaoDe(YeuCauLuuDe? yc = null, string? thuMuc = null)
    {
        var dv = Tao(thuMuc);
        var de = await dv.LuuAsync(CoHang, null, yc ?? YeuCau());
        return (dv, de);
    }

    // ============================================================ luật thời gian

    [Fact]
    public void LuatThoiGian_TrangThai_HetHanKhongQuaGioDong()
    {
        var de = new DeKiemTra("dt1", "Đề", null, [new("tong", 10)], 45, Mo, Dong, [], [], GvA, "", Mo, GvA, "", Mo, 1);
        Assert.Equal(LuatDeThi.SapMo, LuatDeThi.TrangThai(de, Mo.AddSeconds(-1)));
        Assert.Equal(LuatDeThi.DangMo, LuatDeThi.TrangThai(de, Mo));
        Assert.Equal(LuatDeThi.DaDong, LuatDeThi.TrangThai(de, Dong));

        var som = new LuotThi("dt1", UidAn, "An", Mo.AddMinutes(10), null, []);
        Assert.Equal(Mo.AddMinutes(55), LuatDeThi.HetHan(de, som));
        Assert.True(LuatDeThi.DangLam(de, som, Mo.AddMinutes(54)));
        Assert.False(LuatDeThi.DangLam(de, som, Mo.AddMinutes(55)));
        Assert.Null(LuatDeThi.LucKetThuc(de, som, Mo.AddMinutes(20)));
        Assert.Equal(Mo.AddMinutes(55), LuatDeThi.LucKetThuc(de, som, Mo.AddMinutes(90)));

        // Bắt đầu sát giờ đóng: chỉ còn tới giờ đóng, không đủ 45 phút.
        var muon = som with { BatDauLuc = Dong.AddMinutes(-10) };
        Assert.Equal(Dong, LuatDeThi.HetHan(de, muon));
        // Thầy cô gia hạn giờ đóng: áp dụng ngay cho lượt đang làm.
        Assert.Equal(Dong.AddMinutes(35), LuatDeThi.HetHan(de with { DongLuc = Dong.AddHours(1) }, muon));
        // Bấm kết thúc sớm.
        var xong = som with { KetThucLuc = Mo.AddMinutes(30) };
        Assert.False(LuatDeThi.DangLam(de, xong, Mo.AddMinutes(31)));
        Assert.Equal(Mo.AddMinutes(30), LuatDeThi.LucKetThuc(de, xong, Mo.AddMinutes(31)));
    }

    [Fact]
    public void ChamDiem_TheoTiLeTestDung_LayLanCaoNhat()
    {
        Assert.Equal(5m, LuatDeThi.DiemLan(10, 2, 4));
        Assert.Equal(3.33m, LuatDeThi.DiemLan(10, 1, 3));
        Assert.Equal(0m, LuatDeThi.DiemLan(10, 0, 0));
        var b = new BaiTrongDe("tong", 6);
        Assert.Null(LuatDeThi.DiemBai(b, null));
        var luot = new LuotThi("dt", UidAn, "An", Mo, null,
        [
            new("1", "tong", Mo, "python", "x", "WA", 2, 4, 1),
            new("2", "tong", Mo, "python", "x", "WA", 1, 4, 1),
            new("3", "hieu", Mo, "python", "x", "AC", 1, 1, 1),
        ]);
        Assert.Equal(3m, LuatDeThi.DiemBai(b, luot));
        var de = new DeKiemTra("dt", "Đề", null, [b, new("hieu", 4)], 45, Mo, Dong, [], [], GvA, "", Mo, GvA, "", Mo, 1);
        Assert.Equal(7m, LuatDeThi.TongDiem(de, luot));
        // Bài bị bỏ khỏi đề thì không tính điểm nữa.
        Assert.Equal(3m, LuatDeThi.TongDiem(de with { Bai = [b] }, luot));
    }

    [Fact]
    public async Task BatDau_ChiTrongKhungGio_MayChuGhiGio_BamLaiKhongTinhLai()
    {
        var (dv, de) = await TaoDe();
        var loi = await Assert.ThrowsAsync<LoiDeThi>(() => dv.BatDauAsync(An, de.Id));
        Assert.Equal(403, loi.Status);                                  // chưa mở

        _gio.BayGio = Mo.AddMinutes(5);
        var l = await dv.BatDauAsync(An, de.Id);
        Assert.Equal(Mo.AddMinutes(5), l.BatDauLuc);
        _gio.BayGio = Mo.AddMinutes(20);
        Assert.Equal(Mo.AddMinutes(5), (await dv.BatDauAsync(An, de.Id)).BatDauLuc);
        var xem = await dv.XemAsync(An, de.Id);
        Assert.True(xem.Luot!.DangLam);
        Assert.Equal(30 * 60, xem.Luot.ConLaiGiay);

        _gio.BayGio = Dong;
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.BatDauAsync(Binh, de.Id))).Status);   // đã đóng
    }

    [Fact]
    public async Task Nop_HetGioHoacDaKetThuc_KhongNopDuoc()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.NopAsync(An, de.Id, new("tong", "python", "dung"), Cham("dung")))).Status);

        await dv.BatDauAsync(An, de.Id);
        var kq = await dv.NopAsync(An, de.Id, new("tong", "python", "nua"), Cham("nua"));
        Assert.Equal(1.5m, kq.Diem);                                    // 1/4 test × 6 điểm
        _gio.BayGio = Mo.AddMinutes(46);                               // vừa hết 45 phút tính từ lúc bắt đầu
        var het = await Assert.ThrowsAsync<LoiDeThi>(() => dv.NopAsync(An, de.Id, new("tong", "python", "dung"), Cham("dung")));
        Assert.Equal(403, het.Status);
        Assert.Contains("hết giờ", het.Message);

        _gio.BayGio = Mo.AddMinutes(2);
        await dv.BatDauAsync(Binh, de.Id);
        await dv.KetThucAsync(Binh, de.Id);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.NopAsync(Binh, de.Id, new("tong", "python", "dung"), Cham("dung")))).Status);
        Assert.False((await dv.XemAsync(Binh, de.Id)).Luot!.DangLam);
    }

    [Fact]
    public async Task Nop_TinhDiemBai_LanCaoNhat_VaCheTestAn()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        var dau = await dv.NopAsync(An, de.Id, new("tong", "python", "dung"), Cham("dung"));
        Assert.Equal(6m, dau.Diem);
        var sau = await dv.NopAsync(An, de.Id, new("tong", "python", "nua"), Cham("nua"));
        Assert.Equal(1.5m, sau.Diem);
        Assert.Equal(6m, sau.DiemBai);                                  // giữ lần cao nhất

        // Kết quả gửi học sinh: test ẩn không còn đầu vào, đáp án, đầu ra, lỗi; tóm tắt không nhắc dữ liệu test ẩn.
        var json = JsonSerializer.Serialize(sau, JsonSerializerOptions.Web);
        Assert.DoesNotContain("BI-MAT-42", json);
        Assert.DoesNotContain("40 2", json);
        Assert.All(sau.Tests.Where(t => t.An), t => { Assert.Null(t.DauVao); Assert.Null(t.MongDoi); Assert.Null(t.DauRa); Assert.Null(t.ThongBaoLoi); });
        Assert.Equal("1 2", sau.Tests[0].DauVao);                        // ví dụ công khai vẫn hiện

        Assert.Equal(2, (await dv.LanNopCuaToiAsync(An, de.Id, "tong")).Count);
        Assert.Equal(6m, (await dv.XemAsync(An, de.Id)).Luot!.TongDiem);
    }

    // ============================================================ phân quyền

    [Fact]
    public async Task HocSinh_KhongDuocGiao_KhongThayDe()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Empty(await dv.DanhSachAsync(Chi));
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.XemAsync(Chi, de.Id))).Status);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.BatDauAsync(Chi, de.Id))).Status);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LayBaiAsync(Chi, de.Id, "tong"))).Status);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.XemAsync(An, "khong-co"))).Status);
        Assert.Single(await dv.DanhSachAsync(An));
    }

    [Fact]
    public async Task HocSinh_ChuaBatDau_KhongXemDuocBai()
    {
        var (dv, de) = await TaoDe();
        // Đề chưa mở: thấy tên và giờ mở, không thấy bài.
        var truoc = await dv.XemAsync(An, de.Id);
        Assert.Equal(LuatDeThi.SapMo, truoc.TrangThai);
        Assert.Null(truoc.Bai);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LayBaiAsync(An, de.Id, "tong"))).Status);

        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Null((await dv.XemAsync(An, de.Id)).Bai);                // mở rồi nhưng chưa bấm bắt đầu
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LayBaiAsync(An, de.Id, "tong"))).Status);

        await dv.BatDauAsync(An, de.Id);
        Assert.Equal(2, (await dv.XemAsync(An, de.Id)).Bai!.Count);
        var bai = await dv.LayBaiAsync(An, de.Id, "tong");
        Assert.Equal(3, bai.SoTestAn);
        var json = JsonSerializer.Serialize(DeThiEndpoints.BaiChoHocSinh(bai));
        Assert.DoesNotContain("BI-MAT-42", json);                       // test ẩn không gửi kèm bài

        _gio.BayGio = Mo.AddMinutes(50);                                // hết giờ: không xem đề nữa, chỉ xem điểm
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LayBaiAsync(An, de.Id, "tong"))).Status);
        Assert.NotNull((await dv.XemAsync(An, de.Id)).Bai);
    }

    [Fact]
    public async Task HocSinh_KhongDungDuocChucNangThayCo()
    {
        var (dv, de) = await TaoDe();
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.CuaThayCoAsync(An))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(An, null, YeuCau()))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.KetQuaAsync(An, de.Id))).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.XemBaiRieng(An, de.Id, "x")).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.Xoa(An, de.Id)).Status);
        // Thầy cô không làm bài thay học sinh (chỉ xem thử).
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.BatDauAsync(CoHang, de.Id))).Status);
        Assert.True((await dv.XemAsync(CoHang, de.Id)).LaXemThu);
        Assert.NotNull(await dv.LayBaiAsync(CoHang, de.Id, "tong"));
    }

    [Fact]
    public async Task ThayCo_ChiGiaoLopMinh_ChiNguoiTaoVaQuanTriSuaDuoc()
    {
        var dv = Tao();
        var loi = await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(CoHang, null, YeuCau(lop: [LopB.Id])));
        Assert.Contains("lớp bạn đang phụ trách", loi.Message);

        var de = await dv.LuuAsync(CoHang, null, YeuCau());
        // Thầy Bảo không phụ trách lớp được giao: không thấy, không sửa.
        Assert.Empty(await dv.CuaThayCoAsync(ThayBao));
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.DeThayCoXemAsync(ThayBao, de.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(ThayBao, de.Id, YeuCau()))).Status);

        // Quản trị giao thêm lớp B: thầy Bảo thấy đề (xem kết quả lớp mình) nhưng vẫn không sửa được.
        var sua = await dv.LuuAsync(QuanTri, de.Id, YeuCau(lop: [LopA.Id, LopB.Id]));
        Assert.Equal(2, sua.Lop.Count);
        Assert.Equal(GvA, sua.NguoiTaoId);
        Assert.Single(await dv.CuaThayCoAsync(ThayBao));
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(ThayBao, de.Id, YeuCau()))).Status);

        // Cô Hằng sửa đề và chỉ gửi lớp của mình: lớp B do quản trị giao vẫn giữ nguyên.
        var giu = await dv.LuuAsync(CoHang, de.Id, YeuCau(lop: [LopA.Id]));
        Assert.Contains(giu.Lop, l => l.Id == LopB.Id);
    }

    [Fact]
    public async Task Luu_KiemTraHopLe_VaChongGhiDe()
    {
        var dv = Tao();
        var loi = await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(CoHang, null,
            YeuCau(bai: [new("khong-co", 5), new("tong", 0)], phut: 0, mo: Dong, dong: Mo, ten: " ")));
        Assert.Contains("Đề cần có tên.", loi.Message);
        Assert.Contains("Thời gian làm bài", loi.Message);
        Assert.Contains("Giờ đóng đề phải sau giờ mở.", loi.Message);
        Assert.Contains("Không có bài 'khong-co'", loi.Message);
        Assert.Contains("điểm phải lớn hơn 0", loi.Message);

        var de = await dv.LuuAsync(CoHang, null, YeuCau());
        await dv.LuuAsync(QuanTri, de.Id, YeuCau(phienBan: de.PhienBan, ten: "Bản của quản trị"));
        var trung = await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(CoHang, de.Id, YeuCau(phienBan: de.PhienBan)));
        Assert.Equal(409, trung.Status);
        Assert.Equal("Bản của quản trị", dv.Store.Lay(de.Id)!.Ten);
    }

    // ============================================================ bài riêng của đề

    static YeuCauLuuBai BaiRieng(string id, int? phienBan = null, List<TestSoan>? testAn = null) =>
        new(id, null, "Đếm chữ số", "", "", "Đếm số chữ số của n.", new() { ["python"] = "n = input()\n" },
            [new("123", "3")], testAn ?? [new("99999", "BI-MAT-5")], 0, [], [], 1, 2, null, "token", "print(len(input()))", "python", phienBan);

    [Fact]
    public async Task BaiRieng_ChiNamTrongDe_KhongLoODanhSachBaiThuong()
    {
        var (dv, de) = await TaoDe(thuMuc: ThuMuc);
        var (id, thuTu) = dv.GoiYBaiRieng(CoHang, de.Id);
        Assert.Equal($"{de.Id}-b1", id);
        Assert.Equal(1, thuTu);
        var ban = dv.LuuBaiRieng(CoHang, de.Id, BaiRieng(id), laMoi: true, NgonNgu);
        Assert.Equal(1, ban.PhienBan);

        var sau = dv.Store.Lay(de.Id)!;
        Assert.Equal(de.PhienBan, sau.PhienBan);                        // không làm trang sửa đề báo "người khác vừa sửa"
        Assert.Equal(new BaiTrongDe(id, DeThiDichVu.DiemMacDinh, true), sau.Bai[^1]);
        Assert.Null(_kho.Lay(id));
        Assert.DoesNotContain(_kho.DanhSach(), b => b.Id == id);
        // QLĐT chọn bài giao BTVN (/api/tich-hop/qldt/bai): không thấy bài riêng của đề, không lộ test ẩn của bài ngân hàng.
        var choQldt = BaiTichHop.DanhSach(_kho);
        Assert.DoesNotContain(choQldt.Bai, b => b.Id == id);
        Assert.Equal(["tong", "hieu"], choQldt.Bai.Select(b => b.Id));
        Assert.DoesNotContain("BI-MAT", JsonSerializer.Serialize(choQldt));

        // Lưu đề mà danh sách bài gửi lên thiếu bài riêng: bài riêng vẫn còn (xoá bằng nút riêng).
        var luuLai = await dv.LuuAsync(CoHang, de.Id, YeuCau(phienBan: sau.PhienBan));
        Assert.Contains(luuLai.Bai, b => b.BaiId == id && b.Rieng);

        // Học sinh làm bài riêng: thấy đề (code khởi đầu riêng), không thấy test ẩn, lời giải mẫu.
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        var bai = await dv.LayBaiAsync(An, de.Id, id);
        Assert.Equal(1, bai.SoTestAn);
        var json = JsonSerializer.Serialize(DeThiEndpoints.BaiChoHocSinh(bai)) + JsonSerializer.Serialize(await dv.XemAsync(An, de.Id));
        Assert.DoesNotContain("BI-MAT-5", json);
        Assert.DoesNotContain("print(len", json);
        var kq = await dv.NopAsync(An, de.Id, new(id, "python", "dung"), Cham("dung"));
        Assert.Equal(10m, kq.DiemBai);

        // Khởi động lại: đề, bài riêng, lượt làm đọc lại từ thư mục dữ liệu.
        var lai = new DeThiDichVu(new DeThiStore(ThuMuc), _kho, _qldt, _gio);
        Assert.Equal("BI-MAT-5", lai.Store.Lay(de.Id)!.LayBaiRieng(id)!.TestAn[0].MongDoi);
        Assert.Equal(10m, (await lai.XemAsync(An, de.Id)).Luot!.TongDiem);
        Assert.Empty(Directory.GetFiles(ThuMuc, "*.tmp", SearchOption.AllDirectories));
    }

    /// <summary>
    /// Luồng "＋ Tạo bài mới" ở tab Bài: đề chưa lưu được tự lưu (chưa có bài, chưa giao lớp) → soạn bài riêng → bài vào đề với điểm
    /// mặc định, trang sửa đề thấy số test thật, phân biệt bài riêng / bài ngân hàng → thêm bài ngân hàng, giao lớp → học sinh lớp được
    /// giao làm được bài riêng; bài riêng không lộ ra ngân hàng bài (cây Soạn bài, kho bài) và không lộ test ẩn, lời giải mẫu.
    /// </summary>
    [Fact]
    public async Task TaoBaiMoiChoDe_TuDeChuaLuu_ToiHocSinhLamBai_KhongLoRaNganHang()
    {
        var dv = Tao();
        var de = await dv.LuuAsync(CoHang, null, YeuCau(bai: [], lop: [], ten: "Kiểm tra nhanh"));
        Assert.Empty(de.Bai);
        Assert.Empty(de.Lop);

        var (id, _) = dv.GoiYBaiRieng(CoHang, de.Id);
        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng(id), laMoi: true, NgonNgu);

        // Trang sửa đề tải lại: bài riêng ở cuối đề, 10 điểm, số test thật; không kèm test ẩn hay lời giải.
        var sau = dv.Store.Lay(de.Id)!;
        var chiTiet = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(sau, CoHang, dv), JsonSerializerOptions.Web);
        var b0 = chiTiet.GetProperty("bai")[0];
        Assert.Equal(id, b0.GetProperty("baiId").GetString());
        Assert.True(b0.GetProperty("rieng").GetBoolean());
        Assert.Equal(DeThiDichVu.DiemMacDinh, b0.GetProperty("diem").GetDecimal());
        Assert.Equal("Đếm chữ số", b0.GetProperty("tieuDe").GetString());
        Assert.Equal(1, b0.GetProperty("soVidu").GetInt32());
        Assert.Equal(1, b0.GetProperty("soTestAn").GetInt32());
        Assert.DoesNotContain("BI-MAT-5", chiTiet.GetRawText());
        Assert.DoesNotContain("print(len", chiTiet.GetRawText());
        // Trang Soạn bài chế độ đề (?de=) thấy bài để mở lại sửa.
        var cayRieng = JsonSerializer.SerializeToElement(DeThiEndpoints.CayBaiRieng(sau, dv), JsonSerializerOptions.Web);
        Assert.Equal(id, cayRieng.GetProperty("chuong")[0].GetProperty("bai")[0].GetProperty("id").GetString());

        // Ngân hàng bài (cây trang Soạn bài, cũng là danh sách chọn bài ở trang Đề thi): không có bài riêng, có số test của bài thường.
        var soan = new SoanBaiStore(_kho, null);
        var cay = JsonSerializer.SerializeToElement(
            Assert.IsAssignableFrom<IValueHttpResult>(SoanBaiEndpoints.Cay(CoHang.ThanhPrincipal(), soan)).Value, JsonSerializerOptions.Web);
        var baiNh = cay.GetProperty("chuong").EnumerateArray().SelectMany(c => c.GetProperty("bai").EnumerateArray()).ToList();
        Assert.DoesNotContain(baiNh, b => b.GetProperty("id").GetString() == id);
        var tong = baiNh.Single(b => b.GetProperty("id").GetString() == "tong");
        Assert.Equal(1, tong.GetProperty("soVidu").GetInt32());
        Assert.Equal(3, tong.GetProperty("soTestAn").GetInt32());
        Assert.DoesNotContain("BI-MAT-42", cay.GetRawText());
        Assert.Null(_kho.Lay(id));

        // Thêm bài ngân hàng, giao lớp A: danh sách gửi lên giữ bài riêng ở đầu.
        var giao = await dv.LuuAsync(CoHang, de.Id, YeuCau(bai: [new(id, 10), new("tong", 5)], lop: [LopA.Id], phienBan: sau.PhienBan, ten: "Kiểm tra nhanh"));
        Assert.Equal([(id, true), ("tong", false)], giao.Bai.Select(b => (b.BaiId, b.Rieng)));
        Assert.Equal(15m, giao.TongDiem);

        // Học sinh lớp A làm đề: thấy và làm được bài riêng; học sinh lớp khác không thấy đề.
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Single(await dv.DanhSachAsync(An));
        Assert.Empty(await dv.DanhSachAsync(Chi));
        await dv.BatDauAsync(An, de.Id);
        Assert.Equal([id, "tong"], (await dv.XemAsync(An, de.Id)).Bai!.Select(b => b.Id));
        var bai = await dv.LayBaiAsync(An, de.Id, id);
        Assert.Equal("n = input()\n", bai.Bai.CodeMau["python"]);
        var json = JsonSerializer.Serialize(DeThiEndpoints.BaiChoHocSinh(bai));
        Assert.DoesNotContain("BI-MAT-5", json);
        Assert.DoesNotContain("print(len", json);
        Assert.Equal(10m, (await dv.NopAsync(An, de.Id, new(id, "python", "dung"), Cham("dung"))).DiemBai);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LayBaiAsync(Chi, de.Id, id))).Status);
    }

    [Fact]
    public async Task BaiRieng_KiemTraHopLe_GiuTestCu_XoaKhoiDe()
    {
        var (dv, de) = await TaoDe();
        var loi = Assert.Throws<LoiDeThi>(() => dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("tong"), true, NgonNgu));
        Assert.Contains("Đã có bài mã 'tong'", loi.Message);              // trùng bài trong kho
        var khongCode = BaiRieng("x1") with { CodeMau = new() };
        Assert.Contains("code khởi đầu", Assert.Throws<LoiDeThi>(() => dv.LuuBaiRieng(CoHang, de.Id, khongCode, true, NgonNgu)).Message);
        // Theo chương thì dùng code chung của chương.
        var theoChuong = dv.LuuBaiRieng(CoHang, de.Id, khongCode with { Chuong = "c1" }, true, NgonNgu);
        Assert.Equal("# code chung\n", dv.GhepBaiRieng(theoChuong.Bai).CodeMau["python"]);
        // Người khác không sửa được bài riêng của đề.
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.LuuBaiRieng(ThayBao, de.Id, BaiRieng("x2"), true, NgonNgu)).Status);

        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("x2"), true, NgonNgu);
        // Sửa: giữ nguyên test ẩn cũ (không gửi lại dữ liệu lớn) + thêm test mới.
        var sua = dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("x2", phienBan: 1, testAn: [new(null, null, Giu: 0), new("7", "1")]), false, NgonNgu);
        Assert.Equal(["BI-MAT-5", "1"], sua.TestAn.Select(t => t.MongDoi));
        Assert.Equal(409, Assert.Throws<LoiDeThi>(() => dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("x2", phienBan: 1), false, NgonNgu)).Status);

        Assert.True(dv.XoaBaiRieng(CoHang, de.Id, "x2"));
        Assert.DoesNotContain(dv.Store.Lay(de.Id)!.Bai, b => b.BaiId == "x2");
        Assert.False(dv.XoaBaiRieng(CoHang, de.Id, "x2"));
    }

    // ============================================================ kết quả, khoá Robo

    [Fact]
    public async Task KetQua_TungEmDiemTungBaiTongVaThoiGian_ChiLopMinh()
    {
        var (dv, de) = await TaoDe();
        await dv.LuuAsync(QuanTri, de.Id, YeuCau(lop: [LopA.Id, LopB.Id]));
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        await dv.NopAsync(An, de.Id, new("tong", "python", "nua"), Cham("nua"));
        await dv.NopAsync(An, de.Id, new("hieu", "python", "dung"), Cham("dung"));
        _gio.BayGio = Mo.AddMinutes(11);
        await dv.KetThucAsync(An, de.Id);
        await dv.BatDauAsync(Chi, de.Id);

        var kq = await dv.KetQuaAsync(CoHang, de.Id);
        Assert.Equal(10m, kq.TongDiemToiDa);
        Assert.Equal(["tong", "hieu"], kq.Bai.Select(b => b.Id));
        Assert.Equal(["Nguyễn An", "Trần Bình", "Lê Chi"], kq.HocSinh.Select(h => h.HoTen));   // Lê Chi: lượt ngoài lớp cô Hằng, cô là người tạo đề
        var an = kq.HocSinh[0];
        Assert.Equal("da-xong", an.TrangThai);
        Assert.Equal(1.5m, an.Diem["tong"]);
        Assert.Equal(4m, an.Diem["hieu"]);
        Assert.Equal(5.5m, an.TongDiem);
        Assert.Equal(600, an.ThoiGianLamGiay);
        Assert.Equal("chua-lam", kq.HocSinh[1].TrangThai);
        Assert.Null(kq.HocSinh[1].Diem["tong"]);
        Assert.Equal("dang-lam", kq.HocSinh[2].TrangThai);

        // Thầy Bảo (không tạo đề) chỉ thấy học sinh lớp mình, không xem được bài nộp của lớp khác.
        var bao = await dv.KetQuaAsync(ThayBao, de.Id);
        Assert.Equal(["Lê Chi"], bao.HocSinh.Select(h => h.HoTen));
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.LanNopCuaHocSinhAsync(ThayBao, de.Id, UidAn))).Status);
        var nop = await dv.LanNopCuaHocSinhAsync(CoHang, de.Id, UidAn);
        Assert.Equal(["hieu", "tong"], nop.Select(n => n.BaiId).Distinct().Order());
        Assert.All(nop, n => Assert.Equal(n.BaiId == "hieu" ? "dung" : "nua", n.Code));
    }

    [Fact]
    public async Task KetQua_QuanTriXemLopDaKetThuc_VanThayTenLop_GiaoDeThiKhong()
    {
        var (dv, de) = await TaoDe();
        await dv.LuuAsync(QuanTri, de.Id, YeuCau(lop: [LopA.Id, LopB.Id]));
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(Chi, de.Id);
        // Lớp B kết thúc: QLĐT chỉ trả lớp này khi admin hỏi kèm ?ca_ket_thuc=1.
        var lopBCu = LopB with { TrangThai = "hoan_thanh" };
        _qldt.LopNguoiDay[Admin] = [LopA];
        _qldt.LopKetThuc[Admin] = [lopBCu];

        var kq = await dv.KetQuaAsync(QuanTri, de.Id);
        Assert.Equal(LopB.Ten, kq.HocSinh.Single(h => h.HoTen == "Lê Chi").Lop);
        // Giao đề vẫn chỉ cho lớp còn mở.
        var dePhu = await dv.LuuAsync(QuanTri, null, YeuCau(lop: [], ten: "Đề phụ"));
        Assert.Equal(400, (await Assert.ThrowsAsync<LoiDeThi>(() => dv.GiaoLopAsync(QuanTri, dePhu.Id, new([LopB.Id])))).Status);
    }

    [Fact]
    public async Task DangThi_KhoaRoboVaNopThuongChoBaiTrongDe()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.False(dv.DangThiBai(UidAn, "tong"));
        await dv.BatDauAsync(An, de.Id);
        Assert.True(dv.DangThiBai(UidAn, "tong"));
        Assert.False(dv.DangThiBai(UidAn, "bai-khac"));
        Assert.False(dv.DangThiBai(UidBinh, "tong"));
        _gio.BayGio = Mo.AddMinutes(47);
        Assert.False(dv.DangThiBai(UidAn, "tong"));                     // hết giờ: dùng Robo lại bình thường
    }

    [Fact]
    public async Task DangThi_KhoaRoboMoiBai_TheoHocSinh()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.False(dv.DangThi(UidAn));
        await dv.BatDauAsync(An, de.Id);
        Assert.True(dv.DangThi(UidAn));                                 // khoá Robo cả ở bài luyện tập khác
        Assert.False(dv.DangThi(UidBinh));
        await dv.KetThucAsync(An, de.Id);
        Assert.False(dv.DangThi(UidAn));
    }

    [Fact]
    public async Task BaiNganHangTrongDeChuaDong_CheTestAnKhiNopThuong()
    {
        var (dv, de) = await TaoDe();
        Assert.True(dv.BaiTrongDeChuaDong("tong"));                     // sắp mở: em chưa bắt đầu vẫn bị che
        Assert.False(dv.BaiTrongDeChuaDong("khong-trong-de"));
        Assert.False(dv.BaiTrongDeChuaDong(null));
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.True(dv.BaiTrongDeChuaDong("tong"));
        _gio.BayGio = Dong;
        Assert.False(dv.BaiTrongDeChuaDong("tong"));                    // đề đóng rồi: nộp thường xem lại test ẩn như cũ
        // Bài riêng của đề không thuộc ngân hàng bài.
        _gio.BayGio = Mo.AddMinutes(-10);
        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("r1"), true, NgonNgu);
        Assert.False(dv.BaiTrongDeChuaDong("r1"));
    }

    [Fact]
    public async Task Nop_GuiDonCungLuc_ChiChamMotLan_KhongVuotGioiHan()
    {
        var (dv, de) = await TaoDe();
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        var cho = new TaskCompletionSource();
        var dangCham = 0;
        DeThiDichVu.HamCham chamCham = async (bai, testAn, k) =>
        {
            Interlocked.Increment(ref dangCham);
            await cho.Task;
            return await Cham("dung")(bai, testAn, k);
        };
        var dau = dv.NopAsync(An, de.Id, new("tong", "python", "dung"), chamCham);
        var dong = await Assert.ThrowsAsync<LoiDeThi>(() => dv.NopAsync(An, de.Id, new("tong", "python", "dung"), chamCham));
        Assert.Equal(429, dong.Status);
        cho.SetResult();
        await dau;
        Assert.Equal(1, dangCham);
        Assert.Single(await dv.LanNopCuaToiAsync(An, de.Id, "tong"));
        // Chấm xong thì nộp tiếp được.
        await dv.NopAsync(An, de.Id, new("tong", "python", "nua"), Cham("nua"));
        Assert.Equal(2, (await dv.LanNopCuaToiAsync(An, de.Id, "tong")).Count);
    }

    [Fact]
    public async Task XoaBaiRieng_TangPhienBan_TrangSuaDeCuNhan409()
    {
        var (dv, de) = await TaoDe();
        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("r1"), true, NgonNgu);
        var moTruoc = dv.Store.Lay(de.Id)!;                             // trang sửa đề mở lúc này (có bài r1)
        Assert.True(dv.XoaBaiRieng(CoHang, de.Id, "r1"));
        Assert.Equal(moTruoc.PhienBan + 1, dv.Store.Lay(de.Id)!.PhienBan);
        var loi = await Assert.ThrowsAsync<LoiDeThi>(() => dv.LuuAsync(CoHang, de.Id,
            YeuCau(bai: [new("tong", 6), new("r1", 10)], phienBan: moTruoc.PhienBan)));
        Assert.Equal(409, loi.Status);
        Assert.Contains("Tải lại", loi.Message);
    }

    [Fact]
    public async Task QldtLoi_ChuaCoKetQuaCu_Bao503()
    {
        var (dv, de) = await TaoDe();
        _qldt.LoiTam = 502;
        await Assert.ThrowsAsync<ChuaTaiDuocQuyenException>(() => dv.XemAsync(An, de.Id));
        _qldt.LoiTam = null;
        Assert.NotNull(await dv.XemAsync(An, de.Id));
        _qldt.LoiTam = 502;
        _gio.BayGio = _gio.BayGio.AddMinutes(5);                       // hết hạn giữ nhưng QLĐT lỗi: dùng kết quả cũ
        Assert.NotNull(await dv.XemAsync(An, de.Id));
    }

    // ============================================================ ngân hàng đề: công khai / riêng

    static async Task<LoiDeThi> Loi(Func<Task> f) => await Assert.ThrowsAsync<LoiDeThi>(f);

    [Fact]
    public async Task NganHangDe_MacDinhRieng_DocFileCuKhongCoTruongMoi()
    {
        var (dv, de) = await TaoDe(thuMuc: ThuMuc);
        Assert.False(de.CongKhai);

        // File đề lưu từ trước khi có chế độ công khai: không có trường congKhai → đọc được, là đề riêng.
        var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(ThuMuc, de.Id + ".json")))!.AsObject();
        Assert.True(json.Remove("congKhai"));
        var cu = de with { Id = "dt-cu" };
        json["id"] = cu.Id;
        File.WriteAllText(Path.Combine(ThuMuc, "dt-cu.json"), json.ToJsonString());
        var lai = new DeThiStore(ThuMuc);
        Assert.False(lai.Lay("dt-cu")!.CongKhai);
        Assert.Equal(de.Ten, lai.Lay("dt-cu")!.Ten);

        // Lưu lại không gửi chế độ: giữ như cũ; bật công khai rồi khởi động lại vẫn công khai.
        var cong = await dv.LuuAsync(CoHang, de.Id, YeuCau() with { CongKhai = true });
        Assert.True(cong.CongKhai);
        Assert.True((await dv.LuuAsync(CoHang, de.Id, YeuCau())).CongKhai);
        Assert.True(new DeThiStore(ThuMuc).Lay(de.Id)!.CongKhai);
    }

    [Fact]
    public async Task NganHangDe_DeRieng_GiaoVienKhacKhongThay_QuanTriThayHet()
    {
        var (dv, de) = await TaoDe();
        Assert.Empty(await dv.CuaThayCoAsync(ThayBao));
        Assert.Equal(404, (await Loi(() => dv.DeThayCoXemAsync(ThayBao, de.Id))).Status);
        Assert.Equal(404, (await Loi(() => dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id])))).Status);
        Assert.Equal(404, (await Loi(() => dv.KetQuaAsync(ThayBao, de.Id))).Status);
        Assert.Equal(404, (await Loi(() => dv.XemAsync(ThayBao, de.Id))).Status);
        Assert.DoesNotContain(dv.Store.Lay(de.Id)!.Lop, l => l.Id == LopB.Id);

        // Quản trị thấy mọi đề, cả đề riêng chưa giao cho lớp nào.
        var chuaGiao = await dv.LuuAsync(CoHang, null, YeuCau(lop: [], ten: "Đề nháp"));
        Assert.Equal(new[] { de.Id, chuaGiao.Id }.Order(), (await dv.CuaThayCoAsync(QuanTri)).Select(d => d.Id).Order());
        Assert.NotNull(await dv.DeThayCoXemAsync(QuanTri, chuaGiao.Id));
        // Quản trị đổi chế độ được.
        Assert.True((await dv.LuuAsync(QuanTri, chuaGiao.Id, YeuCau(lop: [], ten: "Đề nháp") with { CongKhai = true })).CongKhai);
        Assert.Equal(GvA, dv.Store.Lay(chuaGiao.Id)!.NguoiTaoId);
    }

    [Fact]
    public async Task NganHangDe_CongKhai_GiaoVienKhacThemLopMinh_KhongSuaNoiDung_KhongGoLopNguoiKhac()
    {
        var (dv, de) = await TaoDe(YeuCau() with { CongKhai = true });
        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("r1"), true, NgonNgu);
        de = dv.Store.Lay(de.Id)!;

        var ds = await dv.CuaThayCoAsync(ThayBao);
        Assert.Equal([de.Id], ds.Select(d => d.Id));
        var xem = await dv.DeThayCoXemAsync(ThayBao, de.Id);
        var ct = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(xem, ThayBao, dv), JsonSerializerOptions.Web);
        Assert.True(ct.GetProperty("congKhai").GetBoolean());
        Assert.True(ct.GetProperty("duocGiaoLop").GetBoolean());
        Assert.False(ct.GetProperty("duocSua").GetBoolean());
        Assert.False(ct.GetProperty("cuaToi").GetBoolean());
        Assert.Equal(3, ct.GetProperty("bai").GetArrayLength());

        // Không sửa nội dung, bài riêng, không xoá, không đổi chế độ.
        Assert.Equal(403, (await Loi(() => dv.LuuAsync(ThayBao, de.Id, YeuCau(lop: [LopB.Id], phienBan: de.PhienBan)))).Status);
        Assert.Equal(403, (await Loi(() => dv.LuuAsync(ThayBao, de.Id, YeuCau() with { CongKhai = false }))).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.Xoa(ThayBao, de.Id)).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.LuuBaiRieng(ThayBao, de.Id, BaiRieng("r1", phienBan: 1), false, NgonNgu)).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.XoaBaiRieng(ThayBao, de.Id, "r1")).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.GoiYBaiRieng(ThayBao, de.Id)).Status);

        // Chỉ giao được lớp mình; giao lớp B → lớp A của cô Hằng giữ nguyên, nội dung đề không đổi.
        Assert.Contains("lớp bạn đang phụ trách", (await Loi(() => dv.GiaoLopAsync(ThayBao, de.Id, new([LopA.Id, LopB.Id])))).Message);
        var giao = await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id]));
        Assert.Equal([LopA.Id, LopB.Id], giao.Lop.Select(l => l.Id));
        Assert.Equal(GvB, giao.Lop[1].NguoiGiaoId);
        // Chỉ đổi lớp: phiên bản nội dung, người sửa giữ nguyên (trang sửa đề của cô Hằng không bị báo "vừa sửa"); phiên bản lớp tăng.
        Assert.Equal((de.PhienBan, de.NguoiSuaId, de.LucSua), (giao.PhienBan, giao.NguoiSuaId, giao.LucSua));
        Assert.Equal(de.PhienBanLop + 1, giao.PhienBanLop);
        Assert.Equal((de.Ten, de.MoTa, de.ThoiGianPhut, de.MoLuc, de.DongLuc, GvA, true), (giao.Ten, giao.MoTa, giao.ThoiGianPhut, giao.MoLuc, giao.DongLuc, giao.NguoiTaoId, giao.CongKhai));
        Assert.Equal(de.Bai, giao.Bai);
        Assert.Same(de.BaiRieng, giao.BaiRieng);

        // Học sinh lớp B thấy và làm được đề.
        _gio.BayGio = Mo.AddMinutes(1);
        Assert.Single(await dv.DanhSachAsync(Chi));
        await dv.BatDauAsync(Chi, de.Id);

        // Bỏ giao: chỉ gỡ được lớp mình, lớp A vẫn còn.
        var bo = await dv.GiaoLopAsync(ThayBao, de.Id, new([]));
        Assert.Equal([LopA.Id], bo.Lop.Select(l => l.Id));
        // Chủ đề lưu với trang mở từ trước khi thầy Bảo giao lớp (phiên bản nội dung vẫn đúng, phiên bản lớp cũ): lưu được,
        // lớp B do thầy Bảo vừa giao giữ nguyên.
        await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id]));
        var cu = await dv.LuuAsync(CoHang, de.Id, YeuCau(lop: [LopA.Id], phienBan: bo.PhienBan, ten: "Đã sửa") with { PhienBanLop = bo.PhienBanLop });
        Assert.Equal([LopA.Id, LopB.Id], cu.Lop.Select(l => l.Id));
        Assert.Equal("Đã sửa", cu.Ten);
        // Cô Hằng lưu đề (chỉ gửi lớp mình): lớp B do thầy Bảo giao vẫn giữ.
        var sua = await dv.LuuAsync(CoHang, de.Id, YeuCau(lop: [LopA.Id], ten: "Đã sửa"));
        Assert.Equal([LopA.Id, LopB.Id], sua.Lop.Select(l => l.Id));
        Assert.Equal(GvB, sua.Lop[1].NguoiGiaoId);
    }

    [Fact]
    public async Task NganHangDe_TroGiangDayThay_KhongGoLopChuDeDaGiao()
    {
        // Thầy Bảo cũng phụ trách lớp A (trợ giảng / dạy thay): lớp A do cô Hằng giao không gỡ được, cả đề riêng lẫn đề công khai.
        _qldt.LopNguoiDay[GvB] = [LopA, LopB];
        foreach (var congKhai in new[] { false, true })
        {
            var (dv, de) = await TaoDe(YeuCau() with { CongKhai = congKhai });
            Assert.Equal(GvA, de.Lop[0].NguoiGiaoId);
            var ct = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(await dv.DeThayCoXemAsync(ThayBao, de.Id), ThayBao, dv,
                await dv.IdLopCuaToiAsync(ThayBao)), JsonSerializerOptions.Web);
            Assert.False(ct.GetProperty("lop")[0].GetProperty("banGiao").GetBoolean());

            var sau = await dv.GiaoLopAsync(ThayBao, de.Id, new([]));
            Assert.Equal([LopA.Id], sau.Lop.Select(l => l.Id));
            Assert.Equal(de.PhienBanLop, sau.PhienBanLop);
            if (!congKhai) continue;
            // Đề công khai: thêm lớp B rồi bỏ cả hai → chỉ lớp B (do thầy Bảo giao) bị gỡ.
            await dv.GiaoLopAsync(ThayBao, de.Id, new([LopA.Id, LopB.Id]));
            Assert.Equal([LopA.Id, LopB.Id], dv.Store.Lay(de.Id)!.Lop.Select(l => l.Id));
            Assert.Equal(GvA, dv.Store.Lay(de.Id)!.Lop[0].NguoiGiaoId);       // gửi lại lớp A không đổi người giao
            Assert.Equal([LopA.Id], (await dv.GiaoLopAsync(ThayBao, de.Id, new([]))).Lop.Select(l => l.Id));
        }

        // File đề cũ (lớp chưa ghi người giao): coi như chủ đề giao, thầy cô khác không gỡ được.
        var (dv2, de2) = await TaoDe(YeuCau() with { CongKhai = true });
        dv2.Store.CapNhat(de2.Id, d => d! with { Lop = [new(LopA.Id, LopA.Ten)] });
        Assert.Equal([LopA.Id], (await dv2.GiaoLopAsync(ThayBao, de2.Id, new([]))).Lop.Select(l => l.Id));
    }

    [Fact]
    public async Task NganHangDe_CongKhai_GiaoVienKhacChiThayLopMinh()
    {
        var lopC = LopB with { Id = Guid.NewGuid(), Ten = "Python K12-A", HocVien = [] };
        _qldt.LopNguoiDay[GvA] = [LopA, lopC];
        var (dv, de) = await TaoDe(YeuCau(lop: [LopA.Id, lopC.Id]) with { CongKhai = true });
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id]));
        var xem = await dv.DeThayCoXemAsync(ThayBao, de.Id);

        var ct = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(xem, ThayBao, dv, await dv.IdLopCuaToiAsync(ThayBao)), JsonSerializerOptions.Web);
        Assert.Equal([LopB.Id], ct.GetProperty("lop").EnumerateArray().Select(l => l.GetProperty("id").GetGuid()));
        Assert.True(ct.GetProperty("lop")[0].GetProperty("banGiao").GetBoolean());
        Assert.Equal(2, ct.GetProperty("soLopKhac").GetInt32());
        Assert.Equal(JsonValueKind.Null, ct.GetProperty("soLuot").ValueKind);
        Assert.False(ct.TryGetProperty("nguoiTaoId", out _));
        Assert.DoesNotContain("K12-A", ct.GetRawText());

        // Chủ đề thấy hết lớp và số lượt.
        var chu = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(xem, CoHang, dv), JsonSerializerOptions.Web);
        Assert.Equal(3, chu.GetProperty("lop").GetArrayLength());
        Assert.Equal(0, chu.GetProperty("soLopKhac").GetInt32());
        Assert.Equal(1, chu.GetProperty("soLuot").GetInt32());
    }

    [Fact]
    public async Task NganHangDe_ChuyenVeRieng_GiuLopDaGiao_ChanGiaoThem()
    {
        var (dv, de) = await TaoDe(YeuCau() with { CongKhai = true });
        var giao = await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id]));
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(Chi, de.Id);

        var rieng = await dv.LuuAsync(CoHang, de.Id, YeuCau(phienBan: giao.PhienBan) with { CongKhai = false });
        Assert.False(rieng.CongKhai);
        Assert.Contains(rieng.Lop, l => l.Id == LopB.Id);                 // lớp thầy Bảo đã giao vẫn giữ
        Assert.NotNull(await dv.LayBaiAsync(ThayBao, de.Id, "tong"));      // còn xem được vì lớp mình đang được giao
        Assert.NotNull(await dv.XemAsync(Chi, de.Id));                     // học sinh đang thi không bị mất đề
        var ct = JsonSerializer.SerializeToElement(DeThiEndpoints.ChiTiet(await dv.DeThayCoXemAsync(ThayBao, de.Id), ThayBao, dv), JsonSerializerOptions.Web);
        Assert.False(ct.GetProperty("duocGiaoLop").GetBoolean());

        // Không đổi gì: không lỗi, không tăng phiên bản. Bỏ giao lớp mình được, giao lại thì bị chặn.
        Assert.Equal((rieng.PhienBan, rieng.PhienBanLop), await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id])) is var k ? (k.PhienBan, k.PhienBanLop) : default);
        var bo = await dv.GiaoLopAsync(ThayBao, de.Id, new([]));
        Assert.Equal([LopA.Id], bo.Lop.Select(l => l.Id));
        Assert.Empty(await dv.CuaThayCoAsync(ThayBao));
        Assert.Equal(404, (await Loi(() => dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id])))).Status);

        // Một đề riêng khác vẫn đang giao lớp B (quản trị giao): thầy Bảo không giao thêm được lớp nào khác vào đó.
        var lopC = LopB with { Id = Guid.NewGuid(), Ten = "Python 3", HocVien = [] };
        _qldt.LopNguoiDay[GvB] = [LopB, lopC];
        var de2 = await dv.LuuAsync(QuanTri, null, YeuCau(lop: [LopB.Id], ten: "Đề riêng của quản trị"));
        var loi = await Loi(() => dv.GiaoLopAsync(ThayBao, de2.Id, new([LopB.Id, lopC.Id])));
        Assert.Equal(403, loi.Status);
        Assert.Equal(DeThiDichVu.LoiDeDaRieng, loi.Message);
    }

    [Fact]
    public async Task NganHangDe_CongKhai_KetQuaTheoLop_KhongLoTestAnLoiGiai()
    {
        var (dv, de) = await TaoDe(YeuCau() with { CongKhai = true });
        dv.LuuBaiRieng(CoHang, de.Id, BaiRieng("r1"), true, NgonNgu);
        await dv.GiaoLopAsync(ThayBao, de.Id, new([LopB.Id]));
        _gio.BayGio = Mo.AddMinutes(1);
        await dv.BatDauAsync(An, de.Id);
        await dv.NopAsync(An, de.Id, new("tong", "python", "dung"), Cham("dung"));
        await dv.BatDauAsync(Chi, de.Id);
        await dv.NopAsync(Chi, de.Id, new("r1", "python", "dung"), Cham("dung"));

        Assert.Equal(["Lê Chi"], (await dv.KetQuaAsync(ThayBao, de.Id)).HocSinh.Select(h => h.HoTen));
        Assert.Equal(403, (await Loi(() => dv.LanNopCuaHocSinhAsync(ThayBao, de.Id, UidAn))).Status);
        Assert.Single(await dv.LanNopCuaHocSinhAsync(ThayBao, de.Id, UidChi));
        Assert.Equal(["Nguyễn An", "Trần Bình", "Lê Chi"], (await dv.KetQuaAsync(CoHang, de.Id)).HocSinh.Select(h => h.HoTen));
        Assert.Equal(3, (await dv.KetQuaAsync(QuanTri, de.Id)).HocSinh.Count);

        // Giáo viên khác xem đề / xem thử bài: không có test ẩn, lời giải mẫu; không mở được bài riêng ở trình soạn, không chạy thử.
        var de2 = dv.Store.Lay(de.Id)!;
        var json = JsonSerializer.Serialize(DeThiEndpoints.ChiTiet(await dv.DeThayCoXemAsync(ThayBao, de.Id), ThayBao, dv), JsonSerializerOptions.Web)
            + JsonSerializer.Serialize(await dv.XemAsync(ThayBao, de.Id))
            + JsonSerializer.Serialize(DeThiEndpoints.BaiChoHocSinh(await dv.LayBaiAsync(ThayBao, de.Id, "r1")))
            + JsonSerializer.Serialize(DeThiEndpoints.BaiChoHocSinh(await dv.LayBaiAsync(ThayBao, de.Id, "tong")))
            + JsonSerializer.Serialize((await dv.CuaThayCoAsync(ThayBao)).Select(d => d.Id));
        Assert.DoesNotContain("BI-MAT", json);
        Assert.DoesNotContain("print(len", json);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.XemBaiRieng(ThayBao, de2.Id, "r1")).Status);
        Assert.Equal(403, Assert.Throws<LoiDeThi>(() => dv.DeDuocSua(ThayBao, de2.Id)).Status);
        Assert.Equal(403, (await Loi(() => DeThiEndpoints.ChayThuBaiRiengAsync(dv, ThayBao, de2.Id,
            new YeuCauChayThu("r1", "python", "print(1)", "token", [new("1", "1")], []), null!, default))).Status);
    }

    [Fact]
    public void CheTestAn_GiuLoiBienDich()
    {
        var kq = new KetQuaNop(
            [new("Ví dụ 1", false, "AC", 1, "1", "1", "1", null), new("Test ẩn 1", true, "CE", 0, "bi-mat", "", "x", "SyntaxError")],
            new TomTatCham("CE", "CE", "SyntaxError", 1, 2));
        var che = DeThiDichVu.CheTestAn(kq);
        Assert.Equal("SyntaxError", che.Tests[1].ThongBaoLoi);
        Assert.Null(che.Tests[1].DauVao);
        Assert.Equal("SyntaxError", che.TomTat.Loi);
        Assert.Equal("CE Test ẩn 1", che.TomTat.Text);
    }
}
