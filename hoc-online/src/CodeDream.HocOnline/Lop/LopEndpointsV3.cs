using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

/// <summary>(v3) API điểm danh (mục 14.4), bảng trắng (mục 15.2), trình chiếu (mục 16.2).</summary>
public static partial class LopEndpoints
{
    static void MapDiemDanh(RouteGroupBuilder g)
    {
        g.MapGet("/diem-danh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DiemDanhLop diemDanh,
            DongHoLop dongHo, ILogger<DiemDanhLop> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            try { await dongHo.CapNhatBuoi(l, ctx.RequestAborted); }
            catch (QldtException e) { log.LogWarning("Lấy lịch lớp {Lop} lỗi: {Loi}", id, e.Message); }
            return Results.Ok(await diemDanh.BangDiemDanh(t, l, ctx.RequestAborted));
        });

        g.MapPost("/diem-danh/co-phep", async (Guid id, YeuCauCoPhep yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho,
            DiemDanhLop diemDanh) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            var l = kho.Lay(id);
            t.DungBuoiDayThay(l);
            return Results.Ok(await diemDanh.DatCoPhep(t, l, d, yc.CoPhep, ctx.RequestAborted));
        });

        g.MapPost("/diem-danh/dong-bo", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DiemDanhLop diemDanh) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            t.DungBuoiDayThay(l);
            return Results.Ok(new { hocVien = await diemDanh.DongBo(t, l) });
        });
    }

    /// <summary>Gửi tin bang tới mọi phòng của lớp; lỗi LiveKit chỉ ghi log (bảng đã đổi, trình duyệt tải lại theo phienBan).</summary>
    static async Task GuiBang(DieuPhoiLop dp, LopDangHoc l, object tin, ILogger log)
    {
        try { await dp.Gui(l, "bang", tin, null, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Gửi bảng trắng lớp {Lop} lỗi", l.LopId); }
    }

    static void MapBang(RouteGroupBuilder g)
    {
        g.MapGet("/bang", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, KhoBang khoBang) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.Nguoi.LaHocSinh ? t.HocSinhDangHoc(kho) : kho.Lay(id);
            bool hien, hocSinhVe;
            lock (l.Khoa) (hien, hocSinhVe) = (l.BangHien, l.BangHocSinhVe);
            var (phienBan, net) = khoBang.Lay(id).AnhChup();
            return Results.Ok(new { phienBan, hien, hocSinhVe, net });
        });

        g.MapPost("/bang/net", async (Guid id, YeuCauNet yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, KhoBang khoBang,
            DieuPhoiLop dp, ILogger<KhoBang> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var hs = t.Nguoi.LaHocSinh;
            var d = t.Nguoi.DanhTinh;
            var l = hs ? t.HocSinhDangHoc(kho) : kho.Lay(id);
            if (hs)
                lock (l.Khoa)
                {
                    if (!l.BangHien || !l.BangHocSinhVe) throw LoiApi.KhongCoQuyen("Thầy cô chưa cho học sinh vẽ");
                    if (l.PhongCuaHocSinh(d).Phong != l.PhongChinh || l.PhongHocVien.TryGetValue(d, out var p) && p != l.PhongChinh)
                        throw LoiApi.KhongCoQuyen("Đang làm việc nhóm nên chưa vẽ bảng trắng được");
                }
            if (!khoBang.ThuGui(id, d)) throw new LoiApi(429, "Bạn vẽ nhanh quá, đợi một chút nhé.");
            var bang = khoBang.Lay(id);
            await bang.CuaGui.WaitAsync();
            try
            {
                var kq = bang.Them(d, hs, yc, khoBang.Opt);
                khoBang.HenGhi(id);
                await GuiBang(dp, l, new { kieu = "them", phienBan = kq.PhienBan, net = kq.NetMoi, tuDiem = kq.TuDiem }, log);
                return Results.Ok(new { phienBan = kq.PhienBan, tuDiem = kq.TuDiem });
            }
            finally { bang.CuaGui.Release(); }
        });

        g.MapPost("/bang/hoan-tac", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, KhoBang khoBang,
            DieuPhoiLop dp, ILogger<KhoBang> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var d = t.Nguoi.DanhTinh;
            var l = t.Nguoi.LaHocSinh ? t.HocSinhDangHoc(kho) : kho.Lay(id);
            if (!khoBang.ThuGui(id, d)) throw new LoiApi(429, "Bạn thao tác nhanh quá, đợi một chút nhé.");
            var bang = khoBang.Lay(id);
            await bang.CuaGui.WaitAsync();
            try
            {
                var (phienBan, ma) = bang.HoanTac(d);
                if (ma is not null)
                {
                    khoBang.HenGhi(id);
                    await GuiBang(dp, l, new { kieu = "xoa-net", phienBan, tu = d, ma }, log);
                }
                return Results.Ok(new { phienBan, ma });
            }
            finally { bang.CuaGui.Release(); }
        });

        g.MapDelete("/bang", async (Guid id, string? chi, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, KhoBang khoBang,
            DieuPhoiLop dp, ILogger<KhoBang> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var chiHocSinh = chi == "hoc-sinh";
            if (chi is not (null or "" or "hoc-sinh")) throw LoiApi.SaiDuLieu("Tham số chi không hợp lệ.");
            var l = kho.Lay(id);
            var bang = khoBang.Lay(id);
            await bang.CuaGui.WaitAsync();
            try
            {
                var phienBan = bang.Xoa(chiHocSinh);
                khoBang.GhiNgay(id);
                await GuiBang(dp, l, new { kieu = "xoa-het", phienBan, chi = chiHocSinh ? "hoc-sinh" : "tat-ca" }, log);
                return Results.Ok(new { phienBan });
            }
            finally { bang.CuaGui.Release(); }
        });

        g.MapPut("/bang/che-do", async (Guid id, YeuCauCheDoBang yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            lock (l.Khoa)
            {
                if (yc.Hien is { } h) l.BangHien = h;
                if (yc.HocSinhVe is { } v) l.BangHocSinhVe = v;
            }
            await dp.PhatTrangThai(l);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });
    }

    static void MapTrinhChieu(RouteGroupBuilder g)
    {
        g.MapPost("/trinh-chieu", async (Guid id, YeuCauDanhTinh yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho,
            QuanTriPhong qt, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            var hv = t.HocVien().TryGetValue(d, out var h) ? h : throw LoiApi.SaiDuLieu("Không có học sinh này trong lớp.");
            var l = kho.Lay(id);
            const string chuaChiaSe = "Học sinh này chưa chia sẻ màn hình ở lớp chính";
            lock (l.Khoa)
                if (l.PhongCuaHocSinh(d).Phong != l.PhongChinh) throw new LoiApi(409, chuaChiaSe);
            List<NguoiTrongPhong> ds;
            try { ds = await qt.DanhSachNguoi(l.PhongChinh, ctx.RequestAborted); }
            catch (LoiLiveKit e) when (e.MaTrangThai == 404) { ds = []; }
            if (!ds.Any(n => n.DanhTinh == d && n.CoManHinh)) throw new LoiApi(409, chuaChiaSe);
            lock (l.Khoa)
            {
                l.TrinhChieu = new TrinhChieuDto(d, hv.HoTen);
                l.TrinhChieuVang = 0;
            }
            await dp.PhatTrangThai(l);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });

        g.MapDelete("/trinh-chieu", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            lock (l.Khoa) { l.TrinhChieu = null; l.TrinhChieuVang = 0; }
            await dp.PhatTrangThai(l);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });
    }
}
