using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class ThongBaoService(AppDb db, ILogger<ThongBaoService>? log = null, NhacTuDongService? zalo = null)
{
    /// <summary>Tạo thông báo cho một người dùng và đẩy push FCM (giai đoạn đầu: stub log).</summary>
    public async Task<ThongBao> Gui(Guid nguoiNhanId, string loai, string tieuDe, string noiDung, object? duLieu)
    {
        // Không có payload → "{}" (cột jsonb, không phải NULL).
        var payload = "{}";
        if (duLieu is not null)
        {
            try { payload = JsonSerializer.Serialize(duLieu, CodeDream.Shared.Json.Options); }
            catch (NotSupportedException) { }
        }
        var tb = new ThongBao
        {
            NguoiNhanId = nguoiNhanId, Loai = loai, TieuDe = tieuDe, NoiDung = noiDung,
            TrangThai = LoaiThongBao.ChuaDoc, DuLieu = payload,
        };
        db.ThongBaos.Add(tb);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            db.Entry(tb).State = EntityState.Detached; // không để bản ghi lỗi kẹt lại trong change tracker
            throw;
        }
        await PushFcm(nguoiNhanId, tieuDe, noiDung);
        return tb;
    }

    /// <summary>Gửi tới mọi tài khoản phụ huynh của học viên (FR-DD-03, FR-TC-04); trả về số thông báo đã gửi.</summary>
    /// <param name="buoiHocId">Buổi liên quan (báo vắng), để mẫu tin Zalo có {lop}, {gio}, {ngay}…</param>
    public async Task<int> GuiChoPhuHuynhCuaHocVien(Guid hocVienId, string loai, string tieuDe, string noiDung, object? duLieu, Guid? buoiHocId = null)
    {
        var userIds = await db.Database.SqlQuery<Guid>($"""
            SELECT ph.user_id AS "Value"
            FROM phu_huynh ph
            JOIN hocvien_phuhuynh hp ON hp.phu_huynh_id = ph.id
            WHERE hp.hoc_vien_id = {hocVienId} AND ph.user_id IS NOT NULL AND ph.deleted_at IS NULL
            """).ToListAsync();

        // Nếu học viên có tài khoản riêng, gửi luôn cho em.
        var hvUser = await db.HocViens.AsNoTracking().Where(x => x.Id == hocVienId).Select(x => x.UserId).FirstOrDefaultAsync();
        if (hvUser is { } u) userIds.Add(u);

        var dem = 0;
        foreach (var uid in userIds)
        {
            try
            {
                await Gui(uid, loai, tieuDe, noiDung, duLieu);
                dem++;
            }
            catch (DbUpdateException) { }
        }

        // Gửi kèm qua Zalo OA theo cấu hình "Tự động gửi" (báo vắng, báo cáo tiến độ), kể cả phụ huynh chưa có tài khoản app.
        if (zalo is not null) await zalo.GuiTheoSuKien(loai, hocVienId, tieuDe, noiDung, buoiHocId);
        return dem;
    }

    public async Task<(List<ThongBao> Ds, long Tong)> DanhSachCuaToi(Guid userId, PhanTrang p)
    {
        var q = db.ThongBaos.AsNoTracking().Where(x => x.NguoiNhanId == userId);
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        return (ds, tong);
    }

    public Task<long> DemChuaDoc(Guid userId) =>
        db.ThongBaos.Where(x => x.NguoiNhanId == userId && x.TrangThai == LoaiThongBao.ChuaDoc).LongCountAsync();

    public async Task DanhDauDaDoc(Guid userId, Guid tbId)
    {
        var now = Vn.Now;
        await db.ThongBaos.Where(x => x.Id == tbId && x.NguoiNhanId == userId).ExecuteUpdateAsync(s => s
            .SetProperty(x => x.TrangThai, LoaiThongBao.DaDoc)
            .SetProperty(x => x.NgayDoc, (DateTimeOffset?)now)
            .SetProperty(x => x.UpdatedAt, now));
    }

    public async Task DanhDauTatCaDaDoc(Guid userId)
    {
        var now = Vn.Now;
        await db.ThongBaos.Where(x => x.NguoiNhanId == userId && x.TrangThai == LoaiThongBao.ChuaDoc).ExecuteUpdateAsync(s => s
            .SetProperty(x => x.TrangThai, LoaiThongBao.DaDoc)
            .SetProperty(x => x.NgayDoc, (DateTimeOffset?)now)
            .SetProperty(x => x.UpdatedAt, now));
    }

    /// <summary>Lưu/cập nhật token FCM (upsert theo fcm_token). Như Assign của GORM: nen_tang rỗng thì giữ nguyên.</summary>
    public async Task DangKyThietBi(Guid userId, string token, string nenTang)
    {
        var tb = await db.ThietBis.OrderBy(x => x.Id).FirstOrDefaultAsync(x => x.FcmToken == token);
        if (tb is null)
        {
            db.ThietBis.Add(new ThietBi { NguoiDungId = userId, FcmToken = token, NenTang = nenTang });
        }
        else
        {
            tb.NguoiDungId = userId;
            if (nenTang != "") tb.NenTang = nenTang;
            tb.UpdatedAt = Vn.Now;
        }
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw ApiException.ServerError("Không đăng ký được thiết bị");
        }
    }

    /// <summary>Stub đẩy push FCM: chỉ ghi log; sẽ thay bằng FCM Admin SDK khi có service account.</summary>
    private async Task PushFcm(Guid userId, string tieuDe, string noiDung)
    {
        var soToken = await db.ThietBis.CountAsync(x => x.NguoiDungId == userId);
        if (soToken == 0) return;
        log?.LogInformation("[FCM stub] -> user={User} | {TieuDe}: {NoiDung} | tokens={Tokens}", userId, tieuDe, noiDung, soToken);
    }
}
