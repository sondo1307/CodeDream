using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Cấu hình lỗi trừ lương và khoản trừ lương (qldt/docs/tru-luong-gv.md §5, §6).
/// Khoản trừ lương là bảng riêng; lỗi giám sát (<see cref="LoiGiamSat"/>) vẫn không ảnh hưởng lương.
/// </summary>
public class TruLuongService(AppDb db, ThongBaoService thongBao, ILogger<TruLuongService> log)
{
    private const string KhongThayKhoan = "Không tìm thấy khoản trừ lương";

    /// <summary>Kết quả áp luật cho một lượt vào lớp.</summary>
    public enum KetQuaAp { KhongDoi, Tao, Sua, Xoa }

    /// <summary>Thông báo chờ gửi sau khi lưu xong (không gửi trong transaction).</summary>
    private readonly List<KhoanTruLuong> _choThongBao = [];

    /// <summary>Cấu hình đọc một lần cho mỗi request (khi tính lại nhiều buổi).</summary>
    private readonly Dictionary<string, LoiTruLuong?> _cauHinh = [];

    public async Task<LoiTruLuong?> CauHinh(string ma)
    {
        if (_cauHinh.TryGetValue(ma, out var c)) return c;
        c = await db.LoiTruLuongs.AsNoTracking().FirstOrDefaultAsync(x => x.Ma == ma);
        _cauHinh[ma] = c;
        return c;
    }

    // ───────────────────────── Cấu hình ─────────────────────────

    public async Task<List<LoiTruLuongOutput>> DanhSachLoi()
    {
        var maDs = MaLoiTruLuong.DanhMuc.Select(x => x.Ma).ToList();
        var ch = await db.LoiTruLuongs.AsNoTracking().Where(x => maDs.Contains(x.Ma)).ToDictionaryAsync(x => x.Ma);
        var nguoiIds = ch.Values.Select(x => x.NguoiSuaId).OfType<Guid>().Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return MaLoiTruLuong.DanhMuc.Select(d =>
        {
            ch.TryGetValue(d.Ma, out var c);
            return new LoiTruLuongOutput
            {
                Ma = d.Ma, Ten = d.Ten, MoTa = d.MoTa, DonViMuc = d.DonViMuc,
                Bat = c?.Bat ?? false, Muc = (c?.Muc ?? []).OrderBy(m => m.TuPhut).ToList(),
                UpdatedAt = c?.UpdatedAt, NguoiSua = c?.NguoiSuaId is { } n ? ten.GetValueOrDefault(n) : null,
            };
        }).ToList();
    }

    /// <summary>Lưu cấu hình một lỗi. Chỉ ảnh hưởng khoản trừ sinh sau đó (khoản đã có giữ số tiền).</summary>
    public async Task<LoiTruLuongOutput> LuuLoi(NguoiDung user, string ma, LuuLoiTruLuongInput input)
    {
        if (MaLoiTruLuong.DanhMuc.All(x => x.Ma != ma)) throw ApiException.NotFound("Không có lỗi trừ lương này");
        var muc = LuatTruLuong.KiemMuc(input.Bat, input.Muc);
        var c = await db.LoiTruLuongs.FirstOrDefaultAsync(x => x.Ma == ma);
        if (c is null)
        {
            c = new LoiTruLuong { Ma = ma };
            db.LoiTruLuongs.Add(c);
        }
        c.Bat = input.Bat;
        c.Muc = muc;
        c.NguoiSuaId = user.Id;
        await db.Luu(ApiException.BadRequest);
        _cauHinh.Remove(ma);
        return (await DanhSachLoi()).First(x => x.Ma == ma);
    }

    // ───────────────────────── Sinh khoản trừ tự động ─────────────────────────

