using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Bảng công việc chung (kanban): Admin/Quản lý quản lý cột, thẻ, giao việc và kéo mọi thẻ;
/// nhân sự khác xem bảng và chỉ kéo thẻ được giao cho mình giữa các cột.
/// </summary>
public partial class CongViecService(AppDb db, ThongBaoService? thongBao = null, ILogger<CongViecService>? log = null)
{
    private const string KhongThayThe = "Không tìm thấy thẻ công việc";
    private const string KhongThayCot = "Không tìm thấy cột";

    public static bool DuocQuanLy(NguoiDung u) => u.CoVaiTro(Roles.Admin) || u.CoVaiTro(Roles.QuanLy);

    /// <summary>Người quản lý kéo mọi thẻ; người khác chỉ thẻ được giao cho mình.</summary>
    public static bool DuocKeo(NguoiDung u, TheCongViec t) => DuocQuanLy(u) || (t.NguoiDuocGiaoId is { } g && g == u.Id);

    private static void KiemXem(NguoiDung u)
    {
        if (!DonTuService.LaNhanSu(u)) throw ApiException.Forbidden("Chỉ nhân sự mới xem được bảng công việc");
    }

    private static void KiemQuanLy(NguoiDung u)
    {
        if (!DuocQuanLy(u)) throw ApiException.Forbidden("Chỉ Admin và Quản lý mới sửa được bảng công việc");
    }

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex MauHex();

    private static string? Mau(string? v)
    {
        if (string.IsNullOrWhiteSpace(v)) return null;
        v = v.Trim();
        return MauHex().IsMatch(v) ? v.ToLowerInvariant() : throw ApiException.BadRequest("Màu không hợp lệ (#rrggbb)");
    }

    // ───────────────────────── Bảng ─────────────────────────

    public async Task<BangCongViec> Bang(NguoiDung user)
    {
        KiemXem(user);
        var cots = await db.CotCongViecs.AsNoTracking().OrderBy(c => c.ThuTu).ThenBy(c => c.CreatedAt).ToListAsync();
        var thes = await db.TheCongViecs.AsNoTracking().OrderBy(t => t.ThuTu).ThenBy(t => t.CreatedAt).ToListAsync();
        return new BangCongViec
        {
            Cots = cots.Select(XuatCot).ToList(),
            Thes = await XuatThe(thes),
            DuocQuanLy = DuocQuanLy(user),
        };
    }

    private static CotCongViecDto XuatCot(CotCongViec c) => new() { Id = c.Id, Ten = c.Ten, ThuTu = c.ThuTu, Mau = c.Mau, LaCotXong = c.LaCotXong };

    private async Task<List<TheCongViecDto>> XuatThe(List<TheCongViec> ds)
    {
        if (ds.Count == 0) return [];
        var ids = ds.Select(t => t.NguoiTaoId).Concat(ds.Select(t => t.NguoiDuocGiaoId).OfType<Guid>()).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => ids.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return ds.Select(t => new TheCongViecDto
        {
            Id = t.Id, TieuDe = t.TieuDe, MoTa = t.MoTa, CotId = t.CotId, ThuTu = t.ThuTu, NguoiDuocGiaoId = t.NguoiDuocGiaoId,
            TenNguoiDuocGiao = t.NguoiDuocGiaoId is { } g ? ten.GetValueOrDefault(g) : null, HanChot = t.HanChot, UuTien = t.UuTien,
            Nhan = t.Nhan, MauNhan = t.MauNhan, NguoiTaoId = t.NguoiTaoId, TenNguoiTao = ten.GetValueOrDefault(t.NguoiTaoId),
            CreatedAt = t.CreatedAt, UpdatedAt = t.UpdatedAt,
        }).ToList();
    }

    // ───────────────────────── Cột ─────────────────────────

    private static void GanCot(CotCongViec c, LuuCotCongViecInput input)
    {
        var ten = input.Ten?.Trim() ?? "";
        if (ten == "") throw ApiException.BadRequest("Vui lòng nhập tên cột");
        if (ten.Length > 100) throw ApiException.BadRequest("Tên cột tối đa 100 ký tự");
        (c.Ten, c.Mau, c.LaCotXong) = (ten, Mau(input.Mau), input.LaCotXong);
    }

    public async Task<CotCongViecDto> ThemCot(NguoiDung user, LuuCotCongViecInput input)
    {
        KiemQuanLy(user);
        var c = new CotCongViec();
        GanCot(c, input);
        c.ThuTu = (await db.CotCongViecs.MaxAsync(x => (int?)x.ThuTu) ?? -1) + 1;
        db.CotCongViecs.Add(c);
        await db.Luu(ApiException.BadRequest);
        return XuatCot(c);
    }

