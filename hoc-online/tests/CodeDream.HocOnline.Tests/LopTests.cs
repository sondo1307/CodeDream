using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

public class LopTests
{
    static readonly Guid LopId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    static readonly HashSet<string> HocVien = ["hv-1", "hv-2", "hv-3", "hv-4"];
    static readonly DateTimeOffset Luc = new(2026, 11, 22, 12, 0, 0, TimeSpan.Zero);

    static YeuCauChiaNhom Yc(int? phut, params (string? Ten, string[] Hv)[] ds) =>
        new([.. ds.Select(d => new NhomGui(d.Ten, [.. d.Hv]))], phut);

    [Fact]
    public void Ten_phong()
    {
        Assert.Equal("lop-aaaaaaaa000000000000000000000001", TenPhong.Chinh(LopId));
        Assert.Equal("lop-aaaaaaaa000000000000000000000001-n2", TenPhong.Nhom(LopId, 2));
    }

    [Fact]
    public void Chia_nhom_hop_le_danh_so_dat_ten_mac_dinh_va_het_luc()
    {
        var n = ChiaNhomHopLe.Kiem(Yc(15, ("Đội A", ["hv-1", "hv-2"]), ("", ["hv-3"])), HocVien, Luc);
        Assert.Equal(new DateTime(2026, 11, 22, 12, 15, 0, DateTimeKind.Utc), n.HetLuc);
        Assert.Equal([1, 2], n.Ds.Select(x => x.So));
        Assert.Equal(["Đội A", "Nhóm 2"], n.Ds.Select(x => x.Ten));
        Assert.Null(ChiaNhomHopLe.Kiem(Yc(null, (null, []), (null, [])), HocVien, Luc).HetLuc);
        Assert.Null(ChiaNhomHopLe.Kiem(Yc(0, (null, []), (null, [])), HocVien, Luc).HetLuc);
    }

    [Fact]
    public void Chia_nhom_sai()
    {
        void Sai(YeuCauChiaNhom yc) => Assert.Equal(400, Assert.Throws<LoiApi>(() => ChiaNhomHopLe.Kiem(yc, HocVien, Luc)).Status);
        Sai(Yc(null, ("A", ["hv-1"])));                                           // 1 nhóm
        Sai(new YeuCauChiaNhom(null, null));
        Sai(new YeuCauChiaNhom([.. Enumerable.Range(0, 21).Select(_ => new NhomGui(null, []))], null));
        Sai(Yc(null, ("A", ["hv-1"]), ("B", ["hv-9"])));                          // không thuộc lớp
        Sai(Yc(null, ("A", ["hv-1"]), ("B", ["hv-1"])));                          // ở hai nhóm
        Sai(Yc(null, ("A", ["hv-1", "hv-1"]), ("B", [])));
        Sai(Yc(-1, ("A", []), ("B", [])));
        Sai(Yc(301, ("A", []), ("B", [])));
        Sai(Yc(null, (new string('x', 41), []), ("B", [])));
        ChiaNhomHopLe.Kiem(new YeuCauChiaNhom([.. Enumerable.Range(0, 20).Select(_ => new NhomGui(null, []))], 300), HocVien, Luc);
    }

    [Fact]
    public void Trang_thai_lop_xep_phong_va_biet_ai_can_chuyen_phong()
    {
        var l = new LopDangHoc(LopId);
        var chinh = TenPhong.Chinh(LopId);
        l.PhongHocVien["hv-1"] = chinh;
        l.PhongHocVien["hv-3"] = chinh;
        Assert.Equal((chinh, (int?)null), l.PhongCuaHocSinh("hv-1"));
        Assert.Empty(l.CanChuyenPhong());

        l.DatNhom(ChiaNhomHopLe.Kiem(Yc(null, ("A", ["hv-1", "hv-2"]), ("B", ["hv-4"])), HocVien, Luc));
        Assert.Equal((TenPhong.Nhom(LopId, 1), (int?)1), l.PhongCuaHocSinh("hv-1"));
        Assert.Equal((chinh, (int?)null), l.PhongCuaHocSinh("hv-3")); // không có trong nhóm nào: ở phòng chính
        Assert.Equal([chinh, TenPhong.Nhom(LopId, 1), TenPhong.Nhom(LopId, 2)], l.CacPhong());
        var can = l.CanChuyenPhong();
        Assert.Equal(["hv-1"], Assert.Single(can).Value);

        l.PhongHocVien["hv-1"] = TenPhong.Nhom(LopId, 1);
        var theHe = l.TheHeNhom;
        l.DatNhom(null);
        Assert.NotEqual(theHe, l.TheHeNhom);
        Assert.Equal([chinh], l.CacPhong());
        Assert.Equal(TenPhong.Nhom(LopId, 1), Assert.Single(l.CanChuyenPhong()).Key);
        Assert.Contains(TenPhong.Nhom(LopId, 2), l.PhongNhomDaDung);
    }

