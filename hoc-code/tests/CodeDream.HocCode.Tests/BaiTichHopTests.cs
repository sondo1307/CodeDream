using System.Text.Json;
using CodeDream.HocCode.AI;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using Microsoft.AspNetCore.Http;

namespace CodeDream.HocCode.Tests;

/// <summary>GET /api/tich-hop/qldt/bai: QLĐT lấy danh sách bài để chọn BTVN; khoá X-Tich-Hop-Key, không lộ test ẩn / lời giải.</summary>
public class BaiTichHopTests
{
    static ChuongHoc Ch(string id, string ten, int thuTu, int? soBaiDau = null) =>
        new(id, ten, thuTu, "cap2", new Dictionary<string, string>(), [], SoBaiDau: soBaiDau);

    static BaiHoc Bai(string id, string tieuDe, string? chuong, int thuTu) =>
        new(id, tieuDe, "mô tả", "cap2", "ĐỀ-BÀI-" + id, new Dictionary<string, string> { ["python"] = "# code" },
            [new("1 2", "VI-DU-" + id)], 3, [], Chuong: chuong, ThuTu: thuTu);

    static BaiHocStore Kho() => new(
        [Bai("tong", "Tổng hai số", "newbie-c1", 1), Bai("hieu", "Hiệu hai số", "newbie-c1", 2) with { SoHienThi = 6 }, Bai("le", "Bài làm quen", null, 0)],
        new Dictionary<string, IReadOnlyList<TestCongKhai>> { ["tong"] = [new("40 2", "BI-MAT-42")] },
        [Ch("newbie-c1", "Newbie · Chương 1. Nhập - Xuất", 1, soBaiDau: 5)]);

    [Fact]
    public void DanhSach_CoChuongVaBai_ChiTenVaViTri()
    {
        var ds = BaiTichHop.DanhSach(Kho());

        Assert.Equal(["newbie-c1"], ds.Chuong.Select(c => c.Id));
        Assert.Equal("Newbie", ds.Chuong[0].Nhom);
        Assert.Equal(["le", "tong", "hieu"], ds.Bai.Select(b => b.Id));
        Assert.Equal(new BaiChoQldt("hieu", "Hiệu hai số", "newbie-c1", 2, 6, null), ds.Bai[2]); // số hiển thị như sách (SoBaiDau của chương)
        Assert.Null(ds.Bai[0].Chuong);
    }

    [Fact]
    public void DanhSach_KhongLoTestAn_DeBai_ViDu_CodeMau()
    {
        var json = JsonSerializer.Serialize(BaiTichHop.DanhSach(Kho()), JsonSerializerOptions.Web);
        Assert.DoesNotContain("BI-MAT-42", json);
        Assert.DoesNotContain("ĐỀ-BÀI-", json);
        Assert.DoesNotContain("VI-DU-", json);
        Assert.DoesNotContain("# code", json);
        Assert.DoesNotContain("\"tests\"", json);
    }

    [Fact]
    public void DanhSach_GomBaiSoanQuaTrangSoanBai()
    {
        var kho = Kho();
        kho.PhuBanSoan(Bai("moi", "Bài thầy cô thêm", "newbie-c1", 3), [new("1", "BI-MAT-MOI")]);
        kho.PhuBanSoan(Bai("tong", "Tổng hai số (sửa)", "newbie-c1", 1), []);

        var ds = BaiTichHop.DanhSach(kho);

        Assert.Contains(ds.Bai, b => b.Id == "moi" && b.TieuDe == "Bài thầy cô thêm");
        Assert.Equal("Tổng hai số (sửa)", ds.Bai.Single(b => b.Id == "tong").TieuDe);
        Assert.Equal(3, ds.Chuong.Single().SoBai);
        Assert.DoesNotContain("BI-MAT-MOI", JsonSerializer.Serialize(ds));
    }

    static HttpContext Ctx(string? khoa)
    {
        var ctx = new DefaultHttpContext();
        if (khoa is not null) ctx.Request.Headers["X-Tich-Hop-Key"] = khoa;
        return ctx;
    }

    static int? MaLoi(IResult? r) => r is null ? null : ((IStatusCodeHttpResult)r).StatusCode;

    [Fact]
    public void Khoa_Dung_ChoQua_Sai_401_ChuaBat_503()
    {
        var keys = new ApiKeyFile { Qldt = new KhoaQldt { KhoaTichHop = "bi-mat" } };
        Assert.Null(KhoaTichHopQldt.KiemTra(Ctx("bi-mat"), keys));
        Assert.Equal(401, MaLoi(KhoaTichHopQldt.KiemTra(Ctx("sai"), keys)));
        Assert.Equal(401, MaLoi(KhoaTichHopQldt.KiemTra(Ctx(null), keys)));
        Assert.Equal(401, MaLoi(KhoaTichHopQldt.KiemTra(Ctx("bi-mat-dai-hon"), keys)));

        var chuaBat = new ApiKeyFile { Qldt = new KhoaQldt { KhoaTichHop = "" } };
        Assert.Equal(503, MaLoi(KhoaTichHopQldt.KiemTra(Ctx(""), chuaBat)));  // khoá rỗng không được coi là khớp
    }
}
