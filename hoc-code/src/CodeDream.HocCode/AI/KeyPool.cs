namespace CodeDream.HocCode.AI;

/// <summary>
/// Xoay vòng nhiều API key của cùng một nhà cung cấp. Key bị lỗi 429/401/403 được
/// cho "nghỉ" một lúc để các request sau dùng key khác.
/// </summary>
public sealed class KeyPool(IReadOnlyList<string> keys, TimeProvider? clock = null, Func<TimeSpan, Task>? cho = null)
{
    readonly TimeProvider _clock = clock ?? TimeProvider.System;
    readonly Func<TimeSpan, Task> _cho = cho ?? (t => Task.Delay(t));
    static readonly TimeSpan[] ChoThuLai = [TimeSpan.FromSeconds(1.5), TimeSpan.FromSeconds(4)];
    readonly Dictionary<string, DateTimeOffset> _nghiDen = [];
    readonly Lock _lock = new();
    int _viTri;

    public int SoKey => keys.Count;

    /// <summary>
    /// Key kế tiếp không đang nghỉ cho model <paramref name="model"/>, hoặc null khi tất cả đang nghỉ.
    /// Key sai/không có quyền thì nghỉ với mọi model; hết hạn mức (429) chỉ nghỉ với model đó
    /// (Gemini đặt hạn mức riêng cho từng model).
    /// </summary>
    public string? Lay(string? model = null)
    {
        lock (_lock)
        {
            var now = _clock.GetUtcNow();
            bool DangNghi(string k) => _nghiDen.TryGetValue(k, out var den) && den > now;
            for (int i = 0; i < keys.Count; i++)
            {
                var key = keys[(_viTri + i) % keys.Count];
                if (DangNghi(key) || (model is not null && DangNghi($"{key}|{model}"))) continue;
                _viTri = (_viTri + i + 1) % keys.Count;
                return key;
            }
            return null;
        }
    }

    public void ChoNghi(string key, TimeSpan thoiGian, string? model = null)
    {
        lock (_lock) _nghiDen[model is null ? key : $"{key}|{model}"] = _clock.GetUtcNow() + thoiGian;
    }

    /// <summary>
    /// Thử lần lượt các key: lỗi do key (<see cref="ModelException.DoiKeyDuoc"/>) thì cho key nghỉ và chuyển key;
    /// model bận (<see cref="ModelException.TamThoi"/>) thì giữ key, chờ 1,5s rồi 4s và thử lại.
    /// </summary>
    public async Task<T> ThuLanLuotAsync<T>(Func<string, Task<T>> goi, TimeSpan nghiKhiLoi, string? model = null)
    {
        ModelException? loiCuoi = null;
        for (int lan = 0; lan < Math.Max(1, keys.Count); lan++)
        {
            var key = Lay(model) ?? throw loiCuoi ?? new ModelException("Tất cả API key đang bị giới hạn, thử lại sau ít phút.", false, gioiHan: true);
            for (int thuLai = 0; ; thuLai++)
            {
                try
                {
                    return await goi(key);
                }
                catch (ModelException e) when (e.TamThoi && e.ThuLaiDuoc && thuLai < ChoThuLai.Length)
                {
                    await _cho(ChoThuLai[thuLai]);
                }
                catch (ModelException e) when (e.DoiKeyDuoc)
                {
                    ChoNghi(key, nghiKhiLoi, e.GioiHan ? model : null);
                    loiCuoi = e;
                    break;
                }
            }
        }
        throw loiCuoi!;
    }
}
