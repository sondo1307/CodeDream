using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Lọc lịch tổng theo GV / quản lý lớp / phòng / lớp / khoảng ngày (FR-LH-04).</summary>
public record LichQuery(string LopHocId = "", string GiaoVienId = "", string QuanLyId = "", string Phong = "",
    DateTimeOffset? Tu = null, DateTimeOffset? Den = null, string TroGiangId = "");

public class BuoiHocService(AppDb db, GvVaoLopService gvVaoLop)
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
            // Gồm cả buổi người này dạy thực tế (dạy thay, nhiều giáo viên trong một buổi).
            q = q.Where(b => db.LopHocs.Where(l => l.GiaoVienId == id).Select(l => l.Id).Contains(b.LopHocId)
                || b.GiaoVienThayId == id
                || db.BuoiHocGiaoViens.Any(j => j.BuoiHocId == b.Id && j.NguoiDungId == id));
        }
        if (f.QuanLyId != "")
        {
            var id = DbLoi.IdLoc(f.QuanLyId, loi500);
            q = q.Where(b => db.LopHocs.Where(l => l.QuanLyId == id).Select(l => l.Id).Contains(b.LopHocId));
        }
        if (f.TroGiangId != "")
        {
            var id = DbLoi.IdLoc(f.TroGiangId, loi500);
            q = q.Where(b => db.LopHocs.Where(l => l.TroGiangId == id).Select(l => l.Id).Contains(b.LopHocId));
        }
        if (f.Phong != "") q = q.Where(b => b.Phong == f.Phong);
        if (f.Tu is not null) q = q.Where(b => b.NgayGio >= f.Tu.Value);
        if (f.Den is not null) q = q.Where(b => b.NgayGio <= f.Den.Value);
        var ds = await q.OrderBy(b => b.NgayGio).ToListAsync();

        await db.Preload<BuoiHoc, LopHoc>(ds, b => b.LopHocId, (b, l) => b.LopHoc = l,
            lq => lq.Include(l => l.GiaoVien).Include(l => l.QuanLy));
        await NapKhoaHoc(ds);
        await db.Preload<BuoiHoc, NguoiDung>(ds, b => b.GiaoVienThayId ?? Guid.Empty, (b, u) => b.GiaoVienThay = u);
        await NapGiaoViens(ds);
        return ds;
    }

    private Task NapKhoaHoc(IEnumerable<BuoiHoc> ds) =>
        db.Preload<LopHoc, KhoaHoc>(ds.Where(b => b.LopHoc is not null).Select(b => b.LopHoc!).ToList(),
            l => l.KhoaHocId, (l, k) => l.KhoaHoc = k);

    /// <summary>Nạp người dạy của các buổi bằng truy vấn riêng; người đã xóa mềm vẫn giữ dòng, chỉ NguoiDung = null.</summary>
    private async Task NapGiaoViens(IReadOnlyCollection<BuoiHoc> ds)
    {
        var buoiIds = ds.Select(b => b.Id).ToList();
        var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId))
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id).ToListAsync();
        if (rows.Count == 0) return;
        var nguoiIds = rows.Select(x => x.NguoiDungId).Distinct().ToList();
        // Chỉ lấy tên: danh sách lịch có thể tới vài trăm buổi.
        var ten = await db.NguoiDungs.AsNoTracking().Where(u => nguoiIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        foreach (var x in rows)
            if (ten.TryGetValue(x.NguoiDungId, out var hoTen)) x.NguoiDung = new NguoiDung { Id = x.NguoiDungId, HoTen = hoTen };
        var theoBuoi = rows.ToLookup(x => x.BuoiHocId);
        foreach (var b in ds)
            if (theoBuoi.Contains(b.Id)) b.GiaoViens = theoBuoi[b.Id].ToList();
    }

    public async Task<BuoiHoc> LayTheoId(Guid id)
    {
        var b = await db.BuoiHocs.AsNoTracking().Include(x => x.GiaoVienThay).Include(x => x.DiemDanhs)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        BuoiHoc[] mot = [b];
        await db.Preload<BuoiHoc, LopHoc>(mot, x => x.LopHocId, (x, l) => x.LopHoc = l, lq => lq.Include(l => l.GiaoVien));
        await NapKhoaHoc(mot);
        await NapGiaoViens(mot);

        var diemDanhs = b.DiemDanhs ?? [];
        foreach (var dd in diemDanhs) dd.BuoiHoc = null; // bỏ nav ngược do EF tự gán
        await db.Preload<DiemDanh, HocVien>(diemDanhs, d => d.HocVienId, (d, h) => d.HocVien = h);
        b.DiemDanhs = b.DiemDanhs.Gon();
        return b;
    }

    /// <summary>Đổi lịch / nội dung / trạng thái một buổi (FR-DD-02, FR-LH-05).</summary>
    /// <remarks>
    /// Đổi giờ buổi đã có giờ vào lớp của giáo viên làm đổi phút muộn và khoản trừ lương (có thể xoá khoản trừ mà không qua "Miễn"),
    /// nên chỉ Admin được làm (tru-luong-gv.md §4). <paramref name="user"/> null = gọi nội bộ (không kiểm).
    /// </remarks>
    public async Task<BuoiHoc> CapNhat(Guid id, DoiLichBuoiInput input, NguoiDung? user = null)
    {
        const string loi = "Không cập nhật được";
        var b = await db.BuoiHocs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        var doiGio = input.NgayGio is { } ng && ng != b.NgayGio;
        if (doiGio && user is not null && !user.CoVaiTro(Roles.Admin) && await gvVaoLop.CoGioVao(id))
            throw ApiException.Forbidden("Buổi này đã có giờ vào lớp của giáo viên (ảnh hưởng khoản trừ lương): chỉ Admin được đổi giờ buổi");
        var thayCu = b.GiaoVienThayId;
        if (!string.IsNullOrEmpty(input.LyDoNghi) && !LyDoNghiBuoi.HopLe(input.LyDoNghi))
            throw ApiException.BadRequest("Lý do nghỉ không hợp lệ");
        if (input.NgayGio is { } moi && moi != b.NgayGio)
        {
            // Giữ mốc gốc qua nhiều lần dời; dời về đúng mốc gốc thì coi như chưa đổi lịch.
            if (b.NgayGioGoc is null) b.NgayGioGoc = b.NgayGio;
            else if (b.NgayGioGoc == moi) b.NgayGioGoc = null;
            b.NgayGio = moi;
        }
        if (input.Phong is not null) b.Phong = input.Phong;
        if (input.TrangThai is not null) b.TrangThai = input.TrangThai;
        ApTinhTrang(b, input);
        if (input.LaBasicAdv is not null) b.LaBasicAdv = input.LaBasicAdv;
        if (input.GvRaDeId is not null) b.GvRaDeId = input.GvRaDeId == "" ? null : await db.NguoiHopLe(input.GvRaDeId, "gv_ra_de_id");
        if (input.TienHoTro is not null)
        {
            DbExtensions.KiemTraTien(input.TienHoTro);
            b.TienHoTro = input.TienHoTro;
        }
        if (input.GhiChu is not null) b.GhiChu = input.GhiChu;
        if (input.LinkHoc is not null) b.LinkHoc = input.LinkHoc;
        if (input.GiaoVienIds is not null) await ThayGiaoViens(b.Id, input.GiaoVienIds);
        if (input.NoiDung is not null) b.NoiDung = input.NoiDung;
        if (input.GiaoVienThayId is not null)
        {
            var cu = b.GiaoVienThayId;
            if (input.GiaoVienThayId == "") b.GiaoVienThayId = null;
            else b.GiaoVienThayId = Guid.TryParse(input.GiaoVienThayId, out var gv) ? gv : throw ApiException.ServerError(loi);
            if (input.GiaoVienIds is null && cu != b.GiaoVienThayId) await DoiGvChinhTrongDanhSach(b, cu);
        }
        b.UpdatedAt = Vn.Now;
        var doiNguoi = input.GiaoVienIds is not null || thayCu != b.GiaoVienThayId;
        await db.Luu(_ => ApiException.ServerError(loi));
        // Chỉ khi giờ hoặc người dạy đổi mới tính lại giờ vào lớp và khoản trừ lương (tru-luong-gv.md §4);
        // sửa ghi chú / phòng / link / nội dung / trạng thái không đụng khoản trừ đã có.
        if (doiGio || doiNguoi) await gvVaoLop.TinhLaiBuoi(id);
        return await LayTheoId(id);
    }

    /// <summary>Giữ tình trạng, trạng thái và lý do nghỉ của buổi nhất quán sau khi áp dữ liệu gửi lên.</summary>
    private static void ApTinhTrang(BuoiHoc b, DoiLichBuoiInput input)
    {
        if (!string.IsNullOrEmpty(input.TinhTrang) && !TinhTrangBuoi.HopLe(input.TinhTrang))
            throw ApiException.BadRequest("Tình trạng buổi không hợp lệ");
        if (input.TinhTrang is not null)
        {
            b.TinhTrang = input.TinhTrang == "" ? null : input.TinhTrang;
            if (b.TinhTrang is { } tt && !TinhTrangBuoi.LaNghi(tt) && input.TrangThai == BuoiStatus.Huy)
                throw ApiException.BadRequest("Buổi đã hủy phải có tình trạng nghỉ hoặc để tự động");
        }
        else if (b.TinhTrang is { } cu && (TinhTrangBuoi.LaNghi(cu) != (b.TrangThai == BuoiStatus.Huy)
            || (!string.IsNullOrEmpty(input.LyDoNghi) && input.LyDoNghi != cu)))
        {
            // Client chỉ đổi trạng thái/lý do nghỉ: tình trạng cũ không còn đúng nên quay về suy ra tự động.
            b.TinhTrang = null;
        }

        if (TinhTrangBuoi.LaNghi(b.TinhTrang)) b.TrangThai = BuoiStatus.Huy;
        else if (b.TinhTrang is not null && b.TrangThai == BuoiStatus.Huy) b.TrangThai = BuoiStatus.TheoKeHoach;

        b.LyDoNghi = b.TrangThai != BuoiStatus.Huy ? null : b.TinhTrang switch
        {
            TinhTrangBuoi.LopKetThuc => null,
            TinhTrangBuoi.NghiLe => LyDoNghiBuoi.NghiLe,
            TinhTrangBuoi.Nghi1Buoi => LyDoNghiBuoi.Nghi1Buoi,
            _ => !string.IsNullOrEmpty(input.LyDoNghi) ? input.LyDoNghi : b.LyDoNghi ?? LyDoNghiBuoi.Nghi1Buoi,
        };
    }

    /// <summary>
    /// Đổi GV dạy thay mà không gửi danh sách người dạy: thay GV chính cũ của buổi bằng GV chính mới trong danh sách
    /// (nếu buổi có danh sách), để quyền điểm danh/đánh giá và lương theo đúng người dạy.
    /// </summary>
    private async Task DoiGvChinhTrongDanhSach(BuoiHoc b, Guid? thayCu)
    {
        var gvLop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => l.Id == b.LopHocId).Select(l => l.GiaoVienId).FirstOrDefaultAsync();
        var cu = thayCu ?? gvLop;
        var moi = b.GiaoVienThayId ?? gvLop;
        var rows = await db.BuoiHocGiaoViens.Where(x => x.BuoiHocId == b.Id).ToListAsync();
        if (rows.Count == 0 || cu == moi) return;
        db.BuoiHocGiaoViens.RemoveRange(rows.Where(x => x.NguoiDungId == cu));
        if (moi is { } m && rows.All(x => x.NguoiDungId != m))
            db.BuoiHocGiaoViens.Add(new BuoiHocGiaoVien { BuoiHocId = b.Id, NguoiDungId = m });
    }

    private async Task ThayGiaoViens(Guid buoiId, List<string> ids)
    {
        var moi = new HashSet<Guid>();
        foreach (var s in ids) moi.Add(await db.NguoiHopLe(s, "giao_vien_ids"));
        var cu = await db.BuoiHocGiaoViens.Where(x => x.BuoiHocId == buoiId).ToListAsync();
        db.BuoiHocGiaoViens.RemoveRange(cu.Where(x => !moi.Contains(x.NguoiDungId)));
        foreach (var id in moi.Where(id => cu.All(x => x.NguoiDungId != id)))
            db.BuoiHocGiaoViens.Add(new BuoiHocGiaoVien { BuoiHocId = buoiId, NguoiDungId = id });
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