    /// <summary>
    /// Áp lỗi "vào lớp muộn" cho một lượt vào lớp (§6). Chỉ thay đổi change tracker; người gọi lưu rồi gọi <see cref="GuiThongBaoCho"/>.
    /// <paramref name="tuTinhLai"/> = gọi từ "Tính lại" (áp cấu hình hiện tại cho mọi khoản áp dụng).
    /// Từ ghi giờ vào / tính lại buổi: khoản đã có mà số phút không đổi thì giữ nguyên số tiền (ảnh chụp), kể cả khi cấu hình đã sửa
    /// hoặc lỗi đã tắt; chỉ tra lại mức khi số phút đổi. Hết muộn / không còn hưởng lương / vào sau giờ kết thúc → luôn xoá khoản áp dụng.
    /// </summary>
    public async Task<KetQuaAp> ApVaoLopMuon(GvVaoLop v, BuoiHoc buoi, LopHoc lop, IEnumerable<BuoiHocGiaoVien> rows, bool tuTinhLai)
    {
        var k = db.KhoanTruLuongs.Local.FirstOrDefault(x => LaKhoanTuDong(x, v) && x.DeletedAt is null && db.Entry(x).State != EntityState.Deleted)
            ?? await db.KhoanTruLuongs.FirstOrDefaultAsync(x => x.BuoiHocId == v.BuoiHocId && x.NguoiDungId == v.NguoiDungId
                && x.MaLoi == MaLoiTruLuong.VaoLopMuon && x.Nguon == NguonKhoanTru.TuDong);

        KetQuaAp XoaNeuApDung()
        {
            if (k is not { TrangThai: TrangThaiKhoanTru.ApDung }) return KetQuaAp.KhongDoi;
            db.KhoanTruLuongs.Remove(k);
            return KetQuaAp.Xoa;
        }

        // Không còn cơ sở để trừ (bất kể lỗi đang bật hay tắt): khoản áp dụng có sẵn bị xoá, khoản đã miễn giữ nguyên.
        if (v.VaiTro != VaiTroVaoLop.NguoiDay || !buoi.NguoiHuongLuong(lop, rows).Contains(v.NguoiDungId)) return XoaNeuApDung();
        if (v.PhutMuon < 1 || LuatTruLuong.VaoSauKetThuc(v.GioVao, buoi)) return XoaNeuApDung();

        var lyDo = LuatTruLuong.LyDoVaoMuon(v.PhutMuon, lop.Ten, buoi.NgayGio);
        // Số phút không đổi (vd sửa ghi chú / phòng / link của buổi): giữ ảnh chụp số tiền, chỉ đồng bộ ngày và lý do.
        if (k is not null && !tuTinhLai && k.SoPhut == v.PhutMuon) return DongBo(k, v, lyDo, buoi, null);

        var ch = await CauHinh(MaLoiTruLuong.VaoLopMuon);
        if (ch is not { Bat: true })
        {
            if (tuTinhLai) return XoaNeuApDung();
            // Tắt lỗi không xoá ngược khoản cũ và không tạo khoản mới; khoản cũ (vẫn muộn) giữ số tiền, sửa số phút / lý do / ngày.
            return k is null ? KetQuaAp.KhongDoi : DongBo(k, v, lyDo, buoi, null);
        }
        var muc = LuatTruLuong.TimMuc(ch.Muc, v.PhutMuon);
        if (muc is null || muc.SoTien <= 0) return XoaNeuApDung();

        if (k is null)
        {
            k = new KhoanTruLuong
            {
                Id = Guid.NewGuid(), NguoiDungId = v.NguoiDungId, BuoiHocId = v.BuoiHocId, LopHocId = lop.Id, TenLop = lop.Ten,
                Ngay = buoi.NgayGio, MaLoi = MaLoiTruLuong.VaoLopMuon, LyDo = lyDo, SoPhut = v.PhutMuon, SoTien = muc.SoTien,
                TrangThai = TrangThaiKhoanTru.ApDung, Nguon = NguonKhoanTru.TuDong, GvVaoLopId = v.Id,
            };
            db.KhoanTruLuongs.Add(k);
            _choThongBao.Add(k);
            return KetQuaAp.Tao;
        }
        return DongBo(k, v, lyDo, buoi, muc.SoTien);
    }

