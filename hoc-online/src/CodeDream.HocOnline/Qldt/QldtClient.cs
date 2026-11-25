using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace CodeDream.HocOnline.Qldt;

public sealed class QldtOptions
{
    /// <summary>API của QLĐT, ví dụ http://localhost:8080/api/v1</summary>
    public string DiaChiApi { get; set; } = "http://localhost:8080/api/v1";
    /// <summary>Khoá tích hợp (header X-Tich-Hop-Key). Thường để trong bi-mat.json.</summary>
    public string KhoaTichHop { get; set; } = "";
    /// <summary>Giữ hồ sơ học sinh / danh sách lớp của người dạy bao nhiêu giây (bộ thử đặt nhỏ để thấy dạy thay đổi ngay).</summary>
    public double GiuBoNhoGiay { get; set; } = 120;
}

/// <summary>Lỗi khi gọi QLĐT. Status: 401/404/400/409/429 giữ nguyên lời QLĐT; còn lại coi như QLĐT không dùng được (503).</summary>
public sealed class QldtException(string message, int status = 503) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed record NguoiQldt(Guid Id, string HoTen);
public sealed record HocVienQldt(Guid Id, string HoTen, Guid? UserId, string? Truong);

public sealed record LopQldt(Guid Id, string Ten, string? MaLop, string? TrangThai, string? KhoaHoc,
    NguoiQldt? GiaoVien, NguoiQldt? TroGiang, NguoiQldt? QuanLy, string? HinhThuc = null, List<HocVienQldt>? HocVien = null,
    bool DayThay = false, List<Guid>? DayThayBuoi = null)
{
    /// <summary>QLĐT cũ chưa có trường hinh_thuc: coi như online.</summary>
    public bool LaOnline => string.IsNullOrWhiteSpace(HinhThuc) || HinhThuc.Equals("online", StringComparison.OrdinalIgnoreCase);

    /// <summary>Giáo viên, trợ giảng, quản lý của lớp.</summary>
    public IEnumerable<NguoiQldt> NguoiDay => new[] { GiaoVien, TroGiang, QuanLy }.OfType<NguoiQldt>();
}

/// <summary>(v3) Một buổi học của lớp (A1, mục 13). Mốc giờ có độ lệch +07:00.</summary>
public sealed record BuoiQldt(Guid Id, DateTimeOffset NgayGio, int ThoiLuong, DateTimeOffset? KetThuc, string? TrangThai,
    string? TinhTrang, bool? DienRa, string? LinkHoc = null, NguoiQldt? GiaoVienThay = null, List<NguoiQldt>? NguoiDay = null,
    Guid? LopId = null)
{
    /// <summary>E = ket_thuc (thiếu thì S + thoi_luong).</summary>
    public DateTimeOffset GioKetThuc => KetThuc ?? NgayGio.AddMinutes(ThoiLuong > 0 ? ThoiLuong : 90);
    /// <summary>Buổi diễn ra: dien_ra (thiếu = true) và không huỷ.</summary>
    public bool CoHoc => DienRa != false && TrangThai != "huy";
}

/// <summary>(v3) Một dòng điểm danh trong QLĐT (A2/A3).</summary>
public sealed record DiemDanhTichHop(Guid HocVienId, string TrangThai, DateTimeOffset? GioVao, string? GhiChu, bool TuLopOnline,
    DateTimeOffset? UpdatedAt = null);
public sealed record DonBaoNghiQldt(Guid HocVienId, string TrangThai);
public sealed record HocVienTen(Guid Id, string HoTen);
/// <summary>(v3) A2: buổi + học viên đang học + điểm danh + đơn báo nghỉ.</summary>
public sealed record DiemDanhBuoiQldt(BuoiQldt Buoi, List<HocVienTen> HocVien, List<DiemDanhTichHop> DiemDanh, List<DonBaoNghiQldt> DonBaoNghi);

