using System.Collections.Concurrent;
using System.Text.Json;

namespace CodeDream.HocCode.TienDo;

/// <summary>
/// Bài học sinh đánh dấu ★ để nổi bật trong danh sách và quay lại làm sau: mỗi tài khoản một file JSON
/// (du-lieu/danh-dau/&lt;userId&gt;.json) chứa mã các bài. Ghi ra file tạm rồi đổi tên, mất điện giữa chừng vẫn còn bản cũ.
/// </summary>
public sealed class DanhDauStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string? _thuMuc;
    readonly ConcurrentDictionary<Guid, HashSet<string>> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public DanhDauStore(string? thuMuc)
    {
        _thuMuc = thuMuc;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid u) => _thuMuc is null ? null : Path.Combine(_thuMuc, u.ToString("N") + ".json");

    HashSet<string> Cua(Guid u) => _cache.GetOrAdd(u, id =>
    {
        if (File(id) is { } f && System.IO.File.Exists(f))
            try { return JsonSerializer.Deserialize<HashSet<string>>(System.IO.File.ReadAllText(f), Json) ?? []; }
            catch (JsonException) { }
        return [];
    });

    /// <summary>Mã các bài đang đánh dấu.</summary>
    public IReadOnlyList<string> Lay(Guid u)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock())) return Cua(u).Order().ToList();
    }

    public bool CoDanhDau(Guid u, string baiId)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock())) return Cua(u).Contains(baiId);
    }

    public void Dat(Guid u, string baiId, bool co)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock()))
        {
            var ds = Cua(u);
            if (!(co ? ds.Add(baiId) : ds.Remove(baiId)) || File(u) is not { } f) return;
            var tam = f + ".tmp";
            System.IO.File.WriteAllText(tam, JsonSerializer.Serialize(ds.Order(), Json));
            System.IO.File.Move(tam, f, overwrite: true);
        }
    }
}
