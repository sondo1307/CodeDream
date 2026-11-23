using System.Security.Claims;

namespace CodeDream.HocOnline.DangNhap;

public static class VaiTro
{
    public const string HocSinh = "hoc-sinh";
    public const string ThayCo = "thay-co";    // giáo viên, trợ giảng, quản lý lớp
    public const string QuanTri = "quan-tri";  // admin QLĐT: vào mọi lớp online đang mở

    /// <summary>Đổi vai trò QLĐT sang vai trò lớp online; null = tài khoản không dùng ở đây (phụ huynh, sale...).</summary>
    public static string? TuQldt(IReadOnlyList<string> vaiTroQldt) =>
        vaiTroQldt.Contains("admin") ? QuanTri
        : vaiTroQldt.Any(v => v is "giao_vien" or "tro_giang" or "quan_ly") ? ThayCo
        : vaiTroQldt.Contains("hoc_sinh") ? HocSinh
        : null;
}

/// <summary>Người đang đăng nhập, đọc từ cookie.</summary>
public sealed record NguoiDung(Guid UserId, string HoTen, string VaiTro, Guid? HocVienId)
{
    public const string ClaimId = "sub";
    public const string ClaimTen = "name";
    public const string ClaimVaiTro = "vai_tro";
    public const string ClaimHocVien = "hoc_vien_id";

    public bool LaHocSinh => VaiTro == DangNhap.VaiTro.HocSinh;
    public bool LaNguoiDay => VaiTro is DangNhap.VaiTro.ThayCo or DangNhap.VaiTro.QuanTri;

    /// <summary>Danh tính LiveKit, cố định giữa các lần vào lớp.</summary>
    public string DanhTinh => LaHocSinh ? DanhTinhHocSinh(HocVienId ?? Guid.Empty) : DanhTinhNguoiDay(UserId);

    public static string DanhTinhHocSinh(Guid hocVienId) => $"hv-{hocVienId:N}";
    public static string DanhTinhNguoiDay(Guid userId) => $"gv-{userId:N}";

    public static NguoiDung? Tu(ClaimsPrincipal p)
    {
        if (p.Identity?.IsAuthenticated != true) return null;
        if (!Guid.TryParse(p.FindFirstValue(ClaimId), out var id)) return null;
        Guid? hv = Guid.TryParse(p.FindFirstValue(ClaimHocVien), out var h) ? h : null;
        var nd = new NguoiDung(id, p.FindFirstValue(ClaimTen) ?? "", p.FindFirstValue(ClaimVaiTro) ?? "", hv);
        if (!nd.LaHocSinh && !nd.LaNguoiDay) return null;
        return nd.LaHocSinh && hv is null ? null : nd;
    }

    public ClaimsPrincipal ThanhPrincipal(string scheme)
    {
        var claims = new List<Claim> { new(ClaimId, UserId.ToString()), new(ClaimTen, HoTen), new(ClaimVaiTro, VaiTro) };
        if (HocVienId is { } hv) claims.Add(new(ClaimHocVien, hv.ToString()));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, scheme, ClaimTen, ClaimVaiTro));
    }
}