    /// <summary>Đồng bộ khoản tự động với lượt vào lớp; <paramref name="soTien"/> null = giữ số tiền. Khoản đã miễn không đổi số tiền.</summary>
    private static KetQuaAp DongBo(KhoanTruLuong k, GvVaoLop v, string lyDo, BuoiHoc buoi, decimal? soTien)
    {
        var doi = false;
        void Dat<T>(T cu, T moi, Action<T> set)
        {
            if (EqualityComparer<T>.Default.Equals(cu, moi)) return;
            set(moi);
            doi = true;
        }
        if (soTien is { } t && k.TrangThai == TrangThaiKhoanTru.ApDung) Dat(k.SoTien, t, x => k.SoTien = x);
        Dat(k.SoPhut, (int?)v.PhutMuon, x => k.SoPhut = x);
        Dat(k.LyDo, lyDo, x => k.LyDo = x);
        Dat(k.Ngay, buoi.NgayGio, x => k.Ngay = x);
        Dat(k.GvVaoLopId, (Guid?)v.Id, x => k.GvVaoLopId = x);
        return doi ? KetQuaAp.Sua : KetQuaAp.KhongDoi;
    }

    private static bool LaKhoanTuDong(KhoanTruLuong x, GvVaoLop v) =>
        x.BuoiHocId == v.BuoiHocId && x.NguoiDungId == v.NguoiDungId && x.MaLoi == MaLoiTruLuong.VaoLopMuon && x.Nguon == NguonKhoanTru.TuDong;

    /// <summary>Xoá mềm khoản tự động đang áp dụng của một lượt vào lớp (khi lượt đó bị xoá).</summary>
    public async Task XoaKhoanApDungCua(GvVaoLop v)
    {
        var ds = await db.KhoanTruLuongs.Where(x => x.BuoiHocId == v.BuoiHocId && x.NguoiDungId == v.NguoiDungId
            && x.Nguon == NguonKhoanTru.TuDong && x.TrangThai == TrangThaiKhoanTru.ApDung).ToListAsync();
        db.KhoanTruLuongs.RemoveRange(ds);
    }

    /// <summary>Gửi thông báo cho các khoản vừa tạo (gọi sau khi đã lưu / commit). Lỗi gửi chỉ ghi log.</summary>
    public async Task GuiThongBaoCho()
    {
        var ds = _choThongBao.ToList();
        _choThongBao.Clear();
        foreach (var k in ds)
        {
            if (db.Entry(k).State == EntityState.Detached) continue;
            try
            {
                await thongBao.Gui(k.NguoiDungId, LoaiThongBao.Chung, "Trừ lương: vào lớp muộn",
                    $"{k.LyDo}: trừ {GoCompat.FormatTien((double)k.SoTien)}đ. Xem ở Lương của tôi.", new { link = "/luong-cua-toi" });
            }
            catch (Exception e)
            {
                log.LogWarning(e, "Không gửi được thông báo trừ lương cho {NguoiDung}", k.NguoiDungId);
            }
        }
    }

    // ───────────────────────── Khoản trừ: xem, thêm tay, miễn ─────────────────────────

    public async Task<DanhSachKhoanTru> DanhSach(NguoiDung user, string thang, string nguoiDungId, string lopHocId, string trangThai)
    {
        var (tu, den) = GoCompat.KhoangThang(thang);
        // Khoản số tiền ≤ 0 (dữ liệu cũ nhập thẳng vào DB, vd "trừ âm" để cộng lương) không phải khoản trừ do lỗi: không hiện, không cộng.
        var q = db.KhoanTruLuongs.AsNoTracking().Where(x => x.Ngay >= tu && x.Ngay < den && x.SoTien > 0);
        if (nguoiDungId != "")
        {
            if (!Guid.TryParse(nguoiDungId, out var id)) throw ApiException.BadRequest("nguoi_dung_id không hợp lệ");
            q = q.Where(x => x.NguoiDungId == id);
        }
        if (lopHocId != "")
        {
            if (!Guid.TryParse(lopHocId, out var id)) throw ApiException.BadRequest("lop_hoc_id không hợp lệ");
            q = q.Where(x => x.LopHocId == id);
        }
        if (trangThai != "") q = q.Where(x => x.TrangThai == trangThai);
        if (!user.CoVaiTro(Roles.Admin))
        {
            var uid = user.Id;
            q = q.Where(x => db.LopHocs.Any(l => l.Id == x.LopHocId && l.QuanLyId == uid));
        }
        var ds = await Xuat(db, await q.OrderByDescending(x => x.Ngay).ThenByDescending(x => x.CreatedAt).ToListAsync());
        return new DanhSachKhoanTru { Ds = ds, TongApDung = ds.Where(x => x.TinhVaoLuong).Sum(x => x.SoTien) };
    }

