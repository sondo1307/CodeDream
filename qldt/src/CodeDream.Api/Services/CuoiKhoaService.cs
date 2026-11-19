using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Đánh giá cuối khoá, đóng lớp và chuyển lớp học thử sang chính thức.</summary>
public class CuoiKhoaService(AppDb db, LopHocService lopSvc)
{
    private const int DoDaiToiDa = 4000;

    /// <summary>Ghi đánh giá: Admin, Quản lý của lớp, giáo viên hoặc trợ giảng của lớp.</summary>
    private async Task<LopHoc> LopDuocGhi(NguoiDung user, Guid lopId)
    {
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.NotFound("Không tìm thấy lớp");
        if (user.CoVaiTro(Roles.Admin)) return lop;
        if (user.CoVaiTro(Roles.QuanLy) && lop.QuanLyId == user.Id) return lop;
        if (lop.GiaoVienId == user.Id || lop.TroGiangId == user.Id) return lop;
        throw ApiException.Forbidden("Chỉ giáo viên, trợ giảng hoặc quản lý của lớp được đánh giá cuối khoá");
    }

    public async Task<List<DanhGiaCuoiKhoaHv>> Lay(NguoiDung user, Guid lopId)
    {
        if (await db.KiemTraXemLop(user, lopId)) throw ApiException.Forbidden("Bạn chỉ dạy thay một số buổi của lớp này");
        var gds = await db.GhiDanhs.AsNoTracking().Include(g => g.HocVien)
            .Where(g => g.LopHocId == lopId && g.HocVien != null).ToListAsync();
        var dg = await db.DanhGiaCuoiKhoas.AsNoTracking().Where(d => d.LopHocId == lopId).ToDictionaryAsync(d => d.HocVienId);
        var buoiIds = db.BuoiHocs.Where(b => b.LopHocId == lopId).Select(b => b.Id);
        var dd = await db.DiemDanhs.AsNoTracking().Where(d => buoiIds.Contains(d.BuoiHocId))
            .GroupBy(d => d.HocVienId)
            .Select(g => new { g.Key, Tong = g.Count(), CoMat = g.Count(x => x.TrangThai == DiemDanhStatus.CoMat || x.TrangThai == DiemDanhStatus.Tre) })
            .ToDictionaryAsync(x => x.Key);
        return gds.GroupBy(g => g.HocVienId).Select(gr => gr.OrderByDescending(g => g.NgayGhiDanh).First())
            .Select(g =>
            {
                var d = dg.GetValueOrDefault(g.HocVienId);
                var c = dd.GetValueOrDefault(g.HocVienId);
                return new DanhGiaCuoiKhoaHv
                {
                    HocVienId = g.HocVienId, HoTen = g.HocVien!.HoTen, TrangThaiGhiDanh = g.TrangThai,
                    SoBuoiCoMat = c?.CoMat ?? 0, SoBuoiDiemDanh = c?.Tong ?? 0,
                    KetQua = d?.KetQua, Diem = d?.Diem, NhanXet = d?.NhanXet, DeXuat = d?.DeXuat, CapNhatLuc = d?.UpdatedAt,
                };
            })
            .OrderBy(x => x.HoTen).ToList();
    }

