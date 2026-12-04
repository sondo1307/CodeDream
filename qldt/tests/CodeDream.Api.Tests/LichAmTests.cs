using CodeDream.Shared;

namespace CodeDream.Api.Tests;

/// <summary>Đổi âm ↔ dương lịch Việt Nam (UTC+7) và danh sách ngày lễ trên lịch dạy.</summary>
public class LichAmTests
{
    [Theory]
    [InlineData(2024, 2, 10)]
    [InlineData(2025, 1, 29)]
    [InlineData(2026, 2, 17)]
    [InlineData(2027, 2, 6)]
    [InlineData(2028, 1, 26)]
    public void TetNguyenDan_DungNgay(int nam, int thang, int ngay)
    {
        var tet = new DateOnly(nam, thang, ngay);
        Assert.Equal(new NgayAm(1, 1, nam, false), LichAm.TuDuong(tet));
        Assert.Equal(tet, LichAm.TuAm(1, 1, nam));
    }

    [Fact]
    public void CacNgayAmQuenThuoc_2026()
    {
        Assert.Equal(new DateOnly(2026, 9, 25), LichAm.TuAm(15, 8, 2026)); // Trung thu
        Assert.Equal(new DateOnly(2026, 4, 26), LichAm.TuAm(10, 3, 2026)); // Giỗ Tổ
        Assert.Equal(new DateOnly(2026, 6, 19), LichAm.TuAm(5, 5, 2026)); // Đoan Ngọ
        Assert.Equal(new DateOnly(2026, 8, 27), LichAm.TuAm(15, 7, 2026)); // Vu Lan
        Assert.Equal(new NgayAm(15, 8, 2026, false), LichAm.TuDuong(new DateOnly(2026, 9, 25)));
    }

    [Fact]
    public void ThangNhuan_2025_LaThangSauNhuan()
    {
        // Năm Ất Tỵ 2025 nhuận tháng 6: 25/7/2025 là mùng 1 tháng 6 nhuận.
        Assert.Equal(new NgayAm(1, 6, 2025, true), LichAm.TuDuong(new DateOnly(2025, 7, 25)));
        Assert.Equal(new DateOnly(2025, 7, 25), LichAm.TuAm(1, 6, 2025, nhuan: true));
        Assert.Null(LichAm.TuAm(1, 5, 2025, nhuan: true));
        Assert.Null(LichAm.TuAm(1, 6, 2026, nhuan: true));
    }

    [Fact]
    public void DoiQuaLai_KhopVoiMoiNgay()
    {
        for (var d = new DateOnly(2020, 1, 1); d < new DateOnly(2031, 1, 1); d = d.AddDays(1))
        {
            var am = LichAm.TuDuong(d);
            Assert.InRange(am.Ngay, 1, 30);
            Assert.Equal(d, LichAm.TuAm(am.Ngay, am.Thang, am.Nam, am.Nhuan));
        }
    }

    [Fact]
    public void NgayLe_Tet2026_CoGiaoThuaVaMung1()
    {
        var giaoThua = NgayLeVn.Cua(new DateOnly(2026, 2, 16));
        Assert.Contains(giaoThua, l => l.Ten == "Giao thừa" && l.NghiLe);
        var mung1 = NgayLeVn.Cua(new DateOnly(2026, 2, 17));
        Assert.Contains(mung1, l => l.Ten.StartsWith("Tết Nguyên đán") && l.NghiLe);
        Assert.Contains(NgayLeVn.Cua(new DateOnly(2026, 2, 19)), l => l.Ten == "Tết Nguyên đán (mùng 3)");
        Assert.Empty(NgayLeVn.Cua(new DateOnly(2026, 2, 20)));
        Assert.Contains(NgayLeVn.Cua(new DateOnly(2026, 2, 10)), l => l.Ten.StartsWith("Ông Công"));
    }

    [Fact]
    public void NgayLe_PhanBietNghiLeVaKyNiem()
    {
        Assert.True(Assert.Single(NgayLeVn.Cua(new DateOnly(2026, 9, 2))).NghiLe);
        Assert.False(Assert.Single(NgayLeVn.Cua(new DateOnly(2026, 11, 20))).NghiLe);
        Assert.True(Assert.Single(NgayLeVn.Cua(new DateOnly(2026, 4, 26))).NghiLe); // Giỗ Tổ
        Assert.False(Assert.Single(NgayLeVn.Cua(new DateOnly(2026, 9, 25))).NghiLe); // Trung thu
        Assert.Empty(NgayLeVn.Cua(new DateOnly(2026, 12, 2)));
    }

    [Fact]
    public void NgayLe_TrungNgay_NghiLeXepTruoc()
    {
        // Valentine 14/2/2021 trùng mùng 3 Tết Tân Sửu: Tết (nghỉ lễ) đứng trước.
        var ds = NgayLeVn.Cua(new DateOnly(2021, 2, 14));
        Assert.Equal(2, ds.Count);
        Assert.Equal("Tết Nguyên đán (mùng 3)", ds[0].Ten);
        Assert.Equal("Valentine", ds[1].Ten);

        var khoang = NgayLeVn.TrongKhoang(new DateOnly(2026, 2, 1), new DateOnly(2026, 3, 1));
        Assert.Equal(new DateOnly(2026, 2, 10), khoang.Keys.Order().First()); // Ông Công Ông Táo
        Assert.All(khoang.Values, v => Assert.NotEmpty(v));
    }
}
