using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace CodeDream.Ui.Services;

/// <summary>
/// Đếm số lần chuyển trang trong ứng dụng, để nút "Quay lại" chỉ lùi lịch sử khi trang trước là trang của app
/// (mở thẳng một trang chi tiết từ link ngoài thì về danh sách thay vì rời khỏi app).
/// </summary>
public sealed class LichSuApp : IDisposable
{
    private readonly NavigationManager _nav;

    public LichSuApp(NavigationManager nav)
    {
        _nav = nav;
        _nav.LocationChanged += DaChuyen;
    }

    public int SoLanChuyenTrang { get; private set; }

    // Trang chi tiết luôn được mở bằng một lần chuyển trang trong app, nên đã có ít nhất một lần là trang trước thuộc app.
    private void DaChuyen(object? sender, LocationChangedEventArgs e) => SoLanChuyenTrang++;

    public void Dispose() => _nav.LocationChanged -= DaChuyen;
}
