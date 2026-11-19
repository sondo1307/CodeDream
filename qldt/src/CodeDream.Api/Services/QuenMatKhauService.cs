using System.Collections.Concurrent;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Quên mật khẩu.
/// - Nhân sự (web QLĐT): chưa có kênh gửi mã xác minh, nên chỉ gửi yêu cầu cho admin; admin bấm "Cấp lại" ở trang Nhân sự.
///   Luôn trả cùng một câu trả lời để không dò được số điện thoại/email nào có tài khoản.
/// - Học sinh (web học code, gọi qua tích hợp): đúng tên đăng nhập + SĐT bố hoặc mẹ trong hồ sơ thì tự đặt mật khẩu mới.
/// </summary>
public class QuenMatKhauService(AppDb db, IServiceScopeFactory scopes, ILogger<QuenMatKhauService> log)
{
    public const string TraLoiNhanSu =
        "Đã gửi yêu cầu. Nếu số điện thoại/email có tài khoản trong hệ thống, quản trị viên sẽ cấp mật khẩu mới và báo lại cho bạn. " +
        "Học sinh thì đặt lại mật khẩu ở web học code (nút \"Quên mật khẩu\", dùng SĐT bố hoặc mẹ).";

    private const string SaiHocSinh = "Tên đăng nhập hoặc số điện thoại bố/mẹ không đúng.";

    // Bộ đếm trong bộ nhớ (một máy chủ). Khởi động lại thì đếm lại từ đầu — chấp nhận được.
    private static readonly GioiHanLan YeuCauTheoIp = new(5, TimeSpan.FromMinutes(15));
    private static readonly ConcurrentDictionary<Guid, DateTimeOffset> DaBaoAdmin = new();
    private static readonly GioiHanLan SaiTheoTaiKhoan = new(5, TimeSpan.FromMinutes(30));
    // Quên tài khoản: chặn cả dò theo một SĐT (thử nhiều tên) lẫn theo một tên (thử nhiều SĐT).
    private static readonly GioiHanLan TimTheoSdt = new(5, TimeSpan.FromMinutes(30));
    private static readonly GioiHanLan TimTheoTen = new(5, TimeSpan.FromMinutes(30));
    // Đổi mật khẩu khi đã đăng nhập: chặn dò mật khẩu cũ bằng phiên đăng nhập bị bỏ quên.
    private static readonly GioiHanLan DoiSaiTheoUser = new(5, TimeSpan.FromMinutes(30));
    private const string KhongThayTaiKhoan = "Không tìm thấy tài khoản khớp họ tên và số điện thoại bố/mẹ này.";

    /// <summary>Nhân sự quên mật khẩu: báo cho mọi admin (mỗi tài khoản tối đa 1 lần / 30 phút).</summary>
    public async Task YeuCauNhanSu(string? taiKhoan, string ip)
    {
        var tk = (taiKhoan ?? "").Trim();
        if (tk == "") throw ApiException.BadRequest("Nhập số điện thoại hoặc email của bạn");
        if (tk.Length > 100) throw ApiException.BadRequest("Số điện thoại / email không hợp lệ");
        if (!YeuCauTheoIp.ThuTang(ip)) throw new ApiException(StatusCodes.Status429TooManyRequests, "Bạn gửi nhiều yêu cầu quá, đợi 15 phút rồi thử lại.");

        var sdt = DocBang.Sdt(tk);
        var email = tk.Contains('@') ? tk.ToLowerInvariant() : null;
        var user = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros)
            .Where(u => u.SoDienThoai == tk || (sdt.Length >= 9 && u.SoDienThoai == sdt) || (email != null && u.Email!.ToLower() == email))
            .OrderBy(u => u.Id).FirstOrDefaultAsync();
        // Học sinh / phụ huynh / tài khoản bị khoá: không báo admin (câu trả lời vẫn như nhau).
        if (user is null || user.TrangThai != UserStatus.Active
            || !(user.VaiTros ?? []).Any(v => v.Ma is not (Roles.HocSinh or Roles.PhuHuynh))) return;

