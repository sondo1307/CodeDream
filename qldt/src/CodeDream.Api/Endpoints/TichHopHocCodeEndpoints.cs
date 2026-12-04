using System.Security.Cryptography;
using System.Text;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>
/// API cho web học code (repo CodeDream-HocCode) gọi từ máy chủ sang máy chủ.
/// Khoá bằng header X-Tich-Hop-Key = biến môi trường TICH_HOP_HOC_CODE_KEY (đặt giống nhau ở hai bên).
/// Không đặt khoá thì toàn bộ nhóm này tắt.
/// </summary>
public static class TichHopHocCodeEndpoints
{
    public sealed class GuiThongBaoInput
    {
        public Guid NguoiNhanId { get; set; }
        public string TieuDe { get; set; } = "";
        public string NoiDung { get; set; } = "";
        public string? Link { get; set; }
    }

    public sealed class DatLaiMatKhauHocSinhInput
    {
        public string? TaiKhoan { get; set; }
        public string? SdtPhuHuynh { get; set; }
        public string? MatKhauMoi { get; set; }
    }

    public sealed class DoiMatKhauHocSinhInput
    {
        public Guid UserId { get; set; }
        public string? MatKhauCu { get; set; }
        public string? MatKhauMoi { get; set; }
    }

    public sealed class TimTaiKhoanHocSinhInput
    {
        public string? HoTen { get; set; }
        public string? SdtPhuHuynh { get; set; }
    }

