using System.Text.RegularExpressions;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocCode.Tests;

/// <summary>Web DeepCode (nhánh deepcode, cổng 4100); mặc định là web CodeDream. Tên chỉ nằm trong cấu hình, code dùng chung dùng chữ giữ chỗ.</summary>
public class ThuongHieuTests
{
    static string ThuMucApp()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d!.FullName, "src", "CodeDream.HocCode");
    }

    [Fact]
    public void MacDinh_LaWebCodeDream()
    {
        var o = new ThuongHieuOptions();
        Assert.True(o.LaMacDinh);
        Assert.Equal("CodeDream", o.Ten);
        Assert.Equal("Data", o.ThuMucData);
        Assert.Equal("du-lieu", o.ThuMucDuLieu);
        Assert.Equal("hoc_code_dang_nhap", o.CookieDangNhap);
        Assert.Equal("hv", o.CookieAnDanh);
        Assert.Equal("api-keys.json", o.FileApiKeys);
        Assert.False(o.BoQuaMucHocCode);
        Assert.True(o.CoSql);
        // appsettings.json chung không có mục ThuongHieu: web CodeDream dùng giá trị mặc định.
        var cfg = new ConfigurationBuilder().AddJsonFile(Path.Combine(ThuMucApp(), "appsettings.json")).Build();
        Assert.False(cfg.GetSection("ThuongHieu").Exists());
    }

    [Fact]
    public void CauHinhDeepCode_TachRieng()
    {
        var cfg = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(ThuMucApp(), "appsettings.json"))
            .AddJsonFile(Path.Combine(ThuMucApp(), "appsettings.DeepCode.json")).Build();
        var o = cfg.GetSection("ThuongHieu").Get<ThuongHieuOptions>()!;
        Assert.Equal("DeepCode", o.Ten);
        Assert.NotEqual("Data", o.ThuMucData);
        Assert.NotEqual("du-lieu", o.ThuMucDuLieu);
        Assert.NotEqual("hoc_code_dang_nhap", o.CookieDangNhap);
        Assert.NotEqual("hv", o.CookieAnDanh);
        Assert.False(o.BoQuaMucHocCode); // QLĐT DeepCode riêng biết chương DeepCode → quyền học theo khoá dùng được
        Assert.NotEqual("api-keys.json", o.FileApiKeys); // khoá tích hợp riêng với QLĐT DeepCode
        Assert.NotEqual(cfg["Urls"], new ConfigurationBuilder().AddJsonFile(Path.Combine(ThuMucApp(), "appsettings.json")).Build()["Urls"]);
        // QLĐT riêng của DeepCode (cổng 4000/4080), không dùng QLĐT CodeDream (3000/8080).
        Assert.Equal("http://localhost:4080/api/v1", cfg["LienKetQldt:DiaChiApi"]);
        Assert.Equal("http://localhost:4000", cfg["LienKetQldt:DiaChiWeb"]);
        Assert.Equal("http://0.0.0.0:4100", cfg["Urls"]);
    }

    [Fact]
    public void DoiTen_TrangHtml()
    {
        var o = new ThuongHieuOptions { Ten = "DeepCode", CoSql = false };
        var html = TrangTheoThuongHieu.DoiTen("<html><head><title>Làm bài · {{THUONG_HIEU}}</title></head><body><b>{{THUONG_HIEU}}</b></body></html>", o);
        Assert.DoesNotContain("{{THUONG_HIEU}}", html);
        Assert.Contains("<b>DeepCode</b>", html);
        Assert.Contains("<title>Làm bài · DeepCode</title>", html);
        Assert.Contains("window.THUONG_HIEU = {\"ten\":\"DeepCode\",\"coSql\":false};", html);
        Assert.True(html.IndexOf("THUONG_HIEU", StringComparison.Ordinal) < html.IndexOf("</head>", StringComparison.Ordinal));
    }

    [Fact]
    public void Robo_HuongDanTheoThuongHieu_MacDinhKhongDoi()
    {
        // Không đổi PromptBuilder.TenTrungTam ở đây: các test Robo khác chạy song song đọc giá trị mặc định.
        Assert.Contains("trung tâm CodeDream.", PromptBuilder.HuongDan("vi")); // mặc định
        Assert.Contains("at CodeDream,", PromptBuilder.HuongDan("en"));
        var vi = PromptBuilder.HuongDanTheoTen("DeepCode", "vi");
        Assert.Contains("trung tâm DeepCode", vi);
        Assert.DoesNotContain("{{THUONG_HIEU}}", vi);
        Assert.DoesNotContain("CodeDream", vi);
        Assert.Contains("at DeepCode,", PromptBuilder.HuongDanTheoTen("DeepCode", "en"));
        Assert.DoesNotContain("{{THUONG_HIEU}}", PromptBuilder.HuongDanTheoTen("DeepCode", "en"));
    }

    [Fact]
    public async Task BoQuaMucHocCode_HocSinhHocMoiChuong_KhongHoiQldt()
    {
        var qldt = new QldtGia();
        qldt.HocSinh[QuyenMucTests.An.UserId] = new(QuyenMucTests.An.HocVienId!.Value, "Nguyễn An", [], ["newbie-c1"]);
        var q = new QuyenMuc(qldt, TimeProvider.System, NullLogger<QuyenMuc>.Instance, null, boQuaMucHocCode: true);
        Assert.Null(await q.MucDuocHocAsync(QuyenMucTests.An));
        Assert.Equal(0, qldt.SoLanHoiHocSinh);
        // Web CodeDream (mặc định) vẫn giới hạn theo QLĐT.
        var cu = new QuyenMuc(qldt, TimeProvider.System, NullLogger<QuyenMuc>.Instance);
        Assert.Equal(["newbie-c1"], await cu.MucDuocHocAsync(QuyenMucTests.An));
    }
}

