using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Hồ sơ cá nhân & tài khoản ngân hàng: mỗi người tự xem/sửa của mình; admin xem ngân hàng của nhân viên.</summary>
public partial class HoSoService(AppDb db)
{
    /// <summary>Ảnh QR tối đa ~2 MB (data URL base64 dài hơn ~4/3).</summary>
    private const int QrToiDaKyTu = 2_800_000;

    public async Task<HoSoCuaToi> Lay(Guid userId)
    {
        var u = await db.NguoiDungs.AsNoTracking().Include(x => x.VaiTros).FirstOrDefaultAsync(x => x.Id == userId)
            ?? throw ApiException.NotFound("Không tìm thấy tài khoản");
        var coNganHang = CoNganHang(u);
        return new HoSoCuaToi
        {
            Id = u.Id, HoTen = u.HoTen, Email = u.Email, SoDienThoai = u.SoDienThoai, NgaySinh = u.NgaySinh,
            GioiTinh = u.GioiTinh, DiaChi = u.DiaChi, MaNhanVien = u.MaNhanVien, PhongBan = u.PhongBan, ChucVu = u.ChucVu,
            VaiTros = u.VaiTros.Gon()?.Select(v => v.Ten).ToList() ?? [],
            CoNganHang = coNganHang,
            NganHang = coNganHang ? u.NganHang : null,
            SoTaiKhoan = coNganHang ? u.SoTaiKhoan : null,
            ChuTaiKhoan = coNganHang ? u.ChuTaiKhoan : null,
            AnhQrNganHang = coNganHang ? await DocQr(u.Id) : null,
        };
    }

    public async Task<HoSoCuaToi> CapNhat(Guid userId, CapNhatHoSoInput input)
    {
        var u = await db.NguoiDungs.Include(x => x.VaiTros).FirstOrDefaultAsync(x => x.Id == userId)
            ?? throw ApiException.NotFound("Không tìm thấy tài khoản");

        var hoTen = input.HoTen.Trim();
        if (hoTen.Length == 0) throw ApiException.BadRequest("Họ và tên không được để trống");

        // Số điện thoại cũng là tài khoản đăng nhập: không cho trùng người khác, không cho xoá trắng nếu đang dùng.
        // Không đổi thì giữ nguyên chuỗi cũ (dữ liệu cũ có thể có dấu cách) để không làm hỏng tài khoản đăng nhập.
        var sdt = string.IsNullOrWhiteSpace(input.SoDienThoai) ? null
            : input.SoDienThoai.Trim() == u.SoDienThoai ? u.SoDienThoai
            : Regex.Replace(input.SoDienThoai, @"[\s.\-]", "");
        if (sdt is not null && sdt != u.SoDienThoai && !SoDienThoaiRe().IsMatch(sdt)) throw ApiException.BadRequest("Số điện thoại không hợp lệ");
        if (sdt is null && !string.IsNullOrEmpty(u.SoDienThoai) && string.IsNullOrEmpty(u.Email))
            throw ApiException.BadRequest("Tài khoản đăng nhập bằng số điện thoại, không thể để trống");
        // Tài khoản quản trị gốc: khởi động lại API mà không thấy ADMIN_PHONE sẽ tạo thêm admin mặc định, nên giữ nguyên.
        if (sdt != u.SoDienThoai && u.SoDienThoai == SdtAdminGoc)
            throw ApiException.BadRequest($"Tài khoản quản trị gốc đăng nhập bằng \"{SdtAdminGoc}\", không đổi được số điện thoại ở đây");
        // Tính cả tài khoản đã xoá mềm vì chỉ mục duy nhất của số điện thoại bao gồm chúng.
        if (sdt is not null && sdt != u.SoDienThoai
            && await db.NguoiDungs.IgnoreQueryFilters().AnyAsync(x => x.Id != u.Id && (x.SoDienThoai == sdt || x.Email == sdt)))
            throw ApiException.BadRequest("Số điện thoại đã được tài khoản khác sử dụng");

        if (input.GioiTinh is { Length: > 0 } gt && !GioiTinhMa.HopLe(gt)) throw ApiException.BadRequest("Giới tính không hợp lệ");
        if (input.NgaySinh is { } ns && (ns > Vn.Now || ns.Year < 1900)) throw ApiException.BadRequest("Ngày sinh không hợp lệ");

        u.HoTen = hoTen;
        u.SoDienThoai = sdt;
        u.NgaySinh = input.NgaySinh;
        u.GioiTinh = string.IsNullOrEmpty(input.GioiTinh) ? null : input.GioiTinh;
        u.DiaChi = Gon(input.DiaChi);

        if (CoNganHang(u))
        {
            var stk = string.IsNullOrWhiteSpace(input.SoTaiKhoan) ? null : Regex.Replace(input.SoTaiKhoan, @"\s", "");
            if (stk is not null && !SoTaiKhoanRe().IsMatch(stk)) throw ApiException.BadRequest("Số tài khoản chỉ gồm 6–20 chữ số");
            u.NganHang = Gon(input.NganHang);
            u.SoTaiKhoan = stk;
            u.ChuTaiKhoan = Gon(input.ChuTaiKhoan) is { } chu ? InHoaKhongDau(chu) : null;
            if (input.AnhQrNganHang is not null)
            {
                var qr = await db.AnhQrNganHangs.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.NguoiDungId == u.Id);
                if (input.AnhQrNganHang == "")
                {
                    // Xoá mềm vẫn giữ dòng: xoá luôn nội dung ảnh.
                    if (qr is not null) { qr.DuLieu = ""; db.AnhQrNganHangs.Remove(qr); }
                }
                else
                {
                    var duLieu = KiemTraAnhQr(input.AnhQrNganHang);
                    if (qr is null) db.AnhQrNganHangs.Add(new AnhQrNganHang { NguoiDungId = u.Id, DuLieu = duLieu });
                    else { qr.DuLieu = duLieu; qr.DeletedAt = null; }
                }
            }
        }

