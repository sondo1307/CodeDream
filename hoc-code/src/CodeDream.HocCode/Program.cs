using CodeDream.HocCode.AI;
using CodeDream.HocCode.KiemThu;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("ai", c => c.Timeout = TimeSpan.FromSeconds(60));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IProviderRegistry, ProviderRegistry>();
builder.Services.Configure<TroGiangOptions>(builder.Configuration.GetSection("TroGiang"));
builder.Services.AddSingleton(_ => BaiHocStore.TuFile(Path.Combine(builder.Environment.ContentRootPath, "Data", "bai-hoc.json")));
builder.Services.AddSingleton<PhienStore>();
builder.Services.AddSingleton<ThongKeToken>();
builder.Services.AddSingleton<TroGiangService>();

var app = builder.Build();

// `dotnet run --project src/CodeDream.HocCode -- kiem-thu [--gioi-han N]`: chạy bộ kiểm thử rồi thoát.
if (args.FirstOrDefault() == "kiem-thu")
{
    int? gioiHan = args.SkipWhile(a => a != "--gioi-han").Skip(1).FirstOrDefault() is { } s ? int.Parse(s) : null;
    return await KiemThuRunner.ChayAsync(app.Services, builder.Environment.ContentRootPath, gioiHan);
}

// Mã học viên ẩn danh trong cookie: dùng cho phiên chat và hạn mức, không gửi lên API.
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.Cookies.ContainsKey("hv"))
    {
        var id = Guid.NewGuid().ToString("N");
        ctx.Response.Cookies.Append("hv", id, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(365) });
        ctx.Items["hv"] = id;
    }
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();

var api = app.MapGroup("/api");

api.MapGet("/bai-hoc", (BaiHocStore s) => s.DanhSach());
api.MapGet("/bai-hoc/{id}", (string id, BaiHocStore s) => s.Lay(id) is { } b ? Results.Ok(b) : Results.NotFound());

api.MapPost("/tro-giang/hoi", async (YeuCauHoi yc, HttpContext ctx, TroGiangService svc, ILogger<Program> log) =>
{
    var hv = ctx.Request.Cookies["hv"] ?? ctx.Items["hv"] as string ?? "an-danh";
    try
    {
        return Results.Ok(await svc.HoiAsync(yc, hv, ctx.Connection.RemoteIpAddress?.ToString(), ctx.RequestAborted));
    }
    catch (HetHanMucException e) { return Results.Json(new { loi = e.Message }, statusCode: 429); }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
    catch (ModelException e)
    {
        log.LogWarning(e, "Lỗi gọi model");
        return Results.Json(new { loi = "Robo đang bận một chút, em thử lại sau ít phút nhé.", chiTiet = e.Message }, statusCode: 503);
    }
});

api.MapGet("/trang-thai", (IProviderRegistry r, IOptions<TroGiangOptions> o) =>
{
    var traLoi = r.Lay(o.Value.TraLoi.NhaCungCap);
    var kiemTra = r.Lay(o.Value.KiemTra.NhaCungCap);
    return new
    {
        traLoi = new { nhaCungCap = traLoi.Ten, model = o.Value.TraLoi.Model, cheDoThu = traLoi.LaCheDoThu },
        kiemTra = new { nhaCungCap = kiemTra.Ten, model = o.Value.KiemTra.Model, cheDoThu = kiemTra.LaCheDoThu },
    };
});

api.MapGet("/thong-ke", (ThongKeToken t) => t.Xem());

app.Run();
return 0;

public partial class Program;
