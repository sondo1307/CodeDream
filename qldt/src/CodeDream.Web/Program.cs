using CodeDream.Ui.Services;
using CodeDream.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Địa chỉ API, web học code và tên thương hiệu đọc từ wwwroot/appsettings.json; DeepCode ghi đè bằng
// wwwroot/appsettings.DeepCode.json (chạy với ASPNETCORE_ENVIRONMENT=DeepCode).
var apiUrl = builder.Configuration["ApiUrl"] ?? "http://localhost:8080/api/v1";
var hocCodeUrl = builder.Configuration["HocCodeUrl"] ?? CauHinhUi.HocCodeUrlMacDinh;
// Mở qua tên miền (Cloudflare Tunnel, vd https://qldt.hoccode.uk) thì máy người dùng không có localhost:8080:
// gọi API ngay trên tên miền đó (tunnel chuyển /api/ sang cổng API), liên kết sang web học code dùng HocCodeUrlNgoai.
var trang = new Uri(builder.HostEnvironment.BaseAddress);
if (!trang.IsLoopback)
{
    if (Uri.TryCreate(apiUrl, UriKind.Absolute, out var api) && api.IsLoopback)
        apiUrl = new Uri(trang, api.AbsolutePath).ToString();
    if (builder.Configuration["HocCodeUrlNgoai"] is { Length: > 0 } hocNgoai) hocCodeUrl = hocNgoai;
}
builder.Services.AddScoped<ITokenStore, LocalStorageTokenStore>();
var tenThuongHieu = builder.Configuration["TenThuongHieu"] ?? CauHinhUi.TenMacDinh;
var tenNgan = builder.Configuration["TenNgan"] ?? CauHinhUi.TenNganMacDinh;
builder.Services.AddCodeDreamUi(apiUrl, hocCodeUrl, tenThuongHieu, tenNgan);

await builder.Build().RunAsync();