    public async Task<KhoanTruItem> ThemTay(NguoiDung user, ThemKhoanTruInput input)
    {
        if (!Guid.TryParse(input.NguoiDungId, out var nguoiId)) throw ApiException.BadRequest("Vui lòng chọn giáo viên");
        if (!await db.NguoiDungs.AnyAsync(u => u.Id == nguoiId && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)))
            throw ApiException.BadRequest("Người này không phải giáo viên hoặc trợ giảng");
        var lyDo = input.LyDo?.Trim() ?? "";
        if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
        if (lyDo.Length > 500) throw ApiException.BadRequest("Lý do tối đa 500 ký tự");
        // Làm tròn trước rồi mới kiểm: 0,4 làm tròn thành 0 cũng phải bị từ chối.
        var soTien = decimal.Round(input.SoTien, 0, MidpointRounding.AwayFromZero);
        if (soTien <= 0) throw ApiException.BadRequest("Số tiền phải lớn hơn 0");
        DbExtensions.KiemTraTien(soTien);

        var k = new KhoanTruLuong
        {
            NguoiDungId = nguoiId, MaLoi = MaLoiTruLuong.Khac, LyDo = lyDo, SoTien = soTien,
            TrangThai = TrangThaiKhoanTru.ApDung, Nguon = NguonKhoanTru.ThuCong, NguoiTaoId = user.Id,
        };
        if (!string.IsNullOrEmpty(input.BuoiHocId))
        {
            if (!Guid.TryParse(input.BuoiHocId, out var bid)) throw ApiException.BadRequest("buoi_hoc_id không hợp lệ");
            var b = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == bid) ?? throw ApiException.BadRequest("Buổi học không tồn tại");
            var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstAsync(l => l.Id == b.LopHocId);
            (k.BuoiHocId, k.Ngay, k.LopHocId, k.TenLop) = (b.Id, b.NgayGio, lop.Id, lop.Ten);
        }
        else
        {
            k.Ngay = DateOnly.TryParseExact(input.Ngay, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? Vn.Date(d.Year, d.Month, d.Day) : throw ApiException.BadRequest("Ngày không hợp lệ");
            if (!string.IsNullOrEmpty(input.LopHocId))
            {
                if (!Guid.TryParse(input.LopHocId, out var lid)) throw ApiException.BadRequest("lop_hoc_id không hợp lệ");
                var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lid) ?? throw ApiException.BadRequest("Lớp học không tồn tại");
                (k.LopHocId, k.TenLop) = (lop.Id, lop.Ten);
            }
        }
        db.KhoanTruLuongs.Add(k);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat(db, [k]))[0];
    }

    public async Task<KhoanTruItem> Mien(NguoiDung user, Guid id, string? lyDo)
    {
        var k = await db.KhoanTruLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayKhoan);
        lyDo = lyDo?.Trim() ?? "";
        if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do miễn");
        if (lyDo.Length > 500) throw ApiException.BadRequest("Lý do tối đa 500 ký tự");
        if (k.TrangThai == TrangThaiKhoanTru.Mien) throw ApiException.BadRequest("Khoản này đã được miễn");
        k.TrangThai = TrangThaiKhoanTru.Mien;
        k.NguoiMienId = user.Id;
        k.NgayMien = Vn.Now;
        k.LyDoMien = lyDo;
        await db.Luu(ApiException.BadRequest);
        return (await Xuat(db, [k]))[0];
    }

    public async Task<KhoanTruItem> BoMien(Guid id)
    {
        var k = await db.KhoanTruLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayKhoan);
        if (k.TrangThai != TrangThaiKhoanTru.Mien) throw ApiException.BadRequest("Khoản này chưa được miễn");
        k.TrangThai = TrangThaiKhoanTru.ApDung;
        k.NguoiMienId = null;
        k.NgayMien = null;
        k.LyDoMien = null;
        await db.Luu(ApiException.BadRequest);
        return (await Xuat(db, [k]))[0];
    }

    public async Task Xoa(Guid id)
    {
        var k = await db.KhoanTruLuongs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound(KhongThayKhoan);
        if (k.Nguon != NguonKhoanTru.ThuCong) throw ApiException.BadRequest("Khoản trừ tự động chỉ miễn được, không xoá được");
        db.KhoanTruLuongs.Remove(k);
        await db.Luu(ApiException.BadRequest);
    }

    // ───────────────────────── Xuất JSON ─────────────────────────

    /// <summary>Đổi khoản trừ sang <see cref="KhoanTruItem"/> (tên người, người miễn, buổi đã hủy / xoá).</summary>
    public static async Task<List<KhoanTruItem>> Xuat(AppDb db, List<KhoanTruLuong> ds)
    {
        if (ds.Count == 0) return [];
        var nguoiIds = ds.Select(x => x.NguoiDungId).Concat(ds.Select(x => x.NguoiMienId).OfType<Guid>()).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        var buoiIds = ds.Select(x => x.BuoiHocId).OfType<Guid>().Distinct().ToList();
        var buoi = await db.BuoiHocs.IgnoreQueryFilters().AsNoTracking().Where(b => buoiIds.Contains(b.Id))
            .Select(b => new { b.Id, b.TrangThai, Xoa = b.DeletedAt != null }).ToDictionaryAsync(b => b.Id);
        return ds.Select(x =>
        {
            var (huy, chuaDay) = (false, false);
            if (x.BuoiHocId is { } bid)
                (huy, chuaDay) = buoi.TryGetValue(bid, out var b) ? TinhTrangBuoi(b.TrangThai, b.Xoa) : (true, false);
            return new KhoanTruItem
            {
                Id = x.Id, NguoiDungId = x.NguoiDungId, HoTen = ten.GetValueOrDefault(x.NguoiDungId) ?? "", Ngay = x.Ngay,
                LopHocId = x.LopHocId, TenLop = x.TenLop, BuoiHocId = x.BuoiHocId, MaLoi = x.MaLoi, TenLoi = MaLoiTruLuong.Ten(x.MaLoi),
                LyDo = x.LyDo, SoPhut = x.SoPhut, SoTien = x.SoTien, TrangThai = x.TrangThai, Nguon = x.Nguon, BuoiHuy = huy,
                BuoiChuaDay = chuaDay,
                NguoiMien = x.NguoiMienId is { } m ? ten.GetValueOrDefault(m) : null, NgayMien = x.NgayMien, LyDoMien = x.LyDoMien,
                TinhVaoLuong = x.TrangThai == TrangThaiKhoanTru.ApDung && !huy && !chuaDay,
            };
        }).ToList();
    }

    /// <summary>
    /// Khoản gắn buổi chỉ tính vào lương khi buổi đó được trả lương (đúng luật <c>LuongService.BaoCaoThang</c>: chưa xoá, trạng thái
    /// <c>da_day</c> / <c>day_bu</c>). Buổi hủy / xoá → (huy); buổi còn <c>theo_ke_hoach</c> → (chưa dạy: chờ ghi đã dạy mới trừ).
    /// </summary>
    public static (bool Huy, bool ChuaDay) TinhTrangBuoi(string? trangThai, bool daXoa) =>
        daXoa || trangThai == BuoiStatus.Huy ? (true, false)
        : trangThai is BuoiStatus.DaDay or BuoiStatus.DayBu ? (false, false)
        : (false, true);

    /// <summary>Rút gọn cho báo cáo giờ vào lớp / A6 (<paramref name="trangThaiBuoi"/> = trạng thái buổi của khoản).</summary>
    public static KhoanTruTomTat? TomTat(KhoanTruLuong? k, string? trangThaiBuoi, bool buoiXoa = false)
    {
        if (k is null) return null;
        var (huy, chuaDay) = TinhTrangBuoi(trangThaiBuoi, buoiXoa);
        return new KhoanTruTomTat
        {
            Id = k.Id, SoTien = k.SoTien, TrangThai = k.TrangThai, LyDoMien = k.LyDoMien, BuoiChuaDay = chuaDay,
            TinhVaoLuong = k.TrangThai == TrangThaiKhoanTru.ApDung && !huy && !chuaDay,
        };
    }
}
