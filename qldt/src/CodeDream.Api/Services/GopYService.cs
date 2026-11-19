using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Góp ý & đề xuất: nhân viên báo lỗi / đề xuất khi dùng hệ thống; mọi admin nhận thông báo và trả lời ở hộp thư góp ý,
/// người gửi nhận thông báo khi được trả lời hoặc đổi trạng thái.
/// </summary>
public class GopYService(AppDb db, ThongBaoService thongBao, ILogger<GopYService> log)
{
    public async Task<GopY> Gui(NguoiDung user, GuiGopYInput input)
    {
        if (!LoaiGopY.HopLe(input.Loai)) throw ApiException.BadRequest("Loại góp ý không hợp lệ");
        var tieuDe = Chu(input.TieuDe, 200, "Tiêu đề") ?? throw ApiException.BadRequest("Vui lòng nhập tiêu đề");
        var noiDung = Chu(input.NoiDung, 5000, "Nội dung") ?? throw ApiException.BadRequest("Vui lòng mô tả nội dung");
        var g = new GopY
        {
            NguoiGuiId = user.Id, TenNguoiGui = user.HoTen, Loai = input.Loai, TieuDe = tieuDe, NoiDung = noiDung,
            TrangLienQuan = Chu(input.TrangLienQuan, 300, "Trang liên quan"), TrangThai = TrangThaiGopY.Moi,
        };
        db.GopYs.Add(g);
        await db.Luu(_ => ApiException.ServerError("Không gửi được góp ý"));

        var nhan = LoaiGopY.TatCa.First(t => t.Ma == g.Loai).Ten;
        foreach (var adminId in await IdsAdmin())
        {
            if (adminId == user.Id) continue;
            await GuiThongBao(adminId, $"{nhan} mới từ {user.HoTen}", g.TieuDe, g.Id);
        }
        return g;
    }

    public Task<List<GopY>> CuaToi(Guid userId) =>
        db.GopYs.AsNoTracking().Where(g => g.NguoiGuiId == userId).OrderByDescending(g => g.CreatedAt).Take(200).ToListAsync();

    public Task<List<GopY>> TatCa(string trangThai) =>
        db.GopYs.AsNoTracking().Where(g => trangThai == "" || g.TrangThai == trangThai).OrderByDescending(g => g.CreatedAt).Take(500).ToListAsync();

    public async Task<GopY> XuLy(NguoiDung admin, Guid id, XuLyGopYInput input)
    {
        var g = await db.GopYs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy góp ý");
        if (input.TrangThai is not null && !TrangThaiGopY.HopLe(input.TrangThai)) throw ApiException.BadRequest("Trạng thái không hợp lệ");
        var phanHoi = input.PhanHoi is null ? g.PhanHoi : Chu(input.PhanHoi, 5000, "Phản hồi");
        var doi = (input.TrangThai is not null && input.TrangThai != g.TrangThai) || phanHoi != g.PhanHoi;
        if (!doi) return g;
        if (input.TrangThai is not null) g.TrangThai = input.TrangThai;
        g.PhanHoi = phanHoi;
        g.NguoiXuLyId = admin.Id;
        g.TenNguoiXuLy = admin.HoTen;
        g.XuLyLuc = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không lưu được"));

        if (g.NguoiGuiId != admin.Id)
        {
            var tt = TrangThaiGopY.TatCa.First(t => t.Ma == g.TrangThai).Ten;
            await GuiThongBao(g.NguoiGuiId, $"Góp ý \"{g.TieuDe}\": {tt}",
                string.IsNullOrEmpty(g.PhanHoi) ? $"{admin.HoTen} đã cập nhật trạng thái." : $"{admin.HoTen}: {g.PhanHoi}", g.Id);
        }
        return g;
    }

    /// <summary>Số góp ý chưa xử lý (cho admin).</summary>
    public Task<int> DemMoi() => db.GopYs.CountAsync(g => g.TrangThai == TrangThaiGopY.Moi);

    private async Task GuiThongBao(Guid nguoiNhan, string tieuDe, string noiDung, Guid gopYId)
    {
        // Thông báo lỗi thì bỏ qua: góp ý đã lưu, không để người gửi thấy lỗi vì khâu báo tin.
        try { await thongBao.Gui(nguoiNhan, LoaiThongBao.Chung, tieuDe, noiDung.Length > 300 ? noiDung[..300] + "…" : noiDung, new { man_hinh = "gop_y", id = gopYId }); }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            db.ChangeTracker.Clear();
            log.LogWarning(e, "Không gửi được thông báo góp ý");
        }
    }

    private Task<List<Guid>> IdsAdmin() =>
        db.NguoiDungs.Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.Admin)).Select(u => u.Id).ToListAsync();

    private static string? Chu(string? s, int toiDa, string ten)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        if (s.Length > toiDa) throw ApiException.BadRequest($"{ten} dài quá {toiDa} ký tự");
        return s;
    }
}
