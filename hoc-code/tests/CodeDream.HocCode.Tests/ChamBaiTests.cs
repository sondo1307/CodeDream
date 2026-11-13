using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.Tests;

public class ChamBaiTests
{
    [Theory]
    [InlineData("60\n", "60", "token", true)]
    [InlineData("1 2\n3", "1  2 3\n\n", "token", true)]         // khoảng trắng, xuống dòng thừa không tính
    [InlineData("60", "61", "token", false)]
    [InlineData("60 1", "60", "token", false)]
    [InlineData("3.1400000001", "3.14", "so-thuc", true)]
    [InlineData("3.15", "3.14", "so-thuc", false)]
    [InlineData("3.1400000001", "3.14", "token", false)]
    [InlineData("-0.00", "0.00", "so-thuc", true)]
    [InlineData("abc", "3.14", "so-thuc", false)]
    [InlineData("  *\n ***\n", "  *  \n ***", "dong", true)]   // bỏ khoảng trắng cuối dòng, dòng trống cuối
    [InlineData("*\n***", "  *\n ***", "dong", false)]         // khoảng trắng đầu dòng có nghĩa
    [InlineData("*\n***", "  *\n ***", "token", true)]
    public void Khop(string ra, string mong, string soSanh, bool ketQua) => Assert.Equal(ketQua, ChamBai.Khop(ra, mong, soSanh));

    static string DuLieu() =>
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "CodeDream.HocCode", "Data");

    [Fact]
    public void DocChuong_TestAnKhongNamTrongBai()
    {
        var s = BaiHocStore.TuThuMuc(DuLieu());
        var ch = Assert.Single(s.DanhSachChuong(), c => c.Id == "newbie-c1");
        Assert.Equal(72, ch.SoBai);
        var b = s.Lay("pnio1")!;
        Assert.Equal("PNIO1", b.MaGoc);
        Assert.NotEmpty(b.CodeMau);                 // lấy code mẫu chung của chương
        Assert.NotEmpty(s.TestAn("pnio1"));
        Assert.DoesNotContain(b.Tests, t => s.TestAn("pnio1").Any(a => a.DauVao.Trim() == t.DauVao.Trim()));
        Assert.Null(s.Lay("loi-chao"));             // bài làm quen chỉ dùng cho bộ kiểm thử Robo, không lên web
    }
}
