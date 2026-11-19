using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class TaiChinhEndpoints
{
    public static void MapTaiChinh(this RouteGroupBuilder api)
    {
        var tc = api.MapGroup("").RequireLogin();

        tc.MapPost("/thanh-toan", async (HttpContext c, TaiChinhService svc) =>
            Api.Created(await svc.GhiNhanThanhToan(await c.BodyHopLe<GhiNhanThanhToanInput>(), c.UserId())))
            .Can(Modules.HocPhi, Actions.Create);

        tc.MapPost("/thanh-toan/hoan", async (HttpContext c, TaiChinhService svc) =>
            Api.Created(await svc.HoanPhi(await c.BodyHopLe<HoanPhiInput>())))
            .Can(Modules.HocPhi, Actions.Update);

        tc.MapGet("/cong-no", async (HttpContext c, TaiChinhService svc) =>
        {
            var pv = PhamViLop.Tinh(c.NguoiDung());
            return Api.Ok(await svc.DanhSachCongNo(c.Q("chi_con_no") == "true", pv.QuanLyId, pv.GiaoVienId));
        }).Can(Modules.HocPhi, Actions.View);

        tc.MapPost("/cong-no/nhac-phi", async (TaiChinhService svc) =>
            Api.OkMsg("Đã gửi nhắc phí", new KetQuaNhacPhi { SoPhNhan = await svc.NhacPhiTuDong() }))
            .Can(Modules.HocPhi, Actions.Update);
    }
}
