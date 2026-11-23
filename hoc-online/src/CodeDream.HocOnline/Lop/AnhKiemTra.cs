namespace CodeDream.HocOnline.Lop;

public sealed record Anh(string Ten, string DanhTinh, string Loai, DateTimeOffset Luc);

/// <summary>
/// Ảnh chụp khi người dạy kiểm tra đột xuất: du-lieu/anh/{lopId:N}/{danh tính}-{loại}-{thời điểm}.jpg.
/// Chỉ nhận JPEG (FF D8 FF) ≤ 3 MB; thư mục một lớp quá <paramref name="tongToiDa"/> byte thì xoá ảnh cũ nhất.
/// </summary>
public sealed class AnhKiemTra(string thuMuc, TimeProvider gio, long tongToiDa = AnhKiemTra.TongMacDinh)
{
    public const long CoToiDa = 3 * 1024 * 1024;
    public const long TongMacDinh = 500L * 1024 * 1024;
    public static readonly string[] CacLoai = ["man-hinh", "cam"];

    string ThuMucLop(Guid lopId) => Path.Combine(thuMuc, lopId.ToString("N"));

    public async Task<Anh> Luu(Guid lopId, string danhTinh, string loai, Stream duLieu, CancellationToken ct)
    {
        if (!CacLoai.Contains(loai)) throw new ArgumentException("Loại ảnh không hợp lệ", nameof(loai));
        // Đọc hết vào bộ nhớ (≤ 3 MB) để kiểm trước khi ghi: ảnh dở dang / không phải JPEG thì không ghi gì.
        var buf = new byte[CoToiDa + 1];
        var co = 0;
        int doc;
        while (co < buf.Length && (doc = await duLieu.ReadAsync(buf.AsMemory(co), ct)) > 0) co += doc;
        if (co > CoToiDa) throw new LoiApi(413, "Ảnh quá lớn (tối đa 3 MB).");
        if (co < 3 || buf[0] != 0xFF || buf[1] != 0xD8 || buf[2] != 0xFF) throw new LoiApi(415, "Chỉ nhận ảnh JPEG.");

        var luc = gio.GetUtcNow();
        var ten = $"{AnToan(danhTinh)}-{loai}-{luc:yyyyMMdd-HHmmss-fff}.jpg";
        var dir = Directory.CreateDirectory(ThuMucLop(lopId)).FullName;
        await File.WriteAllBytesAsync(Path.Combine(dir, ten), buf.AsMemory(0, co), CancellationToken.None);
        DonBot(dir, ten);
        return new Anh(ten, danhTinh, loai, luc);
    }

    /// <summary>Thư mục lớp quá tổng cho phép: xoá ảnh cũ nhất (trừ ảnh vừa lưu).</summary>
    void DonBot(string dir, string giu)
    {
        try
        {
            var ds = new DirectoryInfo(dir).EnumerateFiles("*.jpg").OrderBy(f => f.LastWriteTimeUtc).ToList();
            var tong = ds.Sum(f => f.Length);
            foreach (var f in ds)
            {
                if (tong <= tongToiDa) break;
                if (f.Name == giu) continue;
                tong -= f.Length;
                f.Delete();
            }
        }
        catch (IOException) { /* lần sau dọn tiếp */ }
    }

    /// <summary>Đường dẫn file ảnh, hoặc null nếu tên không hợp lệ / không có.</summary>
    public string? DuongDan(Guid lopId, string ten) =>
        TenFileAnToan.HopLe(ten, ".jpg") && File.Exists(Path.Combine(ThuMucLop(lopId), ten)) ? Path.Combine(ThuMucLop(lopId), ten) : null;

    static string AnToan(string s) => new([.. s.Select(c => char.IsAsciiLetterOrDigit(c) || c == '-' ? c : '_')]);
}

/// <summary>Tên file người dùng gửi lên đường dẫn: chỉ chữ/số ASCII, '-', '_', '.', không bắt đầu bằng '.', đúng đuôi.</summary>
public static class TenFileAnToan
{
    public static bool HopLe(string? ten, string duoi) =>
        ten is { Length: > 0 and <= 200 }
        && ten[0] != '.'
        && ten.EndsWith(duoi, StringComparison.Ordinal)
        && ten.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')
        && !ten.Contains("..", StringComparison.Ordinal);
}
