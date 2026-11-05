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
    IReadOnlyList<TruongJson>? TraVeJson = null);

public sealed record KetQuaModel(
    string NoiDung,
    int TokenVao,
    int TokenRa,
    int TokenDocCache,
    bool BiTuChoi = false);

/// <summary>Lỗi khi gọi model. <see cref="DoiKeyDuoc"/> = thử key khác có thể được.</summary>
public sealed class ModelException(string message, bool doiKeyDuoc, Exception? inner = null)
    : Exception(message, inner)
{
    public bool DoiKeyDuoc { get; } = doiKeyDuoc;
}

public interface IModelProvider
{
    string Ten { get; }
    bool LaCheDoThu { get; }
    Task<KetQuaModel> GoiAsync(YeuCauModel yeuCau, CancellationToken ct = default);
}
