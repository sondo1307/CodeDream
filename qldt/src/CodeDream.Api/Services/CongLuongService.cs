using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Khoản cộng lương (thưởng / phụ cấp / điều chỉnh tăng) theo tháng — Chi &amp; Thu → Lương giáo viên → Chi lương.
/// Lương thực nhận = lương theo buổi + Σ khoản cộng − Σ khoản trừ (<see cref="LuongService.BaoCaoThang"/>), nên mã QR trả lương,
/// tổng chi lương và Lương của tôi tự có khoản cộng. Chỉ Admin (cùng quyền với bảng lương / trả lương).
/// </summary>
public class CongLuongService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy khoản cộng lương";

    public static void KiemQuyen(NguoiDung nguoi)
    {
        if (!nguoi.CoVaiTro(Roles.Admin)) throw ApiException.Forbidden("Bạn không có quyền sửa lương");
    }

    public async Task<List<KhoanCongItem>> DanhSach(NguoiDung nguoi, string? thangVao, string nguoiDungId)
    {
        KiemQuyen(nguoi);
        var thang = TraLuongService.ChuanThang(thangVao);
        var q = db.KhoanCongLuongs.AsNoTracking().Where(x => x.Thang == thang);
        if (nguoiDungId != "")
        {
            if (!Guid.TryParse(nguoiDungId, out var id)) throw ApiException.BadRequest("nguoi_dung_id không hợp lệ");
            q = q.Where(x => x.NguoiDungId == id);
        }
        return await Xuat(db, await q.OrderBy(x => x.CreatedAt).ToListAsync());
    }

    public async Task<KhoanCongItem> Them(NguoiDung nguoi, LuuKhoanCongInput input)
    {
        KiemQuyen(nguoi);
        if (!Guid.TryParse(input.NguoiDungId, out var nguoiId)) throw ApiException.BadRequest("Vui lòng chọn giáo viên");
        if (!await db.NguoiDungs.AnyAsync(u => u.Id == nguoiId && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)))
            throw ApiException.BadRequest("Người này không phải giáo viên hoặc trợ giảng");
        var k = new KhoanCongLuong { NguoiDungId = nguoiId, Thang = TraLuongService.ChuanThang(input.Thang), NguoiTaoId = nguoi.Id };
        Gan(k, input);
        db.KhoanCongLuongs.Add(k);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat(db, [k]))[0];
    }

    /// <summary>Sửa loại / lý do / số tiền (không đổi người, tháng).</summary>
    public async Task<KhoanCongItem> Sua(NguoiDung nguoi, Guid id, LuuKhoanCongInput input)
    {
        KiemQuyen(nguoi);
        var k = await db.KhoanCongLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        Gan(k, input);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat(db, [k]))[0];
    }

    /// <summary>Xoá mềm (còn trong nhật ký).</summary>
    public async Task Xoa(NguoiDung nguoi, Guid id)
    {
        KiemQuyen(nguoi);
        var k = await db.KhoanCongLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        db.KhoanCongLuongs.Remove(k);
        await db.Luu(ApiException.BadRequest);
    }

    private static void Gan(KhoanCongLuong k, LuuKhoanCongInput input)
    {
        var loai = string.IsNullOrWhiteSpace(input.Loai) ? LoaiKhoanCong.Thuong : input.Loai.Trim();
        if (!LoaiKhoanCong.HopLe(loai)) throw ApiException.BadRequest("Loại khoản cộng không hợp lệ");
        var lyDo = input.LyDo?.Trim() ?? "";
        if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
        if (lyDo.Length > 500) throw ApiException.BadRequest("Lý do tối đa 500 ký tự");
        var soTien = decimal.Round(input.SoTien, 0, MidpointRounding.AwayFromZero);
        if (soTien <= 0) throw ApiException.BadRequest("Số tiền phải lớn hơn 0");
        DbExtensions.KiemTraTien(soTien);
        (k.Loai, k.LyDo, k.SoTien) = (loai, lyDo, soTien);
    }

    /// <summary>Đổi khoản cộng sang <see cref="KhoanCongItem"/> (tên người nhận, người tạo).</summary>
    public static async Task<List<KhoanCongItem>> Xuat(AppDb db, List<KhoanCongLuong> ds)
    {
        if (ds.Count == 0) return [];
        var ids = ds.Select(x => x.NguoiDungId).Concat(ds.Select(x => x.NguoiTaoId).OfType<Guid>()).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return ds.Select(x => new KhoanCongItem
        {
            Id = x.Id, NguoiDungId = x.NguoiDungId, HoTen = ten.GetValueOrDefault(x.NguoiDungId) ?? "", Thang = x.Thang,
            Loai = x.Loai, TenLoai = LoaiKhoanCong.Ten(x.Loai), LyDo = x.LyDo, SoTien = x.SoTien,
            NguoiTao = x.NguoiTaoId is { } t ? ten.GetValueOrDefault(t) : null, CreatedAt = x.CreatedAt,
        }).ToList();
    }
}
