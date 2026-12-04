using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http.Features;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class LuuTruEndpoints
{
    /// <summary>Mã tải xuống tạm thời: Admin xin mã (có đăng nhập), trình duyệt mở link chứa mã để tự tải file
    /// (file lớn không phải đi qua bộ nhớ của trang). Mã ngẫu nhiên 128 bit, hết hạn sau ThoiHanMa.</summary>
    private static readonly ConcurrentDictionary<string, (Guid Id, DateTimeOffset HetHan, bool Admin)> MaTaiXuong = new();
    private static readonly TimeSpan ThoiHanMa = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Kho lưu trữ file của trung tâm. Mọi nhân sự (văn phòng, giáo viên, trợ giảng) được xem và tải xuống;
    /// tạo thư mục, tải lên, đổi tên, chuyển, xóa và thùng rác chỉ Admin. Riêng thư mục "Lớp học / &lt;lớp&gt;" (file đánh giá,
    /// ảnh / video học viên): giáo viên / trợ giảng chỉ thấy lớp mình phụ trách (<see cref="LuuFileLopService.BoLoc"/>).
    /// </summary>
    public static void MapLuuTru(this RouteGroupBuilder api)
    {
        // Xem / tải: mọi tài khoản có vai trò nhân sự (không phải chỉ phụ huynh/học sinh).
        var xem = api.MapGroup("/luu-tru").RequireLogin().AddEndpointFilter(async (ctx, next) =>
        {
            if (ctx.HttpContext.NguoiDung().VaiTros?.Any(v => v.Ma is not (Roles.PhuHuynh or Roles.HocSinh)) != true)
                throw ApiException.Forbidden("Chỉ nhân sự trung tâm mới xem được kho lưu trữ");
            return await next(ctx);
        });
        var lt = api.MapGroup("/luu-tru").RequireLogin().RequireRole(Roles.Admin);

        xem.MapGet("", async (HttpContext c, LuuTruService svc, LuuFileLopService luuFile, AppDb db) =>
        {
            var thuMucId = IdTuyChon(c.Q("thu_muc_id"));
            var tim = c.Q("tim").Trim();
            // Giáo viên / trợ giảng: thư mục của lớp khác (file đánh giá, ảnh học viên) không hiện, không mở được.
            var loc = await luuFile.BoLoc(c.NguoiDung(), c.RequestAborted);
            if (loc is not null && tim == "" && !loc.DuocXemThuMuc(thuMucId)) throw ApiException.Forbidden(KhongPhuTrachLop);
            var kq = await svc.DanhSach(thuMucId, tim);
            if (loc is not null) kq.Muc = kq.Muc.Where(x => loc.DuocXem(x.Id, x.LaThuMuc, x.ThuMucChaId)).ToList();
            var admin = LaAdmin(c);
            kq.DuocTaiLen = admin;
            // Thư mục của một lớp: người dạy / quản lý của lớp được tải ảnh, video vào "Video + ảnh".
            if (tim == "" && thuMucId is { } id && await luuFile.LopCuaThuMuc(id) is { } lop)
            {
                kq.LopHocId = lop.LopHocId;
                kq.ThuMucLop = lop.Loai;
                if (!admin && lop.Loai == ThuMucLop.VideoAnh) kq.DuocTaiLen = await db.DuocGhiFileLop(c.NguoiDung(), lop.LopHocId);
            }
            return Api.Ok(kq);
        });

        // Nơi lưu file đánh giá / file lớp: chỉ trên máy chủ (mặc định), chỉ Google Drive, hoặc cả hai. Không trả khoá bí mật.
        lt.MapGet("/cau-hinh", async (HttpContext c, LuuFileLopService luuFile) => Api.Ok(await luuFile.LayCauHinh(c.RequestAborted)));
        lt.MapPut("/cau-hinh", async (HttpContext c, LuuFileLopService luuFile) =>
            Api.OkMsg("Đã lưu cấu hình lưu trữ", await luuFile.LuuCauHinh(await c.BodyHopLe<LuuCauHinhLuuTruInput>(), c.RequestAborted)));

        // Google Drive: folder id gốc + file khoá tài khoản dịch vụ (chỉ nhận, không bao giờ trả lại; trả về chỉ có email).
        lt.MapPut("/cau-hinh/drive", async (HttpContext c, DriveLuuTruService drive, LuuFileLopService luuFile) =>
        {
            await drive.LuuCauHinh(await c.BodyHopLe<LuuCauHinhDriveInput>(), c.RequestAborted);
            return Api.OkMsg("Đã lưu cấu hình Google Drive", await luuFile.LayCauHinh(c.RequestAborted));
        });
        lt.MapPost("/cau-hinh/drive/kiem-tra", async (HttpContext c, DriveLuuTruService drive, LuuFileLopService luuFile) =>
            Api.OkMsg(await drive.KiemTraKetNoi(c.RequestAborted), await luuFile.LayCauHinh(c.RequestAborted)));

        // Hàng đợi gửi Google Drive: file chưa gửi được, gửi lại, lưu vào máy chủ thay vì Drive, hoặc bỏ.
        lt.MapGet("/hang-doi-drive", async (HttpContext c, DriveLuuTruService drive) => Api.Ok(await drive.DanhSach(c.RequestAborted)));
        lt.MapPost("/hang-doi-drive/gui-lai", async (HttpContext c, DriveLuuTruService drive) =>
        {
            var n = await drive.GuiLai(null, c.RequestAborted);
            return Api.OkMsg(n == 0 ? "Không có file nào bị lỗi" : $"Đang gửi lại {n} việc lên Google Drive");
        });
        lt.MapPost("/hang-doi-drive/{id}/gui-lai", async (HttpContext c, DriveLuuTruService drive) =>
        {
            await drive.GuiLai(c.RouteId(), c.RequestAborted);
            return Api.OkMsg("Đang gửi lại lên Google Drive");
        });
        lt.MapPost("/hang-doi-drive/{id}/luu-may-chu", async (HttpContext c, DriveLuuTruService drive) =>
            Api.OkMsg(await drive.LuuVaoMayChu(c.RouteId(), c.RequestAborted)));
        lt.MapDelete("/hang-doi-drive/{id}", async (HttpContext c, DriveLuuTruService drive) =>
        {
            await drive.Bo(c.RouteId(), c.RequestAborted);
            return Api.OkMsg("Đã bỏ khỏi hàng đợi Google Drive");
        });

        xem.MapGet("/thu-muc", async (HttpContext c, LuuTruService svc, LuuFileLopService luuFile) =>
        {
            var ds = await svc.DanhSachThuMuc();
            if (await luuFile.BoLoc(c.NguoiDung(), c.RequestAborted) is { } loc) ds = ds.Where(t => loc.DuocXemThuMuc(t.Id)).ToList();
            return Api.Ok(ds);
        });

        lt.MapPost("/thu-muc", async (HttpContext c, LuuTruService svc) =>
            Api.Created(await svc.TaoThuMuc(await c.BodyHopLe<TaoThuMucInput>(), c.UserId())));

        // multipart/form-data, trường "files" (một hoặc nhiều file). Tổng dung lượng request không quá giới hạn một file.
        lt.MapPost("/tai-len", async (HttpContext c, LuuTruService svc) =>
        {
            var form = await DocFormTaiLen(c, svc.ToiDaMoiFile);
            var thuMucId = IdTuyChon(c.Q("thu_muc_id"));
            var ds = new List<MucLuuTru>();
            foreach (var f in form.Files) ds.Add(await svc.TaiLen(f, thuMucId, c.UserId()));
            return Api.Created(ds);
        });

        xem.MapGet("/{id}/tai-xuong", async (HttpContext c, LuuTruService svc, LuuFileLopService luuFile) =>
        {
            var (noi, muc) = await MoFileTrongPhamVi(c, svc, luuFile, c.RouteId());
            c.Response.Headers.XContentTypeOptions = "nosniff";
            // Results.File tự mã hóa tên tải xuống (filename ASCII + filename* UTF-8); tên đã được lọc ký tự nguy hiểm khi lưu.
            return Results.File(noi, muc.LoaiNoiDung ?? "application/octet-stream", muc.Ten, enableRangeProcessing: true);
        });

        xem.MapPost("/{id}/ma-tai-xuong", async (HttpContext c, LuuTruService svc, LuuFileLopService luuFile) =>
        {
            var id = c.RouteId();
            var admin = LaAdmin(c);
            // Báo lỗi ngay nếu không phải file, đã vào thùng rác (trừ admin), hoặc thuộc thư mục lớp ngoài phạm vi.
            var (noi, _) = await MoFileTrongPhamVi(c, svc, luuFile, id);
            await noi.DisposeAsync();
            var bayGio = DateTimeOffset.UtcNow;
            foreach (var (k, v) in MaTaiXuong) if (v.HetHan < bayGio) MaTaiXuong.TryRemove(k, out _);
            var ma = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
            MaTaiXuong[ma] = (id, bayGio + ThoiHanMa, admin);
            return Api.Ok(new { ma });
        });

        // Không cần đăng nhập: chỉ ai có mã (vừa được nhân sự xin) mới tải được, và chỉ trong ThoiHanMa.
        api.MapGet("/luu-tru/tai/{ma}", async (string ma, HttpContext c, LuuTruService svc) =>
        {
            if (!MaTaiXuong.TryGetValue(ma, out var m) || m.HetHan < DateTimeOffset.UtcNow)
                return Results.Text("Link tải xuống đã hết hạn, hãy bấm tải lại trong trang Lưu trữ file.", "text/plain; charset=utf-8", statusCode: 410);
            var (noi, muc) = await svc.MoFile(m.Id, m.Admin);
            c.Response.Headers.XContentTypeOptions = "nosniff";
            c.Response.Headers.CacheControl = "no-store";
            return Results.File(noi, muc.LoaiNoiDung ?? "application/octet-stream", muc.Ten, enableRangeProcessing: true);
        });

        lt.MapPut("/{id}/doi-ten", async (HttpContext c, LuuTruService svc) =>
        {
            var id = c.RouteId();
            return Api.OkMsg("Đã đổi tên", await svc.DoiTen(id, await c.BodyHopLe<DoiTenInput>()));
        });

        lt.MapPut("/{id}/di-chuyen", async (HttpContext c, LuuTruService svc) =>
        {
            var id = c.RouteId();
            return Api.OkMsg("Đã chuyển", await svc.DiChuyen(id, await c.Body<DiChuyenInput>()));
        });

        lt.MapDelete("/{id}", async (HttpContext c, LuuTruService svc) =>
        {
            await svc.VaoThungRac(c.RouteId());
            return Api.OkMsg("Đã chuyển vào thùng rác");
        });

        lt.MapGet("/thung-rac", async (LuuTruService svc) => Api.Ok(await svc.ThungRac()));

        lt.MapPost("/{id}/khoi-phuc", async (HttpContext c, LuuTruService svc) =>
            Api.OkMsg("Đã khôi phục", await svc.KhoiPhuc(c.RouteId())));

        lt.MapDelete("/{id}/vinh-vien", async (HttpContext c, LuuTruService svc) =>
        {
            await svc.XoaVinhVien(c.RouteId());
            return Api.OkMsg("Đã xóa vĩnh viễn");
        });
    }

    /// <summary>
    /// Đọc form multipart tải file lên (trường "files", một hoặc nhiều file); tổng dung lượng request không quá
    /// giới hạn một file (+1 MB phần đầu). Không có file → 400.
    /// </summary>
    internal static async Task<IFormCollection> DocFormTaiLen(HttpContext c, long toiDaMoiFile)
    {
        var toiDa = toiDaMoiFile + 1024 * 1024;
        if (c.Request.ContentLength > toiDa)
            throw ApiException.BadRequest($"File vượt quá {toiDaMoiFile / 1024 / 1024} MB");
        if (c.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } gioiHan) gioiHan.MaxRequestBodySize = toiDa;
        if (!c.Request.HasFormContentType) throw ApiException.BadRequest("Chưa chọn file");

        IFormCollection form;
        try
        {
            form = await c.Request.ReadFormAsync(new FormOptions { MultipartBodyLengthLimit = toiDa });
        }
        catch (Exception e) when (e is InvalidDataException or BadHttpRequestException)
        {
            throw ApiException.BadRequest($"File vượt quá {toiDaMoiFile / 1024 / 1024} MB hoặc dữ liệu tải lên không hợp lệ");
        }
        if (form.Files.Count == 0) throw ApiException.BadRequest("Chưa chọn file");
        return form;
    }

    private const string KhongPhuTrachLop = "Bạn không phụ trách lớp này";

    /// <summary>Mở file để tải; file nằm trong thư mục của lớp ngoài phạm vi người xem → 403.</summary>
    private static async Task<(Stream Noi, TepLuuTru Muc)> MoFileTrongPhamVi(HttpContext c, LuuTruService svc, LuuFileLopService luuFile, Guid id)
    {
        var (noi, muc) = await svc.MoFile(id, LaAdmin(c));
        if (await luuFile.BoLoc(c.NguoiDung(), c.RequestAborted) is { } loc && !loc.DuocXem(muc.Id, false, muc.ThuMucChaId))
        {
            await noi.DisposeAsync();
            throw ApiException.Forbidden(KhongPhuTrachLop);
        }
        return (noi, muc);
    }

    private static bool LaAdmin(HttpContext c) => c.NguoiDung().VaiTros?.Any(v => v.Ma == Roles.Admin) == true;

    private static Guid? IdTuyChon(string s) =>
        s == "" ? null : Guid.TryParse(s, out var g) ? g : throw ApiException.BadRequest("Thư mục không hợp lệ");
}
