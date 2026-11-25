using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Đơn xin nghỉ của giáo viên/trợ giảng: nghỉ một buổi, nhiều buổi hoặc nghỉ hẳn một lớp.
/// Admin duyệt mọi đơn; Quản lý duyệt đơn của lớp mình quản lý. Duyệt thì đổi người dạy hoặc hủy buổi ngay trong transaction.
/// </summary>
public class DonNghiGvService(AppDb db, ThongBaoService thongBao, GvVaoLopService gvVaoLop, ILogger<DonNghiGvService> log)
{
    private const string KhongThay = "Không tìm thấy đơn xin nghỉ";

    /// <summary>Đơn còn hiệu lực: một buổi đã nằm trong các đơn này thì không xin lại.</summary>
    private static readonly string[] ConHieuLuc = [DonNghiGvStatus.ChoDuyet, DonNghiGvStatus.DaDuyet];

    /// <summary>Khoảng tối đa tính trùng lịch cho đơn nghỉ hẳn lớp.</summary>
    private const int SoNgayXetTrung = 56;

    private static bool LaNguoiDay(NguoiDung u) => u.CoVaiTro(Roles.GiaoVien) || u.CoVaiTro(Roles.TroGiang);

    /// <summary>Người dạy hiệu lực của buổi: theo danh sách người dạy nếu có, không thì GV dạy thay/GV lớp và trợ giảng.</summary>
    private static List<Guid> NguoiDay(BuoiHoc b, LopHoc lop, ILookup<Guid, Guid> rows) =>
        rows.Contains(b.Id)
            ? rows[b.Id].Distinct().ToList()
            : new[] { b.GiaoVienThayId ?? lop.GiaoVienId, lop.TroGiangId }.OfType<Guid>().Distinct().ToList();

