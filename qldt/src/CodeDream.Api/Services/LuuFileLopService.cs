using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// "Nơi lưu file đánh giá / file lớp": lưu một file vào thư mục lớp theo chế độ Admin chọn (<see cref="CheDoLuuTru"/>).
/// Máy chủ ghi ngay vào Lưu trữ (cây "Lớp học / &lt;tên lớp&gt; / ..."); kho ngoài (<see cref="IKhoNgoai"/>, Google Drive)
/// nhận qua hàng đợi nền. Chọn Google Drive mà kho ngoài chưa sẵn sàng thì vẫn lưu trên máy chủ để không mất file.
/// Dùng cho: tự lưu ảnh đánh giá cuối buổi, phiếu cuối khoá / học thử, ảnh / video lớp, và các tính năng sau (ghi hình lớp online…).
/// </summary>
public class LuuFileLopService(
    AppDb db, LuuTruService luuTru, ThuMucLopService thuMucLop, IEnumerable<IKhoNgoai> khoNgoai, ILogger<LuuFileLopService> log)
{
    /// <summary>Đuôi file được tải vào thư mục lớp qua API: ảnh, video, PDF.</summary>
    public static readonly IReadOnlySet<string> DuoiChoPhep = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".webp", ".heic", ".heif", ".bmp",
        ".mp4", ".mov", ".m4v", ".webm", ".avi", ".mkv", ".3gp",
        ".pdf",
    };

    public IKhoLuuFile KhoMayChu { get; } = new KhoMayChu(luuTru);

    public long ToiDaMoiFile => luuTru.ToiDaMoiFile;

    private IKhoNgoai? Drive => khoNgoai.FirstOrDefault(k => k.Ma == KhoLuu.Drive);

    public async Task<string> CheDo()
    {
        var v = await db.CauHinhs.AsNoTracking().Where(x => x.Ma == CauHinhMa.LuuTruCheDo).Select(x => x.GiaTri).FirstOrDefaultAsync();
        return CheDoLuuTru.HopLe(v) ? v! : CheDoLuuTru.MayChu;
    }

    public async Task<CauHinhLuuTruDto> LayCauHinh(CancellationToken ct = default)
    {
        var kq = new CauHinhLuuTruDto { CheDo = await CheDo(), CoDrive = Drive is not null };
        if (Drive is { } d)
        {
            var tt = await d.TrangThai(ct);
            kq.DriveSanSang = tt.SanSang;
            kq.DriveMoTa = tt.MoTa;
            kq.DriveThuMucGoc = tt.ThuMucGoc;
            kq.DriveEmail = tt.Email;
            kq.DriveSoCho = tt.SoCho;
            kq.DriveSoLoi = tt.SoLoi;
        }
        else kq.DriveMoTa = "Máy chủ chưa cài tính năng Google Drive";
        return kq;
    }

    public async Task<CauHinhLuuTruDto> LuuCauHinh(LuuCauHinhLuuTruInput input, CancellationToken ct = default)
    {
        if (!CheDoLuuTru.HopLe(input.CheDo)) throw ApiException.BadRequest("Chế độ lưu không hợp lệ");
        var ch = await db.CauHinhs.FirstOrDefaultAsync(x => x.Ma == CauHinhMa.LuuTruCheDo, ct);
        if (ch is null) db.CauHinhs.Add(new CauHinh { Ma = CauHinhMa.LuuTruCheDo, GiaTri = input.CheDo });
        else ch.GiaTri = input.CheDo;
        await db.SaveChangesAsync(ct);
        return await LayCauHinh(ct);
    }

    /// <summary>Kiểm tra tên / đuôi / kích thước file tải vào thư mục lớp; trả về tên đã làm sạch.</summary>
    public string KiemTraFileTaiLen(string tenFile, long kichThuoc)
    {
        var ten = LuuTruService.TenHopLe(Path.GetFileName(tenFile.Replace('\\', '/')));
        if (!DuoiChoPhep.Contains(Path.GetExtension(ten)))
            throw ApiException.BadRequest($"File \"{ten}\" không được tải lên thư mục lớp: chỉ nhận ảnh, video hoặc PDF");
        if (kichThuoc <= 0) throw ApiException.BadRequest($"File \"{ten}\" rỗng");
        if (kichThuoc > ToiDaMoiFile) throw ApiException.BadRequest($"File \"{ten}\" vượt quá {ToiDaMoiFile / 1024 / 1024} MB");
        return ten;
    }

    /// <summary>
    /// Lưu file vào thư mục lớp theo chế độ hiện tại. Máy chủ: ghi ngay (file đánh giá thì thay bản cũ).
    /// Google Drive: xếp hàng gửi nền. Lỗi ghi máy chủ ném ra; lỗi xếp hàng Drive chỉ thành cảnh báo.
    /// </summary>
    public async Task<KetQuaLuuFileLop> Luu(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default)
    {
        if (yc.LoaiDanhGia is null || yc.NguonId is null) return await LuuKhongKhoa(yc, noiDung, ct);
        // Hai lần lưu cùng một đánh giá chạy chồng nhau: ghi máy chủ + xếp hàng Drive phải đi liền nhau theo một thứ tự,
        // nếu không bản cũ có thể thay bản mới trong hàng đợi (máy chủ giữ bản mới, Drive giữ bản cũ).
        var k = KhoaFile.GetOrAdd($"{yc.LoaiDanhGia}:{yc.NguonId}", _ => new SemaphoreSlim(1, 1));
        await k.WaitAsync(ct);
        try
        {
            return await LuuKhongKhoa(yc, noiDung, ct);
        }
        finally
        {
            k.Release();
        }
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, SemaphoreSlim> KhoaFile = new();

    private async Task<KetQuaLuuFileLop> LuuKhongKhoa(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct)
    {
        var cheDo = await CheDo();
        var drive = cheDo == CheDoLuuTru.MayChu ? null : Drive;
        var driveSan = drive is not null && (await drive.TrangThai(ct)).SanSang;
        var ghiMayChu = cheDo != CheDoLuuTru.Drive || !driveSan;
        var kq = new KetQuaLuuFileLop { TenFile = yc.TenFile };
        if (cheDo != CheDoLuuTru.MayChu && !driveSan)
            kq.CanhBao = "Google Drive chưa cấu hình xong nên file được lưu trên máy chủ.";

        if (ghiMayChu)
        {
            var (tepId, thuMucId) = await thuMucLop.LuuFile(KhoMayChu, yc, noiDung, ct);
            kq.TepId = Guid.Parse(tepId);
            kq.ThuMucId = Guid.Parse(thuMucId);
            var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstAsync(l => l.Id == yc.LopHocId, ct);
            kq.ThongBao = $"Đã lưu vào Lưu trữ: {ThuMucLop.TenGoc} / {ThuMucLopService.TenThuMucLop(lop)} / {ThuMucLop.Ten(yc.ThuMuc)}";
        }

        if (driveSan)
        {
            try
            {
                if (ghiMayChu)
                {
                    // Luồng gốc đã đọc hết khi ghi máy chủ: gửi Drive từ chính bản vừa lưu.
                    var (noi, _) = await luuTru.MoFile(kq.TepId!.Value, choThungRac: false);
                    await using (noi) await drive!.XepHang(yc, noi, ct);
                }
                else await drive!.XepHang(yc, noiDung, ct);
                kq.DaXepHangDrive = true;
                kq.ThongBao = kq.ThongBao == "" ? "Đã xếp hàng gửi lên Google Drive" : kq.ThongBao + "; đang gửi lên Google Drive";
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogError(e, "Không xếp hàng gửi Google Drive được file {Ten} của lớp {Lop}", yc.TenFile, yc.LopHocId);
                if (!ghiMayChu) throw ApiException.ServerError("Không gửi được file lên Google Drive, hãy thử lại");
                kq.CanhBao = "Chưa gửi được lên Google Drive (đã lưu trên máy chủ).";
            }
        }
        return kq;
    }

    /// <summary>Cây thư mục lớp trong Lưu trữ trên máy chủ (tạo nếu chưa có), để mở từ trang lớp.</summary>
    public async Task<ThuMucLopDto> ThuMucMayChu(Guid lopId, CancellationToken ct = default)
    {
        var cay = await thuMucLop.DamBaoCay(KhoMayChu, lopId, ct);
        return new ThuMucLopDto
        {
            ThuMucLopId = Guid.Parse(cay[ThuMucLop.Lop]),
            ThuMucCon = ThuMucLop.Con.ToDictionary(c => c, c => Guid.Parse(cay[c])),
        };
    }

    /// <summary>Lớp vừa đổi tên: đổi tên thư mục lớp ở máy chủ và kho ngoài. Lỗi chỉ ghi log (lần lưu sau sẽ đổi lại).</summary>
    public async Task DoiTenLop(Guid lopId, CancellationToken ct = default)
    {
        try
        {
            await thuMucLop.DoiTenLop(KhoMayChu, lopId, ct);
            if (Drive is { } d && await CheDo() != CheDoLuuTru.MayChu) await d.DoiTenLop(lopId, ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "Không đổi được tên thư mục của lớp {Lop}", lopId);
        }
    }

    /// <summary>
    /// Phạm vi xem Lưu trữ theo lớp. Tài khoản chỉ được xem các lớp mình dạy (giáo viên / trợ giảng không có vai trò văn
    /// phòng — như <see cref="PhamVi.KiemTraXemLop"/>) chỉ thấy thư mục "Lớp học / &lt;lớp&gt;" của lớp mình là GV chính
    /// hoặc trợ giảng (người chỉ dạy thay vài buổi không xem được file đánh giá cả lớp). Null = không giới hạn.
    /// </summary>
    public async Task<BoLocLuuTru?> BoLoc(NguoiDung user, CancellationToken ct = default)
    {
        var pv = PhamViLop.Tinh(user);
        if (pv.XemTatCa || pv.QuanLyId is not null) return null;
        var lopThuMuc = new Dictionary<Guid, Guid>();
        foreach (var d in await db.ThuMucLopKhos.AsNoTracking()
                     .Where(x => x.Kho == KhoLuu.MayChu && x.Loai == ThuMucLop.Lop && x.LopHocId != Guid.Empty)
                     .Select(x => new { x.MaThuMuc, x.LopHocId }).ToListAsync(ct))
            if (Guid.TryParse(d.MaThuMuc, out var g)) lopThuMuc[g] = d.LopHocId;
        var uid = user.Id;
        var lopCuaToi = (await db.LopHocs.AsNoTracking().IgnoreQueryFilters()
            .Where(l => l.GiaoVienId == uid || l.TroGiangId == uid).Select(l => l.Id).ToListAsync(ct)).ToHashSet();
        var cha = await db.TepLuuTrus.AsNoTracking().Where(x => x.LaThuMuc).ToDictionaryAsync(x => x.Id, x => x.ThuMucChaId, ct);
        return new BoLocLuuTru(lopThuMuc, lopCuaToi, cha);
    }

    /// <summary>Thư mục (trên máy chủ) là thư mục của lớp nào, loại gì; null nếu không phải.</summary>
    public Task<(Guid LopHocId, string Loai)?> LopCuaThuMuc(Guid thuMucId, CancellationToken ct = default) =>
        thuMucLop.TimTheoThuMuc(KhoLuu.MayChu, thuMucId.ToString(), ct);
}

