using CodeDream.Shared.Models;

namespace CodeDream.Api.Services;

/// <summary>Một thư mục trong kho lưu file: id trong kho, tên, id thư mục cha (null = gốc của kho).</summary>
public sealed record ThuMucKho(string Id, string Ten, string? ChaId);

/// <summary>
/// Thao tác tối thiểu trên một kho lưu file mà <see cref="ThuMucLopService"/> cần để dựng cây
/// "Lớp học / &lt;tên lớp&gt; / 4 thư mục con" và ghi / thay file đánh giá. Id là chuỗi do kho tự đặt
/// (Guid của tep_luu_tru với kho máy chủ, file id với Google Drive). Thư mục cha null = gốc của kho
/// (với Google Drive là thư mục gốc admin cấu hình).
/// Bản cài: <see cref="KhoMayChu"/> (Lưu trữ QLĐT) và <see cref="KhoDrive"/> (Google Drive, gửi qua hàng đợi nền của <see cref="DriveLuuTruService"/>).
/// </summary>
public interface IKhoLuuFile
{
    /// <summary>Mã kho, xem <see cref="KhoLuu"/>; là khoá ánh xạ trong bảng thu_muc_lop_kho / tep_danh_gia_kho.</summary>
    string Ma { get; }

    /// <summary>Thư mục còn dùng (chưa bị xoá / vào thùng rác); null nếu không còn.</summary>
    Task<ThuMucKho?> LayThuMuc(string id, CancellationToken ct = default);

    /// <summary>Các thư mục còn dùng trùng tên (không phân biệt hoa thường) trong thư mục cha, cũ nhất trước.</summary>
    Task<List<ThuMucKho>> TimThuMuc(string? chaId, string ten, CancellationToken ct = default);

    /// <summary>Tạo thư mục; trả về id. Kho tự xử lý trùng tên (máy chủ: thêm " (1)").</summary>
    Task<string> TaoThuMuc(string? chaId, string ten, CancellationToken ct = default);

    Task DoiTen(string id, string ten, CancellationToken ct = default);

    /// <summary>
    /// Ghi file vào thư mục. <paramref name="idCu"/> = file đã ghi lần trước cho cùng nguồn: còn dùng thì THAY nội dung
    /// (Drive: update thay vì tạo mới), đặt lại tên và đưa về thư mục này; không còn thì tạo file mới. Trả về id file.
    /// </summary>
    Task<string> GhiFile(string thuMucId, string ten, string loaiNoiDung, Stream noiDung, string? idCu, Guid? nguoiId, CancellationToken ct = default);
}

/// <summary>Kho Lưu trữ trên máy chủ (bảng tep_luu_tru, file ở AppConfig.LuuTruDir).</summary>
public sealed class KhoMayChu(LuuTruService luuTru) : IKhoLuuFile
{
    public string Ma => KhoLuu.MayChu;

    public async Task<ThuMucKho?> LayThuMuc(string id, CancellationToken ct = default) =>
        Guid.TryParse(id, out var g) && await luuTru.ThuMucDangDung(g) is { } t ? SangThuMuc(t) : null;

    public async Task<List<ThuMucKho>> TimThuMuc(string? chaId, string ten, CancellationToken ct = default) =>
        (await luuTru.ThuMucTheoTen(SangGuid(chaId), ten)).Select(SangThuMuc).ToList();

    public async Task<string> TaoThuMuc(string? chaId, string ten, CancellationToken ct = default) =>
        (await luuTru.TaoThuMucHeThong(SangGuid(chaId), ten)).Id.ToString();

    public Task DoiTen(string id, string ten, CancellationToken ct = default) =>
        luuTru.DoiTenHeThong(Guid.Parse(id), ten);

    public async Task<string> GhiFile(string thuMucId, string ten, string loaiNoiDung, Stream noiDung, string? idCu, Guid? nguoiId, CancellationToken ct = default) =>
        (await luuTru.GhiFileHeThong(Guid.Parse(thuMucId), ten, loaiNoiDung, noiDung, SangGuid(idCu), nguoiId)).Id.ToString();

    private static ThuMucKho SangThuMuc(TepLuuTru t) => new(t.Id.ToString(), t.Ten, t.ThuMucChaId?.ToString());

    private static Guid? SangGuid(string? id) => Guid.TryParse(id, out var g) ? g : null;
}

/// <summary>Yêu cầu lưu một file vào thư mục lớp. Ghi được ra JSON (hàng đợi kho ngoài lưu lại để gửi nền).</summary>
/// <param name="ThuMuc">Thư mục con, xem <see cref="ThuMucLop"/>.</param>
/// <param name="LoaiDanhGia">File đánh giá (<see cref="LoaiFileDanhGia"/>) cùng <paramref name="NguonId"/>: lưu lại thì thay bản cũ. Null = file thường (ảnh/video tải lên).</param>
public sealed record YeuCauLuuFileLop(
    Guid LopHocId, string ThuMuc, string TenFile, string LoaiNoiDung,
    string? LoaiDanhGia = null, Guid? NguonId = null, Guid? NguoiId = null);

/// <summary>Trạng thái kho ngoài cho trang cấu hình (không chứa bí mật).</summary>
/// <param name="ThuMucGoc">Folder id thư mục gốc (công khai).</param>
/// <param name="Email">Email tài khoản dịch vụ (có = đã có file khoá).</param>
/// <param name="SoCho">Số việc đang chờ gửi; <paramref name="SoLoi"/>: số việc đã dừng vì lỗi.</param>
public sealed record TrangThaiKhoNgoai(bool SanSang, string? MoTa, string? ThuMucGoc = null, string? Email = null, int SoCho = 0, int SoLoi = 0);

/// <summary>
/// Chỗ cắm kho ngoài (Google Drive: <see cref="DriveLuuTruService"/>). Kho ngoài không được làm chậm thao tác người dùng: <see cref="XepHang"/>
/// chỉ chép nội dung vào chỗ giữ bền (file tạm + bảng hàng đợi) rồi trả về; một dịch vụ nền gửi đi, thử lại có giãn cách,
/// và dùng <see cref="ThuMucLopService.LuuFile"/> với <see cref="IKhoLuuFile"/> của kho đó để dựng đúng cây thư mục lớp
/// và thay file cũ. Đăng ký: services.AddScoped&lt;IKhoNgoai, ...&gt;(). Chưa đăng ký thì chế độ "Google Drive" lưu tạm trên máy chủ.
/// </summary>
public interface IKhoNgoai
{
    /// <summary>Mã kho, xem <see cref="KhoLuu"/> (vd KhoLuu.Drive).</summary>
    string Ma { get; }

    Task<TrangThaiKhoNgoai> TrangThai(CancellationToken ct = default);

    /// <summary>Nhận một file cần gửi. Phải chép hết <paramref name="noiDung"/> trước khi trả về (luồng sẽ bị đóng sau đó).</summary>
    Task XepHang(YeuCauLuuFileLop yc, Stream noiDung, CancellationToken ct = default);

    /// <summary>Lớp vừa đổi tên: đổi tên thư mục lớp bên kho ngoài (qua hàng đợi, không chờ).</summary>
    Task DoiTenLop(Guid lopId, CancellationToken ct = default);
}
