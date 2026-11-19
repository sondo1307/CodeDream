using CodeDream.Ui.Services;
using CodeDream.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Địa chỉ API và web học code đọc từ wwwroot/appsettings.json; DeepCode ghi đè bằng
// wwwroot/appsettings.DeepCode.json (chạy với ASPNETCORE_ENVIRONMENT=DeepCode).
var apiUrl = builder.Configuration["ApiUrl"] ?? "http://localhost:8080/api/v1";
var hocCodeUrl = builder.Configuration["HocCodeUrl"] ?? CauHinhUi.HocCodeUrlMacDinh;
builder.Services.AddScoped<ITokenStore, LocalStorageTokenStore>();
builder.Services.AddCodeDreamUi(apiUrl, hocCodeUrl);

await builder.Build().RunAsync();
