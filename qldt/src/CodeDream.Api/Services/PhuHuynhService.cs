using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class PhuHuynhService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy phụ huynh";

    /// <summary>Tạo phụ huynh, tùy chọn tạo tài khoản đăng nhập + liên kết con.</summary>
    public async Task<PhuHuynh> Tao(TaoPhuHuynhInput input)
    {
        static ApiException Loi(string m) => ApiException.ServerError("Không tạo được phụ huynh: " + m);
        var ph = new PhuHuynh
        {
            Id = Guid.NewGuid(), HoTen = input.HoTen, SoDienThoai = input.SoDienThoai,
            Email = input.Email ?? "", QuanHe = input.QuanHe ?? "",
        };

        await using var tx = await db.Database.BeginTransactionAsync();
        if (input.TaoTaiKhoan)
        {
            if (string.IsNullOrEmpty(input.MatKhau)) throw Loi("cần mật khẩu để tạo tài khoản phụ huynh");
            if (await db.NguoiDungs.AnyAsync(u => u.SoDienThoai == input.SoDienThoai))
                throw ApiException.BadRequest("số điện thoại đã được sử dụng");
            var vt = await db.VaiTros.OrderBy(v => v.Id).FirstOrDefaultAsync(v => v.Ma == Roles.PhuHuynh)
                ?? throw Loi("record not found");
            var user = new NguoiDung
            {
                Id = Guid.NewGuid(), HoTen = input.HoTen, SoDienThoai = input.SoDienThoai, Email = input.Email ?? "",
                MatKhau = DbLoi.BamMatKhau(input.MatKhau, Loi), TrangThai = UserStatus.Active, LuongMoiBuoi = 0m, VaiTros = [vt],
            };
            db.NguoiDungs.Add(user);
            await db.Luu(Loi);
            ph.UserId = user.Id;
        }

        db.PhuHuynhs.Add(ph);
        await db.Luu(Loi);

        if (input.HocVienIds is { Count: > 0 })
        {
            var ids = DbLoi.ParseUuids(input.HocVienIds);
            ph.HocViens = await db.HocViens.Where(h => ids.Contains(h.Id)).ToListAsync();
            ph.UpdatedAt = Vn.Now;
            await db.Luu(Loi);
        }
        await tx.CommitAsync();
        return await LayTheoId(ph.Id);
    }

    public async Task<PhuHuynh> LayTheoId(Guid id)
    {
        var ph = await db.PhuHuynhs.AsNoTracking().Include(x => x.HocViens).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        Gon(ph);
        return ph;
    }

    public async Task<(List<PhuHuynh> Ds, long Tong)> DanhSach(string tuKhoa, PhanTrang p)
    {
        var q = db.PhuHuynhs.AsNoTracking();
        if (tuKhoa != "")
        {
            var kw = $"%{tuKhoa}%";
            q = q.Where(x => EF.Functions.ILike(x.HoTen, kw) || EF.Functions.ILike(x.SoDienThoai!, kw));
        }
        var tong = await q.LongCountAsync();
        var ds = await q.Include(x => x.HocViens).OrderByDescending(x => x.CreatedAt)
            .Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        ds.ForEach(Gon);
        return (ds, tong);
    }

    public async Task<PhuHuynh> CapNhat(Guid id, CapNhatPhuHuynhInput input)
    {
        var ph = await db.PhuHuynhs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        if (input.HoTen is not null) ph.HoTen = input.HoTen;
        if (input.SoDienThoai is not null) ph.SoDienThoai = input.SoDienThoai;
        if (input.Email is not null) ph.Email = input.Email;
        if (input.QuanHe is not null) ph.QuanHe = input.QuanHe;
        ph.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không cập nhật được"));
        return await LayTheoId(id);
    }

    /// <summary>Thêm các học viên vào phụ huynh (FR-HV-02).</summary>
    public async Task<PhuHuynh> LienKetCon(Guid id, List<string>? hocVienIds)
    {
        var ph = await db.PhuHuynhs.Include(x => x.HocViens).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        var ids = DbLoi.ParseUuids(hocVienIds);
        var hvs = await db.HocViens.Where(h => ids.Contains(h.Id)).ToListAsync();
        ph.HocViens ??= [];
        foreach (var hv in hvs)
        {
            if (!ph.HocViens.Contains(hv)) ph.HocViens.Add(hv);
        }
        ph.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không liên kết được"));
        return await LayTheoId(id);
    }

    /// <summary>Gỡ liên kết PH–HV.</summary>
    public async Task<PhuHuynh> HuyLienKetCon(Guid id, List<string>? hocVienIds)
    {
        var ph = await db.PhuHuynhs.Include(x => x.HocViens).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        var ids = DbLoi.ParseUuids(hocVienIds);
        ph.HocViens?.RemoveAll(h => ids.Contains(h.Id));
        await db.Luu(_ => ApiException.ServerError("Không hủy liên kết được"));
        return await LayTheoId(id);
    }

    public async Task Xoa(Guid id)
    {
        var ph = await db.PhuHuynhs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        db.PhuHuynhs.Remove(ph);
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
    }

    private static void Gon(PhuHuynh ph)
    {
        foreach (var hv in ph.HocViens ?? []) hv.PhuHuynhs = null; // bỏ nav ngược do EF tự gán
        ph.HocViens = ph.HocViens.Gon();
    }
}
