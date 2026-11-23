using System.Text.Json;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

public class DiemDanhTests
{
    static readonly TimeSpan Vn7 = TimeSpan.FromHours(7);
    static readonly DateTimeOffset S = new(2026, 11, 22, 19, 30, 0, Vn7);
    static readonly Guid Hv1 = Guid.Parse("30000000-0000-0000-0000-000000000001");
    static readonly Guid Hv2 = Guid.Parse("30000000-0000-0000-0000-000000000002");
    static readonly Guid Hv3 = Guid.Parse("30000000-0000-0000-0000-000000000003");

    static FileBuoi TaoFile() => new()
    {
        LopId = Guid.NewGuid(), BuoiId = Guid.NewGuid(), BatDau = S, KetThuc = S.AddMinutes(120), TuDongLuc = S.AddMinutes(150),
    };

    static KetQuaDiemDanhOnline KetQua(Guid buoi, params (Guid Hv, string YeuCau, string KetQua, string? LyDo)[] ds) =>
        new(buoi, [.. ds.Select(d => new KetQuaMucDiemDanh(d.Hv, d.YeuCau, d.KetQua, d.LyDo))], []);

    [Theory]
    [InlineData(-300, 0, "co_mat")]
    [InlineData(0, 0, "co_mat")]
    [InlineData(59, 0, "co_mat")]
    [InlineData(60, 1, "tre")]
    [InlineData(7 * 60 + 59, 7, "tre")]
    public void Phut_muon_va_trang_thai(int giay, int phut, string trangThai)
    {
        Assert.Equal(phut, LuatDiemDanh.PhutMuon(S.AddSeconds(giay), S));
        Assert.Equal(trangThai, LuatDiemDanh.TrangThaiVao(S.AddSeconds(giay), S, 0));
    }

    [Fact]
    public void Nguong_muon()
    {
        Assert.Equal("co_mat", LuatDiemDanh.TrangThaiVao(S.AddMinutes(5), S, 5));
        Assert.Equal("tre", LuatDiemDanh.TrangThaiVao(S.AddMinutes(6), S, 5));
        Assert.Equal("co_mat", LuatDiemDanh.TrangThaiVao(S.AddMinutes(1), S, 1.5));
        Assert.Equal("tre", LuatDiemDanh.TrangThaiVao(S.AddMinutes(2), S, 1.5));
    }

    [Fact]
    public void Giu_gio_vao_som_nhat_va_khong_som_hon_luc_mo_lop()
    {
        var d = new HocVienBuoi();
        Assert.True(LuatDiemDanh.GhiVao(d, S.AddMinutes(7)));
        Assert.True(d.CanGui);
        d.CanGui = false;
        Assert.False(LuatDiemDanh.GhiVao(d, S.AddMinutes(9))); // vào lại muộn hơn: không đổi
        Assert.False(LuatDiemDanh.GhiVao(d, S.AddMinutes(7)));
        Assert.False(d.CanGui);
        Assert.Equal(S.AddMinutes(7).UtcDateTime, d.VaoLuc);
        Assert.True(LuatDiemDanh.GhiVao(d, S.AddMinutes(3)));  // thấy sớm hơn (joined_at): lấy sớm nhất
        Assert.Equal(S.AddMinutes(3).UtcDateTime, d.VaoLuc);
        var m = S.AddMinutes(-15);
        Assert.Equal(m, LuatDiemDanh.GioVaoGhiNhan(S.AddHours(-3), m));
        Assert.Equal(S, LuatDiemDanh.GioVaoGhiNhan(S, m));
    }

