using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>
/// (mục 56) Học sinh tắt camera / chia sẻ màn hình: cài đặt theo lớp, máy chủ tự thấy qua LiveKit (không tin trình duyệt), báo người dạy,
/// cho ra khỏi lớp khi quá hạn. Logic thuần phía trình duyệt (BatBuocThietBi) kiểm bằng nhan-dien-web/test/bat-buoc-thiet-bi.test.mjs.
/// </summary>
public sealed class BatBuocThietBiTests : IDisposable
{
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    static readonly Guid GvId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    static readonly Guid Hv1 = Guid.Parse("30000000-0000-0000-0000-000000000001");
    static readonly DateTimeOffset Luc = new(2026, 11, 25, 14, 0, 0, TimeSpan.Zero);
    static readonly JsonSerializerOptions JsonWeb = new(JsonSerializerDefaults.Web);

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(Luc);
    readonly LiveKitGia _lk = new();
    readonly KhoCaiDatThietBi _khoTb;
    readonly KhoTrangThaiLop _kho;
    readonly KhoChat _chat;
    readonly GiamSatThietBi _tb;
    readonly LopQldt _lop = new(LopId, "Python T3", "PY-01", "dang_hoc", null, new NguoiQldt(GvId, "Cô Giáo"), null, null, "online");
    readonly LopTruyCap _hs;
    readonly LopTruyCap _gv;
    readonly string _chinh = TenPhong.Chinh(LopId);

