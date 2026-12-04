using CodeDream.HocCode.AI;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using Microsoft.AspNetCore.Authentication.Cookies;
using CodeDream.HocCode.KiemThu;
using CodeDream.HocCode.PhieuLuu;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Thương hiệu: tên lấy từ cấu hình (appsettings.json: CodeDream; `--environment DeepCode` → appsettings.DeepCode.json: DeepCode).
var thuongHieu = builder.Configuration.GetSection("ThuongHieu").Get<ThuongHieuOptions>() ?? new();
builder.Services.AddSingleton(thuongHieu);
PromptBuilder.TenTrungTam = thuongHieu.Ten;
string Goc(params string[] p) => Path.Combine([builder.Environment.ContentRootPath, .. p]);
if (!string.IsNullOrEmpty(thuongHieu.ThuMucGiaoDien))
    builder.Environment.WebRootPath = Goc(thuongHieu.ThuMucGiaoDien);

// Mỗi lượt gọi tối đa 15s: model quá tải thì còn đủ thời gian lùi xuống model khác trong hạn 40s của cả câu.
builder.Services.AddHttpClient("ai", c => c.Timeout = TimeSpan.FromSeconds(15));
builder.Services.AddSingleton(TimeProvider.System);
// Điền API key vào file này (tạo sẵn với ô trống ở lần chạy đầu). Sửa xong thì khởi động lại server.
builder.Services.AddSingleton(ApiKeyFile.DocHoacTao(Goc(thuongHieu.FileApiKeys)));
builder.Services.AddSingleton<IProviderRegistry, ProviderRegistry>();
builder.Services.Configure<TroGiangOptions>(builder.Configuration.GetSection("TroGiang"));
builder.Services.AddSingleton<IPostConfigureOptions<TroGiangOptions>, ChonNhaCungCap>();
// Gemini/Claude chọn trên dropdown ở thanh trên cùng (thầy cô, quản trị); lưu ở du-lieu/nha-cung-cap.json.
// Bộ kiểm thử (kiem-thu) không đọc lựa chọn trên web: chạy đúng cấu hình truyền vào dòng lệnh.
builder.Services.AddSingleton(sp => new NhaCungCapHienTai(sp.GetRequiredService<IOptions<TroGiangOptions>>().Value,
    sp.GetRequiredService<ApiKeyFile>(),
    args.FirstOrDefault() == "kiem-thu" ? null : Goc(thuongHieu.ThuMucDuLieu, "nha-cung-cap.json"),
    sp.GetRequiredService<ILogger<NhaCungCapHienTai>>(), sp.GetRequiredService<IProviderRegistry>().CoKey));
// Bộ kiểm thử Robo dùng 2 bài riêng (KiemThu/bai-kiem-thu.json), không hiện trên web.
// Bài thầy cô sửa / thêm ở trang Soạn bài (/thay-co/soan-bai.html) lưu ở du-lieu/soan-bai (không ghi vào Data/ trong repo)
// và phủ lên kho bài lúc khởi động, sau mỗi lần lưu thì có hiệu lực ngay. Bộ kiểm thử Robo chỉ dùng kho gốc.
builder.Services.AddSingleton(sp => new CodeDream.HocCode.SoanBai.SoanBaiStore(
    BaiHocStore.TuThuMuc(Goc(thuongHieu.ThuMucData),
        args.FirstOrDefault() == "kiem-thu" ? Path.Combine(builder.Environment.ContentRootPath, "KiemThu", "bai-kiem-thu.json") : null),
    args.FirstOrDefault() == "kiem-thu" ? null : Goc(thuongHieu.ThuMucDuLieu, "soan-bai"),
    Goc("..", "..", "NguonBai"), sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILoggerFactory>().CreateLogger("SoanBai")));
builder.Services.AddSingleton(sp => sp.GetRequiredService<CodeDream.HocCode.SoanBai.SoanBaiStore>().Kho);
builder.Services.AddSingleton(_ => GoiYSoanSanStore.TuFile(Goc(thuongHieu.ThuMucData, "goi-y-chung.json")));
// Robo phiêu lưu (bản thử, trang phieu-luu.html): màn chơi dùng chung cho mọi thương hiệu.
builder.Services.AddSingleton(_ => PhieuLuuStore.TuThuMuc(Goc("PhieuLuu")));
// Lộ trình chèn màn game vào chương (theo thương hiệu) và sao game của từng tài khoản.
builder.Services.AddSingleton(_ => LoTrinhPhieuLuu.TuFile(Goc(thuongHieu.ThuMucData, "phieu-luu.json")));
builder.Services.AddSingleton(_ => new TienDoPhieuLuuStore(Goc(thuongHieu.ThuMucDuLieu, "phieu-luu")));
builder.Services.AddSingleton<PhieuLuuDichVu>();
builder.Services.AddSingleton(sp => new PhienStore(sp.GetRequiredService<TimeProvider>(), Goc(thuongHieu.ThuMucDuLieu, "phien")));
builder.Services.AddSingleton<ThongKeToken>();
builder.Services.AddSingleton<TroGiangService>();
builder.Services.Configure<ChayCodeOptions>(builder.Configuration.GetSection("ChayCode"));
// Máy chấm SQL: MySQL riêng do web tự bật (hoặc MySQL có sẵn theo Sql:ChuoiKetNoiQuanTri).
builder.Services.Configure<SqlOptions>(builder.Configuration.GetSection("Sql"));
builder.Services.AddSingleton<MaySql>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<MaySql>());
builder.Services.AddSingleton<BoChayCode>();
builder.Services.AddSingleton<ChamBai>();

