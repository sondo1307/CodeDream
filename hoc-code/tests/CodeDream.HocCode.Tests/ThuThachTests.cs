using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.ThuThach;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

/// <summary>Thử thách mỗi ngày: giao một bài mỗi ngày (giờ Việt Nam), giữ nguyên trong ngày, chuỗi ngày làm đúng.</summary>
public class ThuThachTests
{
    sealed class GioThu(DateTimeOffset bayGio) : TimeProvider
    {
        DateTimeOffset _bayGio = bayGio;
        public void Them(TimeSpan t) => _bayGio += t;
        public void Dat(DateTimeOffset t) => _bayGio = t;
        public override DateTimeOffset GetUtcNow() => _bayGio;
    }

    static BaiHoc Bai(string id, string chuong, int thuTu) =>
        new(id, id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, [], Chuong: chuong, ThuTu: thuTu);

    static ChuongHoc Chuong(string id, string ten, int thuTu) =>
        new(id, ten, thuTu, "cap2", new Dictionary<string, string>(), []);

    /// <summary>Newbie 3 chương (mỗi chương 3 bài), Basic 1 chương, Đề thi 1 chương.</summary>
    static BaiHocStore Kho() => new(
        [Bai("n1a", "newbie-c1", 1), Bai("n1b", "newbie-c1", 2), Bai("n1c", "newbie-c1", 3),
         Bai("n2a", "newbie-c2", 1), Bai("n2b", "newbie-c2", 2), Bai("n2c", "newbie-c2", 3),
         Bai("n3a", "newbie-c3", 1), Bai("n3b", "newbie-c3", 2), Bai("n3c", "newbie-c3", 3),
         Bai("b1a", "basic-c01", 1), Bai("hsg1", "hsg", 1)],
        chuong: [Chuong("newbie-c1", "Newbie · Chương 1. Nhập - Xuất", 10), Chuong("newbie-c2", "Newbie · Chương 2. Rẽ nhánh", 11),
                 Chuong("newbie-c3", "Newbie · Chương 3. Lặp", 12), Chuong("basic-c01", "Basic · Chương 1. Toán học", 20),
                 Chuong("hsg", "Đề thi HSG", 30)]);

    static readonly Guid U = Guid.Parse("11111111-2222-3333-4444-555555555555");
    // 9 giờ sáng 25/11/2026 giờ Việt Nam = 2 giờ sáng UTC.
    static readonly DateTimeOffset Sang = new(2026, 11, 25, 2, 0, 0, TimeSpan.Zero);

    static (ThuThachDichVu Tt, BaiNopStore Nop, GioThu Gio) Tao(BaiHocStore? kho = null)
    {
        var gio = new GioThu(Sang);
        var nop = new BaiNopStore(null, gio);
        return (new ThuThachDichVu(kho ?? Kho(), nop, new ThuThachStore(null), gio), nop, gio);
    }

    [Fact]
    public void ChuaLamBaiNao_GiaoBaiChuongDau_GiuNguyenTrongNgay()
    {
        var (tt, _, gio) = Tao();
        var kq = tt.Lay(U, null);
        Assert.Equal("2026-11-25", kq.Ngay);
        Assert.Equal("newbie-c1", kq.Bai!.Chuong);
        Assert.False(kq.DaXong);
        Assert.Equal(0, kq.Chuoi);
        gio.Them(TimeSpan.FromHours(14));   // 23 giờ cùng ngày
        Assert.Equal(kq.Bai.Id, tt.Lay(U, null).Bai!.Id);
    }