    [Fact]
    public void Metadata_phong_dung_hinh_dang_trong_thiet_ke()
    {
        var l = new LopDangHoc(LopId);
        Assert.Equal("""{"khoaMic":false,"cheDoChat":"ca-lop","ghiHinh":false,"nhom":null,"ghiTuDong":false,"buoi":null,"sapKetThuc":null,"bang":{"hien":false,"hocSinhVe":false},"trinhChieu":null,"ai":{"giamSat":false,"lamGame":false},"thietBi":{"cam":true,"manHinh":true,"hanhDong":"canh-bao","choGiay":60,"choDiDong":false}}""",
            l.Metadata());
        l.KhoaMic = true;
        l.EgressId = "EG_1";
        l.DatNhom(ChiaNhomHopLe.Kiem(Yc(30, ("A", ["hv-1"]), ("B", [])), HocVien, Luc));
        var m = JsonDocument.Parse(l.Metadata()).RootElement;
        Assert.True(m.GetProperty("khoaMic").GetBoolean());
        Assert.True(m.GetProperty("ghiHinh").GetBoolean());
        Assert.Equal("2026-11-22T12:30:00Z", m.GetProperty("nhom").GetProperty("hetLuc").GetString());
        var n1 = m.GetProperty("nhom").GetProperty("ds")[0];
        Assert.Equal(1, n1.GetProperty("so").GetInt32());
        Assert.Equal("A", n1.GetProperty("ten").GetString());
        Assert.Equal("hv-1", n1.GetProperty("hocVien")[0].GetString());
    }

    [Fact]
    public void Doc_danh_sach_nguoi_trong_phong_tim_mic()
    {
        var json = JsonDocument.Parse("""
            {"participants":[
              {"sid":"PA_1","identity":"hv-1","tracks":[
                {"sid":"TR_mic","type":"AUDIO","source":"MICROPHONE","muted":false},
                {"sid":"TR_cam","type":"VIDEO","source":"CAMERA","muted":false},
                {"sid":"TR_mic2","type":"AUDIO","source":"MICROPHONE","muted":true}]},
              {"sid":"PA_2","identity":"gv-1"}]}
            """).RootElement;
        var ds = QuanTriPhong.DocNguoi(json);
        Assert.Equal(["hv-1", "gv-1"], ds.Select(d => d.DanhTinh));
        Assert.Equal([("TR_mic", true, false), ("TR_cam", false, false), ("TR_mic2", true, true)],
            ds[0].Track.Select(t => (t.Sid, t.LaMic, t.TatTieng)));
        Assert.Empty(ds[1].Track);
    }

    [Theory]
    [InlineData("hv-abc-cam-20261122-113732-098.jpg", ".jpg", true)]
    [InlineData("20261122-190000.mp4", ".mp4", true)]
    [InlineData("../bi-mat.json", ".json", false)]
    [InlineData("..%2Fa.jpg", ".jpg", false)]
    [InlineData("a/b.jpg", ".jpg", false)]
    [InlineData("a\\b.jpg", ".jpg", false)]
    [InlineData(".jpg", ".jpg", false)]
    [InlineData("a..jpg", ".jpg", false)]
    [InlineData("a.jpg.exe", ".jpg", false)]
    [InlineData("a.JPG", ".jpg", false)]
    [InlineData("", ".jpg", false)]
    public void Ten_file_an_toan(string ten, string duoi, bool hopLe) => Assert.Equal(hopLe, TenFileAnToan.HopLe(ten, duoi));

