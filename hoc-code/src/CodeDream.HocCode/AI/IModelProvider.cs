namespace CodeDream.HocCode.AI;

public sealed record TinNhan(bool LaHocSinh, string NoiDung);

/// <summary>Trường của JSON mà model phải trả về. Kiểu: "boolean" hoặc "string".</summary>
public sealed record TruongJson(string Ten, string Kieu);

public sealed record YeuCauModel(
    string Model,
    string HuongDan,                       // phần cố định nhất: được cache
    string? NguCanh,                       // đề bài: cố định theo bài, cũng được cache
    IReadOnlyList<TinNhan> TinNhan,        // tin cuối cùng phải là của học sinh
    int MaxTokens,
    IReadOnlyList<TruongJson>? TraVeJson = null,
    string? Effort = null);                // minimal | low | medium | high; null = mặc định của model

public sealed record KetQuaModel(
    string NoiDung,
    int TokenVao,
    int TokenRa,
    int TokenDocCache,
    bool BiTuChoi = false);

/// <summary>
/// Lỗi khi gọi model. <see cref="DoiKeyDuoc"/> = lỗi do key (429/401/403), thử key khác có thể được.
/// <see cref="TamThoi"/> = model đang bận/máy chủ lỗi (5xx, mất mạng): key vẫn tốt, chờ chút rồi thử lại hoặc đổi model.
/// </summary>
public sealed class ModelException(string message, bool doiKeyDuoc, Exception? inner = null, bool tamThoi = false, bool thuLaiDuoc = true, bool gioiHan = false)
    : Exception(message, inner)
{
    /// <summary>Vượt giới hạn tần suất (429) hoặc mọi key đang nghỉ: chờ khoảng một phút sẽ gọi lại được.</summary>
    public bool GioiHan { get; } = gioiHan;
    public bool DoiKeyDuoc { get; } = doiKeyDuoc;
    public bool TamThoi { get; } = tamThoi;
    /// <summary>false: đừng thử lại cùng model (ví dụ hết giờ chờ) — chuyển luôn sang model dự phòng.</summary>
    public bool ThuLaiDuoc { get; } = thuLaiDuoc;
}

public interface IModelProvider
{
    string Ten { get; }
    bool LaCheDoThu { get; }
    Task<KetQuaModel> GoiAsync(YeuCauModel yeuCau, CancellationToken ct = default);
}

/// <summary>
/// Nhà cung cấp gọi được kiểu streaming: <paramref name="nhanDoan"/> nhận từng đoạn chữ model vừa viết
/// (không tính phần suy nghĩ). Dùng để báo tiến độ và đo thời gian suy nghĩ / viết; kết quả trả về vẫn là cả câu.
/// </summary>
public interface IStreamProvider
{
    Task<KetQuaModel> GoiStreamAsync(YeuCauModel yeuCau, Action<string> nhanDoan, CancellationToken ct = default);
}

/// <summary>Nhà cung cấp có API gửi theo lô (rẻ hơn ~50%, trả kết quả sau vài phút đến vài giờ).</summary>
public interface IBatchProvider
{
    Task<IReadOnlyList<KetQuaModel>> GoiTheoLoAsync(IReadOnlyList<YeuCauModel> yeuCau, Action<string>? baoTienDo, CancellationToken ct = default);
}

public static class ModelProviderExtensions
{
    /// <summary>Gọi kiểu streaming nếu nhà cung cấp hỗ trợ và có người nhận đoạn chữ; không thì gọi thường.</summary>
    public static Task<KetQuaModel> GoiTheoDoiAsync(this IModelProvider p, YeuCauModel yc, Action<string>? nhanDoan, CancellationToken ct = default) =>
        nhanDoan is not null && p is IStreamProvider s ? s.GoiStreamAsync(yc, nhanDoan, ct) : p.GoiAsync(yc, ct);

    /// <summary>Gửi theo lô nếu nhà cung cấp hỗ trợ, không thì gọi lần lượt.</summary>
    public static async Task<IReadOnlyList<KetQuaModel>> GoiNhieuAsync(this IModelProvider p, IReadOnlyList<YeuCauModel> ds,
        bool theoLo, Action<string>? baoTienDo = null, CancellationToken ct = default)
    {
        if (ds.Count == 0) return [];
        if (theoLo && p is IBatchProvider lo) return await lo.GoiTheoLoAsync(ds, baoTienDo, ct);
        var kq = new List<KetQuaModel>();
        foreach (var yc in ds) kq.Add(await p.GoiAsync(yc, ct));
        return kq;
    }
}
