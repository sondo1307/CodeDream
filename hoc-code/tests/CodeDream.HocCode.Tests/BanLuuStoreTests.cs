using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class BanLuuStoreTests
{
    static readonly Guid U = Guid.NewGuid();

    [Fact]
    public void Luu_MoiNhatTruoc_GiuToiDa20Ban()
    {
        var st = new BanLuuStore(null);
        for (var i = 0; i < 25; i++) st.Luu(U, "b1", "python", $"print({i})", null);

        var ds = st.Lay(U, "b1").Ban;

        Assert.Equal(BanLuuStore.SoBanToiDa, ds.Count);
        Assert.Equal("print(24)", ds[0].Code);
        Assert.Empty(st.Lay(U, "b2").Ban);
    }

    [Fact]
    public void Xoa_VaDanhDau()
    {
        var st = new BanLuuStore(null);
        var b = st.Luu(U, "b1", "cpp", "int main(){}", "bản thử");
        st.DatDanhDau(U, "b1", true);
        st.DatDanhDau(U, "b3", true);
        st.DatDanhDau(U, "b3", false);

        Assert.True(st.Lay(U, "b1").DanhDau);
        Assert.Equal(["b1"], st.DanhDau(U));
        Assert.True(st.Xoa(U, "b1", b.Id));
        Assert.False(st.Xoa(U, "b1", b.Id));
        Assert.Empty(st.Lay(U, "b1").Ban);
    }

    [Fact]
    public void GhiXuongFile_MoLaiVanCon()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "ban-luu-" + Guid.NewGuid().ToString("N"));
        try
        {
            new BanLuuStore(thuMuc).Luu(U, "b1", "python", "x = 1", null);
            new BanLuuStore(thuMuc).DatDanhDau(U, "b1", true);

            var moLai = new BanLuuStore(thuMuc).Lay(U, "b1");

            Assert.True(moLai.DanhDau);
            Assert.Equal("x = 1", Assert.Single(moLai.Ban).Code);
        }
        finally { Directory.Delete(thuMuc, true); }
    }

    [Fact]
    public void CodeQuaDai_BaoLoi()
    {
        var st = new BanLuuStore(null);
        Assert.Throws<LoiHoiDap>(() => st.Luu(U, "b1", "python", new string('x', BanLuuStore.DoDaiCodeToiDa + 1), null));
    }
}
