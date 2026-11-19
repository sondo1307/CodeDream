using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class BacGiaoVienEndpoints
{
    /// <summary>Cài đặt bậc &amp; đơn giá lương — chỉ Admin.</summary>
    public static void MapBacGiaoVien(this RouteGroupBuilder api)
    {
        var bg = api.MapGroup("/bac-giao-vien").RequireLogin().RequireRole(Roles.Admin);

        bg.MapGet("", async (BacGiaoVienService svc) => Api.Ok(await svc.DanhSach()));

        bg.MapPost("", async (HttpContext c, BacGiaoVienService svc) =>
            Api.Created(await svc.Tao(await c.Body<LuuBacGiaoVienInput>())));

        bg.MapPut("/{id}", async (HttpContext c, BacGiaoVienService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<LuuBacGiaoVienInput>()));
        });

        bg.MapDelete("/{id}", async (HttpContext c, BacGiaoVienService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa bậc");
        });
    }
}
