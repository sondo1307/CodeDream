using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class KhoaHocEndpoints
{
    public static void MapKhoaHoc(this RouteGroupBuilder api)
    {
        var kh = api.MapGroup("/khoa-hoc").RequireLogin();

        kh.MapGet("", async (HttpContext c, KhoaHocService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), p);
            return Api.Page(ds, tong, p);
        }).Can(Modules.LopLich, Actions.View);

        kh.MapPost("", async (HttpContext c, KhoaHocService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoKhoaHocInput>())))
            .Can(Modules.LopLich, Actions.Create);

        kh.MapGet("/{id}", async (HttpContext c, KhoaHocService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        kh.MapPut("/{id}", async (HttpContext c, KhoaHocService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatKhoaHocInput>()));
        }).Can(Modules.LopLich, Actions.Update);

        kh.MapGet("/{id}/khung-chuong-trinh", async (HttpContext c, KhoaHocService svc) =>
            Api.Ok(await svc.LayKhung(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        // Khung chương trình (syllabus): thay thế toàn bộ danh sách module/buổi.
        kh.MapPut("/{id}/khung-chuong-trinh", async (HttpContext c, KhoaHocService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.LuuKhungChuongTrinh(id, (await c.Body<LuuKhungChuongTrinhInput>()).Modules));
        }).Can(Modules.LopLich, Actions.Update);

        kh.MapDelete("/{id}", async (HttpContext c, KhoaHocService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa khóa học");
        }).Can(Modules.LopLich, Actions.Delete);
    }
}
