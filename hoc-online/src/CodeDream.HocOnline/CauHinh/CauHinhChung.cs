namespace CodeDream.HocOnline.CauHinh;

/// <summary>Ghi hình bằng LiveKit Egress: egress ghi vào ThuMucEgress, máy chủ này đọc file ở ThuMuc (cùng thư mục, gắn vào Docker).</summary>
public sealed class GhiHinhOptions
{
    /// <summary>Thư mục trên máy này chứa file ghi hình của thương hiệu (= thư mục gắn vào /out của egress + tên thương hiệu).</summary>
    public string ThuMuc { get; set; } = "../../livekit/ghi-hinh/CodeDream";
    /// <summary>Thư mục /out bên trong container egress.</summary>
    public string ThuMucEgress { get; set; } = "/out";
}

/// <summary>Cấu hình chung đã tính sẵn đường dẫn tuyệt đối.</summary>
public sealed record CauHinhMayChu(string ThuongHieu, string ThuMucDuLieu, string ThuMucGhiHinh, string ThuMucEgress);
