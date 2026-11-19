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
builder.Services.AddScoped<ITokenStore, LocalStorageTokenStore>();
var tenThuongHieu = builder.Configuration["TenThuongHieu"] ?? CauHinhUi.TenMacDinh;
var tenNgan = builder.Configuration["TenNgan"] ?? CauHinhUi.TenNganMacDinh;
builder.Services.AddCodeDreamUi(apiUrl, hocCodeUrl, tenThuongHieu, tenNgan);

await builder.Build().RunAsync();
