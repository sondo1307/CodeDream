using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Ticket phản hồi lương: GV báo sai → nhân sự sửa và bấm "Đã sửa" → GV kiểm tra (đúng / vẫn sai)
/// → nhân sự/quản lý đóng. Mỗi bước ghi lịch sử và gửi thông báo cho bên kia.
/// </summary>
public class PhanHoiLuongService(AppDb db, LuongService luong, ThongBaoService thongBao, ILogger<PhanHoiLuongService> log)
{
    private const string KhongThay = "Không tìm thấy phản hồi lương";

    // ───────────────────────── Phía giáo viên ─────────────────────────

    /// <summary>
    /// GV bấm "Xác nhận đúng". Chưa có ticket: ghi đã xác nhận như cũ.
    /// Đang có ticket: chuyển sang chờ đóng và báo nhân sự/quản lý.
    /// </summary>
    public async Task<string> XacNhanDung(NguoiDung user, string thang, DateTimeOffset tu, DateTimeOffset den)
    {
        var x = await Lay(user.Id, thang);
        if (x is not null && XacNhanStatus.LaTicket(x.TrangThai))
        {
            if (x.TrangThai is XacNhanStatus.GvDongY or XacNhanStatus.DaDong) return "Bạn đã xác nhận lương tháng này là đúng";
            await CapNhatLuong(x, user.Id, tu, den);
            x.TrangThai = XacNhanStatus.GvDongY;
            x.DaXem = false;
            GhiLichSu(x, user, HanhDongPhanHoiLuong.XacNhanDung, null);
            await db.SaveChangesAsync();
            await BaoNhanSu(user, x, "Giáo viên đã xác nhận lương đúng",
                $"{user.HoTen} xác nhận lương tháng {x.Thang} đã đúng sau khi sửa. Vui lòng đóng phản hồi.");
            return "Đã xác nhận lương đúng. Trung tâm sẽ đóng phản hồi.";
        }

        var l = await luong.LuongMotNguoi(user.Id, tu, den);
        await luong.GhiXacNhan(user.Id, thang, XacNhanStatus.DaXacNhan, "", l?.Luong ?? 0, (int)Math.Round(l?.SoLuong ?? 0));
        return "Đã xác nhận lương";
    }

    /// <summary>GV báo sai (mở ticket) hoặc báo vẫn sai sau khi nhân sự sửa (mở lại ticket).</summary>
    public async Task<string> BaoSai(NguoiDung user, string thang, DateTimeOffset tu, DateTimeOffset den, string noiDung)
    {
        noiDung = noiDung.Trim();
        if (noiDung == "") throw ApiException.BadRequest("Vui lòng nhập nội dung phản hồi");

        var x = await Lay(user.Id, thang);
        var moLai = x is not null && x.TrangThai is XacNhanStatus.DaSua or XacNhanStatus.GvDongY or XacNhanStatus.DaDong;
        if (x is null)
        {
            x = new XacNhanLuong { NguoiDungId = user.Id, Thang = thang };
            db.XacNhanLuongs.Add(x);
        }
        await CapNhatLuong(x, user.Id, tu, den);
        x.TrangThai = XacNhanStatus.PhanHoi;
        x.NoiDung = noiDung;
        x.DaXem = false;
        GhiLichSu(x, user, moLai ? HanhDongPhanHoiLuong.VanSai : HanhDongPhanHoiLuong.BaoSai, noiDung);
        await db.SaveChangesAsync();

        await BaoNhanSu(user, x, moLai ? "Giáo viên báo lương vẫn sai" : "Phản hồi lương mới",
            $"{user.HoTen} {(moLai ? "báo lương vẫn sai" : "báo sai lương")} tháng {x.Thang}: {noiDung}");
        return moLai ? "Đã gửi lại phản hồi. Trung tâm sẽ kiểm tra tiếp." : "Đã gửi phản hồi tới admin";
    }

    // ───────────────────────── Phía nhân sự / quản lý ─────────────────────────

