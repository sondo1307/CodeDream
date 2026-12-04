using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Bảo lưu và tái tục khoá học (qldt/docs/bao-luu-tai-tuc.md).
/// Phạm vi: Admin, Lễ tân/Kế toán mọi lớp; Quản lý chỉ lớp mình quản lý; vai trò khác 403.
/// Tiền: bảo lưu chốt học phí ghi danh cũ = giá trị phần đã học (<see cref="GhiDanh.HocPhiChot"/>); học lại lớp khác thì
/// số tiền bảo lưu chuyển bằng cặp thanh toán chuyen_di (ghi danh cũ) / chuyen_den (ghi danh mới) — không phải doanh thu mới,
/// nên công nợ ghi danh mới = học phí khoá mới − tiền bảo lưu, không tính phí hai lần.
/// </summary>
public class BaoLuuTaiTucService(AppDb db, GhiDanhService ghiDanh, ThongBaoService? thongBao = null)
{
    // ===================== Cấu hình =====================

    public async Task<CauHinhBaoLuuTaiTuc> CauHinh()
    {
        var v = await db.CauHinhs.AsNoTracking().Where(x => x.Ma == CauHinhMa.BaoLuuTaiTuc).Select(x => x.GiaTri).FirstOrDefaultAsync();
        if (string.IsNullOrWhiteSpace(v)) return new CauHinhBaoLuuTaiTuc();
        try
        {
            return (JsonSerializer.Deserialize<CauHinhBaoLuuTaiTuc>(v, CodeDream.Shared.Json.Options) ?? new()).Chuan();
        }
        catch (JsonException)
        {
            return new CauHinhBaoLuuTaiTuc();
        }
    }

    public async Task<CauHinhBaoLuuTaiTuc> LuuCauHinh(CauHinhBaoLuuTaiTuc input)
    {
        var ch = input.Chuan();
        var json = JsonSerializer.Serialize(ch, CodeDream.Shared.Json.Options);
        var row = await db.CauHinhs.FirstOrDefaultAsync(x => x.Ma == CauHinhMa.BaoLuuTaiTuc);
        if (row is null) db.CauHinhs.Add(new CauHinh { Ma = CauHinhMa.BaoLuuTaiTuc, GiaTri = json });
        else row.GiaTri = json;
        await db.Luu(ApiException.BadRequest);
        return ch;
    }

    // ===================== Phạm vi =====================

    /// <summary>null = mọi lớp (Admin, Lễ tân/Kế toán); id quản lý = chỉ lớp của quản lý đó; vai trò khác → 403.</summary>
    public static Guid? PhamViQuanLy(NguoiDung u)
    {
        if (u.CoVaiTro(Roles.Admin) || u.CoVaiTro(Roles.LeTanKeToan)) return null;
        if (u.CoVaiTro(Roles.QuanLy)) return u.Id;
        throw ApiException.Forbidden("Bạn không có quyền chăm sóc học viên");
    }

    private async Task KiemTraLop(NguoiDung u, Guid lopId)
    {
        if (PhamViQuanLy(u) is not { } ql) return;
        if (!await db.LopHocs.IgnoreQueryFilters().AnyAsync(l => l.Id == lopId && l.QuanLyId == ql))
            throw ApiException.Forbidden("Bạn không phụ trách lớp này");
    }

    private static DateOnly HomNay => DateOnly.FromDateTime(Vn.Now.DateTime);

    private static DateTimeOffset DauNgay(DateOnly d) => new(d.ToDateTime(TimeOnly.MinValue), Vn.Offset);

    // ===================== Tính tiền bảo lưu =====================

    /// <summary>Làm tròn tới nghìn đồng.</summary>
    public static decimal TronNghin(decimal v) => decimal.Round(v / 1000m, 0, MidpointRounding.AwayFromZero) * 1000m;

    /// <summary>
    /// Giá trị các buổi đã học = học phí ÷ tổng số buổi × số buổi đã học (tròn nghìn; tổng 0 buổi → 0);
    /// tiền gợi ý bảo lưu = đã đóng ròng − giá trị đã học, không âm.
    /// </summary>
    public static (decimal GiaTriDaHoc, decimal GoiY) TinhTienBaoLuu(decimal hocPhi, int tongSoBuoi, int soBuoiDaHoc, decimal daDongRong)
    {
        var giaTri = tongSoBuoi > 0 ? TronNghin(hocPhi * Math.Min(soBuoiDaHoc, tongSoBuoi) / tongSoBuoi) : 0m;
        return (giaTri, Math.Max(0m, daDongRong - giaTri));
    }

    /// <summary>
    /// Số buổi của ghi danh tính tới ngày bắt đầu bảo lưu: đã học = buổi không huỷ của lớp từ ngày ghi danh tới trước ngày bảo lưu;
    /// tổng = số buổi của khoá (chưa đặt thì số buổi không huỷ của lớp), không nhỏ hơn số đã học.
    /// </summary>
    public async Task<(int Tong, int DaHoc)> DemBuoi(GhiDanh gd, KhoaHoc? khoa, DateOnly ngayBatDau)
    {
        var tu = Vn.DauNgay(gd.NgayGhiDanh);
        var moc = DauNgay(ngayBatDau);
        var buoi = db.BuoiHocs.AsNoTracking().Where(b => b.LopHocId == gd.LopHocId && b.TrangThai != BuoiStatus.Huy);
        var daHoc = await buoi.CountAsync(b => b.NgayGio >= tu && b.NgayGio < moc);
        var tong = khoa is { SoBuoi: > 0 } ? khoa.SoBuoi : await buoi.CountAsync();
        return (Math.Max(tong, daHoc), daHoc);
    }

