using CodeDream.HocOnline;
using CodeDream.HocOnline.CauHinh;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.NhanDien;
using CodeDream.HocOnline.Qldt;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);
string Goc(string p) => Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, p));

var fileBiMat = BiMat.Nap(builder);
var thuongHieu = builder.Configuration["ThuongHieu"] is { Length: > 0 } th ? th : "CodeDream";
var lk = builder.Configuration.GetSection("LiveKit").Get<LiveKitOptions>() ?? new();
var ghiHinh = builder.Configuration.GetSection("GhiHinh").Get<GhiHinhOptions>() ?? new();
var thuMucDuLieu = Goc(builder.Configuration["ThuMucDuLieu"] ?? "du-lieu");

builder.Services.AddSingleton(lk);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<MaTruyCap>();
builder.Services.AddHttpClient<QuanTriPhong>(c => c.Timeout = TimeSpan.FromSeconds(10));
// QldtClient giữ bộ nhớ đệm 2 phút nên dùng chung một đối tượng (HttpClient riêng, làm mới kết nối mỗi 5 phút).
builder.Services.AddSingleton(sp => new QldtClient(
    new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) }) { Timeout = TimeSpan.FromSeconds(15) },
    sp.GetRequiredService<IConfiguration>(), sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton<IQldtClient>(sp => sp.GetRequiredService<QldtClient>());
builder.Services.AddSingleton<QuyenLop>();
// (v4, v6) Giám sát AI (mục 23–29, 40–47): cài đặt lớp, cảnh báo, bằng chứng, mẫu có nhãn ở du-lieu/nhan-dien/.
// (v6) Mọi mô hình chạy trong trình duyệt học sinh; máy chủ không chạy mô hình nào (không còn sidecar), chỉ hợp nhất nhãn + số.
var nhanDien = builder.Configuration.GetSection("NhanDien").Get<NhanDienOptions>() ?? new();
builder.Services.AddSingleton(nhanDien);
builder.Services.AddSingleton(sp => new KhoAi(Path.Combine(thuMucDuLieu, "nhan-dien"), nhanDien, sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILogger<KhoAi>>()));
// (v6, mục 43.1) Từ khoá học sinh được gửi = danh sách trong wwwroot/nhan-dien/cau-hinh.json (bản chuẩn duy nhất, trình duyệt cũng đọc).
builder.Services.AddSingleton(sp => TuKhoaAi.Doc(Path.Combine(builder.Environment.WebRootPath ?? Goc("wwwroot"), "nhan-dien", "cau-hinh.json"),
    sp.GetRequiredService<ILogger<TuKhoaAi>>()));
