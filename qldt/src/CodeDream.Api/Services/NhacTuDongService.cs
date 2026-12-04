using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Nhắc tự động qua Zalo OA (qldt/docs/nhac-tu-dong.md):
/// <list type="bullet">
/// <item><b>Nhắc lịch học</b>: trước giờ học N phút, báo phụ huynh và/hoặc học sinh.</item>
/// <item><b>Nhắc BTVN</b>: trước giờ học buổi sau N phút, hỏi web học code xem em đã làm đúng bao nhiêu bài BTVN giao ở buổi trước
///   (<see cref="BuoiHoc.BtvnHocCode"/>), báo "chưa làm / đã làm x/y" kèm link bài.</item>
/// </list>
/// <see cref="NhacTuDongNen"/> gọi <see cref="QuetVaGui"/> mỗi phút. Mỗi (loại, buổi, học viên) chỉ nhắc một lần: dòng
/// <see cref="NhacTuDong"/> được ghi (giữ chỗ) trước khi gửi, chỉ mục duy nhất chặn gửi trùng.
/// </summary>
public class NhacTuDongService(AppDb db, ZaloService zalo, HocCodeClient hocCode, AppConfig cfgApp, ILogger<NhacTuDongService> log)
{
    public const string NguoiNhanPhuHuynh = "phu_huynh", NguoiNhanHocSinh = "hoc_sinh", NguoiNhanGiaoVien = "giao_vien";

    /// <summary>Dòng còn "đang gửi" quá lâu = máy dừng giữa lượt; đánh dấu lỗi (không gửi lại để khỏi trùng).</summary>
    public static readonly TimeSpan HanDangGui = TimeSpan.FromMinutes(15);

    // ---------- Cấu hình ----------

