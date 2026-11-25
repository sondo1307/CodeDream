using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>
/// Cấu hình trừ lương, khoản trừ lương và báo cáo giờ vào lớp của giáo viên (qldt/docs/tru-luong-gv.md §5, §6, §8).
/// Lương quản bằng vai trò (như báo cáo lương): cấu hình và ghi chỉ Admin; Quản lý xem lớp mình quản lý.
/// </summary>
public static class TruLuongEndpoints
{
    public static void MapTruLuong(this RouteGroupBuilder api)
    {
        var tl = api.MapGroup("/tru-luong").RequireLogin();

        tl.MapGet("/loi", async (TruLuongService svc) => Api.Ok(await svc.DanhSachLoi())).RequireRole(Roles.Admin);

        tl.MapPut("/loi/{ma}", async (HttpContext c, string ma, TruLuongService svc) =>
            Api.Ok(await svc.LuuLoi(c.NguoiDung(), ma, await c.Body<LuuLoiTruLuongInput>()))).RequireRole(Roles.Admin);

        tl.MapPost("/tinh-lai", async (HttpContext c, GvVaoLopService svc) =>
            Api.Ok(await svc.TinhLaiKhoang(await c.Body<TinhLaiTruLuongInput>()))).RequireRole(Roles.Admin);

        tl.MapGet("/khoan", async (HttpContext c, TruLuongService svc) =>
            Api.Ok(await svc.DanhSach(c.NguoiDung(), c.Q("thang"), c.Q("nguoi_dung_id"), c.Q("lop_hoc_id"), c.Q("trang_thai"))))
            .RequireRole(Roles.Admin, Roles.QuanLy);

        tl.MapPost("/khoan", async (HttpContext c, TruLuongService svc) =>
            Api.Created(await svc.ThemTay(c.NguoiDung(), await c.Body<ThemKhoanTruInput>()))).RequireRole(Roles.Admin);

        tl.MapPut("/khoan/{id}/mien", async (HttpContext c, TruLuongService svc) =>
            Api.Ok(await svc.Mien(c.NguoiDung(), c.RouteId(), (await c.Body<MienKhoanTruInput>()).LyDo))).RequireRole(Roles.Admin);

        tl.MapPut("/khoan/{id}/bo-mien", async (HttpContext c, TruLuongService svc) =>
            Api.Ok(await svc.BoMien(c.RouteId()))).RequireRole(Roles.Admin);

        tl.MapDelete("/khoan/{id}", async (HttpContext c, TruLuongService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xoá khoản trừ lương");
        }).RequireRole(Roles.Admin);

        // Báo cáo giờ vào lớp của giáo viên (lớp online).
        api.MapGet("/gv-vao-lop", async (HttpContext c, GvVaoLopService svc) =>
            Api.Ok(await svc.BaoCao(c.NguoiDung(), c.Q("tu"), c.Q("den"), c.Q("giao_vien_id"), c.Q("lop_hoc_id"), c.Q("tinh_trang"),
                c.Q("kem_nguoi_khac") is "true" or "1")))
            .RequireLogin().RequireRole(Roles.Admin, Roles.QuanLy);
    }
}