    [Fact]
    public async Task Anh_kiem_tra_luu_theo_lop_va_khong_doc_ra_ngoai_thu_muc()
    {
        using var tam = new ThuMucTam();
        var a = new AnhKiemTra(tam.DuongDan, new GioCoDinh(Luc));
        var anh = await a.Luu(LopId, "hv-1", "cam", new MemoryStream([0xFF, 0xD8, 0xFF, 0xE0, 1]), default);
        Assert.Equal("hv-1-cam-20261122-120000-000.jpg", anh.Ten);
        Assert.Equal(Path.Combine(tam.DuongDan, LopId.ToString("N"), anh.Ten), a.DuongDan(LopId, anh.Ten));
        Assert.Null(a.DuongDan(Guid.NewGuid(), anh.Ten));
        File.WriteAllText(Path.Combine(tam.DuongDan, "ngoai.jpg"), "x");
        Assert.Null(a.DuongDan(LopId, "../ngoai.jpg"));
        Assert.Null(a.DuongDan(LopId, "khong-co.jpg"));
    }

    [Fact]
    public void File_ghi_hinh_theo_thuong_hieu_va_lop()
    {
        using var tam = new ThuMucTam();
        var k = new KhoGhiHinh(tam.DuongDan, "/out", "CodeDream", new GioCoDinh(Luc));
        var (ten, egress) = k.FileMoi(LopId);
        // Tên theo giờ VN (+07:00) dù máy (GioCoDinh) ở UTC.
        Assert.Equal("20261122-190000-000.mp4", ten);
        Assert.Equal($"/out/CodeDream/{LopId:N}/20261122-190000-000.mp4", egress);
        // Web không tự tạo thư mục lớp (egress tạo, xem KhoGhiHinh.FileMoi).
        Assert.False(Directory.Exists(k.ThuMucLop(LopId)));
        Assert.Empty(k.DanhSach(LopId));
        Directory.CreateDirectory(k.ThuMucLop(LopId));
        File.WriteAllBytes(Path.Combine(k.ThuMucLop(LopId), ten), new byte[10]);
        File.WriteAllBytes(Path.Combine(k.ThuMucLop(LopId), "20261122-110000.mp4"), new byte[5]);
        File.WriteAllText(Path.Combine(k.ThuMucLop(LopId), "ghi-chu.txt"), "x");
        File.WriteAllText(Path.Combine(tam.DuongDan, "ngoai.mp4"), "x");
        Assert.Equal([("20261122-190000-000.mp4", 10L), ("20261122-110000.mp4", 5L)], k.DanhSach(LopId).Select(f => (f.Ten, f.CoByte)));
        Assert.NotNull(k.DuongDan(LopId, ten));
        Assert.Null(k.DuongDan(LopId, "../ngoai.mp4"));
        Assert.Null(k.DuongDan(LopId, "ghi-chu.txt"));
        Assert.Empty(k.DanhSach(Guid.NewGuid()));
    }

