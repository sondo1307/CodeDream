namespace CodeDream.HocCode.AI;

/// <summary>
/// Xoay vòng nhiều API key của cùng một nhà cung cấp. Key bị lỗi 429/401/403 được
/// cho "nghỉ" một lúc để các request sau dùng key khác.
/// </summary>
public sealed class KeyPool(IReadOnlyList<string> keys, TimeProvider? clock = null)
{
    readonly TimeProvider _clock = clock ?? TimeProvider.System;
    readonly Dictionary<string, DateTimeOffset> _nghiDen = [];
    readonly Lock _lock = new();
    int _viTri;

    public int SoKey => keys.Count;

    /// <summary>Key kế tiếp không đang nghỉ, hoặc null khi tất cả đang nghỉ.</summary>
    public string? Lay()
    {
        lock (_lock)
        {
            var now = _clock.GetUtcNow();
            for (int i = 0; i < keys.Count; i++)
            {
                var key = keys[(_viTri + i) % keys.Count];
                if (_nghiDen.TryGetValue(key, out var den) && den > now) continue;
                _viTri = (_viTri + i + 1) % keys.Count;
                return key;
            }
            return null;
        }
    }

    public void ChoNghi(string key, TimeSpan thoiGian)
    {
        lock (_lock) _nghiDen[key] = _clock.GetUtcNow() + thoiGian;
    }

    /// <summary>Thử lần lượt các key; lỗi <see cref="ModelException.DoiKeyDuoc"/> thì chuyển key.</summary>
    public async Task<T> ThuLanLuotAsync<T>(Func<string, Task<T>> goi, TimeSpan nghiKhiLoi)
    {
        ModelException? loiCuoi = null;
        for (int lan = 0; lan < Math.Max(1, keys.Count); lan++)
        {
            var key = Lay() ?? throw loiCuoi ?? new ModelException("Tất cả API key đang bị giới hạn, thử lại sau ít phút.", false);
            try
            {
                return await goi(key);
            }
            catch (ModelException e) when (e.DoiKeyDuoc)
            {
                ChoNghi(key, nghiKhiLoi);
                loiCuoi = e;
            }
        }
        throw loiCuoi!;
    }
}
