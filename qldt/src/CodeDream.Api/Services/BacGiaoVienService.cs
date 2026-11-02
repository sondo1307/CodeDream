using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class BacGiaoVienService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy bậc giáo viên";
    private const string TrungTen = "Tên bậc đã tồn tại";

    public async Task<List<BacGiaoVienChiTiet>> DanhSach() =>
        (await db.BacGiaoViens.AsNoTracking()
            .Select(b => new BacGiaoVienChiTiet
            {
                Id = b.Id, Ten = b.Ten, DonGia = b.DonGia, DonVi = b.DonVi,
                SoGiaoVien = db.NguoiDungs.Count(u => u.BacGiaoVienId == b.Id),
            }).ToListAsync())
        .OrderBy(b => b.Ten).ToList();

    public async Task<BacGiaoVien> Tao(LuuBacGiaoVienInput input)
    {
        var b = new BacGiaoVien();
        await Gan(b, input, null);
        db.BacGiaoViens.Add(b);
        await db.Luu(_ => ApiException.BadRequest(TrungTen));
        return b;
    }

    public async Task<BacGiaoVien> CapNhat(Guid id, LuuBacGiaoVienInput input)
    {
        var b = await db.BacGiaoViens.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await Gan(b, input, id);
        await db.Luu(_ => ApiException.BadRequest(TrungTen));
        return b;
    }

    /// <summary>Xóa mềm bậc và bỏ gán khỏi các giáo viên đang thuộc bậc đó.</summary>
    public async Task Xoa(Guid id)
    {
        var b = await db.BacGiaoViens.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await using var tx = await db.Database.BeginTransactionAsync();
        var now = Vn.Now;
        await db.NguoiDungs.Where(u => u.BacGiaoVienId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.BacGiaoVienId, (Guid?)null).SetProperty(u => u.UpdatedAt, now));
        db.BacGiaoViens.Remove(b);
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
        await tx.CommitAsync();
    }

    private async Task Gan(BacGiaoVien b, LuuBacGiaoVienInput input, Guid? boQua)
    {
        var ten = input.Ten?.Trim() ?? "";
        if (ten == "") throw ApiException.BadRequest("Tên bậc là bắt buộc");
        if (input.DonGia is < 0 or > 9_999_999_999m) throw ApiException.BadRequest("Đơn giá không hợp lệ");
        if (!DonViLuong.HopLe(input.DonVi)) throw ApiException.BadRequest("Đơn vị tính lương không hợp lệ");
        if (await db.BacGiaoViens.AnyAsync(x => x.Ten == ten && x.Id != boQua)) throw ApiException.BadRequest(TrungTen);
        b.Ten = ten;
        b.DonGia = input.DonGia;
        b.DonVi = input.DonVi;
    }
}
