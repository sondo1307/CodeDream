using CodeDream.Api.Infrastructure;

namespace CodeDream.Api.Services;

/// <summary>
/// Chạy nền: mỗi giờ nhắc trong app quản lý các bảo lưu sắp hết hạn / đã hết hạn (<see cref="BaoLuuTaiTucService.NhacSapHetHan"/>).
/// Hết hạn chỉ là trạng thái tính khi đọc, không tự xoá tiền bảo lưu. Tắt cùng cờ NHAC_TU_DONG_TAT=1.
/// </summary>
public sealed class BaoLuuNen(IServiceScopeFactory scopes, AppConfig cfg, ILogger<BaoLuuNen> log) : BackgroundService
{
    public static readonly TimeSpan ChuKy = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        if (cfg.TatNhacTuDong) return;
        // Đợi API khởi động xong (migrate, seed) rồi mới quét.
        try { await Task.Delay(TimeSpan.FromMinutes(1), stop); }
        catch (OperationCanceledException) { return; }

        using var timer = new PeriodicTimer(ChuKy);
        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var svc = scope.ServiceProvider.GetRequiredService<BaoLuuTaiTucService>();
                var n = await svc.NhacSapHetHan(Vn.Now, stop);
                if (n > 0) log.LogInformation("Đã nhắc {So} bảo lưu sắp hết hạn", n);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (Exception e)
            {
                log.LogError(e, "Lượt nhắc bảo lưu lỗi, thử lại ở lượt sau");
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
