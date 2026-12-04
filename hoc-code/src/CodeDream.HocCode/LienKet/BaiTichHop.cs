using CodeDream.HocCode.AI;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.LienKet;

/// <summary>Một bài gửi sang QLĐT để thầy cô chọn bài giao BTVN. Chỉ tên và vị trí: không có đề, test, lời giải.</summary>
public sealed record BaiChoQldt(string Id, string TieuDe, string? Chuong, int ThuTu, int SoHienThi, string? MaGoc);

/// <summary>Chương (kèm nhóm, tên ngắn) và mọi bài, để QLĐT dựng cây nhóm → chương → bài.</summary>
public sealed record DanhSachBaiChoQldt(IReadOnlyList<ChuongChoQldt> Chuong, IReadOnlyList<BaiChoQldt> Bai);

/// <summary>
/// GET /api/tich-hop/qldt/bai: danh sách bài cho ô "BTVN trên web học code" ở QLĐT (máy chủ gọi máy chủ, khoá X-Tich-Hop-Key).
/// Lấy từ kho bài đang dùng (kể cả bài thầy cô thêm / sửa ở trang Soạn bài). Bài riêng của đề thi nằm trong đề, không ở kho bài,
/// nên không có ở đây.
/// </summary>
public static class BaiTichHop
{
    public static DanhSachBaiChoQldt DanhSach(BaiHocStore s) =>
        new(ChuongTichHop.DanhSach(s),
            s.DanhSach().Select(b => new BaiChoQldt(b.Id, b.TieuDe, b.Chuong, b.ThuTu, b.SoHienThi > 0 ? b.SoHienThi : b.ThuTu, b.MaGoc)).ToList());
}

/// <summary>Kiểm khoá X-Tich-Hop-Key của các API máy chủ QLĐT gọi (/api/tich-hop/qldt/...).</summary>
public static class KhoaTichHopQldt
{
    /// <summary>null = khoá đúng; còn lại là kết quả lỗi để trả ngay (503 chưa bật tích hợp, 401 sai khoá).</summary>
    public static IResult? KiemTra(HttpContext ctx, ApiKeyFile keys)
    {
        var khoa = keys.Qldt.KhoaTichHop;
        if (string.IsNullOrWhiteSpace(khoa))
            return Results.Json(new { loi = "Chưa bật tích hợp QLĐT (Qldt.KhoaTichHop trong api-keys.json)." }, statusCode: 503);
        var gui = ctx.Request.Headers["X-Tich-Hop-Key"].ToString();
        if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(gui), System.Text.Encoding.UTF8.GetBytes(khoa)))
            return Results.Json(new { loi = "Sai khoá tích hợp." }, statusCode: 401);
        return null;
    }
}
