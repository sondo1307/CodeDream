using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class TienDoTests
{
    static readonly Guid An = Guid.NewGuid(), Binh = Guid.NewGuid();

    [Fact]
    public void TrangThai_ChuaLam_Sai_Dung()
    {
        var s = new BaiNopStore(null);
        s.Ghi(An, "pnio1", "python", "print(1)", "WA", 1, 5, 10);
        s.Ghi(An, "pnio2", "cpp", "x", "CE", 0, 5, 0);
        s.Ghi(An, "pnio2", "cpp", "y", "AC", 5, 5, 12);
        s.Ghi(An, "pnio2", "cpp", "z", "WA", 3, 5, 9);   // nộp sai sau khi đã đúng: vẫn tính hoàn thành

        var tt = s.TrangThai(An);
        Assert.Equal("sai", tt["pnio1"].TrangThai);
        Assert.Equal("dung", tt["pnio2"].TrangThai);
        Assert.Equal(3, tt["pnio2"].SoLanNop);
        Assert.Equal(5, tt["pnio2"].TotNhat);
        Assert.False(tt.ContainsKey("pnio3"));           // chưa làm
        Assert.Empty(s.TrangThai(Binh));                  // mỗi tài khoản một tiến độ riêng
    }

    [Fact]
    public void LichSu_MoiNhatTruoc_CoCode()
    {
        var gio = new GioThu(DateTimeOffset.Parse("2026-11-13T08:00:00Z"));
        var s = new BaiNopStore(null, gio);
        s.Ghi(An, "pnio1", "python", "lan 1", "WA", 0, 3, 5);
        gio.Them(TimeSpan.FromMinutes(1));
        s.Ghi(An, "pnio1", "python", "lan 2", "AC", 3, 3, 5);
        Assert.Equal(["lan 2", "lan 1"], s.LichSu(An, "pnio1").Select(n => n.Code));
        Assert.Empty(s.LichSu(Binh, "pnio1"));
    }

    [Fact]
    public void LuuRaFile_DocLaiSauKhiKhoiDongLai_BoQuaDongGhiDo()
    {
        var thuMuc = Directory.CreateTempSubdirectory("codedream-nop-").FullName;
        try
        {
            new BaiNopStore(thuMuc).Ghi(An, "pnio1", "python", "print(\"chào\")", "AC", 2, 2, 7);
            File.AppendAllText(Path.Combine(thuMuc, An.ToString("N") + ".jsonl"), "{\"id\":\"do-dang");  // mất điện giữa chừng

            var s = new BaiNopStore(thuMuc);
            var n = Assert.Single(s.LichSu(An, "pnio1"));
            Assert.Equal("print(\"chào\")", n.Code);
            Assert.Equal("dung", s.TrangThai(An)["pnio1"].TrangThai);

            // Ghi tiếp sau dòng hỏng: lần nộp mới không bị dính vào dòng đó.
            s.Ghi(An, "pnio2", "cpp", "int main(){}", "WA", 0, 2, 3);
            Assert.Single(new BaiNopStore(thuMuc).LichSu(An, "pnio2"));
        }
        finally { Directory.Delete(thuMuc, true); }
    }

    sealed class GioThu(DateTimeOffset bayGio) : TimeProvider
    {
        DateTimeOffset _bayGio = bayGio;
        public void Them(TimeSpan t) => _bayGio += t;
        public override DateTimeOffset GetUtcNow() => _bayGio;
    }
}
