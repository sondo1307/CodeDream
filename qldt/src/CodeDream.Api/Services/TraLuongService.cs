using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Services;

/// <summary>
/// Trả lương tháng cho nhân viên (Chi &amp; Thu → Lương giáo viên → nút "Thanh toán"): dựng mã VietQR tới tài khoản ngân hàng
/// của chính người nhận với số tiền = lương thực nhận (sau trừ) và nội dung "Thanh toan luong Thang MM/YYYY" điền sẵn;
/// người trả chuyển xong bấm "Đã thanh toán" để ghi nhận (mỗi người mỗi tháng một lần, huỷ được).
/// Chỉ Admin (cùng quyền với bảng lương) — số tài khoản không lộ cho ai khác.
/// </summary>
public class TraLuongService(AppDb db, LuongService luong)
{
    /// <summary>Chỉ người xem được bảng lương (Admin) mới thấy tài khoản ngân hàng / mã QR và ghi nhận trả lương.</summary>
    public static void KiemQuyen(NguoiDung nguoi)
    {
        if (!nguoi.CoVaiTro(Roles.Admin)) throw ApiException.Forbidden("Bạn không có quyền trả lương");
    }

    /// <summary>"yyyy-MM" hợp lệ, ngược lại 400 (không lặng lẽ đổi sang tháng này như báo cáo, vì đây là thao tác ghi tiền).</summary>
    public static string ChuanThang(string? thang)
    {
        if (!DateTime.TryParseExact(thang?.Trim(), "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            throw ApiException.BadRequest("Tháng không hợp lệ (yyyy-MM)");
        return t.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    }

    /// <summary>"2026-11" → "11/2026".</summary>
    private static string ThangNam(string thang) => $"{thang[5..]}/{thang[..4]}";

    /// <summary>Nội dung chuyển khoản trong mã QR (không dấu vì ngân hàng hay bỏ dấu).</summary>
    public static string NoiDungChuyenKhoan(string thang) => $"Thanh toan luong Thang {ThangNam(thang)}";

    /// <summary>Nội dung hiện trên giao diện.</summary>
    public static string NoiDungHienThi(string thang) => $"Thanh toán lương Tháng {ThangNam(thang)}";

    /// <summary>Số tiền phải chuyển: lương thực nhận làm tròn đồng; âm/không → 0 (không có gì để trả).</summary>
    public static decimal SoTienTra(double luongThucNhan) =>
        luongThucNhan <= 0 || double.IsNaN(luongThucNhan) ? 0 : Math.Round((decimal)luongThucNhan, 0, MidpointRounding.AwayFromZero);

    public static TraLuongItem Xuat(TraLuong t) => new()
    {
        Id = t.Id, Thang = t.Thang, SoTien = t.SoTien, TenNguoiTra = t.TenNguoiTra, NgayTra = t.NgayTra, NoiDung = t.NoiDung,
        NganHang = t.NganHang, SoTaiKhoan = t.SoTaiKhoan, ChuTaiKhoan = t.ChuTaiKhoan,
    };

    private Task<TraLuong?> BanGhi(Guid nguoiDungId, string thang) =>
        db.TraLuongs.OrderBy(x => x.CreatedAt).FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId && x.Thang == thang);

    /// <summary>Lương thực nhận hiện tại của một người trong tháng (0 khi không có dòng lương).</summary>
    private async Task<decimal> LuongHienTai(Guid id, string thang)
    {
        var (tu, den) = KhoangThang(thang);
        return SoTienTra((await luong.LuongMotNguoi(id, tu, den))?.Luong ?? 0);
    }

    /// <summary>Gắn trạng thái đã trả vào bảng lương tháng.</summary>
    public async Task GanTrangThai(List<LuongNhanVien>? ds, string thang)
    {
        if (ds is null || ds.Count == 0) return;
        var tra = await db.TraLuongs.AsNoTracking().Where(x => x.Thang == thang).ToListAsync();
        var theoNguoi = tra.GroupBy(x => x.NguoiDungId.ToString()).ToDictionary(g => g.Key, g => g.OrderBy(x => x.CreatedAt).First());
        foreach (var n in ds) n.DaTra = theoNguoi.TryGetValue(n.NguoiDungId, out var t) ? Xuat(t) : null;
    }

    /// <summary>Tổng đã chuyển trả lương trong tháng (mọi nhân viên).</summary>
    public static async Task<decimal> TongDaTra(AppDb db, string thang) =>
        await db.TraLuongs.Where(x => x.Thang == thang).SumAsync(x => (decimal?)x.SoTien) ?? 0;

    /// <summary>
    /// Thông tin chuyển khoản trả lương tháng cho một người: tài khoản của chính họ, số tiền = lương thực nhận, nội dung điền sẵn,
    /// ảnh mã VietQR. Không dựng được mã (thiếu số TK, không nhận ra ngân hàng, lương 0) thì nêu lý do và gửi ảnh QR tĩnh họ tải lên (nếu có).
    /// Đã trả rồi thì chỉ trả về bản ghi đã trả (không dựng mã nữa để không trả hai lần).
    /// </summary>
    public async Task<ThongTinTraLuong> ThongTin(NguoiDung nguoi, Guid id, string? thangVao)
    {
        KiemQuyen(nguoi);
        var thang = ChuanThang(thangVao);
        var u = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy nhân viên");
        var kq = new ThongTinTraLuong
        {
            NguoiDungId = u.Id.ToString(), HoTen = u.HoTen, Thang = thang,
            NoiDung = NoiDungChuyenKhoan(thang), NoiDungHienThi = NoiDungHienThi(thang),
            NganHang = u.NganHang, SoTaiKhoan = u.SoTaiKhoan, ChuTaiKhoan = u.ChuTaiKhoan,
        };
        var nh = VietQr.TimNganHang(u.NganHang);
        kq.TenNganHang = nh?.Ten;
        kq.MaBin = nh?.Bin;

        if (await BanGhi(u.Id, thang) is { } daTra)
        {
            kq.DaTra = Xuat(daTra);
            kq.SoTien = daTra.SoTien;
            return kq;
        }

        kq.SoTien = await LuongHienTai(u.Id, thang);
        kq.LyDoKhongQr =
            kq.SoTien <= 0 ? "Lương thực nhận tháng này bằng 0 — không có gì để chuyển."
            : string.IsNullOrWhiteSpace(u.SoTaiKhoan) ? "Giáo viên chưa điền số tài khoản ở Hồ sơ."
            : string.IsNullOrWhiteSpace(u.NganHang) ? "Giáo viên chưa điền tên ngân hàng ở Hồ sơ."
            : nh is null ? $"Không nhận ra ngân hàng \"{u.NganHang}\" để dựng mã VietQR — chuyển tay theo thông tin bên dưới."
            : null;
        if (kq.LyDoKhongQr is null)
        {
            try
            {
                kq.MaQr = VietQr.TaoChuoi(nh!.Bin, u.SoTaiKhoan!, kq.SoTien, kq.NoiDung);
                kq.AnhQr = VietQr.AnhPng(kq.MaQr);
            }
            catch (ArgumentException e)
            {
                kq.MaQr = null;
                kq.LyDoKhongQr = $"Không dựng được mã VietQR: {e.Message.Split(" (Parameter")[0]}.";
            }
        }
        if (kq.AnhQr is null && kq.SoTien > 0)
            kq.AnhQrNganHang = await db.AnhQrNganHangs.AsNoTracking().Where(x => x.NguoiDungId == u.Id).Select(x => x.DuLieu).FirstOrDefaultAsync();
        return kq;
    }

    /// <summary>
    /// Ghi nhận đã trả lương tháng với SỐ TIỀN THỰC ĐÃ CHUYỂN (input.SoTien — số trên mã QR người trả đã dùng).
    /// Lương đổi sau khi mở mã (số đã chuyển khác lương hiện tại) → 412 nhắc KHÔNG chuyển lại; gửi lại với ChapNhanLech
    /// thì ghi nhận số đã chuyển, dòng lương hiện "lệch" để bù phần chênh. Đã trả rồi → 409 (không trả hai lần).
    /// </summary>
    public async Task<TraLuongItem> DanhDau(NguoiDung nguoi, Guid id, DanhDauTraLuongInput input)
    {
        KiemQuyen(nguoi);
        var thang = ChuanThang(input.Thang);
        var u = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy nhân viên");
        if (await BanGhi(id, thang) is { } cu)
            throw ApiException.Conflict($"Lương tháng {ThangNam(thang)} của {u.HoTen} đã được đánh dấu trả lúc {cu.NgayTra.ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture)} ({cu.TenNguoiTra}).");
        var daChuyen = Math.Round(input.SoTien, 0, MidpointRounding.AwayFromZero);
        if (daChuyen <= 0) throw ApiException.BadRequest("Số tiền đã chuyển phải lớn hơn 0.");
        var luongNay = await LuongHienTai(id, thang);
        if (daChuyen != luongNay && !input.ChapNhanLech)
            throw new ApiException(StatusCodes.Status412PreconditionFailed,
                $"Lương tháng này vừa đổi thành {FormatTien((double)luongNay)}₫ (khác {FormatTien((double)daChuyen)}₫ trên mã QR). " +
                "Nếu đã chuyển theo mã cũ thì ĐỪNG chuyển lại — xác nhận để ghi nhận số đã chuyển, phần chênh bù sau.");
        var soTien = daChuyen;

        var t = new TraLuong
        {
            NguoiDungId = id, Thang = thang, SoTien = soTien, NguoiTraId = nguoi.Id, TenNguoiTra = nguoi.HoTen, NgayTra = Vn.Now,
            NoiDung = NoiDungChuyenKhoan(thang), NganHang = u.NganHang, SoTaiKhoan = u.SoTaiKhoan, ChuTaiKhoan = u.ChuTaiKhoan,
        };
        db.TraLuongs.Add(t);
        // Chỉ mục duy nhất (người, tháng) còn sống chặn hai người bấm cùng lúc.
        await db.Luu(_ => ApiException.Conflict("Lương tháng này vừa được đánh dấu trả — tải lại bảng lương."));
        return Xuat(t);
    }

    /// <summary>Huỷ đánh dấu đã trả (xoá mềm, còn trong nhật ký) — vd bấm nhầm hoặc chuyển khoản không thành công.</summary>
    public async Task Huy(NguoiDung nguoi, Guid id, string? thangVao)
    {
        KiemQuyen(nguoi);
        var thang = ChuanThang(thangVao);
        var t = await BanGhi(id, thang) ?? throw ApiException.NotFound("Tháng này chưa được đánh dấu đã trả lương");
        db.TraLuongs.Remove(t);
        await db.SaveChangesAsync();
    }
}
