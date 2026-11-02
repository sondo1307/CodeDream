using System.Text.Json.Serialization.Metadata;
using CodeDream.Api.Data;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Infrastructure;

/// <summary>Phạm vi dữ liệu theo lớp khi ghi: Admin mọi lớp; Quản lý lớp mình quản lý; Giáo viên lớp mình dạy hoặc dạy thay.</summary>
public static class PhamVi
{
    /// <summary>Id các lớp người dùng được thao tác; null nghĩa là mọi lớp.</summary>
    public static IQueryable<Guid>? LopIds(this AppDb db, NguoiDung user)
    {
        if (user.CoVaiTro(Roles.Admin)) return null;
        var uid = user.Id;
        var laQl = user.CoVaiTro(Roles.QuanLy);
        var laGv = user.CoVaiTro(Roles.GiaoVien);
        return db.LopHocs.Where(l => (laQl && l.QuanLyId == uid) || (laGv && l.GiaoVienId == uid)).Select(l => l.Id)
            .Union(db.BuoiHocs.Where(b => laGv && b.GiaoVienThayId == uid).Select(b => b.LopHocId));
    }

    /// <summary>Lớp ngoài phạm vi → 403.</summary>
    public static async Task KiemTraLop(this AppDb db, NguoiDung user, Guid lopId)
    {
        var ids = db.LopIds(user);
        if (ids is not null && !await ids.AnyAsync(id => id == lopId))
            throw ApiException.Forbidden("Bạn không phụ trách lớp này");
    }
}

/// <summary>Đơn giá lương chỉ trả ra JSON cho Admin hoặc chính chủ, kể cả khi nằm trong dữ liệu lồng nhau (giáo viên của lớp...).</summary>
public static class AnLuongJson
{
    public static IServiceCollection AddAnLuongJson(this IServiceCollection s)
    {
        s.AddHttpContextAccessor();
        s.AddOptions<JsonOptions>().Configure<IHttpContextAccessor>((o, http) =>
        {
            bool DuocXem(Guid id) => http.HttpContext?.Items["user"] is NguoiDung u && (u.CoVaiTro(Roles.Admin) || u.Id == id);

            o.SerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
                {
                    ti =>
                    {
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
