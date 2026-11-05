using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class KhoaHocService(AppDb db)
{
    public async Task<KhoaHoc> Tao(TaoKhoaHocInput input)
    {
        var kh = new KhoaHoc
        {
            Ten = input.Ten, Mon = input.Mon, CapDo = input.CapDo,
            SoBuoi = input.SoBuoi, HocPhi = input.HocPhi, MoTa = input.MoTa, KichHoat = true, Mau = MauHopLe(input.Mau),
        };
        db.KhoaHocs.Add(kh);
        await db.SaveChangesAsync();
        return kh;
    }

    public async Task<KhoaHoc> LayTheoId(Guid id) =>
        await db.KhoaHocs.AsNoTracking().Include(x => x.LopHocs).FirstOrDefaultAsync(x => x.Id == id)
        ?? throw ApiException.NotFound("Không tìm thấy khóa học");

    public async Task<(List<KhoaHoc> Ds, long Tong)> DanhSach(string tuKhoa, PhanTrang p)
    {
        var q = db.KhoaHocs.AsNoTracking();
        if (tuKhoa != "")
        {
            var kw = $"%{tuKhoa}%";
            q = q.Where(x => EF.Functions.ILike(x.Ten, kw) || EF.Functions.ILike(x.Mon!, kw));
        }
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        return (ds, tong);
    }

    public async Task<KhoaHoc> CapNhat(Guid id, CapNhatKhoaHocInput input)
    {
        var kh = await db.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy khóa học");
        if (input.Ten is not null) kh.Ten = input.Ten;
        if (input.Mon is not null) kh.Mon = input.Mon;
        if (input.CapDo is not null) kh.CapDo = input.CapDo;
        if (input.SoBuoi is not null) kh.SoBuoi = input.SoBuoi.Value;
        if (input.HocPhi is not null) kh.HocPhi = input.HocPhi.Value;
        if (input.MoTa is not null) kh.MoTa = input.MoTa;
        if (input.KichHoat is not null) kh.KichHoat = input.KichHoat;
        if (input.Mau is not null) kh.Mau = MauHopLe(input.Mau);
        await db.SaveChangesAsync();
        return await LayTheoId(id);
    }

    private static string? MauHopLe(string? mau)
    {
        if (string.IsNullOrEmpty(mau)) return null;
        return System.Text.RegularExpressions.Regex.IsMatch(mau, "^#[0-9a-fA-F]{6}$")
            ? mau.ToLowerInvariant()
            : throw ApiException.BadRequest("Màu không hợp lệ (dạng #RRGGBB)");
    }

    public async Task Xoa(Guid id)
    {
        var kh = await db.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy khóa học");
        db.KhoaHocs.Remove(kh);
        await db.SaveChangesAsync();
    }
}
