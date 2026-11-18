using CodeDream.HocCode.AI;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.Tests;

public class NhaCungCapTests
{
    static TroGiangOptions Goc() => new()
    {
        NhaCungCap = "gemini", ModelRe = "g-re", ModelVua = "g-vua", ModelManh = "g-manh", SoLanPhanTichMoiBai = 7,
    };

    [Fact]
    public void ChoBen_LayModelCuaBenDo_GiuCauHinhKhac()
    {
        var file = new ApiKeyFile();
        file.Claude.ModelVua = "claude-tu-file";
        var o = NhaCungCapHienTai.ChoBen(Goc(), "claude", file);

        Assert.Equal("claude", o.NhaCungCap);
        Assert.Equal("claude-haiku-5-5", o.ModelRe);
        Assert.Equal("claude-tu-file", o.ModelVua);
        Assert.Equal("claude-sonnet-5-5", o.ModelManh);
        Assert.Equal(7, o.SoLanPhanTichMoiBai);
        Assert.Equal("gemini", Goc().NhaCungCap); // bản gốc không bị đổi
    }

    [Fact]
    public void ChoBen_GiuOModelGhiKemNhaCungCap()
    {
        var goc = Goc();
        goc.ModelKiemTra = "gemini:g-kiem";
        goc.ModelManh = "g-manh";
        var o = NhaCungCapHienTai.ChoBen(goc, "claude", new ApiKeyFile());

        Assert.Equal("gemini:g-kiem", o.ModelKiemTra);
        Assert.Equal(("gemini", "g-kiem"), (o.ChonKiemTra().NhaCungCap, o.ChonKiemTra().Model));
        Assert.Equal("claude-sonnet-5-5", o.ModelManh);
    }

    [Fact]
    public void Doi_LuuLai_KhoiDongLaiVanGiu()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "ncc-" + Guid.NewGuid().ToString("N"));
        var file = Path.Combine(thuMuc, "nha-cung-cap.json");
        try
        {
            var a = new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file);
            Assert.Equal("gemini", a.Ten); // chưa chọn bao giờ: bên lúc khởi động
            Assert.Equal(["gemini", "claude"], a.DanhSach);
            Assert.False(a.Doi("groq"));
            Assert.True(a.Doi("claude"));
            Assert.Equal("claude-haiku-5-5", a.CauHinh.ModelVua);

            var b = new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file);
            Assert.Equal("claude", b.Ten);
        }
        finally { if (Directory.Exists(thuMuc)) Directory.Delete(thuMuc, true); }
    }

    [Fact]
    public void DaLuuBenHetKey_QuayVeBenLucKhoiDong()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "ncc-" + Guid.NewGuid().ToString("N"));
        var file = Path.Combine(thuMuc, "nha-cung-cap.json");
        try
        {
            Assert.True(new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file).Doi("claude"));
            Assert.Equal("gemini", new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file, coKey: t => t == "gemini").Ten);
            Assert.Equal("claude", new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file, coKey: _ => true).Ten);
        }
        finally { if (Directory.Exists(thuMuc)) Directory.Delete(thuMuc, true); }
    }

    [Fact]
    public void FileHong_DungBenLucKhoiDong()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "ncc-" + Guid.NewGuid().ToString("N"));
        var file = Path.Combine(thuMuc, "nha-cung-cap.json");
        try
        {
            Directory.CreateDirectory(thuMuc);
            File.WriteAllText(file, "{khong phai json");
            Assert.Equal("gemini", new NhaCungCapHienTai(Goc(), new ApiKeyFile(), file).Ten);
        }
        finally { Directory.Delete(thuMuc, true); }
    }

    [Fact]
    public async Task TroGiang_DoiNhaCungCap_CauSauGoiBenMoi()
    {
        var gemini = new ModelGia([string.Join(" ", Enumerable.Repeat("chữ", 3))]);
        var claude = new ModelGia([string.Join(" ", Enumerable.Repeat("từ", 3))]);
        var reg = new RegistryTheoTen(new() { ["gemini"] = gemini, ["claude"] = claude });
        var goc = Goc();
        goc.BoQuaKiemTraCauNganKhongCode = true;
        goc.DungGoiYSoanSan = false;
        var hienTai = new NhaCungCapHienTai(goc, new ApiKeyFile(), null);
        hienTai.Doi("claude");
        var svc = new TroGiangService(reg, Options.Create(goc), new BaiHocStore([TroGiangServiceTests.Bai]), new GoiYSoanSanStore([]),
            new PhienStore(TimeProvider.System), new ThongKeToken(), NullLogger<TroGiangService>.Instance, hienTai);

        await svc.HoiAsync(TroGiangServiceTests.Hoi(), "hv-doi", null);

        Assert.Empty(gemini.DaNhan);
        Assert.StartsWith("claude-", Assert.Single(claude.DaNhan).Model);
    }
}
