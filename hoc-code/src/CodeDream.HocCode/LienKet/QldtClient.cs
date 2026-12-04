using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CodeDream.HocCode.AI;

namespace CodeDream.HocCode.LienKet;

public sealed class LienKetQldtOptions
{
    /// <summary>API của QLĐT, ví dụ http://localhost:8080/api/v1</summary>
    public string DiaChiApi { get; set; } = "http://localhost:8080/api/v1";
    /// <summary>Giao diện web QLĐT (link "Về QLĐT").</summary>
    public string DiaChiWeb { get; set; } = "http://localhost:3000";
    /// <summary>Địa chỉ web học code này (link trong thông báo gửi sang QLĐT).</summary>
    public string DiaChiWebHocCode { get; set; } = "http://localhost:3100";
}

public sealed class QldtException(string message, int status = 502) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed record NguoiQldt(Guid Id, string HoTen);
/// <summary>Học viên trong lớp; tài khoản web học code do QLĐT tự cấp khi học viên vào trung tâm.</summary>
public sealed record HocVienTrongLop(Guid Id, string HoTen, Guid? UserId, string? Truong, string? TaiKhoanHocCode = null, string? MatKhauHocCode = null);
public sealed record LopQldt(Guid Id, string Ten, string? MaLop, string TrangThai, string? KhoaHoc,
    NguoiQldt? GiaoVien, NguoiQldt? TroGiang, NguoiQldt? QuanLy, List<HocVienTrongLop>? HocVien = null,
    List<string>? MucHocCode = null)
{
    // MucHocCode: chương (id hoặc tên nhóm) khoá học của lớp mở cho, chỉ có ở danh sách lớp của người dạy. null = mọi chương.
    /// <summary>Những người được xem và trả lời câu hỏi của lớp này.</summary>
    public IEnumerable<Guid> NguoiDay => new[] { GiaoVien, TroGiang, QuanLy }.OfType<NguoiQldt>().Select(n => n.Id);
}
/// <summary>
/// <paramref name="MucHocCode"/>: id các chương học sinh được học (QLĐT tổng hợp theo khoá học của các lớp đang học).
/// null = không giới hạn (mọi chương); danh sách rỗng = chưa mở chương nào.
/// </summary>
public sealed record HocSinhQldt(Guid HocVienId, string HoTen, List<LopQldt> Lop, List<string>? MucHocCode = null);
public sealed record DangNhapQldt(Guid UserId, string HoTen, IReadOnlyList<string> VaiTro);

public interface IQldtClient
{
    /// <summary>Kiểm tra tài khoản/mật khẩu bằng QLĐT. Sai thì ném QldtException(401).</summary>
    Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default);
    Task<HocSinhQldt> HocSinhAsync(Guid userId, CancellationToken ct = default);
    /// <summary>
    /// Lớp người dạy phụ trách (QLĐT trả mọi lớp chưa kết thúc cho admin). <paramref name="caKetThuc"/> = true: gửi ?ca_ket_thuc=1
    /// để admin thấy thêm lớp đã hoàn thành (QLĐT bỏ qua cờ với người không phải admin). Chỉ bật cờ khi người gọi là quản trị:
    /// dùng <see cref="LopNguoiDay.LopXemDuocAsync"/>.
    /// </summary>
    Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, bool caKetThuc = false, CancellationToken ct = default);
    Task GuiThongBaoAsync(Guid nguoiNhanId, string tieuDe, string noiDung, string? link, CancellationToken ct = default);
    /// <summary>Học sinh quên mật khẩu: QLĐT kiểm tên đăng nhập + SĐT bố/mẹ rồi đặt mật khẩu mới. Sai thì ném QldtException(400/429).</summary>
    Task DatLaiMatKhauHocSinhAsync(string taiKhoan, string sdtPhuHuynh, string matKhauMoi, CancellationToken ct = default);
    /// <summary>Học sinh đang đăng nhập tự đổi mật khẩu. Sai mật khẩu hiện tại thì ném QldtException(400).</summary>
    Task DoiMatKhauHocSinhAsync(Guid userId, string matKhauCu, string matKhauMoi, CancellationToken ct = default);
    /// <summary>Học sinh quên tên đăng nhập: QLĐT kiểm họ tên + SĐT bố/mẹ, trả về tên đăng nhập. Sai thì ném QldtException(400/429).</summary>
    Task<string> TimTaiKhoanHocSinhAsync(string hoTen, string sdtPhuHuynh, CancellationToken ct = default);
}

