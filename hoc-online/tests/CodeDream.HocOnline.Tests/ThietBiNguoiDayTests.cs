using System.Text.RegularExpressions;
using CodeDream.HocOnline.LiveKit;

namespace CodeDream.HocOnline.Tests;

/// <summary>(mục 54) Thầy cô / quản trị vào lớp không bắt buộc có camera, micro.</summary>
public class ThietBiNguoiDayTests
{
    static readonly LiveKitOptions O = new() { ApiKey = "khoa", ApiSecret = "bi-mat-du-dai-de-ky-hs256-0123456789" };

    [Fact]
    public void Ma_nguoi_day_khong_gan_voi_cam_mic_van_nhan_va_chia_se_man_hinh_duoc()
    {
        // Máy chủ không đòi thiết bị: mã của người dạy không giới hạn nguồn phát (chỉ chia sẻ màn hình cũng được),
        // vẫn nhận track học sinh và gửi dữ liệu (chat, điều khiển lớp) dù không phát gì.
        var m = new MaTruyCap(O, TimeProvider.System);
        foreach (var vaiTro in new[] { "thay-co", "quan-tri" })
        {
            var video = Jwt.Than(m.Tao("gv-abc", "Cô Lan", QuyenPhong.NguoiDay("lop-1"), TimeSpan.FromHours(1), $"{{\"vaiTro\":\"{vaiTro}\"}}"))["video"]!;
            Assert.True((bool)video["roomJoin"]!);
            Assert.True((bool)video["canPublish"]!);
            Assert.True((bool)video["canSubscribe"]!);
            Assert.True((bool)video["canPublishData"]!);
            Assert.Null(video["canPublishSources"]);
        }
        // Học sinh giữ nguyên giới hạn cũ (cam, mic, màn hình).
        var hs = Jwt.Than(m.Tao("hv-abc", "An", QuyenPhong.HocSinh("lop-1"), TimeSpan.FromHours(1)))["video"]!;
        Assert.Equal(["camera", "microphone", "screen_share"], hs["canPublishSources"]!.AsArray().Select(n => (string)n!).ToArray());
    }

    static string? Web(string ten)
    {
        var goc = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        var f = Path.Combine(goc, "src", "CodeDream.HocOnline", "wwwroot", ten);
        return File.Exists(f) ? File.ReadAllText(f) : null;   // chạy ngoài repo: bỏ qua
    }

    [Fact]
    public void Trang_giao_vien_nap_thiet_bi_truoc_giao_vien_va_co_cho_hien_trang_thai()
    {
        var html = Web("giao-vien.html");
        if (html is null) return;
        var tb = html.IndexOf("<script src=\"/thiet-bi.js\"></script>", StringComparison.Ordinal);
        var gv = html.IndexOf("<script src=\"/giao-vien.js\"></script>", StringComparison.Ordinal);
        Assert.True(tb > 0 && tb < gv, "thiet-bi.js phải nạp trước giao-vien.js");
        Assert.Contains("id=\"tt-thiet-bi\"", html);
        Assert.NotNull(Web("thiet-bi.js"));
        // Trang học sinh không đổi: không nạp thiet-bi.js.
        // (mục 56: bat-buoc-thiet-bi.js là tệp khác, nên kiểm đúng thẻ src="/thiet-bi.js".)
        Assert.DoesNotContain("src=\"/thiet-bi.js\"", Web("hoc-vien.html") ?? "");
    }

    [Fact]
    public void Giao_vien_js_khong_de_loi_thiet_bi_lam_hong_luong_vao_lop()
    {
        var js = Web("giao-vien.js");
        if (js is null) return;
        // Xin cam / mic đều bắt lỗi tại chỗ và chuyển thành trạng thái, không ném ra hàng đợi (thông báo lỗi thô).
        Assert.Matches(new Regex(@"catch \(err\) \{ loiThietBi\('cam', err, true\); return; \}"), js);    // bấm Bật camera
        Assert.Matches(new Regex(@"catch \(err\) \{ loiThietBi\('mic', err, true\); return; \}"), js);    // bấm Bật mic
        Assert.Matches(new Regex(@"catch \(err\) \{ loiThietBi\('cam', err, false\); return; \}"), js);   // tự bật cam lúc vào
        Assert.Contains("addEventListener?.('devicechange'", js);                                       // cắm thiết bị
        Assert.DoesNotContain("getUserMedia", js);
    }
}