    private async Task<ILookup<Guid, Guid>> NguoiDayTheoBuoi(List<Guid> buoiIds) =>
        (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId))
            .Select(x => new { x.BuoiHocId, x.NguoiDungId }).ToListAsync())
        .ToLookup(x => x.BuoiHocId, x => x.NguoiDungId);

    private static string NgayGio(DateTimeOffset d) => d.ToOffset(Vn.Offset).ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string Tien(decimal v) => v.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.') + "đ";

    private static string Ngay(DateTimeOffset d) => d.ToOffset(Vn.Offset).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    // ───────────────────────── Danh sách ─────────────────────────

    /// <summary>GV/TG thấy đơn của mình; Quản lý thấy đơn của lớp mình quản lý; Admin thấy tất cả; vai trò khác 403.</summary>
    private IQueryable<DonXinNghiGv> TrongPhamVi(IQueryable<DonXinNghiGv> q, NguoiDung user)
    {
        if (user.CoVaiTro(Roles.Admin)) return q;
        var uid = user.Id;
        var laQl = user.CoVaiTro(Roles.QuanLy);
        var laGv = LaNguoiDay(user);
        if (!laQl && !laGv) throw ApiException.Forbidden("Bạn không có quyền xem đơn xin nghỉ");
        // Xét QuanLyId trực tiếp thay vì LopIds: tài khoản vừa QL vừa GV không thấy đơn của lớp mình chỉ dạy.
        return q.Where(d => (laGv && d.NguoiDungId == uid) || (laQl && db.LopHocs.Any(l => l.Id == d.LopHocId && l.QuanLyId == uid)));
    }

    public async Task<List<DonNghiGv>> DanhSach(NguoiDung user, string trangThai)
    {
        var q = TrongPhamVi(db.DonXinNghiGvs.AsNoTracking(), user);
        if (trangThai != "")
        {
            if (!DonNghiGvStatus.HopLe(trangThai)) throw ApiException.BadRequest("Trạng thái không hợp lệ");
            q = q.Where(d => d.TrangThai == trangThai);
        }
        var ds = await q.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id).Take(500).ToListAsync();
        return await ChuyenDto(ds);
    }

    /// <summary>Đổi sang DTO kèm tên người, tên lớp, các buổi. Người/lớp/buổi đã xóa mềm vẫn hiện tên.</summary>
    private async Task<List<DonNghiGv>> ChuyenDto(List<DonXinNghiGv> ds)
    {
        if (ds.Count == 0) return [];
        var donIds = ds.Select(d => d.Id).ToList();
        var dongBuoi = await db.DonXinNghiGvBuois.AsNoTracking().Where(x => donIds.Contains(x.DonId))
            .Select(x => new { x.DonId, x.BuoiHocId }).ToListAsync();
        var buoiIds = dongBuoi.Select(x => x.BuoiHocId).Distinct().ToList();
        var buois = await db.BuoiHocs.AsNoTracking().IgnoreQueryFilters().Where(b => buoiIds.Contains(b.Id))
            .Select(b => new { b.Id, b.NgayGio, b.ThoiLuong, b.Phong, b.TrangThai }).ToDictionaryAsync(b => b.Id);

        var lopIds = ds.Select(d => d.LopHocId).Distinct().ToList();
        var lops = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => lopIds.Contains(l.Id))
            .Select(l => new { l.Id, l.Ten, l.Phong }).ToDictionaryAsync(l => l.Id);

        var nguoiIds = ds.SelectMany(d => new[] { d.NguoiDungId, d.NguoiDuyetId, d.GiaoVienThayId }).OfType<Guid>().Distinct().ToList();
        var ten = await db.NguoiDungs.AsNoTracking().IgnoreQueryFilters().Where(u => nguoiIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        string? Ten(Guid? id) => id is { } g ? ten.GetValueOrDefault(g) : null;

        var theoDon = dongBuoi.ToLookup(x => x.DonId, x => x.BuoiHocId);
        return ds.Select(d =>
        {
            var lop = lops.GetValueOrDefault(d.LopHocId);
            return new DonNghiGv
            {
                Id = d.Id, NguoiDungId = d.NguoiDungId, TenGiaoVien = Ten(d.NguoiDungId) ?? "",
                LopHocId = d.LopHocId, TenLop = lop?.Ten ?? "", Loai = d.Loai, TuNgay = d.TuNgay, LyDo = d.LyDo,
                TrangThai = d.TrangThai, NguoiDuyetId = d.NguoiDuyetId, TenNguoiDuyet = Ten(d.NguoiDuyetId), NgayDuyet = d.NgayDuyet,
                GhiChuDuyet = d.GhiChuDuyet, GiaoVienThayId = d.GiaoVienThayId, TenGiaoVienThay = Ten(d.GiaoVienThayId),
                NopMuon = d.NopMuon, TienPhat = d.TienPhat, CreatedAt = d.CreatedAt,
                Buois = theoDon[d.Id].Where(buois.ContainsKey).Select(id => buois[id])
                    .Select(b => new DonNghiGvBuoi
                    {
                        BuoiHocId = b.Id, NgayGio = b.NgayGio, ThoiLuong = b.ThoiLuong ?? 90,
                        Phong = string.IsNullOrEmpty(b.Phong) ? lop?.Phong : b.Phong, TrangThai = b.TrangThai,
                    })
                    .OrderBy(b => b.NgayGio).ToList(),
            };
        }).ToList();
    }

    private async Task<DonNghiGv> LayDto(Guid id) =>
        (await ChuyenDto([await db.DonXinNghiGvs.AsNoTracking().FirstAsync(d => d.Id == id)]))[0];

    // ───────────────────────── Dữ liệu cho form tạo đơn ─────────────────────────

    /// <summary>Lớp chưa kết thúc mà người này là GV/TG mặc định, hoặc có buổi sắp tới họ dạy (dạy thay / danh sách người dạy).</summary>
    public async Task<List<LopXinNghi>> LopCuaToi(NguoiDung user)
    {
        var uid = user.Id;
        var now = Vn.Now;
        return await db.LopHocs.AsNoTracking()
            .Where(l => l.TrangThai != LopStatus.HoanThanh && (l.GiaoVienId == uid || l.TroGiangId == uid
                || db.BuoiHocs.Any(b => b.LopHocId == l.Id && b.NgayGio > now && b.TrangThai != BuoiStatus.Huy
                    && (b.GiaoVienThayId == uid || db.BuoiHocGiaoViens.Any(j => j.BuoiHocId == b.Id && j.NguoiDungId == uid)))))
            .OrderBy(l => l.Ten)
            .Select(l => new LopXinNghi { Id = l.Id, Ten = l.Ten, TrangThai = l.TrangThai, PhuTrach = l.GiaoVienId == uid || l.TroGiangId == uid })
            .ToListAsync();
    }

    /// <summary>Các buổi sắp tới của lớp mà người này đang dạy, đánh dấu buổi đã có đơn.</summary>
    public async Task<List<DonNghiGvBuoi>> BuoiSapToi(NguoiDung user, Guid lopId)
    {
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId)
            ?? throw ApiException.NotFound("Không tìm thấy lớp học");
        var buois = await BuoiCuaNguoi(lop, user.Id, Vn.Now);
        var ids = buois.Select(b => b.Id).ToList();
        var daCo = (await BuoiDaCoDon(user.Id, ids)).ToHashSet();
        return buois.Select(b => new DonNghiGvBuoi
        {
            BuoiHocId = b.Id, NgayGio = b.NgayGio, ThoiLuong = b.ThoiLuong ?? 90,
            Phong = string.IsNullOrEmpty(b.Phong) ? lop.Phong : b.Phong, TrangThai = b.TrangThai, DaCoDon = daCo.Contains(b.Id),
        }).ToList();
    }

    /// <summary>Buổi chưa diễn ra (sau <paramref name="tu"/>), chưa hủy/chưa dạy, của lớp mà <paramref name="uid"/> đang dạy.</summary>
    private async Task<List<BuoiHoc>> BuoiCuaNguoi(LopHoc lop, Guid uid, DateTimeOffset tu)
    {
        var buois = await db.BuoiHocs.AsNoTracking()
            .Where(b => b.LopHocId == lop.Id && b.NgayGio > tu && b.TrangThai != BuoiStatus.Huy && b.TrangThai != BuoiStatus.DaDay)
            .OrderBy(b => b.NgayGio).ToListAsync();
        var rows = await NguoiDayTheoBuoi(buois.Select(b => b.Id).ToList());
        return buois.Where(b => b.GiaoVienThayId == uid || NguoiDay(b, lop, rows).Contains(uid)).ToList();
    }

    private Task<List<Guid>> BuoiDaCoDon(Guid uid, List<Guid> buoiIds) =>
        db.DonXinNghiGvBuois.AsNoTracking()
            .Where(x => buoiIds.Contains(x.BuoiHocId)
                && db.DonXinNghiGvs.Any(d => d.Id == x.DonId && d.NguoiDungId == uid && ConHieuLuc.Contains(d.TrangThai)))
            .Select(x => x.BuoiHocId).Distinct().ToListAsync();

    // ───────────────────────── Tạo / hủy đơn ─────────────────────────

    public async Task<DonNghiGv> Tao(NguoiDung user, TaoDonNghiGvInput input)
    {
        if (!Guid.TryParse(input.LopHocId, out var lopId)) throw ApiException.BadRequest("Lớp học không hợp lệ");
        var loai = input.Loai ?? "";
        if (!LoaiDonNghiGv.HopLe(loai)) throw ApiException.BadRequest("Loại đơn xin nghỉ không hợp lệ");
        var lyDo = input.LyDo?.Trim() ?? "";
        if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do xin nghỉ");

        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId)
            ?? throw ApiException.BadRequest("Lớp học không tồn tại");
        if (lop.TrangThai == LopStatus.HoanThanh) throw ApiException.BadRequest("Lớp đã kết thúc, không cần xin nghỉ");

        var uid = user.Id;
        var now = Vn.Now;
        var don = new DonXinNghiGv { NguoiDungId = uid, LopHocId = lopId, Loai = loai, LyDo = lyDo, TrangThai = DonNghiGvStatus.ChoDuyet };
        DateTimeOffset? buoiDau;

        if (loai == LoaiDonNghiGv.NghiLop)
        {
            if (input.TuNgay is not { } tuNgay) throw ApiException.BadRequest("Vui lòng chọn ngày bắt đầu nghỉ");
            var tu = Vn.DauNgay(tuNgay);
            if (tu < Vn.DauNgay(now)) throw ApiException.BadRequest("Ngày bắt đầu nghỉ không được ở quá khứ");
            var phuTrach = lop.GiaoVienId == uid || lop.TroGiangId == uid;
            var buoiTu = await BuoiCuaNguoi(lop, uid, tu);
            if (!phuTrach && buoiTu.Count == 0)
                throw ApiException.BadRequest("Bạn không dạy lớp này từ ngày đã chọn");
            buoiDau = buoiTu.FirstOrDefault()?.NgayGio;
            if (await db.DonXinNghiGvs.AnyAsync(d => d.NguoiDungId == uid && d.LopHocId == lopId && d.Loai == LoaiDonNghiGv.NghiLop
                    && ConHieuLuc.Contains(d.TrangThai)))
                throw ApiException.BadRequest("Bạn đã có đơn nghỉ hẳn lớp này đang chờ duyệt hoặc đã được duyệt");
            don.TuNgay = tu;
        }
        else
        {
            var ids = new List<Guid>();
            foreach (var s in input.BuoiHocIds ?? [])
            {
                if (!Guid.TryParse(s, out var id)) throw ApiException.BadRequest("Buổi học không hợp lệ");
                if (!ids.Contains(id)) ids.Add(id);
            }
            if (loai == LoaiDonNghiGv.MotBuoi && ids.Count != 1) throw ApiException.BadRequest("Nghỉ 1 buổi cần chọn đúng một buổi học");
            if (ids.Count == 0) throw ApiException.BadRequest("Vui lòng chọn ít nhất một buổi học");

            var buois = await db.BuoiHocs.AsNoTracking().Where(b => ids.Contains(b.Id)).ToListAsync();
            if (buois.Count != ids.Count || buois.Any(b => b.LopHocId != lopId))
                throw ApiException.BadRequest("Buổi học không thuộc lớp đã chọn");
            var rows = await NguoiDayTheoBuoi(ids);
            foreach (var b in buois.OrderBy(b => b.NgayGio))
            {
                if (b.NgayGio <= now) throw ApiException.BadRequest($"Buổi {NgayGio(b.NgayGio)} đã diễn ra");
                if (b.TrangThai == BuoiStatus.Huy) throw ApiException.BadRequest($"Buổi {NgayGio(b.NgayGio)} đã bị hủy");
                if (b.TrangThai == BuoiStatus.DaDay) throw ApiException.BadRequest($"Buổi {NgayGio(b.NgayGio)} đã được ghi nhận là đã dạy");
                if (b.GiaoVienThayId != uid && !NguoiDay(b, lop, rows).Contains(uid))
                    throw ApiException.BadRequest($"Bạn không dạy buổi {NgayGio(b.NgayGio)}");
            }
            var trung = await BuoiDaCoDon(uid, ids);
            if (trung.Count > 0)
            {
                var b = buois.Where(x => trung.Contains(x.Id)).MinBy(x => x.NgayGio)!;
                throw ApiException.BadRequest($"Buổi {NgayGio(b.NgayGio)} đã có trong đơn xin nghỉ khác của bạn");
            }
            don.Buois = ids.Select(id => new DonXinNghiGvBuoi { DonId = don.Id, BuoiHocId = id }).ToList();
            buoiDau = buois.Min(b => b.NgayGio);
        }

        // Gửi chưa đủ 48 giờ trước buổi nghỉ đầu tiên: phải đồng ý chịu phạt mới gửi được.
        if (buoiDau is { } dau && dau - now < TimeSpan.FromHours(QuyDinhNghiGv.SoGioBaoTruoc))
        {
            if (!input.ChapNhanPhat)
                throw ApiException.Conflict(
                    $"Buổi nghỉ đầu tiên ({NgayGio(dau)}) còn chưa đến {QuyDinhNghiGv.SoGioBaoTruoc} giờ nữa. " +
                    $"Theo quy định xin nghỉ, bạn sẽ bị phạt {Tien(QuyDinhNghiGv.TienPhatNopMuon)} nếu đơn được duyệt.");
            don.NopMuon = true;
            don.TienPhat = QuyDinhNghiGv.TienPhatNopMuon;
        }

        db.DonXinNghiGvs.Add(don);
        await db.Luu(_ => ApiException.ServerError("Không gửi được đơn xin nghỉ"));
        db.ChangeTracker.Clear();

        var dto = await LayDto(don.Id);
        await BaoNguoiDuyet(dto, lop);
        return dto;
    }

    /// <summary>Người gửi tự hủy đơn khi còn chờ duyệt.</summary>
    public async Task<DonNghiGv> Huy(NguoiDung user, Guid id)
    {
        var uid = user.Id;
        var now = Vn.Now;
        // Huỷ và dòng nhật ký cùng một transaction: không có chuyện huỷ xong mà thiếu nhật ký.
        await using var tx = await db.Database.BeginTransactionAsync();
        var soDong = await db.DonXinNghiGvs.Where(d => d.Id == id && d.NguoiDungId == uid && d.TrangThai == DonNghiGvStatus.ChoDuyet)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.TrangThai, DonNghiGvStatus.DaHuy).SetProperty(d => d.UpdatedAt, now));
        if (soDong == 0)
        {
            if (!await db.DonXinNghiGvs.AnyAsync(d => d.Id == id && d.NguoiDungId == uid)) throw ApiException.NotFound(KhongThay);
            throw ApiException.BadRequest("Chỉ hủy được đơn đang chờ duyệt");
        }
        db.ThemNhatKy(HanhDongNhatKy.Sua, "don_xin_nghi_gv", id, null, new System.Text.Json.Nodes.JsonObject
        {
            ["trang_thai"] = new System.Text.Json.Nodes.JsonArray(DonNghiGvStatus.ChoDuyet, DonNghiGvStatus.DaHuy),
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return await LayDto(id);
    }

    // ───────────────────────── Duyệt ─────────────────────────

    /// <summary>Admin duyệt mọi đơn; Quản lý chỉ đơn của lớp mình quản lý và không phải đơn của chính mình.</summary>
    private async Task KiemTraDuyet(DonXinNghiGv don, NguoiDung user)
    {
        if (user.CoVaiTro(Roles.Admin)) return;
        if (!user.CoVaiTro(Roles.QuanLy) || don.NguoiDungId == user.Id)
            throw ApiException.Forbidden("Bạn không có quyền duyệt đơn xin nghỉ này");
        if (!await db.LopHocs.AnyAsync(l => l.Id == don.LopHocId && l.QuanLyId == user.Id))
            throw ApiException.Forbidden("Bạn không phụ trách lớp này");
    }

    private async Task<DonXinNghiGv> LayDonDeDuyet(Guid id, NguoiDung user)
    {
        var don = await db.DonXinNghiGvs.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id) ?? throw ApiException.NotFound(KhongThay);
        await KiemTraDuyet(don, user);
        return don;
    }

    /// <summary>
    /// Giáo viên/trợ giảng đang hoạt động (trừ người xin nghỉ) kèm số buổi của đơn bị trùng giờ với buổi họ đang dạy.
    /// Nghỉ hẳn lớp: xét các buổi người xin nghỉ đang dạy từ ngày nghỉ, tối đa 8 tuần.
    /// </summary>
    public async Task<List<GiaoVienRanh>> GiaoVienRanh(NguoiDung user, Guid id)
    {
        var don = await LayDonDeDuyet(id, user);
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstAsync(l => l.Id == don.LopHocId);

        List<BuoiHoc> dich;
        if (don.Loai == LoaiDonNghiGv.NghiLop)
        {
            var tu = new[] { don.TuNgay ?? Vn.Now, Vn.Now }.Max();
            var den = tu.AddDays(SoNgayXetTrung);
            dich = (await BuoiCuaNguoi(lop, don.NguoiDungId, tu)).Where(b => b.NgayGio < den).ToList();
        }
        else
        {
            var ids = await db.DonXinNghiGvBuois.AsNoTracking().Where(x => x.DonId == id).Select(x => x.BuoiHocId).ToListAsync();
            dich = await db.BuoiHocs.AsNoTracking().Where(b => ids.Contains(b.Id) && b.TrangThai != BuoiStatus.Huy).ToListAsync();
        }

        var ungVien = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros)
            .Where(u => u.Id != don.NguoiDungId && u.TrangThai == UserStatus.Active
                && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang))
            .OrderBy(u => u.HoTen).ToListAsync();

        var trung = new Dictionary<Guid, HashSet<Guid>>();
        if (dich.Count > 0)
        {
            var dichIds = dich.Select(b => b.Id).ToHashSet();
            var tuMin = dich.Min(b => b.NgayGio).AddDays(-1);
            var denMax = dich.Max(b => b.NgayGio).AddDays(1);
            var khac = await db.BuoiHocs.AsNoTracking()
                .Where(b => b.NgayGio >= tuMin && b.NgayGio <= denMax && b.TrangThai != BuoiStatus.Huy && !dichIds.Contains(b.Id))
                .ToListAsync();
            var lopKhacIds = khac.Select(b => b.LopHocId).Distinct().ToList();
            var lopKhac = await db.LopHocs.AsNoTracking().Where(l => lopKhacIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
            var rows = await NguoiDayTheoBuoi(khac.Select(b => b.Id).ToList());

            static DateTimeOffset Het(BuoiHoc b) => b.NgayGio.AddMinutes(b.ThoiLuong ?? 90);
            foreach (var s in khac)
            {
                if (!lopKhac.TryGetValue(s.LopHocId, out var l)) continue;
                var bi = dich.Where(t => s.NgayGio < Het(t) && t.NgayGio < Het(s)).ToList();
                if (bi.Count == 0) continue;
                foreach (var n in NguoiDay(s, l, rows))
                {
                    if (!trung.TryGetValue(n, out var set)) trung[n] = set = [];
                    foreach (var t in bi) set.Add(t.Id);
                }
            }
        }

        return ungVien.Select(u => new GiaoVienRanh
        {
            Id = u.Id, HoTen = u.HoTen,
            VaiTros = (u.VaiTros ?? []).Select(v => v.Ma).Where(m => m is Roles.GiaoVien or Roles.TroGiang).ToList(),
            SoBuoiTrung = trung.GetValueOrDefault(u.Id)?.Count ?? 0,
        }).OrderBy(x => x.SoBuoiTrung).ThenBy(x => x.HoTen).ToList();
    }

    public async Task<DonNghiGv> Duyet(NguoiDung user, Guid id, DuyetDonNghiGvInput input)
    {
        var don = await LayDonDeDuyet(id, user);
        if (don.TrangThai != DonNghiGvStatus.ChoDuyet) throw ApiException.BadRequest("Đơn xin nghỉ đã được xử lý");
        var dongY = input.DongY!.Value;
        var ghiChu = string.IsNullOrWhiteSpace(input.GhiChu) ? null : input.GhiChu.Trim();

        Guid? thay = null;
        if (dongY)
        {
            if (!string.IsNullOrWhiteSpace(input.GiaoVienThayId))
            {
                if (!Guid.TryParse(input.GiaoVienThayId, out var g)) throw ApiException.BadRequest("Người dạy thay không hợp lệ");
                if (g == don.NguoiDungId) throw ApiException.BadRequest("Người dạy thay phải khác người xin nghỉ");
                if (!await db.NguoiDungs.AnyAsync(u => u.Id == g && u.TrangThai == UserStatus.Active
                        && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)))
                    throw ApiException.BadRequest("Người dạy thay phải là giáo viên hoặc trợ giảng đang hoạt động");
                thay = g;
            }
            if (don.Loai == LoaiDonNghiGv.NghiLop && thay is null)
                throw ApiException.BadRequest("Nghỉ hẳn lớp cần chọn người phụ trách thay");
        }

        var uid = user.Id;
        var now = Vn.Now;
        var trangThai = dongY ? DonNghiGvStatus.DaDuyet : DonNghiGvStatus.TuChoi;
        var buoiDuocThay = new List<BuoiHoc>();
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            // Cập nhật có điều kiện: hai người duyệt cùng lúc thì chỉ một người thành công.
            var soDong = await db.DonXinNghiGvs.Where(d => d.Id == id && d.TrangThai == DonNghiGvStatus.ChoDuyet).ExecuteUpdateAsync(s => s
                .SetProperty(d => d.TrangThai, trangThai)
                .SetProperty(d => d.NguoiDuyetId, (Guid?)uid)
                .SetProperty(d => d.NgayDuyet, (DateTimeOffset?)now)
                .SetProperty(d => d.GhiChuDuyet, ghiChu)
                .SetProperty(d => d.GiaoVienThayId, thay)
                .SetProperty(d => d.UpdatedAt, now));
            if (soDong == 0) throw ApiException.BadRequest("Đơn xin nghỉ đã được xử lý");
            // Cập nhật có điều kiện không qua change tracker: ghi nhật ký tay.
            db.ThemNhatKy(HanhDongNhatKy.Sua, "don_xin_nghi_gv", id, null, new System.Text.Json.Nodes.JsonObject
            {
                ["trang_thai"] = new System.Text.Json.Nodes.JsonArray(DonNghiGvStatus.ChoDuyet, trangThai),
                ["ghi_chu_duyet"] = new System.Text.Json.Nodes.JsonArray(null, ghiChu),
                ["giao_vien_thay_id"] = new System.Text.Json.Nodes.JsonArray(null, thay?.ToString()),
            });

            if (dongY)
            {
                var lop = await db.LopHocs.FirstOrDefaultAsync(l => l.Id == don.LopHocId)
                    ?? throw ApiException.BadRequest("Lớp học không còn tồn tại");
                if (don.Loai == LoaiDonNghiGv.NghiLop) await ApNghiLop(don, lop, thay!.Value);
                else buoiDuocThay = await ApNghiBuoi(don, lop, thay);
                if (don.NopMuon) await GhiPhatNopMuon(don, lop, uid);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            log.LogError(e, "Không duyệt được đơn xin nghỉ {Id}", id);
            throw ApiException.ServerError("Không xử lý được đơn xin nghỉ");
        }
        finally
        {
            db.ChangeTracker.Clear();
        }

        if (dongY) await TinhLaiTruLuong(don);
        var dto = await LayDto(id);
        await BaoKetQua(dto, dongY, buoiDuocThay);
        return dto;
    }

    /// <summary>
    /// Duyệt đơn đổi người hưởng lương của buổi (dạy thay, đổi danh sách người dạy, đổi GV lớp): tính lại khoản trừ vào muộn
    /// để khoản đi theo người được trả lương (tru-luong-gv.md §4). Lỗi chỉ ghi log (đơn đã duyệt xong).
    /// </summary>
    private async Task TinhLaiTruLuong(DonXinNghiGv don)
    {
        try
        {
            if (don.Loai == LoaiDonNghiGv.NghiLop) await gvVaoLop.TinhLaiLop(don.LopHocId);
            else await gvVaoLop.TinhLaiCacBuoi(await db.DonXinNghiGvBuois.AsNoTracking().Where(x => x.DonId == don.Id)
                .Select(x => x.BuoiHocId).ToListAsync());
        }
        catch (Exception e) when (DbLoi.LaLoiDb(e))
        {
            log.LogError(e, "Không tính lại được khoản trừ lương sau khi duyệt đơn {Id}", don.Id);
            db.ChangeTracker.Clear();
        }
    }

    /// <summary>Đơn gửi muộn được duyệt: ghi một lỗi giám sát kèm tiền phạt, tính vào tháng gửi đơn.</summary>
    private async Task GhiPhatNopMuon(DonXinNghiGv don, LopHoc lop, Guid nguoiGhi)
    {
        var buoiDau = await db.DonXinNghiGvBuois.AsNoTracking().Where(x => x.DonId == don.Id)
            .Join(db.BuoiHocs, x => x.BuoiHocId, b => b.Id, (x, b) => b)
            .OrderBy(b => b.NgayGio).Select(b => (Guid?)b.Id).FirstOrDefaultAsync();
        db.LoiGiamSats.Add(new LoiGiamSat
        {
            NguoiDungId = don.NguoiDungId, Ngay = don.CreatedAt, LopHocId = lop.Id, TenLop = lop.Ten, BuoiHocId = buoiDau,
            NoiDung = $"Xin nghỉ muộn (gửi đơn chưa đủ {QuyDinhNghiGv.SoGioBaoTruoc} giờ trước buổi nghỉ)",
            TienPhat = don.TienPhat, NguoiGhiId = nguoiGhi,
        });
    }

    /// <summary>
    /// Nghỉ một/nhiều buổi. Có người thay: danh sách người dạy = người dạy hiệu lực trừ người xin nghỉ cộng người thay,
    /// tình trạng "thay đổi GV"; nếu người xin nghỉ là GV chính của buổi thì người thay thành GV dạy thay.
    /// Không có người thay: GV chính nghỉ (hoặc không còn ai dạy) thì hủy buổi; trợ giảng nghỉ thì chỉ bỏ khỏi danh sách người dạy.
    /// Buổi đã hủy/đã dạy, hoặc người xin nghỉ không còn dạy buổi đó, giữ nguyên. Trả về các buổi người thay nhận dạy.
    /// </summary>
    private async Task<List<BuoiHoc>> ApNghiBuoi(DonXinNghiGv don, LopHoc lop, Guid? thay)
    {
        var req = don.NguoiDungId;
        var ids = await db.DonXinNghiGvBuois.Where(x => x.DonId == don.Id).Select(x => x.BuoiHocId).ToListAsync();
        var buois = await db.BuoiHocs.Where(b => ids.Contains(b.Id)).ToListAsync();
        var rows = await db.BuoiHocGiaoViens.Where(x => ids.Contains(x.BuoiHocId)).ToListAsync();
        var nhan = new List<BuoiHoc>();

        foreach (var b in buois)
        {
            if (b.TrangThai is BuoiStatus.Huy or BuoiStatus.DaDay) continue;
            var rb = rows.Where(x => x.BuoiHocId == b.Id).ToList();
            var nguoiDay = rb.Count > 0
                ? rb.Select(x => x.NguoiDungId).Distinct().ToList()
                : new[] { b.GiaoVienThayId ?? lop.GiaoVienId, lop.TroGiangId }.OfType<Guid>().Distinct().ToList();
            if (!nguoiDay.Contains(req)) continue;
            var laChinh = (b.GiaoVienThayId ?? lop.GiaoVienId) == req;
            var conLai = nguoiDay.Where(x => x != req).ToList();

            if (thay is { } t)
            {
                DatNguoiDay(b.Id, rb, conLai.Append(t).Distinct().ToList());
                if (laChinh) b.GiaoVienThayId = t;
                b.TinhTrang = TinhTrangBuoi.ThayDoiGv;
                nhan.Add(b);
            }
            else if (laChinh || conLai.Count == 0)
            {
                b.TrangThai = BuoiStatus.Huy;
                b.TinhTrang = TinhTrangBuoi.Nghi1Buoi;
                b.LyDoNghi = LyDoNghiBuoi.Nghi1Buoi;
            }
            else
            {
                DatNguoiDay(b.Id, rb, conLai);
            }
            b.UpdatedAt = Vn.Now;
        }
        return nhan;
    }

    /// <summary>Đưa danh sách người dạy của buổi về đúng <paramref name="moi"/> (xóa mềm dòng thừa, thêm dòng thiếu).</summary>
    private void DatNguoiDay(Guid buoiId, List<BuoiHocGiaoVien> cu, List<Guid> moi)
    {
        db.BuoiHocGiaoViens.RemoveRange(cu.Where(x => !moi.Contains(x.NguoiDungId)));
        foreach (var id in moi.Where(id => cu.All(x => x.NguoiDungId != id)))
            db.BuoiHocGiaoViens.Add(new BuoiHocGiaoVien { BuoiHocId = buoiId, NguoiDungId = id });
    }

    /// <summary>
    /// Nghỉ hẳn lớp: người thay thành GV/trợ giảng của lớp (theo vai người xin nghỉ đang giữ); các buổi chưa hủy/chưa dạy
    /// từ ngày nghỉ có người xin nghỉ trong danh sách người dạy hoặc là GV dạy thay thì đổi sang người thay.
    /// Buổi theo người dạy mặc định của lớp tự đi theo lớp.
    /// </summary>
    private async Task ApNghiLop(DonXinNghiGv don, LopHoc lop, Guid thay)
    {
        var req = don.NguoiDungId;
        if (lop.GiaoVienId == req) lop.GiaoVienId = thay;
        if (lop.TroGiangId == req) lop.TroGiangId = thay;

        var tu = don.TuNgay ?? Vn.DauNgay(Vn.Now);
        var buois = await db.BuoiHocs
            .Where(b => b.LopHocId == lop.Id && b.NgayGio >= tu && b.TrangThai != BuoiStatus.Huy && b.TrangThai != BuoiStatus.DaDay)
            .ToListAsync();
        var ids = buois.Select(b => b.Id).ToList();
        var rows = await db.BuoiHocGiaoViens.Where(x => ids.Contains(x.BuoiHocId)).ToListAsync();
        foreach (var b in buois)
        {
            var rb = rows.Where(x => x.BuoiHocId == b.Id).ToList();
            var doi = false;
            if (rb.Any(x => x.NguoiDungId == req))
            {
                DatNguoiDay(b.Id, rb, rb.Select(x => x.NguoiDungId == req ? thay : x.NguoiDungId).Distinct().ToList());
                doi = true;
            }
            if (b.GiaoVienThayId == req)
            {
                b.GiaoVienThayId = thay;
                doi = true;
            }
            if (doi) b.UpdatedAt = Vn.Now;
        }
    }

    // ───────────────────────── Thông báo ─────────────────────────

    private static string MoTa(DonNghiGv d) => d.Loai switch
    {
        LoaiDonNghiGv.NghiLop => d.TuNgay is { } t ? $"hẳn từ ngày {Ngay(t)}" : "hẳn",
        _ when d.Buois.Count == 1 => $"buổi {NgayGio(d.Buois[0].NgayGio)}",
        _ => $"{d.Buois.Count} buổi ({string.Join(", ", d.Buois.Select(b => NgayGio(b.NgayGio)))})",
    };

    private async Task GuiAnToan(Guid nguoiNhan, string tieuDe, string noiDung, Guid donId)
    {
        try
        {
            await thongBao.Gui(nguoiNhan, LoaiThongBao.Lich, tieuDe, noiDung,
                new Dictionary<string, object?> { ["loai"] = "don_nghi_gv", ["don_id"] = donId });
        }
        catch (DbUpdateException e)
        {
            log.LogWarning(e, "Không gửi được thông báo đơn xin nghỉ {Id} tới {User}", donId, nguoiNhan);
        }
    }

    /// <summary>Báo Quản lý của lớp và mọi Admin đang hoạt động; ngoài transaction tạo đơn.</summary>
    private async Task BaoNguoiDuyet(DonNghiGv d, LopHoc lop)
    {
        var nhan = await db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.Admin))
            .Select(u => u.Id).ToListAsync();
        if (lop.QuanLyId is { } ql) nhan.Add(ql);
        var muon = d.NopMuon ? $" (gửi muộn, phạt {Tien(d.TienPhat)} nếu duyệt)" : "";
        var noiDung = $"{d.TenGiaoVien} xin nghỉ {MoTa(d)} lớp {d.TenLop}{muon}. Lý do: {d.LyDo}";
        foreach (var id in nhan.Distinct().Where(id => id != d.NguoiDungId))
            await GuiAnToan(id, "Đơn xin nghỉ của giáo viên", noiDung, d.Id);
    }

    /// <summary>Báo người xin nghỉ kết quả, và báo người thay các buổi/lớp được giao.</summary>
    private async Task BaoKetQua(DonNghiGv d, bool dongY, List<BuoiHoc> buoiDuocThay)
    {
        var ghiChu = string.IsNullOrEmpty(d.GhiChuDuyet) ? "" : $" Ghi chú: {d.GhiChuDuyet}";
        string ketQua;
        if (!dongY) ketQua = "không được chấp nhận.";
        else if (d.TenGiaoVienThay is { } tenThay) ketQua = $"đã được duyệt, người thay: {tenThay}.";
        else ketQua = "đã được duyệt, buổi học không có người dạy thay được hủy.";
        await GuiAnToan(d.NguoiDungId, dongY ? "Đơn xin nghỉ đã được duyệt" : "Đơn xin nghỉ bị từ chối",
            $"Đơn xin nghỉ {MoTa(d)} lớp {d.TenLop} {ketQua}{(dongY && d.NopMuon ? $" Bạn bị phạt {Tien(d.TienPhat)} do xin nghỉ muộn." : "")}{ghiChu}", d.Id);

        if (!dongY || d.GiaoVienThayId is not { } thay) return;
        if (d.Loai == LoaiDonNghiGv.NghiLop)
        {
            await GuiAnToan(thay, "Phân công phụ trách lớp",
                $"Bạn được phân công phụ trách lớp {d.TenLop} thay {d.TenGiaoVien}{(d.TuNgay is { } t ? $" từ ngày {Ngay(t)}" : "")}.", d.Id);
        }
        else if (buoiDuocThay.Count > 0)
        {
            var ds = string.Join(", ", buoiDuocThay.OrderBy(b => b.NgayGio).Select(b => NgayGio(b.NgayGio)));
            await GuiAnToan(thay, "Phân công dạy thay",
                $"Bạn được phân công dạy thay {d.TenGiaoVien} lớp {d.TenLop}: {buoiDuocThay.Count} buổi ({ds}).", d.Id);
        }
    }
}
