namespace CodeDream.HocCode.Models;

public sealed record TestCongKhai(string DauVao, string MongDoi);

/// <summary>Một bài học. Không chứa lời giải mẫu: thứ gì không có ở đây thì AI không thể làm lộ.</summary>
public sealed record BaiHoc(
    string Id,
    string TieuDe,
    string MoTaNgan,
    string NhomTuoi,              // cap1, cap2, cap3, daihoc
    string DeBai,
    IReadOnlyDictionary<string, string> CodeMau,   // theo id ngôn ngữ: python, cpp, java...
    IReadOnlyList<TestCongKhai> Tests,
    int BacGoiYToiDa,             // 1..4, giáo viên đặt cho từng bài
    IReadOnlyList<string> KhaiNiemChuaDay,
    IReadOnlyList<GoiYSoanSan>? GoiYSoanSan = null,   // gợi ý riêng cho lỗi hay gặp của bài này
    string? Chuong = null,        // id chương (bài lẻ trong bai-hoc.json thì null)
    int ThuTu = 0,                // thứ tự trong chương
    int DoKho = 0,                // số sao 1–5
    string? MaGoc = null,         // mã bài trên oj.codedream (vd: PNIO1)
    string SoSanh = "token",      // token: so từng từ; so-thuc: số thực lệch ≤ 1e-6 vẫn đúng; dong: so từng dòng (bài vẽ hình)
    int SoHienThi = 0);           // số hiện trước tên bài: theo sách nếu chương có SoBaiDau, không thì = ThuTu (tự điền khi đọc)

/// <summary>
/// Một gợi ý giáo viên soạn sẵn cho lỗi hay gặp. Khớp được thì trả luôn, không gọi model (0 token).
/// Trường nào để trống thì không xét trường đó.
/// </summary>
public sealed record GoiYSoanSan(
    string Loai,                         // WA | CE | RE | TLE
    int Bac,                             // gợi ý cho đúng bậc này
    string NoiDung,
    string? DauVao = null,               // WA/RE: đầu vào của test sai
    string? Nhan = null,                 // WA: đầu ra học sinh nhận được
    string? Chua = null,                 // CE/RE: thông báo lỗi có chứa đoạn này (không phân biệt hoa thường)
    IReadOnlyList<string>? NgonNgu = null);


public sealed record BaiHocTomTat(string Id, string TieuDe, string MoTaNgan, string NhomTuoi,
    string? Chuong = null, int ThuTu = 0, int DoKho = 0, string? MaGoc = null, int SoHienThi = 0);

/// <summary>Một chương (thư mục trong Data/chuong). Code mẫu và khái niệm chưa dạy dùng chung cho mọi bài trong chương.</summary>
public sealed record ChuongHoc(
    string Id,
    string Ten,
    int ThuTu,
    string NhomTuoi,
    IReadOnlyDictionary<string, string> CodeMau,
    IReadOnlyList<string> KhaiNiemChuaDay,
    int BacGoiYToiDa = 3,
    string? GioiThieu = null,     // "Kiến thức cần nhớ" của chương (markdown), hiện ở danh sách bài và trong trang làm bài
    int? SoBaiDau = null);        // số bài liên tục qua các chương của nhóm, như sách (vd Toán và Python: Coding 1–254): số của bài thứ nhất

public sealed record ChuongTomTat(string Id, string Ten, int ThuTu, int SoBai, string? GioiThieu = null);
