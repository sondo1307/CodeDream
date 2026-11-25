namespace CodeDream.HocOnline.NhanDien;

/// <summary>
/// Cấu hình giám sát AI (appsettings <c>NhanDien</c>, mục 29 + 47). Giây / phút nhận số thập phân.
/// (v6) Máy chủ không chạy mô hình nào: mọi mô hình chạy trong trình duyệt học sinh, máy chủ chỉ hợp nhất nhãn + số.
/// </summary>
public sealed class NhanDienOptions
{
    /// <summary>Tắt hẳn tính năng: mọi API /ai/* 404 (trừ cau-hinh và GET /ai trả {bat:false}).</summary>
    public bool Bat { get; set; } = true;

    /// <summary>Chu kỳ màn hình bậc <c>day-du</c>.</summary>
    public double ChuKyManHinhGiay { get; set; } = 30;
    /// <summary>(v6) Chu kỳ màn hình bậc <c>nhe</c> / mẫu trạng thái bậc <c>tat</c>.</summary>
    public double ChuKyNheGiay { get; set; } = 60;
    public int RongAnh { get; set; } = 960;
    public double ChatLuongAnh { get; set; } = 0.7;
    public double MauCamGiay { get; set; } = 2.5;
    public double ChuKyCamGiay { get; set; } = 12;
    public double NguongYawDo { get; set; } = 35;
    public double NguongCuiDo { get; set; } = 35;
    public double NguongNgangDo { get; set; } = 30;
    /// <summary>(v6) Mốc chuẩn tư thế đầu: trung vị chừng này giây đầu.</summary>
    public double CamMocChuanGiay { get; set; } = 60;
    /// <summary>(v6) Hệ số nhân mọi ngưỡng thời gian đo sức máy ở trình duyệt (e2e đặt 10).</summary>
    public double HeSoMayYeu { get; set; } = 1;
    /// <summary>(v6) Hạn gửi ảnh bằng chứng kể từ lúc máy chủ trả <c>canAnh: true</c> (mục 44).</summary>
    public double HanAnhGiay { get; set; } = 30;
    /// <summary>(v6) Gom cảnh báo vào một tin chat sau chừng này giây (mục 45.2).</summary>
    public double ChatGomGiay { get; set; } = 10;
    /// <summary>(v6) Tối đa chừng này tin chat AI mỗi lớp trong 60 s.</summary>
    public int ChatToiDaMoiPhut { get; set; } = 4;

    public double NguongChoi { get; set; } = 0.6;
    public int NguongChoiLienTiep { get; set; } = 2;
    public double VangMatGiay { get; set; } = 60;
    public double NhinNgoaiGiay { get; set; } = 60;
    public double NhamMatGiay { get; set; } = 30;
    public int DienThoaiSoLan { get; set; } = 3;
    public double DienThoaiCuaSoGiay { get; set; } = 120;
    public double TabAnGiay { get; set; } = 60;
    public double MatTinHieuGiay { get; set; } = 90;
    public double ChanLapPhut { get; set; } = 5;

    public double GiuBangChungNgay { get; set; } = 7;
    public double BangChungToiDaMb { get; set; } = 300;

    /// <summary>Ảnh bằng chứng học sinh gửi: tối đa 1 MB (mục 44).</summary>
    public const long AnhToiDa = 1024 * 1024;
    /// <summary>Ảnh bằng chứng rộng tối đa (theo SOF của JPEG).</summary>
    public const int RongAnhToiDa = 1280;
    /// <summary>
    /// Cao tối đa của ảnh bằng chứng: màn hình dọc 1080×1920 thu về rộng 960 cao 1707 vẫn lọt; ảnh 1280×2048 giải nén ≈ 10 MB RGBA.
    /// </summary>
    public const int CaoAnhToiDa = 2048;
    /// <summary>Thân JSON mẫu màn hình tối đa (mục 43.1).</summary>
    public const int ThanMauToiDa = 4096;
}

