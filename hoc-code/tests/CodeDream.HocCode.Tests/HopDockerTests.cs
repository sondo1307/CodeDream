using CodeDream.HocCode.ChayCode;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Code học sinh chạy trong container Docker không được đụng tới máy chủ.
/// Máy chưa có Docker hoặc chưa build image chấm bài thì bỏ qua (đặt CAN_DOCKER=1 để bắt buộc phải có).
/// </summary>
public class HopDockerTests : IDisposable
{
    static readonly BoChayCode Bo = TaoBo();
    readonly string _biMat;   // file "bí mật" trên máy chủ, ngoài thư mục bài làm

    public HopDockerTests()
    {
        var thuMuc = Directory.CreateTempSubdirectory("codedream-bi-mat-").FullName;
        _biMat = Path.Combine(thuMuc, "api-keys.json");
        File.WriteAllText(_biMat, "KHOA_BI_MAT_123");
    }

    public void Dispose() => Directory.Delete(Path.GetDirectoryName(_biMat)!, true);

    static BoChayCode TaoBo()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(d!.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        var cfg = new ConfigurationBuilder().AddJsonFile(Path.Combine(d.FullName, "src", "CodeDream.HocCode", "appsettings.json")).Build();
        return new BoChayCode(Options.Create(cfg.GetSection("ChayCode").Get<ChayCodeOptions>()!));
    }

    static bool CoDocker()
    {
        if (Environment.GetEnvironmentVariable("CAN_DOCKER") == "1") Assert.True(Bo.CoCachLy, "CAN_DOCKER=1 nhưng Docker chưa chạy hoặc chưa build image");
        return Bo.CoCachLy;
    }

    static async Task<KetQuaChay> Py(string code) =>
        (await Bo.ChayAsync("python", code, [""], CancellationToken.None, choPhepTrinhDuyet: true))[0];

    [Fact]
    public async Task ChayBinhThuong()
    {
        if (!CoDocker()) return;
        var kq = await Bo.ChayAsync("python", "a, b = map(int, input().split())\nprint(a + b)", ["2 3", "10 20"], CancellationToken.None, choPhepTrinhDuyet: true);
        Assert.Equal(["5", "30"], kq.Select(k => k.DauRa.Trim()));
    }

    [Fact]
    public async Task KhongDocDuocFileCuaMayChu()
    {
        if (!CoDocker()) return;
        var kq = await Py($"print(open({System.Text.Json.JsonSerializer.Serialize(_biMat)}).read())");
        Assert.Equal("RE", kq.LoaiLoi);
        Assert.DoesNotContain("KHOA_BI_MAT", kq.DauRa + kq.ThongBaoLoi);
    }

    [Fact]
    public async Task KhongThayThuMucNhaCuaMayChu()
    {
        if (!CoDocker()) return;
        var nha = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var kq = await Py($"import os\nprint(os.path.exists({System.Text.Json.JsonSerializer.Serialize(nha)}))");
        Assert.Equal("False", kq.DauRa.Trim());
    }

    [Fact]
    public async Task KhongGhiDuocFileBaiLam()
    {
        if (!CoDocker()) return;
        var kq = await Py("open('rac.txt', 'w').write('x' * 100)");
        Assert.Equal("RE", kq.LoaiLoi);
    }

    [Fact]
    public async Task KhongCoMang()
    {
        if (!CoDocker()) return;
        var kq = await Py("import socket\ns = socket.create_connection(('1.1.1.1', 80), timeout=2)\nprint('ket noi duoc')");
        Assert.DoesNotContain("ket noi duoc", kq.DauRa);
    }

    [Fact]
    public async Task NgonRam_BiDung()
    {
        if (!CoDocker()) return;
        var kq = await Py("a = []\nwhile True:\n    a.append(bytearray(50_000_000))");
        Assert.Equal("RE", kq.LoaiLoi);
        Assert.Contains("bộ nhớ", kq.ThongBaoLoi);
    }

