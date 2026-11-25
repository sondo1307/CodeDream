using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class DanhDauStoreTests
{
    static readonly Guid U = Guid.NewGuid();

    [Fact]
    public void DanhDau_BoDanhDau()
    {
        var st = new DanhDauStore(null);
        st.Dat(U, "b2", true);
        st.Dat(U, "b1", true);
        st.Dat(U, "b1", true);   // bấm lại không nhân đôi
        st.Dat(U, "b3", true);
        st.Dat(U, "b3", false);

        Assert.Equal(["b1", "b2"], st.Lay(U));
        Assert.True(st.CoDanhDau(U, "b1"));
        Assert.False(st.CoDanhDau(U, "b3"));
        Assert.Empty(st.Lay(Guid.NewGuid()));
    }

    [Fact]
    public void GhiXuongFile_MoLaiVanCon()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "danh-dau-" + Guid.NewGuid().ToString("N"));
        try
        {
            new DanhDauStore(thuMuc).Dat(U, "b1", true);
            new DanhDauStore(thuMuc).Dat(U, "b2", true);

            Assert.Equal(["b1", "b2"], new DanhDauStore(thuMuc).Lay(U));
        }
        finally { Directory.Delete(thuMuc, true); }
    }
}
