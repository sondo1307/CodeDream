using System.Net;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.Api.Tests;

/// <summary>
/// Danh sách bài web học code để chọn BTVN (GET /api/tich-hop/qldt/bai bên hoc-code): đọc JSON, gửi khoá, giữ trong bộ nhớ,
/// lỗi thì báo câu tiếng Việt (giao diện vẫn cho gõ mã tay). Cùng một lớp test vì bộ nhớ đệm là biến tĩnh.
/// </summary>
[Collection(KhoaTichHopHocCode.Ten)]
public class HocCodeClientTests : IDisposable
{
    private const string Khoa = "khoa-test-btvn";
    private readonly string? _khoaCu = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");

    // Đúng dạng hoc-code trả (camelCase, record BaiChoQldt / ChuongChoQldt).
    private const string JsonHocCode = """
        {
          "chuong": [
            {"id":"newbie-c2","ten":"Chương 2. Rẽ nhánh","tenDayDu":"Newbie · Chương 2. Rẽ nhánh","nhom":"Newbie","thuTu":2,"soBai":1},
            {"id":"newbie-c1","ten":"Chương 1. Nhập - Xuất","tenDayDu":"Newbie · Chương 1. Nhập - Xuất","nhom":"Newbie","thuTu":1,"soBai":2},
            {"id":"","ten":"lỗi","tenDayDu":"","nhom":"","thuTu":0,"soBai":0}
          ],
          "bai": [
            {"id":"if1","tieuDe":"Số chẵn lẻ","chuong":"newbie-c2","thuTu":1,"soHienThi":1,"maGoc":null},
            {"id":"pnio2","tieuDe":"Hiệu hai số","chuong":"newbie-c1","thuTu":2,"soHienThi":2,"maGoc":"P2"},
            {"id":"pnio1","tieuDe":"Tổng hai số","chuong":"newbie-c1","thuTu":1,"soHienThi":1,"maGoc":null},
            {"id":"pnio1","tieuDe":"Trùng","chuong":"newbie-c1","thuTu":9,"soHienThi":9,"maGoc":null},
            {"id":"lam-quen","tieuDe":"Làm quen","chuong":null,"thuTu":0,"soHienThi":0,"maGoc":null},
            {"id":"","tieuDe":"thiếu id","chuong":null,"thuTu":0,"soHienThi":0,"maGoc":null}
          ]
        }
        """;

    public HocCodeClientTests()
    {
        Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", Khoa);
        HocCodeClient.XoaBoNhoDanhSachBai();
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", _khoaCu);
        HocCodeClient.XoaBoNhoDanhSachBai();
    }

