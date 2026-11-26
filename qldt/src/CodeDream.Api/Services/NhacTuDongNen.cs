using CodeDream.Api.Infrastructure;

namespace CodeDream.Api.Services;

/// <summary>
/// Chạy nền: mỗi phút một lượt <see cref="NhacTuDongService.QuetVaGui"/> (nhắc lịch học, nhắc BTVN qua Zalo OA).
/// Tắt trên một máy bằng NHAC_TU_DONG_TAT=1. Chạy nhiều máy cùng CSDL vẫn không gửi trùng (giữ chỗ bằng chỉ mục duy nhất).
/// </summary>
public sealed class NhacTuDongNen(IServiceScopeFactory scopes, AppConfig cfg, ILogger<NhacTuDongNen> log) : BackgroundService
{
    public static readonly TimeSpan ChuKy = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        if (cfg.TatNhacTuDong)
        {
            log.LogInformation("Nhắc tự động đang tắt trên máy này (NHAC_TU_DONG_TAT)");
            return;
        }
        // Đợi API khởi động xong (migrate, seed) rồi mới quét.
        try { await Task.Delay(TimeSpan.FromSeconds(30), stop); }
        catch (OperationCanceledException) { return; }

        using var timer = new PeriodicTimer(ChuKy);
        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var svc = scope.ServiceProvider.GetRequiredService<NhacTuDongService>();
                var n = await svc.QuetVaGui(Vn.Now, stop);
                if (n > 0) log.LogInformation("Nhắc tự động: đã xử lý {SoViec} việc", n);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (Exception e)
            {
                log.LogError(e, "Lượt nhắc tự động lỗi, thử lại ở lượt sau");
            }
        }
        while (await WaitNext(timer, stop));
    }

    private static async Task<bool> WaitNext(PeriodicTimer t, CancellationToken stop)
    {
        try { return await t.WaitForNextTickAsync(stop); }
        catch (OperationCanceledException) { return false; }
    }
}