    /// <summary>Nhân sự sửa xong: chuyển sang chờ GV kiểm tra và báo GV.</summary>
    public async Task DaSua(NguoiDung user, Guid id, string? ghiChu)
    {
        var x = await LayTheoId(id);
        if (x.TrangThai != XacNhanStatus.PhanHoi) throw ApiException.BadRequest("Chỉ báo đã sửa được phản hồi đang chờ xử lý");
        ghiChu = Gon(ghiChu);
        x.TrangThai = XacNhanStatus.DaSua;
        x.DaXem = true;
        GhiLichSu(x, user, HanhDongPhanHoiLuong.DaSua, ghiChu);
        await db.SaveChangesAsync();
        await GuiAnToan(x.NguoiDungId, "Lương đã được sửa",
            $"Trung tâm đã sửa lương tháng {x.Thang} theo phản hồi của bạn{(ghiChu is null ? "" : $": {ghiChu}")}. " +
            "Vui lòng vào Lương của tôi kiểm tra và xác nhận đúng hoặc báo vẫn sai.", x.Id);
    }

    /// <summary>GV đã xác nhận đúng: nhân sự/quản lý đóng ticket.</summary>
    public async Task Dong(NguoiDung user, Guid id, string? ghiChu)
    {
        var x = await LayTheoId(id);
        if (x.TrangThai != XacNhanStatus.GvDongY) throw ApiException.BadRequest("Chỉ đóng được phản hồi giáo viên đã xác nhận đúng");
        ghiChu = Gon(ghiChu);
        x.TrangThai = XacNhanStatus.DaDong;
        x.DaXem = true;
        GhiLichSu(x, user, HanhDongPhanHoiLuong.Dong, ghiChu);
        await db.SaveChangesAsync();
        await GuiAnToan(x.NguoiDungId, "Phản hồi lương đã đóng",
            $"Phản hồi lương tháng {x.Thang} của bạn đã được đóng.{(ghiChu is null ? "" : $" Ghi chú: {ghiChu}")}", x.Id);
    }

    // ───────────────────────── Tiện ích ─────────────────────────

    private Task<XacNhanLuong?> Lay(Guid userId, string thang) =>
        db.XacNhanLuongs.OrderBy(x => x.Id).FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.Thang == thang);

    private async Task<XacNhanLuong> LayTheoId(Guid id) =>
        await db.XacNhanLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);

    private async Task CapNhatLuong(XacNhanLuong x, Guid userId, DateTimeOffset tu, DateTimeOffset den)
    {
        var l = await luong.LuongMotNguoi(userId, tu, den);
        x.LuongTinh = (decimal)(l?.Luong ?? 0);
        x.SoLuong = (int)Math.Round(l?.SoLuong ?? 0);
    }

    private void GhiLichSu(XacNhanLuong x, NguoiDung user, string hanhDong, string? noiDung) =>
        db.PhanHoiLuongLichSus.Add(new PhanHoiLuongLichSu
        {
            XacNhanLuongId = x.Id, NguoiDungId = user.Id, TenNguoi = user.HoTen, HanhDong = hanhDong, NoiDung = noiDung,
        });

    private static string? Gon(string? s)
    {
        var v = s?.Trim();
        if (string.IsNullOrEmpty(v)) return null;
        if (v.Length > 2000) throw ApiException.BadRequest("Ghi chú dài quá 2000 ký tự");
        return v;
    }

    /// <summary>Báo Admin và Quản lý đang hoạt động (những người xem hộp thư phản hồi lương).</summary>
    private async Task BaoNhanSu(NguoiDung tu, XacNhanLuong x, string tieuDe, string noiDung)
    {
        var nhan = await db.NguoiDungs.AsNoTracking()
            .Where(u => u.Id != tu.Id && u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.Admin || v.Ma == Roles.QuanLy))
            .Select(u => u.Id).ToListAsync();
        foreach (var id in nhan) await GuiAnToan(id, tieuDe, noiDung, x.Id);
    }

    private async Task GuiAnToan(Guid nguoiNhan, string tieuDe, string noiDung, Guid id)
    {
        try
        {
            await thongBao.Gui(nguoiNhan, LoaiThongBao.Chung, tieuDe, noiDung,
                new Dictionary<string, object?> { ["loai"] = "phan_hoi_luong", ["xac_nhan_luong_id"] = id });
        }
        catch (DbUpdateException e)
        {
            log.LogWarning(e, "Không gửi được thông báo phản hồi lương {Id} tới {User}", id, nguoiNhan);
        }
    }
}
