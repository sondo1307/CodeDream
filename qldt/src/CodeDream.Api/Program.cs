using CodeDream.Api.Data;
using CodeDream.Api.Endpoints;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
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
