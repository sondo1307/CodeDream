using System.Text.Json;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>Khoá mic cả lớp do máy chủ LiveKit thi hành (bỏ quyền phát mic), không chỉ nhờ trình duyệt học sinh.</summary>
public sealed class KhoaMicTests : IDisposable
{
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-0000000000a1");
    const string Hv1 = "hv-30000000000000000000000000000001";
    const string Hv2 = "hv-30000000000000000000000000000002";

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(new DateTimeOffset(2026, 12, 3, 19, 0, 0, TimeSpan.FromHours(7)));
    readonly LiveKitGia _lk = new();
    readonly QldtGia _qldt = new();
    readonly LichHocOptions _o = new();
    readonly KhoTrangThaiLop _kho;
    readonly DieuPhoiLop _dp;
    readonly DongHoLop _dongHo;

    public KhoaMicTests()
    {
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        _kho = new KhoTrangThaiLop(_gio);
        var khoBuoi = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio);
        var ghi = new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio);
        _dp = new DieuPhoiLop(qt, _kho, ghi, _gio, NullLogger<DieuPhoiLop>.Instance);
        var dd = new DiemDanhLop(_qldt, khoBuoi, _kho, _dp, _o, _gio, NullLogger<DiemDanhLop>.Instance);
        var khoBang = new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio);
        _dongHo = new DongHoLop(_kho, new KhoLich(_qldt, _o, _gio), khoBuoi, dd, _dp, qt, khoBang, _o, _gio, NullLogger<DongHoLop>.Instance);
    }

    public void Dispose() => _tam.Dispose();

    /// <summary>Người trong phòng. nguon: can_publish_sources (null = không có permission); mic: null = không có track mic.</summary>
    static string Nguoi(params (string DanhTinh, string[]? Nguon, bool? MicTatTieng)[] ds) => JsonSerializer.Serialize(new
    {
        participants = ds.Select(d => new Dictionary<string, object?>
        {
            ["identity"] = d.DanhTinh,
            ["tracks"] = d.MicTatTieng is { } tat
                ? new object[] { new { sid = "TR_mic_" + d.DanhTinh, type = "AUDIO", source = "MICROPHONE", muted = tat } } : [],
            ["permission"] = d.Nguon is null ? null : new { can_publish = true, can_subscribe = true, can_publish_sources = d.Nguon },
        }.Where(kv => kv.Value is not null).ToDictionary()),
    });

    static readonly string[] CoMic = ["CAMERA", "MICROPHONE", "SCREEN_SHARE"];
    static readonly string[] KhongMic = ["CAMERA", "SCREEN_SHARE"];

    List<JsonElement> Goi(string phuongThuc) => [.. _lk.DaGoi.Where(g => g.PhuongThuc == phuongThuc).Select(g => g.Than)];

    static string[] NguonTrong(JsonElement than) =>
        [.. than.GetProperty("permission").GetProperty("can_publish_sources").EnumerateArray().Select(x => x.GetString()!)];

    [Fact]
    public async Task Khoa_mic_bo_quyen_mic_va_tat_tieng_mic_dang_bat_cua_hoc_sinh()
    {
        var l = _kho.Lay(LopId);
        l.KhoaMic = true;
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((Hv1, CoMic, false), (Hv2, CoMic, null), ("gv-1", null, false));

        Assert.Equal(2, await _dp.ApKhoaMic(l, null, default));

        var capNhat = Goi("UpdateParticipant");
        Assert.Equal([Hv1, Hv2], capNhat.Select(t => t.GetProperty("identity").GetString()).Order());
        Assert.All(capNhat, t => Assert.Equal(KhongMic, NguonTrong(t)));
        Assert.All(capNhat, t => Assert.False(t.GetProperty("permission").GetProperty("can_publish_data").GetBoolean()));
        // Mic đang phát của Hv1 bị tắt tiếng ngay; người dạy không bị đụng tới.
        var tat = Assert.Single(Goi("MutePublishedTrack"));
        Assert.Equal(Hv1, tat.GetProperty("identity").GetString());
    }

    [Fact]
    public async Task Da_bo_quyen_thi_khong_goi_lai_mo_khoa_thi_tra_quyen()
    {
        var l = _kho.Lay(LopId);
        l.KhoaMic = true;
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((Hv1, KhongMic, null));
        Assert.Equal(0, await _dp.ApKhoaMic(l, null, default));
        Assert.Empty(Goi("UpdateParticipant"));

        l.KhoaMic = false;
        Assert.Equal(1, await _dp.ApKhoaMic(l, null, default));
        Assert.Equal(CoMic, NguonTrong(Assert.Single(Goi("UpdateParticipant"))));

        // Đã có quyền mic, lớp không khoá: không gọi gì thêm.
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((Hv1, CoMic, false));
        Assert.Equal(0, await _dp.ApKhoaMic(l, null, default));
        Assert.Single(Goi("UpdateParticipant"));
        Assert.Empty(Goi("MutePublishedTrack"));
    }

    [Fact]
    public async Task Khoa_mic_ap_ca_phong_nhom()
    {
        var l = _kho.Lay(LopId);
        l.KhoaMic = true;
        l.DatNhom(new ChiaNhom(null, [new NhomLop(1, "Nhóm 1", [Hv2])]));
        var phongNhom = TenPhong.Nhom(LopId, 1);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((Hv1, KhongMic, null));
        _lk.NguoiTrongPhong[phongNhom] = Nguoi((Hv2, CoMic, false));

        Assert.Equal(1, await _dp.ApKhoaMic(l, null, default));
        var t = Assert.Single(Goi("UpdateParticipant"));
        Assert.Equal((phongNhom, Hv2), (t.GetProperty("room").GetString(), t.GetProperty("identity").GetString()));
    }

    [Fact]
    public async Task Quet_phong_moi_chu_ky_bo_quyen_mic_cua_hoc_sinh_moi_vao()
    {
        var l = _kho.Lay(LopId);
        l.KhoaMic = true;
        // Học sinh vào bằng mã cấp trước khi khoá: còn quyền mic và đang bật mic.
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((Hv1, CoMic, false));

        await _dongHo.QuetPhong(l, default);

        Assert.Equal(KhongMic, NguonTrong(Assert.Single(Goi("UpdateParticipant"))));
        Assert.Single(Goi("MutePublishedTrack"));
    }

    [Fact]
    public void Doc_quyen_mic_tu_permission()
    {
        bool? Doc(string json) => QuanTriPhong.DocQuyenMic(JsonDocument.Parse(json).RootElement);
        Assert.Null(Doc("""{"identity":"a"}"""));
        Assert.True(Doc("""{"permission":{"can_publish":true}}"""));            // không giới hạn nguồn = mọi nguồn
        Assert.True(Doc("""{"permission":{"can_publish":true,"can_publish_sources":[]}}"""));
        Assert.False(Doc("""{"permission":{"can_publish":false,"can_publish_sources":["MICROPHONE"]}}"""));
        Assert.True(Doc("""{"permission":{"can_publish_sources":["CAMERA","MICROPHONE"]}}"""));
        Assert.False(Doc("""{"permission":{"can_publish_sources":["CAMERA","SCREEN_SHARE"]}}"""));
        Assert.True(Doc("""{"permission":{"can_publish_sources":[1,2,3]}}"""));  // enum dạng số
        Assert.False(Doc("""{"permission":{"can_publish_sources":[1,3]}}"""));
    }

    [Fact]
    public void Ma_hoc_sinh_luc_lop_khoa_mic_khong_cho_phat_mic()
    {
        var m = new MaTruyCap(new LiveKitOptions(), _gio);
        string[] Nguon(bool khoa) =>
            [.. Jwt.Than(m.Tao(Hv1, "An", QuyenPhong.HocSinh("p", khoa), TimeSpan.FromMinutes(5)))["video"]!["canPublishSources"]!
                .AsArray().Select(x => x!.GetValue<string>())];
        Assert.Equal(["camera", "microphone", "screen_share"], Nguon(false));
        Assert.Equal(["camera", "screen_share"], Nguon(true));
    }
}
