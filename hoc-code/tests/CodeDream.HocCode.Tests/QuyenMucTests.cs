using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocCode.Tests;

public class QuyenMucTests
{
    internal static readonly Guid HsAn = Guid.NewGuid(), HvAn = Guid.NewGuid(), Gv = Guid.NewGuid();
    internal static readonly NguoiDungHienTai An = new(HsAn, "Nguyễn An", VaiTroHocCode.HocSinh, HvAn);
    static readonly NguoiDungHienTai CoHang = new(Gv, "Cô Hằng", VaiTroHocCode.ThayCo, null);
    static readonly NguoiDungHienTai QuanTri = new(Guid.NewGuid(), "Admin", VaiTroHocCode.QuanTri, null);

    sealed class GioThu(DateTimeOffset bayGio) : TimeProvider
    {
        DateTimeOffset _bayGio = bayGio;
        public void Them(TimeSpan t) => _bayGio += t;
        public override DateTimeOffset GetUtcNow() => _bayGio;
    }

    static (QuyenMuc Q, QldtGia Qldt, GioThu Gio) Tao(List<string>? muc)
    {
        var qldt = new QldtGia();
        qldt.HocSinh[HsAn] = new(HvAn, "Nguyễn An", [], muc);
        var gio = new GioThu(new DateTimeOffset(2026, 11, 18, 8, 0, 0, TimeSpan.Zero));
        return (new QuyenMuc(qldt, gio, NullLogger<QuyenMuc>.Instance), qldt, gio);
    }

    [Fact]
    public async Task ThayCo_QuanTri_ChuaDangNhap_KhongGioiHan_KhongHoiQldt()
    {
        var (q, qldt, _) = Tao(["newbie-c1"]);
        Assert.Null(await q.MucDuocHocAsync(CoHang));
        Assert.Null(await q.MucDuocHocAsync(QuanTri));
        Assert.Null(await q.MucDuocHocAsync(null));
        Assert.Equal(0, qldt.SoLanHoiHocSinh);
    }

    [Fact]
    public async Task HocSinh_LayDanhSachTuQldt()
    {
        var (q, _, _) = Tao(["newbie-c1", "sql-c01"]);
        var muc = await q.MucDuocHocAsync(An);
        Assert.NotNull(muc);
        Assert.True(muc!.SetEquals(["newbie-c1", "sql-c01"]));
    }

    [Fact]
    public async Task HocSinh_KhoaHocKhongGioiHan_LaNull()
    {
        var (q, _, _) = Tao(null);
        Assert.Null(await q.MucDuocHocAsync(An));
    }

    [Fact]
    public async Task GiuTrongBoNho60Giay_RoiHoiLai()
    {
        var (q, qldt, gio) = Tao(["newbie-c1"]);
        await q.MucDuocHocAsync(An);
        gio.Them(TimeSpan.FromSeconds(59));
        qldt.HocSinh[HsAn] = qldt.HocSinh[HsAn] with { MucHocCode = ["basic-c01"] };
        Assert.Contains("newbie-c1", (await q.MucDuocHocAsync(An))!);
        Assert.Equal(1, qldt.SoLanHoiHocSinh);
        gio.Them(TimeSpan.FromSeconds(2));
        var moi = await q.MucDuocHocAsync(An);
        Assert.Equal(2, qldt.SoLanHoiHocSinh);
        Assert.True(moi!.SetEquals(["basic-c01"]));
    }

    [Fact]
    public async Task QldtLoi_DungKetQuaCu()
    {
        var (q, qldt, gio) = Tao(["newbie-c1"]);
        await q.MucDuocHocAsync(An);
        qldt.LoiTam = 502; // QLĐT lỗi tạm thời
        gio.Them(TimeSpan.FromMinutes(5));
        var muc = await q.MucDuocHocAsync(An);
        Assert.True(muc!.SetEquals(["newbie-c1"]));
    }

    [Fact]
    public async Task TaiKhoanChuaGanHocVien_404_KhongMoBaiNao()
    {
        var (q, qldt, _) = Tao(["newbie-c1"]);
        qldt.HocSinh.Remove(HsAn); // QLĐT trả 404: tài khoản chưa gắn hồ sơ học viên
        var muc = await q.MucDuocHocAsync(An);
        Assert.NotNull(muc);
        Assert.Empty(muc!);
        Assert.False(QuyenMuc.DuocHoc(muc, "newbie-c1"));
    }

    [Fact]
    public async Task QldtLoiTam_ChuaCoKetQuaCu_BaoChuaTaiDuoc_KhongGhiNho()
    {
        var (q, qldt, _) = Tao(["newbie-c1"]);
        qldt.LoiTam = 502;
        await Assert.ThrowsAsync<ChuaTaiDuocQuyenException>(() => q.MucDuocHocAsync(An));
        qldt.LoiTam = null; // QLĐT chạy lại: hỏi lại ngay, không bị khoá 60 giây
        Assert.True((await q.MucDuocHocAsync(An))!.SetEquals(["newbie-c1"]));
    }

