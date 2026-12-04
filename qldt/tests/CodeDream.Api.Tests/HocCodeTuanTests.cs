using System.Net;
using System.Text;
using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Endpoints;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.Api.Tests;

/// <summary>Các lớp test đổi biến môi trường TICH_HOP_HOC_CODE_KEY (dùng chung cả tiến trình) không chạy song song với nhau.</summary>
[CollectionDefinition(Ten)]
public sealed class KhoaTichHopHocCode
{
    public const string Ten = "Khoá tích hợp web học code";
}

/// <summary>
/// Tiến độ học code theo tuần (hợp đồng POST /api/tich-hop/qldt/tien-do-tuan của hoc-code) phía QLĐT: HocCodeClient với máy hoc-code giả,
/// câu trong tin Zalo tiến độ, bảng tóm tắt lớp, CSV; và ?ca_ket_thuc=1 của /tich-hop/hoc-code/nguoi-day/{id}/lop.
/// </summary>
[Collection(KhoaTichHopHocCode.Ten)]
public class HocCodeTuanTests : IDisposable
{
    private const string Khoa = "khoa-test-tuan";
    private readonly string? _khoaCu = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");

    public HocCodeTuanTests() => Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", Khoa);

    public void Dispose() => Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", _khoaCu);

    private sealed class MayGia(Func<HttpRequestMessage, string, HttpResponseMessage> traLoi) : HttpMessageHandler
    {
        public List<(HttpRequestMessage Req, string Body)> DaNhan { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(ct);
            DaNhan.Add((request, body));
            return traLoi(request, body);
        }
    }

