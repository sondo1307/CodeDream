using System.Security.Claims;
using System.Text.Json;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.SoanBai;
using Microsoft.AspNetCore.Http;

namespace CodeDream.HocCode.Tests;

/// <summary>Trang soạn bài: bản soạn phủ lên kho bài (không ghi vào Data), kiểm tra hợp lệ, phân quyền.</summary>
public sealed class SoanBaiTests : IDisposable
{
    static readonly string[] NgonNgu = ["python", "cpp", "c", "java", "javascript", "csharp", "go", "sql"];
    static readonly NguoiDungHienTai ThayCo = new(Guid.NewGuid(), "Cô Lan", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai QuanTri = new(Guid.NewGuid(), "Quản trị", VaiTroHocCode.QuanTri, null);
    static readonly NguoiDungHienTai HocSinh = new(Guid.NewGuid(), "Em An", VaiTroHocCode.HocSinh, Guid.NewGuid());

    readonly string _goc = Path.Combine(Path.GetTempPath(), "soan-bai-" + Guid.NewGuid().ToString("N"));
    string Data => Path.Combine(_goc, "Data");
    string DuLieu => Path.Combine(_goc, "du-lieu", "soan-bai");
    string FileBai => Path.Combine(Data, "chuong", "c1", "bai", "tong.json");

    public SoanBaiTests()
    {
        var ch = Path.Combine(Data, "chuong", "c1");
        Directory.CreateDirectory(Path.Combine(ch, "bai"));
        Directory.CreateDirectory(Path.Combine(ch, "test-an"));
        Directory.CreateDirectory(Path.Combine(ch, "goi-y"));
        File.WriteAllText(Path.Combine(ch, "chuong.json"), """
            { "id": "c1", "ten": "Basic · Chương 1", "thuTu": 1, "soBaiDau": 10, "nhomTuoi": "cap2",
              "codeMau": { "python": "# code chung\n" }, "khaiNiemChuaDay": ["mảng"], "bacGoiYToiDa": 3 }
            """);
        File.WriteAllText(FileBai, """
            { "id": "tong", "tieuDe": "Tổng hai số", "moTaNgan": "Cộng", "nhomTuoi": "", "deBai": "Tính a + b.",
              "codeMau": {}, "tests": [ { "dauVao": "1 2", "mongDoi": "3" } ], "bacGoiYToiDa": 0, "khaiNiemChuaDay": [],
              "thuTu": 1, "doKho": 1, "maGoc": "TONG", "soSanh": "token" }
            """);
        File.WriteAllText(Path.Combine(ch, "test-an", "tong.json"), """[ { "dauVao": "5 5", "mongDoi": "10" }, { "dauVao": "0 0", "mongDoi": "0" } ]""");
        File.WriteAllText(Path.Combine(ch, "goi-y", "tong.json"), """[ { "loai": "WA", "bac": 1, "noiDung": "Em đọc lại đề." } ]""");
    }

    public void Dispose()
    {
        try { Directory.Delete(_goc, true); } catch (IOException) { }
    }

    SoanBaiStore TaoStore(string? thuMuc = "") => new(BaiHocStore.TuThuMuc(Data), thuMuc == "" ? DuLieu : thuMuc);

    static YeuCauLuuBai YeuCau(string id = "tong", string tieuDe = "Tổng hai số (sửa)", List<TestSoan>? tests = null,
        List<TestSoan>? testAn = null, int? phienBan = null) =>
        new(id, "c1", tieuDe, "", "", "Tính tổng a + b.\n\n### Đầu vào\n\nHai số.", new() { ["cpp"] = "int main(){}" },
            tests ?? [new("1 2", "3")], testAn ?? [new("7 8", "15")], 0, [],
            [new GoiYSoanSan("WA", 1, "Kiểm tra lại phép cộng."), new GoiYSoanSan("TLE", 2, "Không cần vòng lặp.")],
            1, 2, "TONG", "token", "a, b = map(int, input().split())\nprint(a + b)", "python", phienBan);

    [Fact]
    public void Luu_PhuLenKhoNgay_KhongGhiVaoData()
    {
        var truoc = File.ReadAllText(FileBai);
        var s = TaoStore();
        Assert.Equal("Tổng hai số", s.Kho.Lay("tong")!.TieuDe);
        Assert.Equal(2, s.Kho.SoTestAn("tong"));

        var ban = s.Luu(YeuCau(), ThayCo, laMoi: false, NgonNgu);

        var b = s.Kho.Lay("tong")!;
        Assert.Equal("Tổng hai số (sửa)", b.TieuDe);
        Assert.Equal(10, b.SoHienThi);                          // chương đánh số từ 10, bài thứ nhất
        Assert.Equal("int main(){}", b.CodeMau["cpp"]);         // code riêng của bài thay code chung
        Assert.Equal(["mảng"], b.KhaiNiemChuaDay);               // để trống thì lấy của chương
        Assert.Equal(3, b.BacGoiYToiDa);
        Assert.Equal(2, b.GoiYSoanSan!.Count);
        Assert.Equal("15", Assert.Single(s.Kho.TestAn("tong")).MongDoi);
        Assert.Equal(1, s.Kho.SoTestAn("tong"));
        Assert.Equal("Tổng hai số (sửa)", Assert.Single(s.Kho.DanhSach()).TieuDe);
        Assert.Equal(1, ban.PhienBan);
        Assert.Equal("Cô Lan", ban.NguoiSua);
        Assert.Equal(ThayCo.UserId, Assert.Single(ban.LichSu).NguoiSuaId);

        Assert.Equal(truoc, File.ReadAllText(FileBai));        // file trong Data không đổi
        Assert.True(File.Exists(Path.Combine(DuLieu, "tong.json")));
        Assert.Empty(Directory.GetFiles(DuLieu, "*.tmp"));

        // Khởi động lại: đọc kho gốc rồi phủ bản soạn từ thư mục dữ liệu.
        var lai = TaoStore();
        Assert.Equal("Tổng hai số (sửa)", lai.Kho.Lay("tong")!.TieuDe);
        Assert.Equal("15", Assert.Single(lai.Kho.TestAn("tong")).MongDoi);
        Assert.Equal("a, b = map(int, input().split())\nprint(a + b)", lai.LoiGiai("tong").Code);
        Assert.Equal("ban-soan", lai.LoiGiai("tong").Nguon);
    }

    [Fact]
    public void LoiGiaiMau_KhongNamTrongBaiGuiHocSinh()
    {
        var s = TaoStore();
        s.Luu(YeuCau(), ThayCo, false, NgonNgu);
        var json = JsonSerializer.Serialize(s.Kho.Lay("tong"), JsonSerializerOptions.Web);
        Assert.DoesNotContain("print(a + b)", json);
        Assert.DoesNotContain("15", json);                      // test ẩn cũng không nằm trong bài
    }

    [Fact]
    public void BoBanSoan_VeBanGoc_CatVaoDaBo()
    {
        var s = TaoStore();
        s.Luu(YeuCau(), ThayCo, false, NgonNgu);
        Assert.True(s.Bo("tong", QuanTri));

        Assert.Equal("Tổng hai số", s.Kho.Lay("tong")!.TieuDe);
        Assert.Equal(2, s.Kho.TestAn("tong").Count);
        Assert.False(File.Exists(Path.Combine(DuLieu, "tong.json")));
        Assert.Single(Directory.GetFiles(Path.Combine(DuLieu, "da-bo"), "tong-*.json"));
        Assert.Equal("Tổng hai số", TaoStore().Kho.Lay("tong")!.TieuDe);
        Assert.False(s.Bo("tong", QuanTri));
    }

    [Fact]
    public void ThemBaiMoi_VaoCuoiChuong()
    {
        var s = TaoStore();
        var (id, thuTu) = s.GoiYBaiMoi("c1");
        Assert.Equal("c1-b2", id);
        Assert.Equal(2, thuTu);

        s.Luu(YeuCau(id, "Hiệu hai số") with { ThuTu = thuTu, TestAn = [], CodeMau = [] }, ThayCo, laMoi: true, NgonNgu);

        Assert.Equal(["tong", "c1-b2"], s.Kho.DanhSach().Select(b => b.Id));
        Assert.Equal(2, s.Kho.DanhSachChuong().Single().SoBai);
        Assert.Equal("# code chung\n", s.Kho.Lay("c1-b2")!.CodeMau["python"]);
        Assert.True(s.Lay("c1-b2")!.LaBaiMoi);
        Assert.False(s.Kho.CoBanGoc("c1-b2"));
        Assert.Equal("c1-b3", s.GoiYBaiMoi("c1").Id);

        // Thêm trùng mã: báo lỗi.
        var e = Assert.Throws<LoiSoanBai>(() => s.Luu(YeuCau(id), ThayCo, laMoi: true, NgonNgu));
        Assert.Equal(400, e.Status);

        // Xoá bài mới: không còn trên web.
        Assert.True(s.Bo(id, ThayCo));
        Assert.Null(s.Kho.Lay(id));
        Assert.Single(s.Kho.DanhSach());
    }

    [Fact]
    public void KiemTraHopLe_TruocKhiLuu()
    {
        var s = TaoStore();
        var loi = s.KiemTra(YeuCau("Tong!", "  ") with
        {
            Chuong = "khong-co", DeBai = "", Tests = [], TestAn = [], SoSanh = "gi-do", ThuTu = 0, DoKho = 9,
            CodeMau = new() { ["brainfuck"] = "+" }, GoiYSoanSan = [new GoiYSoanSan("XX", 7, "")],
        }, laMoi: true, NgonNgu);
        Assert.Contains(loi, l => l.StartsWith("Mã bài"));
        Assert.Contains(loi, l => l.Contains("chương"));
        Assert.Contains(loi, l => l.Contains("tiêu đề"));
        Assert.Contains(loi, l => l.Contains("đề bài"));
        Assert.Contains(loi, l => l.Contains("ít nhất một test"));
        Assert.Contains(loi, l => l.Contains("Cách so"));
        Assert.Contains(loi, l => l.Contains("Thứ tự"));
        Assert.Contains(loi, l => l.Contains("Độ khó"));
        Assert.Contains(loi, l => l.Contains("brainfuck"));
        Assert.Contains(loi, l => l.Contains("Gợi ý 1: loại"));
        Assert.Contains(loi, l => l.Contains("Gợi ý 1: bậc"));
        Assert.Contains(loi, l => l.Contains("Gợi ý 1: chưa có nội dung"));

        Assert.Contains(s.KiemTra(YeuCau(tests: [new("1", "")]), false, NgonNgu), l => l.Contains("đầu ra mong đợi"));
        Assert.Contains(s.KiemTra(YeuCau() with { SoSanh = "kiem-tra" }, false, NgonNgu), l => l.Contains("kiểm tra riêng"));
        Assert.Contains(s.KiemTra(YeuCau(testAn: [new(null, null, Giu: 5)]), false, NgonNgu), l => l.Contains("test cũ"));
        Assert.Empty(s.KiemTra(YeuCau(), false, NgonNgu));

        var e = Assert.Throws<LoiSoanBai>(() => s.Luu(YeuCau(tieuDe: ""), ThayCo, false, NgonNgu));
        Assert.Equal(400, e.Status);
        Assert.Equal("Tổng hai số", s.Kho.Lay("tong")!.TieuDe);   // lỗi thì không đổi gì
    }

    [Fact]
    public void GiuTestLon_KhongCanGuiLai()
    {
        var s = TaoStore();
        // Giữ test ẩn thứ 2 (0 0 → 0), bỏ test thứ nhất, thêm một test mới.
        s.Luu(YeuCau(testAn: [new(null, null, Giu: 1), new("2 3", "5")]), ThayCo, false, NgonNgu);
        Assert.Equal(["0", "5"], s.Kho.TestAn("tong").Select(t => t.MongDoi));
    }

    [Fact]
    public void NguoiKhacVuaSua_BaoXungDot()
    {
        var s = TaoStore();
        s.Luu(YeuCau(phienBan: 0), ThayCo, false, NgonNgu);
        var e = Assert.Throws<LoiSoanBai>(() => s.Luu(YeuCau(tieuDe: "Bản cũ", phienBan: 0), QuanTri, false, NgonNgu));
        Assert.Equal(409, e.Status);
        var ban = s.Luu(YeuCau(tieuDe: "Bản mới", phienBan: 1), QuanTri, false, NgonNgu);
        Assert.Equal(2, ban.PhienBan);
        Assert.Equal(["Cô Lan", "Quản trị"], ban.LichSu.Select(l => l.NguoiSua));
    }

    [Fact]
    public void VeBanGoc_PhienBanKhongQuayVe0_TrangCuBiChan()
    {
        var s = TaoStore();
        s.Luu(YeuCau(phienBan: 0), ThayCo, false, NgonNgu);                     // A mở bản soạn phiên bản 1
        Assert.True(s.Bo("tong", QuanTri));                                     // B về bản gốc
        Assert.Equal(2, s.PhienBanHienTai("tong"));
        var c = s.Luu(YeuCau(tieuDe: "Bản của C", phienBan: 2), QuanTri, false, NgonNgu);
        Assert.Equal(3, c.PhienBan);
        // Trang của A (phiên bản 1) không ghi đè được bản của C.
        Assert.Equal(409, Assert.Throws<LoiSoanBai>(() => s.Luu(YeuCau(tieuDe: "Bản của A", phienBan: 1), ThayCo, false, NgonNgu)).Status);
        Assert.Equal("Bản của C", s.Kho.Lay("tong")!.TieuDe);

        // Khởi động lại sau khi bỏ: vẫn nhớ phiên bản (đọc từ da-bo).
        s.Bo("tong", QuanTri);
        Assert.Equal(4, TaoStore().PhienBanHienTai("tong"));
    }

    [Fact]
    public void HocSinhKhongLuuDuoc()
    {
        var s = TaoStore();
        Assert.Equal(403, Assert.Throws<LoiSoanBai>(() => s.Luu(YeuCau(), HocSinh, false, NgonNgu)).Status);
        Assert.Equal(403, Assert.Throws<LoiSoanBai>(() => s.Bo("tong", HocSinh)).Status);
    }

    [Fact]
    public void LuuVaDocCungLuc_AnToan()
    {
        var s = TaoStore(null);
        Parallel.For(0, 200, i =>
        {
            if (i % 4 == 0) s.Luu(YeuCau(tieuDe: $"Lần {i}"), ThayCo, false, NgonNgu);
            else if (i % 4 == 1) s.Luu(YeuCau($"moi-{i}") with { ThuTu = 100 + i }, ThayCo, true, NgonNgu);
            else
            {
                Assert.NotEmpty(s.Kho.DanhSach());
                Assert.NotNull(s.Kho.Lay("tong"));
                Assert.NotEmpty(s.Kho.TestAn("tong"));
                _ = s.Kho.DanhSachChuong();
            }
        });
        Assert.Equal(51, s.Kho.DanhSach().Count);
    }

    // ---------- Phân quyền API ----------

    static int Ma(IResult r) => Assert.IsAssignableFrom<IStatusCodeHttpResult>(r).StatusCode ?? 200;
    static JsonElement GiaTri(IResult r) =>
        JsonSerializer.SerializeToElement(Assert.IsAssignableFrom<IValueHttpResult>(r).Value, JsonSerializerOptions.Web);

    [Fact]
    public async Task HocSinh_KhongDungDuocApiSoanBai()
    {
        var s = TaoStore();
        s.Luu(YeuCau(), ThayCo, false, NgonNgu);
        var hs = HocSinh.ThanhPrincipal();
        var chuaDangNhap = new ClaimsPrincipal(new ClaimsIdentity());

        foreach (var u in new[] { hs, chuaDangNhap })
        {
            Assert.Equal(403, Ma(SoanBaiEndpoints.Cay(u, s)));
            var xem = SoanBaiEndpoints.XemBai("tong", u, s);
            Assert.Equal(403, Ma(xem));
            Assert.DoesNotContain("15", JsonSerializer.Serialize(GiaTri(xem)));      // không có test ẩn trong câu trả lời
            Assert.Equal(403, Ma(SoanBaiEndpoints.BaiMoi("c1", u, s)));
            Assert.Equal(403, Ma(SoanBaiEndpoints.Luu(YeuCau(tieuDe: "Học sinh sửa"), false, u, s, NgonNgu)));
            Assert.Equal(403, Ma(SoanBaiEndpoints.Bo("tong", u, s)));
            Assert.Equal(403, Ma(await SoanBaiEndpoints.ChayThuAsync(new("tong", "python", "print(1)", "token", [], []), u, s, null!, default)));
        }
        Assert.Equal("Tổng hai số (sửa)", s.Kho.Lay("tong")!.TieuDe);
    }

    [Fact]
    public void ThayCo_XemDuDuLieuBai()
    {
        var s = TaoStore();
        s.Luu(YeuCau(), ThayCo, false, NgonNgu);
        var tc = QuanTri.ThanhPrincipal();

        var cay = SoanBaiEndpoints.Cay(tc, s);
        Assert.Equal(200, Ma(cay));
        var ch = GiaTri(cay).GetProperty("chuong")[0];
        Assert.Equal("Basic", ch.GetProperty("nhom").GetString());
        Assert.True(ch.GetProperty("bai")[0].GetProperty("daSoan").GetBoolean());

        var xem = SoanBaiEndpoints.XemBai("tong", tc, s);
        Assert.Equal(200, Ma(xem));
        var d = GiaTri(xem);
        Assert.Equal("15", d.GetProperty("testAn")[0].GetProperty("mongDoi").GetString());
        Assert.Equal("print(a + b)", d.GetProperty("loiGiaiMau").GetString()!.Split('\n')[1]);
        Assert.Equal(2, d.GetProperty("bai").GetProperty("goiYSoanSan").GetArrayLength());
        Assert.Equal(1, d.GetProperty("phienBan").GetInt32());
        Assert.Equal("# code chung\n", d.GetProperty("chuong").GetProperty("codeMau").GetProperty("python").GetString());
        Assert.Equal(404, Ma(SoanBaiEndpoints.XemBai("khong-co", tc, s)));

        var luu = SoanBaiEndpoints.Luu(YeuCau(tieuDe: "") with { PhienBan = 1 }, false, tc, s, NgonNgu);
        Assert.Equal(400, Ma(luu));
    }

    [Fact]
    public void TestAnLon_ChiGuiDoanDau()
    {
        var s = TaoStore(null);
        var lon = new string('9', SoanBaiEndpoints.KyTuGuiToiDa + 5);
        s.Luu(YeuCau(testAn: [new(lon, "1")]), ThayCo, false, NgonNgu);
        var t = GiaTri(SoanBaiEndpoints.XemBai("tong", ThayCo.ThanhPrincipal(), s)).GetProperty("testAn")[0];
        Assert.True(t.GetProperty("lon").GetBoolean());
        Assert.Equal(0, t.GetProperty("giu").GetInt32());
        Assert.Equal(SoanBaiEndpoints.KyTuGuiToiDa, t.GetProperty("dauVao").GetString()!.Length);
    }

    // ---------- Kho bài thật ----------

    static string ThuMucApp() =>
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "CodeDream.HocCode");