/// <summary>(v3) A3: trang_thai co_mat|tre|co_phep|bo_co_phep.</summary>
public sealed record MucDiemDanhOnline(Guid HocVienId, string TrangThai, DateTimeOffset? GioVao);
public sealed record YeuCauDiemDanhOnline(List<MucDiemDanhOnline> Items, bool KetThuc);
public sealed record KetQuaMucDiemDanh(Guid HocVienId, string YeuCau, string KetQua, string? LyDo);
public sealed record KetQuaDiemDanhOnline(Guid BuoiId, List<KetQuaMucDiemDanh> KetQua, List<DiemDanhTichHop> DiemDanh);

/// <summary>(v5) A6: giờ vào lớp của người dạy (mục 35.4). gio_vao có độ lệch +07:00.</summary>
public sealed record MucGvVaoLop(Guid NguoiDungId, DateTimeOffset GioVao);
public sealed record YeuCauGvVaoLop(List<MucGvVaoLop> Items);
public sealed record KhoanTruQldt(decimal SoTien, string TrangThai);
/// <summary>ket_qua: da_ghi | giu_nguyen | bo_qua; vai_tro: nguoi_day | khac.</summary>
public sealed record KetQuaMucGvVaoLop(Guid NguoiDungId, string KetQua, string? LyDo, DateTimeOffset? GioVao, int? PhutMuon,
    string? VaiTro, KhoanTruQldt? KhoanTru);
public sealed record KetQuaGvVaoLop(Guid BuoiId, List<KetQuaMucGvVaoLop> KetQua);

public sealed record HocSinhQldt(Guid HocVienId, string HoTen, string? Truong, List<LopQldt> Lop);
public sealed record DangNhapQldt(Guid UserId, string HoTen, IReadOnlyList<string> VaiTro);

public interface IQldtClient
{
    /// <summary>Kiểm tra tài khoản/mật khẩu. Sai thì ném QldtException(401).</summary>
    Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default);
    /// <summary>Hồ sơ học viên và các lớp đang học. Chưa gắn học viên thì ném QldtException(404).</summary>
    Task<HocSinhQldt> HocSinhAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default);
    /// <summary>Lớp người dạy phụ trách (admin: mọi lớp đang mở), kèm học viên.</summary>
    Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default);
    /// <summary>(v3) A1: buổi của lớp có ngay_gio trong [tu, den] (kể cả buổi huỷ).</summary>
    Task<List<BuoiQldt>> LichCuaLopAsync(Guid lopId, DateTimeOffset tu, DateTimeOffset den, CancellationToken ct = default);
    /// <summary>(v3) A2: điểm danh của buổi.</summary>
    Task<DiemDanhBuoiQldt> DiemDanhBuoiAsync(Guid buoiId, CancellationToken ct = default);
    /// <summary>(v3) A3: ghi điểm danh từ lớp online (QLĐT tự quyết từng dòng, xem mục 13).</summary>
    Task<KetQuaDiemDanhOnline> GhiDiemDanhOnlineAsync(Guid buoiId, YeuCauDiemDanhOnline yc, CancellationToken ct = default);
    /// <summary>(v5) A6: ghi giờ vào lớp của người dạy (QLĐT giữ giờ sớm nhất, tự tính phút muộn / khoản trừ).</summary>
    Task<KetQuaGvVaoLop> GhiGvVaoLopAsync(Guid buoiId, YeuCauGvVaoLop yc, CancellationToken ct = default);
}