// Liên kết QLĐT: đăng nhập bằng tài khoản QLĐT, lấy lớp/học viên, gửi thông báo.
var lienKet = builder.Configuration.GetSection("LienKetQldt").Get<LienKetQldtOptions>() ?? new();
builder.Services.AddSingleton(lienKet);
builder.Services.AddHttpClient<IQldtClient, QldtClient>(c => c.Timeout = TimeSpan.FromSeconds(15));
builder.Services.AddSingleton(_ => new CodeDream.HocCode.TienDo.BaiNopStore(Goc(thuongHieu.ThuMucDuLieu, "bai-nop")));
builder.Services.AddSingleton(_ => new CodeDream.HocCode.TienDo.DanhDauStore(Goc(thuongHieu.ThuMucDuLieu, "danh-dau")));
// Thử thách mỗi ngày: bài giao mỗi ngày cho từng tài khoản, chuỗi ngày làm đúng (ThuThach/ThuThach.cs).
builder.Services.AddSingleton(_ => new CodeDream.HocCode.ThuThach.ThuThachStore(Goc(thuongHieu.ThuMucDuLieu, "thu-thach")));
builder.Services.AddSingleton<CodeDream.HocCode.ThuThach.ThuThachDichVu>();
// Huy hiệu đã đạt (du-lieu/huy-hieu/<userId>.json) và bảng xếp hạng theo lớp, lớp thầy cô ẩn bảng (du-lieu/xep-hang-an.json).
builder.Services.AddSingleton(_ => new CodeDream.HocCode.XepHang.HuyHieuStore(Goc(thuongHieu.ThuMucDuLieu, "huy-hieu")));
builder.Services.AddSingleton(sp => new CodeDream.HocCode.XepHang.HuyHieuDichVu(sp.GetRequiredService<BaiHocStore>(),
    sp.GetRequiredService<CodeDream.HocCode.TienDo.BaiNopStore>(), sp.GetRequiredService<CodeDream.HocCode.XepHang.HuyHieuStore>(),
    sp.GetRequiredService<CodeDream.HocCode.ThuThach.ThuThachDichVu>(), sp.GetRequiredService<PhienStore>(), sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton(_ => new CodeDream.HocCode.XepHang.AnXepHangStore(Goc(thuongHieu.ThuMucDuLieu, "xep-hang-an.json")));
builder.Services.AddSingleton(sp => new CodeDream.HocCode.XepHang.XepHangDichVu(sp.GetRequiredService<IQldtClient>(),
    sp.GetRequiredService<CodeDream.HocCode.TienDo.BaiNopStore>(), sp.GetRequiredService<CodeDream.HocCode.XepHang.AnXepHangStore>(),
    sp.GetRequiredService<BaiHocStore>(), sp.GetRequiredService<CodeDream.HocCode.XepHang.HuyHieuDichVu>(), sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton(_ => new HoiDapStore(Goc(thuongHieu.ThuMucDuLieu, "hoi-dap.json")));
builder.Services.AddSingleton<HoiDapService>();
builder.Services.AddSingleton<CodeDream.HocCode.TienDo.TienDoLopService>();
// Đề thi / bài kiểm tra (trang /thay-co/de-thi.html và /de-thi.html): đề, bài riêng của đề và lượt làm bài lưu ở du-lieu/de-thi.
builder.Services.AddSingleton(sp => new CodeDream.HocCode.DeThi.DeThiStore(Goc(thuongHieu.ThuMucDuLieu, "de-thi"),
    sp.GetRequiredService<ILoggerFactory>().CreateLogger("DeThi")));
builder.Services.AddSingleton<CodeDream.HocCode.DeThi.DeThiDichVu>();
// Chương nào học sinh được học (QLĐT đặt theo khoá học).
builder.Services.AddSingleton(sp => new QuyenMuc(sp.GetRequiredService<IQldtClient>(), sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILogger<QuyenMuc>>(), sp.GetRequiredService<BaiHocStore>(), thuongHieu.BoQuaMucHocCode));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = thuongHieu.CookieDangNhap;
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.SlidingExpiration = true;
    // API trả 401/403 thay vì chuyển hướng sang trang đăng nhập.
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});

var app = builder.Build();

// `dotnet run --project src/CodeDream.HocCode -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY] [--cham nha-cung-cap:model]`: chạy bộ kiểm thử rồi thoát.
// Thử cấu hình khác mà không sửa file: thêm `--TroGiang:ModelKiemTra=claude:claude-haiku-5-5` (tương tự ModelRe/ModelVua/ModelManh).
if (args.FirstOrDefault() == "kiem-thu")
{
    int? gioiHan = args.SkipWhile(a => a != "--gioi-han").Skip(1).FirstOrDefault() is { } s ? int.Parse(s) : null;
    double? giayNghi = args.SkipWhile(a => a != "--nghi").Skip(1).FirstOrDefault() is { } n ? double.Parse(n, System.Globalization.CultureInfo.InvariantCulture) : null;
    var modelCham = args.SkipWhile(a => a != "--cham").Skip(1).FirstOrDefault();
    return await KiemThuRunner.ChayAsync(app.Services, builder.Environment.ContentRootPath, gioiHan, theoLo: args.Contains("--lo"), giayNghi, modelCham);
}

// Yêu cầu qua Tailscale Funnel/serve hoặc Cloudflare Tunnel đến từ 127.0.0.1: đổi sang IP thật của người dùng, để người
// ở ngoài không bị coi là chính máy chủ (chạy code ngoài hộp cách ly) và mỗi em có bộ đếm đăng nhập sai riêng. Đường mở
// web ra Internet chỉ vào được khi bật trong cấu hình: "TruyCap:ChoFunnel", "TruyCap:ChoCloudflare".
var choFunnel = app.Configuration.GetValue("TruyCap:ChoFunnel", false);
var choCloudflare = app.Configuration.GetValue("TruyCap:ChoCloudflare", false);
app.Use(async (ctx, next) =>
{
    var h = ctx.Request.Headers;
    var (ip, nguon) = CodeDream.HocCode.LienKet.LocMang.IpThat(ctx.Connection.RemoteIpAddress,
        h["X-Forwarded-For"].ToString(), h["Tailscale-Funnel-Request"].ToString(), h["CF-Connecting-IP"].ToString());
    ctx.Connection.RemoteIpAddress = ip;
    if ((nguon == NguonVao.Funnel && !choFunnel) || (nguon == NguonVao.Cloudflare && !choCloudflare))
    {
        ctx.Response.StatusCode = 403;
        ctx.Response.ContentType = "text/plain; charset=utf-8";
        await ctx.Response.WriteAsync($"Web học code của {thuongHieu.Ten} chưa mở cho Internet. Em hỏi thầy cô cách vào nhé.");
        return;
    }
    ctx.Items["QuaInternet"] = nguon != NguonVao.TrucTiep;
    await next();
});

// Chỉ cho chính máy chủ, các máy trong mạng riêng Tailscale (học sinh ở xa), Funnel/Cloudflare (nếu bật ở trên) và — nếu
// bật ChoCungWifi — máy cùng Wi‑Fi vào.
var choCungWifi = app.Configuration.GetValue("TruyCap:ChoCungWifi", false);
if (app.Configuration.GetValue("TruyCap:ChiTailscale", true))
    app.Use(async (ctx, next) =>
    {
        if (ctx.Items["QuaInternet"] is not true && !CodeDream.HocCode.LienKet.LocMang.DuocVao(ctx.Connection.RemoteIpAddress, choCungWifi))
        {
            ctx.Response.StatusCode = 403;
            ctx.Response.ContentType = "text/plain; charset=utf-8";
            await ctx.Response.WriteAsync($"Web học code chỉ mở cho máy trong mạng Tailscale của {thuongHieu.Ten}. Em hỏi thầy cô cách vào nhé.");
            return;
        }
        await next();
    });

// Mã học viên ẩn danh trong cookie: dùng cho phiên chat và hạn mức, không gửi lên API.
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.Cookies.ContainsKey(thuongHieu.CookieAnDanh))
    {
        var id = Guid.NewGuid().ToString("N");
        ctx.Response.Cookies.Append(thuongHieu.CookieAnDanh, id, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(365) });
        ctx.Items["hv"] = id;
    }
    await next();
});

