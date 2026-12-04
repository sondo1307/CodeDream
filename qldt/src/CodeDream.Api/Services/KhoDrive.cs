using CodeDream.Shared.Models;

namespace CodeDream.Api.Services;

/// <summary>
/// Kho Google Drive cho <see cref="ThuMucLopService"/>: thư mục cha null = thư mục gốc Admin cấu hình (folder id đã chia sẻ
/// cho tài khoản dịch vụ). Dựng đúng cây "Lớp học / &lt;tên lớp&gt; / 4 thư mục con" như kho máy chủ; lưu lại cùng đánh giá
/// thì cập nhật nội dung file cũ (Files.Update) thay vì tạo file mới.
/// </summary>
public sealed class KhoDrive(IDriveApi api, string thuMucGocId) : IKhoLuuFile
{
    public string Ma => KhoLuu.Drive;

    public string ThuMucGocId { get; } = thuMucGocId;

    public async Task<ThuMucKho?> LayThuMuc(string id, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(id)) return null;
        var m = await api.Lay(id, ct);
        if (m is null || m.DaXoa || !m.LaThuMuc) return null;
        return new ThuMucKho(m.Id, m.Ten, m.ChaIds.FirstOrDefault());
    }

    public async Task<List<ThuMucKho>> TimThuMuc(string? chaId, string ten, CancellationToken ct = default) =>
        (await api.TimThuMuc(chaId ?? ThuMucGocId, ten, ct))
            .Where(m => m.LaThuMuc && !m.DaXoa && string.Equals(m.Ten, ten, StringComparison.OrdinalIgnoreCase))
            .Select(m => new ThuMucKho(m.Id, m.Ten, chaId))
            .ToList();

    /// <summary>Tạo thư mục; trùng tên trong thư mục cha thì thêm " (1)", " (2)"… như kho máy chủ (Drive cho phép trùng tên, dễ nhầm).</summary>
    public async Task<string> TaoThuMuc(string? chaId, string ten, CancellationToken ct = default)
    {
        var cha = chaId ?? ThuMucGocId;
        var moi = ten;
        for (var i = 1; (await api.TimThuMuc(cha, moi, ct)).Any(m => m.LaThuMuc && !m.DaXoa) && i < 100; i++)
            moi = $"{ten} ({i})";
        return await api.TaoThuMuc(cha, moi, ct);
    }

    public Task DoiTen(string id, string ten, CancellationToken ct = default) => api.DoiTen(id, ten, ct);

    public async Task<string> GhiFile(string thuMucId, string ten, string loaiNoiDung, Stream noiDung, string? idCu, Guid? nguoiId, CancellationToken ct = default)
    {
        if (idCu is not null && await api.Lay(idCu, ct) is { DaXoa: false, LaThuMuc: false } cu)
        {
            var dungCho = cu.ChaIds.Contains(thuMucId);
            var boCha = cu.ChaIds.Where(c => c != thuMucId).ToList();
            await api.CapNhatFile(cu.Id, ten, loaiNoiDung, noiDung, dungCho ? null : thuMucId, boCha, ct);
            return cu.Id;
        }
        return await api.TaoFile(thuMucId, ten, loaiNoiDung, noiDung, ct);
    }
}
