using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CodeDream.Api.Data;

/// <summary>
/// Sinh nhật ký thao tác từ change tracker. Chỉ ghi khi request có người đăng nhập (seed, migrate,
/// đăng nhập không ghi). Thao tác hàng loạt bằng ExecuteUpdate/SQL thô không đi qua change tracker nên không có ở đây.
/// </summary>
public static class NhatKy
{
    private static readonly HashSet<Type> BoQua = [typeof(NhatKyThaoTac), typeof(ThongBao), typeof(ThietBi), typeof(ZaloTinNhan)];
    private static readonly HashSet<string> TruongBoQua = [nameof(Base.CreatedAt), nameof(Base.UpdatedAt), nameof(Base.Id)];
    private static readonly string[] TruongTen = ["HoTen", "Ten", "TieuDe", "MaLop", "Ma"];
    private const string An = "••••••";
    private const int DoDaiToiDa = 1000;

    public static List<NhatKyThaoTac> Ghi(AppDb db, HttpContext? c)
    {
        var user = c?.NguoiDungNeuCo();
        if (user is null) return [];
        var duongDan = $"{c!.Request.Method} {c.Request.Path}";
        if (duongDan.Length > 300) duongDan = duongDan[..300];
        var ip = c.Connection.RemoteIpAddress?.ToString();

        var ds = new List<NhatKyThaoTac>();
        foreach (var e in db.ChangeTracker.Entries<Base>())
        {
            if (BoQua.Contains(e.Entity.GetType())) continue;
            var hanhDong = e.State switch
            {
                EntityState.Added => HanhDongNhatKy.Tao,
                EntityState.Deleted => HanhDongNhatKy.Xoa,
                EntityState.Modified when e.Property(nameof(Base.DeletedAt)).IsModified && e.Entity.DeletedAt is not null => HanhDongNhatKy.Xoa,
                EntityState.Modified => HanhDongNhatKy.Sua,
                _ => null,
            };
            if (hanhDong is null) continue;

            var thayDoi = new JsonObject();
            foreach (var p in e.Properties)
            {
                var ten = p.Metadata.Name;
                if (TruongBoQua.Contains(ten) || p.Metadata.IsShadowProperty()) continue;
                object? cu = null, moi = p.CurrentValue;
                if (hanhDong == HanhDongNhatKy.Sua)
                {
                    if (!p.IsModified || ten == nameof(Base.DeletedAt)) continue;
                    cu = p.OriginalValue;
                    if (Equals(cu, moi) || JsonSerializer.Serialize(cu) == JsonSerializer.Serialize(moi)) continue;
                }
                else if (hanhDong == HanhDongNhatKy.Tao)
                {
                    if (moi is null || moi is string { Length: 0 } || ten == nameof(Base.DeletedAt)) continue;
                }
                else continue; // xóa: chỉ cần tên đối tượng
                var an = LaTruongBiMat(e, ten);
                thayDoi[p.Metadata.GetColumnName()] = new JsonArray(Gia(cu, an), Gia(moi, an));
            }
            if (hanhDong == HanhDongNhatKy.Sua && thayDoi.Count == 0) continue;

            ds.Add(new NhatKyThaoTac
            {
                NguoiDungId = user.Id, TenNguoi = user.HoTen, HanhDong = hanhDong,
                Bang = e.Metadata.GetTableName() ?? e.Entity.GetType().Name,
                DoiTuongId = e.Entity.Id, TenDoiTuong = TenCua(e),
                ThayDoi = thayDoi.Count == 0 ? null : thayDoi.ToJsonString(CodeDream.Shared.Json.Options),
                DuongDan = duongDan, Ip = ip,
            });
        }
        return ds;
    }

    /// <summary>Thêm các dòng nhật ký vào cùng lần lưu (cùng transaction với thay đổi gốc).</summary>
    public static void Them(AppDb db, List<NhatKyThaoTac> ds)
    {
        if (ds.Count == 0) return;
        var now = Vn.Now;
        foreach (var x in ds)
        {
            x.CreatedAt = now;
            x.UpdatedAt = now;
        }
        db.NhatKyThaoTacs.AddRange(ds);
    }

    private static bool LaTruongBiMat(EntityEntry<Base> e, string ten) =>
        ten is nameof(NguoiDung.MatKhau) or nameof(PhuHuynh.ZaloMaLienKet)
        || (e.Entity is CauHinh ch && ten == nameof(CauHinh.GiaTri) && (ch.Ma.Contains("secret") || ch.Ma.Contains("token") || ch.Ma.Contains("pkce")));

    private static JsonNode? Gia(object? v, bool an)
    {
        if (v is null) return null;
        if (an) return An;
        if (v is string s) return s.Length > DoDaiToiDa ? s[..DoDaiToiDa] + "…" : s;
        try { return JsonSerializer.SerializeToNode(v, CodeDream.Shared.Json.Options); }
        catch (NotSupportedException) { return v.ToString(); }
    }

    private static string? TenCua(EntityEntry<Base> e)
    {
        foreach (var t in TruongTen)
        {
            var p = e.Metadata.FindProperty(t);
            if (p is not null && e.Property(t).CurrentValue is string { Length: > 0 } s) return s.Length > 255 ? s[..255] : s;
        }
        if (e.Entity is BuoiHoc b) return "Buổi " + b.NgayGio.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture);
        return null;
    }
}
