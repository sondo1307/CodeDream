using System.Net;
using System.Text;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Configuration;

namespace CodeDream.HocOnline.Tests;

public class QldtClientTests
{
    sealed class MayGia(Func<HttpRequestMessage, (HttpStatusCode, string)> traLoi) : HttpMessageHandler
    {
        public List<HttpRequestMessage> DaGoi { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            DaGoi.Add(request);
            var (ma, than) = traLoi(request);
            return Task.FromResult(new HttpResponseMessage(ma) { Content = new StringContent(than, Encoding.UTF8, "application/json") });
        }
    }

    static readonly Guid UserHs = Guid.Parse("11111111-1111-1111-1111-111111111111");
    static readonly Guid UserGv = Guid.Parse("22222222-2222-2222-2222-222222222222");

    // Giống JSON của qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs và AuthEndpoints (/auth/login).
    const string DangNhapJson = """
        {"success":true,"data":{"token":"eyJ...","user":{"id":"22222222-2222-2222-2222-222222222222","ho_ten":"Nguyễn Văn Giáo",
         "tai_khoan":"gv1","vai_tros":[{"ma":"giao_vien","ten":"Giáo viên"},{"ma":"sale","ten":"Sale"}]}}}
        """;
    const string HocSinhJson = """
        {"success":true,"data":{"hoc_vien":{"id":"33333333-3333-3333-3333-333333333333","ho_ten":"Trần Bé An","truong":"THCS A"},
         "lop":[{"id":"aaaaaaaa-0000-0000-0000-000000000001","ten":"Python tối T3","ma_lop":"PY-01","trang_thai":"dang_hoc",
                 "khoa_hoc":"Python cơ bản","giao_vien":{"id":"22222222-2222-2222-2222-222222222222","ho_ten":"Nguyễn Văn Giáo"},
                 "tro_giang":null,"quan_ly":null,"hinh_thuc":"online"},
                {"id":"aaaaaaaa-0000-0000-0000-000000000002","ten":"Scratch T7","ma_lop":null,"trang_thai":"sap_mo",
                 "khoa_hoc":null,"giao_vien":null,"tro_giang":null,"quan_ly":null,"hinh_thuc":"offline"}],
         "muc_hoc_code":["python-1"]}}
        """;
    const string NguoiDayJson = """
        {"success":true,"data":[{"id":"aaaaaaaa-0000-0000-0000-000000000001","ten":"Python tối T3","ma_lop":"PY-01",
          "trang_thai":"dang_hoc","khoa_hoc":"Python cơ bản","giao_vien":{"id":"22222222-2222-2222-2222-222222222222","ho_ten":"Nguyễn Văn Giáo"},
          "tro_giang":{"id":"44444444-4444-4444-4444-444444444444","ho_ten":"Lê Trợ"},"quan_ly":null,
          "hoc_vien":[{"id":"33333333-3333-3333-3333-333333333333","ho_ten":"Trần Bé An","user_id":"11111111-1111-1111-1111-111111111111",
                       "ngay_sinh":"2014-05-01","truong":"THCS A","tai_khoan_hoc_code":"an.tran","mat_khau_hoc_code":"bimat123"},
                      {"id":"55555555-5555-5555-5555-555555555555","ho_ten":"Phạm Bình","user_id":null,"ngay_sinh":null,
                       "truong":null,"tai_khoan_hoc_code":null,"mat_khau_hoc_code":null}]}]}
        """;

