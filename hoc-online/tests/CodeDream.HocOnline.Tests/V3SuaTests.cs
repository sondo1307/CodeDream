using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

/// <summary>Thử các lỗi đã sửa của bản 3 (đổi giờ buổi, buổi không có thầy cô, dạy thay, egress sau khởi động lại...).</summary>
public sealed partial class V3Tests
{
    [Fact]
    public async Task Tu_ket_thuc_buoi_khong_co_thay_co_thi_khong_tu_chot()
    {
        var m = TinhLich.Moc(_buoi, _o);
        var l = _kho.Lay(LopId);
        l.Buoi = m;
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhHv1, S.ToUnixTimeSeconds(), false)); // chỉ có học sinh
        await _dongHo.MotChuKy(default);
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        Assert.Null(f.GvCoMatLuc);
        await DoiDen(() => _qldt.DaGhi.Count >= 1);
        _gio.Luc = m.D;
        await _dongHo.MotChuKy(default);
        Assert.Null(_kho.Tim(LopId));                       // vẫn tự kết thúc lớp
        await _dongHo.MotChuKy(default);
        await Task.Delay(100);
        Assert.DoesNotContain(_qldt.DaGhi, y => y.KetThuc); // không chốt: không ghi vắng, không đánh dấu đã dạy
        Assert.Equal(DongHoLop.LoiKhongCoGv, f.Chot.Loi);
        Assert.Null(f.Chot.ChotLuc);
    }

    [Fact]
    public async Task Thay_co_co_mat_tu_gio_bat_dau_moi_tinh()
    {
        var l = _kho.Lay(LopId);
        l.Buoi = TinhLich.Moc(_buoi, _o);
        var f = _khoBuoi.LayHoacTao(LopId, l.Buoi);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("gv-1", S.ToUnixTimeSeconds(), false));
        _gio.Luc = S.AddMinutes(-5);                         // vào thử trước giờ học
        await _dongHo.QuetPhong(l, default);
        Assert.Null(f.GvCoMatLuc);
        _gio.Luc = S.AddSeconds(10);
        await _dongHo.QuetPhong(l, default);
        Assert.Equal(S.AddSeconds(10).UtcDateTime, f.GvCoMatLuc);
    }

    [Fact]
    public async Task Qldt_doi_gio_buoi_file_buoi_theo_gio_moi()
    {
        _o.GiuLichGiay = 0; // không giữ lịch: thấy đổi giờ ngay
        var l = _kho.Lay(LopId);
        await _dongHo.CapNhatBuoi(l, default);
        var dong = _dd.GhiVao(LopId, l.Buoi!, Hv1, S.AddMinutes(3));
        Assert.Equal(("muon", 3), (dong.TrangThai, dong.PhutMuon));
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        await DoiDen(() => f.Dong(Hv1).DongBo == "da-ghi");

        // Nhân viên lùi buổi 5 phút và kéo dài: file buổi lấy S / E / D mới, gửi lại em thành co_mat.
        var moi = _buoi with { NgayGio = S.AddMinutes(5), KetThuc = S.AddMinutes(155) };
        _qldt.Lich = [moi];
        await _dongHo.MotChuKy(default);
        var m = TinhLich.Moc(moi, _o);
        Assert.Equal((m.S, m.E, m.D), (f.BatDau, f.KetThuc, f.TuDongLuc));
        await DoiDen(() => _qldt.DaGhi.Count >= 2 && f.Dong(Hv1).DongBo == "da-ghi");
        Assert.Equal("co_mat", _qldt.DaGhi.Last().Items.Single().TrangThai);

        // D cũ không còn tự kết thúc lớp.
        _gio.Luc = TinhLich.Moc(_buoi, _o).D;
        await _dongHo.MotChuKy(default);
        Assert.NotNull(_kho.Tim(LopId));
        Assert.Null(f.KetThucLuc);

        // Buổi dời sang hôm sau: giờ vào theo giờ cũ (trước lúc mở lớp mới) bị bỏ.
        var f2 = new FileBuoi { BatDau = S, KetThuc = S.AddHours(2), TuDongLuc = S.AddHours(2.5) };
        f2.Dong(Hv1).VaoLuc = S.UtcDateTime;
        var homSau = TinhLich.Moc(_buoi with { NgayGio = S.AddDays(1), KetThuc = S.AddDays(1).AddHours(2) }, _o);
        Assert.True(LuatDiemDanh.DoiMoc(f2, homSau));
        Assert.Null(f2.Dong(Hv1).VaoLuc);
        Assert.False(LuatDiemDanh.DoiMoc(f2, homSau));
    }

    [Fact]
    public async Task Ket_thuc_buoi_khong_chan_hoc_sinh_vao_buoi_sau()
    {
        var sau = new BuoiQldt(Guid.NewGuid(), S.AddMinutes(150), 60, S.AddMinutes(210), "theo_ke_hoach", null, true);
        _qldt.Lich = [_buoi, sau];
        var l = _kho.Lay(LopId);
        await _dongHo.CapNhatBuoi(l, default);
        Assert.Equal(_buoi.Id, l.Buoi!.Id);
        await _dongHo.KetThuc(LopId, tuDong: false);
        Assert.True(_kho.DaKetThuc(LopId));                 // học sinh buổi này: 410
        _gio.Luc = S.AddMinutes(135);                       // buổi sau mở, trước D của buổi này (S + 150)
        Assert.False(_kho.DaKetThuc(LopId));
    }

    [Fact]
    public async Task Khoi_dong_lai_nhan_lai_egress_dang_chay_khong_bat_them()
    {
        var l = _kho.Lay(LopId);
        await _dongHo.CapNhatBuoi(l, default);
        _khoBuoi.LayHoacTao(LopId, l.Buoi!);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("gv-1", S.ToUnixTimeSeconds(), false));
        _lk.GhiDangChay = JsonSerializer.Serialize(new
        {
            items = new[] { new { egress_id = "EG_cu", room_name = l.PhongChinh, status = "EGRESS_ACTIVE", started_at = (S.ToUnixTimeMilliseconds() * 1_000_000).ToString() } },
        });
        await _dongHo.QuetPhong(l, default);
        await _dongHo.ThuTuGhi(l);
        Assert.Equal("EG_cu", l.EgressId);
        Assert.Equal(S, l.BatDauGhiLuc);
        Assert.DoesNotContain(_lk.DaGoi, g => g.PhuongThuc == "StartRoomCompositeEgress");
    }

    [Fact]
    public void Day_thay_chi_dieu_khien_buoi_minh_day()
    {
        var m = TinhLich.Moc(_buoi, _o);
        var khac = TinhLich.Moc(_buoi with { Id = Guid.NewGuid() }, _o);
        var gv = new NguoiDung(Guid.NewGuid(), "Thầy Thay", VaiTro.ThayCo, null);
        LopTruyCap T(bool dayThay, List<Guid>? ds) =>
            new(gv, new LopQldt(LopId, "Lớp", null, null, null, null, null, null, "online", [], dayThay, ds));
        T(true, [_buoi.Id]).DungBuoiDayThay(m);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => T(true, [_buoi.Id]).DungBuoiDayThay(khac)).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => T(true, [_buoi.Id]).DungBuoiDayThay((MocBuoi?)null)).Status);
        T(true, [_buoi.Id]).DungBuoiDayThay((MocBuoi?)null, cheDoThu: true);   // chế độ thử ngoài giờ: vào được
        Assert.Equal(403, Assert.Throws<LoiApi>(() => T(true, [_buoi.Id]).DungBuoiDayThay(khac, cheDoThu: true)).Status); // buổi khác đang diễn ra
        Assert.Equal(403, Assert.Throws<LoiApi>(() => T(true, []).DungBuoiDayThay((MocBuoi?)null, cheDoThu: true)).Status); // không dạy thay buổi nào
        T(false, null).DungBuoiDayThay(khac);              // giáo viên của lớp
        T(true, null).DungBuoiDayThay(khac);               // QLĐT cũ: không có danh sách buổi
        new LopTruyCap(gv with { VaiTro = VaiTro.QuanTri }, T(true, []).Lop).DungBuoiDayThay(khac);
    }

    [Fact]
    public void Luu_file_buoi_khong_de_ban_moi_bang_ban_cu()
    {
        var f = _khoBuoi.LayHoacTao(LopId, TinhLich.Moc(_buoi, _o));
        var p = Path.Combine(_tam.DuongDan, "buoi", LopId.ToString("N"), _buoi.Id.ToString("N") + ".json");
        lock (f.Khoa) f.Dong(Hv1).VaoLuc = S.UtcDateTime;
        _khoBuoi.Luu(f);
        f.PhienBanDaGhi += 5;           // như một lần lưu mới hơn đã ghi xong trước
        lock (f.Khoa) f.Dong(Hv1).VaoLuc = null;
        _khoBuoi.Luu(f);                // bản chụp này cũ hơn bản đã ghi → bỏ
        var doc = JsonSerializer.Deserialize<FileBuoi>(File.ReadAllText(p), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Equal(S.UtcDateTime, doc.TimDong(Hv1)!.VaoLuc);
    }
}
