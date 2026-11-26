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
