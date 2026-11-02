using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class AuthEndpoints
{
    public static void MapAuth(this RouteGroupBuilder api)
    {
        var ag = api.MapGroup("/auth");

        ag.MapPost("/login", async (HttpContext c, AuthService svc) =>
            Api.Ok(await svc.DangNhap(await c.BodyHopLe<DangNhapInput>())));

        ag.MapGet("/me", (HttpContext c) =>
        {
            var user = c.NguoiDung();
            user.VaiTros = user.VaiTros.Gon();
            return Api.Ok(user);
        }).RequireLogin();

        ag.MapPost("/doi-mat-khau", async (HttpContext c, AuthService svc) =>
        {
            var input = await c.BodyHopLe<DoiMatKhauInput>();
            await svc.DoiMatKhau(c.UserId(), input);
            return Api.OkMsg("Đổi mật khẩu thành công");
        }).RequireLogin();

        ag.MapPost("/nhan-vien", async (HttpContext c, AuthService svc) =>
            Api.Created(await svc.TaoNhanVien(await c.BodyHopLe<TaoNhanVienInput>())))
            .RequireLogin().Can(Modules.CauHinh, Actions.Manage);

        // Liệt kê nhân viên (chọn GV cho lớp, chọn sale cho lead).
        ag.MapGet("/nhan-vien", async (HttpContext c, AuthService svc) =>
            Api.Ok(await svc.DanhSachNhanVien(c.Q("vai_tro"))))
            .RequireLogin().RequireNhanVien();

        // Thư mục giáo viên (chỉ nhân viên).
        api.MapGet("/giao-vien", async (HttpContext c, AuthService svc) =>
            Api.Ok(await svc.DanhSachGiaoVienChiTiet(c.NguoiDung().CoVaiTro(Roles.Admin) || c.NguoiDung().CoVaiTro(Roles.QuanLy))))
            .RequireLogin().RequireNhanVien();

        // CRUD giáo viên — tạm thời chỉ Admin.
        var gv = api.MapGroup("/giao-vien").RequireLogin().RequireRole(Roles.Admin);

        gv.MapPost("", async (HttpContext c, AuthService svc) =>
            Api.Created(await svc.TaoGiaoVien(await c.BodyHopLe<TaoGiaoVienInput>())));

        gv.MapPut("/{id}", async (HttpContext c, AuthService svc) =>
        {
            var id = c.RouteId();
            await svc.CapNhatGiaoVien(id, await c.BodyHopLe<CapNhatGiaoVienInput>());
            return Api.OkMsg("Đã cập nhật giáo viên");
        });

        gv.MapDelete("/{id}", async (HttpContext c, AuthService svc) =>
        {
            await svc.XoaGiaoVien(c.RouteId());
            return Api.OkMsg("Đã xóa giáo viên");
        });
    }
}
