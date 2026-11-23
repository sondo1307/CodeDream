using System.Text;
using System.Text.Json.Nodes;
using CodeDream.HocOnline.LiveKit;

namespace CodeDream.HocOnline.Tests;

public class MaTruyCapTests
{
    static readonly LiveKitOptions O = new() { ApiKey = "khoa", ApiSecret = "bi-mat-du-dai-de-ky-hs256-0123456789" };

    [Fact]
    public void Tao_roi_doc_lai_duoc_danh_tinh_va_phong()
    {
        var m = new MaTruyCap(O, new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56)));
        var jwt = m.Tao("hv-1", "An", new QuyenPhong("lop-ABC", NguonDuocPhat: ["camera", "screen_share"]), TimeSpan.FromHours(1));
        Assert.Equal(("hv-1", "lop-ABC"), m.Doc(jwt));
        var than = Jwt.Than(jwt);
        Assert.Equal("khoa", (string?)than["iss"]);
        Assert.Equal("lop-ABC", (string?)than["video"]!["room"]);
        Assert.Equal(["camera", "screen_share"], than["video"]!["canPublishSources"]!.AsArray().Select(x => (string)x!));
        Assert.Null(than["video"]!["roomAdmin"]);
    }

    [Fact]
    public void Ma_quan_tri_co_quyen_quan_tri_va_tao_phong_nhung_khong_vao_phong()
    {
        var m = new MaTruyCap(O, TimeProvider.System);
        var video = Jwt.Than(m.TaoQuanTri("lop-X"))["video"]!;
        Assert.True((bool)video["roomAdmin"]!);
        Assert.True((bool)video["roomCreate"]!);
        Assert.False((bool)video["roomJoin"]!);
    }

    [Fact]
    public void Tu_choi_ma_bi_sua_het_han_hoac_ky_bang_khoa_khac()
    {
        var gio = new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56));
        var m = new MaTruyCap(O, gio);
        var jwt = m.Tao("hv-1", "An", new QuyenPhong("lop-A"), TimeSpan.FromMinutes(5));

        var phan = jwt.Split('.');
        var sua = Jwt.Than(jwt); sua["video"]!["room"] = "lop-B";
        var thanSua = Convert.ToBase64String(Encoding.UTF8.GetBytes(sua.ToJsonString())).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        Assert.Null(m.Doc($"{phan[0]}.{thanSua}.{phan[2]}"));

        var khac = new MaTruyCap(new LiveKitOptions { ApiKey = "khoa", ApiSecret = "khoa-khac-hoan-toan-0123456789abcdef" }, gio);
        Assert.Null(khac.Doc(jwt));

        gio.Luc = gio.Luc.AddMinutes(6);
        Assert.Null(m.Doc(jwt));

        Assert.Null(m.Doc("khong-phai-jwt"));
    }

    [Fact]
    public void Hoc_sinh_khong_tu_gui_du_lieu_khong_tu_sua_thong_tin_chi_phat_cam_mic_man_hinh()
    {
        var m = new MaTruyCap(O, TimeProvider.System);
        var video = Jwt.Than(m.Tao("hv-abc", "An", QuyenPhong.HocSinh("lop-1"), TimeSpan.FromHours(1)))["video"]!;
        Assert.True((bool)video["roomJoin"]!);
        Assert.True((bool)video["canPublish"]!);
        Assert.True((bool)video["canSubscribe"]!);
        Assert.False((bool)video["canPublishData"]!);
        Assert.False((bool)video["canUpdateOwnMetadata"]!);
        Assert.Equal(["camera", "microphone", "screen_share"], video["canPublishSources"]!.AsArray().Select(x => (string)x!));
        Assert.Null(video["roomAdmin"]);
        Assert.Null(video["roomRecord"]);
    }

    [Fact]
    public void Ma_vao_phong_cua_hoc_sinh_het_han_sau_10_phut_nguoi_day_giu_han_xin()
    {
        var gio = new GioCoDinh(DateTimeOffset.UnixEpoch.AddYears(56));
        var m = new MaTruyCap(O, gio);
        var bay = gio.Luc.ToUnixTimeSeconds();
        var hs = Jwt.Than(m.Tao("hv-abc", "An", QuyenPhong.HocSinh("lop-1"), TimeSpan.FromHours(6)));
        Assert.Equal(bay + 600, (long)hs["exp"]!);
        var gv = Jwt.Than(m.Tao("gv-abc", "Lan", QuyenPhong.NguoiDay("lop-1"), TimeSpan.FromHours(6)));
        Assert.Equal(bay + 6 * 3600, (long)gv["exp"]!);
    }

    [Fact]
    public void Nguoi_day_phat_moi_nguon_gui_du_lieu_va_sua_thong_tin_minh()
    {
        var m = new MaTruyCap(O, TimeProvider.System);
        var than = Jwt.Than(m.Tao("gv-abc", "Cô Lan", QuyenPhong.NguoiDay("lop-1"), TimeSpan.FromHours(1), "{\"vaiTro\":\"thay-co\"}"));
        var video = than["video"]!;
        Assert.Equal("gv-abc", (string?)than["sub"]);
        Assert.Equal("Cô Lan", (string?)than["name"]);
        Assert.Equal("{\"vaiTro\":\"thay-co\"}", (string?)than["metadata"]);
        Assert.True((bool)video["canPublishData"]!);
        Assert.True((bool)video["canUpdateOwnMetadata"]!);
        Assert.Null(video["canPublishSources"]);
        Assert.Null(video["roomAdmin"]);
    }

    [Fact]
    public void Ma_ghi_hinh_co_quyen_roomRecord_va_khong_vao_phong()
    {
        var video = Jwt.Than(new MaTruyCap(O, TimeProvider.System).TaoGhiHinh())["video"]!;
        Assert.True((bool)video["roomRecord"]!);
        Assert.False((bool)video["roomJoin"]!);
        Assert.Null(video["roomAdmin"]);
    }
}
