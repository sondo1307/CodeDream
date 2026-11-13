using System.Security.Claims;

namespace CodeDream.HocCode.HoiDap;

public static class VaiTroHocCode
{
    public const string HocSinh = "hoc-sinh";
    public const string ThayCo = "thay-co";      // giáo viên, trợ giảng, quản lý lớp
    public const string QuanTri = "quan-tri";    // admin QLĐT: xem mọi câu hỏi

    /// <summary>Quy đổi vai trò QLĐT sang vai trò web học code; null = tài khoản không dùng được ở đây (phụ huynh, sale...).</summary>
    public static string? TuQldt(IReadOnlyList<string> vaiTroQldt) =>
        vaiTroQldt.Contains("admin") ? QuanTri
        : vaiTroQldt.Any(v => v is "giao_vien" or "tro_giang" or "quan_ly") ? ThayCo
        : vaiTroQldt.Contains("hoc_sinh") ? HocSinh
        : null;
}

/// <summary>Người đang đăng nhập, đọc từ cookie phiên.</summary>
public sealed record NguoiDungHienTai(Guid UserId, string HoTen, string VaiTro, Guid? HocVienId)
{
    public const string ClaimVaiTro = "vai_tro";
    public const string ClaimHocVien = "hoc_vien_id";

    public bool LaHocSinh => VaiTro == VaiTroHocCode.HocSinh;
    public bool LaNguoiDay => VaiTro is VaiTroHocCode.ThayCo or VaiTroHocCode.QuanTri;

    public static NguoiDungHienTai? Tu(ClaimsPrincipal p)
    {
        if (p.Identity?.IsAuthenticated != true) return null;
        if (!Guid.TryParse(p.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return null;
        Guid? hv = Guid.TryParse(p.FindFirstValue(ClaimHocVien), out var h) ? h : null;
        return new(id, p.FindFirstValue(ClaimTypes.Name) ?? "", p.FindFirstValue(ClaimVaiTro) ?? "", hv);
    }

    public ClaimsPrincipal ThanhPrincipal()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, UserId.ToString()),
            new(ClaimTypes.Name, HoTen),
            new(ClaimVaiTro, VaiTro),
        };
        if (HocVienId is { } hv) claims.Add(new(ClaimHocVien, hv.ToString()));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "hoc-code"));
    }
}