    public static void MapTichHopHocCode(this RouteGroupBuilder api)
    {
        var th = api.MapGroup("/tich-hop/hoc-code").AddEndpointFilter(async (ctx, next) =>
        {
            var khoa = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");
            if (string.IsNullOrWhiteSpace(khoa))
                return Results.Json(new { success = false, message = "Chưa bật tích hợp web học code (TICH_HOP_HOC_CODE_KEY)" }, statusCode: 503);
            var gui = ctx.HttpContext.Request.Headers["X-Tich-Hop-Key"].ToString();
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(gui), Encoding.UTF8.GetBytes(khoa)))
                return Results.Json(new { success = false, message = "Sai khoá tích hợp" }, statusCode: 401);
            return await next(ctx);
        });

        // Học sinh (tài khoản vai trò hoc_sinh) đang học những lớp nào, ai dạy, được học chương nào trên web học code
        // (muc_hoc_code: danh sách = hợp các nhóm khoá của lớp đang học mở cho, cộng nhóm mở thêm riêng còn hạn;
        // chưa vào lớp nào = chỉ phần mở thêm (thường rỗng); null = không giới hạn khi có khoá tick đủ mọi nhóm).
        th.MapGet("/hoc-sinh/{id}", async (HttpContext c, AppDb db) =>
        {
            var userId = c.RouteId();
            var hv = await db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.UserId == userId)
                ?? throw ApiException.NotFound("Tài khoản này chưa gắn với học viên nào");
            var lopIds = await db.GhiDanhs.AsNoTracking()
                .Where(g => g.HocVienId == hv.Id && g.TrangThai == GhiDanhStatus.DangHoc)
                .Select(g => g.LopHocId).ToListAsync();
            return Api.Ok(new
            {
                hoc_vien = new { hv.Id, hv.HoTen, hv.Truong },
                lop = await TomTatLop(db, lopIds),
                muc_hoc_code = await MucHocCodeService.CuaHocSinh(db, hv, lopIds),
            });
        });

        // Lớp người dạy phụ trách (giáo viên, trợ giảng, quản lý) kèm danh sách học viên. Admin thấy mọi lớp đang mở.
        // ?ca_ket_thuc=1: CHỈ với Admin, trả thêm lớp đã hoàn thành trong 365 ngày (web học code xem lại tiến độ lớp cũ).
        // Người khác, hoặc không gửi tham số (hoc-online), thì như cũ.
        th.MapGet("/nguoi-day/{id}/lop", async (HttpContext c, AppDb db) =>
            Api.Ok(await LopNguoiDay(db, c.RouteId(), c.Q("ca_ket_thuc") is "1" or "true", Vn.Now)));
        ThemRouteKhac(th);
    }

    /// <summary>Số ngày nhìn lại khi Admin hỏi cả lớp đã hoàn thành (?ca_ket_thuc=1).</summary>
    public const int SoNgayLopKetThuc = 365;

    /// <summary>
    /// Lớp chính của người dạy (GV / trợ giảng / quản lý; Admin = mọi lớp) chưa hoàn thành. <paramref name="caKetThuc"/> (chỉ bật cho Admin)
    /// thêm lớp hoàn thành có ngày kết thúc (thiếu thì lấy lần sửa cuối) trong <see cref="SoNgayLopKetThuc"/> ngày trước <paramref name="bayGio"/>.
    /// </summary>
    public static async Task<List<Guid>> LopIdsCuaNguoiDay(AppDb db, Guid userId, bool laAdmin, bool caKetThuc, DateTimeOffset bayGio)
    {
        var moc = bayGio.AddDays(-SoNgayLopKetThuc);
        return await db.LopHocs.AsNoTracking()
            .Where(l => l.TrangThai != LopStatus.HoanThanh || caKetThuc && (l.NgayKetThuc ?? l.UpdatedAt) >= moc)
            .Where(l => laAdmin || l.GiaoVienId == userId || l.TroGiangId == userId || l.QuanLyId == userId)
            .Select(l => l.Id).ToListAsync();
    }

    /// <summary>
    /// Thân GET /tich-hop/hoc-code/nguoi-day/{id}/lop. <paramref name="yeuCauCaKetThuc"/> chỉ có tác dụng khi người dùng là Admin.
    /// Lớp đã hoàn thành (chỉ có khi được) liệt kê học viên đang học lúc đóng lớp hoặc đã hoàn thành khoá.
    /// </summary>
    public static async Task<List<object>> LopNguoiDay(AppDb db, Guid userId, bool yeuCauCaKetThuc, DateTimeOffset bayGio)
    {
        var user = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros).FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw ApiException.NotFound("Không có người dùng này");
        var laAdmin = user.VaiTros?.Any(v => v.Ma == Roles.Admin) == true;
        var lopIds = await LopIdsCuaNguoiDay(db, userId, laAdmin, laAdmin && yeuCauCaKetThuc, bayGio);
        // Lớp có buổi người này dạy thay / là người dạy của buổi, từ hôm qua tới hết ngày mai (lớp học online cho vào bằng quyền người dạy).
        // day_thay_buoi: đúng những buổi đó (hoc-online chỉ cho điều khiển lớp trong các buổi này).
        var buoiDayThay = new Dictionary<Guid, List<Guid>>();
        if (!laAdmin)
        {
            var tu = Vn.DauNgay(bayGio).AddDays(-1);
            var den = tu.AddDays(3);
            var dsBuoi = await db.BuoiHocs.AsNoTracking()
                .Where(b => b.TrangThai != BuoiStatus.Huy && b.NgayGio >= tu && b.NgayGio < den)
                .Where(b => b.GiaoVienThayId == userId || db.BuoiHocGiaoViens.Any(g => g.BuoiHocId == b.Id && g.NguoiDungId == userId))
                .OrderBy(b => b.NgayGio).Select(b => new { b.Id, b.LopHocId }).ToListAsync();
            foreach (var b in dsBuoi)
            {
                if (!buoiDayThay.TryGetValue(b.LopHocId, out var ds)) buoiDayThay[b.LopHocId] = ds = [];
                ds.Add(b.Id);
            }
            var lopDayThay = buoiDayThay.Keys.ToList();
            lopIds.AddRange(await db.LopHocs.AsNoTracking()
                .Where(l => lopDayThay.Contains(l.Id) && l.TrangThai != LopStatus.HoanThanh && !lopIds.Contains(l.Id))
                .Select(l => l.Id).ToListAsync());
        }
        var lop = await TomTatLop(db, lopIds);

        var lopKetThuc = lop.Where(l => l.TrangThai == LopStatus.HoanThanh).Select(l => l.Id).ToList();
        var ghiDanh = await db.GhiDanhs.AsNoTracking()
            .Where(g => lopIds.Contains(g.LopHocId) && (g.TrangThai == GhiDanhStatus.DangHoc
                || g.TrangThai == GhiDanhStatus.HoanThanh && lopKetThuc.Contains(g.LopHocId)))
            .Select(g => new { g.LopHocId, g.HocVienId }).Distinct().ToListAsync();
        var hvIds = ghiDanh.Select(g => g.HocVienId).Distinct().ToList();
        var hocVien = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id))
            .Select(h => new { h.Id, h.HoTen, h.UserId, h.NgaySinh, h.Truong, h.TaiKhoanHocCode, h.MatKhauHocCode }).ToDictionaryAsync(h => h.Id);
        // Chương web học code của khoá học từng lớp: web học code chỉ tính tiến độ các bài thuộc khoá của lớp đó
        // (học viên học hai lớp Python và SQL thì mỗi lớp chỉ thấy bài của môn mình). null = khoá mở mọi chương.
        var mucCuaLop = await db.LopHocs.AsNoTracking().Where(l => lopIds.Contains(l.Id))
            .Join(db.KhoaHocs.AsNoTracking(), l => l.KhoaHocId, k => k.Id, (l, k) => new { l.Id, k.MucHocCode })
            .ToDictionaryAsync(x => x.Id, x => x.MucHocCode);

        return lop.Select(l => (object)new
        {
            l.Id, l.Ten, l.MaLop, l.TrangThai, l.KhoaHoc, l.GiaoVien, l.TroGiang, l.QuanLy, l.HinhThuc,
            muc_hoc_code = mucCuaLop.GetValueOrDefault(l.Id),
            day_thay = !laAdmin && l.GiaoVien?.Id != userId && l.TroGiang?.Id != userId && l.QuanLy?.Id != userId,
            day_thay_buoi = buoiDayThay.TryGetValue(l.Id, out var dtb) ? dtb : [],
            hoc_vien = ghiDanh.Where(g => g.LopHocId == l.Id && hocVien.ContainsKey(g.HocVienId))
                .Select(g => hocVien[g.HocVienId]).OrderBy(h => h.HoTen).ToList(),
        }).ToList();
    }

    /// <summary>Các route còn lại của nhóm tích hợp web học code (tách khỏi MapTichHopHocCode cho gọn).</summary>
    static void ThemRouteKhac(RouteGroupBuilder th)
    {
        // Học sinh quên mật khẩu: đúng tên đăng nhập + SĐT bố hoặc mẹ trong hồ sơ thì đặt mật khẩu mới.
        th.MapPost("/hoc-sinh/dat-lai-mat-khau", async (HttpContext c, QuenMatKhauService svc) =>
        {
            var input = await c.Body<DatLaiMatKhauHocSinhInput>();
            await svc.DatLaiHocSinh(input.TaiKhoan, input.SdtPhuHuynh, input.MatKhauMoi);
            return Api.OkMsg("Đã đặt mật khẩu mới");
        });

        // Học sinh đang đăng nhập web học code tự đổi mật khẩu (web học code đã xác thực phiên, gửi kèm user_id).
        th.MapPost("/hoc-sinh/doi-mat-khau", async (HttpContext c, QuenMatKhauService svc) =>
        {
            var input = await c.Body<DoiMatKhauHocSinhInput>();
            await svc.DoiMatKhauHocSinh(input.UserId, input.MatKhauCu, input.MatKhauMoi);
            return Api.OkMsg("Đã đổi mật khẩu");
        });

        // Học sinh quên tên đăng nhập: đúng họ tên + SĐT bố hoặc mẹ thì trả về tên đăng nhập.
        th.MapPost("/hoc-sinh/tim-tai-khoan", async (HttpContext c, QuenMatKhauService svc) =>
        {
            var input = await c.Body<TimTaiKhoanHocSinhInput>();
            return Api.Ok(new { tai_khoan = await svc.TimTaiKhoanHocSinh(input.HoTen, input.SdtPhuHuynh) });
        });

        // Lớp học online (hoc-online/docs/thiet-ke.md A1): buổi của lớp trong khoảng [tu, den], kể cả buổi hủy (dien_ra = false).
        th.MapGet("/lop/{id}/buoi", async (HttpContext c, AppDb db) =>
        {
            var lopId = c.RouteId();
            DateTimeOffset Moc(string ten, DateTimeOffset macDinh)
            {
                var s = c.Q(ten);
                if (string.IsNullOrEmpty(s)) return macDinh;
                return DiemDanhOnline.DocGio(s) ?? throw ApiException.BadRequest($"{ten} phải là mốc giờ ISO 8601 có độ lệch múi giờ");
            }
            var bayGio = Vn.Now;
            var tu = Moc("tu", bayGio.AddDays(-1));
            var den = Moc("den", bayGio.AddDays(14));
            if (den < tu || den - tu > TimeSpan.FromDays(62)) throw ApiException.BadRequest("Khoảng thời gian không hợp lệ (tối đa 62 ngày)");
            var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId)
                ?? throw ApiException.NotFound("Không có lớp này");
            var buoi = await db.BuoiHocs.AsNoTracking()
                .Where(b => b.LopHocId == lopId && b.NgayGio >= tu && b.NgayGio <= den)
                .OrderBy(b => b.NgayGio).ThenBy(b => b.Id).ToListAsync();
            return Api.Ok(new { lop_id = lopId, bay_gio = bayGio, buoi = await BuoiTichHop(db, lop, buoi) });
        });

        // Lớp học online (A2): buổi + học viên đang học + điểm danh + đơn báo nghỉ của buổi.
        th.MapGet("/buoi/{id}/diem-danh", async (HttpContext c, AppDb db, DiemDanhService svc) =>
        {
            var buoiId = c.RouteId();
            var b = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == buoiId)
                ?? throw ApiException.NotFound("Không tìm thấy buổi học");
            var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == b.LopHocId)
                ?? throw ApiException.NotFound("Không tìm thấy buổi học");
            var hvIds = await db.GhiDanhs.AsNoTracking()
                .Where(g => g.LopHocId == lop.Id && g.TrangThai == GhiDanhStatus.DangHoc).Select(g => g.HocVienId).ToListAsync();
            var hocVien = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id))
                .OrderBy(h => h.HoTen).ThenBy(h => h.Id).Select(h => new { h.Id, h.HoTen }).ToListAsync();
            var don = await db.DonBaoNghis.AsNoTracking().Where(d => d.BuoiHocId == buoiId)
                .OrderBy(d => d.CreatedAt).Select(d => new { d.HocVienId, d.TrangThai }).ToListAsync();
            var buoi = (await BuoiTichHop(db, lop, [b]))[0];
            return Api.Ok(new
            {
                buoi = buoi with { LopId = lop.Id },
                hoc_vien = hocVien,
                diem_danh = await svc.DanhSachTichHop(buoiId),
                don_bao_nghi = don,
            });
        });

        // Lớp học online (A3) ghi điểm danh: luật ở DiemDanhOnline.QuyetDinh, không đè dòng do người ghi.
        th.MapPost("/buoi/{id}/diem-danh-online", async (HttpContext c, DiemDanhService svc) =>
        {
            var buoiId = c.RouteId();
            var input = await c.Body<DiemDanhOnlineInput>();
            return Api.Ok(await svc.DiemDanhOnlineBuoi(buoiId, input));
        });

        // Lớp học online (A6) ghi giờ vào lớp của người dạy; giữ giờ sớm nhất, sinh khoản trừ lương nếu muộn (qldt/docs/tru-luong-gv.md §4).
        th.MapPost("/buoi/{id}/gv-vao-lop", async (HttpContext c, GvVaoLopService svc) =>
        {
            var buoiId = c.RouteId();
            var input = await c.Body<GvVaoLopOnlineInput>();
            return Api.Ok(await svc.GhiTuLopOnline(buoiId, input));
        });

        // Thông báo trong QLĐT (chuông thông báo) khi có câu hỏi mới cho thầy cô.
        th.MapPost("/thong-bao", async (HttpContext c, ThongBaoService svc) =>
        {
            var input = await c.Body<GuiThongBaoInput>();
            if (input.NguoiNhanId == Guid.Empty || string.IsNullOrWhiteSpace(input.TieuDe)) throw ApiException.BadRequest("Thiếu người nhận hoặc tiêu đề");
            var tb = await svc.Gui(input.NguoiNhanId, LoaiThongBao.Chung, input.TieuDe, input.NoiDung,
                input.Link is null ? null : new { link = input.Link, nguon = "hoc-code" });
            return Api.Created(new { tb.Id });
        });
    }

    static async Task<List<LopTomTat>> TomTatLop(AppDb db, List<Guid> lopIds)
    {
        var lop = await db.LopHocs.AsNoTracking().Where(l => lopIds.Contains(l.Id)).OrderBy(l => l.Ten).ToListAsync();
        var khoaIds = lop.Select(l => l.KhoaHocId).Distinct().ToList();
        var khoa = await db.KhoaHocs.AsNoTracking().Where(k => khoaIds.Contains(k.Id)).ToDictionaryAsync(k => k.Id, k => k.Ten);
        var nguoiIds = lop.SelectMany(l => new[] { l.GiaoVienId, l.TroGiangId, l.QuanLyId }).OfType<Guid>().Distinct().ToList();
        var nguoi = await db.NguoiDungs.AsNoTracking().Where(u => nguoiIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        NguoiTomTat? Ten(Guid? id) => id is { } x && nguoi.TryGetValue(x, out var t) ? new NguoiTomTat(x, t) : null;
        return lop.Select(l => new LopTomTat(l.Id, l.Ten, l.MaLop, l.TrangThai, khoa.GetValueOrDefault(l.KhoaHocId),
            Ten(l.GiaoVienId), Ten(l.TroGiangId), Ten(l.QuanLyId), l.HinhThuc)).ToList();
    }

    /// <summary>Buổi học cho lớp học online (BuoiTichHop, hoc-online/docs/thiet-ke.md A1); mốc giờ +07:00.</summary>
    static async Task<List<BuoiTichHopDto>> BuoiTichHop(AppDb db, LopHoc lop, List<BuoiHoc> buoi)
    {
        var ids = buoi.Select(b => b.Id).ToList();
        var gv = await db.BuoiHocGiaoViens.AsNoTracking().Where(g => ids.Contains(g.BuoiHocId)).ToListAsync();
        var nguoiDay = buoi.ToDictionary(b => b.Id, b => b.NguoiDay(lop, gv.Where(g => g.BuoiHocId == b.Id)));
        var nguoiIds = nguoiDay.Values.SelectMany(x => x).Concat(buoi.Select(b => b.GiaoVienThayId).OfType<Guid>()).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        NguoiTomTat Nguoi(Guid id) => new(id, ten.GetValueOrDefault(id) ?? "");
        return buoi.Select(b =>
        {
            var tinhTrang = TinhTrangBuoi.Hieu(b);
            var batDau = b.NgayGio.ToOffset(Vn.Offset);
            var thoiLuong = b.ThoiLuong ?? 90;
            return new BuoiTichHopDto(b.Id, batDau, thoiLuong, batDau.AddMinutes(thoiLuong), b.TrangThai, tinhTrang,
                b.TrangThai != BuoiStatus.Huy && !TinhTrangBuoi.LaNghi(tinhTrang),
                string.IsNullOrWhiteSpace(b.LinkHoc) ? null : b.LinkHoc,
                b.GiaoVienThayId is { } t ? Nguoi(t) : null,
                nguoiDay[b.Id].Select(Nguoi).ToList());
        }).ToList();
    }

    sealed record BuoiTichHopDto(Guid Id, DateTimeOffset NgayGio, int ThoiLuong, DateTimeOffset KetThuc, string TrangThai,
        string TinhTrang, bool DienRa, string? LinkHoc, NguoiTomTat? GiaoVienThay, List<NguoiTomTat> NguoiDay)
    {
        /// <summary>Chỉ có ở A2 (bỏ qua khi null).</summary>
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public Guid? LopId { get; init; }
    }

    sealed record NguoiTomTat(Guid Id, string HoTen);
    sealed record LopTomTat(Guid Id, string Ten, string? MaLop, string TrangThai, string? KhoaHoc,
        NguoiTomTat? GiaoVien, NguoiTomTat? TroGiang, NguoiTomTat? QuanLy, string HinhThuc);
}