    private sealed class NhaMayGia(HttpMessageHandler may) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(may, disposeHandler: false);
    }

    private static HttpResponseMessage Ok(string json) =>
        new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private static HocCodeClient Client(HttpMessageHandler may) =>
        new(new NhaMayGia(may), new AppConfig { HocCodeUrl = "http://hoc-code.test" }, NullLogger<HocCodeClient>.Instance);

    /// <summary>Đúng dạng hoc-code trả (record TienDoTuanKetQua, camelCase) cho mọi user id trong yêu cầu, 3 tuần.</summary>
    private static string TraLoiHocCode(string body)
    {
        using var doc = JsonDocument.Parse(body);
        var users = doc.RootElement.GetProperty("userIds").EnumerateArray().Select(e => e.GetGuid()).ToList();
        var hs = string.Join(",", users.Select((u, i) =>
            $"\"{u}\":[{{\"soNop\":{i},\"soDungMoi\":0}},{{\"soNop\":3,\"soDungMoi\":1}},{{\"soNop\":5,\"soDungMoi\":2}}]"));
        return "{\"tuan\":[\"2026-11-16\",\"2026-11-23\",\"2026-11-30\"],\"hocSinh\":{" + hs + "}}";
    }

    // ---------- HocCodeClient.TienDoTheoTuan ----------

    [Fact]
    public async Task Client_GuiDungHopDong_DocKetQua_BoHocSinhSaiDoDai()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var may = new MayGia((_, _) => Ok($$$"""
            {"tuan":["2026-11-23","2026-11-30"],
             "hocSinh":{"{{{a}}}":[{"soNop":4,"soDungMoi":2},{"soNop":1,"soDungMoi":1}],
                        "{{{b}}}":[{"soNop":4,"soDungMoi":2}]}}
            """));

        var (kq, loi) = await Client(may).TienDoTheoTuan([a, b, a, Guid.Empty], null, 2);

        Assert.Null(loi);
        Assert.NotNull(kq);
        Assert.Equal(["2026-11-23", "2026-11-30"], kq.Tuan);
        Assert.Equal([new HocCodeClient.TienDoMotTuan(4, 2), new HocCodeClient.TienDoMotTuan(1, 1)], kq.HocSinh[a]);
        Assert.False(kq.HocSinh.ContainsKey(b)); // trả thiếu tuần → bỏ

        var (req, body) = Assert.Single(may.DaNhan);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("http://hoc-code.test/api/tich-hop/qldt/tien-do-tuan", req.RequestUri!.ToString());
        Assert.Equal(Khoa, req.Headers.GetValues("X-Tich-Hop-Key").Single());
        using var doc = JsonDocument.Parse(body);
        Assert.Equal([a, b], doc.RootElement.GetProperty("userIds").EnumerateArray().Select(e => e.GetGuid()));
        Assert.Equal(JsonValueKind.Null, doc.RootElement.GetProperty("baiIds").ValueKind);
        Assert.Equal(2, doc.RootElement.GetProperty("soTuan").GetInt32());
    }

    [Fact]
    public async Task Client_EpSoTuan_VaGuiBaiIds()
    {
        var may = new MayGia((_, body) => Ok(TraLoiHocCode(body)));
        await Client(may).TienDoTheoTuan([Guid.NewGuid()], ["pnio1", "if1"], 99);
        await Client(may).TienDoTheoTuan([Guid.NewGuid()], [], 0);

        using var d1 = JsonDocument.Parse(may.DaNhan[0].Body);
        Assert.Equal(26, d1.RootElement.GetProperty("soTuan").GetInt32());
        Assert.Equal(["pnio1", "if1"], d1.RootElement.GetProperty("baiIds").EnumerateArray().Select(e => e.GetString()));
        using var d2 = JsonDocument.Parse(may.DaNhan[1].Body);
        Assert.Equal(1, d2.RootElement.GetProperty("soTuan").GetInt32());
        Assert.Equal(JsonValueKind.Null, d2.RootElement.GetProperty("baiIds").ValueKind); // rỗng = mọi bài
    }

    [Fact]
    public async Task Client_QuaHaiTramTaiKhoan_ChiaNhieuLanGoi_GopKetQua()
    {
        var users = Enumerable.Range(0, 450).Select(_ => Guid.NewGuid()).ToList();
        var may = new MayGia((_, body) => Ok(TraLoiHocCode(body)));

        var (kq, loi) = await Client(may).TienDoTheoTuan(users);

        Assert.Null(loi);
        Assert.Equal(3, may.DaNhan.Count);
        Assert.All(may.DaNhan, x => Assert.True(JsonDocument.Parse(x.Body).RootElement.GetProperty("userIds").GetArrayLength() <= 200));
        Assert.Equal(450, kq!.HocSinh.Count);
    }

    [Fact]
    public async Task Client_KhongCoAi_KhongGoi()
    {
        var may = new MayGia((_, _) => throw new InvalidOperationException("không được gọi"));
        var (kq, loi) = await Client(may).TienDoTheoTuan([]);
        Assert.Null(loi);
        Assert.Empty(kq!.Tuan);
        Assert.Empty(may.DaNhan);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "chưa có API tiến độ theo tuần")]
    [InlineData(HttpStatusCode.Unauthorized, "từ chối khoá")]
    [InlineData(HttpStatusCode.BadRequest, "lỗi 400")]
    public async Task Client_HocCodeTraLoi_BaoCauTiengViet_KhongNem(HttpStatusCode ma, string chua)
    {
        var (kq, loi) = await Client(new MayGia((_, _) => new HttpResponseMessage(ma))).TienDoTheoTuan([Guid.NewGuid()]);
        Assert.Null(kq);
        Assert.Contains(chua, loi);
    }

    [Fact]
    public async Task Client_HetGioCho_JsonLa_MatMang_KhongNem()
    {
        var u = Guid.NewGuid();
        var (kq1, loi1) = await Client(new MayGia((_, _) => throw new TaskCanceledException("timeout"))).TienDoTheoTuan([u]);
        Assert.Null(kq1);
        Assert.Contains("quá lâu", loi1);

        var (kq2, loi2) = await Client(new MayGia((_, _) => Ok("<html>"))).TienDoTheoTuan([u]);
        Assert.Null(kq2);
        Assert.NotNull(loi2);

        var (kq3, loi3) = await Client(new MayGia((_, _) => Ok("""{"tuan":[],"hocSinh":{}}"""))).TienDoTheoTuan([u]);
        Assert.Null(kq3);
        Assert.Contains("không đúng dạng", loi3);

        var (kq4, loi4) = await Client(new MayGia((_, _) => throw new HttpRequestException("mất mạng"))).TienDoTheoTuan([u]);
        Assert.Null(kq4);
        Assert.Contains("Không kết nối", loi4);
    }

    [Fact]
    public async Task Client_ChuaCauHinhKhoa_KhongGoi()
    {
        Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", null);
        var may = new MayGia((_, _) => throw new InvalidOperationException("không được gọi"));
        var (kq, loi) = await Client(may).TienDoTheoTuan([Guid.NewGuid()]);
        Assert.Null(kq);
        Assert.Contains("TICH_HOP_HOC_CODE_KEY", loi);
        Assert.Empty(may.DaNhan);
    }

    // ---------- Câu trong tin Zalo tiến độ ----------

    [Fact]
    public void CauTuanNay_HaiTuan_KhongHoatDong_KhongCoSoLieu()
    {
        HocCodeClient.TienDoMotTuan T(int nop, int dung) => new(nop, dung);
        Assert.Equal("Tuần này An làm đúng 3 bài mới trên web học code (tuần trước 1).", HocCodeTuanService.CauTuanNay("An", [T(4, 1), T(7, 3)]));
        Assert.Equal("Tuần này An chưa làm đúng bài mới nào trên web học code (tuần trước 2).", HocCodeTuanService.CauTuanNay("An", [T(5, 2), T(0, 0)]));
        Assert.Equal("Tuần này con làm đúng 1 bài mới trên web học code.", HocCodeTuanService.CauTuanNay(" ", [T(1, 1)]));
        Assert.Equal("", HocCodeTuanService.CauTuanNay("An", [T(0, 0), T(0, 0)])); // không học trên web học code → không thêm câu
        Assert.Equal("", HocCodeTuanService.CauTuanNay("An", null));
        Assert.Equal("", HocCodeTuanService.CauTuanNay("An", []));
    }

    [Fact]
    public void GhepTin_MauKhongCoBien_NoiCuoiTin_MauCoBien_ThayTaiCho()
    {
        const string cau = "Tuần này An làm đúng 3 bài mới trên web học code (tuần trước 1).";
        var bien = new Dictionary<string, string> { ["tieu_de"] = "Báo cáo", ["noi_dung"] = "Con học tốt" };

        var mauCu = HanhDongZalo.MacDinh(HanhDongZalo.BaoTienDo).MauPhuHuynh;
        Assert.Equal("Báo cáo\nCon học tốt\n" + cau, HocCodeTuanService.GhepTin(mauCu, bien, cau));

        const string mauMoi = "{tieu_de}\n{tien_do_tuan}\n{noi_dung}";
        Assert.Equal("Báo cáo\n" + cau + "\nCon học tốt", HocCodeTuanService.GhepTin(mauMoi, bien, cau));

        // Không có câu (hoc-code lỗi / em không làm bài): tin như cũ, biến trống không để lại dòng thừa.
        Assert.Equal("Báo cáo\nCon học tốt", HocCodeTuanService.GhepTin(mauCu, bien, ""));
        Assert.Equal("Báo cáo\nCon học tốt", HocCodeTuanService.GhepTin(mauMoi, bien, ""));
        Assert.Equal("Báo cáo Con học tốt", HocCodeTuanService.GhepTin("{tieu_de} {tien_do_tuan} {noi_dung}", bien, ""));
        Assert.Contains(HanhDongZalo.Tim(HanhDongZalo.BaoTienDo)!.Bien, b => b.Bien == "{tien_do_tuan}");
    }

    // ---------- Bảng lớp + CSV ----------

    [Fact]
    public void GopLop_CongCaLop_HocVienKhongTaiKhoanKhongCoSo()
    {
        var u1 = Guid.NewGuid();
        var u2 = Guid.NewGuid();
        var kq = new HocCodeClient.TienDoTuan(["2026-11-23", "2026-11-30"], new()
        {
            [u1] = [new(3, 1), new(0, 0)],
            [u2] = [new(2, 2), new(5, 1)],
        });
        var lop = HocCodeTuanService.GopLop(Guid.NewGuid(), "Python 1",
            [(Guid.NewGuid(), "An", u1), (Guid.NewGuid(), "Bình", u2), (Guid.NewGuid(), "Chi", null)], kq, null);

        Assert.Equal([5, 5], lop.TongNop);
        Assert.Equal([3, 1], lop.TongDungMoi);
        Assert.Equal([2, 1], lop.SoHocVienCoNop);
        Assert.Equal([3, 0], lop.HocVien[0].SoNop);
        Assert.False(lop.HocVien[2].CoTaiKhoan);
        Assert.Empty(lop.HocVien[2].SoNop);

        var loi = HocCodeTuanService.GopLop(Guid.NewGuid(), "L", [(Guid.NewGuid(), "An", u1)], null, "hoc-code tắt");
        Assert.Empty(loi.Tuan);
        Assert.Equal("hoc-code tắt", loi.Loi);
        Assert.Single(loi.HocVien);
    }

    [Theory]
    [InlineData("=1+1", "'=1+1")]
    [InlineData("+84 912", "'+84 912")]
    [InlineData("-5", "'-5")]
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    [InlineData("\tx", "'\tx")]
    [InlineData("Nguyễn, Văn A", "\"Nguyễn, Văn A\"")]
    [InlineData("Bé \"Bi\"", "\"Bé \"\"Bi\"\"\"")]
    [InlineData("=HYPERLINK(\"x\",\"y\")", "\"'=HYPERLINK(\"\"x\"\",\"\"y\"\")\"")]
    [InlineData("An", "An")]
    [InlineData(null, "")]
    public void Csv_ChanCongThuc_VaBocNgoacKep(string? vao, string ra) => Assert.Equal(ra, TienDoTuanCsv.O(vao));

    [Fact]
    public void Csv_CoBom_TieuDeTheoTuan_DongCaLop()
    {
        var u = Guid.NewGuid();
        var lop = HocCodeTuanService.GopLop(Guid.NewGuid(), "L", [(Guid.NewGuid(), "=cmd|' /C calc'!A0", u), (Guid.NewGuid(), "Chi", null)],
            new HocCodeClient.TienDoTuan(["2026-11-23", "2026-11-30"], new() { [u] = [new(3, 1), new(4, 2)] }), null);

        var file = TienDoTuanCsv.TaoFile(lop);
        Assert.Equal([0xEF, 0xBB, 0xBF], file[..3]);
        var dong = Encoding.UTF8.GetString(file[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Học viên,Đúng mới tuần 23/11/2026,Lượt nộp tuần 23/11/2026,Đúng mới tuần 30/11/2026,Lượt nộp tuần 30/11/2026,Tổng đúng mới,Tổng lượt nộp", dong[0]);
        Assert.Equal("'=cmd|' /C calc'!A0,1,3,2,4,3,7", dong[1]);
        Assert.Equal("Chi,,,,,,", dong[2]);
        Assert.Equal("Cả lớp,1,3,2,4,3,7", dong[3]);
    }

    // ---------- Dữ liệu (InMemory) ----------

    private static AppDb TaoDb() => new(new DbContextOptionsBuilder<AppDb>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static async Task<NguoiDung> ThemNguoi(AppDb db, string vaiTro)
    {
        var mau = Quyen.DanhSachVaiTroMacDinh().First(v => v.Ma == vaiTro);
        var vt = await db.VaiTros.FirstOrDefaultAsync(v => v.Ma == vaiTro);
        if (vt is null) db.VaiTros.Add(vt = new VaiTro { Id = Guid.NewGuid(), Ma = mau.Ma, Ten = mau.Ten, Quyen = mau.Quyen });
        var u = new NguoiDung { Id = Guid.NewGuid(), HoTen = vaiTro, SoDienThoai = Guid.NewGuid().ToString()[..10], TrangThai = UserStatus.Active, VaiTros = [vt] };
        db.NguoiDungs.Add(u);
        await db.SaveChangesAsync();
        return u;
    }

    private static async Task<LopHoc> ThemLop(AppDb db, KhoaHoc khoa, string ten, string trangThai, Guid gv, DateTimeOffset? ketThuc = null)
    {
        var lop = new LopHoc { Id = Guid.NewGuid(), KhoaHocId = khoa.Id, Ten = ten, TrangThai = trangThai, GiaoVienId = gv, NgayKetThuc = ketThuc };
        db.LopHocs.Add(lop);
        await db.SaveChangesAsync();
        return lop;
    }

    private static async Task<HocVien> ThemHv(AppDb db, LopHoc lop, string ten, string ttGhiDanh, Guid? userId = null)
    {
        var hv = new HocVien { Id = Guid.NewGuid(), HoTen = ten, TrangThai = HocVienStatus.DangHoc, UserId = userId };
        db.HocViens.Add(hv);
        db.GhiDanhs.Add(new GhiDanh { Id = Guid.NewGuid(), HocVienId = hv.Id, LopHocId = lop.Id, TrangThai = ttGhiDanh, NgayGhiDanh = Vn.Now.AddDays(-60) });
        await db.SaveChangesAsync();
        return hv;
    }

    private static List<JsonElement> Json(List<object> ds) =>
        JsonSerializer.SerializeToElement(ds).EnumerateArray().ToList();

    [Fact]
    public async Task NguoiDay_CaKetThuc_ChiAdmin_TrongMotNam_KemHocVienHoanThanh()
    {
        await using var db = TaoDb();
        var admin = await ThemNguoi(db, Roles.Admin);
        var gv = await ThemNguoi(db, Roles.GiaoVien);
        var khoa = new KhoaHoc { Id = Guid.NewGuid(), Ten = "Python", HocPhi = 1, SoBuoi = 10 };
        db.KhoaHocs.Add(khoa);
        var bayGio = Vn.Now;
        var dangHoc = await ThemLop(db, khoa, "A đang học", LopStatus.DangHoc, gv.Id);
        var vuaXong = await ThemLop(db, khoa, "B vừa xong", LopStatus.HoanThanh, gv.Id, bayGio.AddDays(-30));
        var xongLau = await ThemLop(db, khoa, "C xong lâu", LopStatus.HoanThanh, gv.Id, bayGio.AddDays(-400));
        await ThemHv(db, vuaXong, "Học viên đang học lúc đóng", GhiDanhStatus.DangHoc);
        await ThemHv(db, vuaXong, "Học viên hoàn thành", GhiDanhStatus.HoanThanh);
        await ThemHv(db, vuaXong, "Học viên nghỉ", GhiDanhStatus.Nghi);
        await ThemHv(db, dangHoc, "Học viên hoàn thành lớp đang học", GhiDanhStatus.HoanThanh);

        // Không tham số: như cũ (hoc-online gọi kiểu này).
        Assert.Equal([dangHoc.Id], await TichHopHocCodeEndpoints.LopIdsCuaNguoiDay(db, admin.Id, true, false, bayGio));
        var adminCu = Json(await TichHopHocCodeEndpoints.LopNguoiDay(db, admin.Id, false, bayGio));
        Assert.Equal(["A đang học"], adminCu.Select(l => l.GetProperty("Ten").GetString()));
        Assert.Empty(adminCu[0].GetProperty("hoc_vien").EnumerateArray()); // lớp đang học vẫn chỉ lấy ghi danh đang học

        // Admin + ca_ket_thuc: thêm lớp hoàn thành trong 365 ngày, kèm học viên đang học / hoàn thành (không lấy người nghỉ).
        var adminMoi = Json(await TichHopHocCodeEndpoints.LopNguoiDay(db, admin.Id, true, bayGio));
        Assert.Equal(["A đang học", "B vừa xong"], adminMoi.Select(l => l.GetProperty("Ten").GetString()));
        var b = adminMoi.Single(l => l.GetProperty("Ten").GetString() == "B vừa xong");
        Assert.Equal(LopStatus.HoanThanh, b.GetProperty("TrangThai").GetString());
        Assert.Equal(["Học viên đang học lúc đóng", "Học viên hoàn thành"],
            b.GetProperty("hoc_vien").EnumerateArray().Select(h => h.GetProperty("HoTen").GetString()));
        Assert.DoesNotContain(adminMoi, l => l.GetProperty("Id").GetGuid() == xongLau.Id);

        // Giáo viên gửi ca_ket_thuc: bị bỏ qua.
        var cuaGv = Json(await TichHopHocCodeEndpoints.LopNguoiDay(db, gv.Id, true, bayGio));
        Assert.Equal(["A đang học"], cuaGv.Select(l => l.GetProperty("Ten").GetString()));
    }

    [Fact]
    public async Task CuaLop_HoiHocCodeChoHocVienCoTaiKhoan_CuaHocVien_LoiKhongNem()
    {
        await using var db = TaoDb();
        var gv = await ThemNguoi(db, Roles.GiaoVien);
        var khoa = new KhoaHoc { Id = Guid.NewGuid(), Ten = "Python", HocPhi = 1, SoBuoi = 10 };
        db.KhoaHocs.Add(khoa);
        var lop = await ThemLop(db, khoa, "Lớp A", LopStatus.DangHoc, gv.Id);
        var uAn = Guid.NewGuid();
        var an = await ThemHv(db, lop, "An", GhiDanhStatus.DangHoc, uAn);
        await ThemHv(db, lop, "Bình", GhiDanhStatus.DangHoc);
        await ThemHv(db, lop, "Cường (bảo lưu)", GhiDanhStatus.BaoLuu, Guid.NewGuid());

        var may = new MayGia((_, body) => Ok(TraLoiHocCode(body)));
        var svc = new HocCodeTuanService(db, Client(may));
        var kq = await svc.CuaLop(lop.Id, 3);

        Assert.Null(kq.Loi);
        Assert.Equal(["An", "Bình"], kq.HocVien.Select(h => h.HoTen));
        Assert.Equal([0, 3, 5], kq.HocVien[0].SoNop);
        Assert.Empty(kq.HocVien[1].SoNop);
        using (var doc = JsonDocument.Parse(Assert.Single(may.DaNhan).Body))
        {
            Assert.Equal([uAn], doc.RootElement.GetProperty("userIds").EnumerateArray().Select(e => e.GetGuid()));
            Assert.Equal(3, doc.RootElement.GetProperty("soTuan").GetInt32());
        }

        var con = await svc.CuaHocVien(an.Id, 8);
        Assert.Equal(3, con.Tuan.Count);
        Assert.Equal([0, 1, 2], con.HocSinh!.SoDungMoi);

        // hoc-code lỗi: trả Loi, vẫn có danh sách học viên, không ném.
        var hong = new HocCodeTuanService(db, Client(new MayGia((_, _) => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))));
        var kqLoi = await hong.CuaLop(lop.Id, 8);
        Assert.Contains("chưa bật tích hợp", kqLoi.Loi);
        Assert.Equal(2, kqLoi.HocVien.Count);
        var conLoi = await hong.CuaHocVien(an.Id, 8);
        Assert.NotNull(conLoi.Loi);
        Assert.Empty(conLoi.Tuan);
    }
}