        var now = DateTimeOffset.UtcNow;
        var lan = DaBaoAdmin.AddOrUpdate(user.Id, now, (_, cu) => now - cu < TimeSpan.FromMinutes(30) ? cu : now);
        if (lan != now) return; // đã báo trong 30 phút qua

        // Báo admin chạy nền sau khi đã trả lời: thời gian phản hồi như nhau dù có tài khoản hay không (không dò được).
        var (id, hoTen) = (user.Id, user.HoTen);
        var tkHien = !string.IsNullOrEmpty(user.SoDienThoai) ? user.SoDienThoai : user.Email;
        _ = Task.Run(() => BaoAdmin(id, hoTen, tkHien ?? ""));
    }

    private async Task BaoAdmin(Guid userId, string hoTen, string tkHien)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db2 = scope.ServiceProvider.GetRequiredService<AppDb>();
            var thongBao = scope.ServiceProvider.GetRequiredService<ThongBaoService>();
            var adminIds = await db2.NguoiDungs.AsNoTracking()
                .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.Admin))
                .Select(u => u.Id).ToListAsync();
            foreach (var id in adminIds)
            {
                try
                {
                    await thongBao.Gui(id, LoaiThongBao.Chung, $"Quên mật khẩu: {hoTen}",
                        $"{hoTen} ({tkHien}) báo quên mật khẩu. Vào Nhân sự, tìm {hoTen}, bấm \"Cấp lại\" ở cột Tài khoản rồi báo mật khẩu mới cho họ.",
                        new { man_hinh = "nhan_su", id = userId });
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    db2.ChangeTracker.Clear();
                    log.LogWarning(e, "Không gửi được thông báo quên mật khẩu");
                }
            }
        }
        catch (Exception e) { log.LogWarning(e, "Không gửi được thông báo quên mật khẩu"); }
    }

    /// <summary>Học sinh tự đặt mật khẩu mới: đúng tên đăng nhập và SĐT bố hoặc mẹ trong hồ sơ.</summary>
    public async Task DatLaiHocSinh(string? taiKhoan, string? sdtPhuHuynh, string? matKhauMoi)
    {
        var tk = (taiKhoan ?? "").Trim();
        var mk = matKhauMoi ?? "";
        if (tk == "" || string.IsNullOrWhiteSpace(sdtPhuHuynh)) throw ApiException.BadRequest("Nhập tên đăng nhập và số điện thoại của bố hoặc mẹ");
        if (mk.Length < 6) throw ApiException.BadRequest("Mật khẩu mới phải có ít nhất 6 ký tự");
        if (mk.Length > 100) throw ApiException.BadRequest("Mật khẩu mới dài quá 100 ký tự");

        if (tk.Length > 50) throw ApiException.BadRequest(SaiHocSinh);
        var khoa = tk.ToLowerInvariant();
        // Giữ chỗ một lần thử TRƯỚC khi kiểm (nguyên tử): gửi song song cũng không vượt quá 5 lần / 30 phút.
        if (!SaiTheoTaiKhoan.ThuTang(khoa))
            throw new ApiException(StatusCodes.Status429TooManyRequests, "Nhập sai nhiều lần quá, đợi 30 phút rồi thử lại hoặc nhờ thầy cô cấp lại mật khẩu.");

        var user = await db.NguoiDungs.Include(u => u.VaiTros)
            .Where(u => u.SoDienThoai == tk && u.VaiTros!.Any(v => v.Ma == Roles.HocSinh))
            .OrderBy(u => u.Id).FirstOrDefaultAsync();
        var hv = user is null ? null : await db.HocViens.Include(h => h.PhuHuynhs).FirstOrDefaultAsync(h => h.UserId == user.Id);
        var sdt = DocBang.Sdt(sdtPhuHuynh);
        var khop = user is { TrangThai: UserStatus.Active } && hv is not null && sdt.Length >= 9
            && (hv.PhuHuynhs ?? []).Any(p => p.QuanHe is "bo" or "me" && !string.IsNullOrEmpty(p.SoDienThoai) && DocBang.Sdt(p.SoDienThoai) == sdt);
        if (!khop) throw ApiException.BadRequest(SaiHocSinh);

        user!.MatKhau = DbLoi.BamMatKhau(mk, _ => ApiException.ServerError("Không đặt được mật khẩu mới"));
        user.UpdatedAt = Vn.Now;
        // Học sinh tự đặt: thầy cô không còn biết mật khẩu (như nhân sự tự đổi). Quên nữa thì bấm "Cấp lại" → 123456.
        hv!.MatKhauHocCode = null;
        hv.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError("Không đặt được mật khẩu mới"));
        SaiTheoTaiKhoan.Xoa(khoa);
    }

    /// <summary>
    /// Học sinh đang đăng nhập web học code tự đổi mật khẩu: phải nhập đúng mật khẩu hiện tại.
    /// Đổi xong thầy cô không còn thấy mật khẩu (như nhân sự tự đổi).
    /// </summary>
    public async Task DoiMatKhauHocSinh(Guid userId, string? matKhauCu, string? matKhauMoi)
    {
        var cu = matKhauCu ?? "";
        var mk = matKhauMoi ?? "";
        if (cu == "") throw ApiException.BadRequest("Nhập mật khẩu hiện tại");
        if (mk.Length < 6) throw ApiException.BadRequest("Mật khẩu mới phải có ít nhất 6 ký tự");
        if (mk.Length > 100 || cu.Length > 100) throw ApiException.BadRequest("Mật khẩu dài quá 100 ký tự");
        if (mk == cu) throw ApiException.BadRequest("Mật khẩu mới phải khác mật khẩu hiện tại");
        // bcrypt chỉ nhận tối đa 72 byte (chữ có dấu tốn 2-3 byte): báo rõ, không tính là một lần thử sai.
        if (System.Text.Encoding.UTF8.GetByteCount(mk) > 72) throw ApiException.BadRequest("Mật khẩu mới dài quá, em đặt ngắn hơn (khoảng 30 ký tự) nhé");

        var khoa = userId.ToString();
        if (!DoiSaiTheoUser.ThuTang(khoa))
            throw new ApiException(StatusCodes.Status429TooManyRequests, "Nhập sai nhiều lần quá, đợi 30 phút rồi thử lại hoặc nhờ thầy cô cấp lại mật khẩu.");

        var user = await db.NguoiDungs.Include(u => u.VaiTros).FirstOrDefaultAsync(u => u.Id == userId);
        if (user is not { TrangThai: UserStatus.Active } || user.VaiTros?.Any(v => v.Ma == Roles.HocSinh) != true)
            throw ApiException.NotFound("Không tìm thấy tài khoản học sinh");
        if (!DbLoi.KiemTraMatKhau(user.MatKhau, cu)) throw ApiException.BadRequest("Mật khẩu hiện tại không đúng");

        user.MatKhau = DbLoi.BamMatKhau(mk, _ => ApiException.ServerError("Không đổi được mật khẩu"));
        user.MatKhauBanDau = null;
        user.UpdatedAt = Vn.Now;
        if (await db.HocViens.FirstOrDefaultAsync(h => h.UserId == userId) is { } hv)
        {
            hv.MatKhauHocCode = null;
            hv.UpdatedAt = Vn.Now;
        }
        await db.Luu(_ => ApiException.ServerError("Không đổi được mật khẩu"));
        DoiSaiTheoUser.Xoa(khoa);
    }

    /// <summary>
    /// Học sinh quên tên đăng nhập: đúng họ tên (không phân biệt dấu/hoa thường/khoảng trắng) và SĐT bố hoặc mẹ
    /// trong hồ sơ thì trả về tên đăng nhập. Chỉ trả tên đăng nhập, không lộ gì khác.
    /// </summary>
    public async Task<string> TimTaiKhoanHocSinh(string? hoTen, string? sdtPhuHuynh)
    {
        var ten = TaiKhoanHocSinh.KhongDau(hoTen ?? "");
        var sdt = DocBang.Sdt(sdtPhuHuynh ?? "");
        if (ten == "" || string.IsNullOrWhiteSpace(sdtPhuHuynh)) throw ApiException.BadRequest("Nhập họ tên và số điện thoại của bố hoặc mẹ");
        if (ten.Length > 60 || sdt.Length is < 9 or > 15) throw ApiException.BadRequest(KhongThayTaiKhoan);
        if (!TimTheoSdt.ThuTang(sdt) | !TimTheoTen.ThuTang(ten))
            throw new ApiException(StatusCodes.Status429TooManyRequests, "Thử nhiều lần quá, đợi 30 phút rồi thử lại hoặc hỏi thầy cô tên đăng nhập.");

        // Lọc thô trong SQL theo 9 số cuối (SĐT lưu có thể có dấu cách, +84...), rồi so chính xác sau khi chuẩn hoá.
        var duoi = sdt[^9..];
        var ph = await db.PhuHuynhs.AsNoTracking().Include(p => p.HocViens)
            .Where(p => (p.QuanHe == "bo" || p.QuanHe == "me") && p.SoDienThoai != null && p.SoDienThoai.Replace(" ", "").Replace(".", "").Replace("-", "").Replace("(", "").Replace(")", "").Contains(duoi))
            .ToListAsync();
        var userIds = ph.Where(p => DocBang.Sdt(p.SoDienThoai!) == sdt)
            .SelectMany(p => p.HocViens ?? [])
            .Where(h => h.UserId is not null && TaiKhoanHocSinh.KhongDau(h.HoTen) == ten)
            .Select(h => h.UserId!.Value).Distinct().ToList();
        var taiKhoan = userIds.Count == 0 ? null : await db.NguoiDungs.AsNoTracking()
            .Where(u => userIds.Contains(u.Id) && u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.HocSinh))
            .OrderBy(u => u.SoDienThoai).Select(u => u.SoDienThoai).FirstOrDefaultAsync();
        if (string.IsNullOrEmpty(taiKhoan)) throw ApiException.BadRequest(KhongThayTaiKhoan);
        // Không xoá bộ đếm khi tìm đúng: nếu xoá, ai biết một cặp (tên, SĐT) đúng có thể "nạp lại" lượt để dò tiếp.
        return taiKhoan;
    }
}

