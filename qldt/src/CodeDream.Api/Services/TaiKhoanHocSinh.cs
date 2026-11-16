using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Tài khoản đăng nhập (vai trò hoc_sinh) cho học viên, dùng cho web học code.
/// Học viên vào trung tâm là có tài khoản ngay: tên đăng nhập là họ tên viết liền không dấu
/// (trùng thì thêm số), mật khẩu ban đầu 6 chữ số lưu trong hồ sơ để thầy cô đưa cho học sinh.
/// </summary>
public static class TaiKhoanHocSinh
{
    private const string Loi = "Không cấp được tài khoản học sinh";
    private const int DaiToiDa = 20; // nguoi_dung.so_dien_thoai varchar(20)

    /// <summary>Cấp tài khoản nếu học viên chưa có. <paramref name="hv"/> phải đang được theo dõi bởi <paramref name="db"/>.</summary>
    public static async Task Cap(AppDb db, HocVien hv)
    {
        if (hv.UserId is not null) return;
        var vt = await db.VaiTros.FirstOrDefaultAsync(v => v.Ma == Roles.HocSinh) ?? throw ApiException.ServerError(Loi);
        var taiKhoan = await TenChuaDung(db, hv.HoTen);
        var matKhau = MatKhauMoi();
        var user = new NguoiDung
        {
            Id = Guid.NewGuid(), HoTen = hv.HoTen, SoDienThoai = taiKhoan, Email = "",
            MatKhau = DbLoi.BamMatKhau(matKhau, _ => ApiException.ServerError(Loi)),
            TrangThai = UserStatus.Active, LuongMoiBuoi = 0m, VaiTros = [vt],
        };
        db.NguoiDungs.Add(user);
        hv.UserId = user.Id;
        hv.TaiKhoanHocCode = taiKhoan;
        hv.MatKhauHocCode = matKhau;
        hv.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError(Loi));
    }

    /// <summary>Cấp mật khẩu mới (học sinh quên mật khẩu). Chưa có tài khoản thì cấp luôn.</summary>
    public static async Task<HocVien> DatLaiMatKhau(AppDb db, Guid hocVienId)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(h => h.Id == hocVienId) ?? throw ApiException.NotFound("Không tìm thấy học viên");
        var user = hv.UserId is { } uid ? await db.NguoiDungs.FirstOrDefaultAsync(u => u.Id == uid) : null;
        if (user is null)
        {
            hv.UserId = null;
            await Cap(db, hv);
            return hv;
        }
        var matKhau = MatKhauMoi();
        user.MatKhau = DbLoi.BamMatKhau(matKhau, _ => ApiException.ServerError(Loi));
        user.UpdatedAt = Vn.Now;
        hv.TaiKhoanHocCode ??= string.IsNullOrEmpty(user.SoDienThoai) ? user.Email : user.SoDienThoai;
        hv.MatKhauHocCode = matKhau;
        hv.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không đặt lại được mật khẩu"));
        return hv;
    }

    /// <summary>
    /// Sửa tài khoản web học code từ form sửa học viên: đổi tên đăng nhập và/hoặc đặt mật khẩu mới.
    /// Chưa có tài khoản thì cấp trước rồi áp tên/mật khẩu được nhập. <paramref name="hv"/> phải đang được theo dõi.
    /// </summary>
    public static async Task Sua(AppDb db, HocVien hv, string? taiKhoan, string? matKhau)
    {
        taiKhoan = taiKhoan?.Trim().ToLowerInvariant();
        matKhau = string.IsNullOrWhiteSpace(matKhau) ? null : matKhau.Trim();
        if (taiKhoan is not null && !TenHopLe(taiKhoan))
            throw ApiException.BadRequest("Tên đăng nhập học code gồm 3–20 ký tự: chữ thường không dấu, số, dấu chấm hoặc gạch dưới");
        if (matKhau is not null && matKhau.Length < 6) throw ApiException.BadRequest("Mật khẩu học code phải có ít nhất 6 ký tự");

        var user = hv.UserId is { } uid ? await db.NguoiDungs.FirstOrDefaultAsync(u => u.Id == uid) : null;
        if (user is null)
        {
            hv.UserId = null;
            await Cap(db, hv);
            user = await db.NguoiDungs.FirstAsync(u => u.Id == hv.UserId);
        }
        var tenCu = string.IsNullOrEmpty(user.SoDienThoai) ? user.Email : user.SoDienThoai;
        if (taiKhoan is not null && taiKhoan != tenCu)
        {
            // Xét cả tài khoản đã xoá mềm vì cột số điện thoại (tên đăng nhập) là unique.
            if (await db.NguoiDungs.IgnoreQueryFilters().AnyAsync(u => u.Id != user.Id && (u.SoDienThoai == taiKhoan || u.Email == taiKhoan)))
                throw ApiException.BadRequest($"Tên đăng nhập \"{taiKhoan}\" đã có người dùng");
            user.SoDienThoai = taiKhoan;
            hv.TaiKhoanHocCode = taiKhoan;
        }
        if (matKhau is not null && matKhau != hv.MatKhauHocCode)
        {
            user.MatKhau = DbLoi.BamMatKhau(matKhau, _ => ApiException.ServerError(Loi));
            hv.MatKhauHocCode = matKhau;
        }
        user.HoTen = hv.HoTen;
        user.UpdatedAt = hv.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không lưu được tài khoản học code"));
    }

    private static bool TenHopLe(string s) =>
        s.Length is >= 3 and <= DaiToiDa && s.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_');

    /// <summary>Cấp cho mọi học viên chưa có tài khoản (học viên nhập trước khi có tính năng này). Trả về số tài khoản mới.</summary>
    public static async Task<int> CapBu(AppDb db)
    {
        var moi = 0;
        var ds = await db.HocViens.Where(h => h.UserId == null || h.TaiKhoanHocCode == null).OrderBy(h => h.CreatedAt).ToListAsync();
        foreach (var hv in ds)
        {
            var u = hv.UserId is { } uid ? await db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == uid) : null;
            if (u is not null)
            {
                // Đã có tài khoản từ trước: chỉ ghi lại tên đăng nhập để hiện trong danh sách (mật khẩu thì không biết).
                hv.TaiKhoanHocCode = string.IsNullOrEmpty(u.SoDienThoai) ? u.Email ?? "" : u.SoDienThoai;
                await db.Luu(_ => ApiException.ServerError(Loi));
                continue;
            }
            hv.UserId = null;
            await Cap(db, hv);
            moi++;
        }
        return moi;
    }

    private static async Task<string> TenChuaDung(AppDb db, string hoTen)
    {
        var goc = KhongDau(hoTen);
        if (goc.Length < 3) goc = "hocvien" + goc;
        if (goc.Length > DaiToiDa - 3) goc = goc[..(DaiToiDa - 3)];
        // Xét cả người dùng đã xóa mềm vì cột số điện thoại là unique.
        var daDung = (await db.NguoiDungs.IgnoreQueryFilters()
                .Where(u => u.SoDienThoai != null && u.SoDienThoai.StartsWith(goc))
                .Select(u => u.SoDienThoai!).ToListAsync())
            .ToHashSet();
        if (!daDung.Contains(goc)) return goc;
        for (var i = 2; ; i++)
            if (!daDung.Contains(goc + i)) return goc + i;
    }

    private static string MatKhauMoi() => RandomNumberGenerator.GetInt32(100000, 1000000).ToString(CultureInfo.InvariantCulture);

    /// <summary>"Nguyễn Văn Đạt" → "nguyenvandat".</summary>
    public static string KhongDau(string s)
    {
        var sb = new StringBuilder();
        foreach (var c in s.Normalize(NormalizationForm.FormD).ToLowerInvariant())
        {
            if (c is 'đ') sb.Append('d');
            else if (c is >= 'a' and <= 'z' or >= '0' and <= '9') sb.Append(c);
        }
        return sb.ToString();
    }
}
