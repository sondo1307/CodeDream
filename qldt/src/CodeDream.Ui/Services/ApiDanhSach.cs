namespace CodeDream.Ui.Services;

public static class ApiDanhSach
{
    /// <summary>Tải danh sách kiểu "bắn rồi quên": lỗi trả null để nơi gọi giữ dữ liệu cũ.</summary>
    public static async Task<List<T>?> DsHoacNull<T>(this ApiClient api, string path)
    {
        try
        {
            return (await api.Get<List<T>>(path)).Data ?? [];
        }
        catch (Exception e) when (e is ApiError or HttpRequestException)
        {
            return null;
        }
    }
}
