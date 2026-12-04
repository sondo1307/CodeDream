using System.Text.Json.Serialization.Metadata;
using CodeDream.Api.Data;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Infrastructure;

/// <summary>
/// Phạm vi dữ liệu theo lớp khi ghi: Admin mọi lớp; Quản lý lớp mình quản lý; Giáo viên lớp mình là GV chính.
/// GV dạy thay chỉ có quyền trên đúng những buổi được giao (<see cref="KiemTraBuoi"/>), không có quyền cả lớp.
/// </summary>
public static class PhamVi
{
    /// <summary>Id các lớp người dùng được thao tác cả lớp; null nghĩa là mọi lớp.</summary>
    public static IQueryable<Guid>? LopIds(this AppDb db, NguoiDung user)
    {
        if (user.CoVaiTro(Roles.Admin)) return null;
        var uid = user.Id;
        var laQl = user.CoVaiTro(Roles.QuanLy);
        var laGv = user.CoVaiTro(Roles.GiaoVien);
        return db.LopHocs.Where(l => (laQl && l.QuanLyId == uid) || (laGv && l.GiaoVienId == uid)).Select(l => l.Id);
    }

    /// <summary>Lớp ngoài phạm vi → 403.</summary>
    public static async Task KiemTraLop(this AppDb db, NguoiDung user, Guid lopId)
    {
        var ids = db.LopIds(user);
        if (ids is not null && !await ids.AnyAsync(id => id == lopId))
            throw ApiException.Forbidden("Bạn không phụ trách lớp này");
    }

    /// <summary>
    /// Quyền trên một buổi: Admin, Quản lý của lớp, hoặc người đang dạy buổi đó (GV chính, GV dạy thay, người trong danh sách dạy).
    /// Buổi GV chính đã giao cho người khác thì GV chính chỉ còn xem (<paramref name="ghi"/> = false).
    /// </summary>
    public static async Task KiemTraBuoi(this AppDb db, NguoiDung user, BuoiHoc buoi, bool ghi)
    {
        if (user.CoVaiTro(Roles.Admin)) return;
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstAsync(l => l.Id == buoi.LopHocId);
        if (user.CoVaiTro(Roles.QuanLy) && lop.QuanLyId == user.Id) return;
        if (user.CoVaiTro(Roles.GiaoVien))
        {
            var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(x => x.BuoiHocId == buoi.Id).ToListAsync();
            if (buoi.NguoiDay(lop, rows).Contains(user.Id)) return;
            var laNguoiCuaLop = lop.GiaoVienId == user.Id || lop.TroGiangId == user.Id;
            if (!ghi && laNguoiCuaLop) return;
            if (laNguoiCuaLop) throw ApiException.Forbidden("Buổi học này đã giao cho người dạy thay");
        }
        throw ApiException.Forbidden("Bạn không dạy buổi học này");
    }

    /// <summary>
    /// Được lưu file (ảnh, video…) vào thư mục lớp: Admin, Quản lý của lớp, giáo viên hoặc trợ giảng của lớp
    /// (như người ghi đánh giá cuối khoá). Lớp không tồn tại → false.
    /// </summary>
    public static async Task<bool> DuocGhiFileLop(this AppDb db, NguoiDung user, Guid lopId)
    {
        if (user.CoVaiTro(Roles.Admin)) return await db.LopHocs.AnyAsync(l => l.Id == lopId);
        var lop = await db.LopHocs.AsNoTracking().Where(l => l.Id == lopId)
            .Select(l => new { l.QuanLyId, l.GiaoVienId, l.TroGiangId }).FirstOrDefaultAsync();
        if (lop is null) return false;
        return (user.CoVaiTro(Roles.QuanLy) && lop.QuanLyId == user.Id) || lop.GiaoVienId == user.Id || lop.TroGiangId == user.Id;
    }

    /// <summary>
    /// Xem một lớp. Chỉ giới hạn tài khoản xem theo lớp mình dạy (<see cref="PhamViLop.GiaoVienId"/>):
    /// GV chính/trợ giảng của lớp xem cả lớp; người chỉ dạy thay vài buổi thì trả true (chỉ thấy các buổi của mình);
    /// còn lại 403. Lớp không tồn tại trả false để nơi gọi báo 404.
    /// </summary>
    public static async Task<bool> KiemTraXemLop(this AppDb db, NguoiDung user, Guid lopId)
    {
        if (PhamViLop.Tinh(user).GiaoVienId is not { } uid) return false;
        var lop = await db.LopHocs.AsNoTracking().Where(l => l.Id == lopId).Select(l => new { l.GiaoVienId, l.TroGiangId }).FirstOrDefaultAsync();
        if (lop is null || lop.GiaoVienId == uid || lop.TroGiangId == uid) return false;
        if (await db.BuoiHocs.AnyAsync(b => b.LopHocId == lopId
                && (b.GiaoVienThayId == uid || db.BuoiHocGiaoViens.Any(j => j.BuoiHocId == b.Id && j.NguoiDungId == uid))))
            return true;
        throw ApiException.Forbidden("Bạn không phụ trách lớp này");
    }
}

/// <summary>
/// Đơn giá lương chỉ trả ra JSON cho Admin hoặc chính chủ, kể cả khi nằm trong dữ liệu lồng nhau (giáo viên của lớp...).
/// Học phí (giá) của khoá học chỉ trả ra cho Admin, kể cả khi khoá học nằm lồng trong lớp.
/// </summary>
public static class AnLuongJson
{
    public static IServiceCollection AddAnLuongJson(this IServiceCollection s)
    {
        s.AddHttpContextAccessor();
        s.AddOptions<JsonOptions>().Configure<IHttpContextAccessor>((o, http) =>
        {
            bool LaAdmin() => http.HttpContext?.Items["user"] is NguoiDung u && u.CoVaiTro(Roles.Admin);
            bool DuocXem(Guid id) => http.HttpContext?.Items["user"] is NguoiDung u && (u.CoVaiTro(Roles.Admin) || u.Id == id);

            o.SerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
                {
                    ti =>
                    {
                        if (ti.Type == typeof(KhoaHoc))
                        {
                            foreach (var p in ti.Properties.Where(p => p.Name == "hoc_phi"))
                                p.ShouldSerialize = (_, _) => LaAdmin();
                            return;
                        }
                        Func<object, bool>? duocXem = ti.Type == typeof(NguoiDung) ? x => DuocXem(((NguoiDung)x).Id)
                            : ti.Type == typeof(GiaoVienChiTiet) ? x => Guid.TryParse(((GiaoVienChiTiet)x).Id, out var id) && DuocXem(id)
                            : null;
                        if (duocXem is null) return;
                        foreach (var p in ti.Properties.Where(p => p.Name is "luong_moi_buoi" or "don_gia_bac"))
                            p.ShouldSerialize = (x, _) => duocXem(x);
                    },
                },
            };
        });
        return s;
    }
}
