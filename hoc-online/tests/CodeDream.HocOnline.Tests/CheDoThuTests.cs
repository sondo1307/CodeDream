using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>Chế độ thử (bỏ qua giờ học, mục 12.5): công tắc, luật vào lớp, không ghi điểm danh / không tự kết thúc ngoài giờ.</summary>
public sealed class CheDoThuTests
{
    static readonly DateTimeOffset Luc = new(2026, 11, 22, 16, 0, 0, TimeSpan.FromHours(7));

    [Fact]
    public void Mac_dinh_theo_cau_hinh_doi_thi_luu_file_khoi_dong_lai_van_giu()
    {
        using var tam = new ThuMucTam();
        var file = Path.Combine(tam.DuongDan, "du-lieu", "che-do-thu.json");
        var gio = new GioCoDinh(Luc);
        Assert.False(new CheDoThu(file, false, gio).Bat);
        Assert.True(new CheDoThu(file, true, gio).Bat);              // chưa có file: theo LichHoc:CheDoThu

        var c = new CheDoThu(file, false, gio);
        var tt = c.Dat(true, "Quản Trị Viên");
        Assert.True(c.Bat);
        Assert.Equal(("Quản Trị Viên", Luc.UtcDateTime), (tt.NguoiDoi, tt.DoiLuc));
        Assert.True(File.Exists(file));
        var sau = new CheDoThu(file, false, gio);                   // khởi động lại: file thắng cấu hình
        Assert.True(sau.Bat);
        Assert.Equal("Quản Trị Viên", sau.TrangThai.NguoiDoi);
        sau.Dat(false, "Quản Trị Viên");
        Assert.False(new CheDoThu(file, true, gio).Bat);
    }

    [Fact]
    public void File_hong_thi_dung_cau_hinh()
    {
        using var tam = new ThuMucTam();
        var file = Path.Combine(tam.DuongDan, "che-do-thu.json");
        File.WriteAllText(file, "{ hỏng");
        Assert.True(new CheDoThu(file, true, new GioCoDinh(Luc)).Bat);
        Assert.False(new CheDoThu(file, false, new GioCoDinh(Luc)).Bat);
    }

    [Fact]
    public void Luat_vao_lop_che_do_thu_bo_khoa_423_cho_moi_vai_tro()
    {
        var khoa = new KetQuaLich(MoCua.KhongCoBuoi, "Hôm nay lớp không có buổi học.", null, null, null);
        var mo = new KetQuaLich(MoCua.Mo, null, null, null, null);
        Assert.True(LuatVaoLop.BiKhoa(khoa, VaiTro.HocSinh, false));
        Assert.True(LuatVaoLop.BiKhoa(khoa, VaiTro.ThayCo, false));
        Assert.False(LuatVaoLop.BiKhoa(khoa, VaiTro.QuanTri, false));
        Assert.False(LuatVaoLop.BiKhoa(khoa, VaiTro.HocSinh, true));
        Assert.False(LuatVaoLop.BiKhoa(khoa, VaiTro.ThayCo, true));
        Assert.False(LuatVaoLop.BiKhoa(mo, VaiTro.HocSinh, false));
        foreach (var moCua in new[] { MoCua.ChuaMo, MoCua.HetBuoi })
            Assert.False(LuatVaoLop.BiKhoa(new KetQuaLich(moCua, "khoá", null, null, null), VaiTro.HocSinh, true));
    }

    [Fact]
    public void Dau_ket_thuc_chi_bo_qua_khi_che_do_thu_va_ngoai_moi_buoi()
    {
        var b = new BuoiQldt(Guid.NewGuid(), Luc, 60, null, "theo_ke_hoach", null, true);
        var m = TinhLich.Moc(b, new LichHocOptions());
        Assert.True(LuatVaoLop.BoQuaDauKetThuc(true, true, null));
        Assert.False(LuatVaoLop.BoQuaDauKetThuc(true, true, m));   // trong cửa sổ buổi thật: 410 như thường
        Assert.False(LuatVaoLop.BoQuaDauKetThuc(true, false, null));
        Assert.False(LuatVaoLop.BoQuaDauKetThuc(false, true, null));
    }

