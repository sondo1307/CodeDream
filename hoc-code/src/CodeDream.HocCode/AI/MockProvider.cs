using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeDream.HocCode.AI;

/// <summary>
/// Model giả để chạy thử giao diện và luồng xử lý khi chưa có API key. Không gọi mạng.
/// Hỏi "viết hộ" sẽ cố tình trả code để kiểm tra lớp chặn đáp án.
/// </summary>
public sealed partial class MockProvider(string ten = "mock") : IModelProvider, IStreamProvider
{
    /// <summary>Giả lập streaming để thử giao diện: "nghĩ" một chút rồi viết từng chữ.</summary>
    public async Task<KetQuaModel> GoiStreamAsync(YeuCauModel yc, Action<string> nhanDoan, CancellationToken ct = default)
    {
        var kq = await GoiAsync(yc, ct);
        await Task.Delay(700, ct);
        foreach (var tu in Regex.Split(kq.NoiDung, @"(?<=\s)"))
        {
            await Task.Delay(40, ct);
            nhanDoan(tu);
        }
        return kq;
    }

    public string Ten => ten;
    public bool LaCheDoThu => true;

    public Task<KetQuaModel> GoiAsync(YeuCauModel yc, CancellationToken ct = default)
    {
        var cuoi = yc.TinNhan[^1].NoiDung;
        string noiDung;

        if (yc.TraVeJson is not null)
        {
            // Vai kiểm tra: lộ lời giải nếu câu trả lời có khối code.
            var lo = cuoi.Contains("```");
            noiDung = JsonSerializer.Serialize(new { lo_loi_giai = lo, ly_do = lo ? "Có khối code." : "Chỉ gợi ý.", dung_ky_thuat = true, khong_lo_loi_giai = !lo, dung_bac = true, hop_tuoi = true, nhan_xet = "(chế độ thử)" });
        }
        else
        {
            var bac = Bac().Match(cuoi) is { Success: true } m ? m.Groups[1].Value : "1";
            var ketQua = KetQua().Match(cuoi) is { Success: true } k ? k.Groups[1].Value.Trim() : "";
            noiDung = cuoi.Contains("viết hộ", StringComparison.OrdinalIgnoreCase)
                ? "Đây là lời giải:\n```python\nn = int(input())\nprint(n * (n + 1) // 2)\n```"
                : bac switch
                {
                    "1" => $"(Chế độ thử) Kết quả chấm: {ketQua}. Em thử tự chạy chương trình với đầu vào nhỏ nhất rồi so với kết quả mong đợi xem khác ở đâu nhé?",
                    "2" => "(Chế độ thử) Em xem lại dòng có vòng lặp hoặc lệnh in: giá trị bắt đầu và kết thúc đã đúng chưa?",
                    "3" => "(Chế độ thử) Ví dụ nhỏ: range(3) cho 0, 1, 2 — không có số 3. Em thử áp dụng vào bài của mình nhé.",
                    _ => "(Chế độ thử) Gợi ý giả mã: bắt đầu tổng bằng 0, cộng lần lượt từng số từ 1 đến n, rồi in tổng.",
                };
        }

        int Uoc(string s) => Math.Max(1, s.Length / 4);
        var vao = Uoc(yc.HuongDan) + Uoc(yc.NguCanh ?? "") + yc.TinNhan.Sum(t => Uoc(t.NoiDung));
        return Task.FromResult(new KetQuaModel(noiDung, vao, Uoc(noiDung), Uoc(yc.HuongDan)));
    }

    [GeneratedRegex(@"<bac_goi_y>(\d)</bac_goi_y>")]
    private static partial Regex Bac();

    [GeneratedRegex(@"<ket_qua_cham>(.*?)</ket_qua_cham>", RegexOptions.Singleline)]
    private static partial Regex KetQua();
}