/// <summary>Kho bài web DeepCode: 24 buổi, số bài 1..N liên tục theo danh sách mới, mọi bài có test ẩn.</summary>
public class KhoBaiDeepCodeTests
{
    static readonly string ThuMuc = Path.Combine(TimGoc(), "src", "CodeDream.HocCode", "DataDeepCode");
    static readonly BaiHocStore Kho = BaiHocStore.TuThuMuc(ThuMuc);

    static string TimGoc()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return d!.FullName;
    }

    [Fact]
    public void Du24Buoi_SoBaiLienTuc()
    {
        var chuong = Kho.DanhSachChuong().ToList();
        Assert.Equal(24, chuong.Count);
        Assert.All(chuong, c => Assert.StartsWith("DeepCode · Buổi ", c.Ten));
        var so = Kho.DanhSach().Select(b => b.SoHienThi).ToList();
        Assert.Equal(Enumerable.Range(1, so.Count), so.Order());
        Assert.Equal(278, so.Count);
        // Thứ tự theo buổi: bài của buổi sau luôn có số lớn hơn.
        var theoBuoi = Kho.DanhSach().OrderBy(b => b.Chuong, StringComparer.Ordinal).ThenBy(b => b.ThuTu).Select(b => b.SoHienThi);
        Assert.Equal(Enumerable.Range(1, so.Count), theoBuoi);
    }

    [Fact]
    public void MoiBuoi_6BaiSachDungDau_MoiBaiCoTestAn()
    {
        foreach (var c in Kho.DanhSachChuong())
        {
            var bai = Kho.DanhSach().Where(b => b.Chuong == c.Id).OrderBy(b => b.ThuTu).ToList();
            Assert.All(bai.Take(6), b => Assert.Matches(@"^dc\d\d", b.Id));
            // Bài mới của sách: bộ test ẩn riêng (NguonBai/deepcode/sinh). Bài lấy từ kho DCCD: giữ test ẩn sẵn có.
            Assert.All(bai.Take(6), b => Assert.True(Kho.SoTestAn(b.Id) >= 10, $"{b.Id}: {Kho.SoTestAn(b.Id)} test ẩn"));
            Assert.All(bai, b => Assert.True(Kho.SoTestAn(b.Id) >= 1, $"{b.Id}: không có test ẩn"));
            Assert.All(bai, b => Assert.NotEmpty(Kho.Lay(b.Id)!.Tests));
        }
    }

    [Fact]
    public void KhongDungMaBaiCuCuaDccd()
    {
        Assert.All(Kho.DanhSach(), b => Assert.Matches(new Regex(@"^DC\d\d"), b.MaGoc ?? ""));
    }
}

public class TrangTheoThuongHieuTests
{
    /// <summary>Mọi trang HTML dùng chữ giữ chỗ, không ghi cứng tên thương hiệu nào (để hai nhánh merge không conflict vì tên).</summary>
    [Fact]
    public void TrangHtml_KhongGhiCungTenThuongHieu()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        var www = Path.Combine(d!.FullName, "src", "CodeDream.HocCode", "wwwroot");
        foreach (var f in Directory.GetFiles(www, "*.html", SearchOption.AllDirectories))
        {
            var t = File.ReadAllText(f);
            foreach (var ten in new[] { "CodeDream", "DeepCode", "DCCD" })
                Assert.False(Regex.IsMatch(t, $@"<title>[^<]*{ten}|chu-logo"">{ten}|<b>{ten}</b>"), $"{Path.GetFileName(f)} ghi cứng {ten}");
            Assert.Contains("{{THUONG_HIEU}}", t);
        }
    }

    [Fact]
    public void KhacCachVietHoa_DungChungMotBanTrongBoNho()
    {
        var thu = Directory.CreateTempSubdirectory();
        try
        {
            File.WriteAllText(Path.Combine(thu.FullName, "bai.html"), "<html><head><title>{{THUONG_HIEU}}</title></head></html>");
            using var web = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(thu.FullName);
            var trang = new TrangTheoThuongHieu(web, new ThuongHieuOptions { Ten = "DeepCode" });
            var a = trang.Lay("/bai.html");
            Assert.Contains("<title>DeepCode</title>", a);
            Assert.Null(trang.Lay("/../bai.html"));
            Assert.Null(trang.Lay("/khong-co.html"));
            Assert.Null(trang.Lay("/app.js"));
            var b = trang.Lay("/BAI.html");
            if (b is not null) Assert.Same(a, b); // hệ thống file không phân biệt hoa/thường: không thêm bản mới
        }
        finally { thu.Delete(true); }
    }
}
