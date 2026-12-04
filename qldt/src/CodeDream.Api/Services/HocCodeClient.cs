using System.Text.Json;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;

namespace CodeDream.Api.Services;

/// <summary>
/// QLĐT gọi web học code (hoc-code): tiến độ BTVN của học sinh, danh sách bài để chọn BTVN và link bài cho phụ huynh / học sinh.
/// Khoá X-Tich-Hop-Key = TICH_HOP_HOC_CODE_KEY (giống ô Qldt.KhoaTichHop bên hoc-code).
/// </summary>
public class HocCodeClient(IHttpClientFactory httpFactory, AppConfig cfg, ILogger<HocCodeClient> log)
{
    // hoc-code dùng JSON camelCase mặc định của ASP.NET.
    private static readonly JsonSerializerOptions JsonHocCode = new(JsonSerializerDefaults.Web);

    public sealed record BaiTienDo(string BaiId, string? TieuDe, string TrangThai, DateTimeOffset? LanCuoi);
    public sealed record HocSinhTienDo(Guid UserId, int Xong, int Tong, List<BaiTienDo> Bai);

    /// <summary>
    /// Tiến độ các bài <paramref name="baiIds"/> của từng tài khoản (QLĐT user id). Lỗi (chưa cấu hình, hoc-code tắt, sai khoá...)
    /// trả câu báo tiếng Việt thay vì ném, để lượt quét sau thử lại.
    /// </summary>
    public async Task<(Dictionary<Guid, HocSinhTienDo>? KetQua, string? Loi)> TienDoBai(
        IReadOnlyCollection<Guid> userIds, IReadOnlyCollection<string> baiIds, CancellationToken ct = default)
    {
        if (userIds.Count == 0 || baiIds.Count == 0) return ([], null);
        var khoa = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");
        if (string.IsNullOrWhiteSpace(khoa))
            return (null, "Chưa cấu hình khoá tích hợp web học code (TICH_HOP_HOC_CODE_KEY).");
        try
        {
            var http = httpFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(10);
            using var req = new HttpRequestMessage(HttpMethod.Post, cfg.HocCodeUrl + "/api/tich-hop/qldt/tien-do-bai")
            {
                // Gửi kèm Content-Length (không chunked) để đi qua proxy / tunnel nào cũng được.
                Content = new StringContent(JsonSerializer.Serialize(new { userIds, baiIds }, JsonHocCode), System.Text.Encoding.UTF8, "application/json"),
            };
            req.Headers.Add("X-Tich-Hop-Key", khoa);
            using var res = await http.SendAsync(req, ct);
            if (!res.IsSuccessStatusCode)
            {
                log.LogWarning("Web học code trả {Status} khi hỏi tiến độ BTVN", (int)res.StatusCode);
                return (null, (int)res.StatusCode switch
                {
                    401 => "Web học code từ chối khoá tích hợp (TICH_HOP_HOC_CODE_KEY hai bên chưa giống nhau).",
                    503 => "Web học code chưa bật tích hợp với QLĐT.",
                    404 => "Web học code chưa có API tiến độ BTVN (cập nhật hoc-code).",
                    var s => $"Web học code trả lỗi {s} khi hỏi tiến độ BTVN.",
                });
            }
            var ds = await res.Content.ReadFromJsonAsync<List<HocSinhTienDo>>(JsonHocCode, ct) ?? [];
            return (ds.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.First()), null);
        }
        // Mọi lỗi (mạng, JSON lạ, địa chỉ HOC_CODE_URL sai dạng…) chỉ hoãn nhắc BTVN, không làm hỏng cả lượt quét.
        catch (Exception e) when (!(e is OperationCanceledException && ct.IsCancellationRequested))
        {
            log.LogWarning(e, "Không hỏi được tiến độ BTVN từ web học code");
            return (null, "Không kết nối được web học code: " + e.Message);
        }
    }

    /// <summary>Một tuần của một học sinh (hợp đồng POST /api/tich-hop/qldt/tien-do-tuan của hoc-code): số lần nộp; số bài lần đầu đúng trong tuần.</summary>
    public sealed record TienDoMotTuan(int SoNop, int SoDungMoi);

    /// <summary>
    /// <see cref="Tuan"/>: thứ Hai đầu mỗi tuần (giờ VN, "yyyy-MM-dd", cũ → mới, cuối = tuần hiện tại).
    /// <see cref="HocSinh"/>: user id → danh sách cùng độ dài với <see cref="Tuan"/>.
    /// </summary>
    public sealed record TienDoTuan(List<string> Tuan, Dictionary<Guid, List<TienDoMotTuan>> HocSinh);

    /// <summary>hoc-code nhận tối đa 200 tài khoản mỗi lần; nhiều hơn thì chia nhiều lần gọi.</summary>
    public const int SoTaiKhoanMoiLanTuan = 200;
    public const int SoTuanMacDinh = 8, SoTuanToiDa = 26;

    /// <summary>
    /// Tiến độ theo tuần (biểu đồ, tin Zalo tiến độ). <paramref name="baiIds"/> null/rỗng = mọi bài; <paramref name="soTuan"/> ép về 1..26.
    /// Không ném: lỗi / quá <paramref name="choToiDa"/> (mặc định 8 giây) trả câu báo để nơi gọi bỏ phần tuần.
    /// Học sinh hoc-code trả thiếu hoặc sai độ dài bị bỏ (nơi gọi coi như không có số liệu).
    /// </summary>
    public async Task<(TienDoTuan? KetQua, string? Loi)> TienDoTheoTuan(IReadOnlyCollection<Guid> userIds,
        IReadOnlyCollection<string>? baiIds = null, int soTuan = SoTuanMacDinh, TimeSpan? choToiDa = null, CancellationToken ct = default)
    {
        soTuan = Math.Clamp(soTuan, 1, SoTuanToiDa);
        var users = userIds.Where(u => u != Guid.Empty).Distinct().ToList();
        if (users.Count == 0) return (new TienDoTuan([], []), null);
        var khoa = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");
        if (string.IsNullOrWhiteSpace(khoa))
            return (null, "Chưa cấu hình khoá tích hợp web học code (TICH_HOP_HOC_CODE_KEY).");
        var bai = baiIds is { Count: > 0 } ? baiIds.ToList() : null;
        try
        {
            var http = httpFactory.CreateClient();
            http.Timeout = choToiDa ?? TimeSpan.FromSeconds(8);
            List<string>? tuan = null;
            var hocSinh = new Dictionary<Guid, List<TienDoMotTuan>>();
            foreach (var lo in users.Chunk(SoTaiKhoanMoiLanTuan))
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, cfg.HocCodeUrl + "/api/tich-hop/qldt/tien-do-tuan")
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { userIds = lo, baiIds = bai, soTuan }, JsonHocCode),
                        System.Text.Encoding.UTF8, "application/json"),
                };
                req.Headers.Add("X-Tich-Hop-Key", khoa);
                using var res = await http.SendAsync(req, ct);
                if (!res.IsSuccessStatusCode)
                {
                    log.LogWarning("Web học code trả {Status} khi hỏi tiến độ theo tuần", (int)res.StatusCode);
                    return (null, (int)res.StatusCode switch
                    {
                        401 => "Web học code từ chối khoá tích hợp (TICH_HOP_HOC_CODE_KEY hai bên chưa giống nhau).",
                        503 => "Web học code chưa bật tích hợp với QLĐT.",
                        404 => "Web học code chưa có API tiến độ theo tuần (cập nhật hoc-code).",
                        var s => $"Web học code trả lỗi {s} khi hỏi tiến độ theo tuần.",
                    });
                }
                var kq = await res.Content.ReadFromJsonAsync<TienDoTuan>(JsonHocCode, ct);
                if (kq?.Tuan is not { Count: > 0 } t) return (null, "Web học code trả tiến độ theo tuần không đúng dạng.");
                tuan ??= t;
                if (!tuan.SequenceEqual(t)) return (null, "Web học code trả tiến độ theo tuần lệch nhau giữa các lần hỏi (vừa sang tuần mới?).");
                foreach (var (u, ds) in kq.HocSinh ?? [])
                    if (ds is not null && ds.Count == tuan.Count && ds.All(x => x is not null) && lo.Contains(u))
                        hocSinh[u] = ds;
            }
            return (new TienDoTuan(tuan!, hocSinh), null);
        }
        // Mọi lỗi (mạng, hết giờ chờ, JSON lạ…) chỉ bỏ phần theo tuần, không làm hỏng việc đang làm (gửi tin, mở trang).
        catch (Exception e) when (!(e is OperationCanceledException && ct.IsCancellationRequested))
        {
            log.LogWarning(e, "Không hỏi được tiến độ theo tuần từ web học code");
            return (null, e is TaskCanceledException or TimeoutException
                ? "Web học code trả lời quá lâu khi hỏi tiến độ theo tuần."
                : "Không kết nối được web học code: " + e.Message);
        }
    }

    /// <summary>Chương và bài trên web học code để chọn bài giao BTVN (chỉ tên, vị trí; không có đề / test).</summary>
    public sealed record DanhSachBai(List<ChuongHocCode> Chuong, List<BaiHocCode> Bai);

    private sealed record BoNho(string Url, DateTimeOffset Luc, DanhSachBai Ds);

    /// <summary>Danh sách bài ít đổi: giữ trong bộ nhớ 5 phút cho mọi lần mở bảng đánh giá (client là scoped nên giữ ở biến tĩnh).</summary>
    public static readonly TimeSpan GiuDanhSachBai = TimeSpan.FromMinutes(5);
    private static volatile BoNho? _nhoBai;

    /// <summary>Bỏ danh sách bài đang giữ (dùng trong test).</summary>
    public static void XoaBoNhoDanhSachBai() => _nhoBai = null;

    /// <summary>
    /// Chương + bài từ GET /api/tich-hop/qldt/bai của web học code (cùng khoá X-Tich-Hop-Key). Lỗi thì trả câu báo tiếng Việt;
    /// đã có danh sách lần trước (hết hạn giữ) thì vẫn dùng danh sách cũ thay vì báo lỗi.
    /// </summary>
    public async Task<(DanhSachBai? Ds, string? Loi)> LayDanhSachBai(CancellationToken ct = default)
    {
        var nho = _nhoBai;
        if (nho is not null && nho.Url == cfg.HocCodeUrl && DateTimeOffset.UtcNow - nho.Luc < GiuDanhSachBai) return (nho.Ds, null);
        var cu = nho?.Url == cfg.HocCodeUrl ? nho.Ds : null;

        var khoa = Environment.GetEnvironmentVariable("TICH_HOP_HOC_CODE_KEY");
        if (string.IsNullOrWhiteSpace(khoa))
            return (null, "Chưa cấu hình khoá tích hợp web học code (TICH_HOP_HOC_CODE_KEY) nên không tải được danh sách bài.");
        try
        {
            var http = httpFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(8);
            using var req = new HttpRequestMessage(HttpMethod.Get, cfg.HocCodeUrl + "/api/tich-hop/qldt/bai");
            req.Headers.Add("X-Tich-Hop-Key", khoa);
            using var res = await http.SendAsync(req, ct);
            if (!res.IsSuccessStatusCode)
            {
                log.LogWarning("Web học code trả {Status} khi lấy danh sách bài", (int)res.StatusCode);
                if (cu is not null) return (cu, null);
                return (null, (int)res.StatusCode switch
                {
                    401 => "Web học code từ chối khoá tích hợp (TICH_HOP_HOC_CODE_KEY hai bên chưa giống nhau).",
                    503 => "Web học code chưa bật tích hợp với QLĐT.",
                    404 => "Web học code chưa có API danh sách bài (cập nhật hoc-code).",
                    var s => $"Web học code trả lỗi {s} khi lấy danh sách bài.",
                });
            }
            var ds = PhanTichDanhSachBai(await res.Content.ReadAsStringAsync(ct));
            _nhoBai = new BoNho(cfg.HocCodeUrl, DateTimeOffset.UtcNow, ds);
            return (ds, null);
        }
        catch (Exception e) when (!(e is OperationCanceledException && ct.IsCancellationRequested))
        {
            log.LogWarning(e, "Không lấy được danh sách bài từ web học code");
            if (cu is not null) return (cu, null);
            return (null, $"Không kết nối được web học code ({cfg.HocCodeUrl}) nên không tải được danh sách bài.");
        }
    }

    /// <summary>
    /// Đọc JSON {chuong: [...], bai: [...]} của hoc-code (camelCase). Bỏ mục thiếu id, bỏ bài trùng id;
    /// chương xếp theo thứ tự, bài theo chương rồi thứ tự (bài lẻ không thuộc chương nào lên đầu).
    /// </summary>
    public static DanhSachBai PhanTichDanhSachBai(string json)
    {
        var tho = JsonSerializer.Deserialize<DanhSachBaiTho>(json, JsonHocCode) ?? throw new JsonException("Danh sách bài rỗng");
        var chuong = (tho.Chuong ?? []).Where(c => c is not null && !string.IsNullOrWhiteSpace(c.Id))
            .DistinctBy(c => c.Id).OrderBy(c => c.ThuTu).ToList();
        var thuTuChuong = chuong.Select((c, i) => (c.Id, i)).ToDictionary(x => x.Id, x => x.i);
        var bai = (tho.Bai ?? []).Where(b => b is not null && !string.IsNullOrWhiteSpace(b.Id)).DistinctBy(b => b.Id)
            .Select(b => { b.TieuDe ??= b.Id; return b; })
            .OrderBy(b => b.Chuong is null ? -1 : thuTuChuong.GetValueOrDefault(b.Chuong, int.MaxValue))
            .ThenBy(b => b.ThuTu).ThenBy(b => b.Id, StringComparer.Ordinal).ToList();
        return new DanhSachBai(chuong, bai);
    }

    private sealed class DanhSachBaiTho
    {
        public List<ChuongHocCode>? Chuong { get; set; }
        public List<BaiHocCode>? Bai { get; set; }
    }

    /// <summary>Link mở bài trên web học code (chưa đăng nhập thì hoc-code chuyển qua trang đăng nhập rồi quay lại); null = trang chủ.</summary>
    public string LinkBai(string? baiId) =>
        baiId is null ? cfg.HocCodePublicUrl + "/" : $"{cfg.HocCodePublicUrl}/bai.html?id={Uri.EscapeDataString(baiId)}";
}
