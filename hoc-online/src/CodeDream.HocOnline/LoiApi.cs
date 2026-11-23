namespace CodeDream.HocOnline;

/// <summary>Lỗi trả cho trình duyệt dạng ProblemDetails {title} (middleware trong Program.cs đổi thành phản hồi).</summary>
public sealed class LoiApi(int status, string title) : Exception(title)
{
    public int Status { get; } = status;
    /// <summary>(v3) Trường thêm vào ProblemDetails (extensions), vd <c>lich</c> của 423.</summary>
    public Dictionary<string, object?>? Them { get; init; }

    public static LoiApi KhongCoQuyen(string title = "Bạn không có quyền làm việc này.") => new(403, title);
    public static LoiApi KhongThay(string title = "Không tìm thấy.") => new(404, title);
    public static LoiApi SaiDuLieu(string title) => new(400, title);
}
