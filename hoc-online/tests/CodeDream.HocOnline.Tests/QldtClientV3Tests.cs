using System.Net;
using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Configuration;

namespace CodeDream.HocOnline.Tests;

public class QldtClientV3Tests
{
    sealed class MayGia(Func<HttpRequestMessage, string?, (HttpStatusCode, string)> traLoi) : HttpMessageHandler
    {
        public List<(HttpRequestMessage Yc, string? Than)> DaGoi { get; } = [];
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var than = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            DaGoi.Add((request, than));
            var (ma, tra) = traLoi(request, than);
            return new HttpResponseMessage(ma) { Content = new StringContent(tra, Encoding.UTF8, "application/json") };
        }
    }

    static (QldtClient, MayGia) Tao(Func<HttpRequestMessage, string?, (HttpStatusCode, string)> traLoi)
    {
        var may = new MayGia(traLoi);
        var cauHinh = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Qldt:DiaChiApi"] = "http://qldt.gia/api/v1/",
            ["Qldt:KhoaTichHop"] = "khoa-gia",
        }).Build();
        return (new QldtClient(new HttpClient(may), cauHinh, new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56))), may);
    }

    const string BuoiJson = """
        {"id":"50000000-0000-0000-0000-000000000001","ngay_gio":"2026-11-22T19:30:00+07:00","thoi_luong":120,
         "ket_thuc":"2026-11-22T21:30:00+07:00","trang_thai":"theo_ke_hoach","tinh_trang":"hoc_theo_lich","dien_ra":true,
         "link_hoc":"https://hoc.gia/lop/1","giao_vien_thay":{"id":"10000000-0000-0000-0000-000000000004","ho_ten":"Đỗ Văn Thay"},
         "nguoi_day":[{"id":"10000000-0000-0000-0000-000000000004","ho_ten":"Đỗ Văn Thay"}]}
        """;

    [Fact]
    public async Task Doc_lich_a1_va_gui_khoang_thoi_gian()
    {
        var (c, may) = Tao((_, _) => (HttpStatusCode.OK, $$$"""
            {"success":true,"data":{"lop_id":"40000000-0000-0000-0000-000000000001","bay_gio":"2026-11-22T19:00:00+07:00",
             "buoi":[{{{BuoiJson}}},
                     {"id":"50000000-0000-0000-0000-000000000002","ngay_gio":"2026-11-23T19:30:00+07:00","thoi_luong":90,
                      "ket_thuc":"2026-11-23T21:00:00+07:00","trang_thai":"huy","tinh_trang":"nghi","dien_ra":false,
                      "link_hoc":null,"giao_vien_thay":null,"nguoi_day":[]}]}}
            """));
        var lop = Guid.Parse("40000000-0000-0000-0000-000000000001");
        var tu = new DateTimeOffset(2026, 11, 21, 12, 0, 0, TimeSpan.Zero);
        var ds = await c.LichCuaLopAsync(lop, tu, tu.AddDays(15));
        var url = may.DaGoi[0].Yc.RequestUri!.ToString();
        Assert.StartsWith($"http://qldt.gia/api/v1/tich-hop/hoc-code/lop/{lop}/buoi?tu=2026-11-21T12%3A00%3A00Z&den=2026-12-06T12%3A00%3A00Z", url);
        Assert.Equal("khoa-gia", may.DaGoi[0].Yc.Headers.GetValues("X-Tich-Hop-Key").Single());
        Assert.Equal(2, ds.Count);
        var b = ds[0];
        Assert.Equal(new DateTimeOffset(2026, 11, 22, 19, 30, 0, TimeSpan.FromHours(7)), b.NgayGio);
        Assert.Equal(120, b.ThoiLuong);
        Assert.True(b.CoHoc);
        Assert.Equal("Đỗ Văn Thay", b.GiaoVienThay!.HoTen);
        Assert.Equal("Đỗ Văn Thay", Assert.Single(b.NguoiDay!).HoTen);
        Assert.False(ds[1].CoHoc);
    }

    [Fact]
    public async Task Doc_diem_danh_a2()
    {
        var (c, _) = Tao((_, _) => (HttpStatusCode.OK, $$$"""
            {"success":true,"data":{"buoi":{{{BuoiJson.TrimEnd().TrimEnd('}')}}},"lop_id":"40000000-0000-0000-0000-000000000001"},
             "hoc_vien":[{"id":"30000000-0000-0000-0000-000000000001","ho_ten":"Trần Bé An"}],
             "diem_danh":[{"hoc_vien_id":"30000000-0000-0000-0000-000000000001","trang_thai":"tre",
                           "gio_vao":"2026-11-22T19:37:12+07:00","ghi_chu":"Muộn 7 phút (lớp online)","tu_lop_online":true,
                           "updated_at":"2026-11-22T19:37:13+07:00"}],
             "don_bao_nghi":[{"hoc_vien_id":"30000000-0000-0000-0000-000000000002","trang_thai":"da_duyet"}]}}
            """));
        var a2 = await c.DiemDanhBuoiAsync(Guid.Parse("50000000-0000-0000-0000-000000000001"));
        Assert.Equal(Guid.Parse("40000000-0000-0000-0000-000000000001"), a2.Buoi.LopId);
        Assert.Equal("Trần Bé An", Assert.Single(a2.HocVien).HoTen);
        var d = Assert.Single(a2.DiemDanh);
        Assert.Equal(("tre", true, "Muộn 7 phút (lớp online)"), (d.TrangThai, d.TuLopOnline, d.GhiChu));
        Assert.Equal(new DateTimeOffset(2026, 11, 22, 12, 37, 12, TimeSpan.Zero), d.GioVao);
        Assert.Equal("da_duyet", Assert.Single(a2.DonBaoNghi).TrangThai);
    }

    [Fact]
    public async Task Ghi_diem_danh_online_a3_gui_snake_case_va_doc_ket_qua()
    {
        var (c, may) = Tao((_, _) => (HttpStatusCode.OK, """
            {"success":true,"data":{"buoi_id":"50000000-0000-0000-0000-000000000001",
             "ket_qua":[{"hoc_vien_id":"30000000-0000-0000-0000-000000000001","yeu_cau":"tre","ket_qua":"da_ghi","ly_do":null},
                        {"hoc_vien_id":"30000000-0000-0000-0000-000000000003","yeu_cau":"co_phep","ket_qua":"giu_nguyen","ly_do":"nguoi_da_ghi"},
                        {"hoc_vien_id":"30000000-0000-0000-0000-000000000002","yeu_cau":"vang","ket_qua":"da_ghi","ly_do":null}],
             "diem_danh":[]}}
            """));
        var buoi = Guid.Parse("50000000-0000-0000-0000-000000000001");
        var gioVao = new DateTimeOffset(2026, 11, 22, 19, 37, 12, TimeSpan.FromHours(7));
        var kq = await c.GhiDiemDanhOnlineAsync(buoi, new YeuCauDiemDanhOnline(
            [new MucDiemDanhOnline(Guid.Parse("30000000-0000-0000-0000-000000000001"), "tre", gioVao),
             new MucDiemDanhOnline(Guid.Parse("30000000-0000-0000-0000-000000000003"), "co_phep", null)], true));
        var (yc, than) = may.DaGoi[0];
        Assert.Equal(HttpMethod.Post, yc.Method);
        Assert.EndsWith($"/tich-hop/hoc-code/buoi/{buoi}/diem-danh-online", yc.RequestUri!.AbsolutePath);
        var j = JsonDocument.Parse(than!).RootElement;
        Assert.True(j.GetProperty("ket_thuc").GetBoolean());
        var i0 = j.GetProperty("items")[0];
        Assert.Equal("30000000-0000-0000-0000-000000000001", i0.GetProperty("hoc_vien_id").GetString());
        Assert.Equal("tre", i0.GetProperty("trang_thai").GetString());
        Assert.Equal("2026-11-22T19:37:12+07:00", i0.GetProperty("gio_vao").GetString());
        Assert.Equal(JsonValueKind.Null, j.GetProperty("items")[1].GetProperty("gio_vao").ValueKind);
        Assert.Equal(3, kq.KetQua.Count);
        Assert.Equal(("giu_nguyen", "nguoi_da_ghi"), (kq.KetQua[1].KetQua, kq.KetQua[1].LyDo));
        Assert.Equal("vang", kq.KetQua[2].YeuCau);
        Assert.Empty(kq.DiemDanh);
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict, 409)]
    [InlineData(HttpStatusCode.BadRequest, 400)]
    [InlineData(HttpStatusCode.NotFound, 404)]
    [InlineData(HttpStatusCode.ServiceUnavailable, 503)]
    [InlineData(HttpStatusCode.InternalServerError, 503)]
    public async Task Loi_a3_giu_ma_va_loi_qldt(HttpStatusCode ma, int mong)
    {
        var (c, _) = Tao((_, _) => (ma, """{"success":false,"message":"Buổi học đã hủy, không điểm danh được"}"""));
        var e = await Assert.ThrowsAsync<QldtException>(() => c.GhiDiemDanhOnlineAsync(Guid.NewGuid(), new([], false)));
        Assert.Equal(mong, e.Status);
        Assert.Equal("Buổi học đã hủy, không điểm danh được", e.Message);
    }

    [Fact]
    public void Lop_nguoi_day_doc_day_thay_thieu_la_false()
    {
        var ds = QldtClient.DocDanhSachLop(JsonDocument.Parse("""
            [{"id":"40000000-0000-0000-0000-000000000001","ten":"A","day_thay":true},
             {"id":"40000000-0000-0000-0000-000000000002","ten":"B"}]
            """).RootElement);
        Assert.Equal([true, false], ds.Select(l => l.DayThay));
    }
}
