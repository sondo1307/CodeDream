namespace CodeDream.Api.Services;

/// <summary>
/// Chạy nền: gửi hàng đợi Google Drive (<see cref="DriveLuuTruService.XuLyMotLuot"/>). Thức dậy ngay khi có việc mới
/// (<see cref="TinHieuHangDoiDrive"/>) hoặc mỗi <see cref="ChuKy"/> để thử lại các việc tới hạn. Không làm chậm thao tác
/// người dùng: request chỉ xếp hàng rồi trả về.
/// </summary>
public sealed class HangDoiDriveNen(IServiceScopeFactory scopes, TinHieuHangDoiDrive tinHieu, ILogger<HangDoiDriveNen> log) : BackgroundService
{
    public static readonly TimeSpan ChuKy = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        // Đợi API khởi động xong (migrate, seed).
        try { await Task.Delay(TimeSpan.FromSeconds(10), stop); }
        catch (OperationCanceledException) { return; }

        while (!stop.IsCancellationRequested)
        {
            var conViec = false;
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var svc = scope.ServiceProvider.GetRequiredService<DriveLuuTruService>();
                conViec = await svc.XuLyMotLuot(stop) >= DriveLuuTruService.MoiLuot;
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (Exception e)
            {
                log.LogError(e, "Lượt gửi Google Drive lỗi, thử lại ở lượt sau");
            }
            if (conViec) continue;   // còn việc tới hạn: gửi tiếp luôn
            try { await tinHieu.Cho(ChuKy, stop); }
            catch (OperationCanceledException) { return; }
        }
    }
}