/// <summary>Lớp người dạy được xem theo vai trò trên web học code.</summary>
public static class LopNguoiDay
{
    /// <summary>Trạng thái lớp đã kết thúc bên QLĐT (LopStatus.HoanThanh).</summary>
    public const string HoanThanh = "hoan_thanh";

    /// <summary>
    /// Lớp <paramref name="nd"/> được xem. Quản trị: mọi lớp đang mở, thêm lớp đã kết thúc khi <paramref name="caKetThuc"/>.
    /// Thầy cô: chỉ lớp mình phụ trách còn mở (cờ bị bỏ qua, không gửi sang QLĐT).
    /// </summary>
    public static Task<List<LopQldt>> LopXemDuocAsync(this IQldtClient qldt, CodeDream.HocCode.HoiDap.NguoiDungHienTai nd,
        bool caKetThuc = false, bool boQuaBoNho = false, CancellationToken ct = default) =>
        qldt.LopCuaNguoiDayAsync(nd.UserId, boQuaBoNho, caKetThuc && nd.VaiTro == CodeDream.HocCode.HoiDap.VaiTroHocCode.QuanTri, ct);
}

/// <summary>
/// Gọi API QLĐT. Đăng nhập dùng API công khai /auth/login; các việc còn lại dùng nhóm /tich-hop/hoc-code,
/// khoá bằng header X-Tich-Hop-Key (ô Qldt.KhoaTichHop trong api-keys.json).
/// </summary>
public sealed class QldtClient(HttpClient http, LienKetQldtOptions opt, ApiKeyFile keys, TimeProvider clock) : IQldtClient
{
    // QLĐT trả JSON snake_case.
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    // Khoá bộ nhớ đệm gồm cả cờ ca_ket_thuc: danh sách có lớp đã kết thúc không lẫn vào danh sách lớp đang mở.
    readonly ConcurrentDictionary<(Guid UserId, bool CaKetThuc), (DateTimeOffset Luc, List<LopQldt> Lop)> _lopNguoiDay = new();

    string Url(string duong) => opt.DiaChiApi.TrimEnd('/') + duong;