    static (QldtClient, MayGia, GioCoDinh) Tao(Func<HttpRequestMessage, (HttpStatusCode, string)> traLoi, string khoa = "khoa-gia")
    {
        var may = new MayGia(traLoi);
        var gio = new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56));
        var cauHinh = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Qldt:DiaChiApi"] = "http://qldt.gia/api/v1/",
            ["Qldt:KhoaTichHop"] = khoa,
        }).Build();
        return (new QldtClient(new HttpClient(may), cauHinh, gio), may, gio);
    }

    [Fact]
    public async Task Dang_nhap_doc_id_ho_ten_va_vai_tro_khong_gui_khoa_tich_hop()
    {
        var (c, may, _) = Tao(_ => (HttpStatusCode.OK, DangNhapJson));
        var dn = await c.DangNhapAsync("gv1", "matkhau1");
        Assert.Equal(UserGv, dn.UserId);
        Assert.Equal("Nguyễn Văn Giáo", dn.HoTen);
        Assert.Equal(["giao_vien", "sale"], dn.VaiTro);
        Assert.Equal("http://qldt.gia/api/v1/auth/login", may.DaGoi[0].RequestUri!.ToString());
        Assert.False(may.DaGoi[0].Headers.Contains("X-Tich-Hop-Key"));
    }

    [Fact]
    public async Task Sai_mat_khau_nem_401_voi_loi_cua_qldt()
    {
        var (c, _, _) = Tao(_ => (HttpStatusCode.Unauthorized, """{"success":false,"message":"Sai tài khoản hoặc mật khẩu"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.DangNhapAsync("x", "y"));
        Assert.Equal(401, e.Status);
        Assert.Equal("Sai tài khoản hoặc mật khẩu", e.Message);
    }

    [Fact]
    public async Task Hoc_sinh_doc_hoc_vien_lop_va_hinh_thuc_co_khoa_tich_hop_va_giu_2_phut()
    {
        var (c, may, gio) = Tao(_ => (HttpStatusCode.OK, HocSinhJson));
        var hs = await c.HocSinhAsync(UserHs);
        Assert.Equal(Guid.Parse("33333333-3333-3333-3333-333333333333"), hs.HocVienId);
        Assert.Equal("Trần Bé An", hs.HoTen);
        Assert.Equal("THCS A", hs.Truong);
        Assert.Equal(2, hs.Lop.Count);
        Assert.True(hs.Lop[0].LaOnline);
        Assert.Equal("PY-01", hs.Lop[0].MaLop);
        Assert.Equal("Nguyễn Văn Giáo", hs.Lop[0].GiaoVien!.HoTen);
        Assert.False(hs.Lop[1].LaOnline);
        Assert.Equal("khoa-gia", may.DaGoi[0].Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.EndsWith($"/tich-hop/hoc-code/hoc-sinh/{UserHs}", may.DaGoi[0].RequestUri!.ToString());

        await c.HocSinhAsync(UserHs);
        Assert.Single(may.DaGoi);
        gio.Luc = gio.Luc.AddMinutes(3);
        await c.HocSinhAsync(UserHs);
        Assert.Equal(2, may.DaGoi.Count);
        await c.HocSinhAsync(UserHs, boQuaBoNho: true);
        Assert.Equal(3, may.DaGoi.Count);
    }

    [Fact]
    public async Task Lop_nguoi_day_doc_hoc_vien_va_thieu_hinh_thuc_thi_coi_la_online()
    {
        var (c, may, _) = Tao(_ => (HttpStatusCode.OK, NguoiDayJson));
        var lop = Assert.Single(await c.LopCuaNguoiDayAsync(UserGv));
        Assert.Null(lop.HinhThuc);
        Assert.True(lop.LaOnline);
        Assert.Equal(["Nguyễn Văn Giáo", "Lê Trợ"], lop.NguoiDay.Select(n => n.HoTen));
        Assert.Equal(2, lop.HocVien!.Count);
        Assert.Equal(UserHs, lop.HocVien[0].UserId);
        Assert.Null(lop.HocVien[1].UserId);
        Assert.EndsWith($"/tich-hop/hoc-code/nguoi-day/{UserGv}/lop", may.DaGoi[0].RequestUri!.ToString());
        // Mật khẩu học code không được giữ lại (record không có trường này).
        Assert.DoesNotContain("bimat123", System.Text.Json.JsonSerializer.Serialize(lop));
    }

    [Fact]
    public async Task Hoc_sinh_chua_gan_hoc_vien_nem_404()
    {
        var (c, _, _) = Tao(_ => (HttpStatusCode.NotFound, """{"success":false,"message":"Tài khoản này chưa gắn với học viên nào"}"""));
        Assert.Equal(404, (await Assert.ThrowsAsync<QldtException>(() => c.HocSinhAsync(UserHs))).Status);
    }

    [Fact]
    public async Task Sai_khoa_tich_hop_hoac_qldt_loi_thi_503()
    {
        var (c, _, _) = Tao(_ => (HttpStatusCode.Unauthorized, """{"success":false,"message":"Sai khoá tích hợp"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.LopCuaNguoiDayAsync(UserGv));
        Assert.Equal(503, e.Status);
        Assert.Equal("Sai khoá tích hợp", e.Message);

        var (c2, _, _) = Tao(_ => (HttpStatusCode.InternalServerError, "<html>"));
        Assert.Equal(503, (await Assert.ThrowsAsync<QldtException>(() => c2.LopCuaNguoiDayAsync(UserGv))).Status);
    }

    [Fact]
    public async Task Chua_co_khoa_tich_hop_thi_khong_goi_qldt()
    {
        var (c, may, _) = Tao(_ => (HttpStatusCode.OK, HocSinhJson), khoa: "");
        var e = await Assert.ThrowsAsync<QldtException>(() => c.HocSinhAsync(UserHs));
        Assert.Equal(503, e.Status);
        Assert.Contains("bi-mat.json", e.Message);
        Assert.Empty(may.DaGoi);
    }

    [Fact]
    public async Task Khong_ket_noi_duoc_qldt_thi_503()
    {
        var (c, _, _) = Tao(_ => throw new HttpRequestException("tu choi"));
        Assert.Equal(503, (await Assert.ThrowsAsync<QldtException>(() => c.DangNhapAsync("a", "b"))).Status);
    }
}
