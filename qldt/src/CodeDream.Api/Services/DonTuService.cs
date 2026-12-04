using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Đơn từ chung của nhân sự (Hành chính, vận hành → Đơn từ): nghỉ nhân sự, đi muộn/về sớm, tạm ứng lương, mua sắm, khác.
/// Nhân sự thấy đơn của mình; Admin/Quản lý thấy tất cả và duyệt (Quản lý không tự duyệt đơn của mình).
/// Duyệt tạm ứng chỉ ghi nhận, KHÔNG đổi lương.
/// </summary>
public class DonTuService(AppDb db, ThongBaoService? thongBao = null, ILogger<DonTuService>? log = null)
{
    private const string KhongThay = "Không tìm thấy đơn";

    /// <summary>Nhân sự nội bộ: có ít nhất một vai trò không phải phụ huynh/học sinh.</summary>
    public static bool LaNhanSu(NguoiDung u) => u.VaiTros?.Any(v => v.Ma is not (Roles.PhuHuynh or Roles.HocSinh)) == true;

    public static bool LaNguoiDuyet(NguoiDung u) => u.CoVaiTro(Roles.Admin) || u.CoVaiTro(Roles.QuanLy);

    private static void KiemNhanSu(NguoiDung u)
    {
        if (!LaNhanSu(u)) throw ApiException.Forbidden("Chỉ nhân sự mới dùng được đơn từ");
    }

    /// <summary>Admin duyệt mọi đơn (trừ tạm ứng, mua sắm của chính mình); Quản lý duyệt đơn của người khác.</summary>
    public static bool DuocDuyet(NguoiDung u, DonTu d) =>
        LoaiDonTu.DuocDuyet(u.CoVaiTro(Roles.Admin), u.CoVaiTro(Roles.QuanLy), d.NguoiTaoId == u.Id, d.Loai);

    // ───────────────────────── Danh sách ─────────────────────────

