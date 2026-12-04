using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Đánh thức dịch vụ nền gửi Google Drive ngay khi có việc mới (không phải đợi tới chu kỳ quét).</summary>
public sealed class TinHieuHangDoiDrive
{
    private readonly SemaphoreSlim _s = new(0, 1);

    public void Bao()
    {
        try { if (_s.CurrentCount == 0) _s.Release(); }
        catch (SemaphoreFullException) { }
    }

    /// <summary>Đợi tới khi có tín hiệu hoặc hết <paramref name="toiDa"/>.</summary>
    public Task<bool> Cho(TimeSpan toiDa, CancellationToken ct) => _s.WaitAsync(toiDa, ct);
}

/// <summary>
/// Google Drive làm kho ngoài (<see cref="IKhoNgoai"/>): cấu hình (folder id gốc + khoá tài khoản dịch vụ mã hoá bằng
/// Data Protection trong cau_hinh), hàng đợi bền (bảng hang_doi_kho_ngoai + file tạm trong LUU_TRU_DIR/hang-doi-drive),
/// và một lượt gửi (<see cref="XuLyMotLuot"/>) mà <see cref="HangDoiDriveNen"/> gọi định kỳ. Gửi qua
/// <see cref="ThuMucLopService.LuuFile"/> với <see cref="KhoDrive"/> nên cây thư mục, nhớ id theo lớp và thay file cũ
/// giống hệt kho máy chủ. Khoá không bao giờ ra khỏi lớp này (không trả API, không ghi log).
/// </summary>
public partial class DriveLuuTruService(
    AppDb db, AppConfig cfg, IDataProtectionProvider baoVe, IDriveApiFactory driveApi, ThuMucLopService thuMucLop,
    LuuTruService luuTru, TinHieuHangDoiDrive tinHieu, ILogger<DriveLuuTruService> log) : IKhoNgoai
{
    /// <summary>Số lần thử tối đa với lỗi tạm thời / lỗi cấu hình trước khi dừng (giãn cách 30 giây, gấp đôi mỗi lần, tối đa 1 giờ: ~5 giờ).</summary>
    public const int SoLanThuToiDa = 10;

    /// <summary>Số việc mỗi lượt gửi.</summary>
    public const int MoiLuot = 20;

    private const string MucDichBaoVe = "CodeDream.LuuTru.DriveKhoaDichVu";

    private IDataProtector BaoVe => baoVe.CreateProtector(MucDichBaoVe);

    public string Ma => KhoLuu.Drive;

    public string ThuMucHangDoi => Path.Combine(Path.GetFullPath(cfg.LuuTruDir), "hang-doi-drive");

    /// <summary>Thời gian chờ trước lần thử thứ <paramref name="soLanDaThu"/> + 1.</summary>
    public static TimeSpan GianCach(int soLanDaThu) =>
        TimeSpan.FromSeconds(Math.Min(3600, 30 * Math.Pow(2, Math.Max(0, soLanDaThu - 1))));

    // ===== Cấu hình =====

    private sealed record CauHinhDrive(string? ThuMucGoc, string? KhoaJson, string? Email, bool LoiGiaiMa);

    private async Task<CauHinhDrive> DocCauHinh(CancellationToken ct)
    {
        var ma = new[] { CauHinhMa.DriveThuMucGoc, CauHinhMa.DriveKhoaSecret, CauHinhMa.DriveEmail };
        var ds = await db.CauHinhs.AsNoTracking().Where(x => ma.Contains(x.Ma)).ToDictionaryAsync(x => x.Ma, x => x.GiaTri, ct);
        string? KhongRong(string m) => ds.TryGetValue(m, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;
        string? json = null;
        var loiGiaiMa = false;
        if (KhongRong(CauHinhMa.DriveKhoaSecret) is { } maHoa)
        {
            try
            {
                json = BaoVe.Unprotect(maHoa);
            }
            catch (CryptographicException)
            {
                loiGiaiMa = true;
            }
        }
        return new CauHinhDrive(KhongRong(CauHinhMa.DriveThuMucGoc), json, KhongRong(CauHinhMa.DriveEmail), loiGiaiMa);
    }

    private static string? ThieuGi(CauHinhDrive c) =>
        c.ThuMucGoc is null ? "Chưa nhập folder id thư mục gốc"
        : c.LoiGiaiMa ? "Không giải mã được khoá đã lưu (máy chủ mới hoặc mất thư mục khoá bảo vệ): hãy tải lại file khoá JSON"
        : c.KhoaJson is null ? "Chưa tải file khoá JSON của tài khoản dịch vụ"
        : null;

    public async Task<TrangThaiKhoNgoai> TrangThai(CancellationToken ct = default)
    {
        var c = await DocCauHinh(ct);
        var dem = await db.HangDoiKhoNgoais.AsNoTracking().Where(x => x.Kho == Ma)
            .GroupBy(x => x.TrangThai).Select(g => new { g.Key, N = g.Count() }).ToListAsync(ct);
        var thieu = ThieuGi(c);
        return new TrangThaiKhoNgoai(
            thieu is null, thieu ?? $"Tài khoản dịch vụ {c.Email}",
            c.ThuMucGoc, c.Email,
            dem.Where(x => x.Key == TrangThaiHangDoi.Cho).Sum(x => x.N),
            dem.Where(x => x.Key == TrangThaiHangDoi.Loi).Sum(x => x.N));
    }

    [GeneratedRegex(@"^[A-Za-z0-9_-]{5,200}$")]
    private static partial Regex MauFolderId();

    [GeneratedRegex(@"/folders/([A-Za-z0-9_-]+)|[?&]id=([A-Za-z0-9_-]+)")]
    private static partial Regex MauLinkThuMuc();

    /// <summary>Folder id từ chuỗi Admin dán vào: id, hoặc link https://drive.google.com/drive/folders/&lt;id&gt;?... . Sai thì 400.</summary>
    public static string DocFolderId(string s)
    {
        s = s.Trim();
        if (MauLinkThuMuc().Match(s) is { Success: true } m) s = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
        if (!MauFolderId().IsMatch(s))
            throw ApiException.BadRequest("Folder id không hợp lệ: mở thư mục trên Google Drive và chép phần sau /folders/ trên thanh địa chỉ (hoặc dán cả link).");
        return s;
    }

    /// <summary>
    /// Lưu folder id gốc và / hoặc khoá tài khoản dịch vụ (mã hoá trước khi ghi CSDL). Đổi thư mục gốc thì quên các id thư mục /
    /// file Drive đã nhớ (lần gửi sau dựng lại cây trong thư mục mới). Không trả lại khoá.
    /// </summary>
    public async Task LuuCauHinh(LuuCauHinhDriveInput input, CancellationToken ct = default)
    {
        if (input.ThuMucGoc is not null)
        {
            var goc = input.ThuMucGoc.Trim() == "" ? "" : DocFolderId(input.ThuMucGoc);
            var cu = await DatGiaTri(CauHinhMa.DriveThuMucGoc, goc, ct);
            if (cu != goc)
            {
                // Id cũ thuộc thư mục gốc cũ: bỏ để không ghi nhầm chỗ.
                foreach (var x in await db.ThuMucLopKhos.Where(x => x.Kho == Ma).ToListAsync(ct)) db.ThuMucLopKhos.Remove(x);
                foreach (var x in await db.TepDanhGiaKhos.Where(x => x.Kho == Ma).ToListAsync(ct)) db.TepDanhGiaKhos.Remove(x);
                log.LogInformation("Đổi thư mục gốc Google Drive: quên các thư mục / file Drive đã nhớ");
            }
        }
        if (input.XoaKhoa)
        {
            await DatGiaTri(CauHinhMa.DriveKhoaSecret, "", ct);
            await DatGiaTri(CauHinhMa.DriveEmail, "", ct);
        }
        else if (!string.IsNullOrWhiteSpace(input.KhoaJson))
        {
            var json = input.KhoaJson.Trim();
            var email = KhoaDichVu.DocEmail(json);
            await DatGiaTri(CauHinhMa.DriveKhoaSecret, BaoVe.Protect(json), ct);
            await DatGiaTri(CauHinhMa.DriveEmail, email, ct);
        }
        await db.SaveChangesAsync(ct);
        tinHieu.Bao();
    }

    /// <summary>Đặt giá trị cấu hình (chưa lưu); trả về giá trị cũ.</summary>
    private async Task<string?> DatGiaTri(string ma, string giaTri, CancellationToken ct)
    {
        var ch = await db.CauHinhs.FirstOrDefaultAsync(x => x.Ma == ma, ct);
        if (ch is null)
        {
            db.CauHinhs.Add(new CauHinh { Ma = ma, GiaTri = giaTri });
            return null;
        }
        var cu = ch.GiaTri;
        ch.GiaTri = giaTri;
        return cu;
    }

    /// <summary>
    /// Kiểm tra kết nối: mở thư mục gốc, tạo một file thử trong đó rồi chuyển nó vào thùng rác. Lỗi thì 400 với lý do tiếng Việt
    /// (chưa chia sẻ thư mục, khoá sai, chưa bật Drive API…). Trả về câu báo thành công.
    /// </summary>
    public async Task<string> KiemTraKetNoi(CancellationToken ct = default)
    {
        var c = await DocCauHinh(ct);
        if (ThieuGi(c) is { } thieu) throw ApiException.BadRequest(thieu);
        try
        {
            var api = driveApi.Tao(c.KhoaJson!);
            var goc = await api.Lay(c.ThuMucGoc!, ct)
                ?? throw ApiException.BadRequest($"Không thấy thư mục gốc: folder id sai, hoặc thư mục chưa được chia sẻ cho {api.Email} (quyền Người chỉnh sửa).");
            if (!goc.LaThuMuc) throw ApiException.BadRequest("Folder id này là một file, không phải thư mục.");
            if (goc.DaXoa) throw ApiException.BadRequest("Thư mục gốc đang nằm trong thùng rác của Google Drive.");
            using var noi = new MemoryStream(Encoding.UTF8.GetBytes($"Kiểm tra kết nối QLĐT lúc {Vn.Now:dd/MM/yyyy HH:mm:ss}. File này tự xoá."));
            var id = await api.TaoFile(goc.Id, "QLĐT kiểm tra kết nối.txt", "text/plain", noi, ct);
            // Đã tạo được file = đủ quyền cho hàng đợi (tạo thư mục / file, cập nhật). Dọn file thử bằng thùng rác
            // (Content manager trên Shared Drive không được xoá vĩnh viễn); dọn không được thì chỉ nhắc, không đánh trượt.
            try
            {
                await api.VaoThungRac(id, ct);
            }
            catch (LoiDrive e)
            {
                log.LogWarning("Kiểm tra kết nối Google Drive: không dọn được file thử: {Loi}", e.InnerException?.Message ?? e.Message);
                return $"Kết nối tốt: {api.Email} tạo được file thử trong thư mục “{goc.Ten}”, nhưng không chuyển được file thử vào thùng rác — hãy xoá tay file “QLĐT kiểm tra kết nối.txt”.";
            }
            return $"Kết nối tốt: {api.Email} tạo được file thử trong thư mục “{goc.Ten}” (đã chuyển file thử vào thùng rác).";
        }
        catch (LoiDrive e)
        {
            log.LogWarning("Kiểm tra kết nối Google Drive lỗi: {Loi}", e.InnerException?.Message ?? e.Message);
            throw ApiException.BadRequest(e.Message);
        }
    }

    // ===== Hàng đợi =====

    /// <summary>Chép nội dung vào file tạm + thêm dòng hàng đợi rồi trả về ngay. File đánh giá: bỏ các bản cũ hơn còn trong hàng đợi.</summary>
    public async Task XepHang(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default)
    {
        Directory.CreateDirectory(ThuMucHangDoi);
        var dong = new HangDoiKhoNgoai
        {
            Id = Guid.NewGuid(), Kho = Ma, Loai = LoaiViecKhoNgoai.LuuFile, LopHocId = yc.LopHocId,
            YeuCau = JsonSerializer.Serialize(yc, CodeDream.Shared.Json.Options),
            LoaiDanhGia = yc.LoaiDanhGia, NguonId = yc.NguonId, TenFile = yc.TenFile,
            TrangThai = TrangThaiHangDoi.Cho, LanThuTiep = Vn.Now,
        };
        dong.TepTam = dong.Id.ToString("N") + ".tam";
        var duong = DuongDanTam(dong.TepTam);
        try
        {
            await using (var ra = File.Create(duong))
            {
                await noiDung.CopyToAsync(ra, ct);
                dong.KichThuoc = ra.Length;
            }
            if (dong.KichThuoc > cfg.LuuTruToiDaByte) throw ApiException.BadRequest($"File \"{yc.TenFile}\" vượt quá {cfg.LuuTruToiDaByte / 1024 / 1024} MB");

            var cu = new List<HangDoiKhoNgoai>();
            if (yc.LoaiDanhGia is { } loai && yc.NguonId is { } nguon)
                cu = await db.HangDoiKhoNgoais.Where(x => x.Kho == Ma && x.Loai == LoaiViecKhoNgoai.LuuFile && x.LoaiDanhGia == loai && x.NguonId == nguon).ToListAsync(ct);
            foreach (var x in cu) db.HangDoiKhoNgoais.Remove(x);
            db.HangDoiKhoNgoais.Add(dong);
            await db.SaveChangesAsync(ct);
            foreach (var x in cu) XoaTam(x.TepTam);
        }
        catch
        {
            XoaTam(dong.TepTam);
            throw;
        }
        tinHieu.Bao();
    }

    /// <summary>Lớp đổi tên: xếp việc đổi tên thư mục lớp trên Drive (đã có việc chờ cho lớp này thì thôi).</summary>
    public async Task DoiTenLop(Guid lopId, CancellationToken ct = default)
    {
        if (!await db.HangDoiKhoNgoais.AnyAsync(x => x.Kho == Ma && x.Loai == LoaiViecKhoNgoai.DoiTenLop && x.LopHocId == lopId && x.TrangThai == TrangThaiHangDoi.Cho, ct))
        {
            db.HangDoiKhoNgoais.Add(new HangDoiKhoNgoai
            {
                Kho = Ma, Loai = LoaiViecKhoNgoai.DoiTenLop, LopHocId = lopId, TrangThai = TrangThaiHangDoi.Cho, LanThuTiep = Vn.Now,
            });
            await db.SaveChangesAsync(ct);
        }
        tinHieu.Bao();
    }

    /// <summary>Các việc chưa gửi xong (đang chờ / đã dừng vì lỗi), lỗi trước.</summary>
    public async Task<List<MucHangDoiDrive>> DanhSach(CancellationToken ct = default)
    {
        var ds = await db.HangDoiKhoNgoais.AsNoTracking().Where(x => x.Kho == Ma)
            .OrderBy(x => x.TrangThai == TrangThaiHangDoi.Loi ? 0 : 1).ThenBy(x => x.CreatedAt).Take(300).ToListAsync(ct);
        var lopIds = ds.Select(x => x.LopHocId).Distinct().ToList();
        var tenLop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id, l => l.Ten, ct);
        return ds.Select(x => new MucHangDoiDrive
        {
            Id = x.Id, Loai = x.Loai, TenFile = x.TenFile, LopHocId = x.LopHocId, TenLop = tenLop.GetValueOrDefault(x.LopHocId),
            ThuMuc = DocYeuCau(x) is { } yc ? ThuMucLop.Ten(yc.ThuMuc) : null,
            KichThuoc = x.KichThuoc, TrangThai = x.TrangThai, SoLanThu = x.SoLanThu, LanThuTiep = x.LanThuTiep,
            LoiCuoi = x.LoiCuoi, CreatedAt = x.CreatedAt,
        }).ToList();
    }

    /// <summary>Gửi lại một việc (hoặc mọi việc đã dừng vì lỗi khi <paramref name="id"/> null): đặt lại số lần thử, gửi ngay.</summary>
    public async Task<int> GuiLai(Guid? id, CancellationToken ct = default)
    {
        var q = db.HangDoiKhoNgoais.Where(x => x.Kho == Ma);
        q = id is { } i ? q.Where(x => x.Id == i) : q.Where(x => x.TrangThai == TrangThaiHangDoi.Loi);
        var ds = await q.ToListAsync(ct);
        if (id is not null && ds.Count == 0) throw ApiException.NotFound("Việc này đã gửi xong hoặc không còn trong hàng đợi");
        foreach (var x in ds)
        {
            x.TrangThai = TrangThaiHangDoi.Cho;
            x.SoLanThu = 0;
            x.LanThuTiep = Vn.Now;
        }
        await db.SaveChangesAsync(ct);
        tinHieu.Bao();
        return ds.Count;
    }

    /// <summary>Bỏ một việc khỏi hàng đợi (xoá luôn file tạm).</summary>
    public async Task Bo(Guid id, CancellationToken ct = default)
    {
        var x = await db.HangDoiKhoNgoais.FirstOrDefaultAsync(x => x.Id == id && x.Kho == Ma, ct)
            ?? throw ApiException.NotFound("Việc này đã gửi xong hoặc không còn trong hàng đợi");
        db.HangDoiKhoNgoais.Remove(x);
        await db.SaveChangesAsync(ct);
        XoaTam(x.TepTam);
    }

    /// <summary>File chưa gửi được lên Drive: lưu vào thư mục lớp trong Lưu trữ máy chủ rồi bỏ khỏi hàng đợi (không mất file).</summary>
    public async Task<string> LuuVaoMayChu(Guid id, CancellationToken ct = default)
    {
        var x = await db.HangDoiKhoNgoais.FirstOrDefaultAsync(x => x.Id == id && x.Kho == Ma, ct)
            ?? throw ApiException.NotFound("Việc này đã gửi xong hoặc không còn trong hàng đợi");
        var yc = DocYeuCau(x) ?? throw ApiException.BadRequest("Việc này không có file để lưu");
        var duong = DuongDanTam(x.TepTam!);
        if (!File.Exists(duong)) throw ApiException.BadRequest("File tạm không còn trên máy chủ");
        await using (var noi = File.OpenRead(duong))
            await thuMucLop.LuuFile(new KhoMayChu(luuTru), yc, noi, ct);
        db.HangDoiKhoNgoais.Remove(x);
        await db.SaveChangesAsync(ct);
        XoaTam(x.TepTam);
        return $"Đã lưu “{x.TenFile}” vào Lưu trữ trên máy chủ ({ThuMucLop.Ten(yc.ThuMuc)}).";
    }

    /// <summary>
    /// Một lượt gửi: lấy các việc tới hạn (cũ trước) và gửi lên Drive. Lỗi tạm thời / lỗi cấu hình: thử lại sau, giãn cách
    /// gấp đôi; lỗi cấu hình dừng lượt (mọi file đều sẽ lỗi như nhau). Lỗi vĩnh viễn hoặc quá <see cref="SoLanThuToiDa"/> lần:
    /// dừng việc đó (trạng thái loi). Chưa cấu hình xong thì không gửi gì (việc nằm chờ). Trả về số việc đã gửi xong.
    /// </summary>
    public async Task<int> XuLyMotLuot(CancellationToken ct = default)
    {
        var c = await DocCauHinh(ct);
        if (ThieuGi(c) is not null) return 0;
        var bayGio = Vn.Now;
        var ds = await db.HangDoiKhoNgoais.Where(x => x.Kho == Ma && x.TrangThai == TrangThaiHangDoi.Cho && x.LanThuTiep <= bayGio)
            .OrderBy(x => x.CreatedAt).Take(MoiLuot).Select(x => x.Id).ToListAsync(ct);
        if (ds.Count == 0) return 0;

        IKhoLuuFile kho;
        try
        {
            kho = new KhoDrive(driveApi.Tao(c.KhoaJson!), c.ThuMucGoc!);
        }
        catch (Exception e) when (e is LoiDrive or ApiException)
        {
            var loi = e as LoiDrive ?? new LoiDrive(e.Message, LoaiLoiDrive.CauHinh, e);
            foreach (var id in ds) await GhiLoi(id, loi, ct);
            return 0;
        }

        var xong = 0;
        foreach (var id in ds)
        {
            try
            {
                if (await GuiMot(kho, id, ct)) xong++;
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                var loi = PhanLoai(e);
                if (loi.Loai == LoaiLoiDrive.VinhVien || e is not LoiDrive)
                    log.LogWarning(e, "Gửi Google Drive lỗi (việc {Id}): {Loi}", id, loi.Message);
                else log.LogWarning("Gửi Google Drive lỗi (việc {Id}): {Loi}", id, loi.InnerException?.Message ?? loi.Message);
                db.ChangeTracker.Clear();
                await GhiLoi(id, loi, ct);
                if (loi.Loai == LoaiLoiDrive.CauHinh) break;
            }
        }
        if (xong > 0) log.LogInformation("Google Drive: đã gửi {SoViec} việc", xong);
        return xong;
    }

    /// <summary>Gửi một việc; xong thì xoá dòng + file tạm. Trả về false nếu việc không còn (đã bị bỏ / thay).</summary>
    private async Task<bool> GuiMot(IKhoLuuFile kho, Guid id, CancellationToken ct)
    {
        var x = await db.HangDoiKhoNgoais.FirstOrDefaultAsync(v => v.Id == id && v.TrangThai == TrangThaiHangDoi.Cho, ct);
        if (x is null) return false;
        if (x.Loai == LoaiViecKhoNgoai.DoiTenLop)
            await thuMucLop.DoiTenLop(kho, x.LopHocId, ct);
        else
        {
            var yc = DocYeuCau(x) ?? throw new LoiDrive("Dữ liệu việc trong hàng đợi hỏng", LoaiLoiDrive.VinhVien);
            var duong = DuongDanTam(x.TepTam ?? "");
            if (!File.Exists(duong)) throw new LoiDrive("File tạm không còn trên máy chủ", LoaiLoiDrive.VinhVien);
            await using var noi = File.OpenRead(duong);
            await thuMucLop.LuuFile(kho, yc, noi, ct);
        }
        db.HangDoiKhoNgoais.Remove(x);
        await db.SaveChangesAsync(ct);
        XoaTam(x.TepTam);
        return true;
    }

    private async Task GhiLoi(Guid id, LoiDrive loi, CancellationToken ct)
    {
        var x = await db.HangDoiKhoNgoais.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (x is null) return;
        x.SoLanThu++;
        x.LoiCuoi = loi.Message;
        if (loi.Loai == LoaiLoiDrive.VinhVien || x.SoLanThu >= SoLanThuToiDa) x.TrangThai = TrangThaiHangDoi.Loi;
        else x.LanThuTiep = Vn.Now + GianCach(x.SoLanThu);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Lỗi bất kỳ khi gửi → loại lỗi hàng đợi.</summary>
    public static LoiDrive PhanLoai(Exception e) => e switch
    {
        LoiDrive l => l,
        ApiException a => new LoiDrive(a.Message, LoaiLoiDrive.VinhVien, a),
        DbUpdateException => new LoiDrive("Lỗi ghi CSDL khi gửi Google Drive, sẽ thử lại.", LoaiLoiDrive.TamThoi, e),
        _ => DriveApiGoogle.DoiLoi(e) ?? new LoiDrive($"Lỗi khi gửi Google Drive ({e.GetType().Name}), sẽ thử lại.", LoaiLoiDrive.TamThoi, e),
    };

    private static YeuCauLuuFileLop? DocYeuCau(HangDoiKhoNgoai x)
    {
        if (string.IsNullOrEmpty(x.YeuCau)) return null;
        try { return JsonSerializer.Deserialize<YeuCauLuuFileLop>(x.YeuCau, CodeDream.Shared.Json.Options); }
        catch (JsonException) { return null; }
    }

    /// <summary>Đường dẫn file tạm; chặn tên lạ đi ra ngoài thư mục hàng đợi.</summary>
    private string DuongDanTam(string ten)
    {
        if (ten.Length != 36 || !ten.EndsWith(".tam", StringComparison.Ordinal) || !ten[..32].All(Uri.IsHexDigit))
            throw new LoiDrive("Tên file tạm không hợp lệ", LoaiLoiDrive.VinhVien);
        return Path.Combine(ThuMucHangDoi, ten);
    }

    private void XoaTam(string? ten)
    {
        if (string.IsNullOrEmpty(ten)) return;
        try { File.Delete(DuongDanTam(ten)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or LoiDrive)
        {
            log.LogWarning("Không xoá được file tạm hàng đợi Drive {Ten}: {Loi}", ten, e.Message);
        }
    }
}
