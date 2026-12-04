using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class BaoLuuTaiTucEndpoints
{
    /// <summary>
    /// Bảo lưu và tái tục khoá học: cần hoc_vien:update (Admin, Quản lý, Lễ tân/Kế toán); phạm vi lớp kiểm trong
    /// BaoLuuTaiTucService (Quản lý chỉ lớp mình). Sửa số tiền bảo lưu khác gợi ý cần thêm hoc_phi:update. Cấu hình: Admin.
    /// </summary>
    public static void MapBaoLuuTaiTuc(this RouteGroupBuilder api)
    {
        var bl = api.MapGroup("/bao-luu").RequireLogin();

        bl.MapGet("", async (HttpContext c, BaoLuuTaiTucService svc) =>
        {
            var u = c.NguoiDung();
            Guid? hv = Guid.TryParse(c.Q("hoc_vien_id"), out var h) ? h : null;
            return Api.Ok(await svc.DanhSach(BaoLuuTaiTucService.PhamViQuanLy(u), c.Q("trang_thai"), hv));
        }).Can(Modules.HocVien, Actions.Update);

        bl.MapGet("/goi-y", async (HttpContext c, BaoLuuTaiTucService svc) =>
        {
            if (!Guid.TryParse(c.Q("ghi_danh_id"), out var gdId)) throw ApiException.BadRequest("Thiếu ghi danh");
            DateOnly? ngay = DateOnly.TryParse(c.Q("ngay_bat_dau"), out var n) ? n : null;
            return Api.Ok(await svc.GoiY(c.NguoiDung(), gdId, ngay));
        }).Can(Modules.HocVien, Actions.Update);

        bl.MapPost("", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Created(await svc.Tao(c.NguoiDung(), await c.Body<TaoBaoLuuInput>())))
            .Can(Modules.HocVien, Actions.Update);

        bl.MapPut("/{id}", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.Sua(c.NguoiDung(), c.RouteId(), await c.Body<SuaBaoLuuInput>())))
            .Can(Modules.HocVien, Actions.Update);

        bl.MapPost("/{id}/hoc-lai", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.HocLai(c.NguoiDung(), c.RouteId(), await c.Body<HocLaiInput>())))
            .Can(Modules.HocVien, Actions.Update);

        bl.MapPost("/{id}/huy", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.Huy(c.NguoiDung(), c.RouteId(), await c.Body<HuyBaoLuuInput>())))
            .Can(Modules.HocVien, Actions.Update);

        var tt = api.MapGroup("/tai-tuc").RequireLogin();

        tt.MapGet("", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.DanhSachTaiTuc(BaoLuuTaiTucService.PhamViQuanLy(c.NguoiDung()), c.Q("cham_soc"))))
            .Can(Modules.HocVien, Actions.Update);

        tt.MapGet("/thong-ke", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.ThongKe(BaoLuuTaiTucService.PhamViQuanLy(c.NguoiDung()))))
            .Can(Modules.HocVien, Actions.Update);

        tt.MapGet("/goi-y", async (HttpContext c, BaoLuuTaiTucService svc) =>
        {
            if (!Guid.TryParse(c.Q("ghi_danh_id"), out var gdId)) throw ApiException.BadRequest("Thiếu ghi danh");
            return Api.Ok(await svc.GoiYTaiTuc(c.NguoiDung(), gdId));
        }).Can(Modules.HocVien, Actions.Update);

        tt.MapPost("", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Created(await svc.TaiTuc(c.NguoiDung(), await c.Body<TaiTucInput>())))
            .Can(Modules.HocVien, Actions.Update);

        tt.MapPut("/{id}/cham-soc", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.GhiChamSoc(c.NguoiDung(), c.RouteId(), await c.Body<ChamSocInput>())))
            .Can(Modules.HocVien, Actions.Update);

        var ch = api.MapGroup("/bao-luu-tai-tuc/cau-hinh").RequireLogin();
        ch.MapGet("", async (BaoLuuTaiTucService svc) => Api.Ok(await svc.CauHinh()))
            .Can(Modules.HocVien, Actions.Update);
        ch.MapPut("", async (HttpContext c, BaoLuuTaiTucService svc) =>
            Api.Ok(await svc.LuuCauHinh(await c.Body<CauHinhBaoLuuTaiTuc>())))
            .RequireRole(Roles.Admin);
    }
}
