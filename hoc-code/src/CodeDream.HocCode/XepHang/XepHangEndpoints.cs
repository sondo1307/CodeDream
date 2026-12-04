using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;

namespace CodeDream.HocCode.XepHang;

public sealed record YeuCauAnXepHang(bool An);

/// <summary>Bảng xếp hạng theo lớp và huy hiệu (trang xep-hang.html của học sinh, khung "Xếp hạng" ở trang thầy cô).</summary>
public static class XepHangEndpoints
{
    public static void MapXepHang(this RouteGroupBuilder api)
    {
        // ---------- Học sinh ----------
        // Các lớp em đang học (kèm cờ lớp đang bị thầy cô ẩn bảng xếp hạng).
        api.MapGet("/xep-hang/lop", (HttpContext ctx, XepHangDichVu svc) =>
            Chay(ctx, async nd => await svc.LopCuaHocSinhAsync(nd, ctx.RequestAborted)));

        // Bảng của một lớp em học: top 10 + dòng của em, tên rút gọn, không kèm mã tài khoản.
        api.MapGet("/xep-hang/lop/{lopId:guid}", (Guid lopId, HttpContext ctx, XepHangDichVu svc) =>
            Chay(ctx, async nd => await svc.CuaHocSinhAsync(nd, lopId, ctx.RequestAborted)));

        // Huy hiệu của người đang đăng nhập; huy hiệu vừa đạt được ghi nhận ngay và có moi = true đúng một lần
        // (trang làm bài gọi sau khi nộp đúng để hiện thông báo nhỏ).
        api.MapGet("/huy-hieu", (HttpContext ctx, HuyHieuDichVu svc, QuyenMuc q) =>
            Chay(ctx, async nd => svc.Xem(nd.UserId, await q.MucDuocHocAsync(nd, ctx.RequestAborted), ghiNhan: true)));

        // ---------- Thầy cô, quản trị ----------
        var tc = api.MapGroup("/thay-co/lop/{lopId:guid}");

        // Bảng đầy đủ (họ tên, mã tài khoản, số huy hiệu), xem được cả khi đang ẩn với học sinh.
        tc.MapGet("/xep-hang", (Guid lopId, HttpContext ctx, XepHangDichVu svc) =>
            Chay(ctx, async nd => await svc.CuaThayCoAsync(nd, lopId, ctx.RequestAborted)));

        // Bật/tắt bảng xếp hạng với học sinh của lớp: {an: true} = ẩn.
        tc.MapPut("/xep-hang/an", (Guid lopId, YeuCauAnXepHang yc, HttpContext ctx, XepHangDichVu svc) =>
            Chay(ctx, async nd => await svc.DatAnAsync(nd, lopId, yc.An, ctx.RequestAborted)));

        tc.MapGet("/hoc-vien/{userId:guid}/huy-hieu", (Guid lopId, Guid userId, HttpContext ctx, XepHangDichVu svc) =>
            Chay(ctx, async nd => await svc.HuyHieuHocVienAsync(nd, lopId, userId, ctx.RequestAborted)));
    }

    static async Task<IResult> Chay(HttpContext ctx, Func<NguoiDungHienTai, Task<object>> lam)
    {
        if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Loi("Em cần đăng nhập trước.", 401);
        try { return Results.Ok(await lam(nd)); }
        catch (LoiHoiDap e) { return Loi(e.Message, e.Status); }
        catch (QldtException e) { return Loi(e.Message, e.Status); }
    }

    static IResult Loi(string message, int status) => Results.Json(new { loi = message }, statusCode: status);
}
