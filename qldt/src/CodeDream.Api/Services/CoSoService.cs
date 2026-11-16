using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class CoSoService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy cơ sở";
    private const string TrungMa = "Mã cơ sở đã tồn tại";

    public Task<List<CoSo>> DanhSach() => db.CoSos.AsNoTracking().OrderBy(c => c.Ten).ToListAsync();

    public async Task<CoSo> Tao(TaoCoSoInput input)
    {
        var cs = new CoSo { Ma = BatBuoc(input.Ma, "Mã cơ sở"), Ten = BatBuoc(input.Ten, "Tên cơ sở"), KichHoat = input.KichHoat ?? true };
        await KiemTraTrung(cs.Ma, null);
        db.CoSos.Add(cs);
        await db.Luu(_ => ApiException.BadRequest(TrungMa));
        return cs;
    }

    public async Task<CoSo> CapNhat(Guid id, CapNhatCoSoInput input)
    {
        var cs = await db.CoSos.FirstOrDefaultAsync(c => c.Id == id) ?? throw ApiException.NotFound(KhongThay);
        if (input.Ma is not null)
        {
            cs.Ma = BatBuoc(input.Ma, "Mã cơ sở");
            await KiemTraTrung(cs.Ma, id);
        }
        if (input.Ten is not null) cs.Ten = BatBuoc(input.Ten, "Tên cơ sở");
        if (input.KichHoat is not null) cs.KichHoat = input.KichHoat;
        await db.Luu(_ => ApiException.BadRequest(TrungMa));
        return cs;
    }

    /// <summary>Xóa mềm cơ sở và bỏ gán khỏi các lớp đang thuộc cơ sở đó (các lớp này tính vào "Khác").</summary>
    public async Task Xoa(Guid id)
    {
        var cs = await db.CoSos.FirstOrDefaultAsync(c => c.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await using var tx = await db.Database.BeginTransactionAsync();
        // Cập nhật qua change tracker để từng lớp bị bỏ cơ sở có trong nhật ký (gộp vào thao tác "Xoá cơ sở").
        foreach (var l in await db.LopHocs.Where(l => l.CoSoId == id).ToListAsync()) l.CoSoId = null;
        db.CoSos.Remove(cs);
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
        await tx.CommitAsync();
    }

    private static string BatBuoc(string s, string ten) =>
        string.IsNullOrWhiteSpace(s) ? throw ApiException.BadRequest($"{ten} là bắt buộc") : s.Trim();

    private async Task KiemTraTrung(string ma, Guid? boQua)
    {
        if (await db.CoSos.AnyAsync(c => c.Ma == ma && c.Id != boQua)) throw ApiException.BadRequest(TrungMa);
    }
}
