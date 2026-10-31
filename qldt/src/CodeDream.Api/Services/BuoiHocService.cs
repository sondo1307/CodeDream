using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Lọc lịch tổng theo GV / quản lý lớp / phòng / lớp / khoảng ngày (FR-LH-04).</summary>
public record LichQuery(string LopHocId = "", string GiaoVienId = "", string QuanLyId = "", string Phong = "",
    DateTimeOffset? Tu = null, DateTimeOffset? Den = null);

public class BuoiHocService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy buổi học";

    /// <summary>Các buổi học theo bộ lọc, kèm lớp &amp; khóa. <paramref name="loi500"/>: thông báo khi tham số id sai.</summary>
    public async Task<List<BuoiHoc>> DanhSach(LichQuery f, string loi500 = "Không lấy được lịch")
    {
        // Join thô như Go: lớp đã xóa mềm vẫn khớp bộ lọc. IgnoreQueryFilters áp cho cả truy vấn nên tự lọc buổi.
        var q = db.BuoiHocs.AsNoTracking().IgnoreQueryFilters().Where(b => b.DeletedAt == null);
        if (f.LopHocId != "")
        {
            var id = DbLoi.IdLoc(f.LopHocId, loi500);
            q = q.Where(b => b.LopHocId == id);
        }
        if (f.GiaoVienId != "")
        {
            var id = DbLoi.IdLoc(f.GiaoVienId, loi500);
            q = q.Where(b => db.LopHocs.Where(l => l.GiaoVienId == id).Select(l => l.Id).Contains(b.LopHocId));
        }
        if (f.QuanLyId != "")
        {
            var id = DbLoi.IdLoc(f.QuanLyId, loi500);
            q = q.Where(b => db.LopHocs.Where(l => l.QuanLyId == id).Select(l => l.Id).Contains(b.LopHocId));
        }
        if (f.Phong != "") q = q.Where(b => b.Phong == f.Phong);
        if (f.Tu is not null) q = q.Where(b => b.NgayGio >= f.Tu.Value);
        if (f.Den is not null) q = q.Where(b => b.NgayGio <= f.Den.Value);
        var ds = await q.OrderBy(b => b.NgayGio).ToListAsync();

        await db.Preload<BuoiHoc, LopHoc>(ds, b => b.LopHocId, (b, l) => b.LopHoc = l,
            lq => lq.Include(l => l.GiaoVien).Include(l => l.QuanLy));
        await NapKhoaHoc(ds);
        await db.Preload<BuoiHoc, NguoiDung>(ds, b => b.GiaoVienThayId ?? Guid.Empty, (b, u) => b.GiaoVienThay = u);
        return ds;
    }

    private Task NapKhoaHoc(IEnumerable<BuoiHoc> ds) =>
        db.Preload<LopHoc, KhoaHoc>(ds.Where(b => b.LopHoc is not null).Select(b => b.LopHoc!).ToList(),
            l => l.KhoaHocId, (l, k) => l.KhoaHoc = k);

    public async Task<BuoiHoc> LayTheoId(Guid id)
    {
        var b = await db.BuoiHocs.AsNoTracking().Include(x => x.GiaoVienThay).Include(x => x.DiemDanhs)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        BuoiHoc[] mot = [b];
        await db.Preload<BuoiHoc, LopHoc>(mot, x => x.LopHocId, (x, l) => x.LopHoc = l, lq => lq.Include(l => l.GiaoVien));
        await NapKhoaHoc(mot);

        var diemDanhs = b.DiemDanhs ?? [];
        foreach (var dd in diemDanhs) dd.BuoiHoc = null; // bỏ nav ngược do EF tự gán
        await db.Preload<DiemDanh, HocVien>(diemDanhs, d => d.HocVienId, (d, h) => d.HocVien = h);
        b.DiemDanhs = b.DiemDanhs.Gon();
        return b;
    }

    /// <summary>Đổi lịch / nội dung / trạng thái một buổi (FR-DD-02, FR-LH-05).</summary>
    public async Task<BuoiHoc> CapNhat(Guid id, DoiLichBuoiInput input)
    {
        const string loi = "Không cập nhật được";
        var b = await db.BuoiHocs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        if (input.NgayGio is not null) b.NgayGio = input.NgayGio.Value;
        if (input.Phong is not null) b.Phong = input.Phong;
        if (input.TrangThai is not null) b.TrangThai = input.TrangThai;
        if (input.NoiDung is not null) b.NoiDung = input.NoiDung;
        if (input.GiaoVienThayId is not null)
        {
            if (input.GiaoVienThayId == "") b.GiaoVienThayId = null;
            else b.GiaoVienThayId = Guid.TryParse(input.GiaoVienThayId, out var gv) ? gv : throw ApiException.ServerError(loi);
        }
        b.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError(loi));
        return await LayTheoId(id);
    }

    /// <summary>Tạo một buổi dạy bù cho lớp (FR-LH-05).</summary>
    public async Task<BuoiHoc> TaoBuoiBu(Guid lopId, DateTimeOffset ngayGio, string phong, Guid? buChoId)
    {
        if (!await db.LopHocs.AnyAsync(l => l.Id == lopId)) throw ApiException.BadRequest("lớp học không tồn tại");
        var b = new BuoiHoc
        {
            Id = Guid.NewGuid(), LopHocId = lopId, NgayGio = ngayGio, ThoiLuong = 90, NoiDung = "", Phong = phong,
            TrangThai = BuoiStatus.DayBu, BuoiBuChoId = buChoId,
        };
        db.BuoiHocs.Add(b);
        await db.SaveChangesAsync();
        return await LayTheoId(b.Id);
    }
}
