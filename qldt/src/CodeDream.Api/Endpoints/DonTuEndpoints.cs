using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class DonTuEndpoints
{
    /// <summary>Đơn từ chung của nhân sự (Hành chính, vận hành); phạm vi và quyền duyệt kiểm trong DonTuService.</summary>
    public static void MapDonTu(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/don-tu").RequireLogin();

        g.MapGet("", async (HttpContext c, DonTuService svc) =>
            Api.Ok(await svc.DanhSach(c.NguoiDung(), c.Q("loai"), c.Q("trang_thai"), c.Q("cua_toi") is "1" or "true")));

        g.MapGet("/nhan-su", async (HttpContext c, DonTuService svc) => Api.Ok(await svc.NhanSu(c.NguoiDung())));

        g.MapPost("", async (HttpContext c, DonTuService svc) =>
            Api.Created(await svc.Tao(c.NguoiDung(), await c.Body<TaoDonTuInput>())));

        g.MapPut("/{id}/huy", async (HttpContext c, DonTuService svc) =>
            Api.OkMsg("Đã hủy đơn", await svc.Huy(c.NguoiDung(), c.RouteId())));

        g.MapPut("/{id}/duyet", async (HttpContext c, DonTuService svc) =>
        {
            var input = await c.Body<DuyetDonTuInput>();
            var don = await svc.Duyet(c.NguoiDung(), c.RouteId(), input);
            return Api.OkMsg(input.DongY == true ? "Đã duyệt đơn" : "Đã từ chối đơn", don);
        }).RequireRole(Roles.Admin, Roles.QuanLy);
    }
}