builder.Services.AddSingleton(sp => new HopNhatAi(nhanDien, sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton<DieuPhoiAi>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<DieuPhoiAi>());
builder.Services.AddHostedService<DonDepNhanDien>();
// (mục 56) Bắt buộc camera / chia sẻ màn hình: cài đặt theo lớp ở du-lieu/thiet-bi-lop/.
builder.Services.AddSingleton(sp => new KhoCaiDatThietBi(Path.Combine(thuMucDuLieu, "thiet-bi-lop"), sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILogger<KhoCaiDatThietBi>>()));
builder.Services.AddSingleton(sp =>
{
    var khoAi = sp.GetRequiredService<KhoAi>();
    var khoThietBi = sp.GetRequiredService<KhoCaiDatThietBi>();
    return new KhoTrangThaiLop(sp.GetRequiredService<TimeProvider>(), l =>
    {
        l.Ai = khoAi.TrangThai(l.LopId);
        l.ThietBi = khoThietBi.CaiDat(l.LopId).TrangThai();
    });
});
builder.Services.AddSingleton<DieuPhoiLop>();
builder.Services.AddSingleton<GiamSatThietBi>();
builder.Services.AddSingleton<GioiHanChat>();
builder.Services.AddSingleton(sp => new GioiHanDangNhapSai(sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton(sp => new AnhKiemTra(Path.Combine(thuMucDuLieu, "anh"), sp.GetRequiredService<TimeProvider>()));
// Chat chỉ trong buổi: lớp đang mở thì không dọn; lớp đã kết thúc thì bỏ tin tới trễ.
builder.Services.AddSingleton(sp =>
{
    var lop = sp.GetRequiredService<KhoTrangThaiLop>();
    return new KhoChat(Path.Combine(thuMucDuLieu, "chat"), sp.GetRequiredService<TimeProvider>(),
        dangMo: id => lop.Tim(id) is not null, daKetThuc: lop.DaKetThuc);
});
// (mục 57) Câu hỏi nhanh: chỉ trong bộ nhớ, chỉ trong buổi (như chat).
builder.Services.AddSingleton(sp =>
{
    var lop = sp.GetRequiredService<KhoTrangThaiLop>();
    return new KhoCauHoi(sp.GetRequiredService<TimeProvider>(), dangMo: id => lop.Tim(id) is not null, daKetThuc: lop.DaKetThuc);
});
builder.Services.AddSingleton<DieuPhoiCauHoi>();
builder.Services.AddSingleton(sp => new KhoGhiHinh(Goc(ghiHinh.ThuMuc), ghiHinh.ThuMucEgress, thuongHieu, sp.GetRequiredService<TimeProvider>()));
// Thư mục lớp (mục 22): ảnh giáo viên chọn + video theo buổi.
builder.Services.AddSingleton(sp => new KhoThuMucLop(Path.Combine(thuMucDuLieu, "thu-muc-lop"), sp.GetRequiredService<AnhKiemTra>(),
    sp.GetRequiredService<KhoGhiHinh>(), sp.GetRequiredService<TimeProvider>()));
// (v3) Lịch học, điểm danh, bảng trắng, hẹn giờ lớp (mục 12–18).
builder.Services.AddSingleton(builder.Configuration.GetSection("LichHoc").Get<LichHocOptions>() ?? new());
builder.Services.AddSingleton(builder.Configuration.GetSection("BangTrang").Get<BangTrangOptions>() ?? new());
builder.Services.AddSingleton<KhoLich>();
// (v3, mục 12.5) Chế độ thử (bỏ qua giờ học): lưu du-lieu/che-do-thu.json, lúc đầu theo LichHoc:CheDoThu.
builder.Services.AddSingleton(sp => new CheDoThu(Path.Combine(thuMucDuLieu, "che-do-thu.json"),
    sp.GetRequiredService<LichHocOptions>().CheDoThu, sp.GetRequiredService<TimeProvider>(), sp.GetRequiredService<ILogger<CheDoThu>>()));
builder.Services.AddSingleton(sp => new KhoBuoi(Path.Combine(thuMucDuLieu, "buoi"), sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILogger<KhoBuoi>>()));
builder.Services.AddSingleton(sp => new KhoBang(Path.Combine(thuMucDuLieu, "bang"), sp.GetRequiredService<BangTrangOptions>(),
    sp.GetRequiredService<TimeProvider>(), sp.GetRequiredService<ILogger<KhoBang>>()));
builder.Services.AddSingleton<DiemDanhLop>();
builder.Services.AddSingleton<VaoLopGv>();
builder.Services.AddSingleton<DongHoLop>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<DongHoLop>());

// Khoá ký cookie lưu ra đĩa: khởi động lại máy chủ không bắt đăng nhập lại ("Ghi nhớ đăng nhập" 30 ngày).
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(thuMucDuLieu, "khoa-cookie")))
    .SetApplicationName("hoc-online-" + thuongHieu);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    // Hai thương hiệu chạy cùng máy khác cổng: cookie không phân biệt cổng nên phải khác tên.
    o.Cookie.Name = "hoc-online-" + thuongHieu.ToLowerInvariant();
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = DangNhapEndpoints.HanGhiNho;
    o.SlidingExpiration = true;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.Configure<ForwardedHeadersOptions>(o =>
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto); // sau Cloudflare Tunnel (proxy trên máy này)

var app = builder.Build();

// Khoá LiveKit thử (secret của --dev, hoặc ngắn hơn 32 ký tự) ai cũng ký được mã vào phòng: chỉ cho dùng khi Development.
if (lk.ApiSecret is not { Length: >= 32 } || lk.ApiSecret == "secret")
{
    if (!app.Environment.IsDevelopment())
    {
        app.Logger.LogCritical("LiveKit:ApiSecret đang là khoá thử (\"secret\" hoặc ngắn hơn 32 ký tự): không chạy ở môi trường {MoiTruong}. " +
            "Đặt LiveKit:ApiKey/ApiSecret giống khoá của LiveKit (hoc-online/livekit/.env, scripts/codedream.py tự tạo) " +
            "trong {File} hoặc biến môi trường LiveKit__ApiSecret.", app.Environment.EnvironmentName, fileBiMat);
        Environment.ExitCode = 1;
        return;
    }
    app.Logger.LogWarning("LiveKit:ApiSecret đang là khoá thử: chỉ dùng trên máy phát triển (Development).");
}