    /// <param name="cuaToi">Người duyệt chỉ xem đơn của mình; người thường luôn chỉ thấy đơn của mình.</param>
    public async Task<List<DonTuItem>> DanhSach(NguoiDung user, string loai, string trangThai, bool cuaToi)
    {
        KiemNhanSu(user);
        var q = db.DonTus.AsNoTracking();
        if (cuaToi || !LaNguoiDuyet(user)) q = q.Where(d => d.NguoiTaoId == user.Id);
        if (loai != "")
        {
            if (!LoaiDonTu.HopLe(loai)) throw ApiException.BadRequest("Loại đơn không hợp lệ");
            q = q.Where(d => d.Loai == loai);
        }
        if (trangThai != "")
        {
            if (!DonNghiGvStatus.HopLe(trangThai)) throw ApiException.BadRequest("Trạng thái không hợp lệ");
            q = q.Where(d => d.TrangThai == trangThai);
        }
        var ds = await q.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id).Take(500).ToListAsync();
        return await Xuat(ds);
    }

    /// <summary>Nhân sự đang hoạt động (để chọn người bàn giao / người được giao việc).</summary>
    public async Task<List<NhanSuNgan>> NhanSu(NguoiDung user)
    {
        KiemNhanSu(user);
        return await db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma != Roles.PhuHuynh && v.Ma != Roles.HocSinh))
            .OrderBy(u => u.HoTen)
            .Select(u => new NhanSuNgan { Id = u.Id, HoTen = u.HoTen })
            .ToListAsync();
    }

    // ───────────────────────── Tạo / huỷ ─────────────────────────

    public async Task<DonTuItem> Tao(NguoiDung user, TaoDonTuInput input)
    {
        KiemNhanSu(user);
        var don = ChuanHoa(input);
        don.NguoiTaoId = user.Id;
        if (don.NguoiBanGiaoId is { } bg)
        {
            if (bg == user.Id) throw ApiException.BadRequest("Người nhận bàn giao phải là người khác");
            if (!await db.NguoiDungs.AnyAsync(u => u.Id == bg && u.TrangThai == UserStatus.Active
                    && u.VaiTros!.Any(v => v.Ma != Roles.PhuHuynh && v.Ma != Roles.HocSinh)))
                throw ApiException.BadRequest("Người nhận bàn giao phải là nhân sự đang làm việc");
        }
        db.DonTus.Add(don);
        await db.Luu(_ => ApiException.ServerError("Không gửi được đơn"));
        var dto = (await Xuat([don]))[0];
        await BaoNguoiDuyet(dto);
        return dto;
    }

    /// <summary>Kiểm tra và chuẩn hoá dữ liệu theo loại đơn; bỏ các trường không thuộc loại đó.</summary>
    public static DonTu ChuanHoa(TaoDonTuInput input)
    {
        var loai = input.Loai?.Trim() ?? "";
        if (!LoaiDonTu.HopLe(loai)) throw ApiException.BadRequest("Loại đơn không hợp lệ");
        var lyDo = input.LyDo?.Trim() ?? "";
        if (lyDo.Length > 2000) throw ApiException.BadRequest("Lý do / nội dung tối đa 2000 ký tự");
        var ghiChu = string.IsNullOrWhiteSpace(input.GhiChu) ? null : input.GhiChu.Trim();
        if (ghiChu?.Length > 2000) throw ApiException.BadRequest("Ghi chú tối đa 2000 ký tự");
        var d = new DonTu { Loai = loai, LyDo = lyDo, TrangThai = DonNghiGvStatus.ChoDuyet };

        switch (loai)
        {
            case LoaiDonTu.NghiNhanSu:
                if (input.TuNgay is not { } tu) throw ApiException.BadRequest("Vui lòng chọn ngày bắt đầu nghỉ");
                var den = input.DenNgay ?? tu;
                if (den < tu) throw ApiException.BadRequest("Ngày kết thúc phải sau ngày bắt đầu");
                if ((den.DayNumber - tu.DayNumber) > 365) throw ApiException.BadRequest("Khoảng nghỉ tối đa 1 năm");
                var nua = string.IsNullOrWhiteSpace(input.NuaNgay) ? NuaNgayNghi.CaNgay : input.NuaNgay.Trim();
                if (!NuaNgayNghi.HopLe(nua)) throw ApiException.BadRequest("Buổi nghỉ không hợp lệ");
                if (nua != NuaNgayNghi.CaNgay && den != tu) throw ApiException.BadRequest("Nghỉ nửa ngày chỉ áp dụng cho một ngày");
                var loaiNghi = input.LoaiNghi?.Trim() ?? "";
                if (!LoaiNghiNhanSu.HopLe(loaiNghi)) throw ApiException.BadRequest("Vui lòng chọn loại nghỉ");
                if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
                (d.TuNgay, d.DenNgay, d.NuaNgay, d.LoaiNghi) = (tu, den, nua, loaiNghi);
                if (!string.IsNullOrWhiteSpace(input.NguoiBanGiaoId))
                    d.NguoiBanGiaoId = Guid.TryParse(input.NguoiBanGiaoId, out var bg) ? bg : throw ApiException.BadRequest("Người nhận bàn giao không hợp lệ");
                d.GhiChu = ghiChu;
                break;

            case LoaiDonTu.MuonSom:
                if (input.TuNgay is not { } ngay) throw ApiException.BadRequest("Vui lòng chọn ngày");
                var kieu = input.KieuGio?.Trim() ?? "";
                if (!KieuMuonSom.HopLe(kieu)) throw ApiException.BadRequest("Vui lòng chọn đi muộn hay về sớm");
                if (!TimeOnly.TryParseExact(input.Gio?.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gio))
                    throw ApiException.BadRequest("Giờ không hợp lệ (HH:mm)");
                if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
                (d.TuNgay, d.DenNgay, d.KieuGio, d.Gio) = (ngay, ngay, kieu, gio.ToString("HH:mm", CultureInfo.InvariantCulture));
                break;

            case LoaiDonTu.TamUng:
                d.SoTien = SoTienDuong(input.SoTien, "Vui lòng nhập số tiền tạm ứng");
                d.Thang = TraLuongService.ChuanThang(input.Thang);
                if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
                break;

            case LoaiDonTu.MuaSam:
                var noiDung = input.TieuDe?.Trim() ?? "";
                if (noiDung == "") throw ApiException.BadRequest("Vui lòng nhập nội dung đề xuất");
                if (noiDung.Length > 255) throw ApiException.BadRequest("Nội dung tối đa 255 ký tự");
                d.TieuDe = noiDung;
                d.SoTien = SoTienDuong(input.SoTien, "Vui lòng nhập số tiền dự kiến");
                if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập lý do");
                d.GhiChu = ghiChu;
                break;

            default: // Khac
                var tieuDe = input.TieuDe?.Trim() ?? "";
                if (tieuDe == "") throw ApiException.BadRequest("Vui lòng nhập tiêu đề");
                if (tieuDe.Length > 255) throw ApiException.BadRequest("Tiêu đề tối đa 255 ký tự");
                if (lyDo == "") throw ApiException.BadRequest("Vui lòng nhập nội dung");
                d.TieuDe = tieuDe;
                break;
        }
        return d;
    }

    private static decimal SoTienDuong(decimal? v, string thieu)
    {
        if (v is not { } st || st <= 0) throw ApiException.BadRequest(thieu);
        st = decimal.Round(st, 0, MidpointRounding.AwayFromZero);
        DbExtensions.KiemTraTien(st);
        return st;
    }

    /// <summary>Người tạo tự huỷ đơn khi còn chờ duyệt.</summary>
    public async Task<DonTuItem> Huy(NguoiDung user, Guid id)
    {
        var don = await db.DonTus.FirstOrDefaultAsync(d => d.Id == id && d.NguoiTaoId == user.Id) ?? throw ApiException.NotFound(KhongThay);
        ChuyenTrangThai(don, DonNghiGvStatus.DaHuy);
        await db.Luu(ApiException.BadRequest);
        return (await Xuat([don]))[0];
    }

    // ───────────────────────── Duyệt ─────────────────────────

    public async Task<DonTuItem> Duyet(NguoiDung user, Guid id, DuyetDonTuInput input)
    {
        if (input.DongY is not { } dongY) throw ApiException.BadRequest("Thiếu kết quả duyệt");
        var don = await db.DonTus.FirstOrDefaultAsync(d => d.Id == id) ?? throw ApiException.NotFound(KhongThay);
        if (!DuocDuyet(user, don)) throw ApiException.Forbidden("Bạn không có quyền duyệt đơn này");
        var ghiChu = string.IsNullOrWhiteSpace(input.GhiChu) ? null : input.GhiChu.Trim();
        if (!dongY && ghiChu is null) throw ApiException.BadRequest("Vui lòng nhập lý do từ chối");
        if (ghiChu?.Length > 1000) throw ApiException.BadRequest("Ghi chú tối đa 1000 ký tự");

        ChuyenTrangThai(don, dongY ? DonNghiGvStatus.DaDuyet : DonNghiGvStatus.TuChoi);
        don.NguoiDuyetId = user.Id;
        don.NgayDuyet = Vn.Now;
        don.GhiChuDuyet = ghiChu;
        await db.Luu(ApiException.BadRequest);
        var dto = (await Xuat([don]))[0];
        await BaoKetQua(dto, dongY);
        return dto;
    }

    /// <summary>Máy trạng thái: chỉ đơn chờ duyệt mới được duyệt / từ chối / huỷ.</summary>
    public static void ChuyenTrangThai(DonTu don, string moi)
    {
        if (don.TrangThai != DonNghiGvStatus.ChoDuyet)
            throw ApiException.BadRequest(moi == DonNghiGvStatus.DaHuy ? "Chỉ hủy được đơn đang chờ duyệt" : "Đơn này đã được xử lý");
        if (moi is not (DonNghiGvStatus.DaDuyet or DonNghiGvStatus.TuChoi or DonNghiGvStatus.DaHuy))
            throw ApiException.BadRequest("Trạng thái không hợp lệ");
        don.TrangThai = moi;
    }

    // ───────────────────────── Xuất DTO ─────────────────────────

    private static string Ngay(DateOnly d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string Tien(decimal v) => v.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.') + "đ";

    public static string MoTa(DonTu d) => d.Loai switch
    {
        LoaiDonTu.NghiNhanSu => $"{LoaiNghiNhanSu.Ten(d.LoaiNghi)}: " +
            (d.TuNgay == d.DenNgay || d.DenNgay is null
                ? $"{Ngay(d.TuNgay!.Value)}{(d.NuaNgay is NuaNgayNghi.Sang or NuaNgayNghi.Chieu ? $" ({NuaNgayNghi.Ten(d.NuaNgay).ToLowerInvariant()})" : "")}"
                : $"{Ngay(d.TuNgay!.Value)} – {Ngay(d.DenNgay.Value)} ({d.DenNgay.Value.DayNumber - d.TuNgay.Value.DayNumber + 1} ngày)"),
        LoaiDonTu.MuonSom => $"{KieuMuonSom.Ten(d.KieuGio)} {d.Gio} ngày {(d.TuNgay is { } n ? Ngay(n) : "")}",
        LoaiDonTu.TamUng => $"Tạm ứng {Tien(d.SoTien ?? 0)} lương tháng {(d.Thang is { Length: 7 } t ? $"{t[5..]}/{t[..4]}" : d.Thang)}",
        LoaiDonTu.MuaSam => $"{d.TieuDe} · dự kiến {Tien(d.SoTien ?? 0)}",
        _ => d.TieuDe ?? "",
    };

    private async Task<List<DonTuItem>> Xuat(List<DonTu> ds)
    {
        if (ds.Count == 0) return [];
        var ids = ds.Select(d => d.NguoiTaoId)
            .Concat(ds.Select(d => d.NguoiDuyetId).OfType<Guid>())
            .Concat(ds.Select(d => d.NguoiBanGiaoId).OfType<Guid>()).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return ds.Select(d => new DonTuItem
        {
            Id = d.Id, Loai = d.Loai, TenLoai = LoaiDonTu.Ten(d.Loai), NguoiTaoId = d.NguoiTaoId,
            TenNguoiTao = ten.GetValueOrDefault(d.NguoiTaoId) ?? "", TrangThai = d.TrangThai, TieuDe = d.TieuDe, LyDo = d.LyDo,
            TuNgay = d.TuNgay, DenNgay = d.DenNgay, NuaNgay = d.NuaNgay, LoaiNghi = d.LoaiNghi, KieuGio = d.KieuGio, Gio = d.Gio,
            SoTien = d.SoTien, Thang = d.Thang, NguoiBanGiaoId = d.NguoiBanGiaoId,
            TenNguoiBanGiao = d.NguoiBanGiaoId is { } bg ? ten.GetValueOrDefault(bg) : null, GhiChu = d.GhiChu,
            NguoiDuyetId = d.NguoiDuyetId, TenNguoiDuyet = d.NguoiDuyetId is { } nd ? ten.GetValueOrDefault(nd) : null,
            NgayDuyet = d.NgayDuyet, GhiChuDuyet = d.GhiChuDuyet, MoTa = MoTa(d), CreatedAt = d.CreatedAt,
        }).ToList();
    }

    // ───────────────────────── Thông báo ─────────────────────────

    private async Task GuiAnToan(Guid nguoiNhan, string tieuDe, string noiDung, Guid donId)
    {
        if (thongBao is null) return;
        try
        {
            await thongBao.Gui(nguoiNhan, LoaiThongBao.Chung, tieuDe, noiDung,
                new Dictionary<string, object?> { ["loai"] = "don_tu", ["don_id"] = donId });
        }
        catch (DbUpdateException e)
        {
            log?.LogWarning(e, "Không gửi được thông báo đơn từ {Id} tới {User}", donId, nguoiNhan);
        }
    }

    /// <summary>Báo mọi Admin và Quản lý đang hoạt động (trừ người tạo).</summary>
    private async Task BaoNguoiDuyet(DonTuItem d)
    {
        var nhan = await db.NguoiDungs.AsNoTracking()
            .Where(u => u.TrangThai == UserStatus.Active && u.Id != d.NguoiTaoId
                && u.VaiTros!.Any(v => v.Ma == Roles.Admin || v.Ma == Roles.QuanLy))
            .Select(u => u.Id).ToListAsync();
        var noiDung = $"{d.TenNguoiTao} gửi {d.TenLoai.ToLowerInvariant()}: {d.MoTa}.{(d.LyDo != "" ? $" Lý do: {d.LyDo}" : "")}";
        foreach (var id in nhan.Distinct()) await GuiAnToan(id, $"Đơn mới: {d.TenLoai}", noiDung, d.Id);
    }

    private Task BaoKetQua(DonTuItem d, bool dongY)
    {
        var ghiChu = string.IsNullOrEmpty(d.GhiChuDuyet) ? "" : $" Ghi chú: {d.GhiChuDuyet}";
        return GuiAnToan(d.NguoiTaoId, dongY ? "Đơn đã được duyệt" : "Đơn bị từ chối",
            $"{d.TenLoai} ({d.MoTa}) {(dongY ? "đã được duyệt" : "không được chấp nhận")}.{ghiChu}", d.Id);
    }
}