/// <summary>Nhãn ảnh màn hình (mục 25.3) và trạng thái học sinh (mục 27.1).</summary>
public static class NhanAi
{
    public const string Code = "code";
    public const string HocCode = "hoc-code";
    public const string TaiLieu = "tai-lieu";
    public const string Game = "game";
    public const string Video = "video";
    public const string MangXaHoi = "mang-xa-hoi";
    public const string Khac = "khac";
    /// <summary>Nhãn người dạy chọn khi sai: "học, không rõ loại" (mục 28.2).</summary>
    public const string Hoc = "hoc";

    public static readonly string[] TatCa = [Code, HocCode, TaiLieu, Game, Video, MangXaHoi, Khac];
    public static readonly string[] Choi = [Game, Video, MangXaHoi];
    public static readonly string[] HocTap = [Code, HocCode, TaiLieu];

    /// <summary>Nhãn thuộc nhóm chơi (lớp làm game: bỏ game).</summary>
    public static bool LaChoi(string? nhan, bool lamGame) => nhan is not null && Choi.Contains(nhan) && !(lamGame && nhan == Game);
    /// <summary>Nhãn thuộc nhóm học (lớp làm game: thêm game).</summary>
    public static bool LaHoc(string? nhan, bool lamGame) => nhan is not null && (HocTap.Contains(nhan) || lamGame && nhan == Game);

    public static string TiengViet(string? nhan) => nhan switch
    {
        Code => "viết code",
        HocCode => "web học code",
        TaiLieu => "tài liệu",
        Game => "trò chơi",
        Video => "xem video",
        MangXaHoi => "mạng xã hội / chat",
        Khac => "khác",
        Hoc => "học",
        _ => "chưa rõ",
    };
}

public static class TrangThaiAi
{
    public const string Hoc = "hoc";
    public const string KhongRo = "khong-ro";
    public const string Choi = "choi";
    public const string VangMat = "vang-mat";
}

public static class LoaiCanhBao
{
    public const string ManHinhChoi = "man-hinh-choi";
    public const string KhongThayMat = "khong-thay-mat";
    public const string NhinNgoai = "nhin-ngoai";
    public const string NhamMat = "nham-mat";
    public const string DienThoai = "dien-thoai";
    public const string TabAn = "tab-an";
}

/// <summary>Trường <c>ai</c> của TrangThaiLop (mục 28.3). Toàn cục tắt → luôn giamSat false.</summary>
public sealed record AiLop(bool GiamSat, bool LamGame)
{
    public static readonly AiLop Tat = new(false, false);
}

/// <summary>Bậc AI màn hình / camera ở máy học sinh (mục 41.3) và lý do tắt (mục 43.1, 46).</summary>
public static class BacAi
{
    public const string DayDu = "day-du";
    public const string Nhe = "nhe";
    public const string ToiThieu = "toi-thieu";
    public const string Tat = "tat";
    public static readonly string[] ManHinh = [DayDu, Nhe, Tat];
    public static readonly string[] Cam = [DayDu, Nhe, ToiThieu];
    /// <summary>Lý do mẫu màn hình <c>bac: "tat"</c> (học sinh gửi).</summary>
    public static readonly string[] LyDoTat = ["dang-tai", "may-yeu", "khong-ho-tro", "thieu-thu-vien", "loi", "khong-chia-se"];
    /// <summary>Máy chủ tự đặt khi không nhận được mẫu màn hình nào (mục 43.3).</summary>
    public const string MatTinHieu = "mat-tin-hieu";
    /// <summary>Luật quyết định nhãn ở trình duyệt (mục 25.3 / 43.1).</summary>
    public static readonly string[] Luat = ["giao-dien", "thuong-hieu", "tu-khoa", "tu-ma", "clip", "clip-yeu"];
    /// <summary>Luật nhận ra màn hình học: ra nhãn ngoài nhóm học là không hợp lý (mục 43.3).</summary>
    public static readonly string[] LuatHoc = ["giao-dien", "thuong-hieu", "tu-ma"];
    /// <summary>Tín hiệu camera bậc thấp không có (mục 43.2).</summary>
    public static readonly string[] Thieu = ["cui", "nham-mat", "dien-thoai"];
}

