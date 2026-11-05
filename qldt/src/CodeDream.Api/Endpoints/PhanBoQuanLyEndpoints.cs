using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class PhanBoQuanLyEndpoints
{
    /// <summary>Phân bổ lớp cho quản lý: Admin và Quản lý xem, chuyển lớp, chia đều; chỉ Admin đặt số lớp tối đa.</summary>
    public static void MapPhanBoQuanLy(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/phan-bo-quan-ly").RequireLogin().RequireRole(Roles.Admin, Roles.QuanLy);

        g.MapGet("", async (PhanBoQuanLyService svc) => Api.Ok(await svc.Lay()));

        g.MapPut("/so-lop-toi-da", async (HttpContext c, PhanBoQuanLyService svc) =>
        {
            if (!c.NguoiDung().CoVaiTro(Roles.Admin)) throw ApiException.Forbidden("Chỉ Admin được đổi số lớp tối đa");
            await svc.DatSoLopToiDa((await c.Body<DatSoLopToiDaInput>()).SoLop);
            return Api.OkMsg("Đã lưu số lớp tối đa mỗi quản lý", await svc.Lay());
        });

        g.MapGet("/goi-y-chia-deu", async (PhanBoQuanLyService svc) => Api.Ok(await svc.GoiYChiaDeu()));

        g.MapPost("/chia-deu", async (HttpContext c, PhanBoQuanLyService svc) =>
        {
            var n = await svc.ApDungChiaDeu(c.NguoiDung(), (await c.Body<ApDungChiaDeuInput>()).Chuyen);
            return Api.OkMsg($"Đã chuyển {n} lớp", await svc.Lay());
        });

        g.MapPut("/lop/{id}", async (HttpContext c, PhanBoQuanLyService svc) =>
        {
            var id = c.RouteId();
            var s = (await c.Body<GanQuanLyInput>()).QuanLyId;
            Guid? ql = string.IsNullOrEmpty(s) ? null
                : Guid.TryParse(s, out var q) ? q : throw ApiException.BadRequest("Quản lý không hợp lệ");
            await svc.GanQuanLy(c.NguoiDung(), id, ql);
            return Api.OkMsg("Đã đổi quản lý lớp", await svc.Lay());
        });
    }
}
