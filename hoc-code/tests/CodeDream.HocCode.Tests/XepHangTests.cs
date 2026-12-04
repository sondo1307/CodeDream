using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.ThuThach;
using CodeDream.HocCode.TienDo;
using CodeDream.HocCode.TroGiang;
using CodeDream.HocCode.XepHang;

namespace CodeDream.HocCode.Tests;

/// <summary>Bảng xếp hạng theo lớp (tuần này / tổng, hoà điểm), huy hiệu (đạt và báo một lần), quyền xem.</summary>
public class XepHangTests
{
    sealed class GioThu(DateTimeOffset bayGio) : TimeProvider
    {
        public DateTimeOffset BayGio { get; set; } = bayGio;
        public override DateTimeOffset GetUtcNow() => BayGio;
    }

    // Thứ Tư 25/11/2026, 9 giờ sáng giờ Việt Nam. Tuần này bắt đầu thứ Hai 23/11/2026 0 giờ (giờ VN) = 22/11 17:00 UTC.
    static readonly DateTimeOffset BayGio = new(2026, 11, 25, 2, 0, 0, TimeSpan.Zero);
    static readonly DateTimeOffset DauTuan = new(2026, 11, 22, 17, 0, 0, TimeSpan.Zero);

    static readonly Guid Gv = Guid.NewGuid(), GvKhac = Guid.NewGuid(), Admin = Guid.NewGuid();
    static readonly Guid HsAn = Guid.NewGuid(), HsBinh = Guid.NewGuid(), HsChi = Guid.NewGuid(), HsNgoai = Guid.NewGuid();

    static BaiHoc Bai(string id, string chuong, int thuTu = 1) =>
        new(id, id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, [], Chuong: chuong, ThuTu: thuTu);
    static ChuongHoc Chuong(string id, string ten, int thuTu) => new(id, ten, thuTu, "cap2", new Dictionary<string, string>(), []);

    /// <summary>Chương Newbie 1 (2 bài), Newbie 2 (1 bài), SQL (1 bài).</summary>
    static BaiHocStore Kho() => new(
        [Bai("n1a", "newbie-c1", 1), Bai("n1b", "newbie-c1", 2), Bai("n2a", "newbie-c2"), Bai("sql1", "sql-c01")],
        chuong: [Chuong("newbie-c1", "Newbie · Chương 1", 10), Chuong("newbie-c2", "Newbie · Chương 2", 11), Chuong("sql-c01", "SQL · Chương 1", 40)]);

    static readonly LopQldt Lop = new(Guid.NewGuid(), "Newbie 1", "NB1", "dang_hoc", null, new(Gv, "Cô Hằng"), null, null,
        [new(Guid.NewGuid(), "Nguyễn Văn An", HsAn, null), new(Guid.NewGuid(), "Trần Bình", HsBinh, null),
         new(Guid.NewGuid(), "Lê Thị Chi", HsChi, null), new(Guid.NewGuid(), "Phạm Dũng", null, null)],
        MucHocCode: ["Newbie"]);

