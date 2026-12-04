using System.Collections.Concurrent;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Dựng và ghi nhớ cây thư mục lớp trong một kho lưu file (<see cref="IKhoLuuFile"/>):
/// "Lớp học" → "&lt;tên lớp&gt;" → "Đánh giá cuối giờ", "Đánh giá định kì", "Đánh giá học thử", "Video + ảnh".
/// Id thư mục nhớ trong bảng thu_muc_lop_kho theo (kho, lớp, loại): đổi tên lớp thì đổi tên thư mục; thư mục bị xoá
/// bằng tay (hoặc vào thùng rác) thì tạo lại. Cùng một lớp trong cùng kho chỉ một yêu cầu dựng / ghi tại một thời điểm,
/// nên hai yêu cầu đồng thời không tạo hai thư mục trùng (mỗi thương hiệu một tiến trình máy chủ, một CSDL).
/// Dùng chung cho kho máy chủ và kho ngoài (hàng đợi Google Drive gọi <see cref="LuuFile"/> với kho Drive).
/// </summary>
public class ThuMucLopService(AppDb db, ILogger<ThuMucLopService> log)
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Khoa = new();

    private static SemaphoreSlim KhoaCua(string ma) => Khoa.GetOrAdd(ma, _ => new SemaphoreSlim(1, 1));

    /// <summary>Đảm bảo có đủ cây thư mục của lớp; trả về loại (ThuMucLop.Lop và 4 thư mục con) → id trong kho.</summary>
    public async Task<Dictionary<string, string>> DamBaoCay(IKhoLuuFile kho, Guid lopId, CancellationToken ct = default)
    {
        var k = KhoaCua($"{kho.Ma}:{lopId}");
        await k.WaitAsync(ct);
        try
        {
            return await DamBaoCayKhongKhoa(kho, lopId, ct);
        }
        finally
        {
            k.Release();
        }
    }

    /// <summary>
    /// Ghi một file vào thư mục con của lớp. File đánh giá (có LoaiDanhGia + NguonId) thì thay file đã ghi lần trước
    /// cho cùng đánh giá (nhớ trong tep_danh_gia_kho), không đẻ bản trùng. Trả về (id file, id thư mục chứa).
    /// </summary>
    public async Task<(string TepId, string ThuMucId)> LuuFile(IKhoLuuFile kho, YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default)
    {
        if (!ThuMucLop.LaThuMucCon(yc.ThuMuc)) throw ApiException.BadRequest("Thư mục lớp không hợp lệ");
        var k = KhoaCua($"{kho.Ma}:{yc.LopHocId}");
        await k.WaitAsync(ct);
        try
        {
            var cay = await DamBaoCayKhongKhoa(kho, yc.LopHocId, ct);
            var thuMucId = cay[yc.ThuMuc];
            TepDanhGiaKho? daGhi = null;
            if (yc.LoaiDanhGia is { } loai && yc.NguonId is { } nguon)
                daGhi = await db.TepDanhGiaKhos.FirstOrDefaultAsync(x => x.Kho == kho.Ma && x.LoaiDanhGia == loai && x.NguonId == nguon, ct);

            var tepId = await kho.GhiFile(thuMucId, yc.TenFile, yc.LoaiNoiDung, noiDung, daGhi?.MaTep, yc.NguoiId, ct);

            if (yc.LoaiDanhGia is { } l && yc.NguonId is { } n)
            {
                if (daGhi is null)
                    db.TepDanhGiaKhos.Add(new TepDanhGiaKho { Kho = kho.Ma, LoaiDanhGia = l, NguonId = n, LopHocId = yc.LopHocId, MaTep = tepId });
                else
                {
                    daGhi.MaTep = tepId;
                    daGhi.LopHocId = yc.LopHocId;
                }
                await db.SaveChangesAsync(ct);
            }
            return (tepId, thuMucId);
        }
        finally
        {
            k.Release();
        }
    }

    /// <summary>Lớp đổi tên: đổi tên thư mục lớp nếu đã tạo và tên còn theo tên cũ. Chưa có thư mục thì thôi (tạo khi cần).</summary>
    public async Task DoiTenLop(IKhoLuuFile kho, Guid lopId, CancellationToken ct = default)
    {
        var k = KhoaCua($"{kho.Ma}:{lopId}");
        await k.WaitAsync(ct);
        try
        {
            var dong = await Dong(kho.Ma, lopId, ThuMucLop.Lop, ct);
            var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == lopId, ct);
            if (dong is null || lop is null || dong.TenNguon == lop.Ten) return;
            if (await kho.LayThuMuc(dong.MaThuMuc, ct) is null) return;   // đã bị xoá: lần lưu sau tạo lại với tên mới
            await kho.DoiTen(dong.MaThuMuc, TenThuMucLop(lop), ct);
            dong.TenNguon = lop.Ten;
            await db.SaveChangesAsync(ct);
        }
        finally
        {
            k.Release();
        }
    }

    /// <summary>Thư mục (id trong kho) là thư mục của lớp nào, loại gì (ThuMucLop.Lop hoặc thư mục con); null nếu không phải.</summary>
    public async Task<(Guid LopHocId, string Loai)?> TimTheoThuMuc(string kho, string maThuMuc, CancellationToken ct = default)
    {
        var d = await db.ThuMucLopKhos.AsNoTracking()
            .Where(x => x.Kho == kho && x.MaThuMuc == maThuMuc && x.LopHocId != Guid.Empty)
            .OrderByDescending(x => x.UpdatedAt).FirstOrDefaultAsync(ct);
        return d is null ? null : (d.LopHocId, d.Loai);
    }

    /// <summary>Tên thư mục của lớp: tên lớp (lớp chưa có tên thì dùng mã lớp).</summary>
    public static string TenThuMucLop(LopHoc lop) =>
        LuuTruService.ChuanHoaTen(string.IsNullOrWhiteSpace(lop.Ten) ? lop.MaLop ?? lop.Id.ToString("N")[..8] : lop.Ten);

    // ===== Bên trong (đã giữ khoá của lớp) =====

    private async Task<Dictionary<string, string>> DamBaoCayKhongKhoa(IKhoLuuFile kho, Guid lopId, CancellationToken ct)
    {
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == lopId, ct)
            ?? throw ApiException.NotFound("Không tìm thấy lớp");

        string gocId;
        var kGoc = KhoaCua($"{kho.Ma}:goc");
        await kGoc.WaitAsync(ct);
        try
        {
            gocId = await DamBaoThuMuc(kho, Guid.Empty, ThuMucLop.Goc, null, ThuMucLop.TenGoc, null, ct);
        }
        finally
        {
            kGoc.Release();
        }

        var kq = new Dictionary<string, string>
        {
            [ThuMucLop.Lop] = await DamBaoThuMuc(kho, lopId, ThuMucLop.Lop, gocId, TenThuMucLop(lop), lop.Ten, ct),
        };
        foreach (var con in ThuMucLop.Con)
            kq[con] = await DamBaoThuMuc(kho, lopId, con, kq[ThuMucLop.Lop], ThuMucLop.Ten(con), null, ct);
        return kq;
    }

    /// <summary>
    /// Một thư mục của cây: đã nhớ id và còn dùng → dùng lại (thư mục lớp thì đổi tên theo tên lớp mới). Không thì nhận
    /// thư mục cùng tên có sẵn trong thư mục cha (vd admin tự tạo "Lớp học"; thư mục lớp chỉ nhận khi chưa thuộc lớp khác),
    /// hoặc tạo mới, rồi nhớ lại id.
    /// </summary>
    private async Task<string> DamBaoThuMuc(IKhoLuuFile kho, Guid lopId, string loai, string? chaId, string ten, string? tenNguon, CancellationToken ct)
    {
        var dong = await Dong(kho.Ma, lopId, loai, ct);
        if (dong is not null && await kho.LayThuMuc(dong.MaThuMuc, ct) is { } tm)
        {
            if (loai == ThuMucLop.Lop && tenNguon is not null && dong.TenNguon != tenNguon)
            {
                if (tm.Ten != ten) await kho.DoiTen(tm.Id, ten, ct);
                dong.TenNguon = tenNguon;
                await db.SaveChangesAsync(ct);
            }
            return tm.Id;
        }

        string? id = null;
        foreach (var coSan in await kho.TimThuMuc(chaId, ten, ct))
        {
            if (loai == ThuMucLop.Lop && await db.ThuMucLopKhos.AnyAsync(x => x.Kho == kho.Ma && x.MaThuMuc == coSan.Id && x.LopHocId != lopId, ct))
                continue;
            id = coSan.Id;
            break;
        }
        id ??= await kho.TaoThuMuc(chaId, ten, ct);
        if (dong is null)
        {
            log.LogInformation("Tạo thư mục lớp {Loai} cho lớp {Lop} trong kho {Kho}", loai, lopId, kho.Ma);
            db.ThuMucLopKhos.Add(new ThuMucLopKho { Kho = kho.Ma, LopHocId = lopId, Loai = loai, MaThuMuc = id, TenNguon = tenNguon });
        }
        else
        {
            log.LogInformation("Thư mục lớp {Loai} của lớp {Lop} trong kho {Kho} không còn, tạo lại", loai, lopId, kho.Ma);
            dong.MaThuMuc = id;
            dong.TenNguon = tenNguon;
        }
        await db.SaveChangesAsync(ct);
        return id;
    }

    private Task<ThuMucLopKho?> Dong(string kho, Guid lopId, string loai, CancellationToken ct) =>
        db.ThuMucLopKhos.FirstOrDefaultAsync(x => x.Kho == kho && x.LopHocId == lopId && x.Loai == loai, ct);
}
