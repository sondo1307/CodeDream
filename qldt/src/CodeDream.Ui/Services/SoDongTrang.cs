using Microsoft.JSInterop;

namespace CodeDream.Ui.Services;

/// <summary>Số dòng mỗi trang của các bảng có phân trang; lựa chọn được nhớ trong trình duyệt, dùng chung mọi bảng.</summary>
public static class SoDongTrang
{
    public const int MacDinh = 50;
    public static readonly int[] LuaChon = [50, 100, 150, 200];
    private const string Khoa = "cd_so_dong_trang";

    public static async Task<int> Doc(IJSRuntime js)
    {
        try
        {
            return int.TryParse(await js.InvokeAsync<string?>("localStorage.getItem", Khoa), out var n) && LuaChon.Contains(n) ? n : MacDinh;
        }
        catch (JSException)
        {
            return MacDinh;
        }
    }

    public static async Task Luu(IJSRuntime js, int n)
    {
        try { await js.InvokeVoidAsync("localStorage.setItem", Khoa, n.ToString()); }
        catch (JSException) { }
    }
}