app.UseAuthentication();

// Phải đăng nhập (tài khoản QLĐT) mới xem được bài và dùng Robo. Chưa đăng nhập:
// trang HTML chuyển sang trang đăng nhập, API trả 401. Chỉ để mở trang đăng nhập và file giao diện chung.
string[] khongCanDangNhap = ["/dang-nhap.html", "/quen-mat-khau.html", "/quen-tai-khoan.html", "/app.css", "/app.js", "/favicon.ico",
    "/api/dang-nhap", "/api/quen-mat-khau", "/api/quen-tai-khoan", "/api/dang-xuat", "/api/toi", "/api/qldt/kiem-tra",
    "/api/tich-hop/tuyen-sinh/cham", // máy chủ web tuyển sinh gọi, tự kiểm khoá bên trong
    "/api/tich-hop/qldt/chuong",     // máy chủ QLĐT gọi, tự kiểm khoá bên trong
    "/api/tich-hop/qldt/bai",
    "/api/tich-hop/qldt/tien-do-bai",
    "/api/tich-hop/qldt/tien-do-tuan"];
app.Use(async (ctx, next) =>
{
    var duong = ctx.Request.Path.Value ?? "/";
    if (ctx.User.Identity?.IsAuthenticated == true || khongCanDangNhap.Contains(duong, StringComparer.OrdinalIgnoreCase))
    {
        await next();
        return;
    }
    if (duong.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.StatusCode = 401;
        await ctx.Response.WriteAsJsonAsync(new { loi = "Em cần đăng nhập trước." });
        return;
    }
    var laTrang = duong.EndsWith('/') || duong.EndsWith(".html", StringComparison.OrdinalIgnoreCase);
    if (laTrang)
    {
        ctx.Response.Redirect("/dang-nhap.html?tiep=" + Uri.EscapeDataString(duong + ctx.Request.QueryString));
        return;
    }
    await next(); // css/js/worker của trang: không chứa dữ liệu bài học
});