    public BatBuocThietBiTests()
    {
        _khoTb = new KhoCaiDatThietBi(Path.Combine(_tam.DuongDan, "thiet-bi-lop"), _gio);
        _kho = new KhoTrangThaiLop(_gio, l => l.ThietBi = _khoTb.CaiDat(l.LopId).TrangThai());
        _chat = new KhoChat(Path.Combine(_tam.DuongDan, "chat"), _gio);
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        var dp = new DieuPhoiLop(qt, _kho, new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio), _gio,
            NullLogger<DieuPhoiLop>.Instance);
        _tb = new GiamSatThietBi(_khoTb, _kho, dp, qt, _gio, NullLogger<GiamSatThietBi>.Instance, _chat) { ChoTruocKhiGo = TimeSpan.Zero };
        _hs = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé An", VaiTro.HocSinh, Hv1), _lop);
        _gv = new LopTruyCap(new NguoiDung(GvId, "Cô Giáo", VaiTro.ThayCo, null), _lop);
        DatNguoi();
    }

    public void Dispose() => _tam.Dispose();

    string Hs => _hs.Nguoi.DanhTinh;
    static string Gv => NguoiDung.DanhTinhNguoiDay(GvId);

    /// <summary>Phòng chính có người dạy + Bé An (vào lúc <paramref name="vao"/>, mặc định 5 phút trước) với các track cho trước.</summary>
    void DatNguoi(bool cam = true, bool man = true, bool camTat = false, DateTimeOffset? vao = null, bool coHs = true)
    {
        var track = new List<object>();
        if (cam) track.Add(new { sid = "TR_c", type = "VIDEO", source = "CAMERA", muted = camTat });
        if (man) track.Add(new { sid = "TR_s", type = "VIDEO", source = "SCREEN_SHARE" });
        var ds = new List<object> { new { identity = Gv, name = "Cô Giáo", joined_at = (Luc.ToUnixTimeSeconds() - 600).ToString(), tracks = Array.Empty<object>() } };
        if (coHs) ds.Add(new { identity = Hs, name = "Bé An", joined_at = ((vao ?? Luc.AddMinutes(-5)).ToUnixTimeSeconds()).ToString(), tracks = track });
        _lk.NguoiTrongPhong[_chinh] = JsonSerializer.Serialize(new { participants = ds });
    }

    async Task Quet()
    {
        var l = _kho.Lay(LopId);
        var nguoi = new Dictionary<string, List<NguoiTrongPhong>>
        {
            [_chinh] = QuanTriPhong.DocNguoi(JsonDocument.Parse(_lk.NguoiTrongPhong[_chinh]).RootElement),
        };
        await _tb.Quet(l, nguoi, _gio.GetUtcNow());
    }

    List<JsonElement> Gui(string topic) => [.. _lk.DaGoi.Where(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == topic)
        .Select(g => JsonDocument.Parse(Convert.FromBase64String(g.Than.GetProperty("data").GetString()!)).RootElement)];

    static string[] Toi(JsonElement than) => [.. than.GetProperty("destination_identities").EnumerateArray().Select(x => x.GetString()!)];

    int SoLanGo => _lk.DaGoi.Count(g => g.PhuongThuc == "RemoveParticipant");

    static JsonElement Json(object o) => JsonSerializer.SerializeToElement(o, JsonWeb);

    // ---------- Luật thuần ----------

    [Fact]
    public void Luat_thieu_loc_mo_ta_va_han()
    {
        var ca = ThietBiLop.MacDinh;
        Assert.Equal(["cam", "man-hinh"], LuatThietBi.Thieu(ca, false, false));
        Assert.Empty(LuatThietBi.Thieu(ca with { Cam = false }, false, true));
        Assert.Equal(["man-hinh"], LuatThietBi.Loc(ca with { Cam = false }, ["cam", "man-hinh", "man-hinh", "la", null]));
        Assert.Equal(["cam", "man-hinh"], LuatThietBi.Loc(ca, ["man-hinh", "cam"]));
        Assert.Equal("tắt camera và dừng chia sẻ màn hình", LuatThietBi.MoTa(["man-hinh", "cam"]));
        Assert.Equal("dừng chia sẻ màn hình", LuatThietBi.MoTa(["man-hinh"]));

        // Track camera đang tạm tắt (muted) = không phát.
        var n = new NguoiTrongPhong("hv-1", [new TrackTrongPhong("c", false, true, "CAMERA"), new TrackTrongPhong("s", false, false, "3")]);
        Assert.Equal(["cam"], LuatThietBi.Thieu(ca, n));
        Assert.Empty(LuatThietBi.Thieu(ca, n with { Track = [new("c", false, false, "1"), new("s", false, false, "SCREEN_SHARE")] }));

        var moiRa = ca with { HanhDong = HanhDongThietBi.MoiRa, ChoGiay = 30 };
        Assert.Null(LuatThietBi.HetLuc(ca, Luc));
        Assert.Equal(Luc.AddSeconds(30), LuatThietBi.HetLuc(moiRa, Luc));
        Assert.False(LuatThietBi.MayChuMoiRa(ca, Luc, Luc.AddHours(1)));
        Assert.False(LuatThietBi.MayChuMoiRa(moiRa, Luc, Luc.AddSeconds(44)));
        Assert.True(LuatThietBi.MayChuMoiRa(moiRa, Luc, Luc.AddSeconds(45)));   // 30 + 15 dự phòng
    }

    [Fact]
    public void Ap_cai_dat_kiem_du_lieu()
    {
        var cu = CaiDatThietBiLop.MacDinh;
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatThietBi.Ap(cu, null, "x", Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatThietBi.Ap(cu, new(null, null, null, null), "x", Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatThietBi.Ap(cu, new(null, null, "kick", null), "x", Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatThietBi.Ap(cu, new(null, null, null, 9), "x", Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatThietBi.Ap(cu, new(null, null, null, 601), "x", Luc)).Status);
        var moi = LuatThietBi.Ap(cu, new(false, null, "moi-ra", 10), "Cô Giáo", Luc);
        Assert.Equal(new CaiDatThietBiLop(false, true, "moi-ra", 10, Luc.UtcDateTime, "Cô Giáo"), moi);
        Assert.Equal(new CaiDatThietBiLop(true, true, "canh-bao", 600), LuatThietBi.ChuanHoa(new(true, true, "la", 9999)));
    }

    [Fact]
    public void Kho_cai_dat_mac_dinh_luu_va_doc_lai_file_loi_thi_mac_dinh()
    {
        Assert.Equal(CaiDatThietBiLop.MacDinh, _khoTb.CaiDat(LopId));
        _khoTb.Dat(LopId, new(true, false, "moi-ra", 45), "Cô Giáo");
        var nap = new KhoCaiDatThietBi(Path.Combine(_tam.DuongDan, "thiet-bi-lop"), _gio);
        Assert.Equal(new ThietBiLop(true, false, "moi-ra", 45), nap.CaiDat(LopId).TrangThai());
        Assert.Equal("Cô Giáo", nap.CaiDat(LopId).NguoiDoi);

        var lop2 = Guid.NewGuid();
        File.WriteAllText(Path.Combine(_tam.DuongDan, "thiet-bi-lop", lop2.ToString("N") + ".json"), "{hỏng");
        Assert.Equal(CaiDatThietBiLop.MacDinh, nap.CaiDat(lop2));
    }

    [Fact]
    public void Metadata_co_thiet_bi_theo_cai_dat_lop()
    {
        _khoTb.Dat(LopId, new(false, true, "moi-ra", 30), "Cô Giáo");
        var m = JsonDocument.Parse(_kho.Lay(LopId).Metadata()).RootElement;
        Assert.Equal("""{"cam":false,"manHinh":true,"hanhDong":"moi-ra","choGiay":30,"choDiDong":false}""", m.GetProperty("thietBi").GetRawText());
    }

    // ---------- API ----------

    [Fact]
    public async Task Chi_nguoi_day_doi_cai_dat_hoc_sinh_chi_xem_cai_dat()
    {
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiApi>(() => _tb.DatCaiDat(_hs, LopId, new(false, null, null, null)))).Status);
        var xemHs = Json(_tb.Xem(_hs, LopId));
        Assert.Equal("""{"cam":true,"manHinh":true,"hanhDong":"canh-bao","choGiay":60,"choDiDong":false}""", xemHs.GetRawText());   // không lộ ai đang vi phạm
        Assert.True(Json(_tb.Xem(_gv, LopId)).TryGetProperty("viPham", out _));
    }

    [Fact]
    public async Task Doi_cai_dat_phat_metadata_va_bo_vi_pham_khong_con_bat_buoc()
    {
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.NguoiDayDaVao.Add(Gv);
        DatNguoi(cam: false);
        await Quet();
        lock (l.Khoa) Assert.Equal(["cam"], l.ViPhamThietBi[Hs].Thieu);

        var kq = Json(await _tb.DatCaiDat(_gv, LopId, new(false, null, "moi-ra", 20)));
        Assert.False(kq.GetProperty("cam").GetBoolean());
        Assert.Equal("moi-ra", kq.GetProperty("hanhDong").GetString());
        lock (l.Khoa)
        {
            Assert.Equal(new ThietBiLop(false, true, "moi-ra", 20), l.ThietBi);
            Assert.Empty(l.ViPhamThietBi);   // không còn bắt camera
        }
        var meta = _lk.DaGoi.Last(g => g.PhuongThuc == "UpdateRoomMetadata").Than.GetProperty("metadata").GetString()!;
        Assert.Contains("\"thietBi\":{\"cam\":false,\"manHinh\":true,\"hanhDong\":\"moi-ra\",\"choGiay\":20,\"choDiDong\":false}", meta);
        Assert.Equal("bat-lai", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
    }

    // ---------- Máy chủ tự thấy qua LiveKit ----------

    [Fact]
    public async Task Quet_thay_tat_cam_bao_nguoi_day_va_chat_roi_bat_lai()
    {
        var l = _kho.Lay(LopId);
        DatNguoi(cam: true, camTat: true);   // cam tạm tắt (muted) cũng là tắt
        await Quet();
        var tin = Gui("thiet-bi").Single();
        Assert.Equal(Hs, tin.GetProperty("danhTinh").GetString());
        Assert.Equal("Bé An", tin.GetProperty("hoTen").GetString());
        Assert.Equal("vi-pham", tin.GetProperty("ketQua").GetString());
        Assert.Equal(JsonValueKind.Null, tin.GetProperty("hetLuc").ValueKind);   // chỉ cảnh báo
        var guiTb = _lk.DaGoi.Last(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == "thiet-bi").Than;
        Assert.Equal([Gv], Toi(guiTb));   // chỉ người dạy (đang ở trong phòng)
        var chat = Gui("chat").Single();
        Assert.Equal("nguoi-day", chat.GetProperty("pham").GetString());
        Assert.Equal("nhac-thiet-bi", chat.GetProperty("tu").GetProperty("danhTinh").GetString());
        Assert.Contains("Bé An đã tắt camera", chat.GetProperty("noiDung").GetString());
        Assert.Single(_chat.LichSu(LopId, Gv, true));
        Assert.Empty(_chat.LichSu(LopId, Hs, false));   // học sinh không thấy

        await Quet();   // vẫn tắt: không báo lại
        Assert.Single(Gui("thiet-bi"));
        DatNguoi();
        await Quet();
        Assert.Equal("bat-lai", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
        lock (l.Khoa) Assert.Empty(l.ViPhamThietBi);
        Assert.Equal(0, SoLanGo);   // chỉ cảnh báo: không cho ra
    }

    [Fact]
    public async Task Moi_vao_phong_chua_xet_ngay()
    {
        DatNguoi(cam: false, man: false, vao: Luc.AddSeconds(-5));
        await Quet();
        Assert.Empty(Gui("thiet-bi"));
        _gio.Luc = Luc.AddSeconds(20);
        await Quet();
        Assert.Equal(["cam", "man-hinh"], Gui("thiet-bi").Single().GetProperty("thieu").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact]
    public async Task Cho_ra_khi_qua_han_cong_du_phong_khong_cam_vao_lai()
    {
        _khoTb.Dat(LopId, new(null, null, "moi-ra", 30), "Cô Giáo");
        var l = _kho.Lay(LopId);
        DatNguoi(man: false);
        await Quet();
        var tin = Gui("thiet-bi").Single();
        Assert.Equal(Luc.AddSeconds(30).UtcDateTime, tin.GetProperty("hetLuc").GetDateTime());
        Assert.Contains("Không bật lại trong 30 giây", Gui("chat").Single().GetProperty("noiDung").GetString());

        _gio.Luc = Luc.AddSeconds(44);   // trình duyệt lẽ ra đã tự ra; máy chủ đợi thêm 15 giây
        await Quet();
        Assert.Equal(0, SoLanGo);
        _gio.Luc = Luc.AddSeconds(45);
        await Quet();
        Assert.Equal(1, SoLanGo);
        var bao = _lk.DaGoi.Last(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == "thiet-bi-moi-ra").Than;
        Assert.Equal([Hs], Toi(bao));
        Assert.Contains("dừng chia sẻ màn hình quá 30 giây", Gui("thiet-bi-moi-ra").Single().GetProperty("lyDo").GetString());
        Assert.Equal("moi-ra", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
        Assert.Contains("đã bị cho ra khỏi lớp", Gui("chat").Last().GetProperty("noiDung").GetString());
        lock (l.Khoa)
        {
            Assert.Empty(l.ViPhamThietBi);
            Assert.DoesNotContain(Hs, l.BiMoiRa);   // vào lại được khi bật lại
        }
        _hs.KhongBiMoiRa(l);
    }

    [Fact]
    public async Task Doi_sang_cho_ra_khi_dang_tat_thi_tinh_lai_han_tu_luc_doi()
    {
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.NguoiDayDaVao.Add(Gv);
        DatNguoi(man: false);
        await Quet();                                   // chỉ cảnh báo: tắt từ Luc
        _gio.Luc = Luc.AddMinutes(5);
        await _tb.DatCaiDat(_gv, LopId, new(null, null, "moi-ra", 60));
        var tin = Gui("thiet-bi").Last();
        Assert.Equal("vi-pham", tin.GetProperty("ketQua").GetString());
        Assert.Equal(Luc.AddMinutes(5).AddSeconds(60).UtcDateTime, tin.GetProperty("hetLuc").GetDateTime());   // người dạy thấy hạn mới
        Assert.Equal(Luc.UtcDateTime, tin.GetProperty("tu").GetDateTime());                                     // vẫn ghi lúc bắt đầu tắt

        await Quet();
        Assert.Equal(0, SoLanGo);                       // không bị cho ra ngay
        _gio.Luc = Luc.AddMinutes(5).AddSeconds(74);
        await Quet();
        Assert.Equal(0, SoLanGo);
        _gio.Luc = Luc.AddMinutes(5).AddSeconds(75);    // 60 + 15 dự phòng từ lúc đổi
        await Quet();
        Assert.Equal(1, SoLanGo);
    }

    [Fact]
    public async Task Bi_cho_ra_roi_vao_lai_van_thieu_thi_go_ngay_sau_cho_ngan()
    {
        _khoTb.Dat(LopId, new(null, null, "moi-ra", 60), "Cô Giáo");
        var l = _kho.Lay(LopId);
        DatNguoi(man: false);
        await Quet();
        _gio.Luc = Luc.AddSeconds(75);
        await Quet();
        Assert.Equal(1, SoLanGo);

        // Vào lại (trình duyệt bỏ qua phòng chờ) mà không chia sẻ màn hình: chỉ chờ ChoLucVaoLai, không được thêm 60 giây.
        var vao = _gio.Luc;
        DatNguoi(man: false, vao: vao);
        _gio.Luc = vao.AddSeconds(5);
        await Quet();
        Assert.Equal(1, SoLanGo);
        _gio.Luc = vao + LuatThietBi.ChoLucVaoLai;
        await Quet();
        Assert.Equal(2, SoLanGo);

        // Vào lại có bật đủ: thôi theo dõi, lần tắt sau lại được đủ thời gian chờ.
        vao = _gio.Luc;
        DatNguoi(vao: vao);
        _gio.Luc = vao.AddSeconds(10);
        await Quet();
        lock (l.Khoa) Assert.DoesNotContain(Hs, l.RaViThietBi.Keys);
        DatNguoi(man: false, vao: vao);
        _gio.Luc = vao.AddSeconds(20);
        await Quet();
        Assert.Equal(2, SoLanGo);
    }

    [Fact]
    public async Task Hoc_sinh_roi_lop_thi_bo_theo_doi()
    {
        var l = _kho.Lay(LopId);
        DatNguoi(cam: false);
        await Quet();
        DatNguoi(coHs: false);
        await Quet();
        Assert.Equal("da-roi", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
        lock (l.Khoa) Assert.Empty(l.ViPhamThietBi);
    }

    // ---------- Học sinh tự báo ----------

    [Fact]
    public async Task Hoc_sinh_bao_tat_thi_tin_ngay_bao_bat_lai_thi_hoi_LiveKit()
    {
        var l = _hs.HocSinhDangHoc(_kho);
        lock (l.Khoa) l.NguoiDayDaVao.Add(Gv);
        DatNguoi(cam: false);   // LiveKit cũng thấy chưa có cam
        var kq = Json(await _tb.NhanBao(_hs, l, new(["cam", "la"], null), CancellationToken.None));
        Assert.Equal(["cam"], kq.GetProperty("thieu").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("vi-pham", Gui("thiet-bi").Single().GetProperty("ketQua").GetString());

        // Báo "đã bật lại" mà LiveKit vẫn không thấy cam: không tin, vẫn vi phạm.
        kq = Json(await _tb.NhanBao(_hs, l, new([], null), CancellationToken.None));
        Assert.Equal(["cam"], kq.GetProperty("thieu").EnumerateArray().Select(x => x.GetString()));
        lock (l.Khoa) Assert.True(l.ViPhamThietBi.ContainsKey(Hs));

        DatNguoi();   // giờ LiveKit thấy cam
        kq = Json(await _tb.NhanBao(_hs, l, new([], null), CancellationToken.None));
        Assert.Empty(kq.GetProperty("thieu").EnumerateArray());
        Assert.Equal("bat-lai", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
    }

    [Fact]
    public async Task Het_gio_chi_cho_ra_khi_giao_vien_dat_moi_ra()
    {
        var l = _hs.HocSinhDangHoc(_kho);
        DatNguoi(cam: false);
        var kq = Json(await _tb.NhanBao(_hs, l, new(["cam"], true), CancellationToken.None));
        Assert.False(kq.GetProperty("roi").GetBoolean());   // chỉ cảnh báo
        Assert.Equal(0, SoLanGo);

        await _tb.DatCaiDat(_gv, LopId, new(null, null, "moi-ra", 10));
        kq = Json(await _tb.NhanBao(_hs, l, new(["cam"], true), CancellationToken.None));
        Assert.True(kq.GetProperty("roi").GetBoolean());
        Assert.Equal(1, SoLanGo);
        Assert.Contains("thiet-bi-moi-ra", _lk.Topic);
    }

    [Fact]
    public async Task Bao_bi_gioi_han_tan_suat_va_hoc_sinh_bi_moi_ra_thi_403()
    {
        var l = _hs.HocSinhDangHoc(_kho);
        for (var i = 0; i < 20; i++) await _tb.NhanBao(_hs, l, new([], null), CancellationToken.None);
        Assert.Equal(429, (await Assert.ThrowsAsync<LoiApi>(() => _tb.NhanBao(_hs, l, new([], null), CancellationToken.None))).Status);
        lock (l.Khoa) l.BiMoiRa.Add(Hs);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => _hs.HocSinhDangHoc(_kho)).Status);
    }

    // ---------- DongHoLop gọi kiểm thiết bị khi quét phòng ----------

    [Fact]
    public async Task Dong_ho_lop_quet_phong_goi_kiem_thiet_bi()
    {
        var o = new LichHocOptions { Bat = false };
        var qldt = new QldtGia();
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        var khoBuoi = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio);
        var dp = new DieuPhoiLop(qt, _kho, new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio), _gio, NullLogger<DieuPhoiLop>.Instance);
        var dd = new DiemDanhLop(qldt, khoBuoi, _kho, dp, o, _gio, NullLogger<DiemDanhLop>.Instance);
        var dongHo = new DongHoLop(_kho, new KhoLich(qldt, o, _gio), khoBuoi, dd, dp, qt, new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio),
            o, _gio, NullLogger<DongHoLop>.Instance, thietBi: _tb);
        DatNguoi(cam: false);
        await dongHo.QuetPhong(_kho.Lay(LopId), CancellationToken.None);
        Assert.Equal("vi-pham", Gui("thiet-bi").Single().GetProperty("ketQua").GetString());
    }

    // ---------- (mục 58) Điện thoại / máy tính bảng ----------

    [Fact]
    public void Dien_thoai_luat_mien_man_hinh_va_chan()
    {
        var ca = ThietBiLop.MacDinh;
        var cho = ca with { ChoDiDong = true };
        Assert.Same(ca, ca.Cua(true));                                 // lớp không cho: vẫn bắt màn hình
        Assert.Equal(cho with { ManHinh = false }, cho.Cua(true));     // lớp cho: miễn màn hình
        Assert.Same(cho, cho.Cua(false));                              // máy tính: không đổi
        Assert.True(ca.Cua(true).Cam);                                 // camera vẫn bắt
        Assert.True(ca.ChanDiDong(true));
        Assert.False(ca.ChanDiDong(false));
        Assert.False(cho.ChanDiDong(true));
        Assert.False((ca with { ManHinh = false }).ChanDiDong(true));  // không bắt màn hình: điện thoại vào được
        Assert.Contains("máy tính", LuatThietBi.LoiDiDong);

        var moi = LuatThietBi.Ap(CaiDatThietBiLop.MacDinh, new(null, null, null, null, true), "Cô Giáo", Luc);
        Assert.True(moi.ChoDiDong);
        Assert.True(moi.TrangThai().ChoDiDong);
        Assert.True(LuatThietBi.Ap(moi, new(false, null, null, null), "Cô Giáo", Luc).ChoDiDong);   // không gửi thì giữ
        _khoTb.Dat(LopId, new(null, null, null, null, true), "Cô Giáo");
        Assert.True(new KhoCaiDatThietBi(Path.Combine(_tam.DuongDan, "thiet-bi-lop"), _gio).CaiDat(LopId).ChoDiDong);
    }

    [Fact]
    public async Task Dien_thoai_vao_bao_nguoi_day_mot_lan_va_vao_lai_bang_may_tinh()
    {
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.NguoiDayDaVao.Add(Gv);
        await _tb.GhiDiDong(l, Hs, "Bé An", true);
        var tin = Gui("thiet-bi").Single();
        Assert.Equal("di-dong", tin.GetProperty("ketQua").GetString());
        Assert.Equal("Bé An", tin.GetProperty("hoTen").GetString());
        Assert.Contains("Bé An vào lớp bằng điện thoại", Gui("chat").Single().GetProperty("noiDung").GetString());
        Assert.Empty(_chat.LichSu(LopId, Hs, false));   // học sinh không thấy tin chat này

        await _tb.GhiDiDong(l, Hs, "Bé An", true);       // vào lại (chuyển phòng) vẫn điện thoại: không báo lại
        Assert.Single(Gui("thiet-bi"));
        var xemGv = Json(_tb.Xem(_gv, LopId));
        Assert.Equal(Hs, xemGv.GetProperty("diDong").EnumerateArray().Single().GetProperty("danhTinh").GetString());
        Assert.False(Json(_tb.Xem(_hs, LopId)).TryGetProperty("diDong", out _));   // học sinh không thấy danh sách

        await _tb.GhiDiDong(l, Hs, "Bé An", false);
        Assert.Equal("may-tinh", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
        lock (l.Khoa) Assert.Empty(l.DiDong);
        Assert.Single(Gui("chat"));
    }

    [Fact]
    public async Task Dien_thoai_duoc_mien_man_hinh_khi_lop_cho_phep()
    {
        _khoTb.Dat(LopId, new(null, null, "moi-ra", 30, true), "Cô Giáo");
        var l = _kho.Lay(LopId);
        await _tb.GhiDiDong(l, Hs, "Bé An", true);
        DatNguoi(man: false);   // có camera, không có màn hình
        await Quet();
        lock (l.Khoa) Assert.Empty(l.ViPhamThietBi);
        Assert.DoesNotContain(Gui("thiet-bi"), t => t.GetProperty("ketQua").GetString() == "vi-pham");

        // Tự báo thiếu màn hình cũng bị lọc (không bắt với em); thiếu camera thì vẫn tính.
        var kq = Json(await _tb.NhanBao(_hs, _hs.HocSinhDangHoc(_kho), new(["man-hinh"], null), CancellationToken.None));
        Assert.Empty(kq.GetProperty("thieu").EnumerateArray());
        DatNguoi(cam: false, man: false);
        await Quet();
        lock (l.Khoa) Assert.Equal(["cam"], l.ViPhamThietBi[Hs].Thieu);
    }

    [Fact]
    public async Task Thoi_cho_dien_thoai_giua_gio_thi_em_bi_tinh_thieu_man_hinh_bat_lai_thi_bo()
    {
        _khoTb.Dat(LopId, new(null, null, null, null, true), "Cô Giáo");
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.NguoiDayDaVao.Add(Gv);
        await _tb.GhiDiDong(l, Hs, "Bé An", true);
        DatNguoi(man: false);
        await Quet();
        lock (l.Khoa) Assert.Empty(l.ViPhamThietBi);

        await _tb.DatCaiDat(_gv, LopId, new(null, null, null, null, false));
        await Quet();
        lock (l.Khoa) Assert.Equal(["man-hinh"], l.ViPhamThietBi[Hs].Thieu);
        Assert.Equal("vi-pham", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());

        // Cho lại: vi phạm màn hình của em điện thoại được bỏ ngay (báo người dạy "bat-lai").
        await _tb.DatCaiDat(_gv, LopId, new(null, null, null, null, true));
        lock (l.Khoa) Assert.Empty(l.ViPhamThietBi);
        Assert.Equal("bat-lai", Gui("thiet-bi").Last().GetProperty("ketQua").GetString());
    }

    [Fact]
    public async Task Hoc_sinh_may_tinh_van_bi_bat_man_hinh_du_lop_cho_dien_thoai()
    {
        _khoTb.Dat(LopId, new(null, null, null, null, true), "Cô Giáo");
        var l = _kho.Lay(LopId);
        DatNguoi(man: false);
        await Quet();   // không khai điện thoại: vẫn thiếu màn hình
        lock (l.Khoa) Assert.Equal(["man-hinh"], l.ViPhamThietBi[Hs].Thieu);
    }

    // ---------- Trang ----------

    static string? Web(string ten)
    {
        var goc = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        var f = Path.Combine(goc, "src", "CodeDream.HocOnline", "wwwroot", ten);
        return File.Exists(f) ? File.ReadAllText(f) : null;   // chạy ngoài repo: bỏ qua
    }

    [Fact]
    public void Trang_nap_bat_buoc_thiet_bi_va_dung_dung_cho()
    {
        var gv = Web("giao-vien.html");
        var hs = Web("hoc-vien.html");
        var hsJs = Web("hoc-vien.js");
        var gvJs = Web("giao-vien.js");
        if (gv is null || hs is null || hsJs is null || gvJs is null) return;
        Assert.NotNull(Web("bat-buoc-thiet-bi.js"));
        foreach (var (html, trang) in new[] { (gv, "giao-vien.js"), (hs, "hoc-vien.js") })
        {
            var a = html.IndexOf("<script src=\"/bat-buoc-thiet-bi.js\"></script>", StringComparison.Ordinal);
            Assert.True(a > 0 && a < html.IndexOf($"<script src=\"/{trang}\"></script>", StringComparison.Ordinal));
        }
        foreach (var id in new[] { "tb-cam", "tb-man", "tb-hanh-dong", "tb-cho-giay" }) Assert.Contains($"id=\"{id}\"", gv);
        Assert.Contains("id=\"dem-chan\"", hs);
        // Phòng chờ: chỉ bắt thiết bị giáo viên yêu cầu; trong lớp: tắt → kiểm, hết giờ → xin ra; tin máy chủ cho ra.
        Assert.Contains("BatBuocThietBi.duVao(ycMinh(), dangCo())", hsJs);
        Assert.Contains("camTrack.on(LK.TrackEvent.Ended, tatThietBi)", hsJs);
        Assert.Contains("manTrack.on(LK.TrackEvent.Ended, tatThietBi)", hsJs);
        Assert.Contains("topic === 'thiet-bi-moi-ra'", hsJs);
        Assert.Contains("apiLop('/thiet-bi/bao')", hsJs);
        Assert.Contains("topic === 'thiet-bi') nhanThietBi(tin)", gvJs);
        Assert.Contains("api(apiLop('/thiet-bi'), { method: 'PUT', body })", gvJs);
        // (mục 58) Điện thoại: khai ở /vao (cả lúc chuyển phòng), khung báo ở phòng chờ, ô cài đặt và dấu 📱 phía người dạy.
        Assert.Contains("BatBuocThietBi.chiaSeManHinhDuoc(navigator, window.isSecureContext)", hsJs);
        Assert.Contains("apiLop('/vao' + (diDong ? '?diDong=true' : ''))", hsJs);
        Assert.DoesNotContain("api(apiLop('/vao')", hsJs);
        Assert.Contains("id=\"bao-di-dong\"", hs);
        Assert.Contains("id=\"tb-di-dong\"", gv);
        Assert.Contains("doiYeuCauTb({ choDiDong: e.target.checked })", gvJs);
        Assert.Contains("tin.ketQua === 'di-dong'", gvJs);
    }
}