if (string.IsNullOrWhiteSpace(app.Configuration["Qldt:KhoaTichHop"]))
    app.Logger.LogWarning("Chưa có khoá tích hợp QLĐT: điền Qldt.KhoaTichHop trong {File} (giống TICH_HOP_HOC_CODE_KEY của QLĐT). " +
        "Chưa có khoá thì học sinh không đăng nhập được và không lấy được danh sách lớp.", fileBiMat);

app.UseForwardedHeaders();

// Lỗi thường gặp trả ProblemDetails {title} tiếng Việt thay vì trang lỗi.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Exception e) when (!ctx.Response.HasStarted && !ctx.RequestAborted.IsCancellationRequested && TraLoi(e) is var (status, title) && status > 0)
    {
        if (status >= 500) app.Logger.LogWarning(e, "{Duong}: {Loi}", ctx.Request.Path, e.Message);
        ctx.Response.Clear();
        ctx.Response.StatusCode = status;
        await Results.Problem(title: title, statusCode: status, extensions: (e as LoiApi)?.Them).ExecuteAsync(ctx);
    }
});

// Camera, mic, chia sẻ màn hình chỉ chạy trên localhost hoặc HTTPS.
app.Use((ctx, next) =>
{
    ctx.Response.Headers["Permissions-Policy"] = "camera=(self), microphone=(self), display-capture=(self)";
    return next();
});

app.UseAuthentication();

// Phải đăng nhập bằng tài khoản QLĐT. Chưa đăng nhập: trang HTML chuyển sang trang đăng nhập, API trả 401.
// css/js/ảnh giao diện và thư viện không chứa dữ liệu lớp nên mở cho trang đăng nhập dùng.
string[] khongCanDangNhap = ["/dang-nhap.html", "/api/dang-nhap", "/api/dang-xuat", "/api/toi"];
app.Use(async (ctx, next) =>
{
    var duong = ctx.Request.Path.Value ?? "/";
    if (NguoiDung.Tu(ctx.User) is not null || khongCanDangNhap.Contains(duong, StringComparer.OrdinalIgnoreCase)
        || duong.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase))
    {
        await next();
        return;
    }
    if (duong.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.StatusCode = 401;
        await Results.Problem(title: "Bạn cần đăng nhập trước.", statusCode: 401).ExecuteAsync(ctx);
        return;
    }
    if (duong == "/" || duong.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || duong.StartsWith("/lop/", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/dang-nhap.html?tiep=" + Uri.EscapeDataString(duong + ctx.Request.QueryString));
        return;
    }
    await next();
});

// Chống CSRF: API thay đổi dữ liệu (không phải GET/HEAD) chỉ nhận yêu cầu từ chính trang này: có header
// X-Requested-With: hoc-online (api() trong chung.js luôn gửi; trang khác muốn gửi thì trình duyệt phải hỏi CORS trước,
// mà máy chủ không mở CORS) hoặc trình duyệt báo Sec-Fetch-Site: same-origin.
app.Use(async (ctx, next) =>
{
    var yc = ctx.Request;
    if (yc.Path.StartsWithSegments("/api") && !HttpMethods.IsGet(yc.Method) && !HttpMethods.IsHead(yc.Method)
        && yc.Headers["X-Requested-With"] != "hoc-online" && yc.Headers["Sec-Fetch-Site"] != "same-origin")
    {
        ctx.Response.StatusCode = 403;
        await Results.Problem(title: "Yêu cầu không gửi từ trang lớp học online nên bị từ chối. Tải lại trang rồi thử lại.",
            statusCode: 403).ExecuteAsync(ctx);
        return;
    }
    await next();
});

