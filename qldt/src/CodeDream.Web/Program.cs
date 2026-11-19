using CodeDream.Ui.Services;
using CodeDream.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Địa chỉ API đọc từ wwwroot/appsettings.json.
var apiUrl = builder.Configuration["ApiUrl"] ?? "http://localhost:8080/api/v1";
builder.Services.AddScoped<ITokenStore, LocalStorageTokenStore>();
builder.Services.AddCodeDreamUi(apiUrl);

await builder.Build().RunAsync();
