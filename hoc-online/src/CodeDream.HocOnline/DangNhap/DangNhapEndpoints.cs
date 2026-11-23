using CodeDream.HocOnline.Qldt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CodeDream.HocOnline.DangNhap;

public sealed record YeuCauDangNhap(string? TaiKhoan, string? MatKhau, bool? GhiNho);

public static class DangNhapEndpoints
{
    /// <summary>Không ghi nhớ đăng nhập: cookie phiên, dùng tối đa chừng này.</summary>
    public static readonly TimeSpan HanPhien = TimeSpan.FromHours(12);
    /// <summary>Ghi nhớ đăng nhập: cookie bền, trượt hạn.</summary>
    public static readonly TimeSpan HanGhiNho = TimeSpan.FromDays(30);

    public static void MapDangNhap(this WebApplication app)
    {
        app.MapPost("/api/dang-nhap", async (YeuCauDangNhap yc, HttpContext ctx, IQldtClient qldt, GioiHanDangNhapSai gioiHan, TimeProvider gio) =>
        {
            var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "?";
            var tk = (yc.TaiKhoan ?? "").Trim();
            var mk = yc.MatKhau ?? "";
            if (tk == "" || mk == "") throw LoiApi.SaiDuLieu("Nhập tài khoản và mật khẩu.");
            if (tk.Length > 100 || mk.Length > 200) throw new LoiApi(401, "Sai tài khoản hoặc mật khẩu.");
            // Giữ lượt trước khi hỏi QLĐT: nhiều yêu cầu song song cũng không thử quá giới hạn.
            if (!gioiHan.GiuCho(ip, tk)) throw new LoiApi(429, "Bạn nhập sai nhiều lần quá, đợi 10 phút rồi thử lại nhé.");

            DangNhapQldt dn;
            try { dn = await qldt.DangNhapAsync(tk, mk, ctx.RequestAborted); }
            catch (QldtException e) when (e.Status is 401 or 400)
            {
                throw new LoiApi(401, "Sai tài khoản hoặc mật khẩu."); // lượt đã giữ tính là một lần sai
            }
            catch
            {
                gioiHan.TraLai(ip, tk); // QLĐT lỗi / huỷ: chưa biết đúng sai
                throw;
            }
            gioiHan.Dung(ip, tk);

            var vaiTro = VaiTro.TuQldt(dn.VaiTro) ?? throw LoiApi.KhongCoQuyen("Tài khoản này không dùng cho lớp học online.");
            var hoTen = dn.HoTen;
            Guid? hocVienId = null;
            if (vaiTro == VaiTro.HocSinh)
            {
                try
                {
                    var hs = await qldt.HocSinhAsync(dn.UserId, boQuaBoNho: true, ctx.RequestAborted);
                    hocVienId = hs.HocVienId;
                    if (!string.IsNullOrWhiteSpace(hs.HoTen)) hoTen = hs.HoTen;
                }
                catch (QldtException e) when (e.Status == 404)
                {
                    throw LoiApi.KhongCoQuyen("Tài khoản chưa gắn với học viên nào, nhờ thầy cô kiểm tra giúp nhé.");
                }
            }

            var nd = new NguoiDung(dn.UserId, hoTen, vaiTro, hocVienId);
            var tc = new AuthenticationProperties();
            if (yc.GhiNho == true) tc.IsPersistent = true; // hạn = ExpireTimeSpan (30 ngày), trượt hạn
            else
            {
                tc.IsPersistent = false;                   // cookie phiên
                tc.ExpiresUtc = gio.GetUtcNow().Add(HanPhien);
                tc.AllowRefresh = false;                   // không trượt quá 12 giờ
            }
            await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                nd.ThanhPrincipal(CookieAuthenticationDefaults.AuthenticationScheme), tc);
            return Results.Ok(new { hoTen = nd.HoTen, vaiTro = nd.VaiTro });
        });

        app.MapPost("/api/dang-xuat", async (HttpContext ctx) =>
        {
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { });
        });

        app.MapGet("/api/toi", (HttpContext ctx) =>
            NguoiDung.Tu(ctx.User) is { } nd
                ? Results.Ok(new { hoTen = nd.HoTen, vaiTro = nd.VaiTro })
                : Results.Problem(title: "Bạn chưa đăng nhập.", statusCode: 401));
    }
}
