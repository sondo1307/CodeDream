using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.Tests;

/// <summary>Số bài theo sách: Toán và Python đánh "Coding 1–254" liên tục qua các chương, không đánh lại từ 1.</summary>
public class SoThuTuSachTests
{
    static readonly BaiHocStore Kho = BaiHocStore.TuThuMuc(Path.Combine(TimThuMucApp(), "Data"));

    static string TimThuMucApp()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d!.FullName, "src", "CodeDream.HocCode");
    }

    [Theory]
    [InlineData("mpsohoc1", 1)]     // Coding 1. In sách
    [InlineData("mpdayso12", 44)]   // Coding 44. Dãy số #6
    [InlineData("mphinhhoc4", 48)]  // Coding 48. Hình thoi
    [InlineData("mpsimplify", 72)]  // Coding 72. Tối giản
    [InlineData("mptypech", 97)]    // Coding 97. Kiểm tra loại ký tự
    public void ToanVaPython_TheoSoCuaSach(string id, int so)
    {
        Assert.Equal(so, Kho.Lay(id)!.SoHienThi);
        Assert.Equal(so, Kho.DanhSach().Single(b => b.Id == id).SoHienThi);
    }

    [Fact]
    public void ToanVaPython_Du254Bai_KhongTrung()
    {
        var so = Kho.DanhSach().Where(b => b.Chuong?.StartsWith("tp-") == true).Select(b => b.SoHienThi).Order().ToList();
        Assert.Equal(Enumerable.Range(1, 254), so);
    }

    /// <summary>Mỗi nhóm (Newbie, Basic, SQL, Đề thi, Toán và Python) đánh số 1…N liên tục, không đánh lại từ 1 ở mỗi chương.</summary>
    [Theory]
    [InlineData("Newbie", 373)]
    [InlineData("Basic", 268)]
    [InlineData("SQL · Cơ sở dữ liệu", 187)]
    [InlineData("Toán và Python", 254)]
    [InlineData("Đề thi", 26)]
    public void MoiNhom_DanhSoLienTuc(string nhom, int tong)
    {
        var chuong = Kho.DanhSachChuong().Where(c => CodeDream.HocCode.LienKet.ChuongTichHop.NhomCua(c.Ten) == nhom).Select(c => c.Id).ToHashSet();
        var so = Kho.DanhSach().Where(b => b.Chuong is not null && chuong.Contains(b.Chuong)).Select(b => b.SoHienThi).Order().ToList();
        Assert.Equal(Enumerable.Range(1, tong), so);
    }

    [Fact]
    public void Newbie_Chuong2_NoiTiepChuong1()
    {
        var dau = Kho.DanhSach().Where(b => b.Chuong == "newbie-c2").MinBy(b => b.ThuTu)!;
        Assert.Equal(73, dau.SoHienThi);
    }
}
