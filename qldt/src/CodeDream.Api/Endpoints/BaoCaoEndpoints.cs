using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class BaoCaoEndpoints
{
    public static void MapBaoCao(this RouteGroupBuilder api)
    {
        var bc = api.MapGroup("/bao-cao").RequireLogin();

        bc.MapGet("/tong-quan", async (HttpContext c, DashboardService svc) =>
        {
            var pv = PhamViLop.Tinh(c.NguoiDung());
            return Api.Ok(await svc.TongQuan(pv.QuanLyId, pv.GiaoVienId));
        }).Can(Modules.BaoCao, Actions.View);

        if (CodeDream.Shared.TinhNang.Sale)
        {
            bc.MapGet("/tuyen-sinh", async (DashboardService svc) => Api.Ok(await svc.TuyenSinhTheoNguon()))
                .Can(Modules.BaoCao, Actions.View);
        }

        bc.MapGet("/doanh-thu", async (HttpContext c, TaiChinhService svc) =>
        {
            var (tu, den) = KhoangNgay(c.Q("tu"), c.Q("den"));
            return Api.Ok(await svc.DoanhThuTheoKy(tu, den));
        }).Can(Modules.HocPhi, Actions.View);

        // Báo cáo vận hành — Admin toàn trung tâm, Quản lý theo lớp phụ trách.
        bc.MapGet("/van-hanh", async (HttpContext c, VanHanhService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            return Api.Ok(await svc.BaoCao(tu, den, c.NguoiDung()));
        }).RequireRole(Roles.Admin, Roles.QuanLy);

        // Báo cáo tài chính (lương, thu, tổng quan) — tạm thời chỉ Admin.
        bc.MapGet("/luong-gv", async (HttpContext c, LuongService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            var ds = await svc.BaoCaoThang(tu, den, c.Q("giao_vien_id"));
            return Api.Ok(new BaoCaoLuongGv { Den = den, Ds = ds, Thang = ThangStr(tu), Tu = tu });
        }).RequireRole(Roles.Admin);

        bc.MapGet("/luong-nhan-vien", async (HttpContext c, LuongService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            var ds = await svc.LuongNhanVienThang(tu, den, c.Q("vai_tro"));
            return Api.Ok(new BangLuongNhanVien { Ds = ds, Thang = ThangStr(tu) });
        }).RequireRole(Roles.Admin);

        bc.MapPut("/luong-gv/{id}/don-gia", async (HttpContext c, LuongService svc) =>
        {
            var id = c.Request.RouteValues["id"]?.ToString() ?? "";
            var body = await c.Body<CapNhatDonGiaInput>();
            if (body.LuongMoiBuoi < 0) throw ApiException.BadRequest("Đơn giá không hợp lệ");
            await svc.CapNhatDonGia(id, body.LuongMoiBuoi);
            return Api.OkMsg("Đã cập nhật đơn giá");
        }).RequireRole(Roles.Admin);

        // Hộp thư xác nhận/phản hồi lương — Admin & Quản lý lớp.
        bc.MapGet("/phan-hoi-luong", async (HttpContext c, LuongService svc) =>
        {
            var ds = await svc.DanhSachPhanHoi(c.Q("thang"));
            return Api.Ok(new HopThuPhanHoi { ChuaXem = await svc.DemPhanHoiChuaXem(), Ds = ds });
        }).RequireRole(Roles.Admin, Roles.QuanLy);

        bc.MapPut("/phan-hoi-luong/{id}/da-xem", async (HttpContext c, LuongService svc) =>
        {
            await svc.DanhDauDaXem(c.Request.RouteValues["id"]?.ToString() ?? "");
            return Api.OkMsg("Đã đánh dấu đã xem");
        }).RequireRole(Roles.Admin, Roles.QuanLy);

        // Ticket phản hồi lương: nhân sự báo đã sửa, rồi đóng khi giáo viên xác nhận đúng.
        bc.MapPut("/phan-hoi-luong/{id}/da-sua", async (HttpContext c, PhanHoiLuongService svc) =>
        {
            await svc.DaSua(c.NguoiDung(), c.RouteId(), (await c.Body<XuLyPhanHoiLuongInput>()).GhiChu);
            return Api.OkMsg("Đã báo giáo viên kiểm tra lại");
        }).RequireRole(Roles.Admin, Roles.QuanLy);

        bc.MapPut("/phan-hoi-luong/{id}/dong", async (HttpContext c, PhanHoiLuongService svc) =>
        {
            await svc.Dong(c.NguoiDung(), c.RouteId(), (await c.Body<XuLyPhanHoiLuongInput>()).GhiChu);
            return Api.OkMsg("Đã đóng phản hồi lương");
        }).RequireRole(Roles.Admin, Roles.QuanLy);

        bc.MapGet("/tai-chinh", async (HttpContext c, TaiChinhService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            return Api.Ok(await svc.TongQuanThang(tu, den));
        }).RequireRole(Roles.Admin);

        bc.MapGet("/thu", async (HttpContext c, TaiChinhService svc) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            return Api.Ok(await svc.DanhSachThanhToanThang(tu, den));
        }).RequireRole(Roles.Admin);
    }

    /// <summary>Lương của tôi (giáo viên &amp; sale tự xem + xác nhận/phản hồi).</summary>
    public static void MapLuongCuaToi(this RouteGroupBuilder api)
    {
        var lt = api.MapGroup("/luong-cua-toi").RequireLogin().RequireRole(CodeDream.Shared.TinhNang.Sale ? [Roles.GiaoVien, Roles.Sale, Roles.Admin] : [Roles.GiaoVien, Roles.Admin]);

        lt.MapGet("", async (HttpContext c, LuongService svc, GvVaoLopService gvVaoLop) =>
        {
            var (tu, den) = KhoangThang(c.Q("thang"));
            var thang = ThangStr(tu);
            var userId = c.UserId();
            return Api.Ok(new LuongCuaToi
            {
                Luong = await svc.LuongMotNguoi(userId, tu, den),
                Thang = thang,
                XacNhan = await svc.LayXacNhan(userId, thang),
                GioVaoLop = await gvVaoLop.CuaToi(userId, tu, den),
            });
        });

        lt.MapPost("/xac-nhan", async (HttpContext c, PhanHoiLuongService svc) =>
        {
            // Handler Go bỏ qua lỗi parse: body rỗng = tháng này.
            string? thangVao = null;
            try { thangVao = (await c.Body<XacNhanLuongInput>()).Thang; }
            catch (ApiException) { }
            var (tu, den) = KhoangThang(thangVao);
            return Api.OkMsg(await svc.XacNhanDung(c.NguoiDung(), ThangStr(tu), tu, den));
        });

        lt.MapPost("/phan-hoi", async (HttpContext c, PhanHoiLuongService svc) =>
        {
            PhanHoiLuongInput? body = null;
            try { body = await c.Body<PhanHoiLuongInput>(); }
            catch (ApiException) { }
            if (string.IsNullOrWhiteSpace(body?.NoiDung)) throw ApiException.BadRequest("Vui lòng nhập nội dung phản hồi");
            var (tu, den) = KhoangThang(body.Thang);
            return Api.OkMsg(await svc.BaoSai(c.NguoiDung(), ThangStr(tu), tu, den, body.NoiDung));
        });
    }
}
