using System.Net;
using CodeDream.HocOnline.NhanDien;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace CodeDream.HocOnline.Tests;

/// <summary>(v6, mục 42) Bản nén sẵn cho /lib (br, gzip, không nén, Vary), .onnx là nhị phân, /lib/…/X.br gọi thẳng → 404.</summary>
public sealed class PhucVuNenSanTests : IAsyncLifetime
{
    readonly ThuMucTam _tam = new();
    WebApplication? _app;
    HttpClient _http = null!;

    public async Task InitializeAsync()
    {
        var web = Directory.CreateDirectory(Path.Combine(_tam.DuongDan, "wwwroot")).FullName;
        var lib = Directory.CreateDirectory(Path.Combine(web, "lib", "onnxruntime-web-1.31.1")).FullName;
        File.WriteAllText(Path.Combine(lib, "ort.wasm.min.mjs"), "export const goc = 1;");
        File.WriteAllText(Path.Combine(lib, "ort.wasm.min.mjs.br"), "BR");
        File.WriteAllText(Path.Combine(lib, "ort.wasm.min.mjs.gz"), "GZ");
        File.WriteAllText(Path.Combine(lib, "chi-gz.wasm"), "WASM");
        File.WriteAllText(Path.Combine(lib, "chi-gz.wasm.gz"), "GZ-WASM");
        File.WriteAllText(Path.Combine(lib, "mo-hinh.onnx"), "ONNX");
        var mh = Directory.CreateDirectory(Path.Combine(web, "nhan-dien")).FullName;
        File.WriteAllText(Path.Combine(mh, "quyet-dinh.mjs"), "export {};");
        File.WriteAllText(Path.Combine(mh, "worker-cam.js"), "'use strict';");
        File.WriteAllText(Path.Combine(mh, "worker-man-hinh.mjs"), "export {};");

        var b = WebApplication.CreateSlimBuilder(new WebApplicationOptions { ContentRootPath = _tam.DuongDan, WebRootPath = web });
        b.WebHost.UseUrls("http://127.0.0.1:0");
        _app = b.Build();
        var kieu = new FileExtensionContentTypeProvider();
        kieu.Mappings[".mjs"] = "text/javascript";
        kieu.Mappings[".onnx"] = "application/octet-stream";
        PhucVuNenSan.ThemKieu(kieu);
        _app.UsePhucVuNenSan(new PhysicalFileProvider(web), kieu);
        _app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(web),
            ContentTypeProvider = kieu,
            OnPrepareResponse = c =>
            {
                c.Context.Response.Headers.CacheControl =
                    c.Context.Request.Path.StartsWithSegments("/lib") ? "public, max-age=31536000, immutable" : "no-cache";
                PhucVuNenSan.SuaPhanHoi(c.Context);
            },
        });
        await _app.StartAsync();
        var diaChi = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        _http = new HttpClient(new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.None, UseProxy = false })
        { BaseAddress = new Uri(diaChi) };
    }

    public async Task DisposeAsync()
    {
        _http.Dispose();
        if (_app is not null) await _app.DisposeAsync();
        _tam.Dispose();
    }

    async Task<(HttpResponseMessage Tl, string Than)> Lay(string duong, string? acceptEncoding, HttpMethod? pt = null)
    {
        using var yc = new HttpRequestMessage(pt ?? HttpMethod.Get, duong);
        if (acceptEncoding is not null) yc.Headers.TryAddWithoutValidation("Accept-Encoding", acceptEncoding);
        var tl = await _http.SendAsync(yc);
        return (tl, await tl.Content.ReadAsStringAsync());
    }

    const string Mjs = "/lib/onnxruntime-web-1.31.1/ort.wasm.min.mjs";

    [Fact]
    public async Task Brotli_khi_duoc_nhan()
    {
        var (tl, than) = await Lay(Mjs, "gzip, deflate, br, zstd");
        Assert.Equal(HttpStatusCode.OK, tl.StatusCode);
        Assert.Equal("BR", than);
        Assert.Equal(["br"], tl.Content.Headers.ContentEncoding);
        Assert.Equal("text/javascript", tl.Content.Headers.ContentType!.MediaType);
        Assert.Contains("Accept-Encoding", tl.Headers.Vary);
        Assert.Equal("public, max-age=31536000, immutable", tl.Headers.CacheControl!.ToString());
        Assert.Equal(2, tl.Content.Headers.ContentLength);
        // HEAD cũng theo bản nén.
        var (head, _) = await Lay(Mjs, "br", HttpMethod.Head);
        Assert.Equal(["br"], head.Content.Headers.ContentEncoding);
    }

    [Fact]
    public async Task Gzip_khi_khong_nhan_br_hoac_khong_co_ban_br()
    {
        var (tl, than) = await Lay(Mjs, "gzip");
        Assert.Equal(("GZ", "gzip"), (than, tl.Content.Headers.ContentEncoding.Single()));
        (tl, than) = await Lay(Mjs, "br;q=0, gzip;q=0.5");
        Assert.Equal("GZ", than);
        (tl, than) = await Lay("/lib/onnxruntime-web-1.31.1/chi-gz.wasm", "br, gzip");
        Assert.Equal(("GZ-WASM", "gzip"), (than, tl.Content.Headers.ContentEncoding.Single()));
        Assert.Equal("application/wasm", tl.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task Khong_nen_khi_trinh_duyet_khong_nhan()
    {
        var (tl, than) = await Lay(Mjs, null);
        Assert.Equal("export const goc = 1;", than);
        Assert.Empty(tl.Content.Headers.ContentEncoding);
        Assert.Contains("Accept-Encoding", tl.Headers.Vary);
        (tl, than) = await Lay(Mjs, "identity");
        Assert.Equal("export const goc = 1;", than);
    }

    [Fact]
    public async Task Onnx_la_nhi_phan_khong_nen_va_ban_nen_goi_thang_404()
    {
        var (tl, than) = await Lay("/lib/onnxruntime-web-1.31.1/mo-hinh.onnx", "br, gzip");
        Assert.Equal((HttpStatusCode.OK, "ONNX", "application/octet-stream"), (tl.StatusCode, than, tl.Content.Headers.ContentType!.MediaType));
        Assert.Empty(tl.Content.Headers.ContentEncoding);
        Assert.Equal(HttpStatusCode.NotFound, (await Lay(Mjs + ".br", "br")).Tl.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Lay(Mjs + ".gz", null)).Tl.StatusCode);
        // Ngoài /lib: no-cache, không đụng.
        (tl, _) = await Lay("/nhan-dien/quyet-dinh.mjs", "br");
        Assert.Equal(("no-cache", "text/javascript"), (tl.Headers.CacheControl!.ToString(), tl.Content.Headers.ContentType!.MediaType));
        Assert.Empty(tl.Content.Headers.ContentEncoding);
    }

    [Fact]
    public async Task Worker_ai_chi_duoc_goi_mang_ve_may_chu()
    {
        // MediaPipe tự gửi thống kê tới odml.pa.googleapis.com: CSP của file Worker chặn mọi kết nối khác gốc.
        foreach (var f in new[] { "/nhan-dien/worker-cam.js", "/nhan-dien/worker-man-hinh.mjs" })
        {
            var (tl, _) = await Lay(f, null);
            Assert.Equal(HttpStatusCode.OK, tl.StatusCode);
            Assert.Equal(PhucVuNenSan.CspWorkerAi, string.Join(";", tl.Headers.GetValues("Content-Security-Policy")));
        }
        var (khac, _) = await Lay("/nhan-dien/quyet-dinh.mjs", null);
        Assert.False(khac.Headers.Contains("Content-Security-Policy"));
        var (lib, _) = await Lay(Mjs, "br");
        Assert.False(lib.Headers.Contains("Content-Security-Policy"));
    }

    [Theory]
    [InlineData("gzip, deflate, br", new[] { "gzip", "deflate", "br" })]
    [InlineData("br;q=0, GZIP;q=0.8", new[] { "gzip" })]
    [InlineData("", new string[0])]
    [InlineData(null, new string[0])]
    public void Doc_accept_encoding(string? ae, string[] mongDoi) => Assert.Equal(mongDoi.ToHashSet(), PhucVuNenSan.ChapNhan(ae));
}
