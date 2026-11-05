namespace CodeDream.HocCode.Models;

public sealed record TestCongKhai(string DauVao, string MongDoi);

/// <summary>Một bài học. Không chứa lời giải mẫu: thứ gì không có ở đây thì AI không thể làm lộ.</summary>
public sealed record BaiHoc(
    string Id,
    string TieuDe,
    string MoTaNgan,
    string NhomTuoi,              // cap1, cap2, cap3, daihoc
    string NgonNgu,
    string DeBai,
    string CodeMau,
    IReadOnlyList<TestCongKhai> Tests,
    int BacGoiYToiDa,             // 1..4, giáo viên đặt cho từng bài
    IReadOnlyList<string> KhaiNiemChuaDay);

public sealed record BaiHocTomTat(string Id, string TieuDe, string MoTaNgan, string NhomTuoi);