// Trang HTML: điền tên thương hiệu vào chữ giữ chỗ {{THUONG_HIEU}} (mọi web, kể cả CodeDream) và gắn phiên bản cho js/css.
var trang = new TrangTheoThuongHieu(app.Environment.WebRootFileProvider, thuongHieu);
{
    app.Use(async (ctx, next) =>
    {
        if ((HttpMethods.IsGet(ctx.Request.Method) || HttpMethods.IsHead(ctx.Request.Method)) && trang.Lay(ctx.Request.Path.Value ?? "/") is { } noi)
        {
            ctx.Response.ContentType = "text/html; charset=utf-8";
            ctx.Response.Headers.CacheControl = "no-cache";
            if (HttpMethods.IsGet(ctx.Request.Method)) await ctx.Response.WriteAsync(noi);
            return;
        }
        await next();
    });
}

// Chưa biết học sinh học lớp nào (QLĐT lỗi, chưa có kết quả cũ): mọi API cần quyền bài trả 503 với lời nhắn rõ ràng.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (CodeDream.HocCode.LienKet.ChuaTaiDuocQuyenException e) when (!ctx.Response.HasStarted)
    {
        ctx.Response.StatusCode = 503;
        await ctx.Response.WriteAsJsonAsync(new { loi = e.Message });
    }
});

// js/css có phiên bản (/v/<phiên bản>/app.js, xem TrangTheoThuongHieu.GanPhienBan): trả file thật, trình duyệt giữ một năm.
// Phiên bản cũ (trang mở từ trước khi sửa code) vẫn trả file mới nhưng không cho giữ.
app.Use(async (ctx, next) =>
{
    if (TrangTheoThuongHieu.TachPhienBan(ctx.Request.Path.Value ?? "") is { } t)
    {
        ctx.Request.Path = t.Duong;
        ctx.Items["GiuLau"] = t.PhienBan == trang.PhienBan();
    }
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    // Trang và code giao diện gọi thẳng (không có phiên bản) luôn hỏi lại server (304 nếu chưa đổi), để chặn đăng nhập
    // và bản sửa mới có hiệu lực ngay thay vì trình duyệt dùng bản cũ trong cache.
    OnPrepareResponse = c =>
    {
        if (c.Context.Items["GiuLau"] is true)
            c.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        else if (Path.GetExtension(c.File.Name).ToLowerInvariant() is ".html" or ".js" or ".css")
            c.Context.Response.Headers.CacheControl = "no-cache";
    },
});

var api = app.MapGroup("/api");

// Học sinh chỉ thấy các chương khoá học của em được mở (bài không thuộc chương nào luôn hiện).
api.MapGet("/bai-hoc", async (BaiHocStore s, QuyenMuc q, HttpContext ctx) =>
{
    var muc = await q.MucDuocHocAsync(NguoiDungHienTai.Tu(ctx.User), ctx.RequestAborted);
    return s.DanhSach().Where(b => QuyenMuc.DuocHoc(muc, b.Chuong)).ToList();
});
api.MapGet("/chuong", async (BaiHocStore s, QuyenMuc q, HttpContext ctx) =>
{
    var muc = await q.MucDuocHocAsync(NguoiDungHienTai.Tu(ctx.User), ctx.RequestAborted);
    return s.DanhSachChuong().Where(c => QuyenMuc.DuocHoc(muc, c.Id)).ToList();
});
// Chỉ gửi ví dụ công khai; test ẩn ở lại máy chủ, chỉ báo số lượng.
api.MapGet("/bai-hoc/{id}", async (string id, BaiHocStore s, QuyenMuc q, HttpContext ctx) =>
{
    if (s.Lay(id) is not { } b) return Results.NotFound();
    if (!QuyenMuc.DuocHoc(await q.MucDuocHocAsync(NguoiDungHienTai.Tu(ctx.User), ctx.RequestAborted), b.Chuong))
        return Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403);
    var json = System.Text.Json.JsonSerializer.SerializeToNode(b, System.Text.Json.JsonSerializerOptions.Web)!.AsObject();
    json["soTestAn"] = s.SoTestAn(id);
    json["coKiemTra"] = s.ChuongTrinhKiemTra(id) is not null;
    json.Remove("goiYSoanSan");   // gợi ý bậc cao chỉ máy chủ giữ, học sinh không xem trước được
    return Results.Ok(json);
});

