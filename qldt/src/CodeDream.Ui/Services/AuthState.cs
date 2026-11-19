using CodeDream.Shared;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CodeDream.Ui.Services;

/// <summary>Trạng thái đăng nhập dùng chung toàn ứng dụng.</summary>
public class AuthState(ApiClient api, ITokenStore tokens)
{
    private Task? _khoiTao;

    public NguoiDung? User { get; private set; }
    public event Action? Changed;

    /// <summary>Nạp người dùng từ token đã lưu (chỉ chạy một lần).</summary>
    public Task EnsureLoaded() => _khoiTao ??= Load();

    private async Task Load()
    {
        api.Unauthorized += () =>
        {
            User = null;
            Changed?.Invoke();
        };
        if (string.IsNullOrEmpty(await tokens.Get())) return;
        try
        {
            User = (await api.Get<NguoiDung>("/auth/me")).Data;
        }
        catch (ApiError)
        {
            await tokens.Clear();
        }
        catch (HttpRequestException)
        {
            // API không kết nối được: coi như chưa đăng nhập, giữ token cho lần sau.
        }
    }

    public async Task Login(string taiKhoan, string matKhau)
    {
        var r = await api.Post<TokenOutput>("/auth/login", new DangNhapInput { TaiKhoan = taiKhoan, MatKhau = matKhau });
        if (!string.IsNullOrEmpty(r.Data?.AccessToken))
        {
            await tokens.Set(r.Data.AccessToken);
            User = r.Data.User;
            Changed?.Invoke();
        }
    }

    public async Task Logout()
    {
        await tokens.Clear();
        User = null;
        Changed?.Invoke();
    }

    /// <summary>Sau khi tự sửa hồ sơ: cập nhật tên hiện ở menu mà không phải tải lại.</summary>
    public void CapNhatTen(string hoTen)
    {
        if (User is null) return;
        User.HoTen = hoTen;
        Changed?.Invoke();
    }

    public bool CoQuyen(string module, string action) => User.CoQuyen(module, action);

    public bool CoVaiTro(params string[] roles) => User is not null && roles.Any(User.CoVaiTro);

    /// <summary>Chỉ là phụ huynh/học sinh, không giữ vai trò nhân viên nào (như RequireNhanVien bên API).</summary>
    public bool LaChiCongPh =>
        User?.VaiTros is { Count: > 0 } vts && vts.All(v => v.Ma is Roles.PhuHuynh or Roles.HocSinh);

    /// <summary>Chỉ là giáo viên/trợ giảng, không giữ vai trò quản lý/văn phòng nào.</summary>
    public bool LaChiNguoiDay =>
        User?.VaiTros is { Count: > 0 } vts && vts.All(v => v.Ma is Roles.GiaoVien or Roles.TroGiang);

    /// <summary>Trang chủ phù hợp theo quyền.</summary>
    public string TrangChinh()
    {
        if (LaChiCongPh) return "/cong-ph";
        if (CoQuyen(Modules.BaoCao, Actions.View)) return "/dashboard";
        if (CoQuyen(Modules.LopLich, Actions.View)) return "/lich";
        if (CoQuyen(Modules.HocVien, Actions.View)) return "/hoc-vien";
        if (CoQuyen(Modules.HocPhi, Actions.View)) return "/hoc-phi";
        if (TinhNang.Sale && CoQuyen(Modules.Crm, Actions.View)) return "/crm";
        // Vai trò chưa có quyền dữ liệu nào (vd trợ giảng) vẫn có một trang mở được.
        return "/noi-quy";
    }
}

public static class UiServices
{
    /// <summary>
    /// Đăng ký các dịch vụ giao diện; apiUrl dạng http://host:port/api/v1/,
    /// hocCodeUrl là gốc web học code (vd http://localhost:3100) cho các liên kết sang đó;
    /// tenThuongHieu / tenNgan là tên hiện trên giao diện (vd "DeepCode" / "DC").
    /// </summary>
    public static IServiceCollection AddCodeDreamUi(this IServiceCollection s, string apiUrl, string hocCodeUrl = CauHinhUi.HocCodeUrlMacDinh,
        string tenThuongHieu = CauHinhUi.TenMacDinh, string tenNgan = CauHinhUi.TenNganMacDinh)
    {
        s.AddSingleton(new CauHinhUi(hocCodeUrl, tenThuongHieu, tenNgan));
        s.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiUrl.TrimEnd('/') + "/") });
        s.AddScoped<ApiClient>();
        s.AddScoped<AuthState>();
        s.AddScoped<LichSuApp>();
        return s;
    }
}
