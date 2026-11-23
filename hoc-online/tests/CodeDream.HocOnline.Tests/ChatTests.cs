using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.Tests;

public class ChatTests
{
    static readonly NguoiDung Hs1 = new(Guid.NewGuid(), "An", VaiTro.HocSinh, Guid.NewGuid());
    static readonly NguoiDung Hs2 = new(Guid.NewGuid(), "Bình", VaiTro.HocSinh, Guid.NewGuid());
    static readonly NguoiDung Gv = new(Guid.NewGuid(), "Cô Lan", VaiTro.ThayCo, null);
    static readonly NguoiDung Gv2 = new(Guid.NewGuid(), "Thầy Minh", VaiTro.QuanTri, null);
    static readonly DateTimeOffset Luc = DateTimeOffset.UnixEpoch.AddYears(56);

    static string? Ten(string d) => d == Hs1.DanhTinh ? Hs1.HoTen : d == Hs2.DanhTinh ? Hs2.HoTen : null;
    static TinNhan Gui(NguoiDung nd, string cheDo, string noiDung, string? toi = null) =>
        LuatChat.Tao(nd, cheDo, new YeuCauChat(noiDung, toi), Ten, Luc);

    [Fact]
    public void Hoc_sinh_gui_theo_che_do_va_bo_qua_toi()
    {
        var t = Gui(Hs1, CheDoChat.CaLop, "  chào cả lớp ", toi: Hs2.DanhTinh);
        Assert.Equal("ca-lop", t.Pham);
        Assert.Null(t.Toi);
        Assert.Equal("chào cả lớp", t.NoiDung);
        Assert.Equal(new NguoiGuiTin(Hs1.DanhTinh, "An", "hoc-sinh"), t.Tu);

        var r = Gui(Hs1, CheDoChat.ChiGv, "em hỏi", toi: Hs2.DanhTinh);
        Assert.Equal("rieng", r.Pham);
        Assert.Null(r.Toi);

        Assert.Equal(403, Assert.Throws<LoiApi>(() => Gui(Hs1, CheDoChat.Tat, "x")).Status);
    }

    [Fact]
    public void Nguoi_day_gui_ca_lop_hoac_rieng_mot_hoc_sinh_ke_ca_khi_tat_chat()
    {
        var c = Gui(Gv, CheDoChat.Tat, "Cả lớp chú ý");
        Assert.Equal("ca-lop", c.Pham);
        var r = Gui(Gv, CheDoChat.Tat, "Em An bật mic", Hs1.DanhTinh);
        Assert.Equal("rieng", r.Pham);
        Assert.Equal(new NguoiNhanTin(Hs1.DanhTinh, "An"), r.Toi);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => Gui(Gv, CheDoChat.CaLop, "x", "hv-khongco")).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => Gui(Gv, CheDoChat.CaLop, "x", Gv2.DanhTinh)).Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Tin_trong_bi_tu_choi(string s) => Assert.Equal(400, Assert.Throws<LoiApi>(() => Gui(Hs1, CheDoChat.CaLop, s)).Status);

    [Fact]
    public void Tin_1000_ky_tu_duoc_1001_khong()
    {
        Gui(Hs1, CheDoChat.CaLop, new string('a', 1000));
        Assert.Equal(400, Assert.Throws<LoiApi>(() => Gui(Hs1, CheDoChat.CaLop, new string('a', 1001))).Status);
    }

    [Fact]
    public void Ai_xem_duoc_tin_nao()
    {
        var caLop = Gui(Hs1, CheDoChat.CaLop, "a");
        var hsRieng = Gui(Hs1, CheDoChat.ChiGv, "b");
        var gvRieng = Gui(Gv, CheDoChat.CaLop, "c", Hs2.DanhTinh);

        Assert.True(LuatChat.XemDuoc(caLop, Hs2.DanhTinh, false));
        // Tin riêng của học sinh: người gửi + mọi người dạy.
        Assert.True(LuatChat.XemDuoc(hsRieng, Hs1.DanhTinh, false));
        Assert.True(LuatChat.XemDuoc(hsRieng, Gv.DanhTinh, true));
        Assert.True(LuatChat.XemDuoc(hsRieng, Gv2.DanhTinh, true));
        Assert.False(LuatChat.XemDuoc(hsRieng, Hs2.DanhTinh, false));
        // Tin riêng của người dạy: người dạy + học sinh nhận.
        Assert.True(LuatChat.XemDuoc(gvRieng, Hs2.DanhTinh, false));
        Assert.True(LuatChat.XemDuoc(gvRieng, Gv.DanhTinh, true));
        Assert.False(LuatChat.XemDuoc(gvRieng, Hs1.DanhTinh, false));
    }

    [Fact]
    public void Nguoi_nhan_qua_livekit()
    {
        string[] nguoiDay = [Gv.DanhTinh, Gv2.DanhTinh];
        Assert.Null(LuatChat.NguoiNhan(Gui(Hs1, CheDoChat.CaLop, "a"), nguoiDay));
        Assert.Equal(new HashSet<string>([Gv.DanhTinh, Gv2.DanhTinh, Hs1.DanhTinh]),
            LuatChat.NguoiNhan(Gui(Hs1, CheDoChat.ChiGv, "b"), nguoiDay)!.ToHashSet());
        Assert.Equal(new HashSet<string>([Gv.DanhTinh, Gv2.DanhTinh, Hs2.DanhTinh]),
            LuatChat.NguoiNhan(Gui(Gv, CheDoChat.CaLop, "c", Hs2.DanhTinh), nguoiDay)!.ToHashSet());
    }

    [Fact]
    public void Lich_su_loc_theo_nguoi_xem_toi_da_300_va_doc_lai_tu_file()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(Luc);
        var kho = new KhoChat(tam.DuongDan, gio);
        var lop = Guid.NewGuid();
        for (var i = 0; i < 350; i++) kho.Them(lop, Gui(Hs1, CheDoChat.CaLop, "tin " + i));
        kho.Them(lop, Gui(Hs1, CheDoChat.ChiGv, "riêng"));

        var cuaHs2 = kho.LichSu(lop, Hs2.DanhTinh, false);
        Assert.Equal(300, cuaHs2.Count);
        Assert.Equal("tin 349", cuaHs2[^1].NoiDung);
        Assert.Equal("tin 50", cuaHs2[0].NoiDung);
        Assert.Equal("riêng", kho.LichSu(lop, Gv.DanhTinh, true)[^1].NoiDung);
        Assert.Equal("riêng", kho.LichSu(lop, Hs1.DanhTinh, false)[^1].NoiDung);

        var file = Assert.Single(Directory.GetFiles(Path.Combine(tam.DuongDan, lop.ToString())));
        Assert.EndsWith("2026-01-01.jsonl", file);
        var moi = new KhoChat(tam.DuongDan, gio); // khởi động lại máy chủ
        Assert.Equal(cuaHs2, moi.LichSu(lop, Hs2.DanhTinh, false));
    }

    [Fact]
    public void Gioi_han_10_tin_10_giay()
    {
        var gio = new GioCoDinh(Luc);
        var g = new GioiHanChat(gio);
        for (var i = 0; i < 10; i++) Assert.True(g.Thu("hv-1"));
        Assert.False(g.Thu("hv-1"));
        Assert.True(g.Thu("hv-2"));
        gio.Luc = gio.Luc.AddSeconds(10);
        Assert.True(g.Thu("hv-1"));
    }
}
