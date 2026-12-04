using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class CongViecEndpoints
{
    /// <summary>Bảng công việc (kanban). Sửa cột/thẻ: Admin, Quản lý; kéo thẻ: thêm người được giao (kiểm trong service).</summary>
    public static void MapCongViec(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/cong-viec").RequireLogin();
        string[] ql = [Roles.Admin, Roles.QuanLy];

        g.MapGet("", async (HttpContext c, CongViecService svc) => Api.Ok(await svc.Bang(c.NguoiDung())));

        g.MapGet("/nhan-su", async (HttpContext c, DonTuService svc) => Api.Ok(await svc.NhanSu(c.NguoiDung())));

        g.MapPost("/cot", async (HttpContext c, CongViecService svc) =>
            Api.Created(await svc.ThemCot(c.NguoiDung(), await c.Body<LuuCotCongViecInput>()))).RequireRole(ql);

        g.MapPut("/cot/{id}", async (HttpContext c, CongViecService svc) =>
            Api.Ok(await svc.SuaCot(c.NguoiDung(), c.RouteId(), await c.Body<LuuCotCongViecInput>()))).RequireRole(ql);

        g.MapDelete("/cot/{id}", async (HttpContext c, CongViecService svc) =>
        {
            await svc.XoaCot(c.NguoiDung(), c.RouteId());
            return Api.OkMsg("Đã xoá cột");
        }).RequireRole(ql);

        g.MapPut("/cot/{id}/di-chuyen", async (HttpContext c, CongViecService svc) =>
            Api.Ok(await svc.DiChuyenCot(c.NguoiDung(), c.RouteId(), (await c.Body<DiChuyenCotInput>()).ViTri))).RequireRole(ql);

        g.MapPost("/the", async (HttpContext c, CongViecService svc) =>
            Api.Created(await svc.ThemThe(c.NguoiDung(), await c.Body<LuuTheCongViecInput>()))).RequireRole(ql);

        g.MapPut("/the/{id}", async (HttpContext c, CongViecService svc) =>
            Api.Ok(await svc.SuaThe(c.NguoiDung(), c.RouteId(), await c.Body<LuuTheCongViecInput>()))).RequireRole(ql);

        g.MapDelete("/the/{id}", async (HttpContext c, CongViecService svc) =>
        {
            await svc.XoaThe(c.NguoiDung(), c.RouteId());
            return Api.OkMsg("Đã xoá thẻ công việc");
        }).RequireRole(ql);

        g.MapPut("/the/{id}/di-chuyen", async (HttpContext c, CongViecService svc) =>
            Api.Ok(await svc.DiChuyenThe(c.NguoiDung(), c.RouteId(), await c.Body<DiChuyenTheInput>())));
    }
}