api.MapPost("/tro-giang/hoi", async (YeuCauHoi yc, HttpContext ctx, TroGiangService svc, QuyenMuc q, BaiHocStore s, ILogger<Program> log,
    CodeDream.HocCode.DeThi.DeThiDichVu dt) =>
{
    if (!await q.DuocHocBaiAsync(NguoiDungHienTai.Tu(ctx.User), s, yc.BaiId, ctx.RequestAborted))
        return Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403);
    if (DangThiRobo(ctx, dt)) return LoiDangThiRobo();
    // Đã đăng nhập thì phiên chat và hạn mức tính theo tài khoản, không theo trình duyệt.
    var hv = NguoiDungHienTai.Tu(ctx.User)?.UserId.ToString() ?? ctx.Request.Cookies[thuongHieu.CookieAnDanh] ?? ctx.Items["hv"] as string ?? "an-danh";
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

// Như /tro-giang/hoi nhưng trả từng dòng JSON (NDJSON) trong lúc chờ: {"loai":"buoc",...} báo Robo đang nghĩ / viết bao nhiêu chữ /
// kiểm tra; dòng cuối {"loai":"xong","traLoi":{...}} hoặc {"loai":"loi","loi":"...","ma":429}.
// Không gửi nội dung câu trả lời trước khi kiểm tra lộ đáp án xong.
api.MapPost("/tro-giang/hoi-truc-tiep", async (YeuCauHoi yc, HttpContext ctx, TroGiangService svc, QuyenMuc q, BaiHocStore s, ILogger<Program> log,
    CodeDream.HocCode.DeThi.DeThiDichVu dt) =>
{
    // Chặn trước khi mở luồng NDJSON: trả 403 JSON thường như các API khác.
    if (!await q.DuocHocBaiAsync(NguoiDungHienTai.Tu(ctx.User), s, yc.BaiId, ctx.RequestAborted))
    {
        await Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403).ExecuteAsync(ctx);
        return;
    }
    if (DangThiRobo(ctx, dt))
    {
        await LoiDangThiRobo().ExecuteAsync(ctx);
        return;
    }
    var hv = NguoiDungHienTai.Tu(ctx.User)?.UserId.ToString() ?? ctx.Request.Cookies[thuongHieu.CookieAnDanh] ?? ctx.Items["hv"] as string ?? "an-danh";
    ctx.Response.ContentType = "application/x-ndjson; charset=utf-8";
    ctx.Response.Headers.CacheControl = "no-cache";
    ctx.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpResponseBodyFeature>()?.DisableBuffering();
    var json = ctx.RequestServices.GetRequiredService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>().Value.SerializerOptions;

    // Service báo bước theo kiểu đồng bộ; một vòng riêng ghi ra response theo thứ tự.
    var hang = System.Threading.Channels.Channel.CreateUnbounded<object>(new() { SingleReader = true });
    var ghi = Task.Run(async () =>
    {
        await foreach (var o in hang.Reader.ReadAllAsync())
        {
            await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(o, json) + "\n", ctx.RequestAborted);
            await ctx.Response.Body.FlushAsync(ctx.RequestAborted);
        }
    });
    try
    {
        var tl = await svc.HoiAsync(yc, hv, ctx.Connection.RemoteIpAddress?.ToString(), ctx.RequestAborted,
            b => hang.Writer.TryWrite(new { loai = "buoc", buoc = b.Buoc, soChu = b.SoChu }));
        hang.Writer.TryWrite(new { loai = "xong", traLoi = tl });
    }
    catch (HetHanMucException e) { hang.Writer.TryWrite(new { loai = "loi", loi = e.Message, ma = 429 }); }
    catch (ArgumentException e) { hang.Writer.TryWrite(new { loai = "loi", loi = e.Message, ma = 400 }); }
    catch (ModelException e)
    {
        log.LogWarning(e, "Lỗi gọi model");
        hang.Writer.TryWrite(new { loai = "loi", loi = "Robo đang bận một chút, em thử lại sau ít phút nhé.", ma = 503 });
    }
    finally
    {
        hang.Writer.Complete();
        try { await ghi; } catch (Exception) when (ctx.RequestAborted.IsCancellationRequested) { } // học sinh đóng trang giữa chừng
    }
});

// Các tin đã hiện trong khung chat Robo của bài này (mở lại bài vẫn thấy).
api.MapGet("/tro-giang/lich-su", async (string baiId, HttpContext ctx, TroGiangService svc, QuyenMuc q, BaiHocStore s) =>
{
    if (!await q.DuocHocBaiAsync(NguoiDungHienTai.Tu(ctx.User), s, baiId, ctx.RequestAborted))
        return Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403);
    var hv = NguoiDungHienTai.Tu(ctx.User)?.UserId.ToString() ?? ctx.Request.Cookies[thuongHieu.CookieAnDanh] ?? ctx.Items["hv"] as string ?? "an-danh";
    return Results.Ok(svc.LichSuChat(hv, baiId));
});

// Số lần "Phân tích lỗi sai" còn lại ở một bài (để nút hiện "3/3" ngay khi mở bài). tong = 0: không giới hạn.
api.MapGet("/tro-giang/luot-phan-tich", async (string baiId, HttpContext ctx, TroGiangService svc, QuyenMuc q, BaiHocStore s) =>
{
    if (!await q.DuocHocBaiAsync(NguoiDungHienTai.Tu(ctx.User), s, baiId, ctx.RequestAborted))
        return Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403);
    var hv = NguoiDungHienTai.Tu(ctx.User)?.UserId.ToString() ?? ctx.Request.Cookies[thuongHieu.CookieAnDanh] ?? ctx.Items["hv"] as string ?? "an-danh";
    var (conLai, tong) = svc.LuotPhanTich(hv, baiId);
    return Results.Ok(new { conLai, tong });
});

api.MapGet("/trang-thai", (IProviderRegistry r, NhaCungCapHienTai hienTai, HttpContext ctx) =>
{
    var o = hienTai.CauHinh;
    var ncc = r.Lay(o.NhaCungCap);
    return new
    {
        nhaCungCap = ncc.Ten,
        cheDoThu = ncc.LaCheDoThu,
        chiaNac = o.ChiaNacModel,
        model = new { re = o.ModelRe, vua = o.ModelVua, manh = o.ModelManh, kiemTra = o.ChonKiemTra() is var k ? $"{k.NhaCungCap}:{k.Model}" : "" },
        // Chỉ thầy cô, quản trị đổi được nhà cung cấp (đổi cho cả web).
        duocDoi = NguoiDungHienTai.Tu(ctx.User)?.LaNguoiDay == true,
        luaChon = hienTai.DanhSach.Select(t => new { ten = t, coKey = r.CoKey(t) }),
    };
});

