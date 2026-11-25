using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.NhanDien;

/// <summary>(v4, v6) API giám sát AI dưới /api/lop/{id}/ai (mục 28, 43, 44, 46). Logic ở <see cref="DieuPhoiAi"/>.</summary>
public static class NhanDienEndpoints
{
    public static void MapNhanDien(this WebApplication app)
    {
        var g = app.MapGroup("/api/lop/{id:guid}/ai");

        // ---------- Học sinh ----------

        // Gọi được cả khi lớp đang khoá / chưa có trạng thái (phòng chờ cần để hiện thông báo).
        g.MapGet("/cau-hinh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiAi ai) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            if (kho.Tim(id) is { } l) t.KhongBiMoiRa(l);
            return Results.Ok(ai.CauHinh(id));
        });

        // (v6, mục 43.1) Mẫu JSON nhãn + số do trình duyệt học sinh tự phân loại (máy chủ không chạy mô hình).
        g.MapPost("/man-hinh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            var kq = await ai.NhanManHinh(t, l, ctx.Request.ContentLength, ctx.Request.ContentType, ctx.Request.Body, ctx.RequestAborted);
            return Results.Ok(new { xuLy = kq.XuLy, canAnh = kq.CanAnh });
        });

        // (v6, mục 44) Ảnh bằng chứng của đúng mẫu máy chủ đã xin (canAnh: true).
        g.MapPost("/man-hinh/{maMau}/anh", async (Guid id, string maMau, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            return Results.Ok(await ai.NhanAnhBangChung(t, l, maMau, ctx.Request.ContentLength, ctx.Request.ContentType, ctx.Request.Body,
                ctx.RequestAborted));
        });

        g.MapPost("/cam", async (Guid id, YeuCauCam? yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            await ai.NhanCam(t, l, yc);
            return Results.Ok(new { });
        });

        // ---------- Người dạy ----------

        g.MapGet("", async (Guid id, HttpContext ctx, QuyenLop quyen, DieuPhoiAi ai) =>
            Results.Ok(ai.DuLieuNguoiDay(await quyen.KiemTra(ctx, id), id)));

        g.MapPut("/cai-dat", async (Guid id, YeuCauCaiDatAi? yc, HttpContext ctx, QuyenLop quyen, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            return Results.Ok(await ai.DatCaiDat(await quyen.KiemTra(ctx, id), id, yc));
        });

        g.MapPost("/canh-bao/{canhBaoId}/danh-gia", async (Guid id, string canhBaoId, YeuCauDanhGiaAi? yc, HttpContext ctx,
            QuyenLop quyen, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            return Results.Ok(await ai.DanhGia(await quyen.KiemTra(ctx, id), id, canhBaoId, yc));
        });

        g.MapGet("/anh/{ten}", async (Guid id, string ten, HttpContext ctx, QuyenLop quyen, DieuPhoiAi ai) =>
        {
            ai.BatBuoc();
            var p = ai.DuongDanAnh(await quyen.KiemTra(ctx, id), id, ten);
            ctx.Response.Headers.CacheControl = "private, no-store";
            return Results.File(p, "image/jpeg");
        });
    }
}