    public async Task<CotCongViecDto> SuaCot(NguoiDung user, Guid id, LuuCotCongViecInput input)
    {
        KiemQuanLy(user);
        var c = await db.CotCongViecs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayCot);
        GanCot(c, input);
        await db.Luu(ApiException.BadRequest);
        return XuatCot(c);
    }

    /// <summary>Chỉ xoá cột rỗng, để không mất thẻ.</summary>
    public async Task XoaCot(NguoiDung user, Guid id)
    {
        KiemQuanLy(user);
        var c = await db.CotCongViecs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayCot);
        if (await db.TheCongViecs.AnyAsync(t => t.CotId == id)) throw ApiException.BadRequest("Cột còn thẻ công việc, hãy chuyển hoặc xoá thẻ trước");
        db.CotCongViecs.Remove(c);
        await db.Luu(ApiException.BadRequest);
    }

    public async Task<List<CotCongViecDto>> DiChuyenCot(NguoiDung user, Guid id, int viTri)
    {
        KiemQuanLy(user);
        await using var tx = await db.Database.BeginTransactionAsync();
        var cots = await db.CotCongViecs.OrderBy(c => c.ThuTu).ThenBy(c => c.CreatedAt).ToListAsync();
        var c = cots.FirstOrDefault(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayCot);
        ChenVaDanhSo(cots, c, viTri, (x, i) => x.ThuTu = i);
        await db.Luu(ApiException.BadRequest);
        await tx.CommitAsync();
        return cots.Select(XuatCot).ToList();
    }

    // ───────────────────────── Thẻ ─────────────────────────

    private async Task GanThe(TheCongViec t, LuuTheCongViecInput input)
    {
        var tieuDe = input.TieuDe?.Trim() ?? "";
        if (tieuDe == "") throw ApiException.BadRequest("Vui lòng nhập tiêu đề");
        if (tieuDe.Length > 255) throw ApiException.BadRequest("Tiêu đề tối đa 255 ký tự");
        var moTa = string.IsNullOrWhiteSpace(input.MoTa) ? null : input.MoTa.Trim();
        if (moTa?.Length > 5000) throw ApiException.BadRequest("Mô tả tối đa 5000 ký tự");
        var uuTien = string.IsNullOrWhiteSpace(input.UuTien) ? UuTienCongViec.TrungBinh : input.UuTien.Trim();
        if (!UuTienCongViec.HopLe(uuTien)) throw ApiException.BadRequest("Mức ưu tiên không hợp lệ");
        var nhan = string.IsNullOrWhiteSpace(input.Nhan) ? null : input.Nhan.Trim();
        if (nhan?.Length > 50) throw ApiException.BadRequest("Nhãn tối đa 50 ký tự");

        Guid? giao = null;
        if (!string.IsNullOrWhiteSpace(input.NguoiDuocGiaoId))
        {
            if (!Guid.TryParse(input.NguoiDuocGiaoId, out var g)) throw ApiException.BadRequest("Người được giao không hợp lệ");
            if (!await db.NguoiDungs.AnyAsync(u => u.Id == g && u.TrangThai == UserStatus.Active
                    && u.VaiTros!.Any(v => v.Ma != Roles.PhuHuynh && v.Ma != Roles.HocSinh)))
                throw ApiException.BadRequest("Người được giao không phải nhân sự đang hoạt động");
            giao = g;
        }
        (t.TieuDe, t.MoTa, t.UuTien, t.Nhan, t.MauNhan, t.HanChot, t.NguoiDuocGiaoId) =
            (tieuDe, moTa, uuTien, nhan, Mau(input.MauNhan), input.HanChot, giao);
    }

    public async Task<TheCongViecDto> ThemThe(NguoiDung user, LuuTheCongViecInput input)
    {
        KiemQuanLy(user);
        if (!Guid.TryParse(input.CotId, out var cotId) || !await db.CotCongViecs.AnyAsync(c => c.Id == cotId))
            throw ApiException.BadRequest("Cột không hợp lệ");
        var t = new TheCongViec { CotId = cotId, NguoiTaoId = user.Id };
        await GanThe(t, input);
        t.ThuTu = (await db.TheCongViecs.Where(x => x.CotId == cotId).MaxAsync(x => (int?)x.ThuTu) ?? -1) + 1;
        db.TheCongViecs.Add(t);
        await db.Luu(ApiException.BadRequest);
        var dto = (await XuatThe([t]))[0];
        if (t.NguoiDuocGiaoId is { } g && g != user.Id) await BaoGiaoViec(g, user, dto);
        return dto;
    }

    /// <summary>Sửa nội dung thẻ (không đổi cột / vị trí: dùng di chuyển).</summary>
    public async Task<TheCongViecDto> SuaThe(NguoiDung user, Guid id, LuuTheCongViecInput input)
    {
        KiemQuanLy(user);
        var t = await db.TheCongViecs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayThe);
        var giaoCu = t.NguoiDuocGiaoId;
        await GanThe(t, input);
        await db.Luu(ApiException.BadRequest);
        var dto = (await XuatThe([t]))[0];
        if (t.NguoiDuocGiaoId is { } g && g != giaoCu && g != user.Id) await BaoGiaoViec(g, user, dto);
        return dto;
    }

    public async Task XoaThe(NguoiDung user, Guid id)
    {
        KiemQuanLy(user);
        var t = await db.TheCongViecs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayThe);
        db.TheCongViecs.Remove(t);
        await db.Luu(ApiException.BadRequest);
    }

    /// <summary>
    /// Đưa thẻ sang cột đích tại vị trí <paramref name="viTri"/> (tính trong cột đích, không kể chính thẻ đó; ngoài khoảng thì kẹp lại),
    /// rồi đánh số lại thứ tự cột nguồn và cột đích trong một transaction.
    /// </summary>
    public async Task<TheCongViecDto> DiChuyenThe(NguoiDung user, Guid id, DiChuyenTheInput input)
    {
        KiemXem(user);
        if (!Guid.TryParse(input.CotId, out var cotDich)) throw ApiException.BadRequest("Cột không hợp lệ");
        await using var tx = await db.Database.BeginTransactionAsync();
        var t = await db.TheCongViecs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayThe);
        if (!DuocKeo(user, t)) throw ApiException.Forbidden("Bạn chỉ được kéo thẻ công việc được giao cho mình");
        if (!await db.CotCongViecs.AnyAsync(c => c.Id == cotDich)) throw ApiException.BadRequest("Cột không tồn tại");

        var cotNguon = t.CotId;
        var thes = await db.TheCongViecs.Where(x => x.CotId == cotNguon || x.CotId == cotDich)
            .OrderBy(x => x.ThuTu).ThenBy(x => x.CreatedAt).ToListAsync();
        if (cotNguon != cotDich)
            DanhSo(thes.Where(x => x.CotId == cotNguon && x.Id != t.Id).ToList(), (x, i) => x.ThuTu = i);
        t.CotId = cotDich;
        ChenVaDanhSo(thes.Where(x => x.CotId == cotDich).ToList(), t, input.ViTri, (x, i) => x.ThuTu = i);
        await db.Luu(ApiException.BadRequest);
        await tx.CommitAsync();
        return (await XuatThe([t]))[0];
    }

    /// <summary>Đặt <paramref name="muc"/> vào vị trí <paramref name="viTri"/> trong danh sách (đã chứa hoặc chưa chứa nó), đánh số 0..n-1.</summary>
    public static void ChenVaDanhSo<T>(List<T> ds, T muc, int viTri, Action<T, int> datSo) where T : class
    {
        ds.Remove(muc);
        ds.Insert(Math.Clamp(viTri, 0, ds.Count), muc);
        DanhSo(ds, datSo);
    }

    private static void DanhSo<T>(List<T> ds, Action<T, int> datSo)
    {
        for (var i = 0; i < ds.Count; i++) datSo(ds[i], i);
    }

    // ───────────────────────── Thông báo ─────────────────────────

    private async Task BaoGiaoViec(Guid nguoiNhan, NguoiDung nguoiGiao, TheCongViecDto t)
    {
        if (thongBao is null) return;
        try
        {
            var han = t.HanChot is { } h ? $" Hạn: {h.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)}." : "";
            await thongBao.Gui(nguoiNhan, LoaiThongBao.Chung, "Bạn được giao việc mới",
                $"{nguoiGiao.HoTen} giao cho bạn: {t.TieuDe}.{han}",
                new Dictionary<string, object?> { ["loai"] = "cong_viec", ["the_id"] = t.Id });
        }
        catch (DbUpdateException e)
        {
            log?.LogWarning(e, "Không gửi được thông báo giao việc {Id}", t.Id);
        }
    }
}
