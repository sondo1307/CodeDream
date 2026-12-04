using System.Security.Claims;
using System.Text.Json;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.SoanBai;
using Microsoft.AspNetCore.Http;

namespace CodeDream.HocCode.Tests;

/// <summary>Trang soạn bài: kéo thả thứ tự bài (cả sang chương khác), nhân bản bài.</summary>
public sealed class SapXepNhanBanBaiTests : IDisposable
{
    static readonly string[] NgonNgu = ["python", "cpp", "sql"];
    static readonly NguoiDungHienTai ThayCo = new(Guid.NewGuid(), "Cô Lan", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai HocSinh = new(Guid.NewGuid(), "Em An", VaiTroHocCode.HocSinh, Guid.NewGuid());

    readonly string _goc = Path.Combine(Path.GetTempPath(), "sap-xep-" + Guid.NewGuid().ToString("N"));
    string Data => Path.Combine(_goc, "Data");
    string DuLieu => Path.Combine(_goc, "du-lieu", "soan-bai");

    public SapXepNhanBanBaiTests()
    {
        TaoChuong("c1", 1, 10, ["a", "b", "c"]);
        TaoChuong("c2", 2, null, ["d"]);
        File.WriteAllText(Path.Combine(Data, "chuong", "c1", "test-an", "b.json"), """[ { "dauVao": "5", "mongDoi": "25" } ]""");
        Directory.CreateDirectory(Path.Combine(Data, "chuong", "c1", "goi-y"));
        File.WriteAllText(Path.Combine(Data, "chuong", "c1", "goi-y", "b.json"), """[ { "loai": "WA", "bac": 1, "noiDung": "Đọc lại đề." } ]""");
    }

    void TaoChuong(string id, int thuTu, int? soBaiDau, string[] bai)
    {
        var ch = Path.Combine(Data, "chuong", id);
        Directory.CreateDirectory(Path.Combine(ch, "bai"));
        Directory.CreateDirectory(Path.Combine(ch, "test-an"));
        File.WriteAllText(Path.Combine(ch, "chuong.json"), JsonSerializer.Serialize(new
        {
            id, ten = "Basic · Chương " + thuTu, thuTu, soBaiDau, nhomTuoi = "cap2",
            codeMau = new Dictionary<string, string> { ["python"] = $"# code {id}\n" }, khaiNiemChuaDay = Array.Empty<string>(), bacGoiYToiDa = 3,
        }, JsonSerializerOptions.Web));
        foreach (var (b, i) in bai.Select((b, i) => (b, i + 1)))
            File.WriteAllText(Path.Combine(ch, "bai", b + ".json"), JsonSerializer.Serialize(new
            {
                id = b, tieuDe = "Bài " + b.ToUpperInvariant(), moTaNgan = "", nhomTuoi = "", deBai = "Đề " + b, codeMau = new { },
                tests = new[] { new { dauVao = "1", mongDoi = "1" } }, bacGoiYToiDa = 0, khaiNiemChuaDay = Array.Empty<string>(),
                thuTu = i, doKho = 1, soSanh = "token",
            }, JsonSerializerOptions.Web));
    }

    public void Dispose()
    {
        try { Directory.Delete(_goc, true); } catch (IOException) { }
    }

    SoanBaiStore TaoStore() => new(BaiHocStore.TuThuMuc(Data), DuLieu);

    static List<string> ThuTu(SoanBaiStore s, string chuong) =>
        s.Kho.DanhSach().Where(b => b.Chuong == chuong).Select(b => b.Id).ToList();

    static int Ma(IResult r) => Assert.IsAssignableFrom<IStatusCodeHttpResult>(r).StatusCode ?? 200;

    [Fact]
    public void SapXep_TrongChuong_DoiSoHienThi_GiuSauKhiKhoiDongLai()
    {
        var s = TaoStore();
        s.SapXep([new("c1", ["c", "a", "b"])], ThayCo);

        Assert.Equal(["c", "a", "b"], ThuTu(s, "c1"));
        Assert.Equal(1, s.Kho.Lay("c")!.ThuTu);
        Assert.Equal(10, s.Kho.Lay("c")!.SoHienThi);           // chương đánh số từ 10
        Assert.Equal(12, s.Kho.DanhSach().Single(b => b.Id == "b").SoHienThi);
        Assert.Equal(1, s.Kho.LayTho("c")!.ThuTu);              // trang soạn thấy đúng thứ tự mới
        Assert.Empty(Directory.GetFiles(DuLieu, "*.tmp"));

        var lai = TaoStore();                                     // khởi động lại
        Assert.Equal(["c", "a", "b"], ThuTu(lai, "c1"));
        Assert.Empty(lai.TatCa());                                // _thu-tu.json không bị đọc như bản soạn
    }

    [Fact]
    public void SapXep_SangChuongKhac_GhepCodeMauChuongMoi()
    {
        var s = TaoStore();
        s.SapXep([new("c1", ["b", "c"]), new("c2", ["d", "a"])], ThayCo);

        var a = s.Kho.Lay("a")!;
        Assert.Equal("c2", a.Chuong);
        Assert.Equal(2, a.ThuTu);
        Assert.Equal("# code c2\n", a.CodeMau["python"]);
        Assert.Equal(["d", "a"], ThuTu(s, "c2"));
        Assert.Equal(2, s.Kho.DanhSachChuong().Single(c => c.Id == "c1").SoBai);
        Assert.Equal(2, s.Kho.DanhSachChuong().Single(c => c.Id == "c2").SoBai);
        Assert.Equal("c2", s.Kho.LayTho("a")!.Chuong);
        Assert.Equal("c1", s.Kho.ChuongTrongKho("a"));
        Assert.Equal("c2", TaoStore().Kho.Lay("a")!.Chuong);
    }

    [Theory]
    [InlineData("a,b")]                  // thiếu bài
    [InlineData("a,b,c,x")]        // bài lạ
    [InlineData("a,a,b,c")]        // trùng
    [InlineData("a,b,d")]             // bài của chương không gửi
    public void SapXep_KhongPhaiHoanVi_409(string bai)
    {
        var s = TaoStore();
        var e = Assert.Throws<LoiSoanBai>(() => s.SapXep([new("c1", [.. bai.Split(',')])], ThayCo));
        Assert.Equal(409, e.Status);
        Assert.Equal(["a", "b", "c"], ThuTu(s, "c1"));
    }

    [Fact]
    public void SapXep_ChuongLaHoacTrung_BiTuChoi()
    {
        var s = TaoStore();
        Assert.Equal(404, Assert.Throws<LoiSoanBai>(() => s.SapXep([new("khong-co", [])], ThayCo)).Status);
        Assert.Equal(400, Assert.Throws<LoiSoanBai>(() => s.SapXep([new("c1", ["a", "b", "c"]), new("c1", [])], ThayCo)).Status);
        Assert.Equal(400, Assert.Throws<LoiSoanBai>(() => s.SapXep([], ThayCo)).Status);
    }

    [Fact]
    public void LuuBai_SauKhiKeoTha_DoiThuTuTrenForm_ThiDoiViTri()
    {
        var s = TaoStore();
        s.SapXep([new("c1", ["c", "a", "b"])], ThayCo);
        var tho = s.Kho.LayTho("a")!;
        Assert.Equal(2, tho.ThuTu);
        s.Luu(YeuCau("a", tho.ThuTu), ThayCo, false, NgonNgu);
        Assert.Equal(["c", "a", "b"], ThuTu(s, "c1"));            // lưu với thứ tự đang thấy: giữ nguyên
        s.Luu(YeuCau("a", 9, phienBan: 1), ThayCo, false, NgonNgu);
        Assert.Equal(3, s.Kho.Lay("a")!.ThuTu);                    // sửa ô thứ tự trên form: có hiệu lực (quá cuối thì về cuối)
        Assert.Equal(["c", "b", "a"], ThuTu(s, "c1"));
        Assert.Equal([1, 2, 3], s.Kho.DanhSach().Where(b => b.Chuong == "c1").Select(b => b.ThuTu));
    }

    [Fact]
    public void LuuBai_DoiThuTuTrenForm_DanhSoLaiKhongTrung()
    {
        var s = TaoStore();
        s.SapXep([new("c1", ["c", "a", "b"])], ThayCo);
        s.Luu(YeuCau("b", 1), ThayCo, false, NgonNgu);              // b từ vị trí 3 lên 1
        Assert.Equal(["b", "c", "a"], ThuTu(s, "c1"));
        Assert.Equal([10, 11, 12], s.Kho.DanhSach().Where(b => b.Chuong == "c1").Select(b => b.SoHienThi));
        Assert.Equal(["b", "c", "a"], ThuTu(TaoStore(), "c1"));
    }

    [Fact]
    public void XoaBanSao_ChuongDanhSoLai_KhongHoSo()
    {
        var s = TaoStore();
        s.NhanBan("a", ThayCo);
        Assert.Equal(4, s.Kho.Lay("c")!.ThuTu);
        s.Bo("a-ban-sao", ThayCo);
        Assert.Equal(3, s.Kho.Lay("c")!.ThuTu);
        Assert.Equal(12, s.Kho.Lay("c")!.SoHienThi);
    }

    [Fact]
    public void SoHienThi_LienTucCaKhoa_KhiChuyenBaiSangChuongKhac()
    {
        TaoChuong("c3", 3, 13, ["e", "f"]);                          // nối tiếp c1 (10 + 3 bài)
        TaoChuong("c4", 4, 50, ["g"]);                               // cố ý cách số: giữ nguyên
        var s = TaoStore();
        Assert.Equal(13, s.Kho.Lay("e")!.SoHienThi);

        s.SapXep([new("c1", ["b", "c"]), new("c3", ["a", "e", "f"])], ThayCo);
        Assert.Equal([10, 11], s.Kho.DanhSach().Where(b => b.Chuong == "c1").Select(b => b.SoHienThi));
        Assert.Equal([12, 13, 14], s.Kho.DanhSach().Where(b => b.Chuong == "c3").Select(b => b.SoHienThi));
        Assert.Equal(14, s.Kho.Lay("f")!.SoHienThi);
        Assert.Equal(12, s.Kho.SoBaiDau("c3"));
        Assert.Equal(50, s.Kho.Lay("g")!.SoHienThi);

        s.NhanBan("b", ThayCo);                                     // thêm bài ở c1: c3 lùi số theo
        Assert.Equal(13, s.Kho.Lay("a")!.SoHienThi);
        Assert.Equal(15, s.Kho.Lay("f")!.SoHienThi);
    }

    static YeuCauLuuBai YeuCau(string id, int thuTu, int? phienBan = null) =>
        new(id, "c1", "Bài sửa", "", "", "Đề sửa", null, [new("1", "1")], [], 0, [], [], thuTu, 1, null, "token", null, null, phienBan);

    [Fact]
    public void HocSinh_KhongSapXepKhongNhanBanDuoc()
    {
        var s = TaoStore();
        Assert.Equal(403, Assert.Throws<LoiSoanBai>(() => s.SapXep([new("c1", ["c", "b", "a"])], HocSinh)).Status);
        Assert.Equal(403, Assert.Throws<LoiSoanBai>(() => s.NhanBan("a", HocSinh)).Status);
        foreach (var u in new[] { HocSinh.ThanhPrincipal(), new ClaimsPrincipal(new ClaimsIdentity()) })
        {
            Assert.Equal(403, Ma(SoanBaiEndpoints.SapXep(new([new("c1", ["c", "b", "a"])]), u, s)));
            Assert.Equal(403, Ma(SoanBaiEndpoints.NhanBan("a", u, s)));
        }
        Assert.Equal(["a", "b", "c"], ThuTu(s, "c1"));
        Assert.Equal(4, s.Kho.DanhSach().Count);
        Assert.Equal(200, Ma(SoanBaiEndpoints.SapXep(new([new("c1", ["c", "b", "a"])]), ThayCo.ThanhPrincipal(), s)));
        Assert.Equal(["c", "b", "a"], ThuTu(s, "c1"));
    }

    [Fact]
    public void NhanBan_ChepDuNoiDung_NgaySauBaiGoc()
    {
        var s = TaoStore();
        var ban = s.NhanBan("b", ThayCo);

        Assert.Equal("b-ban-sao", ban.Bai.Id);
        Assert.True(ban.LaBaiMoi);
        Assert.Equal("nhan-ban", Assert.Single(ban.LichSu).HanhDong);
        Assert.Equal(["a", "b", "b-ban-sao", "c"], ThuTu(s, "c1"));
        var sao = s.Kho.Lay("b-ban-sao")!;
        Assert.Equal("Bài B (bản sao)", sao.TieuDe);
        Assert.Equal("Đề b", sao.DeBai);
        Assert.Equal(12, sao.SoHienThi);
        Assert.Equal(4, s.Kho.Lay("c")!.ThuTu);                    // bài sau lùi một
        Assert.Equal("25", Assert.Single(s.Kho.TestAn("b-ban-sao")).MongDoi);
        Assert.Equal("Đọc lại đề.", Assert.Single(sao.GoiYSoanSan!).NoiDung);
        Assert.Single(sao.Tests);
        Assert.Equal("Bài B", s.Kho.Lay("b")!.TieuDe);             // bài gốc không đổi

        Assert.Equal("b-ban-sao-2", s.NhanBan("b", ThayCo).Bai.Id);
        Assert.Equal(["a", "b", "b-ban-sao-2", "b-ban-sao", "c"], ThuTu(s, "c1"));

        var lai = TaoStore();
        Assert.Equal(["a", "b", "b-ban-sao-2", "b-ban-sao", "c"], ThuTu(lai, "c1"));
        Assert.Equal("25", Assert.Single(lai.Kho.TestAn("b-ban-sao")).MongDoi);
    }

    [Fact]
    public void NhanBan_RoiXoaBanSao_BoViTri_KhongDungLaiMa()
    {
        var s = TaoStore();
        s.NhanBan("a", ThayCo);
        Assert.True(s.Bo("a-ban-sao", ThayCo));
        Assert.False(s.Kho.ThuTuPhu.ContainsKey("a-ban-sao"));
        Assert.Equal(["a", "b", "c"], ThuTu(s, "c1"));
        Assert.Equal("a-ban-sao-2", s.NhanBan("a", ThayCo).Bai.Id);  // mã đã bỏ không dùng lại
    }

    [Fact]
    public void NhanBan_BaiKhongCo_404()
    {
        var s = TaoStore();
        Assert.Equal(404, Assert.Throws<LoiSoanBai>(() => s.NhanBan("khong-co", ThayCo)).Status);
        Assert.Equal(404, Ma(SoanBaiEndpoints.NhanBan("khong-co", ThayCo.ThanhPrincipal(), s)));
    }
}
