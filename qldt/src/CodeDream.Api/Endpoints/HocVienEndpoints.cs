using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class HocVienEndpoints
{
    /// <summary>QueryParser của Fiber: trang/kich_thuoc không phải số → 400.</summary>
    internal static void KiemTraThamSoTrang(HttpContext c)
    {
        foreach (var ten in new[] { "trang", "kich_thuoc" })
        {
            var v = c.Q(ten);
            if (v != "" && !long.TryParse(v, out _)) throw ApiException.BadRequest("Tham số không hợp lệ");
        }
    }

    public static void MapHocVien(this RouteGroupBuilder api)
    {
        var hv = api.MapGroup("/hoc-vien").RequireLogin();

        hv.MapGet("", async (HttpContext c, HocVienService svc) =>
        {
            KiemTraThamSoTrang(c);
            // Scope theo vai trò: GV/quản lý chỉ thấy học viên trong lớp của mình.
            var pv = PhamViLop.Tinh(c.NguoiDung());
            if (pv.TuChoi) return Api.Page(Array.Empty<object>(), 0, new PhanTrang(1, 20));
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), c.Q("trang_thai"), pv.GiaoVienId, pv.QuanLyId, p);
            // Handler Go chỉ chặn dưới khi trả về: kich_thuoc > 200 vẫn hiện nguyên dù truy vấn dùng 20.
            var kt = int.TryParse(c.Q("kich_thuoc"), out var k) && k >= 1 ? k : 20;
            return Api.Page(ds, tong, new PhanTrang(p.Trang, kt));
        }).Can(Modules.HocVien, Actions.View);

        hv.MapPost("", async (HttpContext c, HocVienService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoHocVienInput>())))
            .Can(Modules.HocVien, Actions.Create);

        hv.MapGet("/{id}", async (HttpContext c, HocVienService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.HocVien, Actions.View);

        hv.MapPut("/{id}", async (HttpContext c, HocVienService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatHocVienInput>()));
        }).Can(Modules.HocVien, Actions.Update);

        // Tài khoản web học code: tự cấp khi tạo học viên; đây là cấp lại mật khẩu và cấp bù cho học viên cũ.
        hv.MapPost("/{id}/tai-khoan-hoc-code", async (HttpContext c, AppDb db) =>
        {
            var x = await TaiKhoanHocSinh.DatLaiMatKhau(db, c.RouteId());
            return Api.Ok(new { x.TaiKhoanHocCode, x.MatKhauHocCode });
        }).Can(Modules.HocVien, Actions.Update);

        hv.MapPost("/tai-khoan-hoc-code/cap-bu", async (AppDb db) =>
            Api.Ok(new { so_tai_khoan_moi = await TaiKhoanHocSinh.CapBu(db) }))
            .Can(Modules.HocVien, Actions.Update);

        hv.MapDelete("/{id}", async (HttpContext c, HocVienService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa học viên");
        }).Can(Modules.HocVien, Actions.Delete);

        hv.MapGet("/{id}/chuyen-can", async (HttpContext c, DiemDanhService svc) =>
        {
            var id = c.RouteId();
            Guid? lopId = Guid.TryParse(c.Q("lop_hoc_id"), out var l) ? l : null;
            return Api.Ok(await svc.ThongKeTheoHocVien(id, lopId));
        }).Can(Modules.DiemDanh, Actions.View);
    }

    public static void MapPhuHuynh(this RouteGroupBuilder api)
    {
        var ph = api.MapGroup("/phu-huynh").RequireLogin();

        ph.MapGet("", async (HttpContext c, PhuHuynhService svc) =>
        {
            KiemTraThamSoTrang(c);
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), p);
            return Api.Page(ds, tong, p);
        }).Can(Modules.HocVien, Actions.View);

        ph.MapPost("", async (HttpContext c, PhuHuynhService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<TaoPhuHuynhInput>())))
            .Can(Modules.HocVien, Actions.Create);

        ph.MapGet("/{id}", async (HttpContext c, PhuHuynhService svc) =>
            Api.Ok(await svc.LayTheoId(c.RouteId())))
            .Can(Modules.HocVien, Actions.View);

        ph.MapPut("/{id}", async (HttpContext c, PhuHuynhService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<CapNhatPhuHuynhInput>()));
        }).Can(Modules.HocVien, Actions.Update);

        ph.MapDelete("/{id}", async (HttpContext c, PhuHuynhService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa phụ huynh");
        }).Can(Modules.HocVien, Actions.Delete);

        ph.MapPost("/{id}/lien-ket-con", async (HttpContext c, PhuHuynhService svc) =>
        {
            var id = c.RouteId();
            var input = await c.BodyHopLe<LienKetInput>();
            return Api.Ok(await svc.LienKetCon(id, input.HocVienIds));
        }).Can(Modules.HocVien, Actions.Update);

        // Go không validate body ở route hủy liên kết.
        ph.MapPost("/{id}/huy-lien-ket-con", async (HttpContext c, PhuHuynhService svc) =>
        {
            var id = c.RouteId();
            var input = await c.Body<LienKetInput>();
            return Api.Ok(await svc.HuyLienKetCon(id, input.HocVienIds));
        }).Can(Modules.HocVien, Actions.Update);
    }
}
