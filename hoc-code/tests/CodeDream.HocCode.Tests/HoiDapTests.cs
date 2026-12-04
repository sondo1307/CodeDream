using System.Net;
using System.Text;
using CodeDream.HocCode.AI;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocCode.Tests;

sealed class QldtGia : IQldtClient
{
    public Dictionary<Guid, HocSinhQldt> HocSinh { get; } = [];
    public Dictionary<Guid, List<LopQldt>> LopNguoiDay { get; } = [];
    public List<(Guid NguoiNhan, string TieuDe, string? Link)> ThongBao { get; } = [];

    public Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default) => throw new NotSupportedException();
    /// <summary>Số lần gọi HocSinhAsync (kiểm tra bộ nhớ đệm quyền học).</summary>
    public int SoLanHoiHocSinh { get; private set; }
    /// <summary>Đặt mã lỗi (vd 502) để giả QLĐT đang lỗi tạm thời.</summary>
    public int? LoiTam { get; set; }
    public Task<HocSinhQldt> HocSinhAsync(Guid userId, CancellationToken ct = default)
    {
        SoLanHoiHocSinh++;
        if (LoiTam is { } ma) throw new QldtException("QLĐT lỗi", ma);
        return HocSinh.TryGetValue(userId, out var h) ? Task.FromResult(h) : throw new QldtException("không có", 404);
    }
    /// <summary>Lớp đã kết thúc: chỉ trả thêm khi gọi với caKetThuc (giống QLĐT ?ca_ket_thuc=1 cho admin).</summary>
    public Dictionary<Guid, List<LopQldt>> LopKetThuc { get; } = [];
    /// <summary>Các lần gọi LopCuaNguoiDayAsync: (người dạy, có gửi cờ ca_ket_thuc không).</summary>
    public List<(Guid UserId, bool CaKetThuc)> LanHoiLop { get; } = [];
    public Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, bool caKetThuc = false, CancellationToken ct = default)
    {
        LanHoiLop.Add((userId, caKetThuc));
        return Task.FromResult((LopNguoiDay.GetValueOrDefault(userId) ?? [])
            .Concat(caKetThuc ? LopKetThuc.GetValueOrDefault(userId) ?? [] : []).ToList());
    }
    public Task GuiThongBaoAsync(Guid nguoiNhanId, string tieuDe, string noiDung, string? link, CancellationToken ct = default)
    {
        ThongBao.Add((nguoiNhanId, tieuDe, link));
        return Task.CompletedTask;
    }
    public Task DoiMatKhauHocSinhAsync(Guid userId, string matKhauCu, string matKhauMoi, CancellationToken ct = default) =>
        throw new NotSupportedException();
    public Task DatLaiMatKhauHocSinhAsync(string taiKhoan, string sdtPhuHuynh, string matKhauMoi, CancellationToken ct = default) =>
        throw new NotSupportedException();
    public Task<string> TimTaiKhoanHocSinhAsync(string hoTen, string sdtPhuHuynh, CancellationToken ct = default) =>
        throw new NotSupportedException();
}

public class HoiDapServiceTests
{
    static readonly Guid GvA = Guid.NewGuid(), TgA = Guid.NewGuid(), GvB = Guid.NewGuid(), Admin = Guid.NewGuid();
    static readonly Guid HsAn = Guid.NewGuid(), HvAn = Guid.NewGuid(), HsBinh = Guid.NewGuid(), HvBinh = Guid.NewGuid();
    static readonly LopQldt LopA = new(Guid.NewGuid(), "Python 1", "PY1", "dang_hoc", "Python cơ bản",
        new(GvA, "Cô Hằng"), new(TgA, "Trợ giảng Minh"), null,
        [new(HvAn, "Nguyễn An", HsAn, null), new(HvBinh, "Trần Bình", null, null)]);
    static readonly LopQldt LopB = new(Guid.NewGuid(), "C++ 2", "CPP2", "dang_hoc", null, new(GvB, "Thầy Bảo"), null, null, []);