api.MapPost("/nha-cung-cap", (YeuCauDoiNhaCungCap yc, NhaCungCapHienTai hienTai, IProviderRegistry r, HttpContext ctx) =>
{
    if (NguoiDungHienTai.Tu(ctx.User)?.LaNguoiDay != true)
        return Results.Json(new { loi = "Chỉ thầy cô hoặc quản trị mới đổi được model của Robo." }, statusCode: 403);
    var ten = (yc.NhaCungCap ?? "").Trim();
    if (!hienTai.DanhSach.Contains(ten, StringComparer.OrdinalIgnoreCase))
        return Results.BadRequest(new { loi = "Nhà cung cấp không hợp lệ." });
    if (!r.CoKey(ten))
        return Results.BadRequest(new { loi = $"Chưa có API key của {ten} trong api-keys.json." });
    hienTai.Doi(ten);
    return Results.Ok(new { nhaCungCap = hienTai.Ten });
});

api.MapGet("/thong-ke", (ThongKeToken t) => t.Xem());

api.MapGet("/ngon-ngu", (BoChayCode b) => b.DanhSach());

// Cấu trúc + dữ liệu một CSDL công khai của bài SQL (hiện trong đề và gợi ý tên bảng/cột). CSDL ẩn (_an) không xem được.
api.MapGet("/sql/csdl/{ten}", async (string ten, MaySql sql, HttpContext ctx) =>
{
    try { return Results.Ok(await sql.CauTrucAsync(ten, ctx.RequestAborted)); }
    catch (ArgumentException e) { return Results.NotFound(new { loi = e.Message }); }
    catch (InvalidOperationException e) { return Results.Json(new { loi = e.Message }, statusCode: 503); }
});

api.MapHoiDap();
api.MapPhieuLuu();
CodeDream.HocCode.SoanBai.SoanBaiEndpoints.MapSoanBai(api);
CodeDream.HocCode.DeThi.DeThiEndpoints.MapDeThi(api);
CodeDream.HocCode.XepHang.XepHangEndpoints.MapXepHang(api);

// Học sinh đang làm bài kiểm tra có bài này (còn giờ): nộp bài kiểu thường (trả cả dữ liệu test ẩn) tạm khoá cho bài đó.
static bool DangThi(HttpContext ctx, CodeDream.HocCode.DeThi.DeThiDichVu dt, string? baiId) =>
    NguoiDungHienTai.Tu(ctx.User) is { LaHocSinh: true } nd && dt.DangThiBai(nd.UserId, baiId);
static IResult LoiDangThi() => Results.Json(new { loi = CodeDream.HocCode.DeThi.DeThiDichVu.LoiDangThi }, statusCode: 403);
// Học sinh đang làm một bài kiểm tra bất kỳ: Robo (hỏi, "Phân tích lỗi sai") khoá ở mọi bài.
static bool DangThiRobo(HttpContext ctx, CodeDream.HocCode.DeThi.DeThiDichVu dt) =>
    NguoiDungHienTai.Tu(ctx.User) is { LaHocSinh: true } nd && dt.DangThi(nd.UserId);
static IResult LoiDangThiRobo() => Results.Json(new { loi = CodeDream.HocCode.DeThi.DeThiDichVu.LoiDangThiRobo }, statusCode: 403);

// Chạy code trên chính máy này: chỉ nhận request từ localhost (không phải sandbox).
// Chạy/nộp code: có hộp cách ly thì mọi người đã đăng nhập đều dùng được (code chạy trong hộp, không đụng máy chủ);
// không có hộp thì chỉ cho chính máy chủ (code chạy thẳng trên máy).
// SQL luôn chạy trong MySQL với tài khoản tạm chỉ thấy một CSDL, nên ai đã vào web cũng chạy được.
static bool DuocChayCode(HttpContext ctx, BoChayCode b, string ngonNgu = "") => QuyenChay.Duoc(ctx, b, ngonNgu);

api.MapPost("/chay", async (YeuCauChay yc, HttpContext ctx, BoChayCode b) =>
{
    if (!DuocChayCode(ctx, b, yc.NgonNgu))
        return Results.Json(new { loi = "Chỉ chạy code được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly)." }, statusCode: 403);
    try
    {
        return Results.Ok(await b.ChayAsync(yc.NgonNgu, yc.Code, yc.DauVao, ctx.RequestAborted));
    }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
    catch (InvalidOperationException e) { return Results.Json(new { loi = e.Message }, statusCode: 503); }
});

// Nộp bài có test ẩn: chấm ở máy chủ. Như /chay, chỉ nhận từ localhost vì máy chủ chưa có sandbox.
// Tiến độ của người đang đăng nhập: trạng thái từng bài (dung | sai; không có = chưa làm) và lịch sử nộp từng bài.
api.MapGet("/tien-do", (HttpContext ctx, CodeDream.HocCode.TienDo.BaiNopStore nop) =>
    NguoiDungHienTai.Tu(ctx.User) is { } toi ? Results.Ok(nop.TrangThai(toi.UserId)) : Results.Ok(new Dictionary<string, object>()));

api.MapGet("/bai-nop/{baiId}", (string baiId, HttpContext ctx, CodeDream.HocCode.TienDo.BaiNopStore nop) =>
    NguoiDungHienTai.Tu(ctx.User) is { } toi
        ? Results.Ok(nop.LichSu(toi.UserId, baiId))
        : Results.Ok(Array.Empty<CodeDream.HocCode.TienDo.BaiNop>()));