    private sealed class MayGia(Func<HttpRequestMessage, HttpResponseMessage> traLoi) : HttpMessageHandler
    {
        public List<HttpRequestMessage> DaNhan { get; } = [];
        public Func<HttpRequestMessage, HttpResponseMessage> TraLoi { get; set; } = traLoi;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            DaNhan.Add(request);
            return Task.FromResult(TraLoi(request));
        }
    }

    private sealed class NhaMayGia(HttpMessageHandler may) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(may, disposeHandler: false);
    }

    private static HttpResponseMessage Ok(string json) =>
        new(HttpStatusCode.OK) { Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json") };

    private static HocCodeClient Client(MayGia may, string url = "http://hoc-code.test") =>
        new(new NhaMayGia(may), new AppConfig { HocCodeUrl = url }, NullLogger<HocCodeClient>.Instance);

    [Fact]
    public void PhanTich_DocJsonHocCode_BoMucThieuId_BoTrung_XepTheoChuong()
    {
        var ds = HocCodeClient.PhanTichDanhSachBai(JsonHocCode);

        Assert.Equal(["newbie-c1", "newbie-c2"], ds.Chuong.Select(c => c.Id));
        Assert.Equal("Newbie", ds.Chuong[0].Nhom);
        Assert.Equal("Newbie · Chương 1. Nhập - Xuất", ds.Chuong[0].TenDayDu);
        // Bài lẻ lên đầu, rồi theo thứ tự chương, trong chương theo thứ tự bài; mã trùng giữ bản đầu.
        Assert.Equal(["lam-quen", "pnio1", "pnio2", "if1"], ds.Bai.Select(b => b.Id));
        Assert.Equal("Tổng hai số", ds.Bai[1].TieuDe);
        Assert.Equal("P2", ds.Bai[2].MaGoc);
        Assert.Null(ds.Bai[0].Chuong);
    }

    [Fact]
    public void PhanTich_ThieuMang_ThanhRong()
    {
        var ds = HocCodeClient.PhanTichDanhSachBai("{}");
        Assert.Empty(ds.Chuong);
        Assert.Empty(ds.Bai);
    }

    [Fact]
    public async Task LayDanhSachBai_GuiKhoa_GiuTrongBoNho()
    {
        var may = new MayGia(_ => Ok(JsonHocCode));
        var (ds, loi) = await Client(may).LayDanhSachBai();

        Assert.Null(loi);
        Assert.Equal(4, ds!.Bai.Count);
        var req = Assert.Single(may.DaNhan);
        Assert.Equal("http://hoc-code.test/api/tich-hop/qldt/bai", req.RequestUri!.ToString());
        Assert.Equal(HttpMethod.Get, req.Method);
        Assert.Equal(Khoa, req.Headers.GetValues("X-Tich-Hop-Key").Single());

        // Lần mở bảng đánh giá sau (client mới vì scoped): lấy từ bộ nhớ, không gọi lại web học code.
        var (lai, _) = await Client(may).LayDanhSachBai();
        Assert.Same(ds, lai);
        Assert.Single(may.DaNhan);

        // Đổi địa chỉ web học code (thương hiệu khác) thì không dùng nhầm danh sách cũ.
        await Client(may, "http://deepcode.test").LayDanhSachBai();
        Assert.Equal(2, may.DaNhan.Count);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "từ chối khoá")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "chưa bật tích hợp")]
    [InlineData(HttpStatusCode.NotFound, "chưa có API danh sách bài")]
    [InlineData(HttpStatusCode.InternalServerError, "lỗi 500")]
    public async Task LayDanhSachBai_WebHocCodeTraLoi_BaoCauTiengViet(HttpStatusCode ma, string chua)
    {
        var (ds, loi) = await Client(new MayGia(_ => new HttpResponseMessage(ma))).LayDanhSachBai();
        Assert.Null(ds);
        Assert.Contains(chua, loi);
    }

    [Fact]
    public async Task LayDanhSachBai_MatKetNoi_HoacJsonLa_BaoLoi_KhongNem()
    {
        var (ds, loi) = await Client(new MayGia(_ => throw new HttpRequestException("refused"))).LayDanhSachBai();
        Assert.Null(ds);
        Assert.Contains("Không kết nối được web học code", loi);

        (ds, loi) = await Client(new MayGia(_ => Ok("<html>"))).LayDanhSachBai();
        Assert.Null(ds);
        Assert.NotNull(loi);
    }

    [Fact]
    public async Task LayDanhSachBai_ChuaCauHinhKhoa_BaoLoi_KhongGoi()
    {
        Environment.SetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY", null);
        var may = new MayGia(_ => Ok(JsonHocCode));
        var (ds, loi) = await Client(may).LayDanhSachBai();
        Assert.Null(ds);
        Assert.Contains("TICH_HOP_HOC_CODE_KEY", loi);
        Assert.Empty(may.DaNhan);
    }

    [Fact]
    public void ChuongCuaKhoa_MoRongTenNhom_NullLaKhongGioiHan()
    {
        var chuong = HocCodeClient.PhanTichDanhSachBai(JsonHocCode).Chuong
            .Append(new ChuongHocCode { Id = "tp-a1", Nhom = "Toán và Python", ThuTu = 5 }).ToList();

        Assert.Null(DanhGiaBuoiService.ChuongCuaKhoa(null, chuong));
        Assert.Empty(DanhGiaBuoiService.ChuongCuaKhoa([], chuong)!);
        Assert.Equal(["newbie-c1", "newbie-c2"], DanhGiaBuoiService.ChuongCuaKhoa(["Newbie"], chuong));
        Assert.Equal(["tp-a1"], DanhGiaBuoiService.ChuongCuaKhoa(["tp-a1", "chuong-da-xoa"], chuong));
    }
}
