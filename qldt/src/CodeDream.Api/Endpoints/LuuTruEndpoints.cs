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
    private static readonly ConcurrentDictionary<string, (Guid Id, DateTimeOffset HetHan)> MaTaiXuong = new();
    private static readonly TimeSpan ThoiHanMa = TimeSpan.FromMinutes(10);

    /// <summary>Kho lưu trữ file (nhóm "Hệ thống"): chỉ Admin, như các trang Cơ sở, Zalo OA, Nhật ký.</summary>
    public static void MapLuuTru(this RouteGroupBuilder api)
    {
        var lt = api.MapGroup("/luu-tru").RequireLogin().RequireRole(Roles.Admin);

        lt.MapGet("", async (HttpContext c, LuuTruService svc) =>
            Api.Ok(await svc.DanhSach(IdTuyChon(c.Q("thu_muc_id")), c.Q("tim").Trim())));

        lt.MapGet("/thu-muc", async (LuuTruService svc) => Api.Ok(await svc.DanhSachThuMuc()));

        lt.MapPost("/thu-muc", async (HttpContext c, LuuTruService svc) =>
            Api.Created(await svc.TaoThuMuc(await c.BodyHopLe<TaoThuMucInput>(), c.UserId())));

        // multipart/form-data, trường "files" (một hoặc nhiều file). Tổng dung lượng request không quá giới hạn một file.
        lt.MapPost("/tai-len", async (HttpContext c, LuuTruService svc) =>
        {
            var toiDa = svc.ToiDaMoiFile + 1024 * 1024;
            if (c.Request.ContentLength > toiDa)
                throw ApiException.BadRequest($"File vượt quá {svc.ToiDaMoiFile / 1024 / 1024} MB");
            if (c.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } gioiHan) gioiHan.MaxRequestBodySize = toiDa;
            if (!c.Request.HasFormContentType) throw ApiException.BadRequest("Chưa chọn file");

            IFormCollection form;
            try
            {
                form = await c.Request.ReadFormAsync(new FormOptions { MultipartBodyLengthLimit = toiDa });
            }
            catch (Exception e) when (e is InvalidDataException or BadHttpRequestException)
            {
                throw ApiException.BadRequest($"File vượt quá {svc.ToiDaMoiFile / 1024 / 1024} MB hoặc dữ liệu tải lên không hợp lệ");
            }
            if (form.Files.Count == 0) throw ApiException.BadRequest("Chưa chọn file");

            var thuMucId = IdTuyChon(c.Q("thu_muc_id"));
            var ds = new List<MucLuuTru>();
            foreach (var f in form.Files) ds.Add(await svc.TaiLen(f, thuMucId, c.UserId()));
            return Api.Created(ds);
        });

        lt.MapGet("/{id}/tai-xuong", async (HttpContext c, LuuTruService svc) =>
        {
            var (noi, muc) = await svc.MoFile(c.RouteId());
            c.Response.Headers.XContentTypeOptions = "nosniff";
            // Results.File tự mã hóa tên tải xuống (filename ASCII + filename* UTF-8); tên đã được lọc ký tự nguy hiểm khi lưu.
            return Results.File(noi, muc.LoaiNoiDung ?? "application/octet-stream", muc.Ten, enableRangeProcessing: true);
        });

        lt.MapPost("/{id}/ma-tai-xuong", async (HttpContext c, LuuTruService svc) =>
        {
            var id = c.RouteId();
            var (noi, _) = await svc.MoFile(id);   // báo lỗi ngay nếu không phải file hoặc đã xóa
            await noi.DisposeAsync();
            var bayGio = DateTimeOffset.UtcNow;
            foreach (var (k, v) in MaTaiXuong) if (v.HetHan < bayGio) MaTaiXuong.TryRemove(k, out _);
            var ma = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
            MaTaiXuong[ma] = (id, bayGio + ThoiHanMa);
            return Api.Ok(new { ma });
        });

        // Không cần đăng nhập: chỉ ai có mã (vừa được Admin xin) mới tải được, và chỉ trong ThoiHanMa.
        api.MapGet("/luu-tru/tai/{ma}", async (string ma, HttpContext c, LuuTruService svc) =>
        {
            if (!MaTaiXuong.TryGetValue(ma, out var m) || m.HetHan < DateTimeOffset.UtcNow)
                return Results.Text("Link tải xuống đã hết hạn, hãy bấm tải lại trong trang Lưu trữ file.", "text/plain; charset=utf-8", statusCode: 410);
            var (noi, muc) = await svc.MoFile(m.Id);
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

    private static Guid? IdTuyChon(string s) =>
        s == "" ? null : Guid.TryParse(s, out var g) ? g : throw ApiException.BadRequest("Thư mục không hợp lệ");
}