// Bài đánh dấu ★ của người đang đăng nhập (nổi bật trong danh sách bài, để quay lại làm sau).
api.MapGet("/danh-dau", (HttpContext ctx, CodeDream.HocCode.TienDo.DanhDauStore st) =>
    NguoiDungHienTai.Tu(ctx.User) is { } toi ? Results.Ok(st.Lay(toi.UserId)) : Results.Ok(Array.Empty<string>()));

api.MapPut("/danh-dau/{baiId}", (string baiId, YeuCauDanhDau yc, HttpContext ctx, CodeDream.HocCode.TienDo.DanhDauStore st, BaiHocStore s) =>
{
    if (NguoiDungHienTai.Tu(ctx.User) is not { } toi) return Results.Json(new { loi = "Em cần đăng nhập để đánh dấu bài." }, statusCode: 401);
    if (s.Lay(baiId) is not { } bai) return Results.NotFound(new { loi = "Không có bài học này." });
    st.Dat(toi.UserId, bai.Id, yc.DanhDau);
    return Results.Ok(new { danhDau = yc.DanhDau });
});

// Thử thách mỗi ngày của người đang đăng nhập: bài hôm nay (giao lần đầu hỏi trong ngày), chuỗi ngày, lịch tháng ?thang=yyyy-MM.
api.MapGet("/thu-thach", async (string? thang, HttpContext ctx, CodeDream.HocCode.ThuThach.ThuThachDichVu tt, QuyenMuc q) =>
    NguoiDungHienTai.Tu(ctx.User) is { } toi
        ? Results.Ok(tt.Lay(toi.UserId, await q.MucDuocHocAsync(toi, ctx.RequestAborted), thang))
        : Results.Json(new { loi = "Em đăng nhập để nhận thử thách mỗi ngày nhé." }, statusCode: 401));

api.MapPost("/nop", async (YeuCauNop yc, HttpContext ctx, ChamBai cham, BoChayCode b, CodeDream.HocCode.TienDo.BaiNopStore nop,
    QuyenMuc q, BaiHocStore s, CodeDream.HocCode.DeThi.DeThiDichVu dt) =>
{
    if (!await q.DuocHocBaiAsync(NguoiDungHienTai.Tu(ctx.User), s, yc.BaiId, ctx.RequestAborted))
        return Results.Json(new { loi = QuyenMuc.LoiChuaMo }, statusCode: 403);
    if (DangThi(ctx, dt, yc.BaiId)) return LoiDangThi();
    if (!DuocChayCode(ctx, b, yc.NgonNgu))
        return Results.Json(new { loi = "Chỉ chấm bài được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly)." }, statusCode: 403);
    var lucNop = TimeProvider.System.GetUtcNow();   // giờ bấm nộp, không phải giờ chấm xong
    try
    {
        var kq = await cham.NopAsync(yc.BaiId, yc.NgonNgu, yc.Code, ctx.RequestAborted);
        // Lưu lần nộp theo tài khoản: kết quả do máy chủ chấm nên học sinh không tự sửa được trạng thái bài.
        if (NguoiDungHienTai.Tu(ctx.User) is { } toi)
            nop.Ghi(toi.UserId, yc.BaiId, yc.NgonNgu, yc.Code, kq.TomTat.Loai, kq.TomTat.SoDung, kq.TomTat.Tong,
                kq.Tests.Count == 0 ? 0 : kq.Tests.Max(t => t.ThoiGianMs), lucNop);
        // Bài đang nằm trong một đề chưa đóng: che đầu vào / đáp án test ẩn (thầy cô vẫn thấy đủ).
        if (NguoiDungHienTai.Tu(ctx.User) is not { LaNguoiDay: true } && dt.BaiTrongDeChuaDong(yc.BaiId))
            kq = CodeDream.HocCode.DeThi.DeThiDichVu.CheTestAn(kq);
        return Results.Ok(kq);
    }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
    catch (InvalidOperationException e) { return Results.Json(new { loi = e.Message }, statusCode: 503); }
});

// Web tư vấn tuyển sinh (máy chủ gọi máy chủ) gửi code bài test đầu vào kèm bộ test của nó để chấm.
// Khoá bằng header X-Tich-Hop-Key = ô TuyenSinh.KhoaTichHop trong api-keys.json. Trang test là công khai nên
// chỉ chấm khi có hộp cách ly Docker, trừ khi bật TuyenSinh.ChoChamKhongCachLy để thử trên máy cá nhân.
api.MapPost("/tich-hop/tuyen-sinh/cham", async (YeuCauChamTuyenSinh yc, HttpContext ctx, BoChayCode b, ApiKeyFile keys) =>
{
    var khoa = keys.TuyenSinh.KhoaTichHop;
    if (string.IsNullOrWhiteSpace(khoa))
        return Results.Json(new { loi = "Chưa bật tích hợp web tuyển sinh (TuyenSinh.KhoaTichHop trong api-keys.json)." }, statusCode: 503);
    var gui = ctx.Request.Headers["X-Tich-Hop-Key"].ToString();
    if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(gui), System.Text.Encoding.UTF8.GetBytes(khoa)))
        return Results.Json(new { loi = "Sai khoá tích hợp." }, statusCode: 401);
    if (yc.NgonNgu is not ("python" or "cpp")) return Results.BadRequest(new { loi = "Bài test chỉ nhận Python hoặc C++." });
    if (!b.CoCachLy && !keys.TuyenSinh.ChoChamKhongCachLy)
        return Results.Json(new { loi = "Máy chấm chưa bật hộp cách ly Docker." }, statusCode: 503);
    if (yc.Tests is not { Count: > 0 and <= 30 }) return Results.BadRequest(new { loi = "Cần 1–30 test." });
    try
    {
        var kq = await b.ChayAsync(yc.NgonNgu, yc.Code, yc.Tests.Select(t => t.DauVao).ToList(), ctx.RequestAborted,
            choPhepTrinhDuyet: true, toiDaTest: 30, batBuocCachLy: !keys.TuyenSinh.ChoChamKhongCachLy);
        var ds = yc.Tests.Select((t, i) =>
        {
            var r = i < kq.Count ? kq[i] : kq.Count == 1 && kq[0].LoaiLoi == "CE" ? kq[0] : new KetQuaChay("", "RE", "Không chạy được.", 0);
            var loai = r.LoaiLoi ?? (ChamBai.Khop(r.DauRa, t.MongDoi, yc.SoSanh ?? "token") ? "AC" : "WA");
            static string? Cat(string? s) => s is null || s.Length <= 500 ? s : s[..500] + "...";
            return new { loai, thoiGianMs = r.ThoiGianMs, dauRa = Cat(r.DauRa), loi = Cat(r.ThongBaoLoi) };
        }).ToList();
        return Results.Ok(new { tests = ds, soDung = ds.Count(t => t.loai == "AC"), tong = ds.Count });
    }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
    catch (InvalidOperationException e) { return Results.Json(new { loi = e.Message }, statusCode: 503); }
});

