using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>Hồ sơ cá nhân & ngân hàng: ai cũng tự xem/sửa của mình; admin xem ngân hàng nhân viên để trả lương.</summary>
public static class HoSoEndpoints
{
    public static void MapHoSo(this RouteGroupBuilder api)
    {
        var hs = api.MapGroup("/ho-so").RequireLogin();

        hs.MapGet("", async (HttpContext c, HoSoService svc) => Api.Ok(await svc.Lay(c.UserId())));

        hs.MapPut("", async (HttpContext c, HoSoService svc) =>
            Api.Ok(await svc.CapNhat(c.UserId(), await c.BodyHopLe<CapNhatHoSoInput>())));

        api.MapGet("/giao-vien/{id}/ngan-hang", async (HttpContext c, HoSoService svc) =>
            Api.Ok(await svc.NganHangCua(c.RouteId())))
            .RequireLogin().RequireRole(Roles.Admin);
    }
}
