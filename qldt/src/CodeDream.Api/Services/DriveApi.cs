using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Google;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using DriveFile = Google.Apis.Drive.v3.Data.File;

namespace CodeDream.Api.Services;

/// <summary>Một file / thư mục trên Google Drive (chỉ các trường cần dùng).</summary>
public sealed record DriveMuc(string Id, string Ten, bool LaThuMuc, bool DaXoa, IReadOnlyList<string> ChaIds);

/// <summary>Loại lỗi Drive, quyết định hàng đợi làm gì tiếp.</summary>
public enum LoaiLoiDrive
{
    /// <summary>Mạng chập chờn, Google quá tải / giới hạn tốc độ: thử lại sau.</summary>
    TamThoi,

    /// <summary>Cấu hình sai (khoá sai, thư mục chưa chia sẻ, chưa bật Drive API, hết dung lượng…): mọi file đều sẽ lỗi, dừng lượt gửi và thử lại sau.</summary>
    CauHinh,

    /// <summary>Lỗi riêng của file này, thử lại vô ích.</summary>
    VinhVien,
}

/// <summary>Lỗi khi gọi Google Drive, thông báo tiếng Việt (không chứa bí mật).</summary>
public sealed class LoiDrive(string thongBao, LoaiLoiDrive loai, Exception? goc = null) : Exception(thongBao, goc)
{
    public LoaiLoiDrive Loai { get; } = loai;
}

/// <summary>
/// Thao tác Google Drive tối thiểu mà <see cref="KhoDrive"/> cần (bản thật: <see cref="DriveApiGoogle"/>; test dùng bản giả).
/// Mọi lời gọi hỗ trợ cả Shared Drive (supportsAllDrives). Lỗi ném ra là <see cref="LoiDrive"/>.
/// </summary>
public interface IDriveApi
{
    /// <summary>Email tài khoản dịch vụ đang dùng.</summary>
    string Email { get; }

    /// <summary>File / thư mục theo id; null nếu không có hoặc tài khoản dịch vụ không thấy (404).</summary>
    Task<DriveMuc?> Lay(string id, CancellationToken ct = default);

    /// <summary>Thư mục con (chưa vào thùng rác) có tên đúng <paramref name="ten"/> trong <paramref name="chaId"/>, cũ nhất trước.</summary>
    Task<List<DriveMuc>> TimThuMuc(string chaId, string ten, CancellationToken ct = default);

    Task<string> TaoThuMuc(string chaId, string ten, CancellationToken ct = default);

    Task DoiTen(string id, string ten, CancellationToken ct = default);

    Task<string> TaoFile(string chaId, string ten, string loaiNoiDung, Stream noiDung, CancellationToken ct = default);

    /// <summary>Thay nội dung + tên file; <paramref name="themCha"/> / <paramref name="boCha"/> để chuyển file về đúng thư mục.</summary>
    Task CapNhatFile(string id, string ten, string loaiNoiDung, Stream noiDung, string? themCha, IReadOnlyList<string> boCha, CancellationToken ct = default);

    /// <summary>
    /// Chuyển file vào thùng rác (không xoá vĩnh viễn: trên Shared Drive xoá vĩnh viễn cần vai trò Manager, còn
    /// Content manager — vai trò tài liệu hướng dẫn cấp — chỉ được chuyển vào thùng rác).
    /// </summary>
    Task VaoThungRac(string id, CancellationToken ct = default);
}

/// <summary>Tạo <see cref="IDriveApi"/> từ file khoá JSON của tài khoản dịch vụ.</summary>
public interface IDriveApiFactory
{
    IDriveApi Tao(string khoaJson);
}

/// <summary>Thông tin công khai đọc từ file khoá JSON của tài khoản dịch vụ.</summary>
public static class KhoaDichVu
{
    /// <summary>Kiểm tra file khoá JSON là khoá tài khoản dịch vụ Google; trả về email (client_email). Sai thì 400 tiếng Việt.</summary>
    public static string DocEmail(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            string? Lay(string ten) => r.ValueKind == JsonValueKind.Object && r.TryGetProperty(ten, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            if (Lay("type") != "service_account")
                throw Infrastructure.ApiException.BadRequest("File JSON không phải khoá tài khoản dịch vụ (cần \"type\": \"service_account\"). Hãy tạo khoá ở IAM & Admin → Service Accounts → Keys → Add key → JSON.");
            var email = Lay("client_email");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || string.IsNullOrWhiteSpace(Lay("private_key")))
                throw Infrastructure.ApiException.BadRequest("File khoá thiếu client_email hoặc private_key: hãy tải lại file khoá JSON từ Google Cloud.");
            return email.Trim();
        }
        catch (JsonException)
        {
            throw Infrastructure.ApiException.BadRequest("File khoá không phải JSON hợp lệ.");
        }
    }
}

