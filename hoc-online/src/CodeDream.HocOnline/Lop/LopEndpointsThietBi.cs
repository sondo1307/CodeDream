namespace CodeDream.HocOnline.Lop;

/// <summary>(mục 56) Bắt buộc camera / chia sẻ màn hình: cài đặt theo lớp, học sinh tự báo.</summary>
public static partial class LopEndpoints
{
    static void MapThietBi(RouteGroupBuilder g)
    {
        // Ai trong lớp cũng xem được cài đặt (phòng chờ của học sinh cần biết phải bật gì); người dạy thêm danh sách đang vi phạm.
        g.MapGet("/thiet-bi", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, GiamSatThietBi tb) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            if (kho.Tim(id) is { } l) t.KhongBiMoiRa(l);
            return Results.Ok(tb.Xem(t, id));
        });

        g.MapPut("/thiet-bi", async (Guid id, YeuCauCaiDatThietBi? yc, HttpContext ctx, QuyenLop quyen, GiamSatThietBi tb) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return Results.Ok(await tb.DatCaiDat(t, id, yc));
        });

        g.MapPost("/thiet-bi/bao", async (Guid id, YeuCauBaoThietBi? yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, GiamSatThietBi tb) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            return Results.Ok(await tb.NhanBao(t, l, yc, ctx.RequestAborted));
        });
    }
}
