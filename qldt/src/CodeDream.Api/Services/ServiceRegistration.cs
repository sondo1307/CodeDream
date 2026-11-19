namespace CodeDream.Api.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddAppServices(this IServiceCollection s) => s
        .AddScoped<AuthService>()
        .AddScoped<HoSoService>()
        .AddScoped<ThongBaoService>()
        .AddScoped<HocVienService>()
        .AddScoped<PhuHuynhService>()
        .AddScoped<KhoaHocService>()
        .AddScoped<MucHocCodeService>()
        .AddScoped<LopHocService>()
        .AddScoped<PhanBoQuanLyService>()
        .AddScoped<BuoiHocService>()
        .AddScoped<GhiDanhService>()
        .AddScoped<DiemDanhService>()
        .AddScoped<DanhGiaService>()
        .AddScoped<TaiChinhService>()
        .AddScoped<CrmService>()
        .AddScoped<DashboardService>()
        .AddScoped<LuongService>()
        .AddScoped<BacGiaoVienService>()
        .AddScoped<VanHanhService>()
        .AddScoped<CoSoService>()
        .AddScoped<GiamSatService>()
        .AddScoped<CongPhService>()
        .AddScoped<DonNghiGvService>()
        .AddScoped<DanhGiaBuoiService>()
        .AddScoped<CuoiKhoaService>()
        .AddScoped<GopYService>()
        .AddScoped<QuenMatKhauService>()
        .AddScoped<NhapDuLieuService>()
        .AddScoped<PhanHoiLuongService>()
        .AddScoped<NhatKyService>()
        .AddScoped<LichTrongService>()
        .AddScoped<ZaloService>()
        .AddScoped<LuuTruService>();
}