/// <summary>Đếm số lần trong một cửa sổ thời gian theo khoá (IP, tài khoản...).</summary>
public sealed class GioiHanLan(int toiDa, TimeSpan cuaSo)
{
    private readonly ConcurrentDictionary<string, (DateTimeOffset Tu, int Lan)> _dem = new();

    public bool DaDu(string khoa) =>
        _dem.TryGetValue(khoa, out var d) && DateTimeOffset.UtcNow - d.Tu < cuaSo && d.Lan >= toiDa;

    /// <summary>Tăng đếm; false nếu đã đủ số lần trong cửa sổ (không tăng nữa).</summary>
    public bool ThuTang(string khoa)
    {
        var now = DateTimeOffset.UtcNow;
        // Dọn khoá đã hết hạn để bộ đếm không phình mãi.
        if (_dem.Count > 5000)
            foreach (var (k, d) in _dem)
                if (now - d.Tu >= cuaSo) _dem.TryRemove(k, out _);
        var ok = true;
        _dem.AddOrUpdate(khoa, _ => (now, 1), (_, d) =>
        {
            if (now - d.Tu >= cuaSo) return (now, 1);
            if (d.Lan >= toiDa) { ok = false; return d; }
            return (d.Tu, d.Lan + 1);
        });
        return ok;
    }

    public void Xoa(string khoa) => _dem.TryRemove(khoa, out _);
}