    static readonly NguoiDungHienTai CoHang = new(Gv, "Cô Hằng", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai ThayKhac = new(GvKhac, "Thầy Bảo", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai QuanTri = new(Admin, "Quản trị", VaiTroHocCode.QuanTri, null);
    static readonly NguoiDungHienTai An = new(HsAn, "Nguyễn Văn An", VaiTroHocCode.HocSinh, Guid.NewGuid());
    static readonly NguoiDungHienTai Ngoai = new(HsNgoai, "Hồ Ngoại", VaiTroHocCode.HocSinh, Guid.NewGuid());

    sealed record MoiTruong(XepHangDichVu Svc, BaiNopStore Nop, AnXepHangStore An, QldtGia Qldt, HuyHieuDichVu HuyHieu, HuyHieuStore HhStore,
        PhienStore Phien, GioThu Gio);

    static MoiTruong Tao()
    {
        var gio = new GioThu(BayGio);
        var qldt = new QldtGia();
        qldt.LopNguoiDay[Gv] = [Lop];
        qldt.LopNguoiDay[GvKhac] = [];
        qldt.LopKetThuc[Admin] = [Lop with { Id = Guid.NewGuid(), TrangThai = LopNguoiDay.HoanThanh }];
        qldt.LopNguoiDay[Admin] = [Lop];
        // Học sinh: QLĐT /hoc-sinh trả lớp không kèm danh sách học viên.
        qldt.HocSinh[HsAn] = new(An.HocVienId!.Value, An.HoTen, [Lop with { HocVien = null, MucHocCode = null }], ["Newbie"]);
        qldt.HocSinh[HsNgoai] = new(Ngoai.HocVienId!.Value, Ngoai.HoTen, [], []);
        var nop = new BaiNopStore(null, gio);
        var kho = Kho();
        var phien = new PhienStore(gio);
        var hhStore = new HuyHieuStore(null);
        var tt = new ThuThachDichVu(kho, nop, new ThuThachStore(null), gio);
        var hh = new HuyHieuDichVu(kho, nop, hhStore, tt, phien, gio);
        var an = new AnXepHangStore(null);
        return new(new XepHangDichVu(qldt, nop, an, kho, hh, gio), nop, an, qldt, hh, hhStore, phien, gio);
    }

    static void Dung(BaiNopStore nop, Guid u, string bai, DateTimeOffset luc, string loai = "AC") =>
        nop.Ghi(u, bai, "python", $"print('{bai}{luc:O}')", loai, loai == "AC" ? 3 : 1, 3, 10, luc);

    // ---------- Xếp hạng ----------

    [Fact]
    public async Task Tong_HoaDiemThiAiDatTruocXepTren()
    {
        var m = Tao();
        // An và Bình cùng 2 bài; Bình đạt bài thứ hai sớm hơn → Bình hạng 1.
        Dung(m.Nop, HsAn, "n1a", BayGio.AddDays(-20));
        Dung(m.Nop, HsAn, "n1b", BayGio.AddDays(-5));
        Dung(m.Nop, HsBinh, "n1a", BayGio.AddDays(-30));
        Dung(m.Nop, HsBinh, "n2a", BayGio.AddDays(-10));
        Dung(m.Nop, HsBinh, "n2a", BayGio.AddDays(-1));   // làm đúng lại: không đổi lúc đạt

        var kq = await m.Svc.CuaThayCoAsync(CoHang, Lop.Id);

        Assert.Equal([HsBinh, HsAn, HsChi], kq.Tong.Select(d => d.UserId));
        Assert.Equal([1, 2], kq.Tong.Take(2).Select(d => d.Hang!.Value));
        Assert.Null(kq.Tong[2].Hang);   // Chi chưa đúng bài nào: chưa có hạng
        Assert.Equal(0, kq.Tong[2].Diem);
        Assert.DoesNotContain(kq.Tong, d => d.HoTen == "Phạm Dũng");   // chưa có tài khoản: không vào bảng
    }

    [Fact]
    public void Xep_TrungCaDiemLanLucDat_CungHang()
    {
        var luc = BayGio;
        var ds = XepHangTinh.Xep([(Guid.NewGuid(), "A Một", 3, luc), (Guid.NewGuid(), "B Hai", 3, luc), (Guid.NewGuid(), "C Ba", 1, luc)]);
        Assert.Equal([1, 1, 3], ds.Select(d => d.Hang!.Value));
    }

    [Fact]
    public async Task TuanNay_ChiTinhBaiDungLanDauTrongTuan()
    {
        var m = Tao();
        // An: đúng n1a từ tuần trước (nộp đúng lại trong tuần không tính), n1b trong tuần.
        Dung(m.Nop, HsAn, "n1a", DauTuan.AddMinutes(-30));          // Chủ nhật 23:30 giờ VN: tuần trước
        Dung(m.Nop, HsAn, "n1a", DauTuan.AddHours(2));
        Dung(m.Nop, HsAn, "n1b", DauTuan.AddMinutes(30));           // thứ Hai 0:30 giờ VN: tuần này
        // Chi mới vào lớp: 2 bài trong tuần → đứng đầu bảng tuần dù tổng chỉ bằng An.
        Dung(m.Nop, HsChi, "n1a", DauTuan.AddDays(1));
        Dung(m.Nop, HsChi, "n2a", DauTuan.AddDays(1).AddHours(1));
        Dung(m.Nop, HsBinh, "n1a", DauTuan.AddDays(1), "WA");       // sai: không có điểm

        var kq = await m.Svc.CuaThayCoAsync(CoHang, Lop.Id);

        Assert.Equal("2026-11-23", kq.Tuan);
        Assert.Equal([(HsChi, 2), (HsAn, 1), (HsBinh, 0)], kq.TuanNay.Select(d => (d.UserId, d.Diem)));
        Assert.Equal([1, 2], kq.TuanNay.Where(d => d.Hang is not null).Select(d => d.Hang!.Value));
        Assert.Equal(2, kq.Tong.Single(d => d.UserId == HsAn).Diem);
    }

    [Fact]
    public async Task ChiTinhBaiThuocKhoaHocCuaLop()
    {
        var m = Tao();
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-1));
        Dung(m.Nop, HsAn, "sql1", BayGio.AddHours(-1));   // bài SQL: khoá Newbie của lớp không mở

        var kq = await m.Svc.CuaThayCoAsync(CoHang, Lop.Id);

        Assert.Equal(1, kq.Tong.Single(d => d.UserId == HsAn).Diem);
    }

