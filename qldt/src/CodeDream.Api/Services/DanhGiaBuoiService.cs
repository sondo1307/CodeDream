using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>Đánh giá học sinh sau buổi học: mỗi học viên 6 mục, giáo viên điền cả lớp một lần.</summary>
public class DanhGiaBuoiService(AppDb db)
{
    private const int DoDaiToiDa = 4000;

    /// <summary>Gửi đánh giá trong vòng 12 tiếng sau buổi học (Nội quy mục 5).</summary>
    public const int SoGioHanGui = 12;

    private async Task<(BuoiHoc Buoi, LopHoc Lop)> LayBuoi(NguoiDung user, Guid buoiId, bool ghi)
    {
        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId)
            ?? throw ApiException.NotFound("Không tìm thấy buổi học");
        await db.KiemTraBuoi(user, buoi, ghi);
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstAsync(l => l.Id == buoi.LopHocId);
        return (buoi, lop);
    }

    /// <summary>Học viên của bảng: đang ghi danh ở lớp, cộng người đã được điểm danh/đánh giá ở buổi này.</summary>
    private async Task<List<HocVien>> HocVienCuaBuoi(BuoiHoc buoi)
    {
        var ids = await db.GhiDanhs.AsNoTracking()
            .Where(g => g.LopHocId == buoi.LopHocId && g.TrangThai == GhiDanhStatus.DangHoc).Select(g => g.HocVienId)
            .Union(db.DiemDanhs.Where(d => d.BuoiHocId == buoi.Id).Select(d => d.HocVienId))
            .Union(db.DanhGiaBuois.Where(d => d.BuoiHocId == buoi.Id).Select(d => d.HocVienId))
            .ToListAsync();
        var hvs = await db.HocViens.AsNoTracking().IgnoreQueryFilters().Where(h => ids.Contains(h.Id)).ToListAsync();
        return hvs.OrderBy(h => h.HoTen).ToList();
    }

    public async Task<DanhGiaBuoiKetQua> Lay(NguoiDung user, Guid buoiId)
    {
        var (buoi, lop) = await LayBuoi(user, buoiId, ghi: false);
        var hvs = await HocVienCuaBuoi(buoi);

        var diemDanh = await db.DiemDanhs.AsNoTracking().Where(d => d.BuoiHocId == buoiId)
            .ToDictionaryAsync(d => d.HocVienId, d => d.TrangThai);
        var danhGia = await db.DanhGiaBuois.AsNoTracking().Where(d => d.BuoiHocId == buoiId).ToListAsync();
        var theoHv = danhGia.ToDictionary(d => d.HocVienId);

        // BTVN đã giao ở buổi trước gần nhất của lớp, để nhận xét ở mục 1.
        var buoiTruoc = await db.BuoiHocs.AsNoTracking()
            .Where(b => b.LopHocId == buoi.LopHocId && b.NgayGio < buoi.NgayGio && b.TrangThai != BuoiStatus.Huy)
            .OrderByDescending(b => b.NgayGio).Select(b => (Guid?)b.Id).FirstOrDefaultAsync();
        var btvnTruoc = buoiTruoc is { } bt
            ? await db.DanhGiaBuois.AsNoTracking().Where(d => d.BuoiHocId == bt && d.Btvn != null && d.Btvn != "")
                .ToDictionaryAsync(d => d.HocVienId, d => d.Btvn)
            : [];

        return new DanhGiaBuoiKetQua
        {
            BuoiHocId = buoi.Id, LopHocId = lop.Id, TenLop = lop.Ten, MaLop = lop.MaLop,
            GiaoVien = await TenGiaoVien(buoi, lop), NgayGio = buoi.NgayGio,
            HanGui = HanGui(buoi), LanDauLuu = danhGia.Count == 0 ? null : danhGia.Min(d => d.CreatedAt),
            BtvnHocCode = buoi.BtvnHocCode ?? [],
            Items = hvs.Select(h =>
            {
                var d = theoHv.GetValueOrDefault(h.Id);
                return new DanhGiaBuoiHv
                {
                    HocVienId = h.Id, HoTen = h.HoTen, TrangThaiDiemDanh = diemDanh.GetValueOrDefault(h.Id),
                    BtvnDaGiao = btvnTruoc.GetValueOrDefault(h.Id), DaLuu = d is not null, GioVao = d?.GioVao,
                    BtvnBuoiTruoc = d?.BtvnBuoiTruoc, DanhGiaBuoiHoc = d?.DanhGiaBuoiHoc, NoiDungBuoiHoc = d?.NoiDungBuoiHoc,
                    Btvn = d?.Btvn, NoiDungBuoiToi = d?.NoiDungBuoiToi, GhiChuCskh = d?.GhiChuCskh,
                };
            }).ToList(),
        };
    }

    /// <summary>
    /// Bài trên web học code để chọn BTVN cho buổi này (người đánh giá được buổi: Admin, Quản lý của lớp, người dạy buổi),
    /// kèm các chương khoá học của lớp được học để giao diện đưa lên trước. Web học code lỗi thì trả <see cref="BaiHocCodeChonDto.Loi"/>.
    /// </summary>
    public async Task<BaiHocCodeChonDto> BaiHocCode(NguoiDung user, Guid buoiId, HocCodeClient hocCode, CancellationToken ct = default)
    {
        var (_, lop) = await LayBuoi(user, buoiId, ghi: true);
        var khoa = await db.KhoaHocs.AsNoTracking().IgnoreQueryFilters().Where(k => k.Id == lop.KhoaHocId)
            .Select(k => new { k.Ten, k.MucHocCode }).FirstOrDefaultAsync(ct);
        var (ds, loi) = await hocCode.LayDanhSachBai(ct);
        return new BaiHocCodeChonDto
        {
            Chuong = ds?.Chuong ?? [], Bai = ds?.Bai ?? [], Loi = loi, TenKhoa = khoa?.Ten,
            ChuongCuaKhoa = khoa is null ? [] : ChuongCuaKhoa(khoa.MucHocCode, ds?.Chuong ?? []),
        };
    }

    /// <summary>Quyền học code của khoá (id chương hoặc tên nhóm) → id chương; null = khoá không giới hạn chương.</summary>
    public static List<string>? ChuongCuaKhoa(List<string>? muc, IReadOnlyList<ChuongHocCode> chuong)
    {
        if (muc is null) return null;
        var tap = muc.ToHashSet(StringComparer.Ordinal);
        return chuong.Where(c => tap.Contains(c.Id) || tap.Contains(c.Nhom)).Select(c => c.Id).Distinct(StringComparer.Ordinal).ToList();
    }

    private static DateTimeOffset HanGui(BuoiHoc b) => b.NgayGio.AddMinutes(b.ThoiLuong ?? 90).AddHours(SoGioHanGui);

    /// <summary>Người dạy hiệu lực của buổi: danh sách người dạy của buổi, rồi GV dạy thay, rồi GV của lớp.</summary>
    private async Task<string?> TenGiaoVien(BuoiHoc buoi, LopHoc lop)
    {
        var ten = await db.BuoiHocGiaoViens.AsNoTracking().Where(j => j.BuoiHocId == buoi.Id)
            .Join(db.NguoiDungs.IgnoreQueryFilters(), j => j.NguoiDungId, u => u.Id, (j, u) => u.HoTen).ToListAsync();
        if (ten.Count > 0) return string.Join(", ", ten);
        var id = buoi.GiaoVienThayId ?? lop.GiaoVienId;
        return id is null ? null
            : await db.NguoiDungs.AsNoTracking().IgnoreQueryFilters().Where(u => u.Id == id).Select(u => u.HoTen).FirstOrDefaultAsync();
    }

    /// <summary>Giờ vào học dạng HH:mm (nhận cả "7:05"); trống = null; sai dạng → 400.</summary>
    private static string? GioHopLe(string? s)
    {
        var v = s?.Trim();
        if (string.IsNullOrEmpty(v)) return null;
        if (!TimeOnly.TryParseExact(v, ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            throw ApiException.BadRequest($"Giờ vào học \"{v}\" không đúng dạng giờ:phút (vd 18:05)");
        return t.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    private static string? Gon(string? s, string ten)
    {
        var v = s?.Trim();
        if (string.IsNullOrEmpty(v)) return null;
        if (v.Length > DoDaiToiDa) throw ApiException.BadRequest($"Mục \"{ten}\" dài quá {DoDaiToiDa} ký tự");
        return v;
    }

    /// <summary>Ảnh đánh giá cuối buổi tối đa 30 MB (ảnh vẽ từ canvas thường dưới 5 MB).</summary>
    public const long AnhToiDaByte = 30L * 1024 * 1024;

    private static readonly byte[] DauPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>
    /// Tự lưu ảnh đánh giá cuối buổi (PNG trình duyệt vẽ bằng đúng hàm "Tải ảnh lớp") vào thư mục "Đánh giá cuối giờ" của lớp.
    /// Quyền như lưu đánh giá; buổi phải đã có đánh giá. Lưu lại cùng buổi thì thay ảnh cũ.
    /// </summary>
    public async Task<KetQuaLuuFileLop> LuuAnh(NguoiDung user, Guid buoiId, Stream png, LuuFileLopService luuFile, CancellationToken ct = default)
    {
        var (buoi, lop) = await LayBuoi(user, buoiId, ghi: true);
        if (!await db.DanhGiaBuois.AnyAsync(d => d.BuoiHocId == buoiId, ct))
            throw ApiException.BadRequest("Buổi học chưa có đánh giá đã lưu");

        using var ms = new MemoryStream();
        var toiDa = Math.Min(AnhToiDaByte, luuFile.ToiDaMoiFile);
        var buf = new byte[81920];
        int n;
        while ((n = await png.ReadAsync(buf, ct)) > 0)
        {
            ms.Write(buf, 0, n);
            if (ms.Length > toiDa) throw ApiException.BadRequest($"Ảnh đánh giá vượt quá {toiDa / 1024 / 1024} MB");
        }
        if (ms.Length < DauPng.Length || !ms.GetBuffer().AsSpan(0, DauPng.Length).SequenceEqual(DauPng))
            throw ApiException.BadRequest("Ảnh đánh giá phải là file PNG");
        ms.Position = 0;

        var thu = await db.BuoiHocs.CountAsync(b => b.LopHocId == buoi.LopHocId && b.TrangThai != BuoiStatus.Huy && b.NgayGio <= buoi.NgayGio, ct);
        var ngay = buoi.NgayGio.ToOffset(Vn.Offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var ten = $"{ngay} Buổi {Math.Max(thu, 1)} - {ThuMucLopService.TenThuMucLop(lop)}.png";
        return await luuFile.Luu(new YeuCauLuuFileLop(lop.Id, ThuMucLop.CuoiGio, ten, "image/png", LoaiFileDanhGia.CuoiBuoi, buoiId, user.Id), ms, ct);
    }

    public async Task<DanhGiaBuoiKetQua> Luu(NguoiDung user, Guid buoiId, LuuDanhGiaBuoiInput input)
    {
        var (buoi, _) = await LayBuoi(user, buoiId, ghi: true);
        if (buoi.TrangThai == BuoiStatus.Huy) throw ApiException.BadRequest("Buổi học đã hủy, không đánh giá được");
        if (Vn.Now < buoi.NgayGio)
            throw ApiException.BadRequest(
                $"Chưa đến giờ học, chỉ đánh giá được từ {buoi.NgayGio.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture)}");

        var hopLe = (await HocVienCuaBuoi(buoi)).Select(h => h.Id).ToHashSet();
        var cu = await db.DanhGiaBuois.Where(d => d.BuoiHocId == buoiId).ToDictionaryAsync(d => d.HocVienId);
        var daXuLy = new HashSet<Guid>();
        foreach (var it in input.Items ?? [])
        {
            if (!Guid.TryParse(it.HocVienId, out var hvId) || !hopLe.Contains(hvId))
                throw ApiException.BadRequest("Học viên không thuộc lớp của buổi học này");
            if (!daXuLy.Add(hvId)) continue;

            var moi = new DanhGiaBuoiNoiDung
            {
                GioVao = GioHopLe(it.GioVao),
                BtvnBuoiTruoc = Gon(it.BtvnBuoiTruoc, "BTVN buổi trước"), DanhGiaBuoiHoc = Gon(it.DanhGiaBuoiHoc, "Đánh giá buổi học"),
                NoiDungBuoiHoc = Gon(it.NoiDungBuoiHoc, "Nội dung buổi học"), Btvn = Gon(it.Btvn, "BTVN"),
                NoiDungBuoiToi = Gon(it.NoiDungBuoiToi, "Nội dung buổi tới"), GhiChuCskh = Gon(it.GhiChuCskh, "Ghi chú của CSKH"),
            };
            var trong = moi is { GioVao: null, BtvnBuoiTruoc: null, DanhGiaBuoiHoc: null, NoiDungBuoiHoc: null, Btvn: null, NoiDungBuoiToi: null, GhiChuCskh: null };
            if (!cu.TryGetValue(hvId, out var d))
            {
                if (trong) continue;
                d = new DanhGiaBuoi { BuoiHocId = buoiId, HocVienId = hvId };
                db.DanhGiaBuois.Add(d);
            }
            d.GioVao = moi.GioVao;
            d.BtvnBuoiTruoc = moi.BtvnBuoiTruoc;
            d.DanhGiaBuoiHoc = moi.DanhGiaBuoiHoc;
            d.NoiDungBuoiHoc = moi.NoiDungBuoiHoc;
            d.Btvn = moi.Btvn;
            d.NoiDungBuoiToi = moi.NoiDungBuoiToi;
            d.GhiChuCskh = moi.GhiChuCskh;
            d.NguoiGhiId = user.Id;
        }
        if (input.BtvnHocCode is not null)
        {
            var ma = LuatNhac.ChuanHoaMaBai(input.BtvnHocCode);
            var tracked = await db.BuoiHocs.FirstAsync(b => b.Id == buoiId);
            tracked.BtvnHocCode = ma.Count == 0 ? null : ma;
        }
        await db.Luu(_ => ApiException.ServerError("Không lưu được đánh giá buổi học"));
        db.ChangeTracker.Clear();
        return await Lay(user, buoiId);
    }
}
