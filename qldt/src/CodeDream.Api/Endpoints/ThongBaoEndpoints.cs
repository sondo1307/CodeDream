using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class ThongBaoEndpoints
{
    public static void MapThongBao(this RouteGroupBuilder api)
    {
        var tb = api.MapGroup("/thong-bao").RequireLogin();

        tb.MapGet("", async (HttpContext c, ThongBaoService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSachCuaToi(c.UserId(), p);
            return Api.Page(ds, tong, p);
        });

        tb.MapGet("/chua-doc", async (HttpContext c, ThongBaoService svc) =>
            Api.Ok(new SoChuaDoc { ChuaDoc = await svc.DemChuaDoc(c.UserId()) }));

        tb.MapPut("/doc-tat-ca", async (HttpContext c, ThongBaoService svc) =>
        {
            await svc.DanhDauTatCaDaDoc(c.UserId());
            return Api.OkMsg("Đã đánh dấu tất cả đã đọc");
        });

        tb.MapPut("/{id}/da-doc", async (HttpContext c, ThongBaoService svc) =>
        {
            await svc.DanhDauDaDoc(c.UserId(), c.RouteId());
            return Api.OkMsg("Đã đánh dấu đã đọc");
        });

        api.MapPost("/thiet-bi", async (HttpContext c, ThongBaoService svc) =>
        {
            DangKyThietBiInput? body = null;
            try { body = await c.Body<DangKyThietBiInput>(); }
            catch (ApiException) { }
            if (string.IsNullOrEmpty(body?.FcmToken)) throw ApiException.BadRequest("Thiếu fcm_token");
            await svc.DangKyThietBi(c.UserId(), body.FcmToken, body.NenTang ?? "");
            return Api.OkMsg("Đã đăng ký thiết bị");
        }).RequireLogin();
    }
}
