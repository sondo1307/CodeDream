using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class BaoNghiEndpoints
{
    /// <summary>Nhân viên duyệt đơn báo nghỉ; phạm vi lớp xử lý trong BaoNghiService.</summary>
    public static void MapBaoNghi(this RouteGroupBuilder api)
    {
        var bn = api.MapGroup("/bao-nghi").RequireLogin().RequireRole(Roles.Admin, Roles.QuanLy, Roles.GiaoVien);

        bn.MapGet("", async (HttpContext c, BaoNghiService svc) =>
        {
            HocVienEndpoints.KiemTraThamSoTrang(c);
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.NguoiDung(), c.Q("trang_thai"), p);
            return Api.Page(ds, tong, p);
        });

        bn.MapPut("/{id}/duyet", async (HttpContext c, BaoNghiService svc) =>
        {
            var id = c.RouteId();
            var dongY = (await c.BodyHopLe<DuyetBaoNghiInput>()).DongY!.Value;
            return Api.OkMsg(dongY ? "Đã duyệt đơn báo nghỉ" : "Đã từ chối đơn báo nghỉ", await svc.Duyet(id, dongY, c.NguoiDung()));
        });
    }
}