/// <summary>Tạo client Drive thật; nhớ client theo khoá (băm SHA-256) để dùng lại token đã xin.</summary>
public sealed class DriveApiFactoryGoogle : IDriveApiFactory
{
    private readonly ConcurrentDictionary<string, DriveApiGoogle> _daTao = new();

    public IDriveApi Tao(string khoaJson)
    {
        var bam = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(khoaJson)));
        if (_daTao.TryGetValue(bam, out var c)) return c;
        var moi = new DriveApiGoogle(khoaJson);
        if (_daTao.Count > 8) _daTao.Clear();   // đổi khoá nhiều lần: bỏ client cũ
        return _daTao.GetOrAdd(bam, moi);
    }
}

/// <summary>Google Drive thật (Google.Apis.Drive.v3), xác thực bằng tài khoản dịch vụ, hỗ trợ Shared Drive.</summary>
public sealed class DriveApiGoogle : IDriveApi
{
    public const string LoaiThuMuc = "application/vnd.google-apps.folder";
    private const string TruongMuc = "id,name,mimeType,trashed,parents";

    private readonly DriveService _drive;

    public string Email { get; }

    public DriveApiGoogle(string khoaJson)
    {
        Email = KhoaDichVu.DocEmail(khoaJson);
        GoogleCredential cred;
        try
        {
            cred = CredentialFactory.FromJson<ServiceAccountCredential>(khoaJson).ToGoogleCredential()
                .CreateScoped(DriveService.ScopeConstants.Drive);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            // Thư viện Google ném đủ loại lỗi khi private_key hỏng (FormatException, IndexOutOfRangeException…).
            throw new LoiDrive("Khoá tài khoản dịch vụ không đọc được (private_key hỏng?). Hãy tải lại file khoá JSON.", LoaiLoiDrive.CauHinh, e);
        }
        _drive = new DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = cred,
            ApplicationName = "QLDT",
        });
    }

    public Task<DriveMuc?> Lay(string id, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Get(id);
        r.SupportsAllDrives = true;
        r.Fields = TruongMuc;
        try
        {
            return SangMuc(await r.ExecuteAsync(ct));
        }
        catch (GoogleApiException e) when (e.HttpStatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    });

    public Task<List<DriveMuc>> TimThuMuc(string chaId, string ten, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.List();
        r.Q = $"'{ThoatChuoi(chaId)}' in parents and name = '{ThoatChuoi(ten)}' and mimeType = '{LoaiThuMuc}' and trashed = false";
        r.SupportsAllDrives = true;
        r.IncludeItemsFromAllDrives = true;
        r.Corpora = "allDrives";
        r.OrderBy = "createdTime";
        r.PageSize = 50;
        r.Fields = $"files({TruongMuc})";
        var kq = await r.ExecuteAsync(ct);
        return (kq.Files ?? []).Select(SangMuc).ToList();
    });

    public Task<string> TaoThuMuc(string chaId, string ten, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Create(new DriveFile { Name = ten, MimeType = LoaiThuMuc, Parents = [chaId] });
        r.SupportsAllDrives = true;
        r.Fields = "id";
        return (await r.ExecuteAsync(ct)).Id;
    });

    public Task DoiTen(string id, string ten, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Update(new DriveFile { Name = ten }, id);
        r.SupportsAllDrives = true;
        r.Fields = "id";
        await r.ExecuteAsync(ct);
        return true;
    });

    public Task<string> TaoFile(string chaId, string ten, string loaiNoiDung, Stream noiDung, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Create(new DriveFile { Name = ten, Parents = [chaId] }, noiDung, loaiNoiDung);
        r.SupportsAllDrives = true;
        r.Fields = "id";
        KiemTraTaiLen(await r.UploadAsync(ct));
        return r.ResponseBody?.Id ?? throw new LoiDrive("Google Drive không trả về id file vừa tải lên", LoaiLoiDrive.TamThoi);
    });

    public Task CapNhatFile(string id, string ten, string loaiNoiDung, Stream noiDung, string? themCha, IReadOnlyList<string> boCha, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Update(new DriveFile { Name = ten }, id, noiDung, loaiNoiDung);
        r.SupportsAllDrives = true;
        r.Fields = "id";
        if (themCha is not null) r.AddParents = themCha;
        if (boCha.Count > 0) r.RemoveParents = string.Join(',', boCha);
        KiemTraTaiLen(await r.UploadAsync(ct));
        return true;
    });

    public Task VaoThungRac(string id, CancellationToken ct = default) => Goi(async () =>
    {
        var r = _drive.Files.Update(new DriveFile { Trashed = true }, id);
        r.SupportsAllDrives = true;
        r.Fields = "id";
        await r.ExecuteAsync(ct);
        return true;
    });

    private static DriveMuc SangMuc(DriveFile f) =>
        new(f.Id, f.Name ?? "", f.MimeType == LoaiThuMuc, f.Trashed == true, (IReadOnlyList<string>?)f.Parents?.ToList() ?? []);

    /// <summary>Chuỗi trong câu truy vấn Drive: thoát \ và '.</summary>
    public static string ThoatChuoi(string s) => s.Replace("\\", "\\\\").Replace("'", "\\'");

    private static void KiemTraTaiLen(IUploadProgress p)
    {
        if (p.Status == UploadStatus.Completed) return;
        throw p.Exception ?? new LoiDrive("Tải file lên Google Drive không xong", LoaiLoiDrive.TamThoi);
    }

    /// <summary>Gọi Drive, đổi mọi lỗi về <see cref="LoiDrive"/> với thông báo tiếng Việt.</summary>
    private static async Task<T> Goi<T>(Func<Task<T>> f)
    {
        try
        {
            return await f();
        }
        catch (Exception e) when (e is not LoiDrive && DoiLoi(e) is { } loi)
        {
            throw loi;
        }
    }

    /// <summary>Phân loại lỗi Google / mạng. Null = không phải lỗi gọi Drive (vd huỷ vì máy chủ tắt): để nguyên.</summary>
    public static LoiDrive? DoiLoi(Exception e)
    {
        switch (e)
        {
            case LoiDrive l:
                return l;
            case TokenResponseException t:
                return t.Error?.Error is "invalid_grant" or "invalid_client" or "unauthorized_client"
                    ? new LoiDrive("Google từ chối khoá tài khoản dịch vụ (khoá đã bị xoá / vô hiệu, hoặc đồng hồ máy chủ lệch). Hãy tạo khoá mới và tải lên lại.", LoaiLoiDrive.CauHinh, e)
                    : new LoiDrive("Không xin được quyền truy cập Google (lỗi tạm thời), sẽ thử lại.", LoaiLoiDrive.TamThoi, e);
            case GoogleApiException g:
                var lyDo = g.Error?.Errors?.FirstOrDefault()?.Reason ?? "";
                var ma = (int)g.HttpStatusCode;
                if (ma == 429 || ma >= 500 || lyDo is "rateLimitExceeded" or "userRateLimitExceeded" or "backendError" or "internalError")
                    return new LoiDrive($"Google Drive đang quá tải hoặc giới hạn tốc độ ({ma}), sẽ thử lại.", LoaiLoiDrive.TamThoi, e);
                if (ma == 401)
                    return new LoiDrive("Khoá tài khoản dịch vụ không hợp lệ hoặc đã bị thu hồi.", LoaiLoiDrive.CauHinh, e);
                if (lyDo is "storageQuotaExceeded" or "quotaExceeded" || g.Message.Contains("storage quota", StringComparison.OrdinalIgnoreCase))
                    return new LoiDrive("Hết dung lượng Google Drive. Tài khoản dịch vụ không có dung lượng riêng: hãy dùng Shared Drive (Drive dùng chung) hoặc giải phóng dung lượng của chủ thư mục.", LoaiLoiDrive.CauHinh, e);
                if (lyDo is "accessNotConfigured" || g.Message.Contains("has not been used in project", StringComparison.OrdinalIgnoreCase) || g.Message.Contains("is disabled", StringComparison.OrdinalIgnoreCase))
                    return new LoiDrive("Dự án Google Cloud chưa bật Google Drive API: vào APIs & Services → Library → Google Drive API → Enable.", LoaiLoiDrive.CauHinh, e);
                if (lyDo is "insufficientFilePermissions" or "insufficientPermissions" or "forbidden" || ma == 403)
                    return new LoiDrive("Tài khoản dịch vụ không có quyền ghi vào thư mục: hãy chia sẻ thư mục cho email tài khoản dịch vụ với quyền Người chỉnh sửa (Shared Drive: Content manager).", LoaiLoiDrive.CauHinh, e);
                if (ma == 404)
                    return new LoiDrive("Không thấy thư mục / file trên Google Drive: folder id sai, thư mục đã bị xoá, hoặc chưa chia sẻ cho email tài khoản dịch vụ.", LoaiLoiDrive.CauHinh, e);
                return new LoiDrive($"Google Drive từ chối yêu cầu ({ma}).", LoaiLoiDrive.VinhVien, e);
            case HttpRequestException or IOException or TimeoutException:
                return new LoiDrive("Lỗi mạng khi gọi Google Drive, sẽ thử lại.", LoaiLoiDrive.TamThoi, e);
            case TaskCanceledException tc when tc.InnerException is TimeoutException:
                return new LoiDrive("Google Drive trả lời quá lâu, sẽ thử lại.", LoaiLoiDrive.TamThoi, e);
            default:
                return null;
        }
    }
}
