using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class CongPhEndpoints
{
    /// <summary>Endpoint cho app phụ huynh/học sinh; dữ liệu luôn giới hạn theo người dùng hiện tại.</summary>
    public static void MapCongPh(this RouteGroupBuilder api)
    {
        var cp = api.MapGroup("/cong-ph").RequireLogin();

        cp.MapGet("/con", async (HttpContext c, CongPhService svc) => Api.Ok(await svc.DanhSachCon(c.UserId())));

        cp.MapGet("/con/{hvId}/lich", async (HttpContext c, CongPhService svc) =>
        {
            var hvId = HvId(c);
            DateTimeOffset? tu = GoCompat.TryRfc3339(c.Q("tu"), out var t) ? t : null;
            DateTimeOffset? den = GoCompat.TryRfc3339(c.Q("den"), out var d) ? d : null;
            return Api.Ok(await svc.LichCon(c.UserId(), hvId, tu, den));
        });

        cp.MapGet("/con/{hvId}/diem-danh", async (HttpContext c, CongPhService svc) =>
            Api.Ok(await svc.DiemDanhCon(c.UserId(), HvId(c))));

        cp.MapGet("/con/{hvId}/tien-do", async (HttpContext c, CongPhService svc) =>
            Api.Ok(await svc.TienDoCon(c.UserId(), HvId(c))));

        // Biểu đồ học code theo tuần (bài đúng mới, lượt nộp) từ web học code; hoc-code lỗi thì trả loi, không 5xx.
        cp.MapGet("/con/{hvId}/hoc-code-tuan", async (HttpContext c, CongPhService svc, HocCodeTuanService tuan) =>
            Api.Ok(await svc.HocCodeTuanCon(c.UserId(), HvId(c), tuan, SoTuan(c), c.RequestAborted)));

        cp.MapGet("/con/{hvId}/hoc-phi", async (HttpContext c, CongPhService svc) =>
            Api.Ok(await svc.HocPhiCon(c.UserId(), HvId(c))));
    }

    /// <summary>?so_tuan= (1..26, mặc định 8).</summary>
    internal static int SoTuan(HttpContext c) =>
        int.TryParse(c.Q("so_tuan"), out var n) ? Math.Clamp(n, 1, HocCodeClient.SoTuanToiDa) : HocCodeClient.SoTuanMacDinh;

    private static Guid HvId(HttpContext c) =>
        Guid.TryParse(c.Request.RouteValues["hvId"]?.ToString(), out var id) ? id : throw ApiException.BadRequest("ID học viên không hợp lệ");
}
