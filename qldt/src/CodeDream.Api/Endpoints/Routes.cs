using CodeDream.Api.Infrastructure;

namespace CodeDream.Api.Endpoints;

/// <summary>Toàn bộ route của API theo 7 module (SRS mục 4-5) và ma trận phân quyền (mục 7).</summary>
public static class Routes
{
    public static void MapAppEndpoints(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Json(new { status = "ok", service = "codedream-qldt-api" }));

        var api = app.MapGroup("/api/v1").GanTenThaoTac();
        api.MapAuth();
        api.MapHoSo();
        api.MapHocVien();
        api.MapPhuHuynh();
        api.MapKhoaHoc();
        api.MapLopHoc();
        api.MapBuoiHoc();
        api.MapGhiDanh();
        api.MapBaoLuuTaiTuc();
        api.MapDanhGia();
        api.MapTaiChinh();
        if (CodeDream.Shared.TinhNang.Sale) api.MapCrm();
        api.MapBaoCao();
        api.MapLuongCuaToi();
        api.MapThongBao();
        api.MapCongPh();
        api.MapDonNghiGv();
        api.MapDonTu();
        api.MapCongViec();
        api.MapCoSo();
        api.MapBacGiaoVien();
        api.MapGiamSat();
        api.MapTruLuong();
        api.MapPhanBoQuanLy();
        api.MapTichHopHocCode();
        api.MapTichHopTuyenSinh();
        api.MapNhatKy();
        api.MapLichTrong();
        api.MapZalo();
        api.MapLuuTru();
        api.MapGopY();
        api.MapNhap();
    }
}
