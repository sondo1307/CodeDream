using System.Collections.Concurrent;
using System.Text.Json;
using CodeDream.HocCode.HoiDap;

namespace CodeDream.HocCode.TienDo;

/// <summary>Một bản code học sinh bấm "Lưu" (khác bản nháp tự lưu trong trình duyệt: bản này theo tài khoản, máy nào cũng mở lại được).</summary>
public sealed record BanLuu(string Id, string NgonNgu, string Code, string Ten, DateTimeOffset Luc);

/// <summary>Các bản đã lưu và dấu sao của một bài.</summary>
public sealed record LuuCuaBai(bool DanhDau, IReadOnlyList<BanLuu> Ban);

/// <summary>
/// Bản code đã lưu và bài đánh dấu của từng tài khoản: mỗi tài khoản một file JSON (du-lieu/ban-luu/&lt;userId&gt;.json).
/// Ghi ra file tạm rồi đổi tên, nên mất điện giữa chừng vẫn còn bản cũ nguyên vẹn.
/// </summary>
public sealed class BanLuuStore
{
    public const int SoBanToiDa = 20;
    public const int DoDaiCodeToiDa = 50_000;

    sealed class DuLieu
    {
        public Dictionary<string, List<BanLuu>> Ban { get; set; } = [];
        public HashSet<string> DanhDau { get; set; } = [];
    }

    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    readonly string? _thuMuc;
    readonly TimeProvider _gio;
    readonly ConcurrentDictionary<Guid, DuLieu> _cache = new();
    readonly ConcurrentDictionary<Guid, Lock> _khoa = new();

    /// <param name="thuMuc">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public BanLuuStore(string? thuMuc, TimeProvider? gio = null)
    {
        _thuMuc = thuMuc;
        _gio = gio ?? TimeProvider.System;
        if (thuMuc is not null) Directory.CreateDirectory(thuMuc);
    }

    string? File(Guid u) => _thuMuc is null ? null : Path.Combine(_thuMuc, u.ToString("N") + ".json");

    DuLieu Cua(Guid u) => _cache.GetOrAdd(u, id =>
    {
        if (File(id) is { } f && System.IO.File.Exists(f))
            try { return JsonSerializer.Deserialize<DuLieu>(System.IO.File.ReadAllText(f), Json) ?? new(); }
            catch (JsonException) { }
        return new();
    });

    void Ghi(Guid u, DuLieu d)
    {
        if (File(u) is not { } f) return;
        var tam = f + ".tmp";
        System.IO.File.WriteAllText(tam, JsonSerializer.Serialize(d, Json));
        System.IO.File.Move(tam, f, overwrite: true);
    }

    T Lam<T>(Guid u, Func<DuLieu, T> viec)
    {
        lock (_khoa.GetOrAdd(u, _ => new Lock())) return viec(Cua(u));
    }

    public LuuCuaBai Lay(Guid u, string baiId) => Lam(u, d =>
        new LuuCuaBai(d.DanhDau.Contains(baiId), d.Ban.GetValueOrDefault(baiId)?.ToList() ?? []));

    /// <summary>Mã các bài đang đánh dấu (để danh sách bài hiện ★).</summary>
    public IReadOnlyList<string> DanhDau(Guid u) => Lam(u, d => d.DanhDau.Order().ToList());

    /// <summary>Lưu một bản mới lên đầu; quá <see cref="SoBanToiDa"/> bản thì bỏ bản cũ nhất.</summary>
    public BanLuu Luu(Guid u, string baiId, string ngonNgu, string code, string? ten)
    {
        if (code.Length > DoDaiCodeToiDa) throw new LoiHoiDap("Code quá dài, chưa lưu được.", 400);
        var tenGon = string.IsNullOrWhiteSpace(ten) ? null : ten.Trim();
        if (tenGon is { Length: > 80 }) tenGon = tenGon[..80];
        var b = new BanLuu(Guid.NewGuid().ToString("N")[..10], ngonNgu, code, tenGon ?? "", _gio.GetUtcNow());
        return Lam(u, d =>
        {
            var ds = d.Ban.TryGetValue(baiId, out var x) ? x : d.Ban[baiId] = [];
            ds.Insert(0, b);
            if (ds.Count > SoBanToiDa) ds.RemoveRange(SoBanToiDa, ds.Count - SoBanToiDa);
            Ghi(u, d);
            return b;
        });
    }

    public bool Xoa(Guid u, string baiId, string id) => Lam(u, d =>
    {
        if (!d.Ban.TryGetValue(baiId, out var ds) || ds.RemoveAll(b => b.Id == id) == 0) return false;
        if (ds.Count == 0) d.Ban.Remove(baiId);
        Ghi(u, d);
        return true;
    });

    public void DatDanhDau(Guid u, string baiId, bool co) => Lam(u, d =>
    {
        var doi = co ? d.DanhDau.Add(baiId) : d.DanhDau.Remove(baiId);
        if (doi) Ghi(u, d);
        return doi;
    });
}