    [Theory]
    [InlineData("Data")]
    [InlineData("DataDeepCode")]
    public void KhoThat_SoanDuocMoiChuong(string thuMuc)
    {
        var s = new SoanBaiStore(BaiHocStore.TuThuMuc(Path.Combine(ThuMucApp(), thuMuc)), null,
            Path.Combine(ThuMucApp(), "..", "..", "NguonBai"));
        var tc = ThayCo.ThanhPrincipal();
        var cay = GiaTri(SoanBaiEndpoints.Cay(tc, s)).GetProperty("chuong");
        Assert.True(cay.GetArrayLength() > 0);
        var id = cay[0].GetProperty("bai")[0].GetProperty("id").GetString()!;
        var d = GiaTri(SoanBaiEndpoints.XemBai(id, tc, s));
        Assert.Equal(id, d.GetProperty("bai").GetProperty("id").GetString());

        // Lưu lại nguyên trạng (giữ mọi test ẩn) thì vẫn hợp lệ và không đổi gì khi chấm.
        var tho = s.Kho.LayTho(id)!;
        var yc = new YeuCauLuuBai(tho.Id, tho.Chuong, tho.TieuDe, tho.MoTaNgan, tho.NhomTuoi, tho.DeBai, tho.CodeMau.ToDictionary(),
            tho.Tests.Select(t => new TestSoan(t.DauVao, t.MongDoi)).ToList(),
            s.Kho.TestAn(id).Select((_, i) => new TestSoan(null, null, i)).ToList(),
            tho.BacGoiYToiDa, tho.KhaiNiemChuaDay.ToList(), tho.GoiYSoanSan?.ToList(), tho.ThuTu, tho.DoKho, tho.MaGoc, tho.SoSanh, null, null, 0);
        var truoc = s.Kho.TestAn(id);
        Assert.Empty(s.KiemTra(yc, false, NgonNgu));
        s.Luu(yc, ThayCo, false, NgonNgu);
        Assert.Equal(truoc, s.Kho.TestAn(id));
        Assert.Equal(tho.TieuDe, s.Kho.Lay(id)!.TieuDe);
    }

    [Fact]
    public void KhoThat_LoiGiaiTuNguonBai()
    {
        var s = new SoanBaiStore(BaiHocStore.TuThuMuc(Path.Combine(ThuMucApp(), "Data")), null,
            Path.Combine(ThuMucApp(), "..", "..", "NguonBai"));
        var (code, ngonNgu, nguon) = s.LoiGiai("cpbariprime");
        Assert.False(string.IsNullOrWhiteSpace(code));
        Assert.Equal("python", ngonNgu);
        Assert.Equal("nguon-bai", nguon);
        Assert.Empty(s.Kho.LayTho("cpbariprime")!.CodeMau);   // bài không ghi code riêng: dùng code chung của chương
    }
}
