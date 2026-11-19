using System.Security.Cryptography;
using System.Text;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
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
        th.MapGet("/nguoi-day/{id}/lop", async (HttpContext c, AppDb db) =>
        {
            var userId = c.RouteId();
            var user = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros).FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw ApiException.NotFound("Không có người dùng này");
            var laAdmin = user.VaiTros?.Any(v => v.Ma == Roles.Admin) == true;
            var lopIds = await db.LopHocs.AsNoTracking()
                .Where(l => l.TrangThai != LopStatus.HoanThanh)
                .Where(l => laAdmin || l.GiaoVienId == userId || l.TroGiangId == userId || l.QuanLyId == userId)
                .Select(l => l.Id).ToListAsync();
            var lop = await TomTatLop(db, lopIds);

            var ghiDanh = await db.GhiDanhs.AsNoTracking()
                .Where(g => lopIds.Contains(g.LopHocId) && g.TrangThai == GhiDanhStatus.DangHoc)
                .Select(g => new { g.LopHocId, g.HocVienId }).ToListAsync();
            var hvIds = ghiDanh.Select(g => g.HocVienId).Distinct().ToList();
            var hocVien = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id))
                .Select(h => new { h.Id, h.HoTen, h.UserId, h.NgaySinh, h.Truong, h.TaiKhoanHocCode, h.MatKhauHocCode }).ToDictionaryAsync(h => h.Id);

            return Api.Ok(lop.Select(l => new
            {
                l.Id, l.Ten, l.MaLop, l.TrangThai, l.KhoaHoc, l.GiaoVien, l.TroGiang, l.QuanLy,
                hoc_vien = ghiDanh.Where(g => g.LopHocId == l.Id && hocVien.ContainsKey(g.HocVienId))
                    .Select(g => hocVien[g.HocVienId]).OrderBy(h => h.HoTen).ToList(),
            }));
        });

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
            Ten(l.GiaoVienId), Ten(l.TroGiangId), Ten(l.QuanLyId))).ToList();
    }

    sealed record NguoiTomTat(Guid Id, string HoTen);
    sealed record LopTomTat(Guid Id, string Ten, string? MaLop, string TrangThai, string? KhoaHoc,
        NguoiTomTat? GiaoVien, NguoiTomTat? TroGiang, NguoiTomTat? QuanLy);
}
