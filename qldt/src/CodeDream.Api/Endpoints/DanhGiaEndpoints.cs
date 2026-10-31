using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class DanhGiaEndpoints
{
    public static void MapDanhGia(this RouteGroupBuilder api)
    {
        var dg = api.MapGroup("/danh-gia").RequireLogin();

        dg.MapGet("", async (HttpContext c, DanhGiaService svc) =>
            Api.Ok(await svc.DanhSach(c.Q("hoc_vien_id"), c.Q("lop_hoc_id"), c.Q("loai"))))
            .Can(Modules.LoTrinh, Actions.View);

        dg.MapPost("", async (HttpContext c, DanhGiaService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoDanhGiaInput>(), c.UserId())))
            .Can(Modules.LoTrinh, Actions.Create);

        dg.MapPut("/{id}", async (HttpContext c, DanhGiaService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatDanhGiaInput>()));
        }).Can(Modules.LoTrinh, Actions.Update);

        dg.MapDelete("/{id}", async (HttpContext c, DanhGiaService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa");
        }).Can(Modules.LoTrinh, Actions.Update);

        dg.MapPost("/bao-cao-tien-do", async (HttpContext c, DanhGiaService svc) =>
        {
            var n = await svc.GuiBaoCaoTienDo(await c.BodyHopLe<BaoCaoTienDoInput>());
            return Api.OkMsg("Đã gửi báo cáo tiến độ", new KetQuaGuiBaoCao { SoNguoiNhan = n });
        }).Can(Modules.LoTrinh, Actions.Update);
    }
}