/// <summary>Độ trễ đo ở máy học sinh (chỉ để ghi, không dùng quyết định).</summary>
public sealed record DoTreMau(double? AnhMs, double? OcrMs, double? TongMs);

/// <summary>
/// (v6) Một mẫu màn hình học sinh gửi (POST /ai/man-hinh, mục 43.1), đã kiểm hợp lệ. Bậc <c>tat</c>: Nhan / DoTinCay / Luat / XacSuat null.
/// Không bao giờ có chữ OCR: <c>TuKhoa</c> chỉ là từ trong danh sách cau-hinh.json.
/// </summary>
public sealed record MauManHinh(string MaMau, bool TabAn, string Bac, string? LyDo, double ChuKyGiay, string? Nhan, double? DoTinCay,
    string? Luat, IReadOnlyDictionary<string, double>? XacSuat, IReadOnlyList<string> TuKhoa, bool CoOcr, DoTreMau? DoTre, string? MoHinh);

/// <summary>Tín hiệu camera một cửa sổ (POST /ai/cam, mục 28.1 + 43.2).</summary>
public sealed record TinHieuCam(DateTimeOffset? Tu, DateTimeOffset? Den, int SoMau, int CoMat, int NhieuMat, int NhinNgoai, int NhamMat,
    int SoMauDienThoai, int DienThoai, double? MsTrungVi, string? Tat, string Bac = BacAi.DayDu, int? SoMauMat = null,
    IReadOnlyList<string>? Thieu = null)
{
    public static readonly string[] CacTat = ["cham", "loi", "thieu-thu-vien", "khong-cam", "khong-ho-tro"];
}

public sealed record DoanAi(DateTime Tu, DateTime Den, string TrangThai);
public sealed record ManHinhDto(string Nhan, double DoTinCay, IReadOnlyList<string> TuKhoa, DateTime Luc, string Bac = BacAi.DayDu);
public sealed record CamDto(DateTime Luc, bool CoMat, bool NhieuMat, bool NhinNgoai, bool NhamMat, bool DienThoai, string? Tat);
/// <summary>(v6) Bậc AI ở máy học sinh (mục 46).</summary>
public sealed record MayManHinhDto(string Bac, string? LyDo, double? ChuKyGiay);
public sealed record MayCamDto(string Bac, IReadOnlyList<string> Thieu, string? Tat);
public sealed record MayDto(MayManHinhDto? ManHinh, MayCamDto? Cam);
/// <summary>Một dòng học sinh cho người dạy (mục 28.2 + 46).</summary>
public sealed record DongAi(string DanhTinh, string TrangThai, DateTime Tu, ManHinhDto? ManHinh, CamDto? Cam, bool TabAn,
    IReadOnlyList<DoanAi> Doan, MayDto? May = null);

public sealed record NguoiDanhGia(string DanhTinh, string HoTen);
public sealed record DanhGiaAi(bool Dung, string? NhanDung, DateTime Luc, NguoiDanhGia Boi);

/// <summary>
/// Cảnh báo AI (mục 27.2 + 44). <c>Luat</c>: luật đã dùng (ghi manifest). (v6) <c>ChoAnh</c>: máy chủ đã xin ảnh bằng chứng, đang chờ;
/// <c>MoHinh</c>: mô hình của mẫu (do máy học sinh báo).
/// </summary>
public sealed record CanhBaoAi(string Id, DateTime Luc, Guid LopId, string DanhTinh, string? HoTen, string Loai, string LyDo,
    string? Nhan, double? DoTinCay, IReadOnlyList<string> TuKhoa, string? Anh, DanhGiaAi? DanhGia, string? Luat = null,
    bool ChoAnh = false, string? MoHinh = null);
