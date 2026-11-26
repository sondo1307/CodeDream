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
    public void Ket_thuc_lop_xoa_het_chat_va_tin_toi_tre_bi_bo()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(Luc);
        var ketThuc = new HashSet<Guid>();
        var kho = new KhoChat(tam.DuongDan, gio, daKetThuc: ketThuc.Contains);
        var lop = Guid.NewGuid();
        Assert.True(kho.Them(lop, Gui(Hs1, CheDoChat.CaLop, "a")));
        kho.Them(lop, Gui(Gv, CheDoChat.CaLop, "b"));

        ketThuc.Add(lop);
        Assert.Equal(2, kho.XoaLop(lop));
        Assert.False(kho.Them(lop, Gui(Gv, CheDoChat.CaLop, "tới trễ")));   // gửi sau khi kết thúc: bỏ, không ghi file
        Assert.Empty(kho.LichSu(lop, Gv.DanhTinh, true));
        Assert.False(Directory.Exists(Path.Combine(tam.DuongDan, lop.ToString())));
        Assert.Empty(new KhoChat(tam.DuongDan, gio).LichSu(lop, Gv.DanhTinh, true)); // khởi động lại: không còn gì

        ketThuc.Remove(lop);                                                  // buổi sau mở lại: chat mới từ đầu
        kho.Them(lop, Gui(Gv, CheDoChat.CaLop, "buổi mới"));
        Assert.Equal("buổi mới", Assert.Single(kho.LichSu(lop, Gv.DanhTinh, true)).NoiDung);
    }

    [Fact]
    public void Buoi_khong_ket_thuc_dung_cach_khong_hien_lai_nhung_buoi_qua_nua_dem_van_giu()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(new DateTimeOffset(2026, 1, 1, 16, 30, 0, TimeSpan.Zero)); // 23:30 giờ VN
        TinNhan Tin(string nd) => LuatChat.Tao(Gv, CheDoChat.CaLop, new YeuCauChat(nd, null), Ten, gio.GetUtcNow());
        var dangMo = new HashSet<Guid>();
        var lop = Guid.NewGuid();
        var kho = new KhoChat(tam.DuongDan, gio, dangMo.Contains);
        dangMo.Add(lop);
        kho.Them(lop, Tin("trước nửa đêm"));
        gio.Luc = gio.Luc.AddMinutes(60);                                      // 00:30 hôm sau, lớp vẫn mở
        kho.Them(lop, Tin("sau nửa đêm"));
        Assert.Equal(0, kho.DonNgayCu());
        Assert.Equal(2, kho.LichSu(lop, Gv.DanhTinh, true).Count);
        Assert.Equal(2, Directory.GetFiles(Path.Combine(tam.DuongDan, lop.ToString())).Length); // 2 file theo ngày VN

        // Máy chủ khởi động lại giữa buổi (chưa có lớp nào đang mở): tin còn mới nên vẫn đọc lại đủ.
        Assert.Equal(2, new KhoChat(tam.DuongDan, gio).LichSu(lop, Gv.DanhTinh, true).Count);

        // Máy chủ tắt, buổi không kết thúc đúng cách: 7 giờ sau không đọc lại, file bị xoá.
        gio.Luc = gio.Luc.AddHours(7);
        Assert.Empty(new KhoChat(tam.DuongDan, gio).LichSu(lop, Gv.DanhTinh, true));
        Assert.False(Directory.Exists(Path.Combine(tam.DuongDan, lop.ToString())) &&
                     Directory.GetFiles(Path.Combine(tam.DuongDan, lop.ToString())).Length > 0);

        // Dọn định kỳ: lớp còn trong bộ nhớ nhưng không mở nữa → bỏ tin và file.
        dangMo.Remove(lop);
        var lop2 = Guid.NewGuid();
        kho.Them(lop2, Tin("x"));
        Assert.Equal(0, kho.DonNgayCu());                                      // còn mới
        gio.Luc = gio.Luc.AddHours(7);
        Assert.True(kho.DonNgayCu() >= 1);
        Assert.Empty(kho.LichSu(lop, Gv.DanhTinh, true));
        Assert.Empty(kho.LichSu(lop2, Gv.DanhTinh, true));
        Assert.False(Directory.Exists(Path.Combine(tam.DuongDan, lop2.ToString())));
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

    // ---------- (v6, mục 45) Tin Trợ lý AI chỉ người dạy thấy ----------

    static TinNhan TinAi(string noiDung = "Bé An — Nhìn ra chỗ khác hơn 1 phút") =>
        new("ai1", Luc.UtcDateTime, LuatChat.TroLyAi, noiDung, LuatChat.NguoiDay, null,
            [new CanhBaoTrongTin("20261125-140000-000-abcdef", Hs1.DanhTinh, "An", "nhin-ngoai", "Nhìn ra chỗ khác hơn 1 phút")]);

    [Fact]
    public void Tin_nguoi_day_hoc_sinh_khong_xem_duoc_ke_ca_trung_danh_tinh()
    {
        var t = TinAi();
        Assert.True(LuatChat.XemDuoc(t, Gv.DanhTinh, true));
        Assert.True(LuatChat.XemDuoc(t, Gv2.DanhTinh, true));
        Assert.False(LuatChat.XemDuoc(t, Hs1.DanhTinh, false));               // học sinh được nhắc trong tin
        Assert.False(LuatChat.XemDuoc(t, "tro-ly-ai", false));                // trùng danh tính người gửi
        Assert.False(LuatChat.XemDuoc(t with { Toi = new NguoiNhanTin(Hs2.DanhTinh, "Bình") }, Hs2.DanhTinh, false));
    }

    [Fact]
    public void Tin_nguoi_day_nguoi_nhan_livekit_chi_nguoi_day_khong_bao_gio_null()
    {
        var ds = LuatChat.NguoiNhan(TinAi(), [Gv.DanhTinh, Gv2.DanhTinh, Hs1.DanhTinh]);
        Assert.NotNull(ds);
        Assert.Equal(new HashSet<string>([Gv.DanhTinh, Gv2.DanhTinh]), ds.ToHashSet());   // không có người gửi, không có học sinh
        var rong = LuatChat.NguoiNhan(TinAi(), []);
        Assert.NotNull(rong);
        Assert.Empty(rong);                                                   // không có người dạy: không gửi cho ai (không phải cả phòng)
    }

    [Fact]
    public void Nguoi_dung_gui_khong_bao_gio_ra_pham_nguoi_day()
    {
        foreach (var nd in new[] { Hs1, Gv, Gv2 })
            foreach (var cheDo in new[] { CheDoChat.CaLop, CheDoChat.ChiGv })
                Assert.NotEqual(LuatChat.NguoiDay, Gui(nd, cheDo, "x").Pham);
    }

    [Fact]
    public void Lich_su_tin_ai_va_doc_lai_jsonl_cu_thieu_truong()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(Luc);
        var lop = Guid.NewGuid();
        // Dòng jsonl cũ (trước v6) không có canhBao.
        var dir = Directory.CreateDirectory(Path.Combine(tam.DuongDan, lop.ToString())).FullName;
        File.WriteAllText(Path.Combine(dir, "2026-01-01.jsonl"),
            """{"id":"a","luc":"2026-01-01T00:00:00Z","tu":{"danhTinh":"gv-1","ten":"Cô","vaiTro":"thay-co"},"noiDung":"chào","pham":"ca-lop","toi":null}""" + "\n");
        var kho = new KhoChat(tam.DuongDan, gio);
        var cu = Assert.Single(kho.LichSu(lop, Hs1.DanhTinh, false));
        Assert.Null(cu.CanhBao);
        kho.Them(lop, TinAi());
        Assert.Single(kho.LichSu(lop, Hs1.DanhTinh, false));                  // học sinh vẫn chỉ thấy tin cũ
        var gv = kho.LichSu(lop, Gv.DanhTinh, true);
        Assert.Equal(2, gv.Count);
        Assert.Equal("Bé An — Nhìn ra chỗ khác hơn 1 phút", gv[^1].NoiDung);
        var moi = new KhoChat(tam.DuongDan, gio);                             // khởi động lại: đọc lại cả canhBao
        var ai = moi.LichSu(lop, Gv.DanhTinh, true)[^1];
        Assert.Equal(LuatChat.NguoiDay, ai.Pham);
        Assert.Equal("nhin-ngoai", Assert.Single(ai.CanhBao!).Loai);
        Assert.Single(moi.LichSu(lop, Hs2.DanhTinh, false));
    }
}
