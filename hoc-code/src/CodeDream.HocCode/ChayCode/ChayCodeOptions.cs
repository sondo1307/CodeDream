namespace CodeDream.HocCode.ChayCode;

/// <summary>Một ngôn ngữ trong "ChayCode:NgonNgu" của appsettings.</summary>
public sealed class NgonNguOptions
{
    public string Id { get; set; } = "";
    public string Ten { get; set; } = "";
    /// <summary>"trinh-duyet": chạy bằng Pyodide trên máy học sinh. "may-chu": chạy bằng trình biên dịch cài trên server.</summary>
    public string CheDo { get; set; } = "may-chu";
    /// <summary>Mode của trình soạn thảo CodeMirror.</summary>
    public string CodeMirror { get; set; } = "";
    public string TenFile { get; set; } = "";
    /// <summary>Lệnh biên dịch (lệnh đầu là tên chương trình). Rỗng = ngôn ngữ thông dịch.</summary>
    public List<string> BienDich { get; set; } = [];
    /// <summary>Lệnh chạy. "./x" trỏ tới file trong thư mục tạm của lần chạy.</summary>
    public List<string> Chay { get; set; } = [];
    public int? GiayBienDichToiDa { get; set; }
}

public sealed class ChayCodeOptions
{
    /// <summary>
    /// Cho chạy code của học sinh trực tiếp trên máy này. CHỈ dùng khi thử trên máy cá nhân:
    /// server chỉ nhận request từ chính máy (localhost). Chạy cho học sinh thật cần sandbox (Docker, Judge0).
    /// </summary>
    public bool ChoPhepChayTrenMay { get; set; } = true;
    public int GiayChayToiDa { get; set; } = 3;
    public int GiayBienDichToiDa { get; set; } = 20;
    public int SoKyTuDauRaToiDa { get; set; } = 2_000_000; // đủ cho test lớn nhất lấy từ oj.codedream (đáp án ~1,3 triệu ký tự)
    public int SoLanChayCungLuc { get; set; } = 2;
    /// <summary>Thư mục tìm lệnh ngoài PATH (macOS/Homebrew, Go cài tay...). "~" = thư mục nhà.</summary>
    public List<string> ThuMucTimLenh { get; set; } = [];
    public List<NgonNguOptions> NgonNgu { get; set; } = [];
}