    [Fact]
    public async Task HocVienChuaVaoLop_DanhSachRong_KhongThayChuongNao()
    {
        var (q, _, _) = Tao([]); // QLĐT trả muc_hoc_code = [] cho học viên chưa vào lớp nào
        var muc = await q.MucDuocHocAsync(An);
        Assert.False(QuyenMuc.DuocHoc(muc, "newbie-c1"));
        Assert.True(QuyenMuc.DuocHoc(muc, null)); // bài làm quen (không thuộc chương) vẫn mở
    }

    [Fact]
    public async Task DuocHocBai_TheoChuong_BaiLeLuonDuoc()
    {
        var (q, _, _) = Tao(["newbie-c1"]);
        BaiHoc Bai(string id, string? chuong) => new(id, id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, [], Chuong: chuong);
        var s = new BaiHocStore([Bai("a", "newbie-c1"), Bai("b", "sql-c01"), Bai("le", null)]);
        Assert.True(await q.DuocHocBaiAsync(An, s, "a"));
        Assert.False(await q.DuocHocBaiAsync(An, s, "b"));
        Assert.True(await q.DuocHocBaiAsync(An, s, "le"));
        Assert.True(await q.DuocHocBaiAsync(An, s, "khong-co")); // để endpoint báo "không có bài"
        Assert.True(await q.DuocHocBaiAsync(CoHang, s, "b"));
    }

    [Fact]
    public async Task DanhSachRong_KhongMoChuongNao()
    {
        var (q, _, _) = Tao([]);
        var muc = await q.MucDuocHocAsync(An);
        Assert.False(QuyenMuc.DuocHoc(muc, "newbie-c1"));
        Assert.True(QuyenMuc.DuocHoc(muc, null));
    }
}

public class ChuongTichHopTests
{
    [Theory]
    [InlineData("Toán và Python · Phần A · Chương 1. Số học", "Toán và Python", "Phần A · Chương 1. Số học")]
    [InlineData("Toán và Python · Đề kiểm tra", "Toán và Python", "Đề kiểm tra")]
    [InlineData("SQL · Chương 4. Nối bảng (JOIN)", "SQL · Cơ sở dữ liệu", "Chương 4. Nối bảng (JOIN)")]
    [InlineData("Newbie · Chương 1. Nhập - Xuất", "Newbie", "Chương 1. Nhập - Xuất")]
    [InlineData("Basic · Chương 10. Stack", "Basic", "Chương 10. Stack")]
    [InlineData("Đề thi HSG THCS 2023-2024", "Đề thi", "Đề thi HSG THCS 2023-2024")]
    public void NhomVaTenNgan_GiongIndexHtml(string ten, string nhom, string tenNgan)
    {
        Assert.Equal(nhom, ChuongTichHop.NhomCua(ten));
        Assert.Equal(tenNgan, ChuongTichHop.TenNgan(ten));
    }

    [Fact]
    public void DanhSach_TheoThuTu_KemSoBai()
    {
        ChuongHoc Ch(string id, string ten, int thuTu) => new(id, ten, thuTu, "cap2", new Dictionary<string, string>(), []);
        BaiHoc Bai(string id, string chuong) => new(id, id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, [], Chuong: chuong);
        var s = new BaiHocStore([Bai("a", "newbie-c1"), Bai("b", "newbie-c1"), Bai("c", "tp-a1")],
            chuong: [Ch("newbie-c1", "Newbie · Chương 1. Nhập - Xuất", 1), Ch("tp-a1", "Toán và Python · Phần A · Chương 1. Số học", -20),
                Ch("hsg", "Đề thi HSG", 200)]);
        var ds = ChuongTichHop.DanhSach(s);
        Assert.Equal(["tp-a1", "newbie-c1", "hsg"], ds.Select(c => c.Id));
        Assert.Equal(new ChuongChoQldt("newbie-c1", "Chương 1. Nhập - Xuất", "Newbie · Chương 1. Nhập - Xuất", "Newbie", 1, 2), ds[1]);
        Assert.Equal(0, ds[2].SoBai);
    }

    [Fact]
    public async Task TickTheoNhom_MoMoiChuongCuaNhom()
    {
        ChuongHoc Ch(string id, string ten, int thuTu) => new(id, ten, thuTu, "cap2", new Dictionary<string, string>(), []);
        var s = new BaiHocStore([], chuong: [Ch("newbie-c1", "Newbie · Chương 1", 1), Ch("newbie-c2", "Newbie · Chương 2", 2),
            Ch("tp-a1", "Toán và Python · Phần A · Chương 1", 3), Ch("sql-c01", "SQL · Chương 1", 4)]);
        var qldt = new QldtGia();
        qldt.HocSinh[QuyenMucTests.HsAn] = new(QuyenMucTests.HvAn, "Nguyễn An", [], ["Newbie", "sql-c01"]);
        var q = new QuyenMuc(qldt, TimeProvider.System, NullLogger<QuyenMuc>.Instance, s);

        var muc = await q.MucDuocHocAsync(QuyenMucTests.An);

        Assert.True(QuyenMuc.DuocHoc(muc, "newbie-c1"));
        Assert.True(QuyenMuc.DuocHoc(muc, "newbie-c2"));
        Assert.True(QuyenMuc.DuocHoc(muc, "sql-c01"));   // id chương lẻ vẫn hiểu
        Assert.False(QuyenMuc.DuocHoc(muc, "tp-a1"));
    }
}
