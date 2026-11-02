using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using CodeDream.Shared.Validation;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class LopHocEndpoints
{
    public static void MapLopHoc(this RouteGroupBuilder api)
    {
        var lh = api.MapGroup("/lop-hoc").RequireLogin();

        lh.MapGet("", async (HttpContext c, LopHocService svc) =>
        {
            HocVienEndpoints.KiemTraThamSoTrang(c);
            // Scope theo vai trò: quản lý chỉ thấy lớp mình quản lý, GV lớp mình dạy (bỏ qua filter client).
            var pv = PhamViLop.Tinh(c.NguoiDung());
            if (pv.TuChoi) return Api.Page(Array.Empty<object>(), 0, new PhanTrang(1, 20));
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), c.Q("khoa_hoc_id"),
                pv.GiaoVienId?.ToString() ?? c.Q("giao_vien_id"), pv.QuanLyId?.ToString() ?? c.Q("quan_ly_id"), c.Q("trang_thai"), p, c.Q("tro_giang_id"));
            return Api.Page(ds, tong, p);
        }).Can(Modules.LopLich, Actions.View);

        lh.MapPost("", async (HttpContext c, LopHocService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoLopHocInput>())))
            .Can(Modules.LopLich, Actions.Create);

        lh.MapGet("/{id}", async (HttpContext c, LopHocService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        lh.MapPut("/{id}", async (HttpContext c, LopHocService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatLopHocInput>()));
        }).Can(Modules.LopLich, Actions.Update);

        lh.MapDelete("/{id}", async (HttpContext c, LopHocService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa lớp học");
        }).Can(Modules.LopLich, Actions.Delete);

        lh.MapPost("/{id}/sinh-lich", async (HttpContext c, LopHocService svc) =>
        {
            var id = c.RouteId();
            // Go bỏ qua lỗi đọc body: body rỗng/sai coi như mặc định.
            SinhLichInput input;
            try
            {
                input = await c.Body<SinhLichInput>();
            }
            catch (ApiException)
            {
                input = new SinhLichInput();
            }
            return Api.OkMsg("Đã sinh lịch buổi học", await svc.SinhLich(id, input));
        }).Can(Modules.LopLich, Actions.Update);

        // Go lấy id thô: id sai đi tới truy vấn và thành 500, không phải 400.
        lh.MapGet("/{id}/buoi-hoc", async (HttpContext c, BuoiHocService svc) =>
            Api.Ok(await svc.DanhSach(new LichQuery(LopHocId: c.Request.RouteValues["id"]?.ToString() ?? ""), "Không lấy được danh sách buổi học")))
            .Can(Modules.LopLich, Actions.View);

        lh.MapGet("/{id}/ghi-danh", async (HttpContext c, GhiDanhService svc) =>
            Api.Ok(await svc.DanhSachTheoLop(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        lh.MapGet("/{id}/chuyen-can", async (HttpContext c, DiemDanhService svc) =>
            Api.Ok(await svc.ThongKeTheoLop(c.RouteId())))
            .Can(Modules.DiemDanh, Actions.View);
    }

    public static void MapBuoiHoc(this RouteGroupBuilder api)
    {
        var bh = api.MapGroup("/buoi-hoc").RequireLogin();

        // GET /buoi-hoc?giao_vien_id=&phong=&lop_hoc_id=&tu=&den= (FR-LH-04)
        bh.MapGet("", async (HttpContext c, BuoiHocService svc) =>
        {
            var giaoVienId = c.Q("giao_vien_id");
            var quanLyId = c.Q("quan_ly_id");
            // Thời gian sai định dạng bị bỏ qua như Go.
            DateTimeOffset? tu = Rfc3339Converter.TryParse(c.Q("tu"), out var t1) ? t1 : null;
            DateTimeOffset? den = Rfc3339Converter.TryParse(c.Q("den"), out var t2) ? t2 : null;

            // Scope theo vai trò: quản lý/GV mặc định chỉ thấy lớp của mình.
            var pv = PhamViLop.Tinh(c.NguoiDung());
            if (pv.TuChoi) return Api.Ok(Array.Empty<object>());
            if (pv.QuanLyId is not null)
            {
                quanLyId = pv.QuanLyId.Value.ToString();
                giaoVienId = "";
            }
            if (pv.GiaoVienId is not null)
            {
                giaoVienId = pv.GiaoVienId.Value.ToString();
                quanLyId = "";
            }
            return Api.Ok(await svc.DanhSach(new LichQuery(c.Q("lop_hoc_id"), giaoVienId, quanLyId, c.Q("phong"), tu, den, c.Q("tro_giang_id"))));
        }).Can(Modules.LopLich, Actions.View);

        bh.MapGet("/{id}", async (HttpContext c, BuoiHocService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.LopLich, Actions.View);

        bh.MapPut("/{id}", async (HttpContext c, BuoiHocService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<DoiLichBuoiInput>()));
        }).Can(Modules.LopLich, Actions.Update);

        // Điểm danh gắn với buổi học (module diem_danh).
        bh.MapPost("/{id}/diem-danh", async (HttpContext c, DiemDanhService svc) =>
        {
            if (!Guid.TryParse(c.Request.RouteValues["id"]?.ToString(), out var buoiId))
                throw ApiException.BadRequest("ID buổi học không hợp lệ");
            var input = await c.BodyHopLe<DiemDanhBuoiInput>();
            return Api.OkMsg("Đã điểm danh", await svc.DiemDanhBuoi(buoiId, input));
        }).Can(Modules.DiemDanh, Actions.Update);

        bh.MapGet("/{id}/diem-danh", async (HttpContext c, DiemDanhService svc) =>
            Api.Ok(await svc.DanhSachTheoBuoi(c.RouteId())))
            .Can(Modules.DiemDanh, Actions.View);
    }

    public static void MapGhiDanh(this RouteGroupBuilder api)
    {
        var gd = api.MapGroup("/ghi-danh").RequireLogin();

        gd.MapPost("", async (HttpContext c, GhiDanhService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<GhiDanhInput>())))
            .Can(Modules.LopLich, Actions.Create);

        gd.MapPost("/{id}/chuyen-lop", async (HttpContext c, GhiDanhService svc) =>
        {
            var id = c.RouteId();
            var input = await c.BodyHopLe<ChuyenLopInput>();
            return Api.Ok(await svc.ChuyenLop(id, Guid.Parse(input.LopMoiId), c.NguoiDung()));
        }).Can(Modules.LopLich, Actions.Update);

        gd.MapPut("/{id}/trang-thai", async (HttpContext c, GhiDanhService svc) =>
        {
            var id = c.RouteId();
            string? trangThai;
            try
            {
                trangThai = (await c.Body<CapNhatTrangThaiGhiDanhInput>()).TrangThai;
            }
            catch (ApiException)
            {
                trangThai = null;
            }
            if (string.IsNullOrEmpty(trangThai)) throw ApiException.BadRequest("Thiếu trạng thái");
            return Api.Ok(await svc.CapNhatTrangThai(id, trangThai, c.NguoiDung()));
        }).Can(Modules.LopLich, Actions.Update);

        // Học phí theo ghi danh (module hoc_phi).
        gd.MapGet("/{id}/thanh-toan", async (HttpContext c, TaiChinhService svc) =>
            Api.Ok(await svc.LichSuThanhToan(c.RouteId())))
            .Can(Modules.HocPhi, Actions.View);

        gd.MapGet("/{id}/cong-no", async (HttpContext c, TaiChinhService svc) =>
            Api.Ok(await svc.CongNoGhiDanh(c.RouteId())))
            .Can(Modules.HocPhi, Actions.View);
    }
}
