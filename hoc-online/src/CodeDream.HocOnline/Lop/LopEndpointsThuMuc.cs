namespace CodeDream.HocOnline.Lop;

public sealed record YeuCauLuuAnh(string? Ten);

/// <summary>Thư mục lớp (mục 22.3): chỉ người dạy.</summary>
public static partial class LopEndpoints
{
    /// <summary>Buổi để xếp ảnh: buổi hiện tại của lớp + file buổi máy chủ còn giữ (mục 22.2).</summary>
    public static List<BuoiUngVien> BuoiCuaLop(Guid lopId, KhoTrangThaiLop kho, KhoBuoi khoBuoi)
    {
        var ds = new List<BuoiUngVien>();
        if (kho.Tim(lopId) is { } l)
        {
            MocBuoi? b;
            lock (l.Khoa) b = l.Buoi;
            if (b is not null) ds.Add(new BuoiUngVien(b.Id, b.S, b.E));
        }
        foreach (var f in khoBuoi.TatCa().Where(f => f.LopId == lopId))
            lock (f.Khoa)
                if (!ds.Any(x => x.Id == f.BuoiId)) ds.Add(new BuoiUngVien(f.BuoiId, f.BatDau, f.KetThuc));
        return ds;
    }

    static void MapThuMuc(RouteGroupBuilder g)
    {
        g.MapGet("/thu-muc", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoThuMucLop thuMuc, KhoTrangThaiLop kho, KhoBuoi khoBuoi) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return Results.Ok(new { buoi = thuMuc.DanhSach(id, BuoiCuaLop(id, kho, khoBuoi)) });
        });

        g.MapPost("/thu-muc/anh", async (Guid id, YeuCauLuuAnh yc, HttpContext ctx, QuyenLop quyen, KhoThuMucLop thuMuc,
            KhoTrangThaiLop kho, KhoBuoi khoBuoi) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var hocVien = t.HocVien().ToDictionary(kv => kv.Key, kv => (kv.Value.Id, kv.Value.HoTen));
            return Results.Ok(thuMuc.LuuAnh(id, yc.Ten, BuoiCuaLop(id, kho, khoBuoi), hocVien,
                new NguoiLuu(t.Nguoi.DanhTinh, t.Nguoi.HoTen)));
        });

        g.MapGet("/thu-muc/anh/{ten}", async (Guid id, string ten, HttpContext ctx, QuyenLop quyen, KhoThuMucLop thuMuc) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return thuMuc.DuongDanAnh(id, ten) is { } p ? Results.File(p, "image/jpeg") : throw LoiApi.KhongThay("Không có ảnh này.");
        });

        g.MapDelete("/thu-muc/anh/{ten}", async (Guid id, string ten, HttpContext ctx, QuyenLop quyen, KhoThuMucLop thuMuc) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return thuMuc.XoaAnh(id, ten) ? Results.NoContent() : throw LoiApi.KhongThay("Không có ảnh này.");
        });
    }
}
