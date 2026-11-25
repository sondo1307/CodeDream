using System.Text.Json;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

public class LichHocTests
{
    static readonly TimeSpan Vn7 = TimeSpan.FromHours(7);
    static readonly LichHocOptions Mac = new();

    static DateTimeOffset Gio(int ngay, int gio, int phut, int giay = 0) => new(2026, 11, ngay, gio, phut, giay, Vn7);

    static BuoiQldt Buoi(DateTimeOffset s, int phut = 120, string trangThai = "theo_ke_hoach", bool dienRa = true, Guid? id = null) =>
        new(id ?? Guid.NewGuid(), s, phut, s.AddMinutes(phut), trangThai, "hoc_theo_lich", dienRa,
            NguoiDay: [new NguoiQldt(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Nguyễn Văn Giáo")]);

    [Fact]
    public void Moc_gio_cua_buoi()
    {
        var m = TinhLich.Moc(Buoi(Gio(22, 19, 30)), Mac);
        Assert.Equal(Gio(22, 19, 15), m.M);
        Assert.Equal(Gio(22, 21, 30), m.E);
        Assert.Equal(Gio(22, 22, 0), m.D);
        Assert.Equal(Gio(22, 21, 55), m.CanhBao);
        Assert.Equal(Vn7, m.S.Offset);
        // ket_thuc thiếu: S + thoi_luong
        var b = Buoi(Gio(22, 19, 30), 90) with { KetThuc = null };
        Assert.Equal(Gio(22, 21, 0), TinhLich.Moc(b, Mac).E);
    }

    [Fact]
    public void Chua_mo_truoc_15_phut_roi_mo_roi_het_buoi()
    {
        var b = Buoi(Gio(22, 19, 30));
        var mai = Buoi(Gio(23, 19, 30));
        var ds = new[] { mai, b };

        var k = TinhLich.Tinh(ds, Gio(22, 19, 14, 59), Mac);
        Assert.Equal(MoCua.ChuaMo, k.MoCua);
        Assert.True(k.Khoa);
        Assert.Equal("Lớp mở lúc 19:15 22/11 (15 phút trước giờ học).", k.Loi);
        Assert.Equal(b.Id, k.Buoi!.Id);
        Assert.Null(k.HienTai);
        Assert.Equal(mai.Id, k.BuoiToi!.Id);
        var dto = TinhLich.ThanhDto(k, Gio(22, 19, 14, 59), false);
        Assert.Equal(Gio(22, 19, 15), dto.MoLuc);
        Assert.Equal(DateTimeKind.Utc, dto.BayGio.Kind);

        k = TinhLich.Tinh(ds, Gio(22, 19, 15), Mac);
        Assert.Equal(MoCua.Mo, k.MoCua);
        Assert.False(k.Khoa);
        Assert.Null(k.Loi);
        Assert.Equal(b.Id, k.HienTai!.Id);
        Assert.Equal(mai.Id, k.BuoiToi!.Id);
        Assert.Null(TinhLich.ThanhDto(k, Gio(22, 19, 15), false).MoLuc);

        Assert.Equal(MoCua.Mo, TinhLich.Tinh(ds, Gio(22, 21, 59, 59), Mac).MoCua);
        k = TinhLich.Tinh(ds, Gio(22, 22, 0), Mac);
        Assert.Equal(MoCua.HetBuoi, k.MoCua);
        Assert.Equal("Buổi học hôm nay đã kết thúc. Buổi tiếp theo: Thứ hai 23/11 · 19:30–21:30.", k.Loi);
        Assert.Null(k.Buoi);
        Assert.Equal(mai.Id, k.BuoiToi!.Id);
    }

    [Fact]
    public void Khong_co_buoi_hom_nay_bo_buoi_huy_va_dien_ra_false()
    {
        var huy = Buoi(Gio(22, 19, 30), trangThai: "huy");
        var nghi = Buoi(Gio(22, 15, 0), dienRa: false);
        var mai = Buoi(Gio(23, 8, 0), 90);
        var k = TinhLich.Tinh([huy, nghi, mai], Gio(22, 19, 40), Mac);
        Assert.Equal(MoCua.KhongCoBuoi, k.MoCua);
        Assert.Equal("Hôm nay lớp không có buổi học. Buổi tiếp theo: Thứ hai 23/11 · 08:00–09:30.", k.Loi);
        Assert.Equal(mai.Id, k.BuoiToi!.Id);

        k = TinhLich.Tinh([huy], Gio(22, 19, 40), Mac);
        Assert.Equal("Hôm nay lớp không có buổi học.", k.Loi);
        Assert.Null(k.BuoiToi);
        Assert.Equal(MoCua.KhongCoBuoi, TinhLich.Tinh([], Gio(22, 10, 0), Mac).MoCua);
    }

    [Fact]
    public void Buoi_sau_nua_dem_ma_gio_mo_lop_la_hom_nay_thi_chua_mo()
    {
        var b = Buoi(Gio(23, 0, 10), 60);
        var k = TinhLich.Tinh([b], Gio(22, 23, 50), Mac);
        Assert.Equal(MoCua.ChuaMo, k.MoCua);
        Assert.Equal("Lớp mở lúc 23:55 22/11 (15 phút trước giờ học).", k.Loi);
        Assert.Equal(MoCua.Mo, TinhLich.Tinh([b], Gio(22, 23, 56), Mac).MoCua);
    }

    [Fact]
    public void Buoi_chong_nhau_buoi_truoc_het_gio_thi_lay_buoi_sau()
    {
        // A 08:00–09:30 (tự kết thúc 10:00), B 09:45–11:15 (mở 09:30).
        var a = Buoi(Gio(22, 8, 0), 90);
        var b = Buoi(Gio(22, 9, 45), 90);
        Assert.Equal(a.Id, TinhLich.Tinh([a, b], Gio(22, 9, 20), Mac).HienTai!.Id);
        Assert.Equal(b.Id, TinhLich.Tinh([a, b], Gio(22, 9, 31), Mac).HienTai!.Id);
        Assert.Equal(b.Id, TinhLich.Tinh([a, b], Gio(22, 9, 44), Mac).HienTai!.Id);
        Assert.Equal(b.Id, TinhLich.Tinh([a, b], Gio(22, 11, 20), Mac).HienTai!.Id);
    }

    [Fact]
    public void Buoi_chong_nhau_lay_buoi_som_nhat_bo_buoi_da_ket_thuc()
    {
        var b1 = Buoi(Gio(22, 19, 0), 60);
        var b2 = Buoi(Gio(22, 19, 30), 90);
        var t = Gio(22, 19, 40);
        Assert.Equal(b1.Id, TinhLich.Tinh([b2, b1], t, Mac).HienTai!.Id);
        Assert.Equal(b2.Id, TinhLich.Tinh([b2, b1], t, Mac, id => id == b1.Id).HienTai!.Id);
        // Chỉ còn buổi đã kết thúc: vẫn là buổi hiện tại (học sinh nhận 410, người dạy mở lại được).
        Assert.Equal(b1.Id, TinhLich.Tinh([b1], t, Mac, _ => true).HienTai!.Id);
        Assert.Equal(b1.Id, TinhLich.Tinh([b1, b2], t, Mac, _ => true).HienTai!.Id);
    }

    [Fact]
    public void Lich_tat_luon_mo_khong_co_buoi()
    {
        var k = TinhLich.Tinh([Buoi(Gio(22, 19, 30))], Gio(22, 19, 40), new LichHocOptions { Bat = false });
        Assert.Equal(MoCua.Tat, k.MoCua);
        Assert.False(k.Khoa);
        Assert.Null(k.HienTai);
        Assert.Null(k.Loi);
    }

    [Fact]
    public void Lich_doi_cau_hinh_so_phut_thap_phan()
    {
        var o = new LichHocOptions { MoTruocPhut = 0.5, TuKetThucSauPhut = 0.5, CanhBaoTruocPhut = 0.25 };
        var b = Buoi(Gio(22, 19, 30), 60);
        var m = TinhLich.Moc(b, o);
        Assert.Equal(Gio(22, 19, 29, 30), m.M);
        Assert.Equal(Gio(22, 20, 30, 30), m.D);
        Assert.Equal(Gio(22, 20, 30, 15), m.CanhBao);
        Assert.Equal("Lớp mở lúc 19:29 22/11 (0.5 phút trước giờ học).", TinhLich.Tinh([b], Gio(22, 19, 0), o).Loi);
    }

    [Theory]
    [InlineData(22, "Chủ nhật 22/11")]
    [InlineData(23, "Thứ hai 23/11")]
    [InlineData(24, "Thứ ba 24/11")]
    [InlineData(25, "Thứ tư 25/11")]
    [InlineData(26, "Thứ năm 26/11")]
    [InlineData(27, "Thứ sáu 27/11")]
    [InlineData(28, "Thứ bảy 28/11")]
    public void Nhan_thu_trong_tuan(int ngay, string nhan) =>
        Assert.Equal(nhan, TinhLich.NhanNgay(TinhLich.Moc(Buoi(Gio(ngay, 19, 30)), Mac)));

    [Fact]
    public void Nhan_theo_gio_viet_nam_ke_ca_khi_qldt_tra_gio_utc_va_qua_nua_dem()
    {
        // 16:30Z = 23:30 +07 Chủ nhật; kết thúc 01:30 thứ hai.
        var s = new DateTimeOffset(2026, 11, 22, 16, 30, 0, TimeSpan.Zero);
        var m = TinhLich.Moc(Buoi(s), Mac);
        Assert.Equal("Chủ nhật 22/11 · 23:30–01:30", TinhLich.Nhan(m));
        var dto = TinhLich.Dto(m);
        Assert.Equal("23:30–01:30", dto.Gio);
        Assert.Equal(120, dto.ThoiLuong);
        Assert.Equal("Nguyễn Văn Giáo", Assert.Single(dto.NguoiDay).HoTen);
        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Contains("\"batDau\":\"2026-11-22T23:30:00+07:00\"", json);
        Assert.Equal("Chủ nhật 22/11 · 23:30–01:30", JsonDocument.Parse(json).RootElement.GetProperty("nhan").GetString());
        Assert.Contains("\"tuDongLuc\":\"2026-11-23T02:00:00+07:00\"", json);
    }

    [Fact]
    public void Ngay_hom_nay_tinh_theo_gio_viet_nam_khong_theo_may()
    {
        // 18:00Z ngày 22 = 01:00 ngày 23 giờ VN: buổi 19:30 ngày 23 là "hôm nay" → chua-mo.
        var t = new DateTimeOffset(2026, 11, 22, 18, 0, 0, TimeSpan.Zero);
        var k = TinhLich.Tinh([Buoi(Gio(23, 19, 30))], t, Mac);
        Assert.Equal(MoCua.ChuaMo, k.MoCua);
        Assert.Equal("Lớp mở lúc 19:15 23/11 (15 phút trước giờ học).", k.Loi);
    }

    sealed class QldtLich(Func<List<BuoiQldt>> lich) : IQldtClient
    {
        public int SoLanGoi;
        public Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<HocSinhQldt> HocSinhAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<List<BuoiQldt>> LichCuaLopAsync(Guid lopId, DateTimeOffset tu, DateTimeOffset den, CancellationToken ct = default)
        {
            SoLanGoi++;
            return Task.FromResult(lich());
        }
        public Task<DiemDanhBuoiQldt> DiemDanhBuoiAsync(Guid buoiId, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<KetQuaDiemDanhOnline> GhiDiemDanhOnlineAsync(Guid buoiId, YeuCauDiemDanhOnline yc, CancellationToken ct = default) => throw new NotImplementedException();
        public Task<KetQuaGvVaoLop> GhiGvVaoLopAsync(Guid buoiId, YeuCauGvVaoLop yc, CancellationToken ct = default) => throw new NotImplementedException();
    }

    [Fact]
    public async Task Kho_lich_giu_theo_cau_hinh_va_dung_ban_cu_khi_qldt_loi()
    {
        var gio = new GioCoDinh(Gio(22, 19, 20));
        var loi = false;
        var b = Buoi(Gio(22, 19, 30));
        var q = new QldtLich(() => loi ? throw new QldtException("QLĐT tắt") : [b]);
        var kho = new KhoLich(q, new LichHocOptions { GiuLichGiay = 60 }, gio);
        var lopId = Guid.NewGuid();
        Assert.Equal(MoCua.Mo, (await kho.Tinh(lopId, null, default)).MoCua);
        await kho.Tinh(lopId, null, default);
        Assert.Equal(1, q.SoLanGoi);
        gio.Luc = gio.Luc.AddSeconds(61);
        loi = true;
        Assert.Equal(b.Id, (await kho.Tinh(lopId, null, default)).HienTai!.Id); // QLĐT lỗi: dùng bản cũ
        Assert.Equal(2, q.SoLanGoi);
        gio.Luc = gio.Luc.AddHours(7);
        await Assert.ThrowsAsync<QldtException>(() => kho.Tinh(lopId, null, default)); // bản cũ quá 6 giờ
        await Assert.ThrowsAsync<QldtException>(() => kho.Tinh(Guid.NewGuid(), null, default));

        var tat = new KhoLich(q, new LichHocOptions { Bat = false }, gio);
        Assert.Equal(MoCua.Tat, (await tat.Tinh(lopId, null, default)).MoCua); // không hỏi QLĐT
    }
}
