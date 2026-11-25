using System.Globalization;

namespace CodeDream.HocOnline.Lop;

/// <summary>BuoiLuc (v3): giờ bắt đầu buổi (+07:00) đọc từ tên file buoi-…, null nếu file không gắn buổi.</summary>
public sealed record FileGhiHinh(string Ten, long CoByte, DateTime Luc, DateTimeOffset? BuoiLuc = null);

/// <summary>
/// File ghi hình của lớp. Egress ghi vào {ThuMucEgress}/{thương hiệu}/{lopId:N}/{yyyyMMdd-HHmmss-fff giờ VN}.mp4 bên trong container,
/// cùng thư mục với {thuMuc}/{lopId:N}/ trên máy này.
/// </summary>
public sealed class KhoGhiHinh(string thuMuc, string thuMucEgress, string thuongHieu, TimeProvider gio)
{
    public string ThuMucLop(Guid lopId) => Path.Combine(thuMuc, lopId.ToString("N"));

    /// <summary>Tên file mới và đường dẫn bên trong container egress.</summary>
    /// <summary>(v3) Có buổi: buoi-{yyyyMMdd-HHmm giờ bắt đầu buổi, giờ VN}_{yyyyMMdd-HHmmss-fff}.mp4 (mục 10).</summary>
    public (string Ten, string DuongDanEgress) FileMoi(Guid lopId, DateTimeOffset? batDauBuoi = null)
    {
        // Không tự tạo thư mục: egress (uid 1001 trong container) tự tạo. Thư mục do web tạo (755, chủ là người khác)
        // sẽ chặn egress ghi file trên Linux.
        // Giờ VN (+07:00) cố định, không theo múi giờ của máy chủ: thư mục lớp đọc lại tên này như giờ VN (mục 22.2).
        // Có mili giây: dừng rồi ghi lại trong cùng giây không đè file.
        var ten = $"{Vn.Gio(gio.GetUtcNow()):yyyyMMdd-HHmmss-fff}.mp4";
        if (batDauBuoi is { } b) ten = $"buoi-{Vn.Gio(b):yyyyMMdd-HHmm}_{ten}";
        return (ten, $"{thuMucEgress.TrimEnd('/')}/{thuongHieu}/{lopId:N}/{ten}");
    }

    /// <summary>Giờ bắt đầu buổi trong tên file "buoi-yyyyMMdd-HHmm_…", null nếu không có.</summary>
    public static DateTimeOffset? BuoiLuc(string ten) =>
        ten.StartsWith("buoi-", StringComparison.Ordinal) && ten.Length > 19 && ten[18] == '_'
        && DateTime.TryParseExact(ten[5..18], "yyyyMMdd-HHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? new DateTimeOffset(d, Vn.Offset) : null;

    /// <summary>Phần thời điểm ghi của tên file (bỏ tiền tố buoi-…_) để xếp mới nhất trước.</summary>
    static string LucGhi(string ten) => BuoiLuc(ten) is null ? ten : ten[19..];

    public List<FileGhiHinh> DanhSach(Guid lopId)
    {
        var dir = new DirectoryInfo(ThuMucLop(lopId));
        if (!dir.Exists) return [];
        return [.. dir.EnumerateFiles("*.mp4").Where(f => TenFileAnToan.HopLe(f.Name, ".mp4"))
            .OrderByDescending(f => LucGhi(f.Name), StringComparer.Ordinal)
            .Select(f => new FileGhiHinh(f.Name, f.Length, f.LastWriteTimeUtc, BuoiLuc(f.Name)))];
    }

    public string? DuongDan(Guid lopId, string ten)
    {
        if (!TenFileAnToan.HopLe(ten, ".mp4")) return null;
        var p = Path.Combine(ThuMucLop(lopId), ten);
        return File.Exists(p) ? p : null;
    }
}
