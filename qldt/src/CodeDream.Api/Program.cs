using CodeDream.Api.Data;
using CodeDream.Api.Endpoints;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var cfg = AppConfig.Load();

// Tạo database nếu chưa có.
await DbBootstrap.EnsureDatabase(cfg);

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://0.0.0.0:{cfg.AppPort}");
builder.Services.AddSingleton(cfg);
builder.Services.AddSingleton<TokenService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDb>(o => o.UseNpgsql(cfg.ConnectionString()));
builder.Services.ConfigureHttpJsonOptions(o => CodeDream.Shared.Json.Apply(o.SerializerOptions));
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    if (cfg.CorsOrigins == "*") p.AllowAnyOrigin();
    else p.WithOrigins(cfg.CorsOrigins.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
    p.WithHeaders("Origin", "Content-Type", "Accept", "Authorization").WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS");
}));
builder.Services.AddAnLuongJson();
builder.Services.AddAppServices();
builder.Services.AddHostedService<NhacTuDongNen>();
builder.Services.AddHostedService<BaoLuuNen>();
builder.Services.AddHostedService<HangDoiDriveNen>();

// Mã hoá bí mật lưu trong CSDL (khoá tài khoản dịch vụ Google Drive). Khoá Data Protection nằm ở KHOA_BAO_VE_DIR (ngoài git);
// đặt tên ứng dụng cố định để chạy từ bin/Debug hay bin/Release vẫn giải mã được. Windows: khoá được bọc thêm bằng DPAPI của máy.
var baoVe = builder.Services.AddDataProtection()
    .SetApplicationName("CodeDream.Qldt")
    .PersistKeysToFileSystem(new DirectoryInfo(cfg.KhoaBaoVeDir));
if (OperatingSystem.IsWindows()) baoVe.ProtectKeysWithDpapi(protectToLocalMachine: true);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await DbBootstrap.Migrate(db);
    await DbBootstrap.Seed(db);

    // `dotnet run -- seed [--giu]`: nạp dữ liệu mẫu rồi thoát.
    if (args.FirstOrDefault() == "seed")
    {
        await SeedDemo.Run(db, giuDuLieu: args.Contains("--giu"));
        return;
    }
}

app.Use(Api.ErrorMiddleware);
app.UseCors();
app.MapAppEndpoints();
app.Run();
