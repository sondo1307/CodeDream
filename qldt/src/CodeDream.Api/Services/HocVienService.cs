using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class HocVienService(AppDb db)
{
    private const string KhongThay = "Không tìm thấy học viên";

    /// <summary>Trống = giữ mặc định / không đổi; còn lại phải là Đang học / Bảo lưu / Nghỉ hẳn.</summary>
    private static void KiemTraTrangThai(string? s)
    {
        if (!string.IsNullOrEmpty(s) && !HocVienStatus.HopLe(s))
            throw ApiException.BadRequest("Trạng thái học viên chỉ được là Đang học, Bảo lưu hoặc Nghỉ hẳn");
    }

    /// <summary>Tạo hồ sơ học viên, liên kết phụ huynh nếu có (FR-HV-01/02).</summary>
    public async Task<HocVien> Tao(TaoHocVienInput input)
    {
        const string loi = "Không tạo được hồ sơ học viên";
        KiemTraTrangThai(input.TrangThai);
        var hv = new HocVien
        {
            Id = Guid.NewGuid(), HoTen = input.HoTen, NgaySinh = input.NgaySinh, NgayVao = input.NgayVao ?? Vn.Now, GioiTinh = input.GioiTinh ?? "",
            Truong = input.Truong ?? "", SoDienThoai = input.SoDienThoai ?? "", Email = input.Email ?? "",
            GhiChu = input.GhiChu ?? "",
            TrangThai = string.IsNullOrEmpty(input.TrangThai) ? HocVienStatus.DangHoc : input.TrangThai,
        };

        await using var tx = await db.Database.BeginTransactionAsync();
        db.HocViens.Add(hv);
        await db.Luu(_ => ApiException.ServerError(loi));
        if (input.PhuHuynhIds is { Count: > 0 })
        {
            var ids = DbLoi.ParseUuids(input.PhuHuynhIds);
            hv.PhuHuynhs = await db.PhuHuynhs.Where(p => ids.Contains(p.Id)).ToListAsync();
            hv.UpdatedAt = Vn.Now;
            await db.Luu(_ => ApiException.ServerError(loi));
        }
        // Bố/mẹ nhập trực tiếp cùng hồ sơ.
        await UpsertPhuHuynh(hv, "bo", input.BoHoTen ?? "", input.BoSdt ?? "", loi);
        await UpsertPhuHuynh(hv, "me", input.MeHoTen ?? "", input.MeSdt ?? "", loi);
        // Vào trung tâm là có tài khoản web học code ngay, không cần chờ thầy cô tạo.
        await TaiKhoanHocSinh.Cap(db, hv);
        await tx.CommitAsync();
        return await LayTheoId(hv.Id);
    }

    /// <summary>Hồ sơ kèm phụ huynh &amp; lịch sử ghi danh (FR-HV-03).</summary>
    public async Task<HocVien> LayTheoId(Guid id)
    {
        var hv = await db.HocViens.AsNoTracking().Include(x => x.PhuHuynhs).Include(x => x.GhiDanhs)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);

        foreach (var ph in hv.PhuHuynhs ?? []) ph.HocViens = null; // bỏ nav ngược do EF tự gán
        foreach (var gd in hv.GhiDanhs ?? []) gd.HocVien = null;
        var ghiDanhs = hv.GhiDanhs ?? [];
        await db.Preload<GhiDanh, LopHoc>(ghiDanhs, g => g.LopHocId, (g, l) => g.LopHoc = l);
        await db.Preload<LopHoc, KhoaHoc>(ghiDanhs.Where(g => g.LopHoc is not null).Select(g => g.LopHoc!).ToList(),
            l => l.KhoaHocId, (l, k) => l.KhoaHoc = k);
        hv.PhuHuynhs = hv.PhuHuynhs.Gon();
        hv.GhiDanhs = hv.GhiDanhs.Gon();
        return hv;
    }

    /// <summary>Tìm kiếm, lọc, phân trang (FR-HV-04); scope theo lớp của GV/quản lý.</summary>
    public async Task<(List<HocVien> Ds, long Tong)> DanhSach(string tuKhoa, string trangThai, Guid? scopeGiaoVienId, Guid? scopeQuanLyId, PhanTrang p)
    {
        var q = db.HocViens.AsNoTracking();
        if (tuKhoa != "")
        {
            var kw = $"%{tuKhoa}%";
            // Join thô như Go: không xét xóa mềm của phụ huynh. IgnoreQueryFilters áp cho cả truy vấn nên tách riêng.
            var phSub = await db.Set<Dictionary<string, object>>("hocvien_phuhuynh").IgnoreQueryFilters()
                .Join(db.PhuHuynhs.IgnoreQueryFilters(), hp => EF.Property<Guid>(hp, "phu_huynh_id"), ph => ph.Id,
                    (hp, ph) => new { Id = EF.Property<Guid>(hp, "hoc_vien_id"), ph.HoTen, ph.SoDienThoai, ph.Email })
                .Where(x => EF.Functions.ILike(x.HoTen, kw) || EF.Functions.ILike(x.SoDienThoai!, kw) || EF.Functions.ILike(x.Email!, kw))
                .Select(x => x.Id).ToListAsync();
            q = q.Where(x => EF.Functions.ILike(x.HoTen, kw) || EF.Functions.ILike(x.SoDienThoai!, kw) || EF.Functions.ILike(x.Email!, kw)
                || EF.Functions.ILike(x.TaiKhoanHocCode!, kw) || EF.Functions.ILike(x.Truong!, kw) || phSub.Contains(x.Id));
        }
        if (trangThai != "") q = q.Where(x => x.TrangThai == trangThai);
        if (scopeGiaoVienId is not null || scopeQuanLyId is not null)
        {
            // Chỉ lọc xóa mềm ghi danh, không xét xóa mềm của lớp (như Go).
            var sub = db.GhiDanhs.IgnoreQueryFilters().Where(g => g.DeletedAt == null)
                .Join(db.LopHocs.IgnoreQueryFilters(), g => g.LopHocId, l => l.Id, (g, l) => new { g.HocVienId, l.GiaoVienId, l.QuanLyId });
            if (scopeGiaoVienId is not null) sub = sub.Where(x => x.GiaoVienId == scopeGiaoVienId);
            if (scopeQuanLyId is not null) sub = sub.Where(x => x.QuanLyId == scopeQuanLyId);
            var ids = await sub.Select(x => x.HocVienId).Distinct().ToListAsync();
            q = q.Where(x => ids.Contains(x.Id));
        }

        var tong = await q.LongCountAsync();
        var ds = await q.Include(x => x.PhuHuynhs).OrderByDescending(x => x.CreatedAt)
            .Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        foreach (var hv in ds)
        {
            foreach (var ph in hv.PhuHuynhs ?? []) ph.HocViens = null;
            hv.PhuHuynhs = hv.PhuHuynhs.Gon();
        }
        return (ds, tong);
    }

    /// <summary>Cập nhật các trường được gửi (FR-HV-01/05).</summary>
    public async Task<HocVien> CapNhat(Guid id, CapNhatHocVienInput input)
    {
        const string loi = "Không cập nhật được";
        KiemTraTrangThai(input.TrangThai);
        var hv = await db.HocViens.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);

        if (input.HoTen is not null) hv.HoTen = input.HoTen;
        if (input.NgaySinh is not null) hv.NgaySinh = input.NgaySinh;
        if (input.NgayVao is not null) hv.NgayVao = input.NgayVao;
        if (input.GioiTinh is not null) hv.GioiTinh = input.GioiTinh;
        if (input.Truong is not null) hv.Truong = input.Truong;
        if (input.SoDienThoai is not null) hv.SoDienThoai = input.SoDienThoai;
        if (input.Email is not null) hv.Email = input.Email;
        if (input.GhiChu is not null) hv.GhiChu = input.GhiChu;
        if (!string.IsNullOrEmpty(input.TrangThai)) hv.TrangThai = input.TrangThai;
        hv.UpdatedAt = Vn.Now;

        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Luu(_ => ApiException.ServerError(loi));
        if (input.TaiKhoanHocCode is not null || !string.IsNullOrEmpty(input.MatKhauHocCode))
            await TaiKhoanHocSinh.Sua(db, hv, input.TaiKhoanHocCode, input.MatKhauHocCode);
        if (input.BoHoTen is not null || input.BoSdt is not null)
            await UpsertPhuHuynh(hv, "bo", input.BoHoTen ?? "", input.BoSdt ?? "", loi);
        if (input.MeHoTen is not null || input.MeSdt is not null)
            await UpsertPhuHuynh(hv, "me", input.MeHoTen ?? "", input.MeSdt ?? "", loi);
        await tx.CommitAsync();
        return await LayTheoId(id);
    }

    /// <summary>Tạo mới hoặc cập nhật phụ huynh (bố/mẹ) liên kết; bỏ qua nếu cả tên và sđt đều rỗng.</summary>
    private async Task UpsertPhuHuynh(HocVien hv, string quanHe, string hoTen, string sdt, string loi)
    {
        if (hoTen == "" && sdt == "") return;
        var existing = await db.PhuHuynhs
            .Where(ph => ph.QuanHe == quanHe && ph.HocViens!.Any(h => h.Id == hv.Id))
            .OrderBy(ph => ph.Id).FirstOrDefaultAsync();
        if (existing is not null)
        {
            existing.HoTen = hoTen;
            existing.SoDienThoai = sdt;
            existing.UpdatedAt = Vn.Now;
        }
        else
        {
            var ph = new PhuHuynh { Id = Guid.NewGuid(), HoTen = hoTen, SoDienThoai = sdt, Email = "", QuanHe = quanHe };
            db.PhuHuynhs.Add(ph);
            (hv.PhuHuynhs ??= []).Add(ph);
            hv.UpdatedAt = Vn.Now;
        }
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Xóa mềm hồ sơ học viên và khoá tài khoản web học code đi kèm (không cho đăng nhập nữa).</summary>
    public async Task Xoa(Guid id)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        db.HocViens.Remove(hv);
        if (hv.UserId is { } uid && await db.NguoiDungs.FirstOrDefaultAsync(u => u.Id == uid) is { } tk)
            tk.TrangThai = UserStatus.Locked;
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
    }
}
