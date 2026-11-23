using CodeDream.HocOnline.DangNhap;

namespace CodeDream.HocOnline.Tests;

public class GioiHanDangNhapTests
{
    static GioCoDinh Gio() => new(DateTimeOffset.UnixEpoch.AddYears(56));

    [Fact]
    public void Sai_10_lan_mot_tai_khoan_trong_10_phut_thi_chan_tai_khoan_do()
    {
        var gio = Gio();
        var g = new GioiHanDangNhapSai(gio);
        for (var i = 0; i < 10; i++) Assert.True(g.GiuCho("1.2.3.4", "hs1"));
        Assert.True(g.BiChan("1.2.3.4", "hs1"));
        Assert.False(g.GiuCho("9.9.9.9", " HS1 "));      // tài khoản chuẩn hoá (cắt khoảng trắng, chữ thường), IP khác vẫn bị chặn
        Assert.True(g.GiuCho("1.2.3.4", "hs2"));         // tài khoản khác cùng IP còn thử được
        gio.Luc = gio.Luc.AddMinutes(11);
        Assert.False(g.BiChan("1.2.3.4", "hs1"));
    }

    [Fact]
    public void Sai_nhieu_tai_khoan_tu_mot_IP_thi_chan_IP()
    {
        var g = new GioiHanDangNhapSai(Gio(), toiDaIp: 30);
        for (var i = 0; i < 30; i++) Assert.True(g.GiuCho("1.2.3.4", $"tk{i}"));
        Assert.False(g.GiuCho("1.2.3.4", "tk-moi"));
        Assert.True(g.GiuCho("5.6.7.8", "tk-moi"));
    }

    [Fact]
    public void Dang_nhap_dung_chi_xoa_dem_cua_tai_khoan_khong_xoa_cac_lan_sai_cua_IP()
    {
        var g = new GioiHanDangNhapSai(Gio(), toiDaIp: 5, toiDaTaiKhoan: 3);
        for (var i = 0; i < 4; i++) Assert.True(g.GiuCho("1.2.3.4", $"nan-nhan{i % 2}")); // 4 lần sai
        Assert.True(g.GiuCho("1.2.3.4", "ke-do"));
        g.Dung("1.2.3.4", "ke-do");                     // đăng nhập đúng tài khoản của mình: chỉ trả lại lượt vừa giữ
        Assert.True(g.GiuCho("1.2.3.4", "nan-nhan0"));  // lần sai thứ 5 của IP
        Assert.False(g.GiuCho("1.2.3.4", "nan-nhan1")); // IP đã hết lượt, không được làm mới nhờ đăng nhập đúng
    }

    [Fact]
    public void Dang_nhap_dung_xoa_dem_sai_cua_tai_khoan()
    {
        var g = new GioiHanDangNhapSai(Gio(), toiDaTaiKhoan: 3);
        Assert.True(g.GiuCho("1.2.3.4", "hs1"));
        Assert.True(g.GiuCho("1.2.3.4", "hs1"));
        Assert.True(g.GiuCho("1.2.3.4", "hs1"));
        g.Dung("1.2.3.4", "hs1");
        Assert.False(g.BiChan("1.2.3.4", "hs1"));
        for (var i = 0; i < 3; i++) Assert.True(g.GiuCho("1.2.3.4", "hs1"));
        Assert.False(g.GiuCho("1.2.3.4", "hs1"));
    }

    [Fact]
    public void QLDT_loi_thi_tra_lai_luot_da_giu()
    {
        var g = new GioiHanDangNhapSai(Gio(), toiDaIp: 2, toiDaTaiKhoan: 2);
        for (var i = 0; i < 5; i++)
        {
            Assert.True(g.GiuCho("1.2.3.4", "hs1"));
            g.TraLai("1.2.3.4", "hs1");
        }
        Assert.False(g.BiChan("1.2.3.4", "hs1"));
    }

    [Fact]
    public async Task Gui_song_song_khong_vuot_gioi_han()
    {
        var g = new GioiHanDangNhapSai(Gio(), toiDaIp: 1000, toiDaTaiKhoan: 10);
        var kq = await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => Task.Run(() => g.GiuCho("1.2.3.4", "hs1"))));
        Assert.Equal(10, kq.Count(x => x));
    }
}
