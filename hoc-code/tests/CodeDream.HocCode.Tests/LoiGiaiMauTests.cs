using System.Collections.Concurrent;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Nộp lời giải mẫu (NguonBai/&lt;chương&gt;/loigiai/&lt;MÃ&gt;.py) của mọi bài qua đúng bộ chấm máy chủ,
/// mọi test (ví dụ + test ẩn) phải AC. Chạy lâu (vài phút) nên chỉ bật khi đặt CHAM_TOAN_BO=1:
///   CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau
/// </summary>
public class LoiGiaiMauTests
{
    [Fact]
    public async Task MoiBai_LoiGiaiMauDuocAC()
    {
        if (Environment.GetEnvironmentVariable("CHAM_TOAN_BO") != "1") return;

        var goc = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(goc!.FullName, "CodeDream.HocCode.slnx"))) goc = goc.Parent;
        var app = Path.Combine(goc.FullName, "src", "CodeDream.HocCode");
        var cfg = new ConfigurationBuilder().AddJsonFile(Path.Combine(app, "appsettings.json")).Build();
        var bo = new BoChayCode(Options.Create(cfg.GetSection("ChayCode").Get<ChayCodeOptions>()!));
        var store = BaiHocStore.TuThuMuc(Path.Combine(app, "Data"));
        var cham = new ChamBai(bo, store);

        var loiGiai = Directory.GetFiles(Path.Combine(goc.FullName, "NguonBai"), "*.py", SearchOption.AllDirectories)
            .Where(f => Path.GetFileName(Path.GetDirectoryName(f)) == "loigiai")
            .ToDictionary(f => Path.GetFileNameWithoutExtension(f).ToLowerInvariant());

        var hong = new ConcurrentBag<string>();
        var bai = store.DanhSach().ToList();
        await Parallel.ForEachAsync(bai, new ParallelOptions { MaxDegreeOfParallelism = 6 }, async (b, ct) =>
        {
            if (!loiGiai.TryGetValue(b.Id, out var f)) { hong.Add($"{b.Id}: thiếu lời giải mẫu"); return; }
            var kq = await cham.NopAsync(b.Id, "python", await File.ReadAllTextAsync(f, ct), ct);
            var sai = kq.Tests.Where(t => t.Loai != "AC").ToList();
            if (sai.Count > 0)
                hong.Add($"{b.Id}: {sai.Count}/{kq.Tests.Count} không AC — {string.Join(", ", sai.Take(3).Select(t => $"{t.Ten} {t.Loai} {t.ThongBaoLoi}"))}");
        });

        Assert.True(bai.Count >= 667, $"Chỉ có {bai.Count} bài");
        Assert.True(hong.IsEmpty, string.Join("\n", hong.OrderBy(x => x)));
    }
}