    [Fact]
    public void TenRutGon_TenVaChuDauHo_TrungThiThemTenDem()
    {
        var ten = XepHangTinh.TenRutGon(["Nguyễn Văn An", "Đỗ An", "Nguyễn Thị An", "Bình", "Nguyễn Văn An"]);
        Assert.Equal("Đ.", ten[1][^2..]);
        Assert.Equal("Bình", ten[3]);
        Assert.Equal("An N.T.", ten[2]);
        Assert.Equal("An N.V.", ten[0]);
        Assert.Equal("An N.V. (2)", ten[4]);
        Assert.Equal("An Đ.", ten[1]);
    }

    // ---------- Học sinh xem bảng ----------

    [Fact]
    public async Task HocSinh_ThayTop10VaDongCuaMinh_TenRutGon_KhongCoMaTaiKhoan()
    {
        var m = Tao();
        Dung(m.Nop, HsBinh, "n1a", BayGio.AddHours(-3));
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-2));

        var kq = await m.Svc.CuaHocSinhAsync(An, Lop.Id);

        Assert.False(kq.An);
        Assert.Equal(["Bình T.", "An N."], kq.Tong!.Top.Select(d => d.Ten));
        Assert.Equal(new DongXepHangHocSinh(2, "An N.", 1, true), kq.Tong.Toi);
        Assert.Equal(3, kq.Tong.SoHocSinh);
        Assert.DoesNotContain("UserId", System.Text.Json.JsonSerializer.Serialize(kq));
        Assert.DoesNotContain("Trần", System.Text.Json.JsonSerializer.Serialize(kq));
    }

    [Fact]
    public void HocSinh_NgoaiTop10_VanThayHangCuaMinh()
    {
        var toi = Guid.NewGuid();
        var ds = Enumerable.Range(1, 12).Select(i => (Guid.NewGuid(), $"Em {i}", 20 - i, (DateTimeOffset?)BayGio))
            .Append((toi, "Tôi Đây", 1, BayGio)).ToList();
        var bang = XepHangTinh.ChoHocSinh(XepHangTinh.Xep(ds), toi);
        Assert.Equal(10, bang.Top.Count);
        Assert.DoesNotContain(bang.Top, d => d.LaToi);
        Assert.Equal(13, bang.Toi!.Hang);
    }

    [Fact]
    public async Task HocSinh_LopKhongHoc_Bi403()
    {
        var m = Tao();
        var e = await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.CuaHocSinhAsync(Ngoai, Lop.Id));
        Assert.Equal(403, e.Status);
    }

    [Fact]
    public async Task ThayCoAnBang_HocSinhKhongThayDuLieu_ThayCoVanXem()
    {
        var m = Tao();
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-1));
        await m.Svc.DatAnAsync(CoHang, Lop.Id, true);

        var hs = await m.Svc.CuaHocSinhAsync(An, Lop.Id);
        Assert.True(hs.An);
        Assert.Null(hs.Tong);
        Assert.Null(hs.TuanNay);
        Assert.True((await m.Svc.LopCuaHocSinhAsync(An)).Single().An);

        var tc = await m.Svc.CuaThayCoAsync(CoHang, Lop.Id);
        Assert.True(tc.An);
        Assert.Equal(1, tc.Tong.Single(d => d.UserId == HsAn).Diem);

        await m.Svc.DatAnAsync(CoHang, Lop.Id, false);
        Assert.False((await m.Svc.CuaHocSinhAsync(An, Lop.Id)).An);
    }

    [Fact]
    public async Task AnXepHangStore_GhiFileVaDocLai()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "xep-hang-" + Guid.NewGuid().ToString("N"));
        try
        {
            var f = Path.Combine(thuMuc, "xep-hang-an.json");
            var lop = Guid.NewGuid();
            new AnXepHangStore(f).Dat(lop, true);
            Assert.True(new AnXepHangStore(f).An(lop));
            new AnXepHangStore(f).Dat(lop, false);
            Assert.False(new AnXepHangStore(f).An(lop));
        }
        finally { if (Directory.Exists(thuMuc)) Directory.Delete(thuMuc, true); }
        await Task.CompletedTask;
    }

    // ---------- Quyền thầy cô ----------

    [Fact]
    public async Task ThayCoKhongPhuTrach_Bi403_KhongDoiDuocAn()
    {
        var m = Tao();
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.CuaThayCoAsync(ThayKhac, Lop.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.DatAnAsync(ThayKhac, Lop.Id, true))).Status);
        Assert.False(m.An.An(Lop.Id));
    }

    [Fact]
    public async Task HocSinhGoiApiThayCo_Bi403_ThayCoGoiApiHocSinh_Bi403()
    {
        var m = Tao();
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.CuaThayCoAsync(An, Lop.Id))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.DatAnAsync(An, Lop.Id, true))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.HuyHieuHocVienAsync(An, Lop.Id, HsAn))).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.CuaHocSinhAsync(CoHang, Lop.Id))).Status);
    }

    [Fact]
    public async Task QuanTri_XemMoiLop_KeCaLopDaKetThuc()
    {
        var m = Tao();
        var ketThuc = m.Qldt.LopKetThuc[Admin][0];
        Assert.Equal(ketThuc.Id, (await m.Svc.CuaThayCoAsync(QuanTri, ketThuc.Id)).LopId);
        Assert.Equal(404, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.CuaThayCoAsync(QuanTri, Guid.NewGuid()))).Status);
    }

    [Fact]
    public async Task ThayCoXemHuyHieuHocVien_ChiHocVienTrongLop_KhongDanhDauDaBao()
    {
        var m = Tao();
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-1));

        var hh = await m.Svc.HuyHieuHocVienAsync(CoHang, Lop.Id, HsAn);
        Assert.True(hh.Single(h => h.Id == "bai-dung-1").Dat);
        Assert.Empty(m.HhStore.Lay(HsAn));   // thầy cô xem: em vẫn nhận thông báo khi tự xem
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiHoiDap>(() => m.Svc.HuyHieuHocVienAsync(CoHang, Lop.Id, HsNgoai))).Status);

        var bang = await m.Svc.CuaThayCoAsync(CoHang, Lop.Id);
        Assert.True(bang.SoHuyHieu[HsAn] >= 1);
    }

    // ---------- Huy hiệu ----------

    [Fact]
    public void HuyHieu_DatMotLan_ThongBaoMotLan()
    {
        var m = Tao();
        Assert.DoesNotContain(m.HuyHieu.Xem(HsAn, null, ghiNhan: true), h => h.Dat);

        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-1));
        var lan1 = m.HuyHieu.Xem(HsAn, null, ghiNhan: true);
        var dau = lan1.Single(h => h.Id == "bai-dung-1");
        Assert.True(dau.Dat && dau.Moi);
        Assert.Equal(BayGio.AddHours(-1), dau.DatLuc);   // lúc đạt = lần đúng đầu tiên

        var lan2 = m.HuyHieu.Xem(HsAn, null, ghiNhan: true);
        Assert.True(lan2.Single(h => h.Id == "bai-dung-1").Dat);
        Assert.DoesNotContain(lan2, h => h.Moi);
        Assert.Single(m.HhStore.Lay(HsAn).Keys, k => k == "bai-dung-1");
    }

    [Fact]
    public void HuyHieu_TienTrinhVaDungNgayLanDau()
    {
        var m = Tao();
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-3));                  // đúng ngay lần đầu
        Dung(m.Nop, HsAn, "n1b", BayGio.AddHours(-2), "WA");
        Dung(m.Nop, HsAn, "n1b", BayGio.AddHours(-1));                  // đúng ở lần thứ hai

        var hh = m.HuyHieu.Xem(HsAn, null, ghiNhan: false);
        var muoi = hh.Single(h => h.Id == "bai-dung-10");
        Assert.Equal((2, 10, false), (muoi.HienTai, muoi.Moc, muoi.Dat));
        Assert.Null(muoi.DatLuc);
        Assert.Equal(1, hh.Single(h => h.Id == "dung-ngay-5").HienTai);
    }

    [Fact]
    public void HuyHieu_TronChuong_ChiChuongDuocHoc()
    {
        var m = Tao();
        Dung(m.Nop, HsAn, "n2a", BayGio.AddHours(-2));   // trọn Newbie 2 (1 bài)
        Dung(m.Nop, HsAn, "sql1", BayGio.AddHours(-1));  // trọn SQL nhưng khoá không mở chương SQL

        var muc = QuyenMuc.MoRongNhom(["Newbie"], Kho());
        var tron = m.HuyHieu.Xem(HsAn, muc, ghiNhan: false).Single(h => h.Id == "tron-chuong-1");
        Assert.True(tron.Dat);
        Assert.Equal(1, tron.HienTai);
        Assert.Equal(BayGio.AddHours(-2), tron.DatLuc);
        Assert.Equal(2, m.HuyHieu.Xem(HsAn, null, ghiNhan: false).Single(h => h.Id == "tron-chuong-1").HienTai);
    }

    [Fact]
    public void HuyHieu_TuLuc_KhongTinhBaiDaHoiRoboTruocKhiDung()
    {
        var m = Tao();
        // Hỏi Robo ở n1a trước khi đúng; n1b tự làm; hỏi Robo ở n2a sau khi đã đúng thì vẫn là tự lực.
        m.Phien.LayHoacTao(HsAn.ToString(), "n1a").DaHien.Add(new TinDaLuu(true, "em bí", BayGio.AddHours(-5), null));
        Dung(m.Nop, HsAn, "n1a", BayGio.AddHours(-4));
        Dung(m.Nop, HsAn, "n1b", BayGio.AddHours(-3));
        Dung(m.Nop, HsAn, "n2a", BayGio.AddHours(-2));
        m.Phien.LayHoacTao(HsAn.ToString(), "n2a").DaHien.Add(new TinDaLuu(true, "giải thích thêm", BayGio.AddHours(-1), null));

        Assert.Equal(2, m.HuyHieu.Xem(HsAn, null, ghiNhan: false).Single(h => h.Id == "tu-luc-10").HienTai);
    }

    [Fact]
    public void HuyHieuStore_GhiFile_DaCoThiKhongGhiLai()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "huy-hieu-" + Guid.NewGuid().ToString("N"));
        try
        {
            var u = Guid.NewGuid();
            Assert.Equal(["a"], new HuyHieuStore(thuMuc).GhiThem(u, [KeyValuePair.Create("a", BayGio)]));
            var doc = new HuyHieuStore(thuMuc);
            Assert.Equal(BayGio, doc.Lay(u)["a"]);
            Assert.Equal(["b"], doc.GhiThem(u, [KeyValuePair.Create("a", BayGio.AddDays(1)), KeyValuePair.Create("b", BayGio)]));
            Assert.Equal(BayGio, new HuyHieuStore(thuMuc).Lay(u)["a"]);   // ngày đạt cũ giữ nguyên
        }
        finally { if (Directory.Exists(thuMuc)) Directory.Delete(thuMuc, true); }
    }
}