    [Fact]
    public void LichLop_bao_che_do_thu()
    {
        var k = new KetQuaLich(MoCua.KhongCoBuoi, "Hôm nay lớp không có buổi học.", null, null, null);
        var thu = TinhLich.ThanhDto(k, Luc, quanTri: false, cheDoThu: true);
        Assert.True(thu.CheDoThu);
        Assert.True(thu.DuocVaoNgoaiGio);
        Assert.Equal(MoCua.KhongCoBuoi, thu.MoCua);                  // lịch thật không đổi
        var thuong = TinhLich.ThanhDto(k, Luc, quanTri: false);
        Assert.False(thuong.CheDoThu);
        Assert.False(thuong.DuocVaoNgoaiGio);
        Assert.True(TinhLich.ThanhDto(k, Luc, quanTri: true).DuocVaoNgoaiGio);
    }

    [Fact]
    public void Lop_nho_cac_buoi_da_co()
    {
        var l = new LopDangHoc(Guid.NewGuid());
        var b = new BuoiQldt(Guid.NewGuid(), Luc, 60, null, "theo_ke_hoach", null, true);
        Assert.Empty(l.BuoiDaCo);
        l.Buoi = TinhLich.Moc(b, new LichHocOptions());
        l.Buoi = null;
        Assert.Contains(b.Id, l.BuoiDaCo);
    }
}