    [Fact]
    public async Task VongLapVoHan_TLE()
    {
        if (!CoDocker()) return;
        var kq = await Py("while True:\n    pass");
        Assert.Equal("TLE", kq.LoaiLoi);
    }

    [Fact]
    public async Task Cpp_IncludeFileCuaMayChu_KhongLoNoiDung()
    {
        if (!CoDocker()) return;
        var kq = await Bo.ChayAsync("cpp", $"#include \"{_biMat}\"\nint main() {{ return 0; }}", [""], CancellationToken.None);
        Assert.Equal("CE", kq[0].LoaiLoi);
        Assert.DoesNotContain("KHOA_BI_MAT", kq[0].ThongBaoLoi);
    }

    [Fact]
    public async Task Cpp_ForkBomb_BiGioiHanSoTienTrinh()
    {
        if (!CoDocker()) return;
        // Tiến trình con ngủ để giữ chỗ: số lần fork thành công phải dừng ở giới hạn của container, không tới 1000.
        var code = "#include <unistd.h>\n#include <cstdio>\nint main() { int n = 0; for (int i = 0; i < 1000; i++) { pid_t p = fork(); " +
                   "if (p == 0) { sleep(30); _exit(0); } if (p > 0) n++; } printf(\"%d\", n); }";
        var kq = await Bo.ChayAsync("cpp", code, [""], CancellationToken.None);
        Assert.True(int.TryParse(kq[0].DauRa.Trim(), out var n) && n < 200, $"fork được {kq[0].DauRa}");
    }

    [Theory]
    [InlineData("cpp", "#include <bits/stdc++.h>\nint main(){long long a,b;std::cin>>a>>b;std::cout<<a+b;}")]
    [InlineData("c", "#include <stdio.h>\nint main(){long long a,b;scanf(\"%lld%lld\",&a,&b);printf(\"%lld\",a+b);}")]
    [InlineData("java", "import java.util.*;\npublic class Main{public static void main(String[] x){Scanner s=new Scanner(System.in);System.out.println(s.nextLong()+s.nextLong());}}")]
    [InlineData("javascript", "const [a,b]=require('fs').readFileSync(0,'utf8').trim().split(/\\s+/).map(Number);console.log(a+b);")]
    [InlineData("csharp", "var a = System.Console.ReadLine()!.Split(); System.Console.WriteLine(long.Parse(a[0]) + long.Parse(a[1]));")]
    [InlineData("go", "package main\nimport \"fmt\"\nfunc main(){var a,b int64;fmt.Scan(&a,&b);fmt.Println(a+b)}")]
    public async Task MoiNgonNgu_ChayDuongTrongDocker(string ngonNgu, string code)
    {
        if (!CoDocker()) return;
        var kq = await Bo.ChayAsync(ngonNgu, code, ["2 3"], CancellationToken.None);
        Assert.Null(kq[0].ThongBaoLoi);
        Assert.Equal("5", kq[0].DauRa.Trim());
    }
}

public class LocMangTests
{
    [Theory]
    [InlineData("127.0.0.1", true)]
    [InlineData("::1", true)]
    [InlineData("100.101.102.103", true)]     // Tailscale
    [InlineData("100.64.0.1", true)]
    [InlineData("100.127.255.254", true)]
    [InlineData("::ffff:100.80.1.2", true)]   // IPv4 trong dạng IPv6
    [InlineData("fd7a:115c:a1e0::1234", true)]
    [InlineData("192.168.1.3", false)]        // cùng Wi‑Fi
    [InlineData("100.128.0.1", false)]        // ngoài dải Tailscale
    [InlineData("100.63.255.255", false)]
    [InlineData("8.8.8.8", false)]
    [InlineData("fd7a:115c:a1e1::1", false)]
    public void ChiChoMayChuVaTailscale(string ip, bool duoc) =>
        Assert.Equal(duoc, CodeDream.HocCode.LienKet.LocMang.DuocVao(System.Net.IPAddress.Parse(ip)));

