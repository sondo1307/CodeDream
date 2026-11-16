using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using Microsoft.AspNetCore.Http.Features;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

/// <summary>Import hàng loạt từ file mẫu: ?xac_nhan=0 chỉ kiểm tra (không ghi), =1 nhập thật.</summary>
public static class NhapEndpoints
{
    private const long ToiDa = 5 * 1024 * 1024;

    public static void MapNhap(this RouteGroupBuilder api)
    {
        api.MapPost("/nhap/{loai}", async (HttpContext c, string loai, NhapDuLieuService svc) =>
        {
            if (!NhapDuLieuService.TenLoai.ContainsKey(loai)) throw ApiException.NotFound("Không có loại import này");
            NhapDuLieuService.KiemTraQuyen(c.NguoiDung(), loai);
            if (c.Request.ContentLength > ToiDa + 64 * 1024) throw ApiException.BadRequest("File quá lớn (tối đa 5 MB)");
            if (c.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } gh) gh.MaxRequestBodySize = ToiDa + 64 * 1024;
            if (!c.Request.HasFormContentType) throw ApiException.BadRequest("Chưa chọn file");
            IFormCollection form;
            try { form = await c.Request.ReadFormAsync(new FormOptions { MultipartBodyLengthLimit = ToiDa }); }
            catch (Exception e) when (e is InvalidDataException or BadHttpRequestException)
            {
                throw ApiException.BadRequest("File quá lớn (tối đa 5 MB) hoặc tải lên không hợp lệ");
            }
            var file = form.Files.FirstOrDefault() ?? throw ApiException.BadRequest("Chưa chọn file");
            // Đọc vào bộ nhớ: .xlsx là zip, cần stream đọc lùi được.
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;
            var xacNhan = c.Q("xac_nhan") is "1" or "true";
            return Api.Ok(await svc.Xu(c.NguoiDung(), loai, ms, file.FileName, xacNhan));
        }).RequireLogin().RequireNhanVien();
    }
}
