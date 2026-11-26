using System.Text.Json;
using CodeDream.Api.Infrastructure;

namespace CodeDream.Api.Services;

/// <summary>
/// QLĐT gọi web học code (hoc-code): tiến độ BTVN của học sinh và link bài cho phụ huynh / học sinh.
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

    /// <summary>Link mở bài trên web học code (chưa đăng nhập thì hoc-code chuyển qua trang đăng nhập rồi quay lại); null = trang chủ.</summary>
    public string LinkBai(string? baiId) =>
        baiId is null ? cfg.HocCodePublicUrl + "/" : $"{cfg.HocCodePublicUrl}/bai.html?id={Uri.EscapeDataString(baiId)}";
}