/// <summary>
/// Bộ lọc Lưu trữ theo lớp (<see cref="LuuFileLopService.BoLoc"/>): một mục nằm trong cây thư mục của một lớp ngoài phạm vi
/// thì không xem / tải được. Mục ngoài cây "Lớp học" (tài liệu chung của trung tâm) giữ như cũ: mọi nhân sự xem được.
/// </summary>
public sealed class BoLocLuuTru(IReadOnlyDictionary<Guid, Guid> lopTheoThuMuc, IReadOnlySet<Guid> lopDuocXem, IReadOnlyDictionary<Guid, Guid?> chaCuaThuMuc)
{
    /// <summary>Thư mục <paramref name="thuMucId"/> (null = gốc) và mọi thứ bên trong có được xem không.</summary>
    public bool DuocXemThuMuc(Guid? thuMucId)
    {
        for (var (h, i) = (thuMucId, 0); h is { } id && i < 200; i++)
        {
            if (lopTheoThuMuc.TryGetValue(id, out var lop)) return lopDuocXem.Contains(lop);
            h = chaCuaThuMuc.TryGetValue(id, out var c) ? c : null;
        }
        return true;
    }

    /// <summary>Một mục: thư mục thì xét chính nó, file thì xét thư mục chứa.</summary>
    public bool DuocXem(Guid id, bool laThuMuc, Guid? thuMucChaId) => DuocXemThuMuc(laThuMuc ? id : thuMucChaId);
}