    public async Task<List<DanhGiaCuoiKhoaHv>> Luu(NguoiDung user, Guid lopId, LuuDanhGiaCuoiKhoaInput input)
    {
        await LopDuocGhi(user, lopId);
        var hvTrongLop = await db.GhiDanhs.Where(g => g.LopHocId == lopId).Select(g => g.HocVienId).Distinct().ToListAsync();
        var cu = await db.DanhGiaCuoiKhoas.IgnoreQueryFilters().Where(d => d.LopHocId == lopId).ToDictionaryAsync(d => d.HocVienId);
        // Một học viên gửi trùng nhiều dòng thì lấy dòng cuối (tránh vi phạm chỉ mục duy nhất lớp + học viên).
        foreach (var it in (input.Items ?? []).GroupBy(x => x.HocVienId).Select(g => g.Last()))
        {
            if (!hvTrongLop.Contains(it.HocVienId)) throw ApiException.BadRequest("Có học viên không thuộc lớp này");
            var ketQua = string.IsNullOrWhiteSpace(it.KetQua) ? null : it.KetQua;
            if (ketQua is not null && !KetQuaCuoiKhoa.HopLe(ketQua)) throw ApiException.BadRequest("Kết quả không hợp lệ");
            if (it.Diem is < 0 or > 10) throw ApiException.BadRequest("Điểm cuối khoá từ 0 đến 10");
            var nhanXet = Gon(it.NhanXet, "Nhận xét");
            var deXuat = Gon(it.DeXuat, "Đề xuất");
            var trong = ketQua is null && it.Diem is null && nhanXet is null && deXuat is null;
            if (cu.TryGetValue(it.HocVienId, out var d))
            {
                d.DeletedAt = null;
                (d.KetQua, d.Diem, d.NhanXet, d.DeXuat, d.NguoiGhiId) = (ketQua, it.Diem, nhanXet, deXuat, user.Id);
            }
            else if (!trong)
            {
                db.DanhGiaCuoiKhoas.Add(new DanhGiaCuoiKhoa
                {
                    LopHocId = lopId, HocVienId = it.HocVienId, KetQua = ketQua, Diem = it.Diem, NhanXet = nhanXet, DeXuat = deXuat, NguoiGhiId = user.Id,
                });
            }
        }
        await db.Luu(_ => ApiException.ServerError("Không lưu được đánh giá cuối khoá"));
        return await Lay(user, lopId);
    }

    /// <summary>Đóng lớp: chuyển sang "hoàn thành", ghi ngày kết thúc, bỏ các buổi theo kế hoạch còn ở phía sau.</summary>
    public async Task<KetQuaThaoTacLop> DongLop(Guid lopId)
    {
        var lop = await db.LopHocs.FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.NotFound("Không tìm thấy lớp");
        if (lop.TrangThai == LopStatus.HoanThanh) throw ApiException.BadRequest("Lớp đã đóng rồi");
        var now = Vn.Now;
        var buoiSau = await db.BuoiHocs.Where(b => b.LopHocId == lopId && b.TrangThai == BuoiStatus.TheoKeHoach && b.NgayGio > now).ToListAsync();
        // Xoá mềm với đúng mốc DongLopLuc để "Mở lại lớp" biết buổi nào do lần đóng này bỏ đi.
        foreach (var b in buoiSau) { b.DeletedAt = now; b.UpdatedAt = now; }
        lop.DongLopLuc = now;
        lop.NgayKetThucTruocDong = lop.NgayKetThuc;
        lop.TrangThai = LopStatus.HoanThanh;
        if (lop.NgayKetThuc is null || lop.NgayKetThuc > now) lop.NgayKetThuc = now;
        lop.UpdatedAt = now;
        await db.Luu(_ => ApiException.ServerError("Không đóng được lớp"));
        return new KetQuaThaoTacLop
        {
            ThongBao = "Đã đóng lớp." + (buoiSau.Count > 0 ? $" Bỏ {buoiSau.Count} buổi theo kế hoạch chưa học." : ""),
        };
    }

