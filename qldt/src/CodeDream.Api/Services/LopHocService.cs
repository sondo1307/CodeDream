using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public partial class LopHocService(AppDb db, AppConfig cfg, GvVaoLopService? gvVaoLop = null)
{
    private const string KhongThay = "Không tìm thấy lớp học";
    private const string LoiDanhSach = "Không lấy được danh sách";

    public async Task<LopHoc> Tao(TaoLopHocInput input)
    {
        var lop = new LopHoc
        {
            Id = Guid.NewGuid(), KhoaHocId = Guid.Parse(input.KhoaHocId), Ten = input.Ten,
            HinhThuc = input.HinhThuc == HinhThuc.Online ? HinhThuc.Online : HinhThuc.Offline,
            Phong = input.Phong ?? "", LinkHoc = input.LinkHoc ?? "", SiSoToiDa = input.SiSoToiDa,
            NgayBatDau = input.NgayBatDau, NgayKetThuc = input.NgayKetThuc, TrangThai = LopStatus.SapMo, Lich = input.Lich,
            LaHocThu = input.LaHocThu, SoBuoiHocThu = input.LaHocThu ? SoBuoiThuHopLe(input.SoBuoiHocThu ?? 2) : null,
        };
        if (!string.IsNullOrEmpty(input.GiaoVienId)) lop.GiaoVienId = Guid.Parse(input.GiaoVienId);
        if (!string.IsNullOrEmpty(input.QuanLyId)) lop.QuanLyId = Guid.Parse(input.QuanLyId);
        if (!string.IsNullOrEmpty(input.TroGiangId)) lop.TroGiangId = Guid.Parse(input.TroGiangId);
        if (!string.IsNullOrEmpty(input.CoSoId)) lop.CoSoId = await CoSoHopLe(input.CoSoId);
        lop.LoaiGio = LoaiGioHopLe(input.LoaiGio);
        lop.MaLop = string.IsNullOrEmpty(input.MaLop) ? null : input.MaLop;
        lop.LinkZalo = input.LinkZalo;
        lop.GhiChu = input.GhiChu;
        DbExtensions.KiemTraTien(input.TienHoTro);
        lop.TienHoTro = input.TienHoTro;
        if (!string.IsNullOrEmpty(input.GvRaDeId)) lop.GvRaDeId = await db.NguoiHopLe(input.GvRaDeId, "gv_ra_de_id");
        // Kiểm tra khóa tồn tại.
        if (!await db.KhoaHocs.AnyAsync(k => k.Id == lop.KhoaHocId)) throw ApiException.BadRequest("khóa học không tồn tại");
        DienLinkHocOnline(lop);
        db.LopHocs.Add(lop);
        await db.Luu(ApiException.BadRequest);
        return await LayTheoId(lop.Id);
    }

    /// <summary>Lớp online chưa có link học thì điền link lớp trên web học online (khi đã cấu hình HOC_ONLINE_URL).</summary>
    private void DienLinkHocOnline(LopHoc lop)
    {
        if (lop.HinhThuc == HinhThuc.Online && string.IsNullOrWhiteSpace(lop.LinkHoc) && cfg.LinkHocOnline(lop.Id) is { } link)
            lop.LinkHoc = link;
    }

    /// <summary>
    /// Thay link học của mọi lớp online bằng link web học online. Trước khi đổi, sao lưu link cũ của lớp và của các buổi
    /// chưa dạy đang dùng đúng link cũ đó ra du-lieu/sao-luu/link-hoc-{thời điểm}.json. Lớp đã đúng link thì bỏ qua,
    /// nên chạy lại không đổi gì và không sinh file.
    /// </summary>
    public async Task<KetQuaGanLinkHocOnline> GanLinkHocOnline()
    {
        if (cfg.HocOnlineUrl == "")
            throw ApiException.BadRequest("Chưa cấu hình HOC_ONLINE_URL cho API (địa chỉ công khai của web lớp học online) nên chưa gán được link");

        var lops = await db.LopHocs.Where(l => l.HinhThuc == HinhThuc.Online).OrderBy(l => l.Ten).ToListAsync();
        var canDoi = lops.Where(l => l.LinkHoc != cfg.LinkHocOnline(l.Id)).ToList();
        var kq = new KetQuaGanLinkHocOnline { SoLopOnline = lops.Count };
        if (canDoi.Count == 0) return kq;

        // Buổi chưa dạy (theo kế hoạch, từ hôm nay) ghi riêng đúng link cũ của lớp thì đổi theo; buổi để trống dùng link lớp.
        var ids = canDoi.Select(l => l.Id).ToList();
        var homNay = Vn.DauNgay(Vn.Now);
        var buois = await db.BuoiHocs
            .Where(b => ids.Contains(b.LopHocId) && b.TrangThai == BuoiStatus.TheoKeHoach && b.NgayGio >= homNay
                        && b.LinkHoc != null && b.LinkHoc != "")
            .ToListAsync();

        var saoLuu = new List<object>();
        foreach (var lop in canDoi)
        {
            var linkCu = lop.LinkHoc ?? "";
            var buoiDoi = linkCu == "" ? [] : buois.Where(b => b.LopHocId == lop.Id && b.LinkHoc == linkCu).OrderBy(b => b.NgayGio).ToList();
            saoLuu.Add(new
            {
                lop.Id, lop.Ten, LinkCu = linkCu, LinkMoi = cfg.LinkHocOnline(lop.Id),
                Buoi = buoiDoi.Select(b => new { b.Id, b.NgayGio, LinkCu = b.LinkHoc }).ToList(),
            });
            foreach (var b in buoiDoi) b.LinkHoc = cfg.LinkHocOnline(lop.Id);
            lop.LinkHoc = cfg.LinkHocOnline(lop.Id);
            lop.UpdatedAt = Vn.Now;
            kq.SoLopDoi++;
            kq.SoBuoiDoi += buoiDoi.Count;
        }

        var thuMuc = Path.GetFullPath(Path.Combine("du-lieu", "sao-luu"));
        Directory.CreateDirectory(thuMuc);
        var ten = $"link-hoc-{Vn.Now:yyyyMMdd-HHmmss}.json";
        for (var i = 2; File.Exists(Path.Combine(thuMuc, ten)); i++) ten = $"link-hoc-{Vn.Now:yyyyMMdd-HHmmss}-{i}.json";
        var noiDung = System.Text.Json.JsonSerializer.Serialize(
            new { ThoiDiem = Vn.Now, HocOnlineUrl = cfg.HocOnlineUrl, Lop = saoLuu },
            new System.Text.Json.JsonSerializerOptions(CodeDream.Shared.Json.Options) { WriteIndented = true });
        await File.WriteAllTextAsync(Path.Combine(thuMuc, ten), noiDung);
        kq.FileSaoLuu = ten;

        // Một lần SaveChanges = một giao dịch; đi qua change tracker nên từng lớp/buổi đổi đều có trong nhật ký thao tác.
        await db.Luu(ApiException.BadRequest);
        return kq;
    }

    private async Task<Guid> CoSoHopLe(string s)
    {
        if (!Guid.TryParse(s, out var id)) throw ApiException.BadRequest("co_so_id không hợp lệ");
        if (!await db.CoSos.AnyAsync(c => c.Id == id)) throw ApiException.BadRequest("cơ sở không tồn tại");
        return id;
    }

    /// <summary>Rỗng → null (không phải lớp Basic/Adv/Ôn thi); giá trị lạ → 400.</summary>
    private static string? LoaiGioHopLe(string? s)
    {
        if (string.IsNullOrEmpty(s)) return null;
        return LoaiGioDay.HopLe(s) ? s : throw ApiException.BadRequest("Loại giờ dạy không hợp lệ");
    }

    public async Task<LopHoc> LayTheoId(Guid id)
    {
        var lop = await db.LopHocs.AsNoTracking().Include(x => x.GiaoVien).Include(x => x.QuanLy).Include(x => x.TroGiang).Include(x => x.CoSo).Include(x => x.GvRaDe).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound(KhongThay);
        lop.KhoaHoc = await db.KhoaHocs.AsNoTracking().FirstOrDefaultAsync(k => k.Id == lop.KhoaHocId);
        return lop;
    }

    public async Task<(List<LopHoc> Ds, long Tong)> DanhSach(string tuKhoa, string khoaHocId, string giaoVienId, string quanLyId, string trangThai, PhanTrang p, string troGiangId = "")
    {
        var q = db.LopHocs.AsNoTracking();
        if (tuKhoa != "") q = q.Where(x => EF.Functions.ILike(x.Ten, $"%{tuKhoa}%"));
        if (khoaHocId != "")
        {
            var id = DbLoi.IdLoc(khoaHocId, LoiDanhSach);
            q = q.Where(x => x.KhoaHocId == id);
        }
        if (giaoVienId != "")
        {
            var id = DbLoi.IdLoc(giaoVienId, LoiDanhSach);
            q = q.Where(x => x.GiaoVienId == id);
        }
        if (quanLyId != "")
        {
            var id = DbLoi.IdLoc(quanLyId, LoiDanhSach);
            q = q.Where(x => x.QuanLyId == id);
        }
        if (troGiangId != "")
        {
            var id = DbLoi.IdLoc(troGiangId, LoiDanhSach);
            q = q.Where(x => x.TroGiangId == id);
        }
        if (trangThai != "") q = q.Where(x => x.TrangThai == trangThai);

        var tong = await q.LongCountAsync();
        var ds = await q.Include(x => x.GiaoVien).Include(x => x.QuanLy).Include(x => x.TroGiang).Include(x => x.CoSo).OrderByDescending(x => x.CreatedAt)
            .Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        await db.Preload<LopHoc, KhoaHoc>(ds, l => l.KhoaHocId, (l, k) => l.KhoaHoc = k);
        return (ds, tong);
    }

    public async Task<LopHoc> CapNhat(Guid id, CapNhatLopHocInput input)
    {
        var lop = await db.LopHocs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        var gvCu = lop.GiaoVienId;
        if (input.Ten is not null) lop.Ten = input.Ten;
        if (input.KhoaHocId is not null)
        {
            var kh = Guid.TryParse(input.KhoaHocId, out var k) ? k : throw ApiException.BadRequest("khoa_hoc_id không hợp lệ");
            // Chỉ cho chuyển sang khoá đang kích hoạt; giữ nguyên khoá cũ (kể cả đã ngừng) thì không chặn.
            if (kh != lop.KhoaHocId && !await db.KhoaHocs.AnyAsync(x => x.Id == kh && x.KichHoat != false))
                throw ApiException.BadRequest("khóa học không tồn tại hoặc đã ngừng");
            lop.KhoaHocId = kh;
        }
        if (input.GiaoVienId is not null)
        {
            if (input.GiaoVienId == "") lop.GiaoVienId = null;
            else lop.GiaoVienId = Guid.TryParse(input.GiaoVienId, out var gv) ? gv : throw ApiException.BadRequest("giao_vien_id không hợp lệ");
        }
        if (input.QuanLyId is not null)
        {
            if (input.QuanLyId == "") lop.QuanLyId = null;
            else lop.QuanLyId = Guid.TryParse(input.QuanLyId, out var ql) ? ql : throw ApiException.BadRequest("quan_ly_id không hợp lệ");
        }
        if (input.TroGiangId is not null)
        {
            if (input.TroGiangId == "") lop.TroGiangId = null;
            else lop.TroGiangId = Guid.TryParse(input.TroGiangId, out var tg) ? tg : throw ApiException.BadRequest("tro_giang_id không hợp lệ");
        }
        if (input.CoSoId is not null) lop.CoSoId = input.CoSoId == "" ? null : await CoSoHopLe(input.CoSoId);
        if (input.LoaiGio is not null) lop.LoaiGio = LoaiGioHopLe(input.LoaiGio);
        if (input.MaLop is not null) lop.MaLop = input.MaLop == "" ? null : input.MaLop;
        if (input.LinkZalo is not null) lop.LinkZalo = input.LinkZalo;
        if (input.GhiChu is not null) lop.GhiChu = input.GhiChu;
        if (input.TienHoTro is not null)
        {
            DbExtensions.KiemTraTien(input.TienHoTro);
            lop.TienHoTro = input.TienHoTro;
        }
        if (input.GvRaDeId is not null) lop.GvRaDeId = input.GvRaDeId == "" ? null : await db.NguoiHopLe(input.GvRaDeId, "gv_ra_de_id");
        if (input.HinhThuc is not null) lop.HinhThuc = input.HinhThuc;
        if (input.Phong is not null) lop.Phong = input.Phong;
        if (input.LinkHoc is not null) lop.LinkHoc = input.LinkHoc;
        if (input.SiSoToiDa is not null) lop.SiSoToiDa = input.SiSoToiDa;
        if (input.SoBuoiHocThu is not null && lop.LaHocThu) lop.SoBuoiHocThu = SoBuoiThuHopLe(input.SoBuoiHocThu.Value);
        if (input.NgayBatDau is not null) lop.NgayBatDau = input.NgayBatDau;
        if (input.NgayKetThuc is not null) lop.NgayKetThuc = input.NgayKetThuc;
        if (input.TrangThai is not null) lop.TrangThai = input.TrangThai;
        if (input.Lich is not null) lop.Lich = input.Lich;
        DienLinkHocOnline(lop);
        lop.UpdatedAt = Vn.Now;
        await db.Luu(ApiException.BadRequest);
        // Buổi không có danh sách người dạy trả lương cho GV lớp: đổi GV lớp thì khoản trừ vào muộn đi theo (tru-luong-gv.md §4).
        if (gvCu != lop.GiaoVienId && gvVaoLop is not null) await gvVaoLop.TinhLaiLop(id);
        return await LayTheoId(id);
    }

    public async Task Xoa(Guid id)
    {
        var lop = await db.LopHocs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThay);
        db.LopHocs.Remove(lop);
        // Lớp bị xoá thì bỏ luôn các buổi theo kế hoạch chưa học (buổi đã dạy giữ lại cho lương/báo cáo);
        // nhật ký gộp các buổi này vào thao tác "Xoá lớp".
        db.BuoiHocs.RemoveRange(await db.BuoiHocs.Where(b => b.LopHocId == id && b.TrangThai == BuoiStatus.TheoKeHoach).ToListAsync());
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
    }

    /// <summary>
    /// Sinh các buổi học theo lịch lặp theo tuần, tránh trùng GV/phòng (FR-LH-02).
    /// Buổi trùng bị bỏ qua và báo lại trong kết quả.
    /// </summary>
    public async Task<KetQuaSinhLich> SinhLich(Guid lopId, SinhLichInput input)
    {
        var lop = await LayTheoId(lopId);
        if (lop.NgayBatDau is null) throw ApiException.BadRequest("lớp chưa có ngày bắt đầu");
        if (lop.Lich is not { Count: > 0 }) throw ApiException.BadRequest("lớp chưa có lịch lặp theo tuần");

        // Lớp học thử chỉ sinh số buổi thử; lớp chính thức theo số buổi của khoá.
        var soBuoiMuc = lop.LaHocThu ? lop.SoBuoiHocThu ?? 2 : lop.KhoaHoc?.SoBuoi ?? 0;

        // Sinh lại khi đã học một phần (vd lớp thử vừa chuyển chính thức): các buổi đã dạy được giữ và tính vào
        // số buổi; chỉ sinh phần còn lại, bắt đầu từ ngày sau buổi đã dạy gần nhất.
        DateTimeOffset? batDauTu = null;
        if (input.XoaBuoiCu)
        {
            var daDay = await db.BuoiHocs.AsNoTracking().Where(b => b.LopHocId == lopId && b.TrangThai == BuoiStatus.DaDay)
                .Select(b => b.NgayGio).ToListAsync();
            if (daDay.Count > 0)
            {
                var cuoi = daDay.Max().ToOffset(Vn.Offset);
                batDauTu = Vn.Date(cuoi.Year, cuoi.Month, cuoi.Day).AddDays(1);
                if (soBuoiMuc > 0)
                {
                    soBuoiMuc -= daDay.Count;
                    if (soBuoiMuc <= 0) return new KetQuaSinhLich();
                }
            }
        }

        // Giới hạn ngày: dùng ngày kết thúc, hoặc +1 năm làm chặn an toàn.
        var gioiHan = lop.NgayKetThuc ?? CongMotNam(lop.NgayBatDau.Value);

        var candidates = SinhCandidate(lop, soBuoiMuc, gioiHan, batDauTu);
        if (candidates.Count == 0) return new KetQuaSinhLich();

        // Khoảng ngày để truy vấn các buổi hiện có (phục vụ chống trùng).
        var existing = await LayBuoiChongTrung(lopId, candidates[0].NgayGio, candidates[^1].NgayGio.AddHours(24));

        var kq = new KetQuaSinhLich();
        List<BuoiHoc>? taoDs = null;
        foreach (var cand in candidates)
        {
            var xung = KiemTraTrung(cand, lop, existing);
            if (xung is not null)
            {
                (kq.Trung ??= []).Add(xung);
                continue;
            }
            (taoDs ??= []).Add(cand);
            // Thêm vào existing để các buổi trong cùng đợt sinh cũng không tự đè nhau.
            existing.Add(new BuoiGon(cand.NgayGio, cand.ThoiLuong ?? 0, cand.Phong ?? "", lop.GiaoVienId, lop.Ten));
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            // Qua change tracker để từng buổi xoá/tạo và đổi trạng thái lớp đều có trong nhật ký,
            // gộp dưới thao tác "Sinh lịch buổi học".
            if (input.XoaBuoiCu)
                db.BuoiHocs.RemoveRange(await db.BuoiHocs.Where(b => b.LopHocId == lopId && b.TrangThai == BuoiStatus.TheoKeHoach).ToListAsync());
            if (taoDs is not null) db.BuoiHocs.AddRange(taoDs);
            if (await db.LopHocs.FirstOrDefaultAsync(l => l.Id == lopId && l.TrangThai == LopStatus.SapMo) is { } lopMo)
                lopMo.TrangThai = LopStatus.DangHoc;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            throw ApiException.BadRequest(DbLoi.Msg(e));
        }

        kq.SoBuoiTao = taoDs?.Count ?? 0;
        kq.Buois = taoDs;
        return kq;
    }

    private static int SoBuoiThuHopLe(int n) =>
        n is >= 1 and <= 20 ? n : throw ApiException.BadRequest("Số buổi học thử từ 1 đến 20");

    /// <summary>AddDate(1,0,0) của Go: 29/02 chuẩn hóa thành 01/03 năm sau.</summary>
    private static DateTimeOffset CongMotNam(DateTimeOffset t) =>
        t.Month == 2 && t.Day == 29 ? t.AddYears(1).AddDays(1) : t.AddYears(1);

    /// <summary>Duyệt từng ngày từ NgayBatDau, tạo buổi cho mỗi khung lịch khớp thứ.</summary>
    private static List<BuoiHoc> SinhCandidate(LopHoc lop, int soBuoiMuc, DateTimeOffset gioiHan, DateTimeOffset? batDauTu = null)
    {
        // Sắp khung theo thứ rồi giờ để sinh có thứ tự.
        var khung = lop.Lich!.OrderBy(k => k.Thu).ThenBy(k => k.GioBatDau, StringComparer.Ordinal).ToList();
        var bd = lop.NgayBatDau!.Value.ToOffset(Vn.Offset);
        if (batDauTu is { } tu && tu > bd) bd = tu;
        var start = Vn.Date(bd.Year, bd.Month, bd.Day);

        var outDs = new List<BuoiHoc>();
        for (var d = start; d <= gioiHan; d = d.AddDays(1))
        {
            foreach (var k in khung)
            {
                // Quy ước SRS 1=T2..7=CN, DayOfWeek CN=0..T7=6.
                if ((int)d.DayOfWeek != k.Thu % 7) continue;
                if (!TachGio(k.GioBatDau, out var gioBd, out var phutBd)) continue;
                var ngayGio = Vn.Date(d.Year, d.Month, d.Day, gioBd, phutBd);
                var thoiLuong = 90;
                if (TachGio(k.GioKetThuc, out var gioKt, out var phutKt))
                {
                    var m = (int)(Vn.Date(d.Year, d.Month, d.Day, gioKt, phutKt) - ngayGio).TotalMinutes;
                    if (m > 0) thoiLuong = m;
                }
                outDs.Add(new BuoiHoc
                {
                    Id = Guid.NewGuid(), LopHocId = lop.Id, NgayGio = ngayGio, ThoiLuong = thoiLuong,
                    NoiDung = "", Phong = lop.Phong ?? "", TrangThai = BuoiStatus.TheoKeHoach,
                    LaBasicAdv = lop.LoaiGio == LoaiGioDay.BasicAdvOnThi, GvRaDeId = lop.GvRaDeId, TienHoTro = lop.TienHoTro,
                });
                if (soBuoiMuc > 0 && outDs.Count >= soBuoiMuc) return outDs;
            }
        }
        return outDs;
    }

    // fmt.Sscanf("%d:%d"): cho phép khoảng trắng đầu, dấu, và bỏ qua phần thừa sau số phút (vd "18:00:00").
    [GeneratedRegex(@"^\s*([+-]?\d+):\s*([+-]?\d+)")]
    private static partial Regex GioPhut();

    private static bool TachGio(string? s, out int gio, out int phut)
    {
        gio = phut = 0;
        var m = GioPhut().Match(s ?? "");
        if (!m.Success || !int.TryParse(m.Groups[1].Value, out var h) || !int.TryParse(m.Groups[2].Value, out var p)) return false;
        if (h is < 0 or > 23 || p is < 0 or > 59) return false;
        gio = h;
        phut = p;
        return true;
    }

    /// <summary>Bản gọn của buổi học để kiểm tra trùng (phòng/GV).</summary>
    private sealed record BuoiGon(DateTimeOffset NgayGio, int ThoiLuong, string Phong, Guid? GiaoVienId, string TenLop);

    private async Task<List<BuoiGon>> LayBuoiChongTrung(Guid lopId, DateTimeOffset tu, DateTimeOffset den)
    {
        // Join thô như Go: không xét xóa mềm của lớp, chỉ xét của buổi.
        var rows = await db.BuoiHocs.AsNoTracking().IgnoreQueryFilters()
            .Where(b => b.DeletedAt == null && b.TrangThai != BuoiStatus.Huy && b.LopHocId != lopId && b.NgayGio >= tu && b.NgayGio <= den)
            .Join(db.LopHocs.IgnoreQueryFilters(), b => b.LopHocId, l => l.Id,
                (b, l) => new { b.NgayGio, b.ThoiLuong, b.Phong, l.GiaoVienId, l.Ten })
            .ToListAsync();
        return rows.Select(r => new BuoiGon(r.NgayGio, r.ThoiLuong ?? 0, r.Phong ?? "", r.GiaoVienId, r.Ten)).ToList();
    }

    /// <summary>Trả về xung đột nếu buổi dự kiến trùng phòng hoặc trùng GV.</summary>
    private static XungDotLich? KiemTraTrung(BuoiHoc cand, LopHoc lop, List<BuoiGon> existing)
    {
        var candEnd = cand.NgayGio.AddMinutes(cand.ThoiLuong ?? 0);
        var phong = lop.Phong ?? "";
        foreach (var e in existing)
        {
            var eEnd = e.NgayGio.AddMinutes(e.ThoiLuong);
            if (!(cand.NgayGio < eEnd && e.NgayGio < candEnd)) continue;
            if (phong != "" && e.Phong == phong)
                return new XungDotLich { NgayGio = cand.NgayGio, LyDo = "trùng phòng " + phong, LopTrung = e.TenLop };
            if (lop.GiaoVienId is not null && e.GiaoVienId == lop.GiaoVienId)
                return new XungDotLich { NgayGio = cand.NgayGio, LyDo = "trùng giáo viên", LopTrung = e.TenLop };
        }
        return null;
    }
}
