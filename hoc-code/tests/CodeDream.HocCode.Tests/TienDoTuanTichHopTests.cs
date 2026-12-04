using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

public class TienDoTuanTichHopTests
{
    static readonly Guid An = Guid.NewGuid(), Binh = Guid.NewGuid();
    // Thứ Tư 2026-12-02 10:00 giờ VN → tuần hiện tại bắt đầu thứ Hai 2026-11-30.
    static readonly DateTimeOffset BayGio = new(2026, 12, 2, 10, 0, 0, TimeSpan.FromHours(7));
    static DateTimeOffset Vn(int thang, int ngay, int gio = 12, int phut = 0) => new(2026, thang, ngay, gio, phut, 0, TimeSpan.FromHours(7));

    [Fact]
    public void TuanLaThuHaiGioVn_CuDenMoi_MacDinh8Tuan()
    {
        var kq = TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An], null, null), new BaiNopStore(null), BayGio);
        Assert.Equal(8, kq.Tuan.Count);
        Assert.Equal("2026-11-30", kq.Tuan[^1]);
        Assert.Equal("2026-10-12", kq.Tuan[0]);
        Assert.Equal(8, kq.HocSinh[An].Count);
        Assert.All(kq.HocSinh[An], t => Assert.Equal(new TienDoMotTuan(0, 0), t));
    }

    [Fact]
    public void ChuNhatToiGioVn_VanLaTuanCu_DauTuanTinhTuThuHai()
    {
        // 30/11 00:30 giờ VN = 29/11 17:30 UTC: vẫn thuộc tuần bắt đầu 30/11 (tính theo giờ VN, không theo UTC).
        var bayGio = new DateTimeOffset(2026, 11, 29, 17, 30, 0, TimeSpan.Zero);
        var kq = TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An], null, 2), new BaiNopStore(null), bayGio);
        Assert.Equal(["2026-11-23", "2026-11-30"], kq.Tuan);
        Assert.Equal(new DateOnly(2026, 11, 23), TienDoTuanTichHop.ThuHai(new DateOnly(2026, 11, 29)));   // Chủ nhật
    }

    [Fact]
    public void DemLanNopVaBaiDungLanDau()
    {
        var nop = new BaiNopStore(null);
        nop.Ghi(An, "a", "python", "x", "WA", 1, 3, 5, Vn(11, 22, 23, 59));   // Chủ nhật 22/11 23:59 VN: tuần 16/11
        nop.Ghi(An, "a", "python", "x", "AC", 3, 3, 5, Vn(11, 24));           // tuần 23/11: đúng lần đầu
        nop.Ghi(An, "a", "python", "x", "AC", 3, 3, 5, Vn(11, 30));           // tuần 30/11: đúng lại, không tính "mới"
        nop.Ghi(An, "b", "python", "x", "AC", 3, 3, 5, Vn(12, 1));            // tuần 30/11: đúng lần đầu
        nop.Ghi(An, "c", "python", "x", "AC", 3, 3, 5, Vn(9, 1));             // trước tuần đầu: không tính tuần nào
        nop.Ghi(An, "c", "python", "x", "AC", 3, 3, 5, Vn(12, 1));            // c đã đúng từ trước: không phải "đúng mới"

        var kq = TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An, Binh, An], [], 3), nop, BayGio);

        Assert.Equal(["2026-11-16", "2026-11-23", "2026-11-30"], kq.Tuan);
        Assert.Equal(2, kq.HocSinh.Count);   // trùng tài khoản gộp lại
        Assert.Equal([new(1, 0), new(1, 1), new(3, 1)], kq.HocSinh[An]);
        Assert.Equal([new(0, 0), new(0, 0), new(0, 0)], kq.HocSinh[Binh]);
    }

    [Fact]
    public void LocTheoBai()
    {
        var nop = new BaiNopStore(null);
        nop.Ghi(An, "a", "python", "x", "AC", 3, 3, 5, Vn(12, 1));
        nop.Ghi(An, "b", "python", "x", "WA", 0, 3, 5, Vn(12, 1));
        var kq = TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An], [" b ", "khong-co"], 1), nop, BayGio);
        Assert.Equal([new TienDoMotTuan(1, 0)], kq.HocSinh[An]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(27)]
    public void SoTuanNgoaiKhoang_BaoLoi(int soTuan) =>
        Assert.Throws<ArgumentException>(() => TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An], null, soTuan), new BaiNopStore(null), BayGio));

    [Fact]
    public void QuaNhieuTaiKhoan_BaoLoi()
    {
        var ids = Enumerable.Range(0, TienDoTuanTichHop.SoTaiKhoanToiDa + 1).Select(_ => Guid.NewGuid()).ToList();
        Assert.Throws<ArgumentException>(() => TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau(ids, null, null), new BaiNopStore(null), BayGio));
    }

    [Fact]
    public void JsonDungTenTruongCamelCase()
    {
        var kq = TienDoTuanTichHop.Tinh(new TienDoTuanYeuCau([An], null, 1), new BaiNopStore(null), BayGio);
        var json = System.Text.Json.JsonSerializer.Serialize(kq, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        Assert.Equal($$$"""{"tuan":["2026-11-30"],"hocSinh":{"{{{An}}}":[{"soNop":0,"soDungMoi":0}]}}""", json);
        var yc = System.Text.Json.JsonSerializer.Deserialize<TienDoTuanYeuCau>("""{"userIds":["00000000-0000-0000-0000-000000000001"],"baiIds":null,"soTuan":4}""",
            new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))!;
        Assert.Equal(4, yc.SoTuan);
        Assert.Single(yc.UserIds!);
    }
}