    private async Task<(GhiDanh Gd, LopHoc? Lop, KhoaHoc? Khoa, HocVien? Hv)> NapGhiDanh(Guid gdId, bool theoDoi = false)
    {
        var q = theoDoi ? db.GhiDanhs : db.GhiDanhs.AsNoTracking();
        var gd = await q.FirstOrDefaultAsync(x => x.Id == gdId) ?? throw ApiException.NotFound("Không tìm thấy ghi danh");
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == gd.LopHocId);
        var khoa = lop is null ? null : await db.KhoaHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(k => k.Id == lop.KhoaHocId);
        var hv = await db.HocViens.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == gd.HocVienId);
        return (gd, lop, khoa, hv);
    }

    /// <summary>Gợi ý số buổi, số tiền trước khi bảo lưu.</summary>
    public async Task<GoiYBaoLuu> GoiY(NguoiDung u, Guid gdId, DateOnly? ngayBatDau)
    {
        var (gd, lop, khoa, hv) = await NapGhiDanh(gdId);
        await KiemTraLop(u, gd.LopHocId);
        var cfg = await CauHinh();
        var ngay = ngayBatDau ?? HomNay;
        var (tong, daHoc) = await DemBuoi(gd, khoa, ngay);
        var hocPhi = gd.HocPhiChot ?? khoa?.HocPhi ?? 0;
        var daDong = await TaiChinhService.DaDongRong(db, gd.Id);
        var (giaTri, goiY) = TinhTienBaoLuu(hocPhi, tong, daHoc, daDong);
        return new GoiYBaoLuu
        {
            GhiDanhId = gd.Id, HocVienId = gd.HocVienId, HoTen = hv?.HoTen ?? "", LopHocId = gd.LopHocId,
            TenLop = lop?.Ten ?? "", TenKhoa = khoa?.Ten ?? "", NgayBatDau = ngay, HanBaoLuu = ngay.AddDays(cfg.HanMacDinhNgay),
            TongSoBuoi = tong, SoBuoiDaHoc = daHoc, SoBuoiConLai = Math.Max(0, tong - daHoc), HocPhi = hocPhi,
            DaDongRong = daDong, GiaTriDaHoc = giaTri, SoTienGoiY = goiY,
            SuaDuocSoTien = u.CoQuyen(Modules.HocPhi, Actions.Update),
        };
    }

    /// <summary>Học phí chốt của ghi danh đang bảo lưu: còn tiền bảo lưu thì = đã đóng − tiền bảo lưu, không thì = giá trị đã học.</summary>
    public static decimal HocPhiChot(decimal daDongRong, decimal soTienBaoLuu, decimal giaTriDaHoc) =>
        soTienBaoLuu > 0 ? daDongRong - soTienBaoLuu : giaTriDaHoc;

    private static decimal KiemTraSoTien(NguoiDung u, decimal? nhap, decimal goiY, decimal daDong)
    {
        var soTien = nhap is { } v ? decimal.Round(v, 0, MidpointRounding.AwayFromZero) : goiY;
        if (soTien != goiY && !u.CoQuyen(Modules.HocPhi, Actions.Update))
            throw ApiException.Forbidden("Chỉ người có quyền học phí mới sửa được số tiền bảo lưu");
        DbExtensions.KiemTraTien(soTien);
        if (soTien > Math.Max(0, daDong)) throw ApiException.BadRequest("Số tiền bảo lưu không được lớn hơn số đã đóng");
        return soTien;
    }

    private static string LyDoHopLe(string? s)
    {
        var lyDo = s?.Trim() ?? "";
        if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do bảo lưu");
        if (lyDo.Length > 1000) throw ApiException.BadRequest("Lý do tối đa 1000 ký tự");
        return lyDo;
    }

    // ===================== Bảo lưu =====================

    /// <summary>Bảo lưu một ghi danh đang học: lưu bản ghi bảo lưu, ghi danh → bảo lưu (rời điểm danh / lớp online / web học code).</summary>
    public async Task<BaoLuuDong> Tao(NguoiDung u, TaoBaoLuuInput input)
    {
        if (!Guid.TryParse(input.GhiDanhId, out var gdId)) throw ApiException.BadRequest("Thiếu ghi danh");
        var (gd, lop, khoa, hv) = await NapGhiDanh(gdId, theoDoi: true);
        await KiemTraLop(u, gd.LopHocId);
        if (gd.TrangThai != GhiDanhStatus.DangHoc) throw ApiException.BadRequest("Chỉ bảo lưu được ghi danh đang học");
        if (await db.BaoLuus.AnyAsync(b => b.GhiDanhId == gdId && b.TrangThai == BaoLuuStatus.DangBaoLuu))
            throw ApiException.BadRequest("Ghi danh này đang bảo lưu");

        var cfg = await CauHinh();
        var ngay = input.NgayBatDau ?? HomNay;
        var han = input.HanBaoLuu ?? ngay.AddDays(cfg.HanMacDinhNgay);
        if (han <= ngay) throw ApiException.BadRequest("Hạn bảo lưu phải sau ngày bắt đầu");
        var lyDo = LyDoHopLe(input.LyDo);

        var (tong, daHoc) = await DemBuoi(gd, khoa, ngay);
        var hocPhi = gd.HocPhiChot ?? khoa?.HocPhi ?? 0;
        var daDong = await TaiChinhService.DaDongRong(db, gd.Id);
        var (giaTri, goiY) = TinhTienBaoLuu(hocPhi, tong, daHoc, daDong);
        var soTien = KiemTraSoTien(u, input.SoTienBaoLuu, goiY, daDong);

        var bl = new BaoLuu
        {
            Id = Guid.NewGuid(), GhiDanhId = gd.Id, HocVienId = gd.HocVienId, LopHocId = gd.LopHocId,
            NgayBatDau = ngay, HanBaoLuu = han, LyDo = lyDo, TongSoBuoi = tong, SoBuoiDaHoc = daHoc,
            SoBuoiConLai = Math.Max(0, tong - daHoc), HocPhi = hocPhi, DaDongRong = daDong, SoTienGoiY = goiY,
            SoTienBaoLuu = soTien, TrangThai = BaoLuuStatus.DangBaoLuu, GhiChu = Gon(input.GhiChu), NguoiTaoId = u.Id,
        };

        await using var tx = await db.Database.BeginTransactionAsync();
        db.BaoLuus.Add(bl);
        gd.TrangThai = GhiDanhStatus.BaoLuu;
        gd.HocPhiChot = HocPhiChot(daDong, soTien, giaTri);
        await db.Luu(ApiException.BadRequest);
        await CapNhatTrangThaiHocVien(gd.HocVienId);
        await tx.CommitAsync();
        return await LayDong(bl.Id);
    }

    /// <summary>Sửa hạn / lý do / số tiền của bảo lưu đang mở (gia hạn).</summary>
    public async Task<BaoLuuDong> Sua(NguoiDung u, Guid id, SuaBaoLuuInput input)
    {
        var bl = await db.BaoLuus.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy bảo lưu");
        await KiemTraLop(u, bl.LopHocId);
        if (bl.TrangThai != BaoLuuStatus.DangBaoLuu) throw ApiException.BadRequest("Bảo lưu đã kết thúc, không sửa được");
        if (input.HanBaoLuu is { } han)
        {
            if (han <= bl.NgayBatDau) throw ApiException.BadRequest("Hạn bảo lưu phải sau ngày bắt đầu");
            if (han != bl.HanBaoLuu) bl.DaNhacHetHanLuc = null; // gia hạn thì nhắc lại khi sắp hết hạn mới
            bl.HanBaoLuu = han;
        }
        if (input.LyDo is not null) bl.LyDo = LyDoHopLe(input.LyDo);
        if (input.GhiChu is not null) bl.GhiChu = Gon(input.GhiChu);
        if (input.SoTienBaoLuu is { } st && decimal.Round(st, 0, MidpointRounding.AwayFromZero) != bl.SoTienBaoLuu)
        {
            if (!u.CoQuyen(Modules.HocPhi, Actions.Update))
                throw ApiException.Forbidden("Chỉ người có quyền học phí mới sửa được số tiền bảo lưu");
            // Ghi danh đang bảo lưu: đã đóng ròng chỉ đổi khi có thu / hoàn thêm.
            var daDong = await TaiChinhService.DaDongRong(db, bl.GhiDanhId);
            var soTien = KiemTraSoTien(u, st, bl.SoTienBaoLuu, daDong);
            var (giaTri, _) = TinhTienBaoLuu(bl.HocPhi, bl.TongSoBuoi, bl.SoBuoiDaHoc, daDong);
            bl.SoTienBaoLuu = soTien;
            if (await db.GhiDanhs.FirstOrDefaultAsync(g => g.Id == bl.GhiDanhId) is { } gd)
                gd.HocPhiChot = HocPhiChot(daDong, soTien, giaTri);
        }
        await db.Luu(ApiException.BadRequest);
        return await LayDong(bl.Id);
    }

    /// <summary>
    /// Học lại từ bảo lưu. Chọn chính lớp cũ = quay lại lớp cũ (ghi danh cũ đang học lại, bỏ học phí chốt).
    /// Lớp khác: tạo ghi danh mới đang học theo luật ghi danh thường, chuyển tiền bảo lưu (chuyen_di → chuyen_den),
    /// ghi danh cũ → nghỉ; bản ghi bảo lưu đóng (đã học lại). Bảo lưu quá hạn vẫn học lại được (tiền không tự mất).
    /// </summary>
    public async Task<BaoLuuDong> HocLai(NguoiDung u, Guid id, HocLaiInput input)
    {
        var bl = await db.BaoLuus.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy bảo lưu");
        await KiemTraLop(u, bl.LopHocId);
        if (bl.TrangThai != BaoLuuStatus.DangBaoLuu) throw ApiException.BadRequest("Bảo lưu đã kết thúc");
        if (!Guid.TryParse(input.LopHocId, out var lopId)) throw ApiException.BadRequest("Vui lòng chọn lớp học lại");
        var lopMoi = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId)
            ?? throw ApiException.BadRequest("lớp học không tồn tại");
        if (lopMoi.TrangThai == LopStatus.HoanThanh) throw ApiException.BadRequest("Lớp đã kết thúc, chọn lớp khác");
        var gd = await db.GhiDanhs.FirstOrDefaultAsync(g => g.Id == bl.GhiDanhId) ?? throw ApiException.NotFound("Không tìm thấy ghi danh");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = Vn.Now;
        if (lopId == bl.LopHocId)
        {
            await KiemTraSiSo(lopMoi);
            gd.TrangThai = GhiDanhStatus.DangHoc;
            gd.HocPhiChot = null;
            bl.LopMoiId = lopId;
        }
        else
        {
            var lopCu = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == bl.LopHocId);
            var tenCu = lopCu?.Ten ?? "";
            if (bl.SoTienBaoLuu > await TaiChinhService.DaDongRong(db, gd.Id))
                throw ApiException.BadRequest("Ghi danh cũ đã hoàn bớt học phí: sửa lại số tiền bảo lưu trước khi học lại");
            var ghiChu = Gon(input.GhiChu) ?? $"Học lại từ bảo lưu lớp {tenCu}";
            var moiId = await ghiDanh.GhiVaoLop(lopId, bl.HocVienId, input.NgayGhiDanh, ghiChu);
            if (bl.SoTienBaoLuu > 0)
            {
                db.ThanhToans.Add(new ThanhToan
                {
                    GhiDanhId = gd.Id, SoTien = bl.SoTienBaoLuu, Ngay = now, PhuongThuc = PhuongThucTT.BaoLuu,
                    TrangThai = ThanhToanStatus.ChuyenDi, MaGiaoDich = "", GhiChu = $"Chuyển tiền bảo lưu sang lớp {lopMoi.Ten}",
                    NguoiThuId = u.Id,
                });
                db.ThanhToans.Add(new ThanhToan
                {
                    GhiDanhId = moiId, SoTien = bl.SoTienBaoLuu, Ngay = now, PhuongThuc = PhuongThucTT.BaoLuu,
                    TrangThai = ThanhToanStatus.ChuyenDen, MaGiaoDich = "", GhiChu = $"Tiền bảo lưu chuyển từ lớp {tenCu}",
                    NguoiThuId = u.Id,
                });
            }
            gd.TrangThai = GhiDanhStatus.Nghi;
            gd.GhiChu = string.IsNullOrWhiteSpace(gd.GhiChu) ? $"Học lại lớp {lopMoi.Ten} từ bảo lưu" : $"{gd.GhiChu}\nHọc lại lớp {lopMoi.Ten} từ bảo lưu";
            bl.LopMoiId = lopId;
            bl.GhiDanhMoiId = moiId;
        }
        bl.TrangThai = BaoLuuStatus.DaHocLai;
        bl.KetThucLuc = now;
        bl.NguoiXuLyId = u.Id;
        await db.Luu(ApiException.BadRequest);
        await CapNhatTrangThaiHocVien(bl.HocVienId);
        await tx.CommitAsync();
        return await LayDong(bl.Id);
    }

    /// <summary>Huỷ bảo lưu (bảo lưu nhầm / học viên quay lại ngay): ghi danh cũ đang học lại, bỏ học phí chốt.</summary>
    public async Task<BaoLuuDong> Huy(NguoiDung u, Guid id, HuyBaoLuuInput input)
    {
        var bl = await db.BaoLuus.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy bảo lưu");
        await KiemTraLop(u, bl.LopHocId);
        if (bl.TrangThai != BaoLuuStatus.DangBaoLuu) throw ApiException.BadRequest("Bảo lưu đã kết thúc");
        if (await db.GhiDanhs.FirstOrDefaultAsync(g => g.Id == bl.GhiDanhId) is { } gd)
        {
            gd.TrangThai = GhiDanhStatus.DangHoc;
            gd.HocPhiChot = null;
        }
        bl.TrangThai = BaoLuuStatus.DaHuy;
        bl.KetThucLuc = Vn.Now;
        bl.NguoiXuLyId = u.Id;
        if (Gon(input.LyDo) is { } lyDo) bl.GhiChu = string.IsNullOrWhiteSpace(bl.GhiChu) ? $"Huỷ: {lyDo}" : $"{bl.GhiChu}\nHuỷ: {lyDo}";
        await db.Luu(ApiException.BadRequest);
        await CapNhatTrangThaiHocVien(bl.HocVienId);
        return await LayDong(bl.Id);
    }

    private async Task KiemTraSiSo(LopHoc lop)
    {
        if (lop.SiSoToiDa is not > 0) return;
        var siSo = await db.GhiDanhs.CountAsync(g => g.LopHocId == lop.Id && g.TrangThai == GhiDanhStatus.DangHoc);
        if (siSo >= lop.SiSoToiDa) throw ApiException.BadRequest("lớp đã đủ sĩ số tối đa");
    }

    /// <summary>Trạng thái học viên theo các ghi danh: còn lớp đang học → đang học; không còn mà có bảo lưu mở → bảo lưu.</summary>
    private async Task CapNhatTrangThaiHocVien(Guid hvId)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(h => h.Id == hvId);
        if (hv is null || hv.TrangThai == HocVienStatus.Nghi && !await db.GhiDanhs.AnyAsync(g => g.HocVienId == hvId && g.TrangThai == GhiDanhStatus.DangHoc))
            return;
        var moi = await db.GhiDanhs.AnyAsync(g => g.HocVienId == hvId && g.TrangThai == GhiDanhStatus.DangHoc) ? HocVienStatus.DangHoc
            : await db.BaoLuus.AnyAsync(b => b.HocVienId == hvId && b.TrangThai == BaoLuuStatus.DangBaoLuu) ? HocVienStatus.BaoLuu
            : hv.TrangThai;
        if (moi == hv.TrangThai) return;
        hv.TrangThai = moi;
        await db.SaveChangesAsync();
    }

    private static string? Gon(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    // ===================== Danh sách bảo lưu =====================

    public async Task<BaoLuuDong> LayDong(Guid id)
    {
        var bl = await db.BaoLuus.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy bảo lưu");
        return (await DienDong([bl], await CauHinh()))[0];
    }

    /// <summary>
    /// Danh sách bảo lưu theo phạm vi. trangThai: "" = đang mở (gồm sắp hết hạn, hết hạn); dang_bao_luu / sap_het_han / het_han
    /// lọc theo trạng thái hiệu lực; da_hoc_lai / da_huy; tat_ca = mọi bản ghi.
    /// </summary>
    public async Task<List<BaoLuuDong>> DanhSach(Guid? quanLyId, string? trangThai, Guid? hocVienId = null)
    {
        var q = db.BaoLuus.AsNoTracking();
        if (quanLyId is { } ql) q = q.Where(b => db.LopHocs.IgnoreQueryFilters().Where(l => l.QuanLyId == ql).Select(l => l.Id).Contains(b.LopHocId));
        if (hocVienId is { } hv) q = q.Where(b => b.HocVienId == hv);
        var tt = trangThai ?? "";
        if (tt is "" or BaoLuuStatus.DangBaoLuu or BaoLuuStatus.SapHetHan or BaoLuuStatus.HetHan)
            q = q.Where(b => b.TrangThai == BaoLuuStatus.DangBaoLuu);
        else if (tt is BaoLuuStatus.DaHocLai or BaoLuuStatus.DaHuy)
            q = q.Where(b => b.TrangThai == tt);
        var ds = await DienDong(await q.ToListAsync(), await CauHinh());
        if (tt is BaoLuuStatus.DangBaoLuu or BaoLuuStatus.SapHetHan or BaoLuuStatus.HetHan)
            ds = ds.Where(d => d.TrangThaiHieuLuc == tt).ToList();
        return ds.OrderBy(d => d.TrangThai == BaoLuuStatus.DangBaoLuu ? 0 : 1).ThenBy(d => d.HanBaoLuu)
            .ThenByDescending(d => d.CreatedAt).ToList();
    }

    private async Task<List<BaoLuuDong>> DienDong(List<BaoLuu> ds, CauHinhBaoLuuTaiTuc cfg)
    {
        var lopIds = ds.Select(b => b.LopHocId).Concat(ds.Where(b => b.LopMoiId is not null).Select(b => b.LopMoiId!.Value)).Distinct().ToList();
        var lops = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
        var khoaIds = lops.Values.Select(l => l.KhoaHocId).Distinct().ToList();
        var khoas = await db.KhoaHocs.AsNoTracking().IgnoreQueryFilters().Where(k => khoaIds.Contains(k.Id)).ToDictionaryAsync(k => k.Id, k => k.Ten);
        var hvIds = ds.Select(b => b.HocVienId).Distinct().ToList();
        var hvs = await db.HocViens.AsNoTracking().IgnoreQueryFilters().Where(h => hvIds.Contains(h.Id)).ToDictionaryAsync(h => h.Id, h => h.HoTen);
        var nguoiIds = ds.Where(b => b.NguoiTaoId is not null).Select(b => b.NguoiTaoId!.Value).Distinct().ToList();
        var nguoi = await db.NguoiDungs.AsNoTracking().IgnoreQueryFilters().Where(n => nguoiIds.Contains(n.Id)).ToDictionaryAsync(n => n.Id, n => n.HoTen);
        var homNay = HomNay;
        return ds.Select(b =>
        {
            var lop = lops.GetValueOrDefault(b.LopHocId);
            return new BaoLuuDong
            {
                Id = b.Id, GhiDanhId = b.GhiDanhId, HocVienId = b.HocVienId, HoTen = hvs.GetValueOrDefault(b.HocVienId) ?? "",
                LopHocId = b.LopHocId, TenLop = lop?.Ten ?? "", KhoaHocId = lop?.KhoaHocId,
                TenKhoa = lop is null ? "" : khoas.GetValueOrDefault(lop.KhoaHocId) ?? "",
                NgayBatDau = b.NgayBatDau, HanBaoLuu = b.HanBaoLuu, SoNgayConLai = b.HanBaoLuu.DayNumber - homNay.DayNumber,
                LyDo = b.LyDo, TongSoBuoi = b.TongSoBuoi, SoBuoiDaHoc = b.SoBuoiDaHoc, SoBuoiConLai = b.SoBuoiConLai,
                HocPhi = b.HocPhi, DaDongRong = b.DaDongRong, SoTienGoiY = b.SoTienGoiY, SoTienBaoLuu = b.SoTienBaoLuu,
                TrangThai = b.TrangThai, TrangThaiHieuLuc = b.TrangThaiHieuLuc(homNay, cfg.NhacTruocNgay), GhiChu = b.GhiChu,
                LopMoiId = b.LopMoiId, TenLopMoi = b.LopMoiId is { } lm ? lops.GetValueOrDefault(lm)?.Ten : null,
                GhiDanhMoiId = b.GhiDanhMoiId, KetThucLuc = b.KetThucLuc,
                TenNguoiTao = b.NguoiTaoId is { } nt ? nguoi.GetValueOrDefault(nt) : null, CreatedAt = b.CreatedAt,
            };
        }).ToList();
    }

    // ===================== Tái tục =====================

    private sealed record UngVien(GhiDanh Gd, LopHoc Lop, string LyDo, int SoBuoiConLai, DateTimeOffset? NgayKetThuc);

    /// <summary>
    /// Ghi danh cần tái tục (chưa lọc theo chăm sóc): lớp đang học còn ≤ ngưỡng buổi chưa học, hoặc lớp hoàn thành trong N ngày;
    /// bỏ lớp học thử, học viên nghỉ hẳn, học viên đã có lớp khác đang học/sắp học (lớp đó không cũng sắp kết thúc) hoặc đang bảo lưu.
    /// </summary>
    private async Task<List<UngVien>> UngVienTaiTuc(Guid? quanLyId, CauHinhBaoLuuTaiTuc cfg, DateTimeOffset now)
    {
        var mocKetThuc = now.AddDays(-cfg.SoNgaySauKetThuc);
        var qLop = db.LopHocs.AsNoTracking().Where(l => !l.LaHocThu
            && (l.TrangThai == LopStatus.DangHoc || l.TrangThai == LopStatus.HoanThanh && (l.NgayKetThuc == null || l.NgayKetThuc >= mocKetThuc)));
        if (quanLyId is { } ql) qLop = qLop.Where(l => l.QuanLyId == ql);
        var lops = await qLop.ToListAsync();
        var lopIds = lops.Select(l => l.Id).ToList();
        var buoi = (await db.BuoiHocs.AsNoTracking().Where(b => lopIds.Contains(b.LopHocId) && b.TrangThai != BuoiStatus.Huy)
                .Select(b => new { b.LopHocId, b.NgayGio }).ToListAsync())
            .GroupBy(b => b.LopHocId).ToDictionary(g => g.Key, g => (Tong: g.Count(), Con: g.Count(x => x.NgayGio >= now), Cuoi: g.Max(x => x.NgayGio)));

        var lopKetThuc = new Dictionary<Guid, (LopHoc Lop, string LyDo, int Con, DateTimeOffset? KetThuc)>();
        foreach (var l in lops)
        {
            var b = buoi.GetValueOrDefault(l.Id);
            if (l.TrangThai == LopStatus.DangHoc)
            {
                if (b.Tong > 0 && b.Con <= cfg.NguongBuoi) lopKetThuc[l.Id] = (l, LyDoTaiTuc.SapKetThuc, b.Con, l.NgayKetThuc ?? b.Cuoi);
            }
            else
            {
                var kt = l.NgayKetThuc ?? (b.Tong > 0 ? b.Cuoi : (DateTimeOffset?)null);
                if (kt is { } k && k >= mocKetThuc && k <= now.AddDays(1)) lopKetThuc[l.Id] = (l, LyDoTaiTuc.VuaKetThuc, 0, kt);
            }
        }
        if (lopKetThuc.Count == 0) return [];

        var idsKt = lopKetThuc.Keys.ToList();
        var gds = await db.GhiDanhs.AsNoTracking()
            .Where(g => idsKt.Contains(g.LopHocId) && (g.TrangThai == GhiDanhStatus.DangHoc || g.TrangThai == GhiDanhStatus.HoanThanh))
            .ToListAsync();
        var hvIds = gds.Select(g => g.HocVienId).Distinct().ToList();
        var hvNghi = (await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id) && h.TrangThai == HocVienStatus.Nghi)
            .Select(h => h.Id).ToListAsync()).ToHashSet();
        // Học viên đã có lớp khác đang học / sắp học (không thuộc nhóm lớp sắp/vừa kết thúc).
        var daCoLop = (await db.GhiDanhs.AsNoTracking()
            .Where(g => hvIds.Contains(g.HocVienId) && g.TrangThai == GhiDanhStatus.DangHoc && !idsKt.Contains(g.LopHocId)
                && db.LopHocs.Any(l => l.Id == g.LopHocId && !l.LaHocThu
                    && (l.TrangThai == LopStatus.SapMo || l.TrangThai == LopStatus.DangHoc || l.TrangThai == LopStatus.TamDung)))
            .Select(g => g.HocVienId).ToListAsync()).ToHashSet();
        var dangBaoLuu = (await db.BaoLuus.AsNoTracking().Where(b => hvIds.Contains(b.HocVienId) && b.TrangThai == BaoLuuStatus.DangBaoLuu)
            .Select(b => b.HocVienId).ToListAsync()).ToHashSet();

        return gds.Where(g => !hvNghi.Contains(g.HocVienId) && !daCoLop.Contains(g.HocVienId) && !dangBaoLuu.Contains(g.HocVienId))
            .Select(g =>
            {
                var k = lopKetThuc[g.LopHocId];
                return new UngVien(g, k.Lop, k.LyDo, k.Con, k.KetThuc);
            }).ToList();
    }

    /// <summary>
    /// Danh sách cần tái tục. chamSoc: "" = mọi trạng thái trừ "không tái tục"; tat_ca = tất cả; mã trạng thái chăm sóc = lọc đúng trạng thái.
    /// </summary>
    public async Task<List<TaiTucDong>> DanhSachTaiTuc(Guid? quanLyId, string? chamSoc)
    {
        var cfg = await CauHinh();
        var uv = await UngVienTaiTuc(quanLyId, cfg, Vn.Now);
        var gdIds = uv.Select(x => x.Gd.Id).ToList();
        var cs = await db.ChamSocTaiTucs.AsNoTracking().Where(c => gdIds.Contains(c.GhiDanhId)).ToDictionaryAsync(c => c.GhiDanhId);
        var hvIds = uv.Select(x => x.Gd.HocVienId).Distinct().ToList();
        var hvs = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id)).ToDictionaryAsync(h => h.Id);
        var khoaIds = uv.Select(x => x.Lop.KhoaHocId).Distinct().ToList();
        var khoas = await db.KhoaHocs.AsNoTracking().IgnoreQueryFilters().Where(k => khoaIds.Contains(k.Id)).ToDictionaryAsync(k => k.Id, k => k.Ten);

        var ds = uv.Select(x =>
        {
            var c = cs.GetValueOrDefault(x.Gd.Id);
            var hv = hvs.GetValueOrDefault(x.Gd.HocVienId);
            return new TaiTucDong
            {
                GhiDanhId = x.Gd.Id, HocVienId = x.Gd.HocVienId, HoTen = hv?.HoTen ?? "", SoDienThoai = hv?.SoDienThoai,
                LopHocId = x.Lop.Id, TenLop = x.Lop.Ten, KhoaHocId = x.Lop.KhoaHocId, TenKhoa = khoas.GetValueOrDefault(x.Lop.KhoaHocId) ?? "",
                TrangThaiLop = x.Lop.TrangThai, LyDo = x.LyDo, SoBuoiConLai = x.SoBuoiConLai, NgayKetThuc = x.NgayKetThuc,
                TrangThaiChamSoc = c?.TrangThai ?? ChamSocStatus.ChuaLienHe, NgayHen = c?.NgayHen, LyDoKhongTaiTuc = c?.LyDo,
                GhiChuChamSoc = c?.GhiChu, LienHeLuc = c?.LienHeLuc,
            };
        });
        ds = (chamSoc ?? "") switch
        {
            "" => ds.Where(d => d.TrangThaiChamSoc != ChamSocStatus.KhongTaiTuc),
            "tat_ca" => ds,
            var tt => ds.Where(d => d.TrangThaiChamSoc == tt),
        };
        return ds.OrderBy(d => d.LyDo == LyDoTaiTuc.SapKetThuc ? 0 : 1).ThenBy(d => d.SoBuoiConLai)
            .ThenByDescending(d => d.NgayKetThuc).ThenBy(d => d.HoTen).ToList();
    }

    /// <summary>Gợi ý khoá tiếp theo (khoá lấy khoá hiện tại làm tiên quyết) và lớp đang tuyển của các khoá đó.</summary>
    public async Task<GoiYTaiTuc> GoiYTaiTuc(NguoiDung u, Guid gdId)
    {
        var (gd, lop, khoa, _) = await NapGhiDanh(gdId);
        await KiemTraLop(u, gd.LopHocId);
        var khoaId = lop?.KhoaHocId ?? Guid.Empty;
        var tiepTheo = await db.KhoaHocs.AsNoTracking().Where(k => k.KhoaTienQuyetId == khoaId && k.KichHoat != false)
            .OrderBy(k => k.Ten).Select(k => new KhoaGoiY { Id = k.Id, Ten = k.Ten, LaTiepTheo = true }).ToListAsync();
        var khoaLoc = tiepTheo.Select(k => k.Id).ToList();

        var daCo = db.GhiDanhs.Where(g => g.HocVienId == gd.HocVienId).Select(g => g.LopHocId);
        var qLop = db.LopHocs.AsNoTracking().Where(l => !l.LaHocThu && l.Id != gd.LopHocId && !daCo.Contains(l.Id)
            && (l.TrangThai == LopStatus.SapMo || l.TrangThai == LopStatus.DangHoc));
        if (khoaLoc.Count > 0) qLop = qLop.Where(l => khoaLoc.Contains(l.KhoaHocId));
        var lops = await qLop.ToListAsync();
        var ids = lops.Select(l => l.Id).ToList();
        var siSo = (await db.GhiDanhs.AsNoTracking().Where(g => ids.Contains(g.LopHocId) && g.TrangThai == GhiDanhStatus.DangHoc)
            .Select(g => g.LopHocId).ToListAsync()).GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
        var kIds = lops.Select(l => l.KhoaHocId).Distinct().ToList();
        var tenKhoa = await db.KhoaHocs.AsNoTracking().Where(k => kIds.Contains(k.Id)).ToDictionaryAsync(k => k.Id, k => k.Ten);
        return new GoiYTaiTuc
        {
            GhiDanhId = gd.Id, KhoaHienTaiId = khoaId, TenKhoaHienTai = khoa?.Ten ?? "", KhoaGoiY = tiepTheo,
            Lop = lops.Select(l => new LopDangTuyen
                {
                    Id = l.Id, Ten = l.Ten, KhoaHocId = l.KhoaHocId, TenKhoa = tenKhoa.GetValueOrDefault(l.KhoaHocId) ?? "",
                    TrangThai = l.TrangThai, NgayBatDau = l.NgayBatDau, SiSo = siSo.GetValueOrDefault(l.Id), SiSoToiDa = l.SiSoToiDa,
                })
                .Where(l => l.SiSoToiDa is not > 0 || l.SiSo < l.SiSoToiDa)
                .OrderBy(l => l.TrangThai == LopStatus.SapMo ? 0 : 1).ThenBy(l => l.NgayBatDau).ThenBy(l => l.Ten).Take(100).ToList(),
        };
    }

    /// <summary>Tái tục: ghi danh học viên vào lớp mới theo luật ghi danh thường (công nợ = học phí khoá mới), đánh dấu chăm sóc "đã tái tục".</summary>
    public async Task<GhiDanh> TaiTuc(NguoiDung u, TaiTucInput input)
    {
        if (!Guid.TryParse(input.GhiDanhId, out var gdId)) throw ApiException.BadRequest("Thiếu ghi danh");
        if (!Guid.TryParse(input.LopHocId, out var lopId)) throw ApiException.BadRequest("Vui lòng chọn lớp tái tục");
        var gd = await db.GhiDanhs.AsNoTracking().FirstOrDefaultAsync(g => g.Id == gdId) ?? throw ApiException.NotFound("Không tìm thấy ghi danh");
        await KiemTraLop(u, gd.LopHocId);
        if (lopId == gd.LopHocId) throw ApiException.BadRequest("Chọn lớp khác lớp hiện tại");
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.BadRequest("lớp học không tồn tại");
        if (lop.TrangThai == LopStatus.HoanThanh) throw ApiException.BadRequest("Lớp đã kết thúc, chọn lớp khác");

        await using var tx = await db.Database.BeginTransactionAsync();
        var moiId = await ghiDanh.GhiVaoLop(lopId, gd.HocVienId, input.NgayGhiDanh, Gon(input.GhiChu) ?? "Tái tục");
        var cs = await LayHoacTaoChamSoc(gd);
        cs.TrangThai = ChamSocStatus.DaTaiTuc;
        cs.GhiDanhMoiId = moiId;
        cs.NguoiCapNhatId = u.Id;
        cs.LienHeLuc = Vn.Now;
        await db.Luu(ApiException.BadRequest);
        await tx.CommitAsync();
        return await ghiDanh.LayTheoId(moiId);
    }

    private async Task<ChamSocTaiTuc> LayHoacTaoChamSoc(GhiDanh gd)
    {
        var cs = await db.ChamSocTaiTucs.FirstOrDefaultAsync(c => c.GhiDanhId == gd.Id);
        if (cs is not null) return cs;
        cs = new ChamSocTaiTuc { Id = Guid.NewGuid(), GhiDanhId = gd.Id, HocVienId = gd.HocVienId, LopHocId = gd.LopHocId };
        db.ChamSocTaiTucs.Add(cs);
        return cs;
    }

    /// <summary>Ghi trạng thái chăm sóc tái tục (đã liên hệ / hẹn / không tái tục + lý do).</summary>
    public async Task<ChamSocTaiTuc> GhiChamSoc(NguoiDung u, Guid gdId, ChamSocInput input)
    {
        var gd = await db.GhiDanhs.AsNoTracking().FirstOrDefaultAsync(g => g.Id == gdId) ?? throw ApiException.NotFound("Không tìm thấy ghi danh");
        await KiemTraLop(u, gd.LopHocId);
        var tt = input.TrangThai?.Trim() ?? "";
        if (!ChamSocStatus.HopLe(tt) || tt == ChamSocStatus.DaTaiTuc)
            throw ApiException.BadRequest("Trạng thái chăm sóc không hợp lệ");
        if (tt == ChamSocStatus.Hen && input.NgayHen is null) throw ApiException.BadRequest("Vui lòng chọn ngày hẹn");
        var lyDo = Gon(input.LyDo);
        if (tt == ChamSocStatus.KhongTaiTuc && lyDo is null) throw ApiException.BadRequest("Vui lòng nhập lý do không tái tục");
        if (lyDo?.Length > 1000 || input.GhiChu?.Length > 2000) throw ApiException.BadRequest("Nội dung quá dài");

        var cs = await LayHoacTaoChamSoc(gd);
        if (cs.TrangThai == ChamSocStatus.DaTaiTuc) throw ApiException.BadRequest("Học viên đã tái tục");
        cs.TrangThai = tt;
        cs.NgayHen = tt == ChamSocStatus.Hen ? input.NgayHen : null;
        cs.LyDo = lyDo;
        cs.GhiChu = Gon(input.GhiChu);
        cs.NguoiCapNhatId = u.Id;
        cs.LienHeLuc = tt == ChamSocStatus.ChuaLienHe ? null : Vn.Now;
        await db.Luu(ApiException.BadRequest);
        return cs;
    }

    // ===================== Thống kê, nhắc =====================

    /// <summary>
    /// Số liệu cho Dashboard / trang Bảo lưu &amp; tái tục. Tỉ lệ tái tục = số học viên có lớp kết thúc trong kỳ (KyTyLeNgay ngày)
    /// đã ghi danh lớp khác sau ghi danh lớp đó ÷ số học viên có lớp kết thúc trong kỳ.
    /// </summary>
    public async Task<ThongKeBaoLuuTaiTuc> ThongKe(Guid? quanLyId)
    {
        var cfg = await CauHinh();
        var now = Vn.Now;
        var tk = new ThongKeBaoLuuTaiTuc { KyNgay = cfg.KyTyLeNgay };

        var ds = await DanhSachTaiTuc(quanLyId, "tat_ca");
        tk.CanTaiTuc = ds.Count(d => d.TrangThaiChamSoc != ChamSocStatus.KhongTaiTuc);
        tk.ChuaLienHe = ds.Count(d => d.TrangThaiChamSoc == ChamSocStatus.ChuaLienHe);
        tk.DaLienHe = ds.Count(d => d.TrangThaiChamSoc == ChamSocStatus.DaLienHe);
        tk.Hen = ds.Count(d => d.TrangThaiChamSoc == ChamSocStatus.Hen);
        tk.KhongTaiTuc = ds.Count(d => d.TrangThaiChamSoc == ChamSocStatus.KhongTaiTuc);

        // Tỉ lệ tái tục trong kỳ.
        var moc = now.AddDays(-cfg.KyTyLeNgay);
        var qLop = db.LopHocs.AsNoTracking().Where(l => !l.LaHocThu && l.TrangThai == LopStatus.HoanThanh
            && l.NgayKetThuc != null && l.NgayKetThuc >= moc && l.NgayKetThuc <= now);
        if (quanLyId is { } ql) qLop = qLop.Where(l => l.QuanLyId == ql);
        var lopIds = await qLop.Select(l => l.Id).ToListAsync();
        var gdKt = await db.GhiDanhs.AsNoTracking()
            .Where(g => lopIds.Contains(g.LopHocId) && (g.TrangThai == GhiDanhStatus.DangHoc || g.TrangThai == GhiDanhStatus.HoanThanh))
            .Select(g => new { g.HocVienId, g.LopHocId, g.NgayGhiDanh }).ToListAsync();
        var hvIds = gdKt.Select(g => g.HocVienId).Distinct().ToList();
        var gdKhac = await db.GhiDanhs.AsNoTracking().Where(g => hvIds.Contains(g.HocVienId))
            .Select(g => new { g.HocVienId, g.LopHocId, g.NgayGhiDanh }).ToListAsync();
        tk.SoKetThucKy = hvIds.Count;
        tk.SoDaTaiTucKy = hvIds.Count(hv => gdKt.Where(g => g.HocVienId == hv)
            .Any(g => gdKhac.Any(k => k.HocVienId == hv && k.LopHocId != g.LopHocId && k.NgayGhiDanh > g.NgayGhiDanh)));
        tk.TyLeTaiTuc = tk.SoKetThucKy > 0 ? Math.Round(100.0 * tk.SoDaTaiTucKy / tk.SoKetThucKy, 1) : null;

        // Bảo lưu đang mở.
        var bls = await DanhSach(quanLyId, "");
        tk.DangBaoLuu = bls.Count;
        tk.BaoLuuSapHetHan = bls.Count(b => b.TrangThaiHieuLuc == BaoLuuStatus.SapHetHan);
        tk.BaoLuuHetHan = bls.Count(b => b.TrangThaiHieuLuc == BaoLuuStatus.HetHan);
        return tk;
    }

    /// <summary>
    /// Nhắc trong app (một lần mỗi hạn) quản lý của lớp — lớp chưa có quản lý thì nhắc Admin — các bảo lưu sắp hết hạn / đã hết hạn.
    /// Trả số bảo lưu đã nhắc. Chạy nền mỗi giờ (<see cref="BaoLuuNen"/>).
    /// </summary>
    public async Task<int> NhacSapHetHan(DateTimeOffset now, CancellationToken ct = default)
    {
        if (thongBao is null) return 0;
        var cfg = await CauHinh();
        var homNay = DateOnly.FromDateTime(now.DateTime);
        var hanToiDa = homNay.AddDays(cfg.NhacTruocNgay);
        var ds = await db.BaoLuus.Where(b => b.TrangThai == BaoLuuStatus.DangBaoLuu && b.DaNhacHetHanLuc == null && b.HanBaoLuu <= hanToiDa)
            .ToListAsync(ct);
        if (ds.Count == 0) return 0;
        var admins = await db.NguoiDungs.AsNoTracking().Where(n => n.TrangThai == UserStatus.Active && n.VaiTros!.Any(v => v.Ma == Roles.Admin))
            .Select(n => n.Id).ToListAsync(ct);
        var dong = (await DienDong(ds, cfg)).ToDictionary(d => d.Id);
        var dem = 0;
        foreach (var bl in ds)
        {
            var ql = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => l.Id == bl.LopHocId).Select(l => l.QuanLyId).FirstOrDefaultAsync(ct);
            List<Guid> nhan = ql is { } q ? [q] : admins;
            var d = dong[bl.Id];
            var noiDung = bl.HanBaoLuu < homNay
                ? $"Bảo lưu của {d.HoTen} (lớp {d.TenLop}) đã hết hạn ngày {bl.HanBaoLuu:dd/MM/yyyy}. Tiền bảo lưu vẫn giữ, hãy liên hệ học viên."
                : $"Bảo lưu của {d.HoTen} (lớp {d.TenLop}) hết hạn ngày {bl.HanBaoLuu:dd/MM/yyyy}. Hãy liên hệ để xếp lớp học lại.";
            foreach (var id in nhan)
                await thongBao.Gui(id, LoaiThongBao.Chung, "Bảo lưu sắp hết hạn", noiDung,
                    new Dictionary<string, object?> { ["loai"] = "bao_luu", ["bao_luu_id"] = bl.Id.ToString() });
            bl.DaNhacHetHanLuc = now;
            dem++;
        }
        await db.SaveChangesAsync(ct);
        return dem;
    }
}