    [Fact]
    public void Gui_dong_vao_lop_va_co_phep_roi_khong_gui_lai()
    {
        var f = TaoFile();
        var now = S.AddMinutes(8);
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S.AddMinutes(7).AddSeconds(30));
        LuatDiemDanh.GhiVao(f.Dong(Hv2), S.AddMinutes(-2));
        LuatDiemDanh.DatCoPhep(f, Hv3, true);
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var dongGui)!;
        Assert.False(yc.KetThuc);
        Assert.Equal(3, dongGui.Count);
        Assert.Equal([("tre", true), ("co_mat", true), ("co_phep", false)], yc.Items.Select(i => (i.TrangThai, i.GioVao is not null)));
        Assert.Equal(Vn7, yc.Items[0].GioVao!.Value.Offset);
        Assert.Equal(S.AddMinutes(7).AddSeconds(30), yc.Items[0].GioVao);

        LuatDiemDanh.ApKetQua(f, yc, dongGui, KetQua(f.BuoiId, (Hv1, "tre", "da_ghi", null), (Hv2, "co_mat", "da_ghi", null),
            (Hv3, "co_phep", "da_ghi", null)), now, 0);
        Assert.All(f.HocVien.Values, d => { Assert.False(d.CanGui); Assert.Equal("da-ghi", d.DongBo); });
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now, 0, false, out _));
        Assert.Equal("tre", f.Dong(Hv1).DaGui!.TrangThai);

        // Học sinh vào lại muộn hơn: không có gì để gửi.
        Assert.False(LuatDiemDanh.GhiVao(f.Dong(Hv1), S.AddMinutes(20)));
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now, 0, false, out _));
    }

    [Fact]
    public void Chot_gui_moi_em_da_vao_va_co_phep_kem_ket_thuc()
    {
        var f = TaoFile();
        var now = S.AddMinutes(130);
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S.AddMinutes(1));
        LuatDiemDanh.DatCoPhep(f, Hv3, true);
        foreach (var d in f.HocVien.Values) { d.CanGui = false; d.DongBo = "da-ghi"; }
        f.Dong(Hv3).DaGui = new DaGuiDiemDanh { TrangThai = "co_phep" };
        f.Chot.CanChot = true;
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var dongGui)!;
        Assert.True(yc.KetThuc);
        Assert.Empty(dongGui);
        Assert.Equal([(Hv1, "tre"), (Hv3, "co_phep")], yc.Items.Select(i => (i.HocVienId, i.TrangThai)));
        LuatDiemDanh.ApKetQua(f, yc, dongGui, KetQua(f.BuoiId, (Hv1, "tre", "giu_nguyen", "som_hon_da_co"),
            (Hv3, "co_phep", "giu_nguyen", null), (Hv2, "vang", "da_ghi", null)), now, 0);
        Assert.False(f.Chot.CanChot);
        Assert.Equal(now.UtcDateTime, f.Chot.ChotLuc);
        Assert.Null(f.TimDong(Hv2)); // QLĐT tự thêm vắng, máy chủ không có dòng của em đó
    }

    [Fact]
    public void Bo_co_phep_truoc_va_sau_khi_chot()
    {
        var f = TaoFile();
        var now = S.AddMinutes(30);
        LuatDiemDanh.DatCoPhep(f, Hv2, true);
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var g)!;
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv2, "co_phep", "da_ghi", null)), now, 0);

        // Bỏ tích trước khi chốt: gửi bo_co_phep, không ket_thuc.
        LuatDiemDanh.DatCoPhep(f, Hv2, false);
        yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out g)!;
        Assert.False(yc.KetThuc);
        Assert.Equal("bo_co_phep", Assert.Single(yc.Items).TrangThai);
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv2, "bo_co_phep", "da_xoa", null)), now, 0);
        Assert.Null(LuatDiemDanh.Muc(Hv2, f.Dong(Hv2), S, 0));
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now, 0, false, out _));

        // Tích lại, chốt, rồi bỏ tích sau khi chốt: bo_co_phep cùng ket_thuc (em lại thành vắng).
        LuatDiemDanh.DatCoPhep(f, Hv2, true);
        yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out g)!;
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv2, "co_phep", "da_ghi", null)), now, 0);
        f.Chot.CanChot = true;
        yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out g)!;
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv2, "co_phep", "giu_nguyen", null)), now, 0);
        Assert.NotNull(f.Chot.ChotLuc);
        LuatDiemDanh.DatCoPhep(f, Hv2, false);
        Assert.True(f.Chot.CanChot);
        yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out g)!;
        Assert.True(yc.KetThuc);
        Assert.Equal(("bo_co_phep", Hv2), (Assert.Single(yc.Items).TrangThai, Assert.Single(g)));
    }

    [Fact]
    public void Doi_trong_luc_cho_qldt_thi_van_con_phai_gui()
    {
        var f = TaoFile();
        var now = S.AddMinutes(30);
        LuatDiemDanh.DatCoPhep(f, Hv2, true);
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var g)!;
        LuatDiemDanh.DatCoPhep(f, Hv2, false); // thầy cô bỏ tích khi yêu cầu co_phep đang đi
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv2, "co_phep", "da_ghi", null)), now, 0);
        Assert.True(f.Dong(Hv2).CanGui);
        Assert.Equal("cho-ghi", f.Dong(Hv2).DongBo);
        Assert.Equal("bo_co_phep", Assert.Single(LuatDiemDanh.DungYeuCau(f, now, 0, false, out _)!.Items).TrangThai);
    }

    [Fact]
    public void Qldt_co_dong_do_nguoi_ghi_thi_giu_qldt_va_khong_thuoc_lop_thi_loi()
    {
        var f = TaoFile();
        var now = S.AddMinutes(5);
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S.AddMinutes(2));
        LuatDiemDanh.GhiVao(f.Dong(Hv2), S);
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var g)!;
        LuatDiemDanh.ApKetQua(f, yc, g, KetQua(f.BuoiId, (Hv1, "tre", "giu_nguyen", "nguoi_da_ghi"),
            (Hv2, "co_mat", "bo_qua", "khong_thuoc_lop")), now, 0);
        Assert.Equal("giu-qldt", f.Dong(Hv1).DongBo);
        Assert.False(f.Dong(Hv1).CanGui);
        Assert.Equal("loi", f.Dong(Hv2).DongBo);
        Assert.NotNull(f.Dong(Hv2).Loi);
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now, 0, false, out _));
    }

    [Fact]
    public void Hang_doi_thu_lai_5_15_60_roi_moi_120_giay()
    {
        Assert.Equal([5, 15, 60, 120, 120], new[] { 1, 2, 3, 4, 9 }.Select(i => (int)LuatDiemDanh.ThuLaiSau(i).TotalSeconds));
        var f = TaoFile();
        var now = S.AddMinutes(5);
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S);
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var g)!;
        LuatDiemDanh.ApLoi(f, yc, g, "QLĐT tắt", false, now);
        var d = f.Dong(Hv1);
        Assert.Equal(("cho-ghi", 1, true), (d.DongBo, d.LanThu, d.CanGui));
        Assert.Equal(now.AddSeconds(5).UtcDateTime, d.ThuLaiLuc);
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now.AddSeconds(4), 0, false, out _));    // chưa tới hạn
        Assert.NotNull(LuatDiemDanh.DungYeuCau(f, now.AddSeconds(4), 0, true, out _));  // "Ghi lại": gửi ngay
        yc = LuatDiemDanh.DungYeuCau(f, now.AddSeconds(5), 0, false, out g)!;
        LuatDiemDanh.ApLoi(f, yc, g, "QLĐT tắt", false, now.AddSeconds(5));
        Assert.Equal(now.AddSeconds(20).UtcDateTime, d.ThuLaiLuc);

        // Lỗi cố định (409): không thử lại, tới khi bấm "Ghi lại".
        yc = LuatDiemDanh.DungYeuCau(f, now.AddSeconds(20), 0, false, out g)!;
        LuatDiemDanh.ApLoi(f, yc, g, "Lớp này không học online", true, now.AddSeconds(20));
        Assert.Equal(("loi", "Lớp này không học online", false), (d.DongBo, d.Loi, d.CanGui));
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now.AddHours(1), 0, false, out _));
        LuatDiemDanh.GhiLai(f);
        Assert.Equal(("cho-ghi", null, true, 0), (d.DongBo, d.Loi, d.CanGui, d.LanThu));
        Assert.NotNull(LuatDiemDanh.DungYeuCau(f, now.AddHours(1), 0, false, out _));
    }

    [Fact]
    public void Chot_loi_tam_thu_lai_qua_han_48_gio_thi_thoi()
    {
        var f = TaoFile();
        f.Chot.CanChot = true;
        var now = f.TuDongLuc;
        var yc = LuatDiemDanh.DungYeuCau(f, now, 0, false, out var g)!;
        Assert.True(yc.KetThuc);
        Assert.Empty(yc.Items);
        LuatDiemDanh.ApLoi(f, yc, g, "QLĐT tắt", false, now);
        Assert.True(f.Chot.CanChot);
        Assert.Equal(1, f.Chot.LanThu);
        Assert.Null(LuatDiemDanh.DungYeuCau(f, now.AddSeconds(1), 0, false, out _));

        var muon = f.KetThuc + TimeSpan.FromHours(48) + TimeSpan.FromMinutes(1);
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S);
        yc = LuatDiemDanh.DungYeuCau(f, muon, 0, false, out g)!;
        LuatDiemDanh.ApLoi(f, yc, g, "QLĐT tắt", false, muon);
        Assert.Equal(LuatDiemDanh.HetHan, f.Dong(Hv1).Loi);
        Assert.Equal("loi", f.Dong(Hv1).DongBo);
        Assert.False(f.Chot.CanChot);
        Assert.Equal(LuatDiemDanh.HetHan, f.Chot.Loi);
    }

    [Fact]
    public void Dong_hien_tren_bang_diem_danh()
    {
        DongDiemDanh D(HocVienBuoi? d, QldtDong? q = null, bool daChot = false) =>
            LuatDiemDanh.Dong(Hv1, "An", d, q, daChot, false, S, 0);
        Assert.Equal("chua-vao", D(null).TrangThai);
        Assert.Equal("vang", D(null, daChot: true).TrangThai);
        Assert.Equal("vang", D(null, new QldtDong("vang", "Không vào lớp (lớp online)", true)).TrangThai);
        var coPhepQldt = D(null, new QldtDong("co_phep", "Mẹ xin nghỉ", false));
        Assert.Equal(("co-phep", "qldt", "giu-qldt"), (coPhepQldt.TrangThai, coPhepQldt.CoPhep, coPhepQldt.DongBo));
        var coPhepGv = D(new HocVienBuoi { CoPhepGv = true, DongBo = "da-ghi" });
        Assert.Equal(("co-phep", "gv", "da-ghi"), (coPhepGv.TrangThai, coPhepGv.CoPhep, coPhepGv.DongBo));
        var muon = D(new HocVienBuoi { VaoLuc = S.AddMinutes(7).UtcDateTime }, daChot: true);
        Assert.Equal(("muon", 7), (muon.TrangThai, muon.PhutMuon));
        Assert.Equal(DateTimeKind.Utc, muon.VaoLuc!.Value.Kind);
        Assert.Equal("hv-30000000000000000000000000000001", muon.DanhTinh);
        Assert.Equal("co-mat", D(new HocVienBuoi { VaoLuc = S.AddSeconds(30).UtcDateTime }).TrangThai);
        var json = JsonSerializer.Serialize(muon, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Contains("\"vaoLuc\":\"2026-11-22T12:37:00Z\"", json);
        Assert.Contains("\"phutMuon\":7", json);
    }

    [Fact]
    public void Luu_roi_nap_file_buoi_bo_file_cu()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(S.AddMinutes(10));
        var kho = new KhoBuoi(tam.DuongDan, gio);
        var lop = Guid.NewGuid();
        var moc = TinhLich.Moc(new BuoiQldt(Guid.NewGuid(), S, 120, S.AddMinutes(120), "theo_ke_hoach", null, true), new LichHocOptions());
        var f = kho.LayHoacTao(lop, moc);
        Assert.Same(f, kho.LayHoacTao(lop, moc));
        LuatDiemDanh.GhiVao(f.Dong(Hv1), S.AddMinutes(3));
        LuatDiemDanh.DatCoPhep(f, Hv2, true);
        f.GhiHinh.GvDaDung = true;
        f.KetThucLuc = gio.Luc.UtcDateTime;
        kho.Luu(f);
        var file = Path.Combine(tam.DuongDan, lop.ToString("N"), moc.Id.ToString("N") + ".json");
        var json = File.ReadAllText(file);
        Assert.Contains("\"batDau\": \"2026-11-22T19:30:00+07:00\"", json);
        Assert.Contains("\"vaoLuc\": \"2026-11-22T12:33:00Z\"", json);
        Assert.Contains(Hv1.ToString("N"), json);

        // File cũ hơn 30 ngày bị xoá; file có tuDongLuc quá 48 giờ không nạp.
        var cu = Path.Combine(tam.DuongDan, lop.ToString("N"), Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(cu, json);
        File.SetLastWriteTimeUtc(cu, gio.Luc.UtcDateTime.AddDays(-31));

        var nap = new KhoBuoi(tam.DuongDan, gio).Tim(lop, moc.Id)!;
        Assert.Equal(S.AddMinutes(3).UtcDateTime, nap.Dong(Hv1).VaoLuc);
        Assert.True(nap.Dong(Hv1).CanGui);
        Assert.True(nap.Dong(Hv2).CoPhepGv);
        Assert.True(nap.GhiHinh.GvDaDung);
        Assert.Equal(moc.D, nap.TuDongLuc);
        Assert.NotNull(nap.KetThucLuc);
        Assert.False(File.Exists(cu));

        gio.Luc = moc.D.AddHours(49);
        Assert.Null(new KhoBuoi(tam.DuongDan, gio).Tim(lop, moc.Id));
    }
}