// Trang html: gắn số phiên bản vào link css/js (app.css?v=...). Cloudflare đặt lại Cache-Control của css/js (giữ vài giờ ở
// trình duyệt), nên đổi tên theo phiên bản mới chắc chắn trình duyệt lấy file mới sau mỗi lần cập nhật. Bản thân html không lưu đệm.
app.Use(async (ctx, next) =>
{
    var duong = ctx.Request.Path.Value ?? "/";
    if (duong == "/") duong = "/index.html";
    var trang = (HttpMethods.IsGet(ctx.Request.Method) || HttpMethods.IsHead(ctx.Request.Method))
        && duong.EndsWith(".html", StringComparison.OrdinalIgnoreCase)
        ? app.Environment.WebRootFileProvider.GetFileInfo(duong) : null;
    if (trang is not { Exists: true, IsDirectory: false })
    {
        await next();
        return;
    }
    string html;
    using (var doc = new StreamReader(trang.CreateReadStream()))
        html = await doc.ReadToEndAsync(ctx.RequestAborted);
    html = System.Text.RegularExpressions.Regex.Replace(html, "(href|src)=\"(/[A-Za-z0-9._/-]+\\.(?:css|js))\"", m =>
    {
        var tep = m.Groups[2].Value;
        var f = app.Environment.WebRootFileProvider.GetFileInfo(tep);
        return tep.StartsWith("/lib/") || !f.Exists ? m.Value
            : $"{m.Groups[1].Value}=\"{tep}?v={f.LastModified.ToUnixTimeSeconds():x}{f.Length:x}\"";
    });
    ctx.Response.ContentType = "text/html; charset=utf-8";
    ctx.Response.Headers.CacheControl = "no-store";
    if (HttpMethods.IsGet(ctx.Request.Method)) await ctx.Response.WriteAsync(html, ctx.RequestAborted);
});

app.UseDefaultFiles();
// (v4, mục 26.1; v6, mục 42) Thư viện / mô hình AI trong lib/: .mjs là JavaScript module, .task / .tflite / .onnx là nhị phân.
var kieuFile = new FileExtensionContentTypeProvider();
kieuFile.Mappings[".mjs"] = "text/javascript";
kieuFile.Mappings[".task"] = "application/octet-stream";
kieuFile.Mappings[".tflite"] = "application/octet-stream";
kieuFile.Mappings[".onnx"] = "application/octet-stream";
// (v6) Bản nén sẵn X.br / X.gz cạnh .wasm/.mjs/.js trong lib/ (script tải ghi sẵn): trả theo Accept-Encoding, không nén lúc chạy.
// Không bật COOP/COEP, không Service Worker (onnxruntime-web chạy 1 luồng).
PhucVuNenSan.ThemKieu(kieuFile);
app.UsePhucVuNenSan(app.Environment.WebRootFileProvider, kieuFile);
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = kieuFile,
    // html/js/css không có số phiên bản trong tên: bắt trình duyệt hỏi lại (ETag) mỗi lần để không dùng bản cũ sau khi cập nhật
    // (gồm /nhan-dien/ của giám sát AI). Thư viện trong lib/ có số phiên bản trong tên thư mục nên được giữ lâu.
    OnPrepareResponse = c =>
    {
        c.Context.Response.Headers.CacheControl =
            c.Context.Request.Path.StartsWithSegments("/lib") ? "public, max-age=31536000, immutable" : "no-cache";
        PhucVuNenSan.SuaPhanHoi(c.Context);   // gồm CSP connect-src 'self' cho /nhan-dien/worker-*
    },
});

app.MapDangNhap();
app.MapLop();
app.MapNhanDien();
CheDoThu.MapCheDoThu(app);

app.Run();

// Đổi lỗi thành (mã HTTP, lời báo); (0, "") = để lỗi đi tiếp.
static (int, string) TraLoi(Exception e) => e switch
{
    LoiApi l => (l.Status, l.Message),
    QldtException q => (q.Status == 429 ? 429 : 503, q.Message),
    LoiLiveKit { LaGhiHinh: true } => (502, "Không kết nối được máy chủ ghi hình (LiveKit Egress). Kiểm tra dịch vụ egress đã bật chưa."),
    LoiLiveKit or HttpRequestException => (502, "Không kết nối được máy chủ video (LiveKit). Kiểm tra LiveKit đã bật chưa."),
    TaskCanceledException => (502, "Máy chủ video (LiveKit) phản hồi quá lâu."),
    BadHttpRequestException b => (b.StatusCode, "Dữ liệu gửi lên không hợp lệ."),
    _ => (0, ""),
};
