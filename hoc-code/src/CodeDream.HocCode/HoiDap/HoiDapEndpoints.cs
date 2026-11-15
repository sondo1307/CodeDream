using System.Collections.Concurrent;
using CodeDream.HocCode.LienKet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CodeDream.HocCode.HoiDap;

public sealed record YeuCauDangNhap(string TaiKhoan, string MatKhau);
public sealed record YeuCauTrangThai(string TrangThai);

public static class HoiDapEndpoints
{
    // Chặn dò mật khẩu: tối đa 10 lần đăng nhập sai mỗi 10 phút cho một địa chỉ IP.
    static readonly ConcurrentDictionary<string, (DateTimeOffset Tu, int Lan)> DangNhapSai = new();

    public static void MapHoiDap(this RouteGroupBuilder api)
    {
        api.MapPost("/dang-nhap", async (YeuCauDangNhap yc, HttpContext ctx, IQldtClient qldt, TimeProvider clock) =>
        {
            var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "?";
            var now = clock.GetUtcNow();
            if (DangNhapSai.TryGetValue(ip, out var s) && now - s.Tu < TimeSpan.FromMinutes(10) && s.Lan >= 10)
                return Loi("Em nhập sai nhiều lần quá, đợi 10 phút rồi thử lại nhé.", 429);

            DangNhapQldt dn;
            try { dn = await qldt.DangNhapAsync(yc.TaiKhoan.Trim(), yc.MatKhau, ctx.RequestAborted); }
            catch (QldtException e) when (e.Status == 401)
            {
                DangNhapSai.AddOrUpdate(ip, _ => (now, 1), (_, c) => now - c.Tu < TimeSpan.FromMinutes(10) ? (c.Tu, c.Lan + 1) : (now, 1));
                return Loi("Sai tài khoản hoặc mật khẩu.", 401);
            }
            catch (QldtException e) { return Loi(e.Message, e.Status); }
            DangNhapSai.TryRemove(ip, out _);

            var vaiTro = VaiTroHocCode.TuQldt(dn.VaiTro);
            if (vaiTro is null) return Loi("Tài khoản này không dùng cho web học code (chỉ học sinh và thầy cô).", 403);

            Guid? hocVienId = null;
            if (vaiTro == VaiTroHocCode.HocSinh)
            {
                try { hocVienId = (await qldt.HocSinhAsync(dn.UserId, ctx.RequestAborted)).HocVienId; }
                catch (QldtException e) { return Loi(e.Status == 404 ? "Tài khoản chưa gắn với học viên nào, em nhờ thầy cô kiểm tra nhé." : e.Message, e.Status == 404 ? 403 : e.Status); }
            }

            var nd = new NguoiDungHienTai(dn.UserId, dn.HoTen, vaiTro, hocVienId);
            await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, nd.ThanhPrincipal(),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = now.AddDays(7) });
            return Results.Ok(new { hoTen = nd.HoTen, vaiTro = nd.VaiTro });
        });

        api.MapPost("/dang-xuat", async (HttpContext ctx) =>
        {
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { });
        });

        api.MapGet("/toi", async (HttpContext ctx, IQldtClient qldt, LienKetQldtOptions lienKet) =>
        {
            if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Results.Ok(new { dangNhap = false, diaChiQldt = lienKet.DiaChiWeb });
            List<LopQldt>? lop = null;
            string? loiQldt = null;
            try
            {
                lop = nd.LaHocSinh ? (await qldt.HocSinhAsync(nd.UserId, ctx.RequestAborted)).Lop
                    : (await qldt.LopCuaNguoiDayAsync(nd.UserId, ct: ctx.RequestAborted)).Select(l => l with { HocVien = null }).ToList();
            }
            catch (QldtException e) { loiQldt = e.Message; }
            return Results.Ok(new { dangNhap = true, nd.HoTen, nd.VaiTro, lop, loiQldt, diaChiQldt = lienKet.DiaChiWeb });
        });

        // Nút "Về QLĐT": hỏi trước web QLĐT có đang chạy không, để báo rõ thay vì mở ra trang lỗi.
        api.MapGet("/qldt/kiem-tra", async (LienKetQldtOptions lienKet, IHttpClientFactory http, CancellationToken ct) =>
        {
            var c = http.CreateClient();
            c.Timeout = TimeSpan.FromSeconds(3);
            try
            {
                using var res = await c.GetAsync(lienKet.DiaChiWeb, HttpCompletionOption.ResponseHeadersRead, ct);
                return Results.Ok(new { chay = (int)res.StatusCode < 500, diaChi = lienKet.DiaChiWeb });
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
            {
                return Results.Ok(new { chay = false, diaChi = lienKet.DiaChiWeb });
            }
        });

        // ---------- Học sinh ----------
        var hs = api.MapGroup("/hoi-thay-co");

        hs.MapPost("", (YeuCauHoiThayCo yc, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => TomTat(await svc.GuiCauHoiAsync(nd, yc, ctx.RequestAborted), laThayCo: false)));

        hs.MapGet("", (string? baiId, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, nd => Task.FromResult<object>(svc.CuaHocSinh(nd, baiId).Select(c => TomTat(c, laThayCo: false)))));

        hs.MapGet("/{id}", (string id, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, nd => Task.FromResult<object>(svc.XemCuaHocSinh(nd, id))));

        hs.MapPost("/{id}/tin-nhan", (string id, TinNhanMoi tn, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, nd => Task.FromResult<object>(svc.HocSinhNhanTiep(nd, id, tn))));

        // ---------- Thầy cô ----------
        var tc = api.MapGroup("/thay-co");

        tc.MapGet("/cau-hoi", (string? trangThai, Guid? lopId, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => (await svc.CuaThayCoAsync(nd, trangThai, lopId, ctx.RequestAborted)).Select(c => TomTat(c, laThayCo: true))));

        tc.MapGet("/cau-hoi/{id}", (string id, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => await svc.XemCuaThayCoAsync(nd, id, ctx.RequestAborted)));

        tc.MapPost("/cau-hoi/{id}/tin-nhan", (string id, TinNhanMoi tn, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => await svc.ThayCoTraLoiAsync(nd, id, tn, ctx.RequestAborted)));

        tc.MapPost("/cau-hoi/{id}/trang-thai", (string id, YeuCauTrangThai yc, HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => await svc.DoiTrangThaiAsync(nd, id, yc.TrangThai, ctx.RequestAborted)));

        tc.MapGet("/lop", (HttpContext ctx, HoiDapService svc) =>
            Chay(ctx, async nd => await svc.LopCuaThayCoAsync(nd, ctx.RequestAborted)));

        // Theo dõi làm bài: tổng hợp cả lớp, và lịch sử nộp (kèm code) một bài của một em.
        tc.MapGet("/lop/{lopId:guid}/tien-do", (Guid lopId, HttpContext ctx, CodeDream.HocCode.TienDo.TienDoLopService svc) =>
            Chay(ctx, async nd => await svc.LopAsync(nd, lopId, ctx.RequestAborted)));

        tc.MapGet("/lop/{lopId:guid}/hoc-vien/{userId:guid}/bai-nop/{baiId}",
            (Guid lopId, Guid userId, string baiId, HttpContext ctx, CodeDream.HocCode.TienDo.TienDoLopService svc) =>
            Chay(ctx, async nd => await svc.LichSuAsync(nd, lopId, userId, baiId, ctx.RequestAborted)));

    }

    /// <summary>Bản rút gọn cho danh sách: không kèm code và toàn bộ tin nhắn.</summary>
    static object TomTat(CauHoiThayCo c, bool laThayCo) => new
    {
        c.Id, c.HocSinhTen, c.LopId, c.LopTen, c.BaiId, c.BaiTen, c.NgonNgu, c.KetQuaCham, c.TrangThai, c.TaoLuc, c.CapNhatLuc,
        tinCuoi = c.TinNhan.LastOrDefault() is { } t ? new { t.Tu, t.TenNguoiGui, NoiDung = t.NoiDung.Length > 140 ? t.NoiDung[..140] + "…" : t.NoiDung, t.Luc } : null,
        chuaDoc = laThayCo ? c.ChuaDocCuaThayCo : c.ChuaDocCuaHocSinh,
    };

    static async Task<IResult> Chay(HttpContext ctx, Func<NguoiDungHienTai, Task<object>> lam)
    {
        if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Loi("Em cần đăng nhập trước.", 401);
        try { return Results.Ok(await lam(nd)); }
        catch (LoiHoiDap e) { return Loi(e.Message, e.Status); }
        catch (QldtException e) { return Loi(e.Message, e.Status); }
    }

    static IResult Loi(string message, int status) => Results.Json(new { loi = message }, statusCode: status);
}