public sealed partial class V3Tests
{
    DongHoLop DongHoThu(CheDoThu cdt)
    {
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        var khoBang = new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio);
        return new DongHoLop(_kho, new KhoLich(_qldt, _o, _gio), _khoBuoi, _dd, _dp, qt, khoBang, _o, _gio,
            NullLogger<DongHoLop>.Instance, cdt);
    }

    CheDoThu ThuBat() => new(null, true, _gio);

    [Fact]
    public async Task Che_do_thu_ngoai_gio_khong_ghi_diem_danh_khong_tu_ghi_khong_tu_ket_thuc()
    {
        var dongHo = DongHoThu(ThuBat());
        _gio.Luc = S.AddHours(-3);                                   // 16:30, buổi 19:30: lớp chưa mở
        var l = _kho.Lay(LopId);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("gv-1", _gio.Luc.ToUnixTimeSeconds(), false),
            (DanhTinhHv1, _gio.Luc.ToUnixTimeSeconds(), true));
        for (var i = 0; i < 3; i++) await dongHo.MotChuKy(default);
        await Task.Delay(100);
        Assert.Same(l, _kho.Tim(LopId));                              // không bị đóng
        Assert.Null(l.Buoi);                                          // không có buổi hiện tại
        Assert.Null(l.SapKetThuc);
        Assert.Null(_khoBuoi.Tim(LopId, _buoi.Id));                   // không tạo file buổi
        Assert.Empty(_qldt.DaGhi);                                    // không ghi gì sang QLĐT
        Assert.DoesNotContain(_lk.DaGoi, g => g.PhuongThuc == "StartRoomCompositeEgress");
    }

    [Fact]
    public async Task Che_do_thu_sau_buoi_da_het_khong_mo_lai_khong_chot_lai_khong_bi_dong()
    {
        // Buổi hôm nay đã hết và đã chốt; lượt thử lúc 23:00 (sau D = 22:00).
        var m = TinhLich.Moc(_buoi, _o);
        var f = _khoBuoi.LayHoacTao(LopId, m);
        f.KetThucLuc = m.E.UtcDateTime;
        f.Chot.ChotLuc = m.E.UtcDateTime;
        _khoBuoi.Luu(f);
        _gio.Luc = m.D.AddHours(1);
        var k = TinhLich.Tinh(_qldt.Lich, _gio.Luc, _o, _ => true);
        Assert.Equal(MoCua.HetBuoi, k.MoCua);
        Assert.Null(k.HienTai);                                       // /vao không đụng file buổi đã hết
        Assert.False(LuatVaoLop.BiKhoa(k, VaiTro.ThayCo, true));
        Assert.True(LuatVaoLop.BiKhoa(k, VaiTro.ThayCo, false));

        var dongHo = DongHoThu(ThuBat());
        var l = _kho.Lay(LopId);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("gv-1", _gio.Luc.ToUnixTimeSeconds(), false),
            (DanhTinhHv1, _gio.Luc.ToUnixTimeSeconds(), true));
        for (var i = 0; i < 3; i++) await dongHo.MotChuKy(default);
        await Task.Delay(100);
        Assert.Same(l, _kho.Tim(LopId));
        Assert.Null(l.Buoi);
        Assert.Equal(m.E.UtcDateTime, f.Chot.ChotLuc);
        Assert.Empty(_qldt.DaGhi);
        Assert.Empty(f.HocVien);                                      // không ghi giờ vào dưới buổi đã hết
    }

    [Fact]
    public async Task Che_do_thu_buoi_qua_D_chua_ket_thuc_khong_dong_luot_thu_chi_ket_thuc_buoi()
    {
        // Trường hợp hiếm (máy chủ tắt qua D...): file buổi chưa kết thúc mà đã qua D, đang có lượt thử ngoài giờ.
        var m = TinhLich.Moc(_buoi, _o);
        var f = _khoBuoi.LayHoacTao(LopId, m);
        _gio.Luc = m.D.AddMinutes(20);
        var l = _kho.Lay(LopId);                                     // lượt thử: chưa từng ở buổi này
        await DongHoThu(ThuBat()).MotChuKy(default);
        Assert.Same(l, _kho.Tim(LopId));                              // không đá người đang thử ra
        Assert.False(_kho.DaKetThuc(LopId));
        Assert.NotNull(f.KetThucLuc);                                 // buổi vẫn kết thúc theo giờ của nó
        Assert.Equal(DongHoLop.LoiKhongCoGv, f.Chot.Loi);             // không có thầy cô: không tự chốt (như thường)
        Assert.DoesNotContain(_qldt.DaGhi, y => y.KetThuc);
    }

    [Fact]
    public async Task Che_do_thu_tat_buoi_qua_D_chua_ket_thuc_van_dong_lop_nhu_cu()
    {
        var m = TinhLich.Moc(_buoi, _o);
        _khoBuoi.LayHoacTao(LopId, m);
        _gio.Luc = m.D.AddMinutes(20);
        _kho.Lay(LopId);
        await DongHoThu(new CheDoThu(null, false, _gio)).MotChuKy(default);
        Assert.Null(_kho.Tim(LopId));                                 // hành vi bản 3 không đổi khi chế độ thử tắt
    }

    [Fact]
    public async Task Che_do_thu_bat_lop_that_van_tu_ket_thuc_luc_D()
    {
        var m = TinhLich.Moc(_buoi, _o);
        var l = _kho.Lay(LopId);
        l.Buoi = m;                                                   // lớp thật, đang trong buổi
        _khoBuoi.LayHoacTao(LopId, m);
        _gio.Luc = m.D;
        await DongHoThu(ThuBat()).MotChuKy(default);
        Assert.Null(_kho.Tim(LopId));                                 // tự kết thúc như thường
        Assert.True(_kho.DaKetThuc(LopId));
    }

    [Fact]
    public async Task Che_do_thu_bat_lop_dung_truoc_D_chua_dat_buoi_van_tu_ket_thuc()
    {
        // Lớp thật khôi phục sau khởi động lại (dựng trước D) mà chưa đặt được buổi (QLĐT chưa trả lịch): vẫn tự kết thúc lúc D.
        var m = TinhLich.Moc(_buoi, _o);
        _gio.Luc = m.S.AddMinutes(10);
        var l = _kho.Lay(LopId);
        _khoBuoi.LayHoacTao(LopId, m);
        Assert.Empty(l.BuoiDaCo);
        _gio.Luc = m.D;
        await DongHoThu(ThuBat()).MotChuKy(default);
        Assert.Null(_kho.Tim(LopId));
        Assert.True(_kho.DaKetThuc(LopId));
    }

    [Fact]
    public async Task Ket_thuc_luc_khong_co_buoi_dau_ket_thuc_khong_qua_gio_mo_buoi_toi()
    {
        var m = TinhLich.Moc(_buoi, _o);
        _gio.Luc = S.AddHours(-3);                                   // 16:30, buổi mở 19:15
        _kho.Lay(LopId);
        await _dongHo.KetThuc(LopId, tuDong: false);
        Assert.True(_kho.DaKetThuc(LopId));
        _gio.Luc = m.M.AddSeconds(-1);
        Assert.True(_kho.DaKetThuc(LopId));
        _gio.Luc = m.M;
        Assert.False(_kho.DaKetThuc(LopId));                          // học sinh của buổi thật vào được ngay lúc mở
        Assert.Null(_khoBuoi.Tim(LopId, _buoi.Id));
        Assert.Empty(_qldt.DaGhi);
    }
}
