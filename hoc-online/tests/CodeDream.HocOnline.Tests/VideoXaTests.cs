using System.Text.RegularExpressions;

namespace CodeDream.HocOnline.Tests;

/// <summary>(mục 55) "Máy mình không hiện cam của người khác": video từ xa ở trang người dạy và học sinh.
/// Logic thuần (VideoXa) kiểm bằng nhan-dien-web/test/video-xa.test.mjs; ở đây kiểm các trang dùng đúng nó.</summary>
public class VideoXaTests
{
    static string? Web(string ten)
    {
        var goc = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        var f = Path.Combine(goc, "src", "CodeDream.HocOnline", "wwwroot", ten);
        return File.Exists(f) ? File.ReadAllText(f) : null;   // chạy ngoài repo: bỏ qua
    }

    static void NapTruoc(string html, string truoc, string sau)
    {
        var a = html.IndexOf($"<script src=\"/{truoc}\"></script>", StringComparison.Ordinal);
        var b = html.IndexOf($"<script src=\"/{sau}\"></script>", StringComparison.Ordinal);
        Assert.True(a > 0 && a < b, $"{truoc} phải nạp trước {sau}");
    }

    [Fact]
    public void Hai_trang_lop_nap_video_xa_truoc_script_cua_trang()
    {
        var gv = Web("giao-vien.html");
        var hs = Web("hoc-vien.html");
        if (gv is null || hs is null) return;
        Assert.NotNull(Web("video-xa.js"));
        NapTruoc(gv, "video-xa.js", "giao-vien.js");
        NapTruoc(hs, "video-xa.js", "hoc-vien.js");
        Assert.Contains("id=\"cam-gv-khac\"", gv);
    }

    [Fact]
    public void Nguoi_day_nhan_va_hien_cam_cua_nguoi_day_khac()
    {
        var js = Web("giao-vien.js");
        if (js is null) return;
        // Trước đây chỉ nhận tiếng + màn hình của thầy cô khác: hai thầy cô / quản trị cùng lớp không thấy cam của nhau.
        Assert.Contains("VideoXa.nhanTuNguoiDayKhac(", js);
        Assert.DoesNotContain("can = (ph.key === phongDung && pub.kind === LK.Track.Kind.Audio) || manGv;", js);
        Assert.Contains("function veCamGvKhac()", js);
        // Cam bật / tắt / tạm tắt của thầy cô khác đều vẽ lại ô.
        Assert.Matches(new Regex(@"E\.TrackSubscribed[\s\S]{0,200}laGiaoVien\(p\)\) veCamGvKhac\(\)"), js);
        Assert.Matches(new Regex(@"E\.TrackMuted, \(pub, p\) => \{[^\n]*veCamGvKhac\(\)"), js);
        Assert.Matches(new Regex(@"E\.TrackUnmuted, \(pub, p\) => \{[^\n]*veCamGvKhac\(\)"), js);
        Assert.Matches(new Regex(@"E\.TrackUnsubscribed, \(track, pub, p\) => \{[^\n]*veCamGvKhac\(\)"), js);
    }

    [Fact]
    public void Hoc_sinh_gan_lai_cam_giao_vien_sau_khi_o_bi_go_srcObject()
    {
        var js = Web("hoc-vien.js");
        if (js is null) return;
        // Lỗi cũ: chỉ kiểm attachedElements nên ô #cam-gv đã bị gỡ srcObject không bao giờ được gắn lại (ô đen).
        Assert.DoesNotContain("if (!camGv.attachedElements.includes(v)) camGv.attach(v);", js);
        Assert.Contains("if (VideoXa.canGanLai(track, v)) track.attach(v);", js);
        Assert.Contains("VideoXa.chonCamGv(", js);
    }
}
