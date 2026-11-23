using System.Security.Claims;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Tests;

public class QuyenTests
{
    [Theory]
    [InlineData(new[] { "admin" }, "quan-tri")]
    [InlineData(new[] { "admin", "giao_vien" }, "quan-tri")]
    [InlineData(new[] { "giao_vien" }, "thay-co")]
    [InlineData(new[] { "tro_giang" }, "thay-co")]
    [InlineData(new[] { "quan_ly" }, "thay-co")]
    [InlineData(new[] { "hoc_sinh" }, "hoc-sinh")]
    [InlineData(new[] { "hoc_sinh", "tro_giang" }, "thay-co")]
    [InlineData(new[] { "phu_huynh" }, null)]
    [InlineData(new[] { "sale", "ke_toan" }, null)]
    [InlineData(new string[0], null)]
    public void Doi_vai_tro_qldt(string[] qldt, string? mongDoi) => Assert.Equal(mongDoi, VaiTro.TuQldt(qldt));

    [Fact]
    public void Claim_cookie_doc_lai_duoc_va_danh_tinh_dung_dang()
    {
        var hv = Guid.NewGuid();
        var nd = new NguoiDung(Guid.NewGuid(), "Bé An", VaiTro.HocSinh, hv);
        var p = nd.ThanhPrincipal("Cookies");
        Assert.Equal(nd, NguoiDung.Tu(p));
        Assert.Equal("Bé An", p.Identity!.Name);
        Assert.Equal("hv-" + hv.ToString("N"), nd.DanhTinh);
        Assert.Equal(35, nd.DanhTinh.Length);

        var gv = new NguoiDung(Guid.NewGuid(), "Thầy B", VaiTro.QuanTri, null);
        Assert.True(gv.LaNguoiDay);
        Assert.Equal("gv-" + gv.UserId.ToString("N"), gv.DanhTinh);
    }

    [Fact]
    public void Claim_thieu_hoac_vai_tro_la_thi_khong_nhan()
    {
        Assert.Null(NguoiDung.Tu(new ClaimsPrincipal(new ClaimsIdentity())));
        Assert.Null(NguoiDung.Tu(new NguoiDung(Guid.NewGuid(), "X", "phu-huynh", null).ThanhPrincipal("c")));
        Assert.Null(NguoiDung.Tu(new NguoiDung(Guid.NewGuid(), "X", VaiTro.HocSinh, null).ThanhPrincipal("c")));
    }

    static LopQldt Lop(Guid id, string? hinhThuc) => new(id, "Lớp", null, "dang_hoc", null, null, null, null, hinhThuc);

    [Fact]
    public void Vao_lop_kiem_lop_cua_minh_va_hinh_thuc_online()
    {
        var a = Guid.NewGuid(); var b = Guid.NewGuid(); var c = Guid.NewGuid();
        var ds = new[] { Lop(a, "online"), Lop(b, "offline"), Lop(c, null) };
        Assert.Equal(a, QuyenLop.Chon(ds, a).Id);
        Assert.Equal(c, QuyenLop.Chon(ds, c).Id); // QLĐT cũ chưa có hinh_thuc
        Assert.Equal(403, Assert.Throws<LoiApi>(() => QuyenLop.Chon(ds, b)).Status);
        Assert.Equal(404, Assert.Throws<LoiApi>(() => QuyenLop.Chon(ds, Guid.NewGuid())).Status);
    }

    [Fact]
    public void Chi_nguoi_day_chi_hoc_sinh()
    {
        var lop = Lop(Guid.NewGuid(), "online");
        var hs = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "A", VaiTro.HocSinh, Guid.NewGuid()), lop);
        var gv = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "B", VaiTro.ThayCo, null), lop);
        Assert.Equal(403, Assert.Throws<LoiApi>(hs.ChiNguoiDay).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(gv.ChiHocSinh).Status);
        hs.ChiHocSinh();
        gv.ChiNguoiDay();
    }
}
