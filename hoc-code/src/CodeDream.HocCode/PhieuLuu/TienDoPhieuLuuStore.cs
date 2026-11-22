using System.Collections.Concurrent;
using System.Text.Json;

namespace CodeDream.HocCode.PhieuLuu;

/// <summary>Kết quả tốt nhất của một màn: ba sao (Qua màn, Gọn, Nhanh) gộp qua mọi lần nộp, số lần nộp, lần nộp cuối.</summary>
public sealed record KetQuaGame(bool[] Sao, int SoLanNop, DateTimeOffset LanCuoi);

/// <summary>
/// Sao Robo phiêu lưu của từng tài khoản: mỗi tài khoản một file du-lieu/phieu-luu/&lt;userId&gt;.json (ghi đè cả file
/// qua file tạm rồi đổi tên, mất điện giữa chừng không hỏng file cũ). Chỉ ghi kết quả máy chủ đã chấm lại.
/// Tách khỏi BaiNopStore để số bài hoàn thành và tiến độ lớp của thầy cô không lẫn màn game.
/// </summary>
public sealed class TienDoPhieuLuuStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string? _thuMuc;
    readonly TimeProvider _gio;
    readonly ConcurrentDictionary<Guid, Dictionary<string, KetQuaGame>> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public TienDoPhieuLuuStore(string? thuMuc, TimeProvider? gio = null)
    {
        _thuMuc = thuMuc;
        _gio = gio ?? TimeProvider.System;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid userId) => _thuMuc is null ? null : Path.Combine(_thuMuc, userId.ToString("N") + ".json");

    Dictionary<string, KetQuaGame> Cua0(Guid userId) => _cache.GetOrAdd(userId, id =>
    {
        var f = File(id);
        if (f is null || !System.IO.File.Exists(f)) return [];
        try
        {
            var ds = JsonSerializer.Deserialize<Dictionary<string, KetQuaGame>>(System.IO.File.ReadAllText(f), Json) ?? [];
            // Mục hỏng (sửa tay, thiếu "sao"): coi như chưa có sao, không để lần nộp sau lỗi.
            return ds.Where(kv => kv.Value is not null).ToDictionary(kv => kv.Key,
                kv => kv.Value.Sao is { Length: 3 } ? kv.Value : kv.Value with { Sao = [false, false, false] });
        }
        catch (JsonException)
        {
            // File hỏng: cất sang tên khác để còn cứu được, rồi bắt đầu lại (không ghi đè mất dữ liệu cũ).
            System.IO.File.Move(f, $"{f}.hong-{_gio.GetUtcNow():yyyyMMddHHmmss}", overwrite: true);
            return [];
        }
    });

    public IReadOnlyDictionary<string, KetQuaGame> Cua(Guid userId)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
            return new Dictionary<string, KetQuaGame>(Cua0(userId));
    }

    /// <summary>Ghi một lần nộp; sao gộp với các lần trước (đã có sao nào thì giữ). Trả kết quả sau khi gộp.</summary>
    public KetQuaGame Ghi(Guid userId, string manId, bool qua, bool gon, bool nhanh)
    {
        lock (_khoa.GetOrAdd(userId, _ => new Lock()))
        {
            var ds = Cua0(userId);
            var cu = ds.GetValueOrDefault(manId);
            bool[] moi = [qua, gon, nhanh];
            var kq = new KetQuaGame(cu is null ? moi : [.. cu.Sao.Zip(moi, (a, b) => a || b)], (cu?.SoLanNop ?? 0) + 1, _gio.GetUtcNow());
            ds[manId] = kq;
            if (File(userId) is { } f)
            {
                var tam = f + ".tmp";
                using (var fs = new FileStream(tam, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(fs, ds, Json);
                    fs.Flush(flushToDisk: true);   // nằm trên đĩa rồi mới đổi tên: mất điện không còn file rỗng
                }
                System.IO.File.Move(tam, f, overwrite: true);
            }
            return kq;
        }
    }
}
