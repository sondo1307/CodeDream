using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class TienDoBaiTichHopTests
{
    static readonly Guid An = Guid.NewGuid(), Binh = Guid.NewGuid();

    static BaiHoc Bai(string id) => new(id, "Bài " + id, "", "cap2", "đề", new Dictionary<string, string>(), [], 3, []);

    [Fact]
    public void DemXongTheoBaiDuocGiao_BaiNgoaiDanhSachKhongTinh()
    {
        var nop = new BaiNopStore(null);
        nop.Ghi(An, "a", "python", "x", "AC", 3, 3, 5);
        nop.Ghi(An, "b", "python", "x", "WA", 1, 3, 5);
        nop.Ghi(An, "ngoai", "python", "x", "AC", 3, 3, 5);
        var kho = new BaiHocStore([Bai("a"), Bai("b"), Bai("c")]);

        var kq = TienDoBaiTichHop.Tinh(new TienDoBaiYeuCau([An, Binh, An], ["a", "b", " c ", "a", "khong-co"]), nop, kho);

        Assert.Equal(2, kq.Count); // trùng tài khoản gộp lại
        var an = kq.Single(x => x.UserId == An);
        Assert.Equal(1, an.Xong);
        Assert.Equal(4, an.Tong); // a, b, c, khong-co (mã trùng bỏ, khoảng trắng cắt)
        Assert.Equal(["dung", "sai", "chua", "chua"], an.Bai.Select(x => x.TrangThai));
        Assert.Null(an.Bai.Single(x => x.BaiId == "khong-co").TieuDe);
        Assert.Equal("Bài c", an.Bai.Single(x => x.BaiId == "c").TieuDe);

        var binh = kq.Single(x => x.UserId == Binh);
        Assert.Equal(0, binh.Xong);
    }

    [Fact]
    public void QuaNhieuTaiKhoan_BaoLoi()
    {
        var ids = Enumerable.Range(0, TienDoBaiTichHop.SoTaiKhoanToiDa + 1).Select(_ => Guid.NewGuid()).ToList();
        Assert.Throws<ArgumentException>(() =>
            TienDoBaiTichHop.Tinh(new TienDoBaiYeuCau(ids, ["a"]), new BaiNopStore(null), new BaiHocStore([])));
    }
}