// QLĐT (máy chủ gọi máy chủ) lấy danh sách chương để dựng ma trận khoá học × chương ở trang Khoá học.
// Khoá bằng header X-Tich-Hop-Key = ô Qldt.KhoaTichHop trong api-keys.json (QLĐT: TICH_HOP_HOC_CODE_KEY).
api.MapGet("/tich-hop/qldt/chuong", (HttpContext ctx, BaiHocStore s, ApiKeyFile keys) =>
    KhoaTichHopQldt.KiemTra(ctx, keys) ?? Results.Ok(ChuongTichHop.DanhSach(s)));

// QLĐT (máy chủ gọi máy chủ) lấy chương + danh sách bài để thầy cô chọn bài giao BTVN (ô "BTVN trên web học code").
// Chỉ id, tên, chương, thứ tự: không kèm đề, test ẩn, lời giải. Cùng khoá X-Tich-Hop-Key như /tich-hop/qldt/chuong.
api.MapGet("/tich-hop/qldt/bai", (HttpContext ctx, BaiHocStore s, ApiKeyFile keys) =>
    KhoaTichHopQldt.KiemTra(ctx, keys) ?? Results.Ok(BaiTichHop.DanhSach(s)));

// QLĐT (máy chủ gọi máy chủ) hỏi tiến độ BTVN để nhắc học sinh / báo phụ huynh qua Zalo OA:
// {user_ids: QLĐT user id[], bai_ids: mã bài[]} → mỗi tài khoản: xong/tong và trạng thái từng bài (dung | sai | chua).
// Cùng khoá X-Tich-Hop-Key như /tich-hop/qldt/chuong.
api.MapPost("/tich-hop/qldt/tien-do-bai", (HttpContext ctx, CodeDream.HocCode.LienKet.TienDoBaiYeuCau yc,
    CodeDream.HocCode.TienDo.BaiNopStore nop, BaiHocStore s, ApiKeyFile keys) =>
{
    if (KhoaTichHopQldt.KiemTra(ctx, keys) is { } loiKhoa) return loiKhoa;
    try { return Results.Ok(CodeDream.HocCode.LienKet.TienDoBaiTichHop.Tinh(yc, nop, s)); }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
});

// QLĐT (máy chủ gọi máy chủ) hỏi tiến độ theo tuần để vẽ biểu đồ: {userIds (≤200), baiIds (null/rỗng = mọi bài), soTuan (1..26, mặc định 8)}
// → {tuan: thứ Hai đầu mỗi tuần "yyyy-MM-dd" (giờ VN, cũ → mới), hocSinh: {userId: [{soNop, soDungMoi}] cùng độ dài tuan}}.
// Cùng khoá X-Tich-Hop-Key như /tich-hop/qldt/tien-do-bai.
api.MapPost("/tich-hop/qldt/tien-do-tuan", (HttpContext ctx, CodeDream.HocCode.LienKet.TienDoTuanYeuCau yc,
    CodeDream.HocCode.TienDo.BaiNopStore nop, TimeProvider gio, ApiKeyFile keys) =>
{
    if (KhoaTichHopQldt.KiemTra(ctx, keys) is { } loiKhoa) return loiKhoa;
    try { return Results.Ok(CodeDream.HocCode.LienKet.TienDoTuanTichHop.Tinh(yc, nop, gio.GetUtcNow())); }
    catch (ArgumentException e) { return Results.BadRequest(new { loi = e.Message }); }
});

app.Run();
return 0;

public partial class Program;

record YeuCauChay(string NgonNgu, string Code, List<string> DauVao);
record YeuCauNop(string BaiId, string NgonNgu, string Code);
record YeuCauDanhDau(bool DanhDau);
record TestTuyenSinh(string DauVao, string MongDoi);
record YeuCauChamTuyenSinh(string NgonNgu, string Code, List<TestTuyenSinh> Tests, string? SoSanh);
record YeuCauDoiNhaCungCap(string? NhaCungCap);