    [Fact]
    public async Task Anh_kiem_tra_chi_nhan_jpeg_va_don_anh_cu_khi_qua_tong()
    {
        using var tam = new ThuMucTam();
        var gio = new GioCoDinh(Luc);
        var a = new AnhKiemTra(tam.DuongDan, gio, tongToiDa: 25);
        var loi = await Assert.ThrowsAsync<LoiApi>(() => a.Luu(LopId, "hv-1", "cam", new MemoryStream([0x89, 0x50, 0x4E, 0x47]), default));
        Assert.Equal(415, loi.Status);
        Assert.Equal(415, (await Assert.ThrowsAsync<LoiApi>(() => a.Luu(LopId, "hv-1", "cam", new MemoryStream([]), default))).Status);
        Assert.Equal(413, (await Assert.ThrowsAsync<LoiApi>(() =>
            a.Luu(LopId, "hv-1", "cam", new MemoryStream(new byte[AnhKiemTra.CoToiDa + 1]), default))).Status);
        Assert.False(Directory.Exists(Path.Combine(tam.DuongDan, LopId.ToString("N"))) &&
            Directory.EnumerateFiles(Path.Combine(tam.DuongDan, LopId.ToString("N"))).Any());

        byte[] Jpeg() => [0xFF, 0xD8, 0xFF, .. new byte[7]]; // 10 byte
        var ten = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            gio.Luc = gio.Luc.AddSeconds(1);
            var anh = await a.Luu(LopId, "hv-1", "cam", new MemoryStream(Jpeg()), default);
            File.SetLastWriteTimeUtc(a.DuongDan(LopId, anh.Ten)!, gio.Luc.UtcDateTime);
            ten.Add(anh.Ten);
        }
        // 30 byte > 25: ảnh cũ nhất bị xoá
        Assert.Null(a.DuongDan(LopId, ten[0]));
        Assert.NotNull(a.DuongDan(LopId, ten[1]));
        Assert.NotNull(a.DuongDan(LopId, ten[2]));
    }

    [Fact]
    public void Anh_chi_nhan_theo_lenh_kiem_tra_moi_loai_mot_lan_trong_han()
    {
        var l = new LopDangHoc(LopId);
        Assert.False(l.NhanAnh("hv-1", "ma1", "cam", Luc)); // chưa có lệnh
        l.HenAnh(["hv-1", "hv-2"], "ma1", Luc.AddMinutes(2));
        Assert.False(l.NhanAnh("hv-1", "sai", "cam", Luc));
        Assert.False(l.NhanAnh("hv-1", null, "cam", Luc));
        Assert.True(l.NhanAnh("hv-1", "ma1", "cam", Luc));
        Assert.False(l.NhanAnh("hv-1", "ma1", "cam", Luc)); // đã gửi
        l.TraLaiAnh("hv-1", "ma1", "cam");                   // lưu lỗi: trả lại chỗ
        Assert.True(l.NhanAnh("hv-1", "ma1", "cam", Luc));
        Assert.True(l.NhanAnh("hv-1", "ma1", "man-hinh", Luc));
        Assert.False(l.NhanAnh("hv-3", "ma1", "cam", Luc));  // không được gửi lệnh
        Assert.False(l.NhanAnh("hv-2", "ma1", "cam", Luc.AddMinutes(3))); // hết hạn
        l.HenAnh(["hv-1"], "ma2", Luc.AddMinutes(5));         // lệnh mới thay lệnh cũ
        Assert.False(l.NhanAnh("hv-1", "ma1", "cam", Luc));
        Assert.True(l.NhanAnh("hv-1", "ma2", "cam", Luc));
    }

    [Fact]
    public void Lop_ket_thuc_hoc_sinh_khong_dung_lai_trang_thai_cho_toi_khi_nguoi_day_mo_lai()
    {
        var gio = new GioCoDinh(Luc);
        var kho = new KhoTrangThaiLop(gio);
        var l = kho.Lay(LopId);
        Assert.Same(l, kho.LayChoHocSinh(LopId));
        kho.Xoa(LopId);
        Assert.Equal(410, Assert.Throws<LoiApi>(() => kho.LayChoHocSinh(LopId)).Status);
        Assert.Null(kho.Tim(LopId));
        kho.MoLai(LopId); // người dạy /vao
        Assert.NotSame(l, kho.LayChoHocSinh(LopId));

        kho.Xoa(LopId);
        gio.Luc = gio.Luc + KhoTrangThaiLop.GiuKetThuc + TimeSpan.FromMinutes(1); // buổi sau
        Assert.NotNull(kho.LayChoHocSinh(LopId));
    }

    [Fact]
    public void Hoc_sinh_bi_moi_ra_khong_dung_duoc_api_hoc_sinh()
    {
        var kho = new KhoTrangThaiLop(new GioCoDinh(Luc));
        var lop = new LopQldt(LopId, "Lớp", null, null, null, null, null, null, "online");
        var hs = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "A", VaiTro.HocSinh, Guid.NewGuid()), lop);
        var gv = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "B", VaiTro.ThayCo, null), lop);
        var l = hs.HocSinhDangHoc(kho);
        l.BiMoiRa.Add(hs.Nguoi.DanhTinh);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => hs.HocSinhDangHoc(kho)).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => hs.KhongBiMoiRa(l)).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => gv.HocSinhDangHoc(kho)).Status); // không phải học sinh
        gv.KhongBiMoiRa(l);
        l.BiMoiRa.Remove(hs.Nguoi.DanhTinh);
        Assert.Same(l, hs.HocSinhDangHoc(kho));
    }

    [Fact]
    public void Gioi_han_bao_trang_thai_hoc_sinh()
    {
        var gio = new GioCoDinh(Luc);
        var kho = new KhoTrangThaiLop(gio);
        for (var i = 0; i < 20; i++) Assert.True(kho.ThuTrangThai("hv-1"));
        Assert.False(kho.ThuTrangThai("hv-1"));
        Assert.True(kho.ThuTrangThai("hv-2"));
        gio.Luc = gio.Luc.AddSeconds(11);
        Assert.True(kho.ThuTrangThai("hv-1"));
    }
}
