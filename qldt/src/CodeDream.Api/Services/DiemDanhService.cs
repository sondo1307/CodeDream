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
            .ToDictionaryAsync(d => d.HocVienId, d => (d.Id, d.TrangThai, d.GhiChu, d.GioVao));
        var idsHv = input.Items!.Select(i => Guid.TryParse(i.HocVienId, out var g) ? g : Guid.Empty).ToList();
        var tenHv = await db.HocViens.IgnoreQueryFilters().AsNoTracking()
            .Where(h => idsHv.Contains(h.Id)).ToDictionaryAsync(h => h.Id, h => h.HoTen);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            // Khoá dòng buổi học trước (cùng thứ tự với điểm danh online A3: buoi_hoc rồi diem_danh) để hai bên không deadlock.
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM buoi_hoc WHERE id = {buoiId} FOR UPDATE");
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
                // Không gửi ghi chú và trạng thái không đổi: giữ ghi chú + giờ vào cũ (vd dấu "… (lớp online)" do lớp học online ghi).
                var giuCu = item.GhiChu is null;
                if (giuCu && cu.TryGetValue(hvId, out var c1) && c1.TrangThai == dd.TrangThai)
                {
                    dd.GhiChu = c1.GhiChu ?? "";
                    dd.GioVao = c1.GioVao;
                }

                // Upsert theo ràng buộc unique (buoi_hoc_id, hoc_vien_id). Như Go, bản ghi trả về mang id mới
                // chứ không phải id dòng đã có, và không đụng deleted_at của dòng cũ.
                var gioVao = new NpgsqlParameter("gio_vao", NpgsqlDbType.TimestampTz) { Value = (object?)dd.GioVao?.ToUniversalTime() ?? DBNull.Value };
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO diem_danh (id, created_at, updated_at, buoi_hoc_id, hoc_vien_id, trang_thai, ghi_chu, gio_vao)
                    VALUES ({dd.Id}, {now.ToUniversalTime()}, {now.ToUniversalTime()}, {buoiId}, {hvId}, {dd.TrangThai}, {dd.GhiChu}, {gioVao})
                    ON CONFLICT (buoi_hoc_id, hoc_vien_id) DO UPDATE SET
                        trang_thai = excluded.trang_thai,
                        ghi_chu = CASE WHEN {giuCu} AND diem_danh.trang_thai = excluded.trang_thai THEN diem_danh.ghi_chu ELSE excluded.ghi_chu END,
                        gio_vao = CASE WHEN {giuCu} AND diem_danh.trang_thai = excluded.trang_thai THEN diem_danh.gio_vao ELSE excluded.gio_vao END,
                        updated_at = excluded.updated_at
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

    /// <summary>Một dòng điểm danh cho API tích hợp (DiemDanhTichHop, hoc-online/docs/thiet-ke.md A2).</summary>
    public static object DongTichHop(DiemDanh d) => new
    {
        HocVienId = d.HocVienId,
        TrangThai = d.TrangThai,
        GioVao = d.GioVao?.ToOffset(Vn.Offset),
        GhiChu = d.GhiChu ?? "",
        TuLopOnline = DiemDanhOnline.LaCuaLopOnline(d.TrangThai, d.GhiChu),
        UpdatedAt = d.UpdatedAt.ToOffset(Vn.Offset),
    };

    /// <summary>Mọi dòng điểm danh chưa xoá mềm của buổi, dạng tích hợp.</summary>
    public async Task<List<object>> DanhSachTichHop(Guid buoiId) =>
        (await db.DiemDanhs.AsNoTracking().Where(d => d.BuoiHocId == buoiId).OrderBy(d => d.CreatedAt).ThenBy(d => d.HocVienId).ToListAsync())
        .Select(DongTichHop).ToList();

    /// <summary>
    /// Lớp học online ghi điểm danh (hoc-online/docs/thiet-ke.md A3): luật từng dòng ở <see cref="DiemDanhOnline.QuyetDinh"/>,
    /// không bao giờ đè dòng do người ghi; <c>ket_thuc</c> = chốt: em ghi danh chưa có dòng thành vắng (có phép nếu đơn báo nghỉ đã duyệt).
    /// Một transaction, khoá dòng buổi học (các lần ghi online của cùng buổi xếp hàng). Không đi qua <see cref="DiemDanhBuoi"/>.
    /// </summary>
    public async Task<object> DiemDanhOnlineBuoi(Guid buoiId, DiemDanhOnlineInput input)
    {
        static ApiException Sai(string m) => ApiException.BadRequest("Dữ liệu điểm danh online không hợp lệ: " + m);

        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId)
            ?? throw ApiException.NotFound("Không tìm thấy buổi học");
        buoi.LopHoc = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == buoi.LopHocId)
            ?? throw ApiException.NotFound("Không tìm thấy buổi học");
        var ngayGio = buoi.NgayGio;
        var ketThucBuoi = ngayGio.AddMinutes(buoi.ThoiLuong ?? 90);

        // 400: kiểm cả yêu cầu trước khi ghi gì.
        var items = input.Items ?? [];
        if (items.Count > 500) throw Sai("tối đa 500 dòng");
        var yeuCau = new List<(Guid HvId, string TrangThai, DateTimeOffset? GioVao)>();
        foreach (var it in items)
        {
            if (!Guid.TryParse(it.HocVienId, out var hvId)) throw Sai($"hoc_vien_id \"{it.HocVienId}\" sai");
            var tt = it.TrangThai ?? "";
            DateTimeOffset? g = null;
            if (!DiemDanhOnline.YeuCauHopLe.Contains(tt)) throw Sai($"trang_thai \"{tt}\" không dùng được");
            if (tt is DiemDanhStatus.CoMat or DiemDanhStatus.Tre)
            {
                if (string.IsNullOrWhiteSpace(it.GioVao)) throw Sai($"thiếu gio_vao ({tt})");
                g = DiemDanhOnline.DocGio(it.GioVao) ?? throw Sai("gio_vao phải là ISO 8601 có độ lệch múi giờ");
                if (g < ngayGio.AddMinutes(-120) || g > ketThucBuoi.AddMinutes(240)) throw Sai("gio_vao ngoài khoảng giờ của buổi học");
                // Muộn dưới 1 phút (vd giờ buổi vừa đổi, lớp online chưa biết): ghi co_mat, không bỏ cả yêu cầu.
                if (tt == DiemDanhStatus.Tre && DiemDanhOnline.PhutMuon(g.Value, ngayGio) < 1) tt = DiemDanhStatus.CoMat;
            }
            yeuCau.Add((hvId, tt, g));
        }
        // Trùng học viên: lấy dòng cuối.
        yeuCau = yeuCau.GroupBy(y => y.HvId).Select(g => g.Last()).ToList();

        // 409: theo buổi và giờ.
        var bayGio = Vn.Now;
        if (buoi.TrangThai == BuoiStatus.Huy) throw ApiException.Conflict("Buổi học đã hủy, không điểm danh được");
        if (buoi.LopHoc.HinhThuc != HinhThuc.Online) throw ApiException.Conflict("Lớp này không học online");
        if (bayGio < ngayGio.AddMinutes(-120)) throw ApiException.Conflict("Chưa đến giờ học");
        if (bayGio > ketThucBuoi.AddHours(48)) throw ApiException.Conflict("Đã quá hạn ghi điểm danh online (48 giờ sau buổi học)");
        if (input.KetThuc && bayGio < ngayGio) throw ApiException.Conflict("Buổi học chưa bắt đầu, chưa chốt điểm danh được");

        var dangHoc = (await db.GhiDanhs.AsNoTracking()
            .Where(g => g.LopHocId == buoi.LopHocId && g.TrangThai == GhiDanhStatus.DangHoc)
            .Select(g => g.HocVienId).ToListAsync()).ToHashSet();
        var idsHv = dangHoc.Concat(yeuCau.Select(y => y.HvId)).Distinct().ToList();
        var tenHv = await db.HocViens.IgnoreQueryFilters().AsNoTracking()
            .Where(h => idsHv.Contains(h.Id)).ToDictionaryAsync(h => h.Id, h => h.HoTen);

        var now = Vn.Now;
        var nowUtc = now.ToUniversalTime();
        var ketQua = new List<object>();
        var vangDs = new List<Guid>();
        void Them(Guid hvId, string yc, string kq, string? lyDo) =>
            ketQua.Add(new { HocVienId = hvId, YeuCau = yc, KetQua = kq, LyDo = lyDo });

        static System.Text.Json.Nodes.JsonObject ThayDoi(string? ttCu, string? gcCu, string? ttMoi, string? gcMoi)
        {
            var o = new System.Text.Json.Nodes.JsonObject();
            if (ttCu != ttMoi) o["trang_thai"] = new System.Text.Json.Nodes.JsonArray(ttCu, ttMoi);
            if ((gcCu ?? "") != (gcMoi ?? "")) o["ghi_chu"] = new System.Text.Json.Nodes.JsonArray(gcCu, gcMoi);
            return o;
        }

        // Ghi một dòng: chưa từng có → INSERT … DO NOTHING; có (kể cả xoá mềm) → UPDATE có điều kiện updated_at.
        // false = người vừa ghi/sửa dòng này (không đè).
        async Task<bool> Ghi(Guid hvId, DiemDanh? cu, string tt, string ghiChu, DateTimeOffset? gio)
        {
            var gioVao = new NpgsqlParameter("gio_vao", NpgsqlDbType.TimestampTz) { Value = (object?)gio?.ToUniversalTime() ?? DBNull.Value };
            int n;
            var id = cu?.Id ?? Guid.NewGuid();
            if (cu is null)
            {
                n = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO diem_danh (id, created_at, updated_at, buoi_hoc_id, hoc_vien_id, trang_thai, ghi_chu, gio_vao)
                    VALUES ({id}, {nowUtc}, {nowUtc}, {buoiId}, {hvId}, {tt}, {ghiChu}, {gioVao})
                    ON CONFLICT (buoi_hoc_id, hoc_vien_id) DO NOTHING
                    """);
            }
            else
            {
                n = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE diem_danh SET trang_thai = {tt}, ghi_chu = {ghiChu}, gio_vao = {gioVao},
                        updated_at = {nowUtc}, deleted_at = NULL
                    WHERE id = {cu.Id} AND updated_at = {cu.UpdatedAt.ToUniversalTime()}
                    """);
            }
            if (n == 0) return false;
            var song = cu is { DeletedAt: null };
            db.ThemNhatKy(song ? HanhDongNhatKy.Sua : HanhDongNhatKy.Tao, "diem_danh", id, tenHv.GetValueOrDefault(hvId),
                ThayDoi(song ? cu!.TrangThai : null, song ? cu!.GhiChu : null, tt, ghiChu));
            return true;
        }

        async Task<bool> Xoa(Guid hvId, DiemDanh cu)
        {
            var n = await db.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM diem_danh WHERE id = {cu.Id} AND updated_at = {cu.UpdatedAt.ToUniversalTime()}");
            if (n == 0) return false;
            db.ThemNhatKy(HanhDongNhatKy.Xoa, "diem_danh", cu.Id, tenHv.GetValueOrDefault(hvId), ThayDoi(cu.TrangThai, cu.GhiChu, null, null));
            return true;
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM buoi_hoc WHERE id = {buoiId} FOR UPDATE");
            var dongs = await db.DiemDanhs.IgnoreQueryFilters().AsNoTracking().Where(d => d.BuoiHocId == buoiId)
                .ToDictionaryAsync(d => d.HocVienId);

            foreach (var (hvId, tt, g) in yeuCau)
            {
                if (!dangHoc.Contains(hvId))
                {
                    Them(hvId, tt, DiemDanhOnline.BoQua, DiemDanhOnline.KhongThuocLop);
                    continue;
                }
                dongs.TryGetValue(hvId, out var cu);
                var h = cu is { DeletedAt: null } ? new DiemDanhOnline.Dong(cu.TrangThai, cu.GhiChu, cu.GioVao) : null;
                var qd = DiemDanhOnline.QuyetDinh(tt, g, ngayGio, h);
                var (kq, lyDo) = (qd.KetQua, qd.LyDo);
                if (kq == DiemDanhOnline.DaGhi && !await Ghi(hvId, cu, qd.TrangThai!, qd.GhiChu!, qd.GioVao))
                    (kq, lyDo) = (DiemDanhOnline.GiuNguyen, DiemDanhOnline.NguoiDaGhi);
                else if (kq == DiemDanhOnline.DaXoa && !await Xoa(hvId, cu!))
                    (kq, lyDo) = (DiemDanhOnline.GiuNguyen, DiemDanhOnline.NguoiDaGhi);
                Them(hvId, tt, kq, lyDo);
            }

            if (input.KetThuc)
            {
                var con = await db.DiemDanhs.IgnoreQueryFilters().AsNoTracking().Where(d => d.BuoiHocId == buoiId)
                    .ToDictionaryAsync(d => d.HocVienId);
                var coDon = (await db.DonBaoNghis.AsNoTracking()
                    .Where(d => d.BuoiHocId == buoiId && d.TrangThai == BaoNghiStatus.DaDuyet)
                    .Select(d => d.HocVienId).ToListAsync()).ToHashSet();
                foreach (var hvId in dangHoc.OrderBy(id => tenHv.GetValueOrDefault(id) ?? "").ThenBy(id => id))
                {
                    con.TryGetValue(hvId, out var cu);
                    if (cu is { DeletedAt: null }) continue; // dòng đã có (của ai cũng vậy) giữ nguyên
                    var tt = coDon.Contains(hvId) ? DiemDanhStatus.CoPhep : DiemDanhStatus.Vang;
                    if (await Ghi(hvId, cu, tt, DiemDanhOnline.GhiChuChuan(tt, null, ngayGio), null))
                    {
                        Them(hvId, DiemDanhStatus.Vang, DiemDanhOnline.DaGhi, null);
                        if (tt == DiemDanhStatus.Vang) vangDs.Add(hvId);
                    }
                    else Them(hvId, DiemDanhStatus.Vang, DiemDanhOnline.GiuNguyen, DiemDanhOnline.NguoiDaGhi);
                }
                // Đánh dấu đã dạy qua change tracker (có trong nhật ký); buổi dạy bù giữ day_bu.
                if (await db.BuoiHocs.FirstOrDefaultAsync(b => b.Id == buoiId) is { TrangThai: BuoiStatus.TheoKeHoach } b)
                    b.TrangThai = BuoiStatus.DaDay;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            throw ApiException.ServerError("Không ghi được điểm danh online: " + DbLoi.Msg(e));
        }

        // Báo phụ huynh đúng những em vừa được ghi vắng trong yêu cầu này (ngoài transaction).
        await BaoVang(buoi, vangDs);
        return new { BuoiId = buoiId, KetQua = ketQua, DiemDanh = await DanhSachTichHop(buoiId) };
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
                new Dictionary<string, object> { ["buoi_hoc_id"] = buoi.Id.ToString(), ["loai"] = "diem_danh" }, buoi.Id);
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