    /// <summary>
    /// Mở lại lớp đã đóng (vd bấm nhầm): về "đang học", trả lại ngày kết thúc cũ và khôi phục các buổi
    /// theo kế hoạch đã bị bỏ khi đóng bằng nút "Đóng lớp".
    /// </summary>
    public async Task<KetQuaThaoTacLop> MoLaiLop(Guid lopId)
    {
        var lop = await db.LopHocs.FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.NotFound("Không tìm thấy lớp");
        if (lop.TrangThai != LopStatus.HoanThanh) throw ApiException.BadRequest("Lớp đang mở, không cần mở lại");
        var now = Vn.Now;
        var khoiPhuc = 0;
        if (lop.DongLopLuc is { } luc)
        {
            var buois = await db.BuoiHocs.IgnoreQueryFilters()
                .Where(b => b.LopHocId == lopId && b.DeletedAt == luc && b.TrangThai == BuoiStatus.TheoKeHoach).ToListAsync();
            foreach (var b in buois) { b.DeletedAt = null; b.UpdatedAt = now; }
            khoiPhuc = buois.Count;
            lop.NgayKetThuc = lop.NgayKetThucTruocDong;
        }
        else if (lop.NgayKetThuc is { } kt && kt <= now)
        {
            // Lớp kết thúc theo cách khác (đổi trạng thái tay, dữ liệu cũ): bỏ ngày kết thúc đã qua để sinh lịch tiếp được.
            lop.NgayKetThuc = null;
        }
        lop.TrangThai = LopStatus.DangHoc;
        lop.DongLopLuc = null;
        lop.NgayKetThucTruocDong = null;
        lop.UpdatedAt = now;
        await db.Luu(_ => ApiException.ServerError("Không mở lại được lớp"));
        return new KetQuaThaoTacLop
        {
            ThongBao = "Đã mở lại lớp." + (khoiPhuc > 0
                ? $" Khôi phục {khoiPhuc} buổi theo kế hoạch đã bỏ khi đóng."
                : " Không có buổi nào cần khôi phục; nếu cần thêm buổi, bấm \"Sinh lịch buổi học\"."),
        };
    }

    /// <summary>
    /// Chuyển lớp học thử sang lớp chính thức: giữ nguyên các buổi đã học (tính vào số buổi của khoá)
    /// và sinh tiếp các buổi còn lại theo lịch lặp của lớp nếu có.
    /// </summary>
    public async Task<KetQuaThaoTacLop> ChuyenChinhThuc(Guid lopId)
    {
        var lop = await db.LopHocs.FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.NotFound("Không tìm thấy lớp");
        if (!lop.LaHocThu) throw ApiException.BadRequest("Lớp này đã là lớp chính thức");
        lop.LaHocThu = false;
        if (lop.TrangThai == LopStatus.HoanThanh) lop.TrangThai = LopStatus.DangHoc;
        // Ngày kết thúc đã qua (vd lúc đóng lớp thử) sẽ chặn sinh các buổi còn lại: bỏ để sinh tới đủ số buổi của khoá.
        if (lop.NgayKetThuc is { } kt && kt <= Vn.Now) lop.NgayKetThuc = null;
        lop.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không chuyển được lớp"));

        var daHoc = await db.BuoiHocs.CountAsync(b => b.LopHocId == lopId && b.TrangThai == BuoiStatus.DaDay);
        var tb = $"Đã chuyển sang lớp chính thức, tính {daHoc} buổi đã học.";
        if (lop.NgayBatDau is not null && lop.Lich is { Count: > 0 })
        {
            try
            {
                var kq = await lopSvc.SinhLich(lopId, new SinhLichInput { XoaBuoiCu = true });
                tb += $" Đã sinh thêm {kq.SoBuoiTao} buổi còn lại." + (kq.Trung is { Count: > 0 } t ? $" {t.Count} buổi bị bỏ do trùng GV/phòng." : "");
            }
            catch (ApiException e)
            {
                tb += $" Chưa sinh được các buổi còn lại ({e.Message}): sửa lớp rồi bấm \"Sinh lịch buổi học\".";
            }
        }
        else tb += " Lớp chưa có lịch lặp: sửa lớp rồi bấm \"Sinh lịch buổi học\" để tạo các buổi còn lại.";
        return new KetQuaThaoTacLop { ThongBao = tb };
    }

    private static string? Gon(string? s, string ten)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        if (s.Length > DoDaiToiDa) throw ApiException.BadRequest($"{ten} dài quá {DoDaiToiDa} ký tự");
        return s;
    }
}