        await db.Luu(_ => ApiException.ServerError("Không lưu được hồ sơ"));
        return await Lay(userId);
    }

    /// <summary>Admin xem tài khoản ngân hàng của nhân viên để chuyển lương.</summary>
    public async Task<NganHangNhanVien> NganHangCua(Guid id)
    {
        var u = await db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy người dùng");
        return new NganHangNhanVien { NganHang = u.NganHang, SoTaiKhoan = u.SoTaiKhoan, ChuTaiKhoan = u.ChuTaiKhoan, AnhQrNganHang = await DocQr(u.Id) };
    }

    private Task<string?> DocQr(Guid userId) =>
        db.AnhQrNganHangs.AsNoTracking().Where(x => x.NguoiDungId == userId).Select(x => (string?)x.DuLieu).FirstOrDefaultAsync();

    private static string SdtAdminGoc =>
        Environment.GetEnvironmentVariable("ADMIN_PHONE") is { Length: > 0 } p ? p : "admin";

    /// <summary>Phụ huynh/học sinh không nhận tiền từ trung tâm nên không có phần ngân hàng.</summary>
    private static bool CoNganHang(NguoiDung u) =>
        u.VaiTros?.Any(v => v.Ma is not (Roles.PhuHuynh or Roles.HocSinh)) == true;

    private static string? Gon(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    /// <summary>"Đỗ Tuấn Sơn" → "DO TUAN SON" (tên chủ tài khoản như trên thẻ ngân hàng).</summary>
    public static string InHoaKhongDau(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        var kq = sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToUpperInvariant();
        return Regex.Replace(kq, @"\s+", " ").Trim();
    }

    /// <summary>Chỉ nhận ảnh png/jpeg/webp dạng data URL base64, kiểm tra cả chữ ký file để không nhận nội dung giả.</summary>
    private static string KiemTraAnhQr(string dataUrl)
    {
        if (dataUrl.Length > QrToiDaKyTu) throw ApiException.BadRequest("Ảnh QR quá lớn (tối đa 2 MB)");
        var m = DataUrlRe().Match(dataUrl);
        if (!m.Success) throw ApiException.BadRequest("Ảnh QR phải là file PNG, JPG hoặc WEBP");
        byte[] bytes;
        try { bytes = Convert.FromBase64String(m.Groups[2].Value); }
        catch (FormatException) { throw ApiException.BadRequest("Ảnh QR bị lỗi, hãy chọn lại"); }
        var dung = m.Groups[1].Value switch
        {
            "png" => bytes is [0x89, 0x50, 0x4E, 0x47, ..],
            "jpeg" or "jpg" => bytes is [0xFF, 0xD8, 0xFF, ..],
            "webp" => bytes.Length > 12 && bytes[..4].SequenceEqual("RIFF"u8.ToArray()) && bytes[8..12].SequenceEqual("WEBP"u8.ToArray()),
            _ => false,
        };
        if (!dung) throw ApiException.BadRequest("Ảnh QR bị lỗi hoặc không đúng định dạng");
        return dataUrl;
    }

    [GeneratedRegex(@"^\+?\d{8,15}$")]
    private static partial Regex SoDienThoaiRe();

    [GeneratedRegex(@"^\d{6,20}$")]
    private static partial Regex SoTaiKhoanRe();

    [GeneratedRegex(@"^data:image/(png|jpeg|jpg|webp);base64,([A-Za-z0-9+/=]+)$")]
    private static partial Regex DataUrlRe();
}
