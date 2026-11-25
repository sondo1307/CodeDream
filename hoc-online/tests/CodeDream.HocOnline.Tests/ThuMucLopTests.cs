using CodeDream.HocOnline;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

public class ThuMucLopTests : IDisposable
{
    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(new DateTimeOffset(2026, 11, 24, 12, 40, 0, TimeSpan.Zero)); // 19:40 giờ VN
    readonly Guid _lop = Guid.NewGuid();
    readonly Guid _hv = Guid.NewGuid();
    readonly AnhKiemTra _anh;
    readonly KhoGhiHinh _ghi;
    readonly KhoThuMucLop _kho;
    static readonly NguoiLuu Gv = new("gv-1", "Thầy B");

    public ThuMucLopTests()
    {
        _anh = new AnhKiemTra(Path.Combine(_tam.DuongDan, "anh"), _gio);
        _ghi = new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio);
        _kho = new KhoThuMucLop(Path.Combine(_tam.DuongDan, "thu-muc-lop"), _anh, _ghi, _gio);
    }

    public void Dispose() => _tam.Dispose();

    string DanhTinh => NguoiDung.DanhTinhHocSinh(_hv);
    Dictionary<string, (Guid, string)> HocVien => new() { [DanhTinh] = (_hv, "Bé An") };

    async Task<string> Chup(DateTimeOffset luc, string loai = "cam")
    {
        _gio.Luc = luc;
        var a = await _anh.Luu(_lop, DanhTinh, loai, new MemoryStream([0xFF, 0xD8, 0xFF, 1, 2, 3]), CancellationToken.None);
        return a.Ten;
    }

    static DateTimeOffset Vn(int ngay, int gio, int phut) => new(2026, 11, ngay, gio, phut, 0, TimeSpan.FromHours(7));

    [Fact]
    public void Doc_ten_anh_kiem_tra()
    {
        var d = KhoThuMucLop.DocTenAnh("hv-" + new string('a', 32) + "-man-hinh-20261124-123005-007.jpg");
        Assert.NotNull(d);
        Assert.Equal("man-hinh", d.Value.Loai);
        Assert.Equal(new DateTimeOffset(2026, 11, 24, 12, 30, 5, 7, TimeSpan.Zero), d.Value.ChupLuc);
        Assert.Null(KhoThuMucLop.DocTenAnh("gv-1-cam-20261124-123005-007.jpg"));
        Assert.Null(KhoThuMucLop.DocTenAnh("../hv-" + new string('a', 32) + "-cam-20261124-123005-007.jpg"));
    }

    [Theory]
    [InlineData("../x.jpg")]
    [InlineData("..%2Fx.jpg")]
    [InlineData("a/../../b.jpg")]
    [InlineData("a\\b.jpg")]
    [InlineData(".an.jpg")]
    [InlineData("/etc/passwd")]
    [InlineData("buoi.json")]
    public async Task Ten_doc_hai_bi_chan(string ten)
    {
        // Có sẵn một ảnh hợp lệ trong thư mục lớp và một file ngoài thư mục lớp.
        var hop = await Chup(Vn(24, 19, 35).ToUniversalTime());
        _kho.LuuAnh(_lop, hop, [], HocVien, Gv);
        File.WriteAllText(Path.Combine(_tam.DuongDan, "x.jpg"), "bi mat");

        Assert.Equal(400, Assert.Throws<LoiApi>(() => _kho.LuuAnh(_lop, ten, [], HocVien, Gv)).Status);
        Assert.Null(_kho.DuongDanAnh(_lop, ten));
        Assert.False(_kho.XoaAnh(_lop, ten));
        Assert.True(File.Exists(Path.Combine(_tam.DuongDan, "x.jpg")));
        Assert.NotNull(_kho.DuongDanAnh(_lop, hop));
    }

    [Fact]
    public void Hoc_sinh_bi_cam_nguoi_day_duoc()
    {
        var lop = new LopQldt(_lop, "Lớp", null, "dang_hoc", null, null, null, null, "online");
        var hs = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé An", VaiTro.HocSinh, _hv), lop);
        Assert.Equal(403, Assert.Throws<LoiApi>(hs.ChiNguoiDay).Status);
        new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Thầy B", VaiTro.ThayCo, null), lop).ChiNguoiDay();
        new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Admin", VaiTro.QuanTri, null), lop).ChiNguoiDay();
    }

    [Fact]
    public async Task Gom_theo_buoi_va_ngoai_gio()
    {
        var buoi = new BuoiUngVien(Guid.NewGuid(), Vn(24, 19, 30), Vn(24, 21, 0));
        var buoiTruoc = new BuoiUngVien(Guid.NewGuid(), Vn(22, 19, 30), Vn(22, 21, 0));
        BuoiUngVien[] ds = [buoi, buoiTruoc];

        var trongBuoi = await Chup(Vn(24, 19, 45).ToUniversalTime());
        var sauBuoi = await Chup(Vn(24, 21, 20).ToUniversalTime(), "man-hinh"); // trong 30 phút sau giờ kết thúc
        var ngoaiGio = await Chup(Vn(24, 14, 5).ToUniversalTime());
        var buoiCu = await Chup(Vn(22, 20, 0).ToUniversalTime());

        _gio.Luc = Vn(25, 8, 0); // lưu sau khi lớp đã kết thúc: vẫn theo lúc chụp
        var k1 = _kho.LuuAnh(_lop, trongBuoi, ds, HocVien, Gv);
        Assert.Equal("buoi-20261124-1930", k1.Khoa);
        Assert.Equal("Thứ ba 24/11 · 19:30–21:00", k1.Nhan);
        Assert.False(k1.DaCo);
        Assert.Equal("Bé An", k1.Anh.HoTen);
        Assert.Equal(_hv, k1.Anh.HocVienId);
        Assert.Equal("buoi-20261124-1930", _kho.LuuAnh(_lop, sauBuoi, ds, HocVien, Gv).Khoa);
        var k3 = _kho.LuuAnh(_lop, ngoaiGio, ds, HocVien, Gv);
        Assert.Equal("ngoai-gio-20261124", k3.Khoa);
        Assert.Equal("Ngoài giờ 24/11 14:05", k3.Nhan);
        Assert.Equal("buoi-20261122-1930", _kho.LuuAnh(_lop, buoiCu, ds, HocVien, Gv).Khoa);

        // Idempotent.
        var lai = _kho.LuuAnh(_lop, trongBuoi, ds, HocVien, Gv);
        Assert.True(lai.DaCo);
        Assert.Equal("buoi-20261124-1930", lai.Khoa);

        // Video: có buổi theo tên file, không có buổi theo ngày.
        var dirGhi = Directory.CreateDirectory(_ghi.ThuMucLop(_lop)).FullName;
        File.WriteAllBytes(Path.Combine(dirGhi, "buoi-20261124-1930_20261124-193012-345.mp4"), new byte[10]);
        File.WriteAllBytes(Path.Combine(dirGhi, "20261123-100000-000.mp4"), new byte[5]);

        var dsBuoi = _kho.DanhSach(_lop);
        Assert.Equal(["buoi-20261124-1930", "ngoai-gio-20261124", "ngoai-gio-20261123", "buoi-20261122-1930"],
            dsBuoi.Select(b => b.Khoa).ToArray());
        var b0 = dsBuoi[0];
        Assert.Equal("buoi", b0.Loai);
        Assert.Equal(buoi.Id, b0.BuoiId);
        Assert.Equal(Vn(24, 21, 0), b0.KetThuc);
        Assert.Equal(2, b0.Anh.Count);
        Assert.Equal(trongBuoi, b0.Anh[0].Ten); // chụp trước lên trước
        Assert.Single(b0.Video);
        Assert.StartsWith($"/api/lop/{_lop}/ghi-hinh/buoi-", b0.Video[0].Url);
        Assert.Equal($"/api/lop/{_lop}/thu-muc/anh/{trongBuoi}", b0.Anh[0].Url);
        Assert.Equal("ngoai-gio", dsBuoi[2].Loai);
        Assert.Single(dsBuoi[2].Video);
        Assert.Empty(dsBuoi[2].Anh);
        Assert.Equal("Ngoài giờ 23/11 10:00", dsBuoi[2].Nhan);
    }

    [Fact]
    public void BuoiChiCoVideo_DungBuoiDaBiet_CoGioKetThucVaBuoiId()
    {
        var buoi = new BuoiUngVien(Guid.NewGuid(), Vn(24, 19, 30), Vn(24, 21, 0));
        var dirGhi = Directory.CreateDirectory(_ghi.ThuMucLop(_lop)).FullName;
        File.WriteAllBytes(Path.Combine(dirGhi, "buoi-20261124-1930_20261124-193012-345.mp4"), new byte[10]);

        var khong = Assert.Single(_kho.DanhSach(_lop));
        Assert.Null(khong.KetThuc);
        var co = Assert.Single(_kho.DanhSach(_lop, [buoi]));
        Assert.Equal("buoi-20261124-1930", co.Khoa);
        Assert.Equal(buoi.Id, co.BuoiId);
        Assert.Equal(Vn(24, 21, 0), co.KetThuc);
        Assert.Equal(khong.Nhan + "–21:00", co.Nhan);
        Assert.Single(co.Video);
    }

    [Fact]
    public async Task Anh_tam_bi_don_van_con_trong_thu_muc_va_xoa_duoc()
    {
        var ten = await Chup(Vn(24, 19, 45).ToUniversalTime());
        _kho.LuuAnh(_lop, ten, [], HocVien, Gv);
        File.Delete(_anh.DuongDan(_lop, ten)!);
        Assert.NotNull(_kho.DuongDanAnh(_lop, ten));
        Assert.True(_kho.LuuAnh(_lop, ten, [], HocVien, Gv).DaCo);

        Assert.True(_kho.XoaAnh(_lop, ten));
        Assert.Null(_kho.DuongDanAnh(_lop, ten));
        Assert.False(_kho.XoaAnh(_lop, ten));
        Assert.Empty(_kho.DanhSach(_lop));
        // Ảnh tạm đã mất: lưu lại → 404.
        Assert.Equal(404, Assert.Throws<LoiApi>(() => _kho.LuuAnh(_lop, ten, [], HocVien, Gv)).Status);
    }

    [Fact]
    public async Task Thu_muc_buoi_khong_doc_duoc_hay_khong_xoa_duoc_khong_lam_hong()
    {
        if (OperatingSystem.IsWindows()) return;
        var ten1 = await Chup(Vn(24, 19, 45).ToUniversalTime());
        var ten2 = await Chup(Vn(25, 19, 45).ToUniversalTime());
        var k1 = _kho.LuuAnh(_lop, ten1, [], HocVien, Gv).Khoa;
        var k2 = _kho.LuuAnh(_lop, ten2, [], HocVien, Gv).Khoa;
        var goc = Path.Combine(_tam.DuongDan, "thu-muc-lop", _lop.ToString("N"));
        var dir1 = Path.Combine(goc, k1);
        try
        {
            // Một thư mục buổi không đọc được (bị xoá / quyền khác) → bỏ qua, danh sách vẫn trả các buổi khác.
            File.SetUnixFileMode(dir1, UnixFileMode.None);
            Assert.Equal(k2, Assert.Single(_kho.DanhSach(_lop)).Khoa);
            File.SetUnixFileMode(dir1, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            // Không xoá được thư mục buổi rỗng (thư mục lớp chỉ đọc) → ảnh vẫn coi là đã xoá, không ném lỗi.
            File.SetUnixFileMode(goc, UnixFileMode.UserRead | UnixFileMode.UserExecute);
            Assert.True(_kho.XoaAnh(_lop, ten1));
            Assert.Null(_kho.DuongDanAnh(_lop, ten1));
            Assert.Equal(k2, Assert.Single(_kho.DanhSach(_lop)).Khoa);
        }
        finally
        {
            File.SetUnixFileMode(goc, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            File.SetUnixFileMode(dir1, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    [Fact]
    public void Ten_video_khong_buoi_theo_gio_vn_du_may_o_utc()
    {
        // 00:30 giờ VN ngày 25 = 17:30 UTC ngày 24; máy (GioCoDinh) ở múi UTC → vẫn vào nhóm ngoài giờ ngày 25.
        _gio.Luc = Vn(25, 0, 30).ToUniversalTime();
        var (ten, _) = _ghi.FileMoi(_lop);
        Assert.Equal("20261125-003000-000.mp4", ten);
        Directory.CreateDirectory(_ghi.ThuMucLop(_lop));
        File.WriteAllBytes(Path.Combine(_ghi.ThuMucLop(_lop), ten), [1]);
        var b = Assert.Single(_kho.DanhSach(_lop));
        Assert.Equal("ngoai-gio-20261125", b.Khoa);
        Assert.Equal("Ngoài giờ 25/11 00:30", b.Nhan);
    }

    [Fact]
    public async Task Day_thi_507()
    {
        var kho = new KhoThuMucLop(Path.Combine(_tam.DuongDan, "nho"), _anh, _ghi, _gio, tongToiDa: 8);
        kho.LuuAnh(_lop, await Chup(Vn(24, 19, 45).ToUniversalTime()), [], HocVien, Gv);
        var ten2 = await Chup(Vn(24, 19, 46).ToUniversalTime());
        Assert.Equal(507, Assert.Throws<LoiApi>(() => kho.LuuAnh(_lop, ten2, [], HocVien, Gv)).Status);
    }
}
