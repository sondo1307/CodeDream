using CodeDream.HocCode.ChayCode;

namespace CodeDream.HocCode.Tests;

/// <summary>So bảng kết quả bài SQL (không cần MySQL).</summary>
public class SqlTests
{
    const string DapAn = "MaSach\tGia\nS01\t45000.00\nS02\t120000.00";

    [Theory]
    [InlineData("Ma\tGiaBan\nS01\t45000\nS02\t120000", true)]          // tên cột khác, số không có .00: vẫn đúng
    [InlineData("MaSach\tGia\nS02\t120000.00\nS01\t45000.00", true)]  // đảo thứ tự dòng: "bang" không xét thứ tự
    [InlineData("MaSach\tGia\nS01\t45000.00", false)]                 // thiếu dòng
    [InlineData("MaSach\nS01\nS02", false)]                           // thiếu cột
    [InlineData("MaSach\tGia\nS01\t45000.00\nS01\t45000.00", false)]  // trùng dòng không bù cho dòng thiếu
    [InlineData("Gia\tMaSach\n45000.00\tS01\n120000.00\tS02", false)] // sai thứ tự cột
    [InlineData("", false)]
    public void KhongThuTu(string ra, bool dung) => Assert.Equal(dung, ChamBai.Khop(ra, DapAn, "bang"));

    [Fact]
    public void CoThuTu_DaoDongLaSai()
    {
        Assert.True(ChamBai.Khop(DapAn + "\n", DapAn, "bang-thu-tu"));
        Assert.False(ChamBai.Khop("MaSach\tGia\nS02\t120000.00\nS01\t45000.00", DapAn, "bang-thu-tu"));
    }

    [Fact]
    public void BangRong_ChiCoTieuDe() => Assert.True(ChamBai.Khop("a\tb", "x\ty", "bang"));

    [Theory]
    [InlineData("45000.00", "45000")]
    [InlineData("2.5000", "2.5")]
    [InlineData("-0.00", "0")]
    [InlineData("007", "7")]
    [InlineData("NULL", "NULL")]
    [InlineData("10A1", "10A1")]
    [InlineData("2025-09-01", "2025-09-01")]
    public void ChuanHoaO(string vao, string ra) => Assert.Equal(ra, ChamBai.ChuanHoaO(vao));

    [Fact]
    public void DocDauVao_CoKiemTraNhieuDong()
    {
        var d = MaySql.DocDauVao("@csdl thuvien\n@kiemtra SELECT *\nFROM TheLoai\nORDER BY MaTL");
        Assert.Equal("thuvien", d.Csdl);
        Assert.Equal("SELECT *\nFROM TheLoai\nORDER BY MaTL", d.KiemTra);
        Assert.Null(MaySql.DocDauVao("@csdl cuahang_an1").KiemTra);
    }

    [Fact]
    public void CsdlAnKhongCongKhai()
    {
        Assert.True(MaySql.CongKhai("thuvien"));
        Assert.False(MaySql.CongKhai("thuvien_an2"));
    }
}
