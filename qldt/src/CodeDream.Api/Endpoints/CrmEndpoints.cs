using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class CrmEndpoints
{
    public static void MapCrm(this RouteGroupBuilder api)
    {
        var crm = api.MapGroup("/crm").RequireLogin();

        crm.MapGet("/leads", async (HttpContext c, CrmService svc) =>
        {
            // QueryParser của Go báo lỗi khi trang/kich_thuoc không phải số.
            foreach (var ten in new[] { "trang", "kich_thuoc" })
            {
                var v = c.Q(ten);
                if (v != "" && !int.TryParse(v, out _)) throw ApiException.BadRequest("Tham số không hợp lệ");
            }
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), c.Q("trang_thai"), c.Q("nguon"), c.Q("sale_id"), p);
            return Api.Page(ds, tong, p);
        }).Can(Modules.Crm, Actions.View);

        crm.MapPost("/leads", async (HttpContext c, CrmService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoLeadInput>())))
            .Can(Modules.Crm, Actions.Create);

        crm.MapGet("/leads/{id}", async (HttpContext c, CrmService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.Crm, Actions.View);

        crm.MapPut("/leads/{id}", async (HttpContext c, CrmService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatLeadInput>()));
        }).Can(Modules.Crm, Actions.Update);

        crm.MapDelete("/leads/{id}", async (HttpContext c, CrmService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa lead");
        }).Can(Modules.Crm, Actions.Update);

        crm.MapPost("/leads/{id}/chot", async (HttpContext c, CrmService svc) =>
        {
            var id = c.RouteId();
            // Handler Go bỏ qua lỗi parse: body rỗng/sai vẫn chốt được.
            ChotLeadInput input;
            try { input = await c.Body<ChotLeadInput>(); }
            catch (ApiException) { input = new ChotLeadInput(); }
            return Api.OkMsg("Đã chốt lead thành học viên", await svc.Chot(id, input));
        }).Can(Modules.Crm, Actions.Update);

        crm.MapGet("/pheu", async (CrmService svc) => Api.Ok(await svc.ThongKePheu()))
            .Can(Modules.Crm, Actions.View);
    }
}
