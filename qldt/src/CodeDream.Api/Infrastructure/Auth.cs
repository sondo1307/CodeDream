using System.Security.Claims;
using System.Text;
using CodeDream.Api.Data;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CodeDream.Api.Infrastructure;

/// <summary>Sinh và kiểm tra JWT access token (HS256), payload: uid + roles.</summary>
public class TokenService(AppConfig cfg)
{
    private readonly SymmetricSecurityKey _key = new(Encoding.UTF8.GetBytes(cfg.JwtSecret));
    private readonly JsonWebTokenHandler _handler = new();

    public string TaoToken(Guid userId, IEnumerable<string> vaiTros)
    {
        var now = DateTime.UtcNow;
        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object> { ["uid"] = userId.ToString(), ["roles"] = vaiTros.ToArray(), ["sub"] = userId.ToString() },
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddHours(cfg.JwtExpireHours),
            Issuer = "codedream-qldt",
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256),
        });
    }

    public async Task<Guid?> XacThuc(string token)
    {
        var r = await _handler.ValidateTokenAsync(token, new TokenValidationParameters
        {
            IssuerSigningKey = _key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero,
        });
        if (!r.IsValid) return null;
        return r.Claims.TryGetValue("uid", out var uid) && Guid.TryParse(uid?.ToString(), out var id) ? id : null;
    }
}

/// <summary>Bộ lọc xác thực &amp; phân quyền gắn vào route (tương đương middleware cũ).</summary>
public static class AuthFilters
{
    private const string UserKey = "user";

    /// <summary>Người dùng hiện tại (đã nạp vai trò).</summary>
    public static NguoiDung NguoiDung(this HttpContext c) =>
        c.Items[UserKey] as NguoiDung ?? throw ApiException.Unauthorized("Chưa đăng nhập");

    public static Guid UserId(this HttpContext c) => c.NguoiDung().Id;

    /// <summary>Người dùng của request nếu đã qua <see cref="RequireLogin{TBuilder}"/>, ngược lại null.</summary>
    public static NguoiDung? NguoiDungNeuCo(this HttpContext c) => c.Items[UserKey] as NguoiDung;

    /// <summary>Xác thực JWT, nạp người dùng (kèm vai trò) vào context.</summary>
    public static TBuilder RequireLogin<TBuilder>(this TBuilder b) where TBuilder : IEndpointConventionBuilder =>
        b.AddEndpointFilter(async (ctx, next) =>
        {
            var c = ctx.HttpContext;
            var header = c.Request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.Ordinal))
                throw ApiException.Unauthorized("Thiếu token xác thực");

            var id = await c.RequestServices.GetRequiredService<TokenService>().XacThuc(header["Bearer ".Length..])
                ?? throw ApiException.Unauthorized("Token không hợp lệ hoặc đã hết hạn");

            var user = await c.RequestServices.GetRequiredService<AppDb>().NguoiDungs.AsNoTracking()
                .Include(u => u.VaiTros).FirstOrDefaultAsync(u => u.Id == id)
                ?? throw ApiException.Unauthorized("Tài khoản không tồn tại");
            if (user.TrangThai != UserStatus.Active)
                throw ApiException.Forbidden("Tài khoản đã bị khóa hoặc chưa kích hoạt");

            c.Items[UserKey] = user;
            return await next(ctx);
        });

    /// <summary>Yêu cầu quyền (module:action) trên ít nhất một vai trò (ma trận SRS mục 7).</summary>
    public static TBuilder Can<TBuilder>(this TBuilder b, string module, string action) where TBuilder : IEndpointConventionBuilder =>
        b.AddEndpointFilter(async (ctx, next) =>
        {
            if (!ctx.HttpContext.NguoiDung().CoQuyen(module, action))
                throw ApiException.Forbidden("Bạn không có quyền thực hiện thao tác này");
            return await next(ctx);
        });

    /// <summary>Yêu cầu thuộc ít nhất một trong các vai trò liệt kê.</summary>
    public static TBuilder RequireRole<TBuilder>(this TBuilder b, params string[] roles) where TBuilder : IEndpointConventionBuilder =>
        b.AddEndpointFilter(async (ctx, next) =>
        {
            var user = ctx.HttpContext.NguoiDung();
            if (!roles.Any(user.CoVaiTro)) throw ApiException.Forbidden("Bạn không có quyền truy cập");
            return await next(ctx);
        });

    /// <summary>Đặt tên nghiệp vụ cho thao tác (hiện ở Nhật ký thao tác, gộp mọi thay đổi kèm theo dưới tên này).</summary>
    public static TBuilder ThaoTac<TBuilder>(this TBuilder b, string ten) where TBuilder : IEndpointConventionBuilder =>
        b.AddEndpointFilter(async (ctx, next) =>
        {
            CodeDream.Api.Data.NhatKy.DatTenThaoTac(ctx.HttpContext, ten);
            return await next(ctx);
        });

    /// <summary>Chặn phụ huynh/học sinh truy cập các endpoint nội bộ.</summary>
    public static TBuilder RequireNhanVien<TBuilder>(this TBuilder b) where TBuilder : IEndpointConventionBuilder =>
        b.AddEndpointFilter(async (ctx, next) =>
        {
            var user = ctx.HttpContext.NguoiDung();
            if (user.VaiTros?.Any(v => v.Ma is not (Roles.PhuHuynh or Roles.HocSinh or Roles.TroGiang)) != true)
                throw ApiException.Forbidden("Chỉ nhân viên mới được truy cập");
            return await next(ctx);
        });
}

/// <summary>
/// Phạm vi dữ liệu lớp được xem: XemTatCa (admin, lễ tân/kế toán, sale), QuanLyId (lớp mình quản lý),
/// GiaoVienId (lớp mình dạy), TuChoi (không lớp nào).
/// </summary>
public readonly record struct PhamViLop(bool XemTatCa = false, Guid? QuanLyId = null, Guid? GiaoVienId = null, bool TuChoi = false)
{
    public static PhamViLop Tinh(NguoiDung? user)
    {
        if (user is null) return new(TuChoi: true);
        if (user.CoVaiTro(Roles.Admin)) return new(XemTatCa: true);
        if (user.CoVaiTro(Roles.LeTanKeToan) || user.CoVaiTro(Roles.Sale)) return new(XemTatCa: true);
        if (user.CoVaiTro(Roles.QuanLy)) return new(QuanLyId: user.Id);
        if (user.CoVaiTro(Roles.GiaoVien)) return new(GiaoVienId: user.Id);
        return new(TuChoi: true);
    }
}
