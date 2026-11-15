using System.Collections.Concurrent;
using CodeDream.HocCode.AI;

namespace CodeDream.HocCode.TroGiang;

/// <summary>Trạng thái một phiên chat: một học viên, một bài. Lưu trong bộ nhớ (bản thử nghiệm).</summary>
public sealed class Phien
{
    public required string BaiId { get; init; }
    public List<TinNhan> LichSu { get; } = [];
    public int SoLanGoiYThem { get; set; }
    public string? MaBaiNop { get; set; }
    public DateTimeOffset? LanGoiYThemCuoi { get; set; }
    // Nút "Gợi ý" (soạn sẵn): bậc giữ qua các lần sửa code, chỉ reset khi đổi loại lỗi.
    public int SoLanSoanSan { get; set; }
    public string? LoaiLoiSoanSan { get; set; }
    public string? MaCodeSoanSan { get; set; }
    public DateTimeOffset? LanSoanSanCuoi { get; set; }
    public Lock Khoa { get; } = new();
}

public sealed class PhienStore(TimeProvider clock)
{
    readonly ConcurrentDictionary<string, Phien> _phien = new();
    readonly ConcurrentDictionary<string, int> _demNgay = new();

    public DateTimeOffset BayGio => clock.GetUtcNow();

    public Phien LayHoacTao(string hocVienId, string baiId) =>
        _phien.GetOrAdd($"{hocVienId}|{baiId}", _ => new Phien { BaiId = baiId });

    public void Xoa(string hocVienId, string baiId) => _phien.TryRemove($"{hocVienId}|{baiId}", out _);

    /// <summary>Tăng bộ đếm câu hỏi trong ngày; false nếu đã vượt hạn mức.</summary>
    public bool ConHanMuc(string khoa, int gioiHan)
    {
        var ngay = clock.GetUtcNow().AddHours(7).ToString("yyyy-MM-dd"); // ngày theo giờ Việt Nam
        var dem = _demNgay.AddOrUpdate($"{ngay}|{khoa}", 1, (_, c) => c + 1);
        return dem <= gioiHan;
    }

    public void HoanLai(string khoa)
    {
        var ngay = clock.GetUtcNow().AddHours(7).ToString("yyyy-MM-dd");
        _demNgay.AddOrUpdate($"{ngay}|{khoa}", 0, (_, c) => Math.Max(0, c - 1));
    }
}
