using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

namespace CodeDream.Api.Services;

public class DiemDanhService(AppDb db, ThongBaoService thongBao)
{
    /// <summary>
    /// Ghi điểm danh cả buổi (upsert theo buổi+học viên) và lưu nội dung đã dạy.
    /// Tự động báo phụ huynh khi học sinh vắng (FR-DD-01/02/03). <paramref name="user"/> null: dữ liệu mẫu, bỏ kiểm tra quyền.
    /// </summary>
    public async Task<List<DiemDanh>> DiemDanhBuoi(NguoiDung? user, Guid buoiId, DiemDanhBuoiInput input)
    {
        static ApiException Loi(string m) => ApiException.ServerError("Không điểm danh được: " + m);

        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId)
            ?? throw ApiException.NotFound("Không tìm thấy buổi học");
        if (user is not null) await db.KiemTraBuoi(user, buoi, ghi: true);
        if (buoi.TrangThai == BuoiStatus.Huy) throw ApiException.BadRequest("Buổi học đã hủy, không điểm danh được");
        // Chỉ điểm danh khi buổi học đã bắt đầu.
        if (Vn.Now < buoi.NgayGio)
            throw ApiException.BadRequest($"Chưa đến giờ học, chỉ điểm danh được từ {buoi.NgayGio.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        buoi.LopHoc = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == buoi.LopHocId);

        var ketQua = new List<DiemDanh>();
        var vangDs = new List<Guid>();

        // Trạng thái cũ để ghi nhật ký (upsert bằng SQL thô không đi qua change tracker).
        var cu = await db.DiemDanhs.IgnoreQueryFilters().AsNoTracking().Where(d => d.BuoiHocId == buoiId)
            .ToDictionaryAsync(d => d.HocVienId, d => (d.Id, d.TrangThai, d.GhiChu));
        var idsHv = input.Items!.Select(i => Guid.TryParse(i.HocVienId, out var g) ? g : Guid.Empty).ToList();
        var tenHv = await db.HocViens.IgnoreQueryFilters().AsNoTracking()
            .Where(h => idsHv.Contains(h.Id)).ToDictionaryAsync(h => h.Id, h => h.HoTen);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            // Một học viên gửi trùng nhiều dòng thì lấy dòng cuối (như upsert lần cuối thắng), nhật ký theo đúng kết quả cuối.
            foreach (var item in input.Items!.GroupBy(i => i.HocVienId).Select(g => g.Last()))
            {
                if (!Guid.TryParse(item.HocVienId, out var hvId)) throw Loi($"hoc_vien_id không hợp lệ: {item.HocVienId}");
                var trangThaiGui = item.TrangThai ?? "";
                var now = Vn.Now;
                var dd = new DiemDanh
                {
                    Id = Guid.NewGuid(), BuoiHocId = buoiId, HocVienId = hvId,
                    // GORM thay giá trị rỗng bằng default của cột.
                    TrangThai = trangThaiGui == "" ? DiemDanhStatus.CoMat : trangThaiGui,
                    GhiChu = item.GhiChu ?? "", CreatedAt = now, UpdatedAt = now,
                };
                if (trangThaiGui is DiemDanhStatus.CoMat or DiemDanhStatus.Tre) dd.GioVao = now;

                // Upsert theo ràng buộc unique (buoi_hoc_id, hoc_vien_id). Như Go, bản ghi trả về mang id mới
                // chứ không phải id dòng đã có, và không đụng deleted_at của dòng cũ.
                var gioVao = new NpgsqlParameter("gio_vao", NpgsqlDbType.TimestampTz) { Value = (object?)dd.GioVao?.ToUniversalTime() ?? DBNull.Value };
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO diem_danh (id, created_at, updated_at, buoi_hoc_id, hoc_vien_id, trang_thai, ghi_chu, gio_vao)
                    VALUES ({dd.Id}, {now.ToUniversalTime()}, {now.ToUniversalTime()}, {buoiId}, {hvId}, {dd.TrangThai}, {dd.GhiChu}, {gioVao})
                    ON CONFLICT (buoi_hoc_id, hoc_vien_id) DO UPDATE SET
                        trang_thai = excluded.trang_thai, ghi_chu = excluded.ghi_chu,
                        gio_vao = excluded.gio_vao, updated_at = excluded.updated_at
                    """);
                ketQua.Add(dd);
                if (trangThaiGui == DiemDanhStatus.Vang) vangDs.Add(hvId);

                var co = cu.TryGetValue(hvId, out var c0);
                var tdDd = new System.Text.Json.Nodes.JsonObject();
                if (!co || c0.TrangThai != dd.TrangThai) tdDd["trang_thai"] = new System.Text.Json.Nodes.JsonArray(co ? c0.TrangThai : null, dd.TrangThai);
                if ((co ? c0.GhiChu ?? "" : "") != (dd.GhiChu ?? "")) tdDd["ghi_chu"] = new System.Text.Json.Nodes.JsonArray(co ? c0.GhiChu : null, dd.GhiChu);
                if (tdDd.Count > 0)
                    db.ThemNhatKy(co ? HanhDongNhatKy.Sua : HanhDongNhatKy.Tao, "diem_danh", co ? c0.Id : dd.Id, tenHv.GetValueOrDefault(hvId), tdDd);
            }

            // Lưu nội dung đã dạy + đánh dấu buổi đã dạy (qua change tracker để có trong nhật ký).
            var noiDung = input.NoiDung ?? "";
            if (await db.BuoiHocs.FirstOrDefaultAsync(b => b.Id == buoiId) is { } b)
            {
                b.TrangThai = BuoiStatus.DaDay;
                if (noiDung != "") b.NoiDung = noiDung;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            throw Loi(DbLoi.Msg(e));
        }

        // Tự động báo phụ huynh các học sinh vắng (ngoài transaction).
        await BaoVang(buoi, vangDs);
        return ketQua;
    }

    private async Task BaoVang(BuoiHoc buoi, List<Guid> vangDs)
    {
        if (vangDs.Count == 0) return;
        var tenLop = buoi.LopHoc?.Ten ?? "";
        var ngay = buoi.NgayGio.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture);
        foreach (var hvId in vangDs)
        {
            await thongBao.GuiChoPhuHuynhCuaHocVien(hvId, LoaiThongBao.Vang,
                "Con vắng mặt buổi học",
                $"Học sinh vắng buổi học lớp {tenLop} lúc {ngay}.",
                new Dictionary<string, object> { ["buoi_hoc_id"] = buoi.Id.ToString(), ["loai"] = "diem_danh" });
        }
    }

    /// <summary>Điểm danh của một buổi.</summary>
    public async Task<List<DiemDanh>> DanhSachTheoBuoi(NguoiDung user, Guid buoiId)
    {
        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId)
            ?? throw ApiException.NotFound("Không tìm thấy buổi học");
        await db.KiemTraBuoi(user, buoi, ghi: false);
        var ds = await db.DiemDanhs.AsNoTracking().Where(d => d.BuoiHocId == buoiId).ToListAsync();
        await db.Preload<DiemDanh, HocVien>(ds, d => d.HocVienId, (d, h) => d.HocVien = h);
        return ds;
    }

    /// <summary>Chuyên cần của một học viên (toàn bộ hoặc theo lớp).</summary>
    public async Task<ThongKeChuyenCan> ThongKeTheoHocVien(Guid hvId, Guid? lopId)
    {
        // Join thô như Go: buổi đã xóa mềm vẫn được tính. IgnoreQueryFilters áp cho cả truy vấn nên tự lọc điểm danh.
        var q = db.DiemDanhs.AsNoTracking().IgnoreQueryFilters().Where(d => d.DeletedAt == null && d.HocVienId == hvId);
        if (lopId is not null)
            q = q.Where(d => db.BuoiHocs.Where(b => b.LopHocId == lopId).Select(b => b.Id).Contains(d.BuoiHocId));

        var rows = await q.GroupBy(d => d.TrangThai).Select(g => new { TrangThai = g.Key, Sl = g.Count() }).ToListAsync();
        var tk = new ThongKeChuyenCan();
        foreach (var r in rows)
        {
            switch (r.TrangThai)
            {
                case DiemDanhStatus.CoMat: tk.CoMat = r.Sl; break;
                case DiemDanhStatus.Vang: tk.Vang = r.Sl; break;
                case DiemDanhStatus.Tre: tk.Tre = r.Sl; break;
                case DiemDanhStatus.CoPhep: tk.CoPhep = r.Sl; break;
            }
        }
        tk.TongBuoi = tk.CoMat + tk.Vang + tk.Tre + tk.CoPhep;
        if (tk.TongBuoi > 0) tk.TyLe = (double)(tk.CoMat + tk.Tre) / tk.TongBuoi * 100;
        return tk;
    }

    /// <summary>Tổng hợp chuyên cần toàn lớp; khóa JSON sắp theo byte như map của Go.</summary>
    public async Task<SortedDictionary<string, ThongKeChuyenCan>> ThongKeTheoLop(Guid lopId)
    {
        var gds = await db.GhiDanhs.AsNoTracking().Where(g => g.LopHocId == lopId).ToListAsync();
        await db.Preload<GhiDanh, HocVien>(gds, g => g.HocVienId, (g, h) => g.HocVien = h);
        var kq = new SortedDictionary<string, ThongKeChuyenCan>(StringComparer.Ordinal);
        foreach (var gd in gds)
        {
            var tk = await ThongKeTheoHocVien(gd.HocVienId, lopId);
            kq[gd.HocVien?.HoTen ?? gd.HocVienId.ToString()] = tk;
        }
        return kq;
    }
}
