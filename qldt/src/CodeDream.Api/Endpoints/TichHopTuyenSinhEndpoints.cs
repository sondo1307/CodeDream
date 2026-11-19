using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>
/// API cho web tư vấn tuyển sinh (repo "AI tư vấn tuyển sinh", app CodeDream.TuyenSinh) gọi từ máy chủ sang máy chủ:
/// đọc danh sách khoá, nhận lead từ bài test đầu vào, và cho nhân viên tư vấn xem/cập nhật lead trên tên miền riêng.
/// Khoá bằng header X-Tich-Hop-Key = biến môi trường TICH_HOP_TUYEN_SINH_KEY (đặt giống nhau ở hai bên).
/// Không đặt khoá thì cả nhóm tắt. Không phụ thuộc cờ TinhNang.Sale (CRM nội bộ vẫn có thể đang tắt).
/// </summary>
public static class TichHopTuyenSinhEndpoints
{
    /// <summary>Vai trò được làm việc với lead trên web tuyển sinh.</summary>
    public static readonly string[] VaiTroTuVan = [Roles.Admin, Roles.QuanLy, Roles.Sale, Roles.LeTanKeToan];

    static readonly string[] TrangThaiHopLe = [LeadStatus.Moi, LeadStatus.DangTuVan, LeadStatus.HocThu, LeadStatus.Chot, LeadStatus.Mat];

    public sealed class TaoLeadInput
    {
        public string Ten { get; set; } = "";
        public string? TenPhuHuynh { get; set; }
        public string SoDienThoai { get; set; } = "";
        public int? Tuoi { get; set; }
        public string? DiaChi { get; set; }
        public string? TrinhDo { get; set; }
        public int? DiemTest { get; set; }
        public JsonElement? KetQuaTest { get; set; }
        public Guid? KhoaGoiYId { get; set; }
        public string? QuanTam { get; set; }
        public string? GhiChu { get; set; }
        public string? MaPhienTest { get; set; }
    }

    public sealed class CapNhatLeadInput
    {
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }
        public DateTimeOffset? LichGoiKe { get; set; }
        public bool XoaLichGoiKe { get; set; }