    [Fact]
    public void NgayTheoGioVietNam()
    {
        // 18 giờ UTC ngày 24 = 1 giờ sáng ngày 25 ở Việt Nam
        Assert.Equal(new DateOnly(2026, 11, 25), ThuThachDichVu.NgayCua(new DateTimeOffset(2026, 11, 24, 18, 0, 0, TimeSpan.Zero)));
        Assert.Equal(new DateOnly(2026, 11, 24), ThuThachDichVu.NgayCua(new DateTimeOffset(2026, 11, 24, 16, 59, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void LayBaiTrongCacChuongDaHocToi_UuTienBaiChuaLamDung_BoQuaDeThi()
    {
        var (tt, nop, _) = Tao();
        // Em đã nộp ở chương 2 (học tới chương 2), làm đúng hết chương 1 và n2a.
        foreach (var id in new[] { "n1a", "n1b", "n1c", "n2a" }) nop.Ghi(U, id, "cpp", "", "AC", 1, 1, 1);
        for (var i = 0; i < 40; i++)
        {
            var id = tt.Chon(U, new DateOnly(2026, 1, 1).AddDays(i), null);
            Assert.Contains(id, new[] { "n2b", "n2c" });
        }
        // Làm đúng hết chương đã học tới: mở sang chương kế tiếp.
        nop.Ghi(U, "n2b", "cpp", "", "AC", 1, 1, 1);
        nop.Ghi(U, "n2c", "cpp", "", "AC", 1, 1, 1);
        Assert.Equal("newbie-c3", Kho().Lay(tt.Chon(U, new DateOnly(2026, 1, 1), null)!)!.Chuong);
    }

    [Fact]
    public void ChiGiaoBaiChuongDuocHoc()
    {
        var (tt, _, _) = Tao();
        var muc = new HashSet<string> { "basic-c01" };
        Assert.Equal("b1a", tt.Lay(U, muc).Bai!.Id);
        Assert.Null(tt.Lay(Guid.NewGuid(), []).Bai);   // chưa được học chương nào: không có thử thách
    }

    [Fact]
    public void LamDungTrongNgay_TinhChuoi_BoNgayLaChuoiDut()
    {
        var (tt, nop, gio) = Tao();
        string LamBaiHomNay()
        {
            var id = tt.Lay(U, null).Bai!.Id;
            nop.Ghi(U, id, "cpp", "", "WA", 0, 1, 1);
            nop.Ghi(U, id, "cpp", "", "AC", 1, 1, 1);
            return id;
        }
        LamBaiHomNay();
        var kq = tt.Lay(U, null);
        Assert.True(kq.DaXong);
        Assert.Equal(1, kq.Chuoi);

        gio.Them(TimeSpan.FromDays(1));
        Assert.Equal(1, tt.Lay(U, null).Chuoi);   // hôm nay chưa làm: chuỗi vẫn tính tới hôm qua
        LamBaiHomNay();
        gio.Them(TimeSpan.FromDays(1));
        LamBaiHomNay();
        kq = tt.Lay(U, null);
        Assert.Equal(3, kq.Chuoi);
        Assert.True(kq.HuyHieu.Single(h => h.Moc == 3).Dat);

        gio.Them(TimeSpan.FromDays(2));            // bỏ một ngày
        kq = tt.Lay(U, null);
        Assert.Equal(0, kq.Chuoi);
        Assert.Equal(3, kq.ChuoiDaiNhat);
        Assert.Equal(3, kq.TongNgay);
        Assert.Equal(4, kq.Lich.Count);            // 25, 26, 27 (xong) và 29 (hôm nay, chưa xong) trong tháng 11
        Assert.Equal(3, kq.Lich.Count(n => n.Xong));
    }

    [Fact]
    public void LamDungBaiKhacHayLamSangHomSau_KhongTinh()
    {
        var (tt, nop, gio) = Tao();
        var id = tt.Lay(U, null).Bai!.Id;
        nop.Ghi(U, id == "n1a" ? "n1b" : "n1a", "cpp", "", "AC", 1, 1, 1);   // bài khác
        Assert.False(tt.Lay(U, null).DaXong);
        gio.Them(TimeSpan.FromDays(1));
        nop.Ghi(U, id, "cpp", "", "AC", 1, 1, 1);                           // bài hôm qua, làm hôm nay
        var kq = tt.Lay(U, null);
        Assert.Equal(0, kq.TongNgay);
        Assert.False(kq.Lich.Single(n => n.Ngay == "2026-11-25").Xong);
    }

    [Fact]
    public void DaXongRoiMaQuyenChuongDoi_GiuBaiVaNgayXong()
    {
        var (tt, nop, _) = Tao();
        var id = tt.Lay(U, null).Bai!.Id;
        nop.Ghi(U, id, "cpp", "x", "AC", 1, 1, 1);
        var kq = tt.Lay(U, ["basic-c01"]);   // QLĐT đổi quyền: không còn học được chương của bài hôm nay
        Assert.Equal(id, kq.Bai!.Id);
        Assert.True(kq.DaXong);
        Assert.Equal(1, kq.Chuoi);
    }

    [Fact]
    public void ChuaXongMaBaiKhongConHocDuoc_GiaoBaiKhac()
    {
        var (tt, _, _) = Tao();
        tt.Lay(U, null);
        Assert.Equal("b1a", tt.Lay(U, ["basic-c01"]).Bai!.Id);
    }

    [Fact]
    public void NgayOnLai_PhaiNopCodeMoi()
    {
        var kho = new BaiHocStore([Bai("n1a", "newbie-c1", 1)], chuong: [Chuong("newbie-c1", "Newbie · Chương 1. Nhập - Xuất", 10)]);
        var (tt, nop, gio) = Tao(kho);
        gio.Them(TimeSpan.FromDays(-3));
        nop.Ghi(U, "n1a", "cpp", "int main() { return 0; }", "AC", 1, 1, 1);   // đã làm đúng từ trước
        gio.Them(TimeSpan.FromDays(3));
        Assert.Equal("n1a", tt.Lay(U, null).Bai!.Id);                          // hết bài: ôn lại
        nop.Ghi(U, "n1a", "cpp", "int main()  {\n return 0; }", "AC", 1, 1, 1); // code cũ (khác dấu cách)
        Assert.False(tt.Lay(U, null).DaXong);
        nop.Ghi(U, "n1a", "python", "print(0)", "AC", 1, 1, 1);                 // cách giải mới
        Assert.True(tt.Lay(U, null).DaXong);
    }

    [Fact]
    public void NopSatNuaDem_TinhTheoLucBamNop()
    {
        var (tt, nop, gio) = Tao();
        gio.Dat(new DateTimeOffset(2026, 11, 25, 16, 59, 55, TimeSpan.Zero));   // 23:59:55 giờ Việt Nam
        var id = tt.Lay(U, null).Bai!.Id;
        var lucBam = gio.GetUtcNow();
        gio.Them(TimeSpan.FromSeconds(8));                                       // chấm xong sau nửa đêm
        nop.Ghi(U, id, "cpp", "x", "AC", 1, 1, 1, lucBam);
        Assert.Equal(1, tt.Lay(U, null).Chuoi);                                  // ngày 25 xong, hôm nay (26) chưa làm
        Assert.True(tt.Lay(U, null, "2026-11").Lich.Single(n => n.Ngay == "2026-11-25").Xong);
    }

    [Fact]
    public void FileHong_GiuLaiBanHong_KhongGhiDeMat()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "thu-thach-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(thuMuc);
            File.WriteAllText(Path.Combine(thuMuc, U.ToString("N") + ".json"), "{\"2026-11-20\":\"n1a\",");   // ghi dở
            var gio = new GioThu(Sang);
            new ThuThachDichVu(Kho(), new BaiNopStore(null, gio), new ThuThachStore(thuMuc), gio).Lay(U, null);
            Assert.Single(Directory.GetFiles(thuMuc, "*.hong-*"));
        }
        finally { Directory.Delete(thuMuc, true); }
    }

    [Fact]
    public void LichTheoThang()
    {
        var (tt, _, gio) = Tao();
        tt.Lay(U, null);
        gio.Dat(new DateTimeOffset(2026, 12, 2, 2, 0, 0, TimeSpan.Zero));
        tt.Lay(U, null);
        Assert.Equal(["2026-12-02"], tt.Lay(U, null).Lich.Select(n => n.Ngay));
        var t11 = tt.Lay(U, null, "2026-11");
        Assert.Equal("2026-11", t11.Thang);
        Assert.Equal(["2026-11-25"], t11.Lich.Select(n => n.Ngay));
    }

    [Fact]
    public void GhiXuongFile_MoLaiVanGiuBaiDaGiao()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "thu-thach-" + Guid.NewGuid().ToString("N"));
        try
        {
            var gio = new GioThu(Sang);
            var nop = new BaiNopStore(null, gio);
            var id = new ThuThachDichVu(Kho(), nop, new ThuThachStore(thuMuc), gio).Lay(U, null).Bai!.Id;
            nop.Ghi(U, "n1a", "cpp", "", "AC", 1, 1, 1);   // vùng chọn đổi, nhưng bài hôm nay đã giao thì giữ
            nop.Ghi(U, "n1b", "cpp", "", "AC", 1, 1, 1);
            Assert.Equal(id, new ThuThachDichVu(Kho(), nop, new ThuThachStore(thuMuc), gio).Lay(U, null).Bai!.Id);
        }
        finally { Directory.Delete(thuMuc, true); }
    }
}