    public async Task<CauHinhNhacTuDong> DocCauHinh(CancellationToken ct = default)
    {
        var rows = await db.CauHinhs.AsNoTracking().Where(x => x.Ma == CauHinhMa.NhacTuDong || x.Ma == CauHinhMa.ZaloLoaiGui)
            .ToDictionaryAsync(x => x.Ma, x => x.GiaTri, ct);
        var raw = rows.GetValueOrDefault(CauHinhMa.NhacTuDong);
        CauHinhNhacTuDong cfg;
        JsonElement? goc = null;
        try
        {
            cfg = string.IsNullOrWhiteSpace(raw) ? new() : JsonSerializer.Deserialize<CauHinhNhacTuDong>(raw, Json.Options) ?? new();
            if (!string.IsNullOrWhiteSpace(raw)) goc = JsonDocument.Parse(raw).RootElement.Clone();
        }
        catch (JsonException e)
        {
            log.LogWarning(e, "Cấu hình nhắc tự động hỏng, dùng mặc định");
            cfg = new();
        }

        // Báo vắng / tiến độ trước đây bật tắt bằng "Gửi kèm qua Zalo" (zalo_loai_gui). Chưa lưu cấu hình mới cho hai mục này
        // thì theo lựa chọn cũ, để ai đã tắt không bị bật lại.
        if (rows.TryGetValue(CauHinhMa.ZaloLoaiGui, out var cu))
        {
            var loaiCu = cu.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var (ma, khoa) in new[] { (HanhDongZalo.BaoVang, "bao_vang"), (HanhDongZalo.BaoTienDo, "bao_tien_do") })
                if (goc is not { } g || !g.TryGetProperty(khoa, out _))
                    cfg.Lay(ma).Bat = loaiCu.Contains(ma);
        }
        return cfg;
    }

    public async Task<CauHinhNhacTuDong> LuuCauHinh(CauHinhNhacTuDong? input)
    {
        var sach = LuatNhac.KiemTra(input);
        var json = JsonSerializer.Serialize(sach, Json.Options);
        var ch = await db.CauHinhs.FirstOrDefaultAsync(x => x.Ma == CauHinhMa.NhacTuDong);
        if (ch is null) db.CauHinhs.Add(new CauHinh { Ma = CauHinhMa.NhacTuDong, GiaTri = json });
        else ch.GiaTri = json;
        await db.SaveChangesAsync();
        return sach;
    }

    // ---------- Lập kế hoạch: ai cần nhắc lúc này ----------

    /// <summary>Một học viên (gửi em + phụ huynh) hoặc một giáo viên cần nhắc về một buổi.</summary>
    private sealed class Viec
    {
        public required string Loai { get; init; }
        public required BuoiHoc Buoi { get; init; }
        public required LopHoc Lop { get; init; }
        public Guid? HocVienId { get; init; }
        public Guid? NguoiDungId { get; init; }

        /// <summary>Mốc giờ gửi đang tới lượt (phút trước buổi / sau buổi).</summary>
        public int MocPhut { get; init; }

        /// <summary>Họ tên học viên, hoặc giáo viên (nhắc GV).</summary>
        public required string HoTen { get; init; }
        public string? ZaloHocSinh { get; init; }
        public string? ZaloGiaoVien { get; init; }
        public List<(Guid Id, string HoTen, string? ZaloUserId)> PhuHuynhs { get; init; } = [];
        public string? GiaoVien { get; set; }
        public string? NoiDungPh { get; set; }
        public string? NoiDungHs { get; set; }
        public string? NoiDungGv { get; set; }
        public int? BtvnXong { get; set; }
        public int? BtvnTong { get; set; }

        /// <summary>Có lý do không gửi (ghi lại một lần, không thử lại): chưa có tài khoản học code, đã làm đủ...</summary>
        public string? BoQua { get; set; }
        public bool DaNhac { get; set; }
    }

    private sealed record KeHoach(List<Viec> Viec, string? LoiHocCode);

    private async Task<KeHoach> LapKeHoach(DateTimeOffset bayGio, CauHinhNhacTuDong cfg, bool giuDaNhac, CancellationToken ct)
    {
        var viec = new List<Viec>();
        string? loiHocCode = null;
        if (cfg.NhacBuoi.Bat) viec.AddRange(await ViecTheoBuoi(LoaiThongBao.NhacBuoi, cfg.NhacBuoi, bayGio, ct));
        if (cfg.NhacBtvn.Bat)
        {
            // Lỗi bất ngờ khi lập BTVN chỉ hoãn BTVN, nhắc lịch học vẫn đi.
            try
            {
                var (ds, loi) = await ViecBtvn(cfg.NhacBtvn, bayGio, ct);
                viec.AddRange(ds);
                loiHocCode = loi;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogWarning(e, "Lập nhắc BTVN lỗi");
                loiHocCode = "Lỗi khi lập nhắc BTVN: " + e.Message;
            }
        }

        if (cfg.GvNhacLich.Bat) viec.AddRange(await ViecGvLich(cfg.GvNhacLich, bayGio, ct));
        if (cfg.GvNhacDanhGia.Bat) viec.AddRange(await ViecGvDanhGia(cfg.GvNhacDanhGia, bayGio, ct));

        // Đánh dấu việc đã nhắc rồi.
        if (viec.Count > 0)
        {
            var buoiIds = viec.Select(v => v.Buoi.Id).Distinct().ToList();
            var da = await db.NhacTuDongs.AsNoTracking().Where(n => buoiIds.Contains(n.BuoiHocId))
                .Select(n => new { n.Loai, n.BuoiHocId, n.HocVienId, n.NguoiDungId, n.MocPhut }).ToListAsync(ct);
            var daMoc = da.ToLookup(x => (x.Loai, x.BuoiHocId, x.HocVienId, x.NguoiDungId), x => x.MocPhut);
            // Đã nhắc = đã có tin ở mốc này hoặc mốc gần buổi hơn (trước buổi: mốc nhỏ hơn / bằng; sau buổi: lớn hơn / bằng).
            // Nhờ vậy admin sửa giá trị một giờ gửi (120 → 121) không làm buổi vừa nhắc bị nhắc lại.
            foreach (var v in viec)
            {
                var sau = HanhDongZalo.Tim(v.Loai)?.KieuThoiGian == KieuThoiGian.SauBuoi;
                v.DaNhac = daMoc[(v.Loai, v.Buoi.Id, v.HocVienId, v.NguoiDungId)].Any(m => sau ? m >= v.MocPhut : m <= v.MocPhut);
            }
            if (!giuDaNhac) viec.RemoveAll(v => v.DaNhac);
        }
        return new KeHoach(viec, loiHocCode);
    }

    /// <summary>
    /// Buổi sắp học (chưa bắt đầu, trong mốc xa nhất), lớp đang học, buổi không hủy / nghỉ; kèm mốc giờ gửi đang tới lượt của từng buổi
    /// (<see cref="LuatNhac.MocTruocToiLuot"/>).
    /// </summary>
    private async Task<(List<BuoiHoc> Buois, Dictionary<Guid, int> Moc)> BuoiSapHoc(CauHinhNhac cfg, DateTimeOffset bayGio, CancellationToken ct)
    {
        var mocs = cfg.CacMocTruoc();
        var den = bayGio.AddMinutes(mocs.Max());
        var buois = await db.BuoiHocs.AsNoTracking().Include(b => b.LopHoc)
            .Where(b => b.NgayGio > bayGio && b.NgayGio <= den && b.TrangThai != BuoiStatus.Huy
                && b.LopHoc!.TrangThai == LopStatus.DangHoc)
            .ToListAsync(ct);
        var moc = new Dictionary<Guid, int>();
        foreach (var b in buois)
            if (!TinhTrangBuoi.LaNghi(TinhTrangBuoi.Hieu(b)) && LuatNhac.MocTruocToiLuot(b.NgayGio, bayGio, mocs) is { } m) moc[b.Id] = m;
        return (buois.Where(b => moc.ContainsKey(b.Id)).ToList(), moc);
    }

    /// <summary>Mỗi học viên đang học của các buổi sắp học một việc.</summary>
    private async Task<List<Viec>> ViecTheoBuoi(string loai, CauHinhNhac cfg, DateTimeOffset bayGio, CancellationToken ct)
    {
        var (buois, moc) = await BuoiSapHoc(cfg, bayGio, ct);
        if (buois.Count == 0) return [];

        var lopIds = buois.Select(b => b.LopHocId).Distinct().ToList();
        var ghiDanh = await db.GhiDanhs.AsNoTracking()
            .Where(g => lopIds.Contains(g.LopHocId) && g.TrangThai == GhiDanhStatus.DangHoc && g.HocVien!.TrangThai == HocVienStatus.DangHoc)
            .Select(g => new
            {
                g.LopHocId, g.HocVienId, g.HocVien!.HoTen, g.HocVien.ZaloUserId,
                Ph = g.HocVien.PhuHuynhs!.Select(p => new { p.Id, p.HoTen, p.ZaloUserId }).ToList(),
            })
            .ToListAsync(ct);

        // Học viên đã được duyệt báo nghỉ buổi đó thì không nhắc.
        var buoiIds = buois.Select(b => b.Id).ToList();
        var nghi = (await db.DonBaoNghis.AsNoTracking()
                .Where(d => buoiIds.Contains(d.BuoiHocId) && d.TrangThai == BaoNghiStatus.DaDuyet)
                .Select(d => new { d.BuoiHocId, d.HocVienId }).ToListAsync(ct))
            .Select(x => (x.BuoiHocId, x.HocVienId)).ToHashSet();

        var ds = new List<Viec>();
        foreach (var b in buois)
            foreach (var g in ghiDanh.Where(g => g.LopHocId == b.LopHocId && !nghi.Contains((b.Id, g.HocVienId))))
                ds.Add(new Viec
                {
                    Loai = loai, Buoi = b, Lop = b.LopHoc!, HocVienId = g.HocVienId, HoTen = g.HoTen, ZaloHocSinh = g.ZaloUserId, MocPhut = moc[b.Id],
                    PhuHuynhs = g.Ph.Select(p => (p.Id, p.HoTen, p.ZaloUserId)).ToList(),
                });

        var gv = await TenGiaoVien(buois, ct);
        foreach (var v in ds)
        {
            v.GiaoVien = gv.GetValueOrDefault(v.Buoi.Id);
            var bien = LuatNhac.BienBuoi(ThongTin(v));
            v.NoiDungPh = cfg.GuiPhuHuynh ? LuatNhac.Ghep(cfg.MauPhuHuynh, bien) : null;
            v.NoiDungHs = cfg.GuiHocSinh ? LuatNhac.Ghep(cfg.MauHocSinh, bien) : null;
        }
        return ds;
    }

    /// <summary>
    /// BTVN: buổi sắp học có buổi liền trước (không hủy) giao BTVN trên web học code; hỏi hoc-code tiến độ cả lớp một lần.
    /// hoc-code lỗi → bỏ các việc của buổi đó (không giữ chỗ) để lượt sau thử lại.
    /// </summary>
    private async Task<(List<Viec>, string?)> ViecBtvn(CauHinhNhac cfg, DateTimeOffset bayGio, CancellationToken ct)
    {
        var ds = await ViecTheoBuoi(LoaiThongBao.NhacBtvn, cfg, bayGio, ct);
        if (ds.Count == 0) return ([], null);

        string? loi = null;
        var kq = new List<Viec>();
        foreach (var nhom in ds.GroupBy(v => v.Buoi.Id))
        {
            var buoi = nhom.First().Buoi;
            var truoc = await db.BuoiHocs.AsNoTracking()
                .Where(b => b.LopHocId == buoi.LopHocId && b.NgayGio < buoi.NgayGio && b.TrangThai != BuoiStatus.Huy)
                .OrderByDescending(b => b.NgayGio).FirstOrDefaultAsync(ct);
            if (truoc?.BtvnHocCode is not { Count: > 0 } bai) continue; // buổi trước không giao BTVN trên web học code

            var hvIds = nhom.Select(v => v.HocVienId!.Value).ToList();
            var userOf = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id) && h.UserId != null)
                .ToDictionaryAsync(h => h.Id, h => h.UserId!.Value, ct);
            var (tienDo, loiHc) = await hocCode.TienDoBai(userOf.Values.Distinct().ToList(), bai, ct);
            if (tienDo is null)
            {
                loi ??= loiHc;
                continue;
            }

            // Mã bài web học code không biết (gõ sai / sai hoa thường) thì không tính, tránh báo "chưa làm" oan.
            if (tienDo.Count > 0)
            {
                var biet = bai.Where(ma => tienDo.Values.Any(td => td.Bai.Any(x => x.BaiId == ma && x.TieuDe is not null))).ToList();
                if (biet.Count < bai.Count)
                    loi ??= $"Lớp {buoi.LopHoc?.Ten}: mã bài không có trên web học code: {string.Join(", ", bai.Except(biet))} (đã bỏ qua).";
                bai = biet;
            }
            if (bai.Count == 0)
            {
                foreach (var v in nhom)
                {
                    v.BoQua = "Mã bài BTVN của buổi trước không có trên web học code";
                    kq.Add(v);
                }
                continue;
            }

            foreach (var v in nhom)
            {
                v.BtvnTong = bai.Count;
                if (!userOf.TryGetValue(v.HocVienId!.Value, out var uid) || !tienDo.TryGetValue(uid, out var td))
                {
                    v.BoQua = "Học viên chưa có tài khoản web học code";
                    kq.Add(v);
                    continue;
                }
                var baiHs = bai.Select(ma => td.Bai.FirstOrDefault(x => x.BaiId == ma) is { } x
                    ? new LuatNhac.BaiBtvn(ma, x.TieuDe, x.TrangThai)
                    : new LuatNhac.BaiBtvn(ma, null, "chua")).ToList();
                v.BtvnXong = baiHs.Count(x => x.TrangThai == "dung");
                if (cfg.BoQuaKhiXong && v.BtvnXong >= bai.Count) v.BoQua = $"Đã làm đủ {bai.Count}/{bai.Count} bài";

                var bien = LuatNhac.BienBuoi(ThongTin(v));
                LuatNhac.ThemBienBtvn(bien, baiHs, hocCode.LinkBai);
                v.NoiDungPh = cfg.GuiPhuHuynh ? LuatNhac.Ghep(cfg.MauPhuHuynh, bien) : null;
                v.NoiDungHs = cfg.GuiHocSinh ? LuatNhac.Ghep(cfg.MauHocSinh, bien) : null;
                kq.Add(v);
            }
        }
        return (kq, loi);
    }

    /// <summary>Nhắc lịch dạy: mỗi người dạy (gồm dạy thay, trợ giảng) của buổi sắp học một việc.</summary>
    private async Task<List<Viec>> ViecGvLich(CauHinhNhac cfg, DateTimeOffset bayGio, CancellationToken ct)
    {
        var (buois, moc) = await BuoiSapHoc(cfg, bayGio, ct);
        if (buois.Count == 0) return [];
        var rows = await RowsNguoiDay(buois, ct);
        return await ViecGiaoVien(LoaiThongBao.GvNhacLich, cfg, buois, moc, b => b.NguoiDay(b.LopHoc!, rows[b.Id]), null, ct);
    }

    /// <summary>
    /// Nhắc đánh giá: buổi đã kết thúc ≥ SauPhut, còn trong hạn gửi đánh giá (12 tiếng sau buổi), chưa có dòng đánh giá nào;
    /// mỗi giáo viên hưởng lương của buổi (không gồm trợ giảng) một việc.
    /// </summary>
    private async Task<List<Viec>> ViecGvDanhGia(CauHinhNhac cfg, DateTimeOffset bayGio, CancellationToken ct)
    {
        // Buổi dài nhất cỡ vài tiếng: lấy rộng rồi lọc đúng bằng LuatNhac.ToiLuotSau.
        var tu = bayGio.AddHours(-(DanhGiaBuoiService.SoGioHanGui + 8));
        var buois = await db.BuoiHocs.AsNoTracking().Include(b => b.LopHoc)
            .Where(b => b.NgayGio >= tu && b.NgayGio < bayGio && b.TrangThai != BuoiStatus.Huy
                && (b.LopHoc!.TrangThai == LopStatus.DangHoc || b.LopHoc.TrangThai == LopStatus.HoanThanh)
                // "Đã đánh giá" = có ít nhất một ô do giáo viên viết (ghi chú CSKH / giờ vào không tính).
                && !db.DanhGiaBuois.Any(d => d.BuoiHocId == b.Id && (d.DanhGiaBuoiHoc != null || d.NoiDungBuoiHoc != null
                    || d.Btvn != null || d.BtvnBuoiTruoc != null || d.NoiDungBuoiToi != null)))
            .ToListAsync(ct);
        var mocs = cfg.CacMocSau();
        var moc = new Dictionary<Guid, int>();
        foreach (var b in buois)
        {
            var ketThuc = b.NgayGio.AddMinutes(b.ThoiLuong ?? 90);
            if (!TinhTrangBuoi.LaNghi(TinhTrangBuoi.Hieu(b))
                && LuatNhac.MocSauToiLuot(ketThuc, bayGio, mocs, ketThuc.AddHours(DanhGiaBuoiService.SoGioHanGui)) is { } m)
                moc[b.Id] = m;
        }
        buois = buois.Where(b => moc.ContainsKey(b.Id)).ToList();
        if (buois.Count == 0) return [];
        var rows = await RowsNguoiDay(buois, ct);
        return await ViecGiaoVien(LoaiThongBao.GvNhacDanhGia, cfg, buois, moc, b => b.NguoiHuongLuong(b.LopHoc!, rows[b.Id]),
            b => new Dictionary<string, string>
            {
                ["han_gui"] = b.NgayGio.AddMinutes(b.ThoiLuong ?? 90).AddHours(DanhGiaBuoiService.SoGioHanGui).ToOffset(Vn.Offset)
                    .ToString("HH:mm dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
            }, ct);
    }

    private async Task<ILookup<Guid, BuoiHocGiaoVien>> RowsNguoiDay(List<BuoiHoc> buois, CancellationToken ct)
    {
        var ids = buois.Select(b => b.Id).ToList();
        return (await db.BuoiHocGiaoViens.AsNoTracking().Where(j => ids.Contains(j.BuoiHocId)).ToListAsync(ct)).ToLookup(j => j.BuoiHocId);
    }

    private async Task<List<Viec>> ViecGiaoVien(string loai, CauHinhNhac cfg, List<BuoiHoc> buois, Dictionary<Guid, int> moc,
        Func<BuoiHoc, List<Guid>> nguoi,
        Func<BuoiHoc, Dictionary<string, string>>? bienThem, CancellationToken ct)
    {
        var theoBuoi = buois.ToDictionary(b => b.Id, nguoi);
        var tatCa = theoBuoi.Values.SelectMany(x => x).Distinct().ToList();
        var users = await db.NguoiDungs.AsNoTracking().Where(u => tatCa.Contains(u.Id) && u.TrangThai == UserStatus.Active)
            .Select(u => new { u.Id, u.HoTen, u.DanhXung, u.ZaloUserId }).ToDictionaryAsync(u => u.Id, ct);
        var lopIds = buois.Select(b => b.LopHocId).Distinct().ToList();
        var siSo = await db.GhiDanhs.AsNoTracking().Where(g => lopIds.Contains(g.LopHocId) && g.TrangThai == GhiDanhStatus.DangHoc)
            .GroupBy(g => g.LopHocId).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N, ct);
        var gv = await TenGiaoVien(buois, ct);

        var ds = new List<Viec>();
        foreach (var b in buois)
            foreach (var id in theoBuoi[b.Id])
            {
                if (!users.TryGetValue(id, out var u)) continue;
                var v = new Viec
                {
                    Loai = loai, Buoi = b, Lop = b.LopHoc!, NguoiDungId = u.Id, HoTen = u.HoTen, ZaloGiaoVien = u.ZaloUserId, MocPhut = moc[b.Id],
                    GiaoVien = gv.GetValueOrDefault(b.Id),
                };
                var bien = LuatNhac.BienBuoi(ThongTin(v) with { HoTenHocSinh = "" });
                LuatNhac.ThemBienGv(bien, u.HoTen, u.DanhXung, siSo.GetValueOrDefault(b.LopHocId));
                if (bienThem?.Invoke(b) is { } them) foreach (var (k, val) in them) bien[k] = val;
                v.NoiDungGv = LuatNhac.Ghep(cfg.MauGiaoVien, bien);
                ds.Add(v);
            }
        return ds;
    }

    private static LuatNhac.ThongTinBuoi ThongTin(Viec v) => new(
        v.HoTen, v.Lop.Ten, v.Lop.MaLop, v.Buoi.NgayGio, v.Lop.HinhThuc,
        string.IsNullOrWhiteSpace(v.Buoi.Phong) ? v.Lop.Phong : v.Buoi.Phong,
        string.IsNullOrWhiteSpace(v.Buoi.LinkHoc) ? v.Lop.LinkHoc : v.Buoi.LinkHoc,
        v.GiaoVien);

    /// <summary>Tên người dạy hiệu lực theo buổi (danh sách người dạy, rồi GV dạy thay, rồi GV lớp), không cộng trợ giảng.</summary>
    private async Task<Dictionary<Guid, string>> TenGiaoVien(List<BuoiHoc> buois, CancellationToken ct)
    {
        var ids = buois.Select(b => b.Id).ToList();
        var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(j => ids.Contains(j.BuoiHocId)).ToListAsync(ct);
        var nguoi = buois.ToDictionary(b => b.Id, b => b.NguoiHuongLuong(b.LopHoc!, rows.Where(r => r.BuoiHocId == b.Id)));
        var tatCa = nguoi.Values.SelectMany(x => x).Distinct().ToList();
        var ten = await db.NguoiDungs.AsNoTracking().IgnoreQueryFilters().Where(u => tatCa.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen, ct);
        return nguoi.ToDictionary(kv => kv.Key, kv => string.Join(", ", kv.Value.Select(id => ten.GetValueOrDefault(id)).OfType<string>()));
    }

    // ---------- Gửi ----------

    /// <summary>Một lượt quét: nhắc mọi việc tới lượt. OA chưa kết nối thì không làm gì (không giữ chỗ, kết nối xong sẽ nhắc bù).</summary>
    public async Task<int> QuetVaGui(DateTimeOffset bayGio, CancellationToken ct = default)
    {
        var cfg = await DocCauHinh(ct);
        if (!cfg.NhacBuoi.Bat && !cfg.NhacBtvn.Bat && !cfg.GvNhacLich.Bat && !cfg.GvNhacDanhGia.Bat) return 0;
        if (!await zalo.DaKetNoi()) return 0;
        await DonDangGuiCu(bayGio, ct);
        // Token hỏng / Zalo hay mạng lỗi: chưa giữ chỗ gì, lượt sau thử lại.
        if (await zalo.KiemTraToken() is { } loiToken)
        {
            log.LogWarning("Nhắc tự động tạm hoãn, Zalo OA lỗi: {Loi}", loiToken);
            return 0;
        }

        var (viec, loiHc) = await LapKeHoach(bayGio, cfg, giuDaNhac: false, ct);
        if (loiHc is not null) log.LogWarning("Nhắc BTVN tạm hoãn: {Loi}", loiHc);
        var dem = 0;
        foreach (var v in viec)
        {
            ct.ThrowIfCancellationRequested();
            var dong = await GiuCho(v, ct);
            if (dong is null) continue; // máy khác / lượt khác đã giữ
            bool tamDung;
            try { tamDung = await Gui(v, dong); }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogWarning(e, "Nhắc {Loai} cho học viên {HocVien} lỗi", v.Loai, v.HocVienId);
                dong.TrangThai = TrangThaiNhac.KhongGuiDuoc;
                dong.GhiChu = "Lỗi: " + e.Message;
                try { await db.SaveChangesAsync(CancellationToken.None); } catch (DbUpdateException) { db.ChangeTracker.Clear(); }
                tamDung = false;
            }
            dem++;
            if (tamDung)
            {
                log.LogWarning("Zalo lỗi tạm thời giữa lượt nhắc; dừng lượt, thử lại sau");
                break;
            }
        }
        return dem;
    }

    /// <summary>Ghi dòng nhắc trước khi gửi; trùng chỉ mục duy nhất → null.</summary>
    private async Task<NhacTuDong?> GiuCho(Viec v, CancellationToken ct)
    {
        var dong = new NhacTuDong
        {
            Loai = v.Loai, BuoiHocId = v.Buoi.Id, LopHocId = v.Lop.Id, HocVienId = v.HocVienId, NguoiDungId = v.NguoiDungId, MocPhut = v.MocPhut,
            BtvnXong = v.BtvnXong, BtvnTong = v.BtvnTong, NoiDung = v.NoiDungPh ?? v.NoiDungHs ?? v.NoiDungGv,
            TrangThai = v.BoQua is null ? TrangThaiNhac.DangGui : TrangThaiNhac.BoQua, GhiChu = v.BoQua,
        };
        db.NhacTuDongs.Add(dong);
        try
        {
            await db.SaveChangesAsync(ct);
            return dong;
        }
        catch (DbUpdateException e)
        {
            // Thường là trùng chỉ mục duy nhất (đã có lượt khác giữ chỗ).
            log.LogDebug(e, "Bỏ qua nhắc {Loai} buổi {Buoi} học viên {HocVien}", v.Loai, v.Buoi.Id, v.HocVienId);
            db.ChangeTracker.Clear();
            return null;
        }
    }

    /// <summary>Dòng "đang gửi" bị bỏ dở quá <see cref="HanDangGui"/> (máy tắt giữa chừng) → không gửi được.</summary>
    private async Task DonDangGuiCu(DateTimeOffset bayGio, CancellationToken ct)
    {
        var moc = bayGio - HanDangGui;
        var cu = await db.NhacTuDongs.Where(n => n.TrangThai == TrangThaiNhac.DangGui && n.UpdatedAt < moc).ToListAsync(ct);
        if (cu.Count == 0) return;
        foreach (var n in cu)
        {
            n.TrangThai = n.SoTinPhuHuynh + n.SoTinHocSinh + n.SoTinGiaoVien > 0 ? TrangThaiNhac.DaGui : TrangThaiNhac.KhongGuiDuoc;
            n.GhiChu = "Bị dừng giữa chừng (API tắt / khởi động lại); không gửi lại để tránh trùng";
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Gửi tin của một việc đã giữ chỗ. Trả true khi không gửi được tin nào vì lỗi tạm thời (token / mạng): dòng giữ chỗ được trả lại
    /// (xóa mềm, chỉ mục duy nhất chỉ tính dòng chưa xóa) để lượt sau nhắc lại, và lượt này nên dừng.
    /// Không nhận CancellationToken: tin đã gửi thì phải ghi xong kết quả.
    /// </summary>
    private async Task<bool> Gui(Viec v, NhacTuDong dong)
    {
        if (v.BoQua is not null) return false;
        var tamThoi = false;
        var loi = new List<string>();
        var daGui = new HashSet<string>(); // cùng một Zalo (vd phụ huynh dùng chung máy với con) chỉ nhận một tin
        if (v.NoiDungPh is { } ndPh)
            foreach (var p in v.PhuHuynhs.Where(p => p.ZaloUserId is not null))
            {
                if (!daGui.Add(p.ZaloUserId!)) continue;
                var (ok, l, tt) = await zalo.GuiTinToi(p.ZaloUserId!, ndPh, p.Id, null, v.Loai);
                if (ok) dong.SoTinPhuHuynh++;
                else loi.Add($"PH {p.HoTen}: {l}");
                tamThoi |= tt;
            }
        if (v.NoiDungHs is { } ndHs && v.ZaloHocSinh is { } zHs && daGui.Add(zHs))
        {
            var (ok, l, tt) = await zalo.GuiTinToi(zHs, ndHs, null, v.HocVienId, v.Loai);
            if (ok) dong.SoTinHocSinh++;
            else loi.Add($"HS: {l}");
            tamThoi |= tt;
        }

        if (v.NoiDungGv is { } ndGv)
        {
            if (v.ZaloGiaoVien is null) loi.Add("Giáo viên chưa liên kết Zalo");
            else
            {
                var (ok, l, tt) = await zalo.GuiTinToi(v.ZaloGiaoVien, ndGv, null, null, v.Loai, v.NguoiDungId);
                if (ok) dong.SoTinGiaoVien++;
                else loi.Add($"GV: {l}");
                tamThoi |= tt;
            }
        }

        var tong = dong.SoTinPhuHuynh + dong.SoTinHocSinh + dong.SoTinGiaoVien;
        if (tong == 0 && tamThoi)
        {
            db.NhacTuDongs.Remove(dong); // AppDb đổi Remove thành xóa mềm: còn dấu vết, lượt sau giữ chỗ lại được
            dong.GhiChu = "Trả lại để thử lại: " + string.Join("; ", loi);
            await db.SaveChangesAsync(CancellationToken.None);
            return true;
        }
        dong.TrangThai = tong > 0 ? TrangThaiNhac.DaGui : TrangThaiNhac.KhongGuiDuoc;
        if (tong == 0 && loi.Count == 0) loi.Add("Chưa có phụ huynh / học sinh nào liên kết Zalo");
        dong.GhiChu = loi.Count == 0 ? null : string.Join("; ", loi);
        // GuiTinToi đã SaveChanges (nhật ký tin), dòng nhắc vẫn đang được theo dõi.
        await db.SaveChangesAsync(CancellationToken.None);
        return false;
    }

    // ---------- Xem trước & lịch sử ----------

    public async Task<NhacTuDongXemTruoc> XemTruoc(DateTimeOffset bayGio, CancellationToken ct = default)
    {
        var cfg = await DocCauHinh(ct);
        var (viec, loiHc) = await LapKeHoach(bayGio, cfg, giuDaNhac: true, ct);
        var tin = new List<NhacTuDongDuKien>();
        foreach (var v in viec.OrderBy(v => v.Buoi.NgayGio).ThenBy(v => v.Lop.Ten).ThenBy(v => v.HoTen))
        {
            NhacTuDongDuKien Dong(string nguoiNhan, string ten, bool lk, string nd) => new()
            {
                Loai = v.Loai, MocPhut = v.MocPhut, NgayGioBuoi = v.Buoi.NgayGio, TenLop = v.Lop.Ten, HocVien = v.HoTen,
                NguoiNhan = nguoiNhan, TenNguoiNhan = ten, DaLienKetZalo = lk, DaNhac = v.DaNhac,
                NoiDung = v.BoQua is null ? nd : $"(Không gửi: {v.BoQua})",
            };
            if (v.NoiDungPh is { } ph)
                foreach (var p in v.PhuHuynhs) tin.Add(Dong(NguoiNhanPhuHuynh, p.HoTen, p.ZaloUserId is not null, ph));
            if (v.NoiDungHs is { } hs) tin.Add(Dong(NguoiNhanHocSinh, v.HoTen, v.ZaloHocSinh is not null, hs));
            if (v.NoiDungGv is { } gv) tin.Add(Dong(NguoiNhanGiaoVien, v.HoTen, v.ZaloGiaoVien is not null, gv));
        }
        var canhBao = new List<string>();
        if (cfg.NhacBtvn.Bat && LaDiaChiNoiBo(cfgApp.HocCodePublicUrl))
            canhBao.Add($"Link BTVN đang trỏ tới {cfgApp.HocCodePublicUrl}: phụ huynh / học sinh ở nhà không mở được. Đặt HOC_CODE_PUBLIC_URL (https công khai) trong .env của API.");
        if (!await zalo.DaKetNoi()) canhBao.Add("Zalo OA chưa kết nối: lượt quét thật chưa gửi gì.");
        return new NhacTuDongXemTruoc { BayGio = bayGio, Tin = tin, LoiHocCode = loiHc, CanhBao = canhBao };
    }

    /// <summary>localhost, IP nội bộ / Tailscale (100.64/10), http thường: không dùng làm link gửi ra ngoài.</summary>
    public static bool LaDiaChiNoiBo(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u)) return true;
        if (u.IsLoopback || u.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase)) return true;
        if (System.Net.IPAddress.TryParse(u.Host, out var ip) && ip.GetAddressBytes() is [var a, var b, ..])
            return a == 10 || (a == 172 && b is >= 16 and <= 31) || (a == 192 && b == 168) || (a == 100 && b is >= 64 and <= 127);
        return false;
    }

    public async Task<(List<NhacTuDongDong> Ds, long Tong)> LichSu(string loai, PhanTrang p, CancellationToken ct = default)
    {
        var q = db.NhacTuDongs.AsNoTracking();
        if (loai != "") q = q.Where(x => x.Loai == loai);
        var tong = await q.LongCountAsync(ct);
        var rows = await q.OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync(ct);
        var buoiIds = rows.Select(r => r.BuoiHocId).Distinct().ToList();
        var lopIds = rows.Select(r => r.LopHocId).Distinct().ToList();
        var hvIds = rows.Where(r => r.HocVienId != null).Select(r => r.HocVienId!.Value).Distinct().ToList();
        var gvIds = rows.Where(r => r.NguoiDungId != null).Select(r => r.NguoiDungId!.Value).Distinct().ToList();
        var gio = await db.BuoiHocs.IgnoreQueryFilters().AsNoTracking().Where(b => buoiIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id, b => b.NgayGio, ct);
        var lop = await db.LopHocs.IgnoreQueryFilters().AsNoTracking().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, l => l.Ten, ct);
        var hv = await db.HocViens.IgnoreQueryFilters().AsNoTracking().Where(h => hvIds.Contains(h.Id)).ToDictionaryAsync(h => h.Id, h => h.HoTen, ct);
        var gv = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => gvIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen, ct);
        return (rows.Select(n => new NhacTuDongDong
        {
            Id = n.Id, CreatedAt = n.CreatedAt, Loai = n.Loai, MocPhut = n.MocPhut, BuoiHocId = n.BuoiHocId, NgayGioBuoi = gio.GetValueOrDefault(n.BuoiHocId),
            TenLop = lop.GetValueOrDefault(n.LopHocId) ?? "", HocVienId = n.HocVienId, NguoiDungId = n.NguoiDungId,
            HocVien = n.HocVienId is { } h ? hv.GetValueOrDefault(h) ?? "" : n.NguoiDungId is { } g ? "GV " + gv.GetValueOrDefault(g) : "",
            TrangThai = n.TrangThai, SoTinPhuHuynh = n.SoTinPhuHuynh, SoTinHocSinh = n.SoTinHocSinh, SoTinGiaoVien = n.SoTinGiaoVien,
            BtvnXong = n.BtvnXong, BtvnTong = n.BtvnTong, NoiDung = n.NoiDung, GhiChu = n.GhiChu,
        }).ToList(), tong);
    }

    // ---------- Gửi theo sự kiện: báo vắng, báo cáo tiến độ ----------

    /// <summary>
    /// Hành động "ngay lập tức" (<see cref="HanhDongZalo.BaoVang"/>, <see cref="HanhDongZalo.BaoTienDo"/>): gửi Zalo tới phụ huynh / học sinh
    /// đã liên kết theo cấu hình. Loại khác (vd nhắc học phí) không gửi Zalo. Không ném lỗi; trả số tin gửi được.
    /// </summary>
    public async Task<int> GuiTheoSuKien(string loai, Guid hocVienId, string tieuDe, string noiDung, Guid? buoiHocId = null)
    {
        try
        {
            if (loai is not (HanhDongZalo.BaoVang or HanhDongZalo.BaoTienDo)) return 0;
            var cfg = (await DocCauHinh()).Lay(loai);
            if (!cfg.Bat || (!cfg.GuiPhuHuynh && !cfg.GuiHocSinh) || !await zalo.DaKetNoi()) return 0;

            var hs = await db.HocViens.AsNoTracking().Where(h => h.Id == hocVienId)
                .Select(h => new { h.HoTen, h.ZaloUserId, h.UserId, Ph = h.PhuHuynhs!.Select(p => new { p.Id, p.ZaloUserId }).ToList() })
                .FirstOrDefaultAsync();
            if (hs is null) return 0;

            Dictionary<string, string> bien;
            var buoi = buoiHocId is { } bid ? await db.BuoiHocs.AsNoTracking().Include(b => b.LopHoc).FirstOrDefaultAsync(b => b.Id == bid) : null;
            if (buoi?.LopHoc is { } lop)
            {
                var gv = await TenGiaoVien([buoi], default);
                bien = LuatNhac.BienBuoi(new LuatNhac.ThongTinBuoi(hs.HoTen, lop.Ten, lop.MaLop, buoi.NgayGio, lop.HinhThuc,
                    string.IsNullOrWhiteSpace(buoi.Phong) ? lop.Phong : buoi.Phong,
                    string.IsNullOrWhiteSpace(buoi.LinkHoc) ? lop.LinkHoc : buoi.LinkHoc, gv.GetValueOrDefault(buoi.Id)));
            }
            else
            {
                var hoTen = hs.HoTen.Trim();
                bien = new() { ["hoc_sinh"] = hoTen, ["ten"] = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? hoTen };
            }
            bien["tieu_de"] = tieuDe;
            bien["noi_dung"] = noiDung;
            // Báo cáo tiến độ: thêm câu "Tuần này ... làm đúng N bài mới (tuần trước M)" từ web học code.
            // hoc-code lỗi / chậm quá 5 giây / em không làm bài trên web học code thì gửi tin như cũ.
            var cauTuan = "";
            if (loai == HanhDongZalo.BaoTienDo && hs.UserId is { } uid)
            {
                var (tuan, _) = await hocCode.TienDoTheoTuan([uid], null, 2, HocCodeTuanService.ChoKhiGuiTin);
                cauTuan = HocCodeTuanService.CauTuanNay(bien.GetValueOrDefault("ten") ?? "", tuan?.HocSinh.GetValueOrDefault(uid));
            }
            string Tin(string mau) => HocCodeTuanService.GhepTin(mau, bien, cauTuan);

            var dem = 0;
            var daGui = new HashSet<string>();
            if (cfg.GuiPhuHuynh)
            {
                var nd = Tin(cfg.MauPhuHuynh);
                foreach (var p in hs.Ph.Where(p => p.ZaloUserId is not null && daGui.Add(p.ZaloUserId)))
                    if ((await zalo.GuiTinToi(p.ZaloUserId!, nd, p.Id, null, loai)).Ok) dem++;
            }
            if (cfg.GuiHocSinh && hs.ZaloUserId is { } z && daGui.Add(z))
                if ((await zalo.GuiTinToi(z, Tin(cfg.MauHocSinh), null, hocVienId, loai)).Ok) dem++;
            return dem;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "Không gửi được Zalo {Loai} cho học viên {HocVien}", loai, hocVienId);
            return 0;
        }
    }
}