        /// <summary>Nhân viên đang thao tác (đã đăng nhập bên web tuyển sinh); lead chưa ai nhận thì gán cho người này.</summary>
        public Guid? NguoiId { get; set; }
    }

    public static void MapTichHopTuyenSinh(this RouteGroupBuilder api)
    {
        var th = api.MapGroup("/tich-hop/tuyen-sinh").AddEndpointFilter(async (ctx, next) =>
        {
            var khoa = Environment.GetEnvironmentVariable("TICH_HOP_TUYEN_SINH_KEY");
            if (string.IsNullOrWhiteSpace(khoa))
                return Results.Json(new { success = false, message = "Chưa bật tích hợp web tuyển sinh (TICH_HOP_TUYEN_SINH_KEY)" }, statusCode: 503);
            var gui = ctx.HttpContext.Request.Headers["X-Tich-Hop-Key"].ToString();
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(gui), Encoding.UTF8.GetBytes(khoa)))
                return Results.Json(new { success = false, message = "Sai khoá tích hợp" }, statusCode: 401);
            return await next(ctx);
        });

        // Khoá đang mở kèm thông tin tư vấn (tuổi, điểm test tối thiểu, tiên quyết).
        th.MapGet("/khoa-hoc", async (AppDb db) =>
        {
            var ds = await db.KhoaHocs.AsNoTracking().Where(k => k.KichHoat != false).OrderBy(k => k.Ten)
                .Select(k => new
                {
                    k.Id, k.Ten, k.Mon, k.CapDo, k.SoBuoi, k.HocPhi, k.MoTa, k.Mau,
                    k.TuoiMin, k.TuoiMax,
                    // Khoá tiên quyết đã bị xoá mềm (dữ liệu cũ) thì coi như không có.
                    KhoaTienQuyetId = db.KhoaHocs.Any(t => t.Id == k.KhoaTienQuyetId) ? k.KhoaTienQuyetId : null,
                    k.DiemTestToiThieu,
                })
                .ToListAsync();
            return Api.Ok(ds);
        });

        // Vai trò của một tài khoản QLĐT, để web tuyển sinh quyết định ai được vào trang quản lý lead.
        th.MapGet("/nguoi-dung/{id}", async (HttpContext c, AppDb db) =>
        {
            var id = c.RouteId();
            var u = await db.NguoiDungs.AsNoTracking().Include(x => x.VaiTros).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw ApiException.NotFound("Không có người dùng này");
            var vaiTro = u.VaiTros?.Select(v => v.Ma).ToList() ?? [];
            return Api.Ok(new { u.Id, u.HoTen, u.TrangThai, vai_tro = vaiTro, duoc_tu_van = u.TrangThai == UserStatus.Active && vaiTro.Any(VaiTroTuVan.Contains) });
        });

        // Lead mới từ bài test đầu vào. Gửi lại cùng mã phiên thì trả lead cũ (không tạo trùng).
        th.MapPost("/lead", async (HttpContext c, AppDb db) =>
        {
            var x = await c.Body<TaoLeadInput>();
            var ten = x.Ten.Trim();
            var sdt = ChuanSdt(x.SoDienThoai);
            if (ten.Length is 0 or > 150) throw ApiException.BadRequest("Tên học viên không hợp lệ");
            if (sdt is null) throw ApiException.BadRequest("Số điện thoại không hợp lệ");
            if (x.Tuoi is < 3 or > 80) throw ApiException.BadRequest("Tuổi không hợp lệ");
            if (x.DiemTest is < 0 or > 100) throw ApiException.BadRequest("Điểm test không hợp lệ");
            var maPhien = string.IsNullOrWhiteSpace(x.MaPhienTest) ? null : x.MaPhienTest.Trim();
            if (maPhien is { Length: > 64 }) throw ApiException.BadRequest("Mã phiên không hợp lệ");

            Guid? khoaGoiY = x.KhoaGoiYId is { } kid && await db.KhoaHocs.AnyAsync(k => k.Id == kid) ? kid : null;
            var ketQuaTest = x.KetQuaTest is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } kq ? kq.GetRawText() : null;

            // Cùng phiên gửi lại (vd để lại thông tin trước, làm bài test sau): cập nhật kết quả test vào lead cũ.
            // Tra cả lead đã xoá mềm (index unique ma_phien_test tính cả chúng); chỉ khôi phục khi có kết quả test mới.
            async Task<IResult?> CapNhatLeadCu()
            {
                if (maPhien is null) return null;
                var cu = await db.Leads.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.MaPhienTest == maPhien);
                if (cu is null) return null;
                var coKetQua = x.DiemTest is not null || ketQuaTest is not null;
                // Lead nhân viên đã xoá (spam/trùng) chỉ sống lại khi học viên thật sự nộp bài test.
                if (cu.DeletedAt is not null)
                {
                    if (!coKetQua) return Api.Ok(new { cu.Id, trung = true });
                    cu.DeletedAt = null;
                }
                // Ghi chú tự động "chưa làm bài test" hết đúng khi đã có kết quả; ghi chú của nhân viên thì giữ nguyên.
                if (coKetQua && cu.GhiChu is { } gc && gc.StartsWith("Chưa làm bài test")) cu.GhiChu = null;
                if (x.DiemTest is not null) cu.DiemTest = x.DiemTest;
                if (ketQuaTest is not null) cu.KetQuaTest = ketQuaTest;
                if (khoaGoiY is not null) cu.KhoaGoiYId = khoaGoiY;
                if (Cat(x.QuanTam, 200) is { } qt) cu.QuanTam = qt;
                await db.SaveChangesAsync();
                return Api.Ok(new { cu.Id, trung = true });
            }

            if (await CapNhatLeadCu() is { } daCo) return daCo;

            var lead = new Lead
            {
                Ten = ten,
                TenPhuHuynh = Cat(x.TenPhuHuynh, 150),
                SoDienThoai = sdt,
                Tuoi = x.Tuoi,
                DiaChi = Cat(x.DiaChi, 300),
                TrinhDo = Cat(x.TrinhDo, 2000),
                DiemTest = x.DiemTest,
                KetQuaTest = ketQuaTest,
                KhoaGoiYId = khoaGoiY,
                QuanTam = Cat(x.QuanTam, 200),
                GhiChu = Cat(x.GhiChu, 4000),
                MaPhienTest = maPhien,
                Nguon = NguonLead.WebTest,
                TrangThai = LeadStatus.Moi,
            };
            db.Leads.Add(lead);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException e) when (maPhien is not null && e.InnerException is Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation })
            {
                // Hai yêu cầu cùng phiên tới gần như cùng lúc: yêu cầu kia đã tạo lead, đọc lại và cập nhật vào đó.
                db.ChangeTracker.Clear();
                if (await CapNhatLeadCu() is { } trung) return trung;
                throw;
            }
            return Api.Created(new { lead.Id, trung = false });
        });

        th.MapGet("/lead", async (HttpContext c, AppDb db) =>
        {
            var p = PhanTrang.From(c);
            var q = db.Leads.AsNoTracking().Where(l => l.DeletedAt == null);
            var tt = c.Q("trang_thai");
            if (tt != "") q = q.Where(l => l.TrangThai == tt);
            var nguon = c.Q("nguon");
            if (nguon != "") q = q.Where(l => l.Nguon == nguon);
            var tk = c.Q("tu_khoa").Trim();
            if (tk != "")
            {
                var kw = $"%{tk}%";
                q = q.Where(l => EF.Functions.ILike(l.Ten, kw) || EF.Functions.ILike(l.SoDienThoai!, kw) || EF.Functions.ILike(l.TenPhuHuynh!, kw));
            }
            var tong = await q.LongCountAsync();
            var ds = await q.OrderByDescending(l => l.CreatedAt).Skip(p.Offset).Take(p.KichThuoc)
                .Select(l => new
                {
                    l.Id, l.Ten, l.TenPhuHuynh, l.SoDienThoai, l.Tuoi, l.DiaChi, l.DiemTest, l.KhoaGoiYId,
                    khoa_goi_y = db.KhoaHocs.Where(k => k.Id == l.KhoaGoiYId).Select(k => k.Ten).FirstOrDefault(),
                    l.TrangThai, l.Nguon, l.LichGoiKe, l.CreatedAt,
                    sale = l.SaleId == null ? null : db.NguoiDungs.Where(u => u.Id == l.SaleId).Select(u => u.HoTen).FirstOrDefault(),
                })
                .ToListAsync();
            var dem = await db.Leads.AsNoTracking().Where(l => l.DeletedAt == null && (nguon == "" || l.Nguon == nguon))
                .GroupBy(l => l.TrangThai).Select(g => new { trang_thai = g.Key, so = g.Count() }).ToListAsync();
            return Results.Json(new
            {
                success = true,
                data = ds,
                dem,
                phan_trang = new { trang = p.Trang, kich_thuoc = p.KichThuoc, tong },
            }, CodeDream.Shared.Json.Options);
        });

        th.MapGet("/lead/{id}", async (HttpContext c, AppDb db) => Api.Ok(await ChiTiet(db, c.RouteId())));

        th.MapPut("/lead/{id}", async (HttpContext c, AppDb db) =>
        {
            var id = c.RouteId();
            var x = await c.Body<CapNhatLeadInput>();
            var lead = await db.Leads.FirstOrDefaultAsync(l => l.Id == id && l.DeletedAt == null)
                ?? throw ApiException.NotFound("Không tìm thấy khách tiềm năng");
            if (x.TrangThai is not null)
            {
                if (!TrangThaiHopLe.Contains(x.TrangThai)) throw ApiException.BadRequest("Trạng thái không hợp lệ");
                if (x.TrangThai == LeadStatus.Chot && lead.TrangThai != LeadStatus.Chot) lead.NgayChot = DateTimeOffset.UtcNow;
                lead.TrangThai = x.TrangThai;
            }
            if (x.GhiChu is not null) lead.GhiChu = Cat(x.GhiChu, 4000);
            if (x.XoaLichGoiKe) lead.LichGoiKe = null;
            else if (x.LichGoiKe is not null) lead.LichGoiKe = x.LichGoiKe;
            if (lead.SaleId is null && x.NguoiId is { } nguoi && await db.NguoiDungs.AnyAsync(u => u.Id == nguoi)) lead.SaleId = nguoi;
            await db.SaveChangesAsync();
            return Api.Ok(await ChiTiet(db, id));
        });
    }

    static async Task<object> ChiTiet(AppDb db, Guid id)
    {
        var l = await db.Leads.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.DeletedAt == null)
            ?? throw ApiException.NotFound("Không tìm thấy khách tiềm năng");
        var khoa = l.KhoaGoiYId is { } k ? await db.KhoaHocs.AsNoTracking().Where(x => x.Id == k).Select(x => x.Ten).FirstOrDefaultAsync() : null;
        var sale = l.SaleId is { } s ? await db.NguoiDungs.AsNoTracking().Where(x => x.Id == s).Select(x => x.HoTen).FirstOrDefaultAsync() : null;
        JsonElement? ketQua = null;
        if (!string.IsNullOrEmpty(l.KetQuaTest))
        {
            try { ketQua = JsonDocument.Parse(l.KetQuaTest).RootElement.Clone(); } catch (JsonException) { }
        }
        return new
        {
            l.Id, l.Ten, l.TenPhuHuynh, l.SoDienThoai, l.Tuoi, l.DiaChi, l.TrinhDo, l.DiemTest, ket_qua_test = ketQua,
            l.KhoaGoiYId, khoa_goi_y = khoa, l.QuanTam, l.GhiChu, l.TrangThai, l.Nguon, l.LichGoiKe, l.NgayChot,
            l.SaleId, sale, l.CreatedAt, l.UpdatedAt,
        };
    }

    /// <summary>Số điện thoại VN: bỏ ký tự thừa, đổi +84/84 thành 0; 10–11 chữ số bắt đầu bằng 0.</summary>
    static string? ChuanSdt(string? s)
    {
        var so = new string((s ?? "").Where(char.IsDigit).ToArray());
        if (so.StartsWith("84") && so.Length >= 11) so = "0" + so[2..];
        return so.Length is 10 or 11 && so[0] == '0' ? so : null;
    }

    static string? Cat(string? s, int toiDa)
    {
        s = s?.Trim();
        return string.IsNullOrEmpty(s) ? null : s.Length <= toiDa ? s : s[..toiDa];
    }
}
