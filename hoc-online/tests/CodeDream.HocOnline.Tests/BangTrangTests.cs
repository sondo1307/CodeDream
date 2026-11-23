using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.Tests;

public class BangTrangTests
{
    static readonly BangTrangOptions Mac = new();
    const string Gv = "gv-1", Hs = "hv-1", Hs2 = "hv-2";

    static YeuCauNet Net(string ma = "abcd1234", string loai = "but", string mau = "#e53935", int? co = 4, string? chu = null,
        params double[][] diem) => new(ma, loai, mau, co, diem.Length == 0 ? [[0.1, 0.2], [0.3, 0.4]] : [.. diem], chu);

    static int Ma(Action a) => Assert.Throws<LoiApi>(a).Status;

    [Fact]
    public void Kiem_du_lieu_net()
    {
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(ma: "ABC12345"), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(ma: "abc"), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(ma: new string('a', 25)), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(loai: "but-chi"), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(mau: "#123456"), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(mau: "red"), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(co: 0), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(co: 81), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(co: null), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(new YeuCauNet("abcd1234", "but", "#111111", 4, [], null), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(diem: [[0.1, 0.2, 0.3]]), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(diem: [.. Enumerable.Range(0, 301).Select(_ => new[] { 0.5, 0.5 })]), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(chu: "chữ"), false, Mac)));              // bút không có chữ
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(loai: "chu", chu: null, diem: [[0.1, 0.1]]), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(loai: "chu", chu: new string('x', 201), diem: [[0.1, 0.1]]), false, Mac)));
        Assert.Equal(400, Ma(() => LuatBang.Kiem(Net(loai: "chu", chu: "ab"), false, Mac)));  // chữ: đúng 1 điểm
        LuatBang.Kiem(Net(loai: "chu", chu: "<img src=x onerror=alert(1)>", diem: [[0.1, 0.1]]), false, Mac);
        LuatBang.Kiem(Net(loai: "tay", co: 80), false, Mac);
        LuatBang.Kiem(Net(mau: "#E53935"), false, Mac);
        LuatBang.Kiem(Net(diem: [.. Enumerable.Range(0, 300).Select(_ => new[] { 0.5, 0.5 })]), false, Mac);
    }

    [Fact]
    public void Hoc_sinh_chi_duoc_but_co_nho()
    {
        Assert.Equal(403, Ma(() => LuatBang.Kiem(Net(loai: "tay"), true, Mac)));
        Assert.Equal(403, Ma(() => LuatBang.Kiem(Net(loai: "chu", chu: "a", diem: [[0.1, 0.1]]), true, Mac)));
        Assert.Equal(403, Ma(() => LuatBang.Kiem(Net(co: 21), true, Mac)));
        LuatBang.Kiem(Net(co: 20), true, Mac);
    }

    [Fact]
    public void Kep_toa_do_va_lam_tron_4_chu_so_mau_chu_thuong()
    {
        var (diem, mau) = LuatBang.Kiem(Net(mau: "#1E88E5", diem: [[1.5, -0.2], [0.123456, 0.99996]]), false, Mac);
        Assert.Equal("#1e88e5", mau);
        Assert.Equal([1.0, 0.0], diem[0]);
        Assert.Equal([0.1235, 1.0], diem[1]);
        Assert.Equal(400, Ma(() => LuatBang.Kep(double.NaN)));
    }

    [Fact]
    public void Them_va_noi_net_tang_phien_ban()
    {
        var b = new BangTrang();
        var k1 = b.Them(Gv, false, Net(), Mac);
        Assert.Equal((1, 0), (k1.PhienBan, k1.TuDiem));
        var k2 = b.Them(Gv, false, Net(diem: [[0.5, 0.5], [0.6, 0.6], [0.7, 0.7]]), Mac);
        Assert.Equal((2, 2), (k2.PhienBan, k2.TuDiem));
        Assert.Equal(3, k2.NetMoi.Diem.Count); // chỉ phần điểm mới
        Assert.Equal(1, b.SoNet);
        Assert.Equal(5, b.TongDiem);
        // Cùng mã nhưng người khác: nét khác.
        b.Them(Hs, true, Net(), Mac);
        Assert.Equal(2, b.SoNet);
        // Nối mà đổi màu / cỡ / loại → 400.
        Assert.Equal(400, Ma(() => b.Them(Gv, false, Net(mau: "#111111"), Mac)));
        Assert.Equal(400, Ma(() => b.Them(Gv, false, Net(co: 8), Mac)));
        Assert.Equal(400, Ma(() => b.Them(Gv, false, Net(loai: "tay"), Mac)));
        b.Them(Gv, false, Net(ma: "chu00001", loai: "chu", chu: "Xin chào", diem: [[0.2, 0.2]]), Mac);
        Assert.Equal(400, Ma(() => b.Them(Gv, false, Net(ma: "chu00001", loai: "chu", chu: "nữa", diem: [[0.3, 0.3]]), Mac)));
        var (pb, net) = b.AnhChup();
        Assert.Equal(4, pb);
        Assert.Equal(["abcd1234", "abcd1234", "chu00001"], net.Select(n => n.Ma));
        Assert.Equal("Xin chào", net[2].Chu);
    }

    [Fact]
    public void Gioi_han_413()
    {
        var o = new BangTrangOptions { NetToiDa = 2, DiemToiDa = 10, DiemMotNetToiDa = 6, DiemMotLanGuiToiDa = 5 };
        var b = new BangTrang();
        double[][] Diem(int n) => [.. Enumerable.Range(0, n).Select(i => new[] { i / 10.0, 0.5 })];
        b.Them(Gv, false, Net(ma: "net00001", diem: Diem(4)), o);
        Assert.Equal(413, Ma(() => b.Them(Gv, false, Net(ma: "net00001", diem: Diem(3)), o))); // 7 > 6 điểm một nét
        b.Them(Gv, false, Net(ma: "net00001", diem: Diem(2)), o);
        b.Them(Gv, false, Net(ma: "net00002", diem: Diem(4)), o);
        Assert.Equal(413, Ma(() => b.Them(Gv, false, Net(ma: "net00003", diem: Diem(1)), o)));  // 3 > 2 nét
        Assert.Equal(413, Ma(() => b.Them(Gv, false, Net(ma: "net00002", diem: Diem(1)), o)));  // 11 > 10 điểm cả bảng
        Assert.Equal(10, b.TongDiem);
        Assert.Equal(3, b.PhienBan); // lần bị từ chối không tăng phiên bản
        b.Xoa(false);
        b.Them(Gv, false, Net(ma: "net00003", diem: Diem(5)), o);
    }

    [Fact]
    public void Hoan_tac_chi_net_moi_nhat_cua_minh_va_xoa_net_hoc_sinh()
    {
        var b = new BangTrang();
        b.Them(Hs, true, Net(ma: "hs000001"), Mac);
        b.Them(Gv, false, Net(ma: "gv000001"), Mac);
        b.Them(Hs, true, Net(ma: "hs000002"), Mac);
        b.Them(Hs2, true, Net(ma: "hs200001"), Mac);
        var pb = b.PhienBan;
        Assert.Equal((pb + 1, "hs000002"), b.HoanTac(Hs));
        Assert.Equal((pb + 2, "hs000001"), b.HoanTac(Hs));
        Assert.Equal((pb + 2, (string?)null), b.HoanTac(Hs)); // không còn nét: không đổi phiên bản
        Assert.Equal(["gv000001", "hs200001"], b.AnhChup().Net.Select(n => n.Ma));
        Assert.Equal(pb + 3, b.Xoa(chiHocSinh: true));
        Assert.Equal(["gv000001"], b.AnhChup().Net.Select(n => n.Ma));
        Assert.Equal(2, b.TongDiem);
        Assert.Equal(pb + 4, b.Xoa(chiHocSinh: false));
        Assert.Empty(b.AnhChup().Net);
        Assert.Equal(0, b.TongDiem);
    }

    [Fact]
    public void Gioi_han_tan_suat_8_moi_nguoi_40_moi_lop()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56));
        var kho = new KhoBang(tam.DuongDan, Mac, gio);
        var lop = Guid.NewGuid();
        for (var i = 0; i < 8; i++) Assert.True(kho.ThuGui(lop, "gv-1"));
        Assert.False(kho.ThuGui(lop, "gv-1"));
        for (var n = 2; n <= 6; n++)
            for (var i = 0; i < 8; i++) Assert.True(kho.ThuGui(lop, $"hv-{n}"));
        // 40 lần của học sinh (người dạy không tính vào phần của lớp): học sinh mới bị chặn.
        Assert.False(kho.ThuGui(lop, "hv-9"));
        Assert.True(kho.ThuGui(Guid.NewGuid(), "hv-9"));
        // Người dạy khác vẫn vẽ được dù học sinh đã dùng hết phần của lớp.
        Assert.True(kho.ThuGui(lop, "gv-2"));
        gio.Luc = gio.Luc.AddSeconds(1.1);
        Assert.True(kho.ThuGui(lop, "gv-1"));
    }

    [Fact]
    public void Luu_nap_lai_va_xoa_khi_ket_thuc()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56));
        var lop = Guid.NewGuid();
        var kho = new KhoBang(tam.DuongDan, Mac, gio);
        kho.Lay(lop).Them(Gv, false, Net(), Mac);
        kho.Lay(lop).Them(Hs, true, Net(ma: "hs000001", diem: [[0.25, 0.75]]), Mac);
        kho.GhiNgay(lop);
        Assert.True(File.Exists(Path.Combine(tam.DuongDan, lop.ToString("N") + ".json")));

        var nap = new KhoBang(tam.DuongDan, Mac, gio).Lay(lop);
        var (pb, net) = nap.AnhChup();
        Assert.Equal(2, pb);
        Assert.Equal([Gv, Hs], net.Select(n => n.Tu));
        Assert.Equal([0.25, 0.75], net[1].Diem[0]);
        Assert.Equal(3, nap.TongDiem);
        nap.Them(Gv, false, Net(diem: [[0.9, 0.9]]), Mac); // nối tiếp nét đã nạp
        Assert.Equal(3, nap.AnhChup().Net[0].Diem.Count);

        Assert.Equal(3, kho.XoaKhiKetThuc(lop));
        var sauKetThuc = new KhoBang(tam.DuongDan, Mac, gio).Lay(lop);
        Assert.Empty(sauKetThuc.AnhChup().Net);
        Assert.Equal(3, sauKetThuc.PhienBan); // phienBan vẫn tăng dần qua các buổi
    }
}
