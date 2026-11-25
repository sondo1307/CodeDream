using System.Collections.Concurrent;
using System.Text.Json;

namespace CodeDream.HocCode.TienDo;

/// <summary>Một lần nộp bài đã được máy chủ chấm.</summary>
public sealed record BaiNop(
    string Id,
    string BaiId,
    string NgonNgu,
    string Code,
    string Loai,          // AC | WA | CE | RE | TLE
    int SoDung,
    int Tong,
    int ThoiGianMs,
    DateTimeOffset Luc);

/// <summary>Trạng thái một bài của một học viên: "dung" = đã hoàn thành (có lần nộp AC), "sai" = đã nộp nhưng chưa đúng.
/// Bài không có trong danh sách = chưa làm.</summary>
public sealed record TrangThaiBai(string TrangThai, int SoLanNop, int TotNhat, int Tong, DateTimeOffset LanCuoi);

/// <summary>
/// Lưu mọi lần nộp của từng tài khoản: mỗi tài khoản một file JSON Lines (du-lieu/bai-nop/&lt;userId&gt;.jsonl),
/// mỗi lần nộp ghi thêm một dòng, không bao giờ ghi đè (mất điện giữa chừng chỉ mất dòng đang ghi).
/// Kết quả do máy chủ chấm, học sinh không tự sửa được.
/// </summary>
public sealed class BaiNopStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    readonly string? _thuMuc;
    readonly ConcurrentDictionary<Guid, List<BaiNop>> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();
    readonly TimeProvider _gio;

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public BaiNopStore(string? thuMuc, TimeProvider? gio = null)
    {
        _thuMuc = thuMuc;
        _gio = gio ?? TimeProvider.System;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid userId) => _thuMuc is null ? null : Path.Combine(_thuMuc, userId.ToString("N") + ".jsonl");

    List<BaiNop> Cua(Guid userId) => _cache.GetOrAdd(userId, id =>
    {
        var f = File(id);
        if (f is null || !System.IO.File.Exists(f)) return [];
        var ds = new List<BaiNop>();
        foreach (var dong in System.IO.File.ReadLines(f))
        {
            if (string.IsNullOrWhiteSpace(dong)) continue;
            try { if (JsonSerializer.Deserialize<BaiNop>(dong, Json) is { } n) ds.Add(n); }
            catch (JsonException) { } // dòng cuối ghi dở khi mất điện: bỏ qua
        }
        return ds;
    });

    /// <param name="luc">Lúc em bấm nộp (máy chủ nhận yêu cầu); null = bây giờ. Chấm có thể mất vài giây: nộp lúc 23:59:55 mà
    /// chấm xong sau nửa đêm vẫn tính là nộp trong ngày cũ (thử thách mỗi ngày).</param>
    public BaiNop Ghi(Guid userId, string baiId, string ngonNgu, string code, string loai, int soDung, int tong, int thoiGianMs,
        DateTimeOffset? luc = null)
    {
        var n = new BaiNop(Guid.NewGuid().ToString("N")[..12], baiId, ngonNgu, code, loai, soDung, tong, thoiGianMs, luc ?? _gio.GetUtcNow());
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
        {
            var ds = Cua(userId);
            if (File(userId) is { } f) GhiDong(f, JsonSerializer.Serialize(n, Json));
            ds.Add(n);
        }
        return n;
    }

    /// <summary>Ghi thêm một dòng. Dòng cuối cũ ghi dở (mất điện) thì xuống dòng trước, để dòng mới không dính vào nó.</summary>
    internal static void GhiDong(string duongDan, string dong)
    {
        using var fs = new FileStream(duongDan, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        var dauDong = fs.Length == 0;
        if (!dauDong) { fs.Seek(-1, SeekOrigin.End); dauDong = fs.ReadByte() == '\n'; }
        fs.Seek(0, SeekOrigin.End);
        var b = System.Text.Encoding.UTF8.GetBytes((dauDong ? "" : "\n") + dong + "\n");
        fs.Write(b);
        fs.Flush(flushToDisk: true);
    }

    /// <summary>Các lần nộp một bài, mới nhất trước.</summary>
    public IReadOnlyList<BaiNop> LichSu(Guid userId, string baiId)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
            return Cua(userId).Where(n => n.BaiId == baiId).OrderByDescending(n => n.Luc).ToList();
    }

    /// <summary>Mọi lần nộp của một tài khoản (bản sao), theo thứ tự nộp.</summary>
    public IReadOnlyList<BaiNop> TatCa(Guid userId)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
            return Cua(userId).ToList();
    }

    public BaiNop? Lay(Guid userId, string id)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
            return Cua(userId).FirstOrDefault(n => n.Id == id);
    }

    /// <summary>Trạng thái mọi bài đã nộp (bài không có = chưa làm).</summary>
    public IReadOnlyDictionary<string, TrangThaiBai> TrangThai(Guid userId)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
            return Cua(userId).GroupBy(n => n.BaiId).ToDictionary(g => g.Key, g =>
            {
                var tot = g.MaxBy(n => (n.Loai == "AC", n.SoDung))!;
                return new TrangThaiBai(g.Any(n => n.Loai == "AC") ? "dung" : "sai", g.Count(), tot.SoDung, tot.Tong, g.Max(n => n.Luc));
            });
    }
}