    public async Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default)
    {
        var res = await Gui(HttpMethod.Post, "/auth/login", new { tai_khoan = taiKhoan, mat_khau = matKhau }, tichHop: false, ct);
        var u = res.GetProperty("user");
        var vaiTro = u.TryGetProperty("vai_tros", out var vt) && vt.ValueKind == JsonValueKind.Array
            ? vt.EnumerateArray().Select(v => v.GetProperty("ma").GetString() ?? "").ToList() : [];
        return new DangNhapQldt(u.GetProperty("id").GetGuid(), u.GetProperty("ho_ten").GetString() ?? "", vaiTro);
    }

    public async Task<HocSinhQldt> HocSinhAsync(Guid userId, CancellationToken ct = default)
    {
        var d = await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/hoc-sinh/{userId}", null, tichHop: true, ct);
        var hv = d.GetProperty("hoc_vien");
        return new HocSinhQldt(hv.GetProperty("id").GetGuid(), hv.GetProperty("ho_ten").GetString() ?? "",
            d.GetProperty("lop").Deserialize<List<LopQldt>>(Json) ?? [], DocMucHocCode(d));
    }

    /// <summary>"muc_hoc_code": thiếu hoặc null → null (không giới hạn); mảng → các id chương (bỏ ô trống, trùng).</summary>
    static List<string>? DocMucHocCode(JsonElement d) =>
        d.TryGetProperty("muc_hoc_code", out var m) && m.ValueKind == JsonValueKind.Array
            ? m.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!.Trim())
                .Where(x => x.Length > 0).Distinct().ToList()
            : null;

    public async Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, bool caKetThuc = false, CancellationToken ct = default)
    {
        // Danh sách lớp ít đổi: giữ 2 phút để mỗi lần mở câu hỏi không phải gọi lại QLĐT.
        var khoa = (userId, caKetThuc);
        if (!boQuaBoNho && _lopNguoiDay.TryGetValue(khoa, out var c) && clock.GetUtcNow() - c.Luc < TimeSpan.FromMinutes(2)) return c.Lop;
        var d = await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/nguoi-day/{userId}/lop" + (caKetThuc ? "?ca_ket_thuc=1" : ""), null, tichHop: true, ct);
        var lop = d.Deserialize<List<LopQldt>>(Json) ?? [];
        _lopNguoiDay[khoa] = (clock.GetUtcNow(), lop);
        return lop;
    }

    public Task GuiThongBaoAsync(Guid nguoiNhanId, string tieuDe, string noiDung, string? link, CancellationToken ct = default) =>
        Gui(HttpMethod.Post, "/tich-hop/hoc-code/thong-bao", new { nguoi_nhan_id = nguoiNhanId, tieu_de = tieuDe, noi_dung = noiDung, link }, tichHop: true, ct);

    public Task DatLaiMatKhauHocSinhAsync(string taiKhoan, string sdtPhuHuynh, string matKhauMoi, CancellationToken ct = default) =>
        Gui(HttpMethod.Post, "/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau",
            new { tai_khoan = taiKhoan, sdt_phu_huynh = sdtPhuHuynh, mat_khau_moi = matKhauMoi }, tichHop: true, ct);

    public Task DoiMatKhauHocSinhAsync(Guid userId, string matKhauCu, string matKhauMoi, CancellationToken ct = default) =>
        Gui(HttpMethod.Post, "/tich-hop/hoc-code/hoc-sinh/doi-mat-khau",
            new { user_id = userId, mat_khau_cu = matKhauCu, mat_khau_moi = matKhauMoi }, tichHop: true, ct);

    public async Task<string> TimTaiKhoanHocSinhAsync(string hoTen, string sdtPhuHuynh, CancellationToken ct = default)
    {
        var d = await Gui(HttpMethod.Post, "/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan", new { ho_ten = hoTen, sdt_phu_huynh = sdtPhuHuynh }, tichHop: true, ct);
        return d.ValueKind == JsonValueKind.Object && d.TryGetProperty("tai_khoan", out var tk) && tk.GetString() is { Length: > 0 } s
            ? s : throw new QldtException("QLĐT trả dữ liệu lạ.", 502);
    }

    async Task<JsonElement> Gui(HttpMethod method, string duong, object? body, bool tichHop, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(method, Url(duong));
        if (body is not null) req.Content = JsonContent.Create(body);
        if (tichHop)
        {
            if (string.IsNullOrWhiteSpace(keys.Qldt.KhoaTichHop))
                throw new QldtException("Chưa điền khoá tích hợp QLĐT (ô Qldt.KhoaTichHop trong api-keys.json).", 503);
            req.Headers.Add("X-Tich-Hop-Key", keys.Qldt.KhoaTichHop);
        }

        HttpResponseMessage res;
        try { res = await http.SendAsync(req, ct); }
        catch (HttpRequestException) { throw new QldtException($"Không kết nối được QLĐT ({opt.DiaChiApi}). Kiểm tra QLĐT đã chạy chưa.", 503); }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new QldtException("QLĐT phản hồi quá lâu.", 504); }

        using (res)
        {
            var text = await res.Content.ReadAsStringAsync(ct);
            JsonElement root;
            try { root = JsonDocument.Parse(text).RootElement.Clone(); }
            catch (JsonException) { throw new QldtException($"QLĐT trả dữ liệu lạ ({(int)res.StatusCode}).", 502); }

            if (!res.IsSuccessStatusCode)
            {
                var msg = root.TryGetProperty("message", out var m) ? m.GetString() : null;
                var status = res.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NotFound or HttpStatusCode.Conflict or HttpStatusCode.BadRequest or HttpStatusCode.TooManyRequests
                    ? (int)res.StatusCode : 502;
                throw new QldtException(msg ?? $"QLĐT báo lỗi {(int)res.StatusCode}.", status);
            }
            return root.TryGetProperty("data", out var data) ? data : root;
        }
    }
}
