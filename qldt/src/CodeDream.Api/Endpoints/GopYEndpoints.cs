using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>Góp ý & đề xuất: nhân viên gửi, xem của mình; admin xem hộp thư và trả lời.</summary>
public static class GopYEndpoints
{
    public static void MapGopY(this RouteGroupBuilder api)
    {
        // Mọi nhân sự (kể cả trợ giảng) được góp ý; chỉ chặn tài khoản phụ huynh/học sinh.
        var g = api.MapGroup("/gop-y").RequireLogin().AddEndpointFilter(async (ctx, next) =>
        {
            var u = ctx.HttpContext.NguoiDung();
            if (u.VaiTros?.Any(v => v.Ma is not (Roles.PhuHuynh or Roles.HocSinh)) != true)
                throw ApiException.Forbidden("Chỉ nhân viên mới được gửi góp ý");
            return await next(ctx);
        });

        g.MapPost("", async (HttpContext c, GopYService svc) => Api.Created(await svc.Gui(c.NguoiDung(), await c.Body<GuiGopYInput>())));
        g.MapGet("/cua-toi", async (HttpContext c, GopYService svc) => Api.Ok(await svc.CuaToi(c.UserId())));

        var ad = g.MapGroup("").RequireRole(Roles.Admin);
        ad.MapGet("", async (HttpContext c, GopYService svc) => Api.Ok(await svc.TatCa(c.Q("trang_thai"))));
        ad.MapGet("/dem-moi", async (GopYService svc) => Api.Ok(await svc.DemMoi()));
        ad.MapPut("/{id}", async (HttpContext c, GopYService svc) =>
            Api.Ok(await svc.XuLy(c.NguoiDung(), c.RouteId(), await c.Body<XuLyGopYInput>())));
    }
}
