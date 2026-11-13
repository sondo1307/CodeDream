using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Chạy thật trình biên dịch cài trên máy. Ngôn ngữ nào máy chưa cài thì bỏ qua (không tính là lỗi).
/// </summary>
public class BoChayCodeTests
{
    static readonly string ThuMucApp = TimThuMucApp();
    static readonly BoChayCode Bo = TaoBo();
    static readonly BaiHocStore BaiHoc = BaiHocStore.TuFile(Path.Combine(ThuMucApp, "KiemThu", "bai-kiem-thu.json"));

    static string TimThuMucApp()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d!.FullName, "src", "CodeDream.HocCode");
    }

    static BoChayCode TaoBo()
    {
        var cfg = new ConfigurationBuilder().AddJsonFile(Path.Combine(ThuMucApp, "appsettings.json")).Build();
        var opt = cfg.GetSection("ChayCode").Get<ChayCodeOptions>()!;
        return new BoChayCode(Options.Create(opt));
    }

    public static TheoryData<string> NgonNguMayChu() =>
        [.. Bo.DanhSach().Where(n => n.CheDo == "may-chu").Select(n => n.Id)];

    static bool CoSan(string id) => Bo.DanhSach().Single(n => n.Id == id).CoSan;

    [Theory]
    [MemberData(nameof(NgonNguMayChu))]
    public async Task CodeMau_BienDichVaChayDuoc(string ngonNgu)
    {
        if (!CoSan(ngonNgu)) return;
        var bai1 = BaiHoc.Lay("loi-chao")!.CodeMau[ngonNgu];
        var bai2 = BaiHoc.Lay("tong-1-den-n")!.CodeMau[ngonNgu];

        var kq1 = await Bo.ChayAsync(ngonNgu, bai1, ["An"], default);
        Assert.Null(kq1[0].LoaiLoi);
        Assert.Equal("Xin chao", kq1[0].DauRa.Trim());

        // Code mẫu bài 2 cố tình sai một đơn vị: 0 + 1 + 2 + 3 + 4 = 10.
        var kq2 = await Bo.ChayAsync(ngonNgu, bai2, ["5", "0"], default);
        Assert.Equal(["10", "0"], kq2.Select(k => k.DauRa.Trim()));
    }

    [Fact]
    public async Task Cpp_LoiCuPhap_LaCE_KhongLoDuongDanTam()
    {
        if (!CoSan("cpp")) return;
        var kq = await Bo.ChayAsync("cpp", "int main() { return 0 }", ["1"], default);
        Assert.Equal("CE", kq.Single().LoaiLoi);
        Assert.Contains("main.cpp:1", kq[0].ThongBaoLoi);
        Assert.DoesNotContain("codedream-", kq[0].ThongBaoLoi);
    }

    [Fact]
    public async Task Cpp_VongLapVoHan_LaTLE()
    {
        if (!CoSan("cpp")) return;
        var kq = await Bo.ChayAsync("cpp", "int main() { while (true) {} }", ["1"], default);
        Assert.Equal("TLE", kq.Single().LoaiLoi);
    }

    [Fact]
    public async Task Java_TiengVietCoDau()
    {
        if (!CoSan("java")) return;
        var code = """
            import java.util.Scanner;
            public class Main {
                public static void main(String[] args) {
                    String ten = new Scanner(System.in).nextLine();
                    System.out.println("Xin chào, " + ten + "!");
                }
            }
            """;
        var kq = await Bo.ChayAsync("java", code, ["Bình"], default);
        Assert.Equal("Xin chào, Bình!", kq.Single().DauRa.Trim());
    }

    [Fact]
    public async Task C_LoiKhiChay_LaRE()
    {
        if (!CoSan("c")) return;
        var kq = await Bo.ChayAsync("c", "#include <stdlib.h>\nint main() { abort(); }", ["1"], default);
        Assert.Equal("RE", kq.Single().LoaiLoi);
    }

    [Fact]
    public void Python_ChayTrenTrinhDuyet_KhongChayTrenMay() =>
        Assert.Equal("trinh-duyet", Bo.DanhSach().Single(n => n.Id == "python").CheDo);
}
