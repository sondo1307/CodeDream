namespace CodeDream.HocOnline.Lop;

/// <summary>(mục 57) Câu hỏi trắc nghiệm / bình chọn nhanh trong lớp online.</summary>
public static partial class LopEndpoints
{
    static void MapCauHoi(RouteGroupBuilder g)
    {
        // Học sinh: câu mới nhất của buổi (vào muộn / kết nối lại vẫn thấy câu đang mở). Người dạy: mọi câu của buổi.
        g.MapGet("/cau-hoi", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiCauHoi ch) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.Nguoi.LaHocSinh ? t.HocSinhDangHoc(kho) : kho.Lay(id);
            return Results.Ok(await ch.Xem(t, l));
        });

        g.MapPost("/cau-hoi", async (Guid id, YeuCauTaoCauHoi? yc, HttpContext ctx, QuyenLop quyen, DieuPhoiCauHoi ch) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return Results.Ok(await ch.Tao(t, yc));
        });

        g.MapPost("/cau-hoi/{cauHoiId}/tra-loi", async (Guid id, string cauHoiId, YeuCauTraLoi? yc, HttpContext ctx, QuyenLop quyen,
            KhoTrangThaiLop kho, DieuPhoiCauHoi ch) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            return Results.Ok(await ch.TraLoi(t, l, cauHoiId, yc));
        });

        g.MapPost("/cau-hoi/{cauHoiId}/dong", async (Guid id, string cauHoiId, HttpContext ctx, QuyenLop quyen, DieuPhoiCauHoi ch) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return Results.Ok(await ch.Dong(t, cauHoiId));
        });

        // Tải CSV kết quả các câu trong buổi (trước khi kết thúc lớp: kết thúc là xoá).
        g.MapGet("/cau-hoi/csv", async (Guid id, HttpContext ctx, QuyenLop quyen, DieuPhoiCauHoi ch, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var ma = new string((t.Lop.MaLop ?? "").Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_').ToArray());
            var ten = $"cau-hoi-{(ma.Length > 0 ? ma : "lop")}-{gio.GetUtcNow().ToOffset(TimeSpan.FromHours(7)):yyyyMMdd-HHmm}.csv";
            return Results.File(ch.Csv(t), "text/csv; charset=utf-8", ten);
        });
    }
}
