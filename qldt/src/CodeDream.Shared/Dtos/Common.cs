namespace CodeDream.Shared.Dtos;

/// <summary>Thông tin phân trang trả về trong response danh sách.</summary>
public class PhanTrangInfo
{
    public long Tong { get; set; }
    public int Trang { get; set; }
    public int KichThuoc { get; set; }
}

/// <summary>Khuôn response API: { success, message, data, phan_trang }.</summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public PhanTrangInfo? PhanTrang { get; set; }
}