    [Theory]
    [InlineData("192.168.50.12", true)]       // cùng Wi‑Fi
    [InlineData("10.0.0.5", true)]
    [InlineData("172.20.1.1", true)]
    [InlineData("::ffff:192.168.1.3", true)]
    [InlineData("100.90.1.1", true)]          // Tailscale vẫn vào được
    [InlineData("172.32.0.1", false)]         // ngoài dải nội bộ
    [InlineData("8.8.8.8", false)]
    [InlineData("14.191.167.116", false)]
    public void ChoCungWifi(string ip, bool duoc) =>
        Assert.Equal(duoc, CodeDream.HocCode.LienKet.LocMang.DuocVao(System.Net.IPAddress.Parse(ip), choCungWifi: true));

    static System.Net.IPAddress Ip(string s) => System.Net.IPAddress.Parse(s);
    static (System.Net.IPAddress? Ip, CodeDream.HocCode.LienKet.NguonVao Nguon) IpThat(string ketNoi, string? xff, string? funnel, string? cf = null) =>
        CodeDream.HocCode.LienKet.LocMang.IpThat(Ip(ketNoi), xff, funnel, cf);

    [Fact]
    public void Funnel_DoiSangIpThat()
    {
        var (ip, nguon) = IpThat("127.0.0.1", "14.191.167.116", "?1");
        Assert.Equal(Ip("14.191.167.116"), ip);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.Funnel, nguon);
    }

    [Fact]
    public void Funnel_LayDiaChiCuoi_KhongTinPhanNguoiDungTuGui() =>
        Assert.Equal(Ip("8.8.8.8"), IpThat("::1", "127.0.0.1, 100.64.0.9 , 8.8.8.8", "?1").Ip);

    [Fact]
    public void Funnel_KhongCoIp_KhongBiCoiLaMayChu() =>
        Assert.Equal(System.Net.IPAddress.None, IpThat("127.0.0.1", "", "?1").Ip);

    [Fact]
    public void Funnel_GuiCfConnectingIpGia_KhongDoiDuocIp()
    {
        var (ip, nguon) = IpThat("127.0.0.1", "14.191.167.116", "?1", cf: "100.64.0.1");
        Assert.Equal(Ip("14.191.167.116"), ip);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.Funnel, nguon);
    }

    [Fact]
    public void Cloudflare_DoiSangIpThat()
    {
        var (ip, nguon) = IpThat("127.0.0.1", "1.1.1.1, 14.191.167.116", null, cf: "14.191.167.116");
        Assert.Equal(Ip("14.191.167.116"), ip);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.Cloudflare, nguon);
        Assert.False(CodeDream.HocCode.LienKet.LocMang.DuocVao(ip));
    }

    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("rac")]
    public void Cloudflare_IpLaMayChuHoacSai_KhongBiCoiLaMayChu(string cf) =>
        Assert.Equal(System.Net.IPAddress.None, IpThat("127.0.0.1", null, null, cf).Ip);

    [Fact]
    public void TailscaleServe_TrongMangRieng_VanVaoDuoc()
    {
        var (ip, nguon) = IpThat("127.0.0.1", "100.101.102.103", null);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.TrucTiep, nguon);
        Assert.True(CodeDream.HocCode.LienKet.LocMang.DuocVao(ip));
    }

    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    public void MayChu_KhongQuaProxy_GiuNguyen(string ketNoi)
    {
        var (ip, nguon) = IpThat(ketNoi, null, null);
        Assert.Equal(Ip(ketNoi), ip);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.TrucTiep, nguon);
    }

    [Fact]
    public void MayKhac_GuiHeaderGia_BiBoQua()
    {
        var (ip, nguon) = IpThat("192.168.1.3", "127.0.0.1", "?1", cf: "127.0.0.1");
        Assert.Equal(Ip("192.168.1.3"), ip);
        Assert.Equal(CodeDream.HocCode.LienKet.NguonVao.TrucTiep, nguon);
    }
}
