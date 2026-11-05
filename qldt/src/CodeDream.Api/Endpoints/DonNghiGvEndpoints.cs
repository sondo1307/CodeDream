using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class DonNghiGvEndpoints
{
    /// <summary>Đơn xin nghỉ của giáo viên/trợ giảng; phạm vi xem và quyền duyệt xử lý trong DonNghiGvService.</summary>
    public static void MapDonNghiGv(this RouteGroupBuilder api)
    {
        var g = api.MapGroup("/don-nghi-gv").RequireLogin();

        g.MapGet("", async (HttpContext c, DonNghiGvService svc) =>
            Api.Ok(await svc.DanhSach(c.NguoiDung(), c.Q("trang_thai"))));

        g.MapGet("/lop-cua-toi", async (HttpContext c, DonNghiGvService svc) =>
            Api.Ok(await svc.LopCuaToi(c.NguoiDung()))).RequireRole(Roles.GiaoVien, Roles.TroGiang);

        g.MapGet("/lop/{id}/buoi-sap-toi", async (HttpContext c, DonNghiGvService svc) =>
            Api.Ok(await svc.BuoiSapToi(c.NguoiDung(), c.RouteId()))).RequireRole(Roles.GiaoVien, Roles.TroGiang);

        g.MapPost("", async (HttpContext c, DonNghiGvService svc) =>
                Api.Created(await svc.Tao(c.NguoiDung(), await c.BodyHopLe<TaoDonNghiGvInput>())))
            .RequireRole(Roles.GiaoVien, Roles.TroGiang);

        g.MapPut("/{id}/huy", async (HttpContext c, DonNghiGvService svc) =>
            Api.OkMsg("Đã hủy đơn xin nghỉ", await svc.Huy(c.NguoiDung(), c.RouteId())));

        g.MapGet("/{id}/giao-vien-ranh", async (HttpContext c, DonNghiGvService svc) =>
            Api.Ok(await svc.GiaoVienRanh(c.NguoiDung(), c.RouteId()))).RequireRole(Roles.Admin, Roles.QuanLy);

        g.MapPut("/{id}/duyet", async (HttpContext c, DonNghiGvService svc) =>
        {
            var id = c.RouteId();
            var input = await c.BodyHopLe<DuyetDonNghiGvInput>();
            var don = await svc.Duyet(c.NguoiDung(), id, input);
            return Api.OkMsg(input.DongY == true ? "Đã duyệt đơn xin nghỉ" : "Đã từ chối đơn xin nghỉ", don);
        }).RequireRole(Roles.Admin, Roles.QuanLy);
    }
}
