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

        // Học phí chỉ Admin đặt / sửa; người khác gửi lên thì bỏ qua (tạo mới thì học phí = 0, Admin điền sau).
        kh.MapPost("", async (HttpContext c, KhoaHocService svc) =>
        {
            var input = await c.BodyHopLe<TaoKhoaHocInput>();
            if (!c.NguoiDung().CoVaiTro(Roles.Admin)) input.HocPhi = 0;
            return Api.Created(await svc.Tao(input));
        })
            .Can(Modules.LopLich, Actions.Create);

        // Ma trận "Quyền học code": chương web học code (HOC_CODE_URL, mặc định cổng 3100) × khoá học.
        kh.MapGet("/muc-hoc-code", async (HttpContext c, MucHocCodeService svc) =>
            Api.Ok(await svc.Lay(c.RequestAborted)))
            .Can(Modules.LopLich, Actions.View);

        kh.MapPut("/muc-hoc-code", async (HttpContext c, MucHocCodeService svc) =>
        {
            await svc.Luu(await c.Body<LuuMucHocCodeInput>());
            return Api.OkMsg("Đã lưu quyền học code");
        }).Can(Modules.LopLich, Actions.Update);

        // Nhóm bài web học code mở thêm riêng cho một học viên (cộng vào quyền theo khoá).
        kh.MapGet("/muc-hoc-code/hoc-vien/{id}", async (HttpContext c, MucHocCodeService svc) =>
            Api.Ok(await svc.LayHocVien(c.RouteId(), c.RequestAborted)))
            .Can(Modules.LopLich, Actions.View);

        kh.MapPut("/muc-hoc-code/hoc-vien/{id}", async (HttpContext c, MucHocCodeService svc) =>
            Api.Ok(await svc.LuuHocVien(c.RouteId(), await c.Body<LuuMucHocCodeHocVienInput>())))
            .Can(Modules.LopLich, Actions.Update);

        kh.MapGet("/{id}", async (HttpContext c, KhoaHocService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        kh.MapPut("/{id}", async (HttpContext c, KhoaHocService svc) =>
        {
            var id = c.RouteId();
            var input = await c.Body<CapNhatKhoaHocInput>();
            if (!c.NguoiDung().CoVaiTro(Roles.Admin)) input.HocPhi = null;
            return Api.Ok(await svc.CapNhat(id, input));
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