    static readonly NguoiDungHienTai An = new(HsAn, "Nguyễn An", VaiTroHocCode.HocSinh, HvAn);
    static readonly NguoiDungHienTai Binh = new(HsBinh, "Trần Bình", VaiTroHocCode.HocSinh, HvBinh);
    static readonly NguoiDungHienTai CoHang = new(GvA, "Cô Hằng", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai ThayBao = new(GvB, "Thầy Bảo", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai QuanTri = new(Admin, "Admin", VaiTroHocCode.QuanTri, null);

    static (HoiDapService svc, QldtGia qldt) Tao()
    {
        var qldt = new QldtGia();
        qldt.HocSinh[HsAn] = new(HvAn, "Nguyễn An", [LopA]);
        qldt.HocSinh[HsBinh] = new(HvBinh, "Trần Bình", [LopA]);
        qldt.LopNguoiDay[GvA] = [LopA];
        qldt.LopNguoiDay[TgA] = [LopA];
        qldt.LopNguoiDay[GvB] = [LopB];
        var bai = new BaiHoc("tong", "Tổng 1..n", "", "cap2", "đề", new Dictionary<string, string>(), [], 4, []);
        var svc = new HoiDapService(new HoiDapStore(null), qldt, new BaiHocStore([bai]), new LienKetQldtOptions(),
            TimeProvider.System, NullLogger<HoiDapService>.Instance);
        return (svc, qldt);
    }

    static YeuCauHoiThayCo Hoi(string noiDung = "Thầy cô ơi em sai ở đâu?") =>
        new("tong", "python", "print(1)", "WA test 1", null, noiDung, GoiYCuaRobo: ["Em thử n = 0?"]);

    [Fact]
    public async Task HocSinhGui_GanDungLop_BaoChoGiaoVienVaTroGiang()
    {
        var (svc, qldt) = Tao();
        var c = await svc.GuiCauHoiAsync(An, Hoi());
        Assert.Equal(LopA.Id, c.LopId);
        Assert.Equal([GvA, TgA], c.NguoiDayIds);
        Assert.Equal(["Em thử n = 0?"], c.GoiYCuaRobo);
        Assert.Equal(TrangThaiCauHoi.Moi, c.TrangThai);
        Assert.Equal(2, qldt.ThongBao.Count);
        Assert.All(qldt.ThongBao, t => Assert.EndsWith($"/thay-co/#{c.Id}", t.Link));
    }

    [Fact]
    public async Task HocSinhKhac_KhongXemDuoc()
    {
        var (svc, _) = Tao();
        var c = await svc.GuiCauHoiAsync(An, Hoi());
        var e = Assert.Throws<LoiHoiDap>(() => svc.XemCuaHocSinh(Binh, c.Id));
        Assert.Equal(404, e.Status);
        Assert.Empty(svc.CuaHocSinh(Binh, null));
    }

    [Fact]
    public async Task ThayCoLopKhac_KhongXemDuoc_QuanTriXemDuoc()
    {
        var (svc, _) = Tao();
        var c = await svc.GuiCauHoiAsync(An, Hoi());
        Assert.Single(await svc.CuaThayCoAsync(CoHang, null, null));
        Assert.Empty(await svc.CuaThayCoAsync(ThayBao, null, null));
        await Assert.ThrowsAsync<LoiHoiDap>(() => svc.XemCuaThayCoAsync(ThayBao, c.Id));
        Assert.Single(await svc.CuaThayCoAsync(QuanTri, null, null));
    }

    [Fact]
    public async Task LopCuaThayCo_QuanTriBatCaKetThuc_ThayLopDaKetThuc_ThayCoThuongKhong()
    {
        var (svc, qldt) = Tao();
        var lopCu = LopB with { Id = Guid.NewGuid(), Ten = "C++ cũ", TrangThai = "hoan_thanh" };
        qldt.LopNguoiDay[Admin] = [LopA, LopB];
        qldt.LopKetThuc[Admin] = [lopCu];
        qldt.LopKetThuc[GvB] = [lopCu];   // dù QLĐT có trả, thầy cô thường không được gửi cờ

        Assert.Equal(2, (await svc.LopCuaThayCoAsync(QuanTri)).Count);
        Assert.Contains(await svc.LopCuaThayCoAsync(QuanTri, caKetThuc: true), l => l.Id == lopCu.Id);
        Assert.DoesNotContain(await svc.LopCuaThayCoAsync(ThayBao, caKetThuc: true), l => l.Id == lopCu.Id);
    }

    [Fact]
    public async Task TraLoiQuaLai_TrangThaiVaChuaDoc()
    {
        var (svc, _) = Tao();
        var c = await svc.GuiCauHoiAsync(An, Hoi());
        Assert.Equal(1, (await svc.CuaThayCoAsync(CoHang, TrangThaiCauHoi.Moi, null))[0].ChuaDocCuaThayCo);

        await Task.Delay(5); // để thời điểm tin nhắn sau khác thời điểm đọc
        var sau = await svc.ThayCoTraLoiAsync(CoHang, c.Id, new("Em xem lại range nhé"));
        Assert.Equal(TrangThaiCauHoi.DangTraoDoi, sau.TrangThai);
        Assert.Equal(1, svc.CuaHocSinh(An, "tong")[0].ChuaDocCuaHocSinh);
        Assert.Equal(0, svc.XemCuaHocSinh(An, c.Id).ChuaDocCuaHocSinh);

        await svc.DoiTrangThaiAsync(CoHang, c.Id, TrangThaiCauHoi.DaXong);
        var moLai = svc.HocSinhNhanTiep(An, c.Id, new("Em sửa rồi mà vẫn sai", "print(2)"));
        Assert.Equal(TrangThaiCauHoi.DangTraoDoi, moLai.TrangThai); // hỏi tiếp thì mở lại
        Assert.Equal("print(2)", moLai.Code);
        Assert.Equal(3, moLai.TinNhan.Count);
    }

    [Fact]
    public async Task CauHoi_KemTestLanChayGanNhat_ThayCoXemDuoc_TestLonBiCat()
    {
        var (svc, _) = Tao();
        var lon = new string('9', HoiDapService.SoKyTuMoiOTest + 500);
        var tests = new List<TestDaChay>
        {
            new() { Ten = "Ví dụ 1", DauVao = "5", MongDoi = "15", DauRa = "15", Loai = "AC" },
            new() { Ten = "Test ẩn 1", DauVao = lon, MongDoi = "1", DauRa = "", Loai = "TLE", ThongBaoLoi = "quá 2 giây", An = true },
        };
        tests.AddRange(Enumerable.Range(0, 40).Select(i => new TestDaChay { Ten = $"t{i}", Loai = "AC" }));
        var c = await svc.GuiCauHoiAsync(An, Hoi() with { Tests = tests });

        var xem = await svc.XemCuaThayCoAsync(CoHang, c.Id);
        Assert.Equal(HoiDapService.SoTestToiDa, xem.Tests.Count);
        Assert.Equal("15", xem.Tests[0].DauRa);
        Assert.True(xem.Tests[1].An);
        Assert.Equal("quá 2 giây", xem.Tests[1].ThongBaoLoi);
        Assert.Equal(HoiDapService.SoKyTuMoiOTest + 3, xem.Tests[1].DauVao!.Length);
        Assert.EndsWith("...", xem.Tests[1].DauVao);
    }

    [Fact]
    public void GonTests_NhieuTest_UuTienGiuTestSai_GiuThuTu()
    {
        var ds = Enumerable.Range(1, 50).Select(i => new TestDaChay { Ten = $"t{i}", Loai = i == 40 ? "WA" : "AC" }).ToList();
        var gon = HoiDapService.GonTests(ds);
        Assert.Equal(HoiDapService.SoTestToiDa, gon.Count);
        Assert.Contains(gon, t => t.Ten == "t40" && t.Loai == "WA");
        Assert.Equal(gon.OrderBy(t => int.Parse(t.Ten[1..])).Select(t => t.Ten), gon.Select(t => t.Ten));
    }

    [Fact]
    public async Task NhanTiepKemCode_ThayKetQuaVaTestCu()
    {
        var (svc, _) = Tao();
        var c = await svc.GuiCauHoiAsync(An, Hoi() with { Tests = [new() { Ten = "Ví dụ 1", DauVao = "5", MongDoi = "15", DauRa = "10", Loai = "WA" }] });

        var khongCode = svc.HocSinhNhanTiep(An, c.Id, new("Em hỏi thêm"));
        Assert.Equal("WA test 1", khongCode.KetQuaCham);   // không gửi code mới: giữ kết quả cũ
        Assert.Single(khongCode.Tests);

        var moi = svc.HocSinhNhanTiep(An, c.Id, new("Em sửa rồi", "print(15)", "AC", null, [new() { Ten = "Ví dụ 1", DauVao = "5", MongDoi = "15", DauRa = "15", Loai = "AC" }]));
        Assert.Equal("AC", moi.KetQuaCham);
        Assert.Equal("15", moi.Tests[0].DauRa);

        var chuaChay = svc.HocSinhNhanTiep(An, c.Id, new("Code khác, chưa chạy", "print(0)"));
        Assert.Equal("chưa chạy", chuaChay.KetQuaCham);   // code mới mà không kèm kết quả: không giữ kết quả của code cũ
        Assert.Empty(chuaChay.Tests);
    }

    [Fact]
    public async Task HocSinhKhongGuiDuocChoLopKhongHoc()
    {
        var (svc, _) = Tao();
        var e = await Assert.ThrowsAsync<LoiHoiDap>(() => svc.GuiCauHoiAsync(An, Hoi() with { LopId = LopB.Id }));
        Assert.Equal(403, e.Status);
    }

    [Fact]
    public async Task ThayCoKhongTraLoiDuocCauHoiCuaHocSinh_VaNguocLai()
    {
        var (svc, _) = Tao();
        await Assert.ThrowsAsync<LoiHoiDap>(() => svc.CuaThayCoAsync(An, null, null));
        await Assert.ThrowsAsync<LoiHoiDap>(() => svc.GuiCauHoiAsync(CoHang, Hoi()));
    }

    [Fact]
    public async Task GioiHanSoCauMoiNgay()
    {
        var (svc, _) = Tao();
        for (int i = 0; i < HoiDapService.SoCauMoiNgayToiDa; i++) await svc.GuiCauHoiAsync(An, Hoi($"câu {i}"));
        var e = await Assert.ThrowsAsync<LoiHoiDap>(() => svc.GuiCauHoiAsync(An, Hoi("thêm")));
        Assert.Equal(429, e.Status);
    }

    [Theory]
    [InlineData(new[] { "admin" }, VaiTroHocCode.QuanTri)]
    [InlineData(new[] { "giao_vien" }, VaiTroHocCode.ThayCo)]
    [InlineData(new[] { "tro_giang" }, VaiTroHocCode.ThayCo)]
    [InlineData(new[] { "quan_ly" }, VaiTroHocCode.ThayCo)]
    [InlineData(new[] { "hoc_sinh" }, VaiTroHocCode.HocSinh)]
    [InlineData(new[] { "phu_huynh" }, null)]
    [InlineData(new[] { "sale" }, null)]
    public void VaiTroTuQldt(string[] vaiTro, string? ketQua) => Assert.Equal(ketQua, VaiTroHocCode.TuQldt(vaiTro));

    [Fact]
    public void LuuRaFile_DocLaiDuoc()
    {
        var p = Path.Combine(Path.GetTempPath(), $"hoi-dap-{Guid.NewGuid():N}", "hoi-dap.json");
        try
        {
            var s = new HoiDapStore(p);
            var c = s.Them(new CauHoiThayCo { HocSinhTen = "An", TinNhan = [new() { NoiDung = "xin chào" }] });
            var doc = new HoiDapStore(p).Lay(c.Id);
            Assert.Equal("An", doc!.HocSinhTen);
            Assert.Equal("xin chào", doc.TinNhan[0].NoiDung);
        }
        finally { Directory.Delete(Path.GetDirectoryName(p)!, true); }
    }
}

public class QldtClientTests
{
    sealed class MayChuGia(Func<HttpRequestMessage, (HttpStatusCode, string)> traLoi) : HttpMessageHandler
    {
        public List<HttpRequestMessage> DaNhan { get; } = [];
        public List<string> NoiDung { get; } = [];
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            DaNhan.Add(req);
            NoiDung.Add(req.Content is null ? "" : await req.Content.ReadAsStringAsync(ct));
            var (code, body) = traLoi(req);
            return new HttpResponseMessage(code) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }

    static (QldtClient, MayChuGia) Tao(Func<HttpRequestMessage, (HttpStatusCode, string)> traLoi, string khoa = "bi-mat")
    {
        var may = new MayChuGia(traLoi);
        var keys = new ApiKeyFile { Qldt = new KhoaQldt { KhoaTichHop = khoa } };
        return (new QldtClient(new HttpClient(may), new LienKetQldtOptions { DiaChiApi = "http://qldt/api/v1" }, keys, TimeProvider.System), may);
    }

    [Fact]
    public async Task DangNhap_DocDungDinhDangQldt()
    {
        var id = Guid.NewGuid();
        var (c, may) = Tao(_ => (HttpStatusCode.OK,
            """{"success":true,"data":{"access_token":"x","token_type":"Bearer","user":{"id":"ID","ho_ten":"Cô Hằng","vai_tros":[{"ma":"giao_vien","ten":"Giáo viên"}]}}}""".Replace("ID", id.ToString())));
        var dn = await c.DangNhapAsync("0902000001", "123456");
        Assert.Equal(id, dn.UserId);
        Assert.Equal("Cô Hằng", dn.HoTen);
        Assert.Equal(["giao_vien"], dn.VaiTro);
        Assert.Equal("http://qldt/api/v1/auth/login", may.DaNhan[0].RequestUri!.ToString());
        Assert.Contains("\"tai_khoan\":\"0902000001\"", may.NoiDung[0]);
        Assert.False(may.DaNhan[0].Headers.Contains("X-Tich-Hop-Key")); // không gửi khoá cho API công khai
    }

    const string HocSinhJson = """{"success":true,"data":{"hoc_vien":{"id":"HV","ho_ten":"Nguyễn An"},"lop":[]MUC}}""";

    [Theory]
    [InlineData("")]
    [InlineData(""","muc_hoc_code":null""")]
    public async Task HocSinh_ThieuHoacNullMucHocCode_LaKhongGioiHan(string muc)
    {
        var (c, _) = Tao(_ => (HttpStatusCode.OK, HocSinhJson.Replace("HV", Guid.NewGuid().ToString()).Replace("MUC", muc)));
        Assert.Null((await c.HocSinhAsync(Guid.NewGuid())).MucHocCode);
    }

    [Fact]
    public async Task HocSinh_DocMucHocCode()
    {
        var (c, may) = Tao(_ => (HttpStatusCode.OK, HocSinhJson.Replace("HV", Guid.NewGuid().ToString())
            .Replace("MUC", ""","muc_hoc_code":["newbie-c1"," sql-c01 ","newbie-c1",""]""")));
        var hs = await c.HocSinhAsync(Guid.NewGuid());
        Assert.Equal(["newbie-c1", "sql-c01"], hs.MucHocCode);
        Assert.True(may.DaNhan[0].Headers.Contains("X-Tich-Hop-Key"));
    }

    [Fact]
    public async Task HocSinh_MucHocCodeRong_LaChuaMoChuongNao()
    {
        var (c, _) = Tao(_ => (HttpStatusCode.OK, HocSinhJson.Replace("HV", Guid.NewGuid().ToString()).Replace("MUC", ""","muc_hoc_code":[]""")));
        Assert.Equal([], (await c.HocSinhAsync(Guid.NewGuid())).MucHocCode!);
    }

    [Fact]
    public async Task DangNhapSai_Nem401()
    {
        var (c, _) = Tao(_ => (HttpStatusCode.Unauthorized, """{"success":false,"message":"sai thông tin"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.DangNhapAsync("a", "b"));
        Assert.Equal(401, e.Status);
    }

    [Fact]
    public async Task LopNguoiDay_DocSnakeCase_VaGuiKhoa()
    {
        var lop = Guid.NewGuid(); var gv = Guid.NewGuid(); var hv = Guid.NewGuid(); var u = Guid.NewGuid();
        var (c, may) = Tao(_ => (HttpStatusCode.OK, $$"""
            {"success":true,"data":[{"id":"{{lop}}","ten":"Python 1","ma_lop":"PY1","trang_thai":"dang_hoc","khoa_hoc":"Python",
              "giao_vien":{"id":"{{gv}}","ho_ten":"Cô Hằng"},"tro_giang":null,"quan_ly":null,
              "hoc_vien":[{"id":"{{hv}}","ho_ten":"Nguyễn An","user_id":"{{u}}","ngay_sinh":null,"truong":"THCS A"}]}]}
            """));
        var ds = await c.LopCuaNguoiDayAsync(gv);
        var l = Assert.Single(ds);
        Assert.Equal("PY1", l.MaLop);
        Assert.Equal("Cô Hằng", l.GiaoVien!.HoTen);
        Assert.Equal(u, l.HocVien![0].UserId);
        Assert.Equal([gv], l.NguoiDay);
        Assert.Equal("bi-mat", may.DaNhan[0].Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.EndsWith($"/tich-hop/hoc-code/nguoi-day/{gv}/lop", may.DaNhan[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task LopNguoiDay_CaKetThuc_GuiCo_VaBoNhoDemTachTheoCo()
    {
        var gv = Guid.NewGuid();
        var (c, may) = Tao(req => (HttpStatusCode.OK, req.RequestUri!.Query.Contains("ca_ket_thuc=1")
            ? """{"success":true,"data":[{"id":"11111111-1111-1111-1111-111111111111","ten":"Cũ","trang_thai":"hoan_thanh"}]}"""
            : """{"success":true,"data":[]}"""));

        Assert.Empty(await c.LopCuaNguoiDayAsync(gv));
        Assert.Equal("hoan_thanh", Assert.Single(await c.LopCuaNguoiDayAsync(gv, caKetThuc: true)).TrangThai);
        Assert.Empty(await c.LopCuaNguoiDayAsync(gv));                       // lấy từ bộ nhớ đệm của danh sách không cờ
        Assert.Single(await c.LopCuaNguoiDayAsync(gv, caKetThuc: true));     // lấy từ bộ nhớ đệm của danh sách có cờ
        Assert.Equal(2, may.DaNhan.Count);
        Assert.EndsWith($"/nguoi-day/{gv}/lop", may.DaNhan[0].RequestUri!.ToString());
        Assert.EndsWith($"/nguoi-day/{gv}/lop?ca_ket_thuc=1", may.DaNhan[1].RequestUri!.ToString());
    }

    [Fact]
    public async Task LopXemDuoc_ChiQuanTriMoiGuiCoCaKetThuc()
    {
        var qldt = new QldtGia();
        var gv = Guid.NewGuid(); var ad = Guid.NewGuid();
        await qldt.LopXemDuocAsync(new NguoiDungHienTai(gv, "Cô", VaiTroHocCode.ThayCo, null), caKetThuc: true);
        await qldt.LopXemDuocAsync(new NguoiDungHienTai(ad, "Admin", VaiTroHocCode.QuanTri, null), caKetThuc: true);
        await qldt.LopXemDuocAsync(new NguoiDungHienTai(ad, "Admin", VaiTroHocCode.QuanTri, null));
        Assert.Equal([(gv, false), (ad, true), (ad, false)], qldt.LanHoiLop);
    }

    [Fact]
    public async Task DatLaiMatKhauHocSinh_GuiDungDuongDanBodyVaKhoa()
    {
        var (c, may) = Tao(_ => (HttpStatusCode.OK, """{"success":true,"message":"Đã đặt mật khẩu mới"}"""));
        await c.DatLaiMatKhauHocSinhAsync("nguyenan", "0912345678", "matkhau1");
        Assert.EndsWith("/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau", may.DaNhan[0].RequestUri!.ToString());
        Assert.Equal("bi-mat", may.DaNhan[0].Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.Contains("\"tai_khoan\":\"nguyenan\"", may.NoiDung[0]);
        Assert.Contains("\"sdt_phu_huynh\":\"0912345678\"", may.NoiDung[0]);
        Assert.Contains("\"mat_khau_moi\":\"matkhau1\"", may.NoiDung[0]);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, 400)]
    [InlineData(HttpStatusCode.TooManyRequests, 429)]
    public async Task DatLaiMatKhauHocSinh_LoiQldt_GiuMaVaThongBao(HttpStatusCode ma, int status)
    {
        var (c, _) = Tao(_ => (ma, """{"success":false,"message":"Tên đăng nhập hoặc số điện thoại bố/mẹ không đúng."}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.DatLaiMatKhauHocSinhAsync("a", "0912345678", "123456"));
        Assert.Equal(status, e.Status);
        Assert.Contains("bố/mẹ", e.Message);
    }

    [Fact]
    public async Task DoiMatKhauHocSinh_GuiDungDuongDanBodyVaKhoa_GiuLoi()
    {
        var hs = Guid.NewGuid();
        var (c, may) = Tao(_ => (HttpStatusCode.OK, """{"success":true,"message":"Đã đổi mật khẩu"}"""));
        await c.DoiMatKhauHocSinhAsync(hs, "cu123456", "moi12345");
        Assert.EndsWith("/tich-hop/hoc-code/hoc-sinh/doi-mat-khau", may.DaNhan[0].RequestUri!.ToString());
        Assert.Equal("bi-mat", may.DaNhan[0].Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.Contains($"\"user_id\":\"{hs}\"", may.NoiDung[0]);
        Assert.Contains("\"mat_khau_cu\":\"cu123456\"", may.NoiDung[0]);
        Assert.Contains("\"mat_khau_moi\":\"moi12345\"", may.NoiDung[0]);

        var (c2, _) = Tao(_ => (HttpStatusCode.BadRequest, """{"success":false,"message":"Mật khẩu hiện tại không đúng"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c2.DoiMatKhauHocSinhAsync(hs, "sai", "moi12345"));
        Assert.Equal(400, e.Status);
        Assert.Contains("không đúng", e.Message);
    }

    [Fact]
    public async Task TimTaiKhoanHocSinh_GuiDungVaDocTenDangNhap()
    {
        var (c, may) = Tao(_ => (HttpStatusCode.OK, """{"success":true,"data":{"tai_khoan":"nguyenan2"}}"""));
        Assert.Equal("nguyenan2", await c.TimTaiKhoanHocSinhAsync("Nguyễn An", "0912 345 678"));
        Assert.EndsWith("/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan", may.DaNhan[0].RequestUri!.ToString());
        Assert.Equal("bi-mat", may.DaNhan[0].Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.Contains("\"ho_ten\":\"Nguy", may.NoiDung[0]);
        Assert.Contains("\"sdt_phu_huynh\":\"0912 345 678\"", may.NoiDung[0]);
    }

    [Fact]
    public async Task TimTaiKhoanHocSinh_KhongThay_Nem400()
    {
        var (c, _) = Tao(_ => (HttpStatusCode.BadRequest, """{"success":false,"message":"Không tìm thấy tài khoản"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.TimTaiKhoanHocSinhAsync("A", "0912345678"));
        Assert.Equal(400, e.Status);
    }

    [Fact]
    public async Task ChuaDienKhoa_BaoLoiRo()
    {
        var (c, may) = Tao(_ => (HttpStatusCode.OK, "{}"), khoa: "");
        var e = await Assert.ThrowsAsync<QldtException>(() => c.HocSinhAsync(Guid.NewGuid()));
        Assert.Contains("KhoaTichHop", e.Message);
        Assert.Empty(may.DaNhan);
    }

    [Fact]
    public async Task HocSinh_DocHocVienVaLop()
    {
        var hv = Guid.NewGuid(); var lop = Guid.NewGuid();
        var (c, _) = Tao(_ => (HttpStatusCode.OK, $$$"""
            {"success":true,"data":{"hoc_vien":{"id":"{{{hv}}}","ho_ten":"Nguyễn An","truong":null},
              "lop":[{"id":"{{{lop}}}","ten":"Python 1","ma_lop":null,"trang_thai":"dang_hoc","khoa_hoc":null,"giao_vien":null,"tro_giang":null,"quan_ly":null}]}}
            """));
        var hs = await c.HocSinhAsync(Guid.NewGuid());
        Assert.Equal(hv, hs.HocVienId);
        Assert.Equal(lop, Assert.Single(hs.Lop).Id);
    }
}
