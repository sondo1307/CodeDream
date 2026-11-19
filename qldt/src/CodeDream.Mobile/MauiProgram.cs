using CodeDream.Ui.Services;

namespace CodeDream.Mobile;

public static class MauiProgram
{
    // Đổi thành địa chỉ API thật khi phát hành. Máy ảo Android gọi máy host qua 10.0.2.2.
    private static string ApiUrl => DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:8080/api/v1"
        : "http://localhost:8080/api/v1";

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif
        builder.Services.AddScoped<ITokenStore, SecureTokenStore>();
        builder.Services.AddCodeDreamUi(ApiUrl);
        return builder.Build();
    }
}

/// <summary>Lưu token trong kho bảo mật của thiết bị (Keychain / Keystore).</summary>
public class SecureTokenStore : ITokenStore
{
    private const string Key = "cd_token";

    public async ValueTask<string?> Get() => await SecureStorage.Default.GetAsync(Key);

    public async ValueTask Set(string token) => await SecureStorage.Default.SetAsync(Key, token);

    public ValueTask Clear()
    {
        SecureStorage.Default.Remove(Key);
        return ValueTask.CompletedTask;
    }
}
