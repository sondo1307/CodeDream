using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class CoSoGiamSatEndpoints
{
    public static void MapCoSo(this RouteGroupBuilder api)
    {
        var cs = api.MapGroup("/co-so").RequireLogin();

        cs.MapGet("", async (CoSoService svc) => Api.Ok(await svc.DanhSach())).RequireNhanVien();

        cs.MapPost("", async (HttpContext c, CoSoService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoCoSoInput>())))
            .RequireRole(Roles.Admin);

        cs.MapPut("/{id}", async (HttpContext c, CoSoService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.BodyHopLe<CapNhatCoSoInput>()));
        }).RequireRole(Roles.Admin);

        cs.MapDelete("/{id}", async (HttpContext c, CoSoService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa cơ sở");
        }).RequireRole(Roles.Admin);
    }

    public static void MapGiamSat(this RouteGroupBuilder api)
    {
        var gs = api.MapGroup("/giam-sat").RequireLogin().RequireRole(Roles.Admin, Roles.QuanLy);

        gs.MapGet("", async (HttpContext c, GiamSatService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            return Api.Ok(await svc.DanhSach(c.NguoiDung(), c.Q("nguoi_dung_id"), tu, den));
        });

        gs.MapPost("", async (HttpContext c, GiamSatService svc) =>
            Api.Created(await svc.Tao(c.NguoiDung(), await c.BodyHopLe<TaoLoiGiamSatInput>())));

        gs.MapPut("/{id}", async (HttpContext c, GiamSatService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(c.NguoiDung(), id, await c.Body<CapNhatLoiGiamSatInput>()));
        });

        gs.MapDelete("/{id}", async (HttpContext c, GiamSatService svc) =>
        {
            await svc.Xoa(c.NguoiDung(), c.RouteId());
            return Api.OkMsg("Đã xóa lỗi giám sát");
        });
    }
}
