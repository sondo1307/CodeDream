using System.Globalization;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class TienIchEndpoints
{
    private static DateOnly? Ngay(string s) =>
        DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    private static Guid? Id(string s, string ten) =>
        s == "" ? null : Guid.TryParse(s, out var g) ? g : throw ApiException.BadRequest($"{ten} không hợp lệ");

    /// <summary>Nhật ký thao tác: chỉ Admin.</summary>
    public static void MapNhatKy(this RouteGroupBuilder api)
    {
        api.MapGet("/nhat-ky", async (HttpContext c, NhatKyService svc) =>
        {
            var tu = Ngay(c.Q("tu"));
            var den = Ngay(c.Q("den"));
            var f = new NhatKyQuery(
                NguoiId: Id(c.Q("nguoi_id"), "Người thao tác"), Bang: c.Q("bang"), HanhDong: c.Q("hanh_dong"),
                DoiTuongId: Id(c.Q("doi_tuong_id"), "Đối tượng"),
                Tu: tu is { } a ? Vn.Date(a.Year, a.Month, a.Day) : null,
                Den: den is { } b ? Vn.Date(b.Year, b.Month, b.Day).AddDays(1) : null,
                Tim: c.Q("tim").Trim());
            return Api.Ok(await svc.DanhSach(f, PhanTrang.From(c)));
        }).RequireLogin().RequireRole(Roles.Admin);
    }

    /// <summary>Tra GV trống để xếp lớp: Admin, Quản lý.</summary>
    public static void MapLichTrong(this RouteGroupBuilder api)
    {
        api.MapGet("/lich-trong", async (HttpContext c, LichTrongService svc) =>
        {
            var thus = c.Q("thu").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => int.TryParse(x, out var t) ? t : 0).ToList();
            if (!LichTrongService.Phut(c.Q("bd"), out var bd) || !LichTrongService.Phut(c.Q("kt"), out var kt))
                throw ApiException.BadRequest("Giờ không hợp lệ (HH:mm)");
            var tu = Ngay(c.Q("tu")) ?? DateOnly.FromDateTime(Vn.Now.DateTime);
            var soTuan = int.TryParse(c.Q("so_tuan"), out var n) ? n : 8;
            return Api.Ok(await svc.Tim(thus, bd, kt, tu, soTuan));
        }).RequireLogin().RequireRole(Roles.Admin, Roles.QuanLy);
    }

    /// <summary>Zalo OA: cấu hình &amp; liên kết do Admin; callback/webhook công khai (Zalo gọi vào).</summary>
    public static void MapZalo(this RouteGroupBuilder api)
    {
        var z = api.MapGroup("/zalo");
        var ad = z.MapGroup("").RequireLogin().RequireRole(Roles.Admin);

        ad.MapGet("/trang-thai", async (HttpContext c, ZaloService svc) => Api.Ok(await svc.TrangThai(c)));

        ad.MapPut("/cau-hinh", async (HttpContext c, ZaloService svc) =>
        {
            await svc.LuuCauHinh(await c.Body<ZaloCauHinhInput>());
            return Api.OkMsg("Đã lưu cấu hình Zalo", await svc.TrangThai(c));
        });

        ad.MapPost("/ket-noi", async (HttpContext c, ZaloService svc) =>
            Api.Ok(new ZaloLinkKetNoi { Url = await svc.TaoLinkKetNoi(c, (await c.Body<ZaloKetNoiInput>()).QuayVe) }));

        ad.MapPost("/ngat-ket-noi", async (HttpContext c, ZaloService svc) =>
        {
            await svc.NgatKetNoi();
            return Api.OkMsg("Đã ngắt kết nối Zalo OA", await svc.TrangThai(c));
        });

        ad.MapDelete("/cau-hinh", async (HttpContext c, ZaloService svc) =>
        {
            await svc.XoaCauHinh();
            return Api.OkMsg("Đã xóa cấu hình Zalo", await svc.TrangThai(c));
        });

        ad.MapGet("/phu-huynh", async (HttpContext c, ZaloService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSachPhuHuynh(c.Q("tim").Trim(), c.Q("lien_ket"), p);
            return Api.Page(ds, tong, p);
        });

        ad.MapPost("/phu-huynh/{id}/ma-lien-ket", async (HttpContext c, ZaloService svc) => Api.Ok(await svc.TaoMaLienKet(c.RouteId())));

        ad.MapDelete("/phu-huynh/{id}/lien-ket", async (HttpContext c, ZaloService svc) =>
        {
            await svc.HuyLienKet(c.RouteId());
            return Api.OkMsg("Đã hủy liên kết Zalo");
        });

        ad.MapPost("/phu-huynh/{id}/gui-thu", async (HttpContext c, ZaloService svc) =>
        {
            await svc.GuiThu(c.RouteId(), (await c.Body<ZaloGuiThuInput>()).NoiDung);
            return Api.OkMsg("Đã gửi tin Zalo");
        });

        ad.MapGet("/tin-nhan", async (HttpContext c, ZaloService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.LichSuTin(p);
            return Api.Page(ds, tong, p);
        });

        // Bảng liên kết gộp theo học sinh: em, bố, mẹ.
        ad.MapGet("/lien-ket", async (HttpContext c, ZaloService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSachLienKet(c.Q("tim").Trim(), c.Q("lien_ket"), p);
            return Api.Page(ds, tong, p);
        });

        ad.MapPost("/hoc-sinh/{id}/gui-thu", async (HttpContext c, ZaloService svc) =>
        {
            await svc.GuiThuHocSinh(c.RouteId(), (await c.Body<ZaloGuiThuInput>()).NoiDung);
            return Api.OkMsg("Đã gửi tin Zalo");
        });

        // Liên kết Zalo của giáo viên / trợ giảng (nhắc lịch dạy, nhắc đánh giá cuối buổi).
        ad.MapGet("/giao-vien", async (HttpContext c, ZaloService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSachGiaoVien(c.Q("tim").Trim(), c.Q("lien_ket"), p);
            return Api.Page(ds, tong, p);
        });

        ad.MapPost("/giao-vien/{id}/ma-lien-ket", async (HttpContext c, ZaloService svc) => Api.Ok(await svc.TaoMaLienKetGiaoVien(c.RouteId())));

        ad.MapDelete("/giao-vien/{id}/lien-ket", async (HttpContext c, ZaloService svc) =>
        {
            await svc.HuyLienKetGiaoVien(c.RouteId());
            return Api.OkMsg("Đã hủy liên kết Zalo của giáo viên");
        });

        ad.MapPost("/giao-vien/{id}/gui-thu", async (HttpContext c, ZaloService svc) =>
        {
            await svc.GuiThuGiaoVien(c.RouteId(), (await c.Body<ZaloGuiThuInput>()).NoiDung);
            return Api.OkMsg("Đã gửi tin Zalo");
        });

        // Liên kết Zalo của chính học sinh (nhắc lịch học, BTVN thẳng cho em).
        ad.MapGet("/hoc-sinh", async (HttpContext c, ZaloService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSachHocSinh(c.Q("tim").Trim(), c.Q("lien_ket"), p);
            return Api.Page(ds, tong, p);
        });

        ad.MapPost("/hoc-sinh/{id}/ma-lien-ket", async (HttpContext c, ZaloService svc) => Api.Ok(await svc.TaoMaLienKetHocSinh(c.RouteId())));

        ad.MapDelete("/hoc-sinh/{id}/lien-ket", async (HttpContext c, ZaloService svc) =>
        {
            await svc.HuyLienKetHocSinh(c.RouteId());
            return Api.OkMsg("Đã hủy liên kết Zalo của học sinh");
        });

        // Nhắc tự động trước buổi học / BTVN (qldt/docs/nhac-tu-dong.md).
        ad.MapGet("/nhac-tu-dong", async (NhacTuDongService svc) => Api.Ok(await svc.DocCauHinh()));

        ad.MapPut("/nhac-tu-dong", async (HttpContext c, NhacTuDongService svc) =>
            Api.OkMsg("Đã lưu cấu hình tự động gửi", await svc.LuuCauHinh(await c.Body<CauHinhNhacTuDong>())));

        ad.MapGet("/nhac-tu-dong/xem-truoc", async (NhacTuDongService svc) => Api.Ok(await svc.XemTruoc(Vn.Now)));

        ad.MapGet("/nhac-tu-dong/lich-su", async (HttpContext c, NhacTuDongService svc) =>
        {
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.LichSu(c.Q("loai"), p);
            return Api.Page(ds, tong, p);
        });

        z.MapGet("/callback", async (HttpContext c, ZaloService svc) =>
        {
            var ve = await svc.XuLyCallback(c.Q("code"), c.Q("state"));
            return ve == "" ? Results.Text("Đã xử lý kết nối Zalo OA. Có thể đóng trang này.") : Results.Redirect(ve);
        });

        z.MapPost("/webhook", async (HttpContext c, ZaloService svc) =>
        {
            using var r = new StreamReader(c.Request.Body);
            var raw = await r.ReadToEndAsync();
            var ok = await svc.XuLyWebhook(raw, c.Request.Headers["X-ZEvent-Signature"].ToString());
            return ok ? Results.Ok() : Results.Unauthorized();
        });
    }
}