/// <summary>
/// Gọi API QLĐT: đăng nhập qua /auth/login (công khai), còn lại qua nhóm /tich-hop/hoc-code (header X-Tich-Hop-Key).
/// Kết quả giữ 2 phút theo userId vì danh sách lớp ít đổi mà mỗi API của lớp đều cần.
/// </summary>
public sealed class QldtClient(HttpClient http, IConfiguration cauHinh, TimeProvider gio) : IQldtClient
{
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    TimeSpan GiuBoNho => TimeSpan.FromSeconds(Math.Max(0, Opt.GiuBoNhoGiay));

    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, HocSinhQldt Hs)> _hocSinh = new();
    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, List<LopQldt> Lop)> _lopNguoiDay = new();

    // Đọc mỗi lần gọi: sửa bi-mat.json không cần khởi động lại.
    QldtOptions Opt => cauHinh.GetSection("Qldt").Get<QldtOptions>() ?? new();

    public async Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default)
    {
        var d = await Gui(HttpMethod.Post, "/auth/login", new { tai_khoan = taiKhoan, mat_khau = matKhau }, tichHop: false, ct);
        return DocDangNhap(d);
    }

    public async Task<HocSinhQldt> HocSinhAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default)
    {
        if (!boQuaBoNho && _hocSinh.TryGetValue(userId, out var c) && gio.GetUtcNow() - c.Luc < GiuBoNho) return c.Hs;
        var hs = DocHocSinh(await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/hoc-sinh/{userId}", null, tichHop: true, ct));
        _hocSinh[userId] = (gio.GetUtcNow(), hs);
        return hs;
    }

    public async Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default)
    {
        if (!boQuaBoNho && _lopNguoiDay.TryGetValue(userId, out var c) && gio.GetUtcNow() - c.Luc < GiuBoNho) return c.Lop;
        var lop = DocDanhSachLop(await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/nguoi-day/{userId}/lop", null, tichHop: true, ct));
        _lopNguoiDay[userId] = (gio.GetUtcNow(), lop);
        return lop;
    }

    public async Task<List<BuoiQldt>> LichCuaLopAsync(Guid lopId, DateTimeOffset tu, DateTimeOffset den, CancellationToken ct = default)
    {
        static string Iso(DateTimeOffset d) => Uri.EscapeDataString(d.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"));
        return DocLich(await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/lop/{lopId}/buoi?tu={Iso(tu)}&den={Iso(den)}", null, tichHop: true, ct));
    }

    public async Task<DiemDanhBuoiQldt> DiemDanhBuoiAsync(Guid buoiId, CancellationToken ct = default) =>
        DocDiemDanhBuoi(await Gui(HttpMethod.Get, $"/tich-hop/hoc-code/buoi/{buoiId}/diem-danh", null, tichHop: true, ct));

    public async Task<KetQuaDiemDanhOnline> GhiDiemDanhOnlineAsync(Guid buoiId, YeuCauDiemDanhOnline yc, CancellationToken ct = default) =>
        DocKetQuaDiemDanh(await Gui(HttpMethod.Post, $"/tich-hop/hoc-code/buoi/{buoiId}/diem-danh-online", yc, tichHop: true, ct));

    public async Task<KetQuaGvVaoLop> GhiGvVaoLopAsync(Guid buoiId, YeuCauGvVaoLop yc, CancellationToken ct = default) =>
        DocKetQuaGvVaoLop(await Gui(HttpMethod.Post, $"/tich-hop/hoc-code/buoi/{buoiId}/gv-vao-lop", yc, tichHop: true, ct));

    internal static KetQuaGvVaoLop DocKetQuaGvVaoLop(JsonElement d)
    {
        try
        {
            if (d.ValueKind == JsonValueKind.Object && d.Deserialize<KetQuaGvVaoLop>(Json) is { } k) return k with { KetQua = k.KetQua ?? [] };
        }
        catch (JsonException) { }
        throw new QldtException("QLĐT trả kết quả giờ vào lớp lạ.");
    }

    internal static List<BuoiQldt> DocLich(JsonElement d) =>
        d.ValueKind == JsonValueKind.Object && d.TryGetProperty("buoi", out var b) && b.ValueKind == JsonValueKind.Array
            ? b.Deserialize<List<BuoiQldt>>(Json) ?? [] : [];

    internal static DiemDanhBuoiQldt DocDiemDanhBuoi(JsonElement d)
    {
        List<T> Ds<T>(string ten) => d.TryGetProperty(ten, out var v) && v.ValueKind == JsonValueKind.Array ? v.Deserialize<List<T>>(Json) ?? [] : [];
        var buoi = d.GetProperty("buoi").Deserialize<BuoiQldt>(Json) ?? throw new QldtException("QLĐT trả dữ liệu buổi học lạ.");
        return new DiemDanhBuoiQldt(buoi, Ds<HocVienTen>("hoc_vien"), Ds<DiemDanhTichHop>("diem_danh"), Ds<DonBaoNghiQldt>("don_bao_nghi"));
    }

    internal static KetQuaDiemDanhOnline DocKetQuaDiemDanh(JsonElement d) =>
        d.Deserialize<KetQuaDiemDanhOnline>(Json) is { } k
            ? k with { KetQua = k.KetQua ?? [], DiemDanh = k.DiemDanh ?? [] }
            : throw new QldtException("QLĐT trả kết quả điểm danh lạ.");

    internal static DangNhapQldt DocDangNhap(JsonElement d)
    {
        var u = d.GetProperty("user");
        var vaiTro = u.TryGetProperty("vai_tros", out var vt) && vt.ValueKind == JsonValueKind.Array
            ? vt.EnumerateArray().Select(v => v.TryGetProperty("ma", out var ma) ? ma.GetString() ?? "" : "").Where(s => s != "").ToList()
            : [];
        return new DangNhapQldt(u.GetProperty("id").GetGuid(), u.GetProperty("ho_ten").GetString() ?? "", vaiTro);
    }

    internal static HocSinhQldt DocHocSinh(JsonElement d)
    {
        var hv = d.GetProperty("hoc_vien");
        var lop = d.TryGetProperty("lop", out var l) && l.ValueKind == JsonValueKind.Array ? DocDanhSachLop(l) : [];
        var truong = hv.TryGetProperty("truong", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
        return new HocSinhQldt(hv.GetProperty("id").GetGuid(), hv.GetProperty("ho_ten").GetString() ?? "", truong, lop);
    }

    internal static List<LopQldt> DocDanhSachLop(JsonElement d) =>
        d.ValueKind == JsonValueKind.Array ? d.Deserialize<List<LopQldt>>(Json) ?? [] : [];

    async Task<JsonElement> Gui(HttpMethod method, string duong, object? body, bool tichHop, CancellationToken ct)
    {
        var opt = Opt;
        using var req = new HttpRequestMessage(method, opt.DiaChiApi.TrimEnd('/') + duong);
        // StringContent có Content-Length (không gửi chunked).
        if (body is not null) req.Content = new StringContent(JsonSerializer.Serialize(body, Json), System.Text.Encoding.UTF8, "application/json");
        if (tichHop)
        {
            if (string.IsNullOrWhiteSpace(opt.KhoaTichHop))
                throw new QldtException("Chưa điền khoá tích hợp QLĐT (ô Qldt.KhoaTichHop trong bi-mat.json).", 503);
            req.Headers.Add("X-Tich-Hop-Key", opt.KhoaTichHop);
        }

        HttpResponseMessage res;
        try { res = await http.SendAsync(req, ct); }
        catch (HttpRequestException) { throw new QldtException($"Không kết nối được QLĐT ({opt.DiaChiApi}). Kiểm tra QLĐT đã chạy chưa.", 503); }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new QldtException("QLĐT phản hồi quá lâu.", 503); }

        using (res)
        {
            var text = await res.Content.ReadAsStringAsync(ct);
            JsonElement root;
            try { root = JsonDocument.Parse(text).RootElement.Clone(); }
            catch (JsonException) { throw new QldtException($"QLĐT trả dữ liệu lạ ({(int)res.StatusCode}).", 503); }

            if (!res.IsSuccessStatusCode)
            {
                var msg = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("message", out var m) ? m.GetString() : null;
                var status = res.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NotFound or HttpStatusCode.Conflict
                    or HttpStatusCode.BadRequest or HttpStatusCode.TooManyRequests ? (int)res.StatusCode : 503;
                // 401 của nhóm tích hợp là sai khoá, không phải sai mật khẩu người dùng.
                if (tichHop && status == 401) status = 503;
                throw new QldtException(msg ?? $"QLĐT báo lỗi {(int)res.StatusCode}.", status);
            }
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data) ? data : root;
        }
    }
}
