namespace CodeDream.Shared.Dtos;

/// <summary>Một dòng của file import sau khi kiểm tra (và sau khi nhập nếu đã xác nhận).</summary>
public class DongNhap
{
    /// <summary>Số dòng trong file (dòng tiêu đề là 1).</summary>
    public int Dong { get; set; }
    /// <summary>Tóm tắt dòng để hiện (vd họ tên + SĐT).</summary>
    public string MoTa { get; set; } = "";
    public List<string> Loi { get; set; } = [];
    /// <summary>Cảnh báo không chặn (vd học viên đã có nên bỏ qua).</summary>
    public List<string> CanhBao { get; set; } = [];
    /// <summary>Dòng bị bỏ qua (trùng dữ liệu đã có) — không nhập nhưng không tính là lỗi.</summary>
    public bool BoQua { get; set; }
    public bool DaNhap { get; set; }
    /// <summary>Kết quả sau khi nhập (vd "Đã tạo, sinh 24 buổi").</summary>
    public string? KetQua { get; set; }
}

/// <summary>Kết quả kiểm tra / nhập một file import.</summary>
public class KetQuaNhap
{
    public string Loai { get; set; } = "";
    public List<DongNhap> Dong { get; set; } = [];
    /// <summary>Lỗi của cả file (sai định dạng, thiếu cột bắt buộc...).</summary>
    public List<string> LoiFile { get; set; } = [];
    public bool DaNhap { get; set; }
    public int SoLoi => Dong.Count(d => d.Loi.Count > 0);
    public int SoSeNhap => Dong.Count(d => d.Loi.Count == 0 && !d.BoQua);
    public int SoThanhCong => Dong.Count(d => d.DaNhap);
}
