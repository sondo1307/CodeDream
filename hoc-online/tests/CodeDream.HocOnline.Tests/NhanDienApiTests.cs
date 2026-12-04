using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.NhanDien;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>
/// (v4, v6) API giám sát AI qua <see cref="DieuPhoiAi"/>: quyền, mã lỗi, mẫu JSON do trình duyệt tự phân loại (mục 43), ảnh bằng chứng theo
/// yêu cầu (mục 44), cảnh báo vào chat chỉ người dạy thấy (mục 45), cài đặt (mục 46). Máy chủ không chạy mô hình nào.
/// </summary>
public sealed class NhanDienApiTests : IDisposable
{
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    static readonly Guid GvId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    static readonly Guid Hv1 = Guid.Parse("30000000-0000-0000-0000-000000000001");
    static readonly Guid Hv2 = Guid.Parse("30000000-0000-0000-0000-000000000002");
    static readonly DateTimeOffset Luc = new(2026, 11, 25, 14, 0, 0, TimeSpan.Zero);
    static readonly JsonSerializerOptions JsonWeb = new(JsonSerializerDefaults.Web);

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(Luc);
    readonly NhanDienOptions _o = new();
    readonly LiveKitGia _lk = new();
    readonly KhoAi _khoAi;
    readonly KhoChat _chat;
    readonly KhoTrangThaiLop _kho;
    readonly DieuPhoiAi _ai;
    readonly LopQldt _lop = new(LopId, "Python T3", "PY-01", "dang_hoc", null, new NguoiQldt(GvId, "Cô Giáo"), null, null, "online");
    readonly LopTruyCap _hs;
    readonly LopTruyCap _hs2;
    readonly LopTruyCap _gv;
    static readonly TuKhoaAi TuKhoa = new(new HashSet<string> { "roblox", "minecraft", "youtube", "vscode" });

    public NhanDienApiTests()
    {
        _khoAi = new KhoAi(Path.Combine(_tam.DuongDan, "nhan-dien"), _o, _gio);
        _chat = new KhoChat(Path.Combine(_tam.DuongDan, "chat"), _gio);
        _kho = new KhoTrangThaiLop(_gio, l => l.Ai = _khoAi.TrangThai(l.LopId));
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        var dp = new DieuPhoiLop(qt, _kho, new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio), _gio,
            NullLogger<DieuPhoiLop>.Instance);
        _ai = new DieuPhoiAi(_o, _khoAi, new HopNhatAi(_o, _gio), _kho, dp, _chat, TuKhoa, _gio, NullLogger<DieuPhoiAi>.Instance);
        _hs = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé An", VaiTro.HocSinh, Hv1), _lop);
        _hs2 = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé Bình", VaiTro.HocSinh, Hv2), _lop);
        _gv = new LopTruyCap(new NguoiDung(GvId, "Cô Giáo", VaiTro.ThayCo, null), _lop);
        _lk.NguoiTrongPhong[TenPhong.Chinh(LopId)] = """{"participants":[]}""";   // phòng chính đang có
    }

    public void Dispose() => _tam.Dispose();

    string DanhTinhHs => _hs.Nguoi.DanhTinh;
    static string DanhTinhGv => NguoiDung.DanhTinhNguoiDay(GvId);

    /// <summary>Mẫu JSON như trình duyệt gửi (mục 43.1). <paramref name="sua"/> sửa / thêm / bỏ (giá trị <see cref="Bo"/>) trường.</summary>
    static Dictionary<string, object?> MauJson(string nhan = "khac", double dtc = 0.9, string tab = "hien", string bac = "day-du",
        string maMau = "0123456789abcdef", double chuKy = 10, string[]? tuKhoa = null)
    {
        var tat = bac == "tat";
        return new()
        {
            ["maMau"] = maMau, ["tab"] = tab, ["bac"] = bac, ["lyDo"] = tat ? "may-yeu" : null, ["chuKyGiay"] = chuKy,
            ["nhan"] = tat ? null : nhan, ["doTinCay"] = tat ? null : dtc, ["luat"] = tat ? null : "clip",
            ["xacSuat"] = tat ? null : NhanAi.TatCa.ToDictionary(n => n, n => Math.Round(n == nhan ? dtc : (1 - dtc) / 6, 3)),
            ["tuKhoa"] = tuKhoa ?? [], ["coOcr"] = !tat, ["doTre"] = tat ? null : new { anhMs = 820, ocrMs = 6900, tongMs = 7800 },
            ["moHinh"] = tat ? null : "mobileclip-s0-fp16+ppocrv4-det544",
        };
    }

    static readonly object Bo = new();

    static byte[] ThanJson(Dictionary<string, object?> m) =>
        JsonSerializer.SerializeToUtf8Bytes(m.Where(kv => !ReferenceEquals(kv.Value, Bo)).ToDictionary(kv => kv.Key, kv => kv.Value));

    Task<KetQuaMauManHinh> GuiThan(byte[] than, LopTruyCap? hs = null, string kieu = "application/json", long? doDai = -1)
    {
        hs ??= _hs;
        var l = hs.HocSinhDangHoc(_kho);
        return _ai.NhanManHinh(hs, l, doDai == -1 ? than.Length : doDai, kieu, new MemoryStream(than), CancellationToken.None);
    }

    Task<KetQuaMauManHinh> Gui(Dictionary<string, object?> mau, LopTruyCap? hs = null) => GuiThan(ThanJson(mau), hs);

    Task<KetQuaMauManHinh> Gui(string nhan = "khac", double dtc = 0.9, string tab = "hien", string maMau = "0123456789abcdef",
        string[]? tuKhoa = null, LopTruyCap? hs = null) => Gui(MauJson(nhan, dtc, tab, maMau: maMau, tuKhoa: tuKhoa), hs);

    /// <summary>JPEG nhỏ có khung SOF0 (rộng <paramref name="rong"/>).</summary>
    static byte[] Jpeg(int rong = 640, int cao = 360)
    {
        var ms = new MemoryStream();
        ms.Write([0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, (byte)'J', (byte)'F', (byte)'I', (byte)'F', 0, 1, 1, 0, 0, 1, 0, 1, 0, 0]);
        ms.Write([0xFF, 0xC0, 0x00, 0x11, 0x08, (byte)(cao >> 8), (byte)cao, (byte)(rong >> 8), (byte)rong, 0x03,
            1, 0x22, 0, 2, 0x11, 1, 3, 0x11, 1]);
        ms.Write([0xFF, 0xDA, 0x00, 0x08, 1, 1, 0, 0, 0x3F, 0, 1, 2, 3, 0xFF, 0xD9]);
        return ms.ToArray();
    }

    Task<object> GuiAnh(string maMau, byte[]? anh = null, LopTruyCap? hs = null, string kieu = "image/jpeg")
    {
        hs ??= _hs;
        anh ??= Jpeg();
        return _ai.NhanAnhBangChung(hs, hs.HocSinhDangHoc(_kho), maMau, anh.Length, kieu, new MemoryStream(anh), CancellationToken.None);
    }

    async Task BatGiamSat(bool? lamGame = null, bool? baoChat = null)
    {
        _kho.Lay(LopId);
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(true, lamGame, baoChat));
        var l = _kho.Lay(LopId);
        lock (l.Khoa) { l.DangTrongPhong.Add(DanhTinhHs); l.DangTrongPhong.Add(_hs2.Nguoi.DanhTinh); }
    }

    void Toi(double giay) => _gio.Luc = _gio.Luc.AddSeconds(giay);

    static async Task<int> Ma(Func<Task> f) => (await Assert.ThrowsAsync<LoiApi>(f)).Status;
    static int Ma(Action f) => Assert.Throws<LoiApi>(f).Status;
    static JsonElement Json(object o) => JsonSerializer.SerializeToElement(o, JsonWeb);

    IEnumerable<JsonElement> TinGui(string topic) => _lk.DaGoi.Where(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == topic)
        .Select(g => JsonDocument.Parse(Convert.FromBase64String(g.Than.GetProperty("data").GetString()!)).RootElement);

    IEnumerable<string> NguoiNhanTopic(string topic) => _lk.DaGoi
        .Where(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == topic)
        .SelectMany(g => g.Than.TryGetProperty("destination_identities", out var d) ? d.EnumerateArray().Select(x => x.GetString()!) : ["(cả phòng)"]);

    // ---------- Chung ----------

    [Fact]
    public async Task Toan_cuc_tat_thi_404_tru_cau_hinh_va_get_ai()
    {
        _o.Bat = false;
        Assert.Equal(404, Ma(() => _ai.BatBuoc()));
        Assert.False(Json(_ai.CauHinh(LopId)).GetProperty("bat").GetBoolean());
        var gv = Json(_ai.DuLieuNguoiDay(_gv, LopId));
        Assert.False(gv.GetProperty("bat").GetBoolean());
        Assert.False(gv.TryGetProperty("hocVien", out _));
        Assert.Equal(404, await Ma(() => Gui()));
        Assert.Equal(404, await Ma(() => GuiAnh("0123456789abcdef")));
        Assert.Equal(404, await Ma(() => _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(true, null))));
        Assert.Equal(404, Ma(() => _ai.DuongDanAnh(_gv, LopId, "a.jpg")));
        _khoAi.DatCaiDat(LopId, true, true, "x");
        Assert.Equal(AiLop.Tat, _kho.Lay(LopId).AnhChup().Ai);
    }

    [Fact]
    public async Task Hoc_sinh_khong_dung_duoc_api_nguoi_day()
    {
        Assert.Equal(403, Ma(() => _ai.DuLieuNguoiDay(_hs, LopId)));
        Assert.Equal(403, await Ma(() => _ai.DatCaiDat(_hs, LopId, new YeuCauCaiDatAi(true, null))));
        Assert.Equal(403, await Ma(() => _ai.DatCaiDat(_hs, LopId, new YeuCauCaiDatAi(null, null, false))));
        Assert.Equal(403, await Ma(() => _ai.DanhGia(_hs, LopId, "20261125-140000-000-abcdef", new YeuCauDanhGiaAi(true, null))));
        Assert.Equal(403, Ma(() => _ai.DuongDanAnh(_hs, LopId, "20261125-140000-000-abcdef.jpg")));
        Assert.Equal(403, Ma(() => _gv.HocSinhDangHoc(_kho)));
    }

    [Fact]
    public async Task Cau_hinh_va_trang_thai_lop()
    {
        var ch = Json(_ai.CauHinh(LopId));
        Assert.True(ch.GetProperty("bat").GetBoolean());                     // (v7) lớp chưa cài đặt → giám sát bật
        Assert.Equal(10, ch.GetProperty("chuKyManHinhGiay").GetDouble());
        Assert.Equal(30, ch.GetProperty("chuKyNheGiay").GetDouble());
        Assert.Equal(960, ch.GetProperty("rongAnh").GetInt32());
        foreach (var k in new[] { "chatLuongAnh", "mauCamGiay", "chuKyCamGiay", "nguongYawDo", "nguongCuiDo", "nguongNgangDo", "camMocChuanGiay",
                     "heSoMayYeu" })
            Assert.True(ch.TryGetProperty(k, out _), k);
        Assert.False(ch.TryGetProperty("camToiDaMs", out _));
        var l = _kho.Lay(LopId);
        Assert.Equal("""{"giamSat":true,"lamGame":false}""", Json(l.AnhChup()).GetProperty("ai").GetRawText());   // không có baoChat
        Assert.Equal(400, await Ma(() => _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, null, null))));
        var kq = Json(await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(false, null)));
        Assert.Equal("""{"giamSat":false,"lamGame":false,"baoChat":true}""", kq.GetRawText());
        Assert.False(Json(_ai.CauHinh(LopId)).GetProperty("bat").GetBoolean());
        Assert.Equal(AiLop.Tat, l.AnhChup().Ai);
        _lk.DaGoi.Clear();
        kq = Json(await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(true, null)));
        Assert.Equal("""{"giamSat":true,"lamGame":false,"baoChat":true}""", kq.GetRawText());
        Assert.True(Json(_ai.CauHinh(LopId)).GetProperty("bat").GetBoolean());
        Assert.Equal(new AiLop(true, false), l.AnhChup().Ai);
        Assert.Contains("UpdateRoomMetadata", _lk.DaGoi.Select(g => g.PhuongThuc));
        Assert.DoesNotContain("baoChat", l.Metadata());
        // Mọi lần đổi → ai-cai-dat tới người dạy.
        Assert.Equal("""{"giamSat":true,"lamGame":false,"baoChat":true}""", TinGui("ai-cai-dat").Last().GetRawText());
        Assert.Equal([DanhTinhGv], NguoiNhanTopic("ai-cai-dat").Distinct());
        var soMeta = _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata");
        kq = Json(await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, null, false)));
        Assert.False(kq.GetProperty("baoChat").GetBoolean());
        Assert.Equal(soMeta, _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata"));   // baoChat không vào metadata học sinh
        Assert.False(TinGui("ai-cai-dat").Last().GetProperty("baoChat").GetBoolean());
        var d = Json(_ai.DuLieuNguoiDay(_gv, LopId));
        Assert.Equal("""{"giamSat":true,"lamGame":false,"baoChat":false}""", d.GetProperty("lop").GetRawText());
        Assert.False(d.TryGetProperty("sanSang", out _));
        _kho.Xoa(LopId);
        _kho.MoLai(LopId);
        Assert.Equal(new AiLop(true, false), _kho.Lay(LopId).Ai);
    }

    [Fact]
    public async Task Phat_trang_thai_loi_thi_bao_nguoi_day_va_phat_lai()
    {
        _kho.Lay(LopId);
        _lk.Loi["UpdateRoomMetadata"] = true;
        var kq = Json(await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(false, null)));   // (v7) mặc định bật → đổi sang tắt
        Assert.False(kq.GetProperty("giamSat").GetBoolean());
        Assert.Contains("chưa báo được", kq.GetProperty("canhBao").GetString());
        var truoc = _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata");
        await _ai.MotChuKy();
        Assert.True(_lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata") > truoc);
        _lk.Loi.Clear();
        await _ai.MotChuKy();
        var sau = _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata");
        await _ai.MotChuKy();
        Assert.Equal(sau, _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata"));
        Assert.False(Json(await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, true))).TryGetProperty("canhBao", out _));
    }

    // ---------- Mẫu màn hình JSON (mục 43.1) ----------

    [Fact]
    public async Task Lop_tat_giam_sat_409()
    {
        _kho.Lay(LopId);
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(false, null));   // (v7) mặc định bật: người dạy tắt
        Assert.Equal(409, await Ma(() => Gui()));
        Assert.Equal(409, await Ma(() => GuiAnh("0123456789abcdef")));
        Assert.Equal(409, await Ma(() => _ai.NhanCam(_hs, _kho.Lay(LopId), CamHopLe())));
        await _ai.NhanTab(_hs, _kho.Lay(LopId), true);
        Assert.Empty(_kho.Lay(LopId).GiamSatAi.HocVien);
    }

    [Fact]
    public async Task Lop_chua_cai_dat_tu_bat_giam_sat()
    {
        var l = _kho.Lay(LopId);                                             // (v7) không ai bấm bật
        Assert.Equal(new AiLop(true, false), l.AnhChup().Ai);
        lock (l.Khoa) l.DangTrongPhong.Add(DanhTinhHs);
        Assert.Equal("da-nhan", (await Gui("code")).XuLy);
        Assert.True(l.GiamSatAi.HocVien.ContainsKey(DanhTinhHs));
        var d = Json(_ai.DuLieuNguoiDay(_gv, LopId));
        Assert.Equal("""{"giamSat":true,"lamGame":false,"baoChat":true}""", d.GetProperty("lop").GetRawText());
    }

    [Fact]
    public async Task Mau_hop_le_khong_tra_nhan_va_khong_xin_anh()
    {
        await BatGiamSat();
        var kq = await Gui("code", tuKhoa: ["vscode"]);
        Assert.Equal(new KetQuaMauManHinh("da-nhan", false), kq);
        var hv = _kho.Lay(LopId).GiamSatAi.HocVien[DanhTinhHs];
        Assert.Equal(("code", BacAi.DayDu, 10.0), (hv.Nhan, hv.MauBac, hv.MauChuKy!.Value));
        Assert.Equal(["vscode"], hv.TuKhoa);
        Assert.Equal("mobileclip-s0-fp16+ppocrv4-det544", hv.MoHinh);
        // Mẫu bậc "tat" và mẫu không có trường tuỳ chọn.
        Toi(15);
        Assert.Equal("da-nhan", (await Gui(MauJson(bac: "tat", chuKy: 30))).XuLy);
        Assert.Equal(new MayManHinhDto("tat", "may-yeu", 30), HopNhatAi.May(hv).ManHinh);
        Toi(30);
        var gon = MauJson("code");
        foreach (var k in new[] { "tuKhoa", "coOcr", "doTre", "moHinh", "lyDo" }) gon[k] = Bo;
        Assert.Equal("da-nhan", (await Gui(gon)).XuLy);
        Toi(30);
        Assert.Equal("da-nhan", (await Gui(MauJson("code", maMau: "0123456789ABCDEF"))).XuLy);   // hex hoa cũng nhận
    }

    public static TheoryData<string, object?> MauSai => new()
    {
        { "maMau", "xyz" }, { "maMau", "0123456789abcde" }, { "maMau", null }, { "maMau", Bo },
        { "tab", "mo" }, { "tab", Bo }, { "bac", "manh" }, { "bac", Bo },
        { "chuKyGiay", 9 }, { "chuKyGiay", 31 }, { "chuKyGiay", "10" }, { "chuKyGiay", Bo },
        { "nhan", "hoc" }, { "nhan", Bo }, { "luat", "gia" }, { "luat", null },
        { "doTinCay", 1.2 }, { "doTinCay", -0.1 }, { "doTinCay", Bo }, { "doTinCay", "0.9" },
        { "lyDo", "may-yeu" },                                               // AI đang chạy thì lyDo phải null
        { "xacSuat", null }, { "xacSuat", new Dictionary<string, double> { ["code"] = 1 } },
        { "xacSuat", NhanAi.TatCa.ToDictionary(n => n, n => 0.5) },          // tổng 3,5
        { "xacSuat", NhanAi.TatCa.ToDictionary(n => n == "khac" ? "la" : n, n => 1.0 / 7) },
        { "tuKhoa", new[] { "lien-quan-den-bai-hoc" } },                       // không thuộc danh sách (chữ OCR thô)
        { "tuKhoa", new[] { "roblox", "minecraft", "youtube", "vscode", "roblox", "minecraft" } },   // > 5
        { "tuKhoa", "roblox" }, { "tuKhoa", new object[] { 1 } },
        { "coOcr", "co" }, { "doTre", new { anhMs = -1 } }, { "doTre", new { anhMs = 700_000 } }, { "doTre", new { gpuMs = 1 } },
        { "moHinh", new string('m', 65) }, { "moHinh", 5 },
        { "chuOcr", "Trang chủ Roblox" },                                    // trường lạ
    };

    [Theory]
    [MemberData(nameof(MauSai))]
    public async Task Mau_sai_400(string truong, object? giaTri)
    {
        await BatGiamSat();
        var m = MauJson("game", tuKhoa: ["roblox"]);
        m[truong] = giaTri;
        var loi = await Assert.ThrowsAsync<LoiApi>(() => Gui(m));
        Assert.Equal((400, DieuPhoiAi.LoiMau), (loi.Status, loi.Message));
        Assert.Empty(_kho.Lay(LopId).GiamSatAi.HocVien);
        // Lỗi không giữ chỗ giới hạn tốc độ: mẫu đúng ngay sau vẫn được nhận.
        Assert.Equal("da-nhan", (await Gui()).XuLy);
    }

    [Theory]
    [InlineData("nhan", "code")]
    [InlineData("doTinCay", 0.5)]
    [InlineData("luat", "clip")]
    [InlineData("tuKhoa", new[] { "roblox" })]
    [InlineData("lyDo", "bi-chan")]
    [InlineData("lyDo", null)]
    public async Task Mau_tat_sai_400(string truong, object? giaTri)
    {
        await BatGiamSat();
        var m = MauJson(bac: "tat", chuKy: 30);
        m[truong] = giaTri;
        Assert.Equal(400, await Ma(() => Gui(m)));
    }

    [Fact]
    public async Task Than_sai_413_415_json_hong_va_truong_lap()
    {
        await BatGiamSat();
        var to = Encoding.UTF8.GetBytes("{\"moHinh\":\"" + new string('a', 4100) + "\"}");
        Assert.Equal(413, await Ma(() => GuiThan(to)));                    // khai Content-Length
        Assert.Equal(413, await Ma(() => GuiThan(to, doDai: null)));       // không khai: đọc tới 4097 byte thì dừng
        Assert.Equal(413, await Ma(() => GuiThan(to, doDai: 100)));        // khai sai
        Assert.Equal(415, await Ma(() => GuiThan(ThanJson(MauJson()), kieu: "image/jpeg")));
        Assert.Equal(415, await Ma(() => GuiThan(ThanJson(MauJson()), kieu: "text/plain")));
        Assert.Equal(400, await Ma(() => GuiThan("{hỏng"u8.ToArray())));
        Assert.Equal(400, await Ma(() => GuiThan("[]"u8.ToArray())));
        var lap = Encoding.UTF8.GetString(ThanJson(MauJson())).TrimEnd('}') + ",\"tab\":\"an\"}";
        Assert.Equal(400, await Ma(() => GuiThan(Encoding.UTF8.GetBytes(lap))));
        Assert.Equal("da-nhan", (await GuiThan(ThanJson(MauJson()), kieu: "application/json; charset=utf-8")).XuLy);
    }

    /// <summary>Thân không được đọc (để thử 429 trả trước khi đọc).</summary>
    sealed class ThanKhongDoc : MemoryStream
    {
        public bool DaDoc;
        public override int Read(byte[] buffer, int offset, int count) { DaDoc = true; return base.Read(buffer, offset, count); }
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default) { DaDoc = true; return base.ReadAsync(buffer, ct); }
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct) { DaDoc = true; return base.ReadAsync(buffer, offset, count, ct); }
    }

    [Fact]
    public async Task Gui_som_429_truoc_khi_doc_than()
    {
        await BatGiamSat();
        Assert.Equal("da-nhan", (await Gui()).XuLy);
        Toi(4);
        var than = new ThanKhongDoc();
        Assert.Equal(429, await Ma(() => _ai.NhanManHinh(_hs, _hs.HocSinhDangHoc(_kho), 100, "application/json", than, CancellationToken.None)));
        Assert.False(than.DaDoc);
        Assert.Equal("da-nhan", (await Gui(hs: _hs2)).XuLy);                // học sinh khác không bị ảnh hưởng
        Toi(1);                                                              // 5 s = 0,5 × ChuKyManHinhGiay (10)
        Assert.Equal("da-nhan", (await Gui()).XuLy);
    }

    [Fact]
    public async Task Chu_ky_10_giay_may_khoe_va_30_giay_may_yeu_khong_bi_chan()
    {
        // (bản 8) Máy khỏe quét mỗi 10 s, máy yếu mỗi 30 s: mọi mẫu đều được nhận (không 429), chu kỳ ghi đúng theo mẫu.
        Assert.Equal((10.0, 30.0), (_o.ChuKyManHinhGiay, _o.ChuKyNheGiay));
        await BatGiamSat();
        var maMau = new[] { "1111111111111111", "2222222222222222", "3333333333333333", "4444444444444444" };
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal("da-nhan", (await Gui(MauJson("code", maMau: maMau[i]))).XuLy);
            Toi(10);
        }
        var hv = _kho.Lay(LopId).GiamSatAi.HocVien[DanhTinhHs];
        Assert.Equal(10.0, hv.MauChuKy);
        Assert.Equal("da-nhan", (await Gui(MauJson("code", bac: "nhe", chuKy: 30, maMau: maMau[3]))).XuLy);
        Assert.Equal(30.0, hv.MauChuKy);
        Toi(30);
        Assert.Equal("da-nhan", (await Gui(MauJson(bac: "tat", chuKy: 30))).XuLy);
    }

    [Fact]
    public async Task Tu_khoa_khi_chua_nap_danh_sach_thi_bo_tu()
    {
        var m = MauJson("game", tuKhoa: ["chu-gi-cung-duoc"]);
        Assert.Empty(DieuPhoiAi.KiemMau(ThanJson(m), _o, TuKhoaAi.ChuaNap).TuKhoa);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => DieuPhoiAi.KiemMau(ThanJson(m), _o, TuKhoa)).Status);
        Assert.Equal(["roblox"], DieuPhoiAi.KiemMau(ThanJson(MauJson("game", tuKhoa: ["roblox", "roblox"])), _o, TuKhoa).TuKhoa);
        var tk = TuKhoaAi.TuJson("""{"tuKhoa":{"game":["roblox"],"video":["youtube"]},"giaoDien":{"hoc-code":["debai"]},"tuKhoaYeu":["x"]}""");
        Assert.True(tk.DaNap);
        Assert.Equal(new HashSet<string> { "roblox", "youtube", "debai" }, tk.Tu.ToHashSet());
        Assert.False(TuKhoaAi.Doc(Path.Combine(_tam.DuongDan, "khong-co.json")).DaNap);
        await Task.CompletedTask;
    }

    [Fact]
    public void Tu_khoa_trong_cau_hinh_that_doc_duoc()
    {
        // Bản chuẩn (v6): wwwroot/nhan-dien/cau-hinh.json; trước khi chuyển: hoc-online/nhan-dien/cau-hinh.json.
        var goc = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        string[] thu = [Path.Combine(goc, "src", "CodeDream.HocOnline", "wwwroot", "nhan-dien", "cau-hinh.json"), Path.Combine(goc, "nhan-dien", "cau-hinh.json")];
        var f = thu.FirstOrDefault(File.Exists);
        if (f is null) return;   // chạy ngoài repo (artifacts-path khác): bỏ qua
        var tk = TuKhoaAi.Doc(f);
        Assert.True(tk.DaNap);
        Assert.Contains("roblox", tk.Tu);
        Assert.Contains("youtube", tk.Tu);
    }

    // ---------- Hợp nhất qua API (mục 43.3) ----------

    [Fact]
    public async Task Mau_tat_khong_tao_tab_an()
    {
        _o.TabAnGiay = 6;
        await BatGiamSat();
        await Gui(MauJson(bac: "tat", tab: "an", chuKy: 30));
        Toi(7);
        await _ai.MotChuKy();
        Assert.DoesNotContain("ai-canh-bao", _lk.Topic);
        Toi(30);
        await Gui(MauJson("khac", tab: "an"));                               // AI chạy lại, màn hình không phải học
        Assert.Equal("tab-an", TinGui("ai-canh-bao").Last().GetProperty("loai").GetString());
    }

    [Fact]
    public async Task Hai_mau_choi_xin_anh_mau_thu_hai_roi_nhan_anh()
    {
        await BatGiamSat();
        var m1 = await Gui("game", 0.93, maMau: "1111111111111111", tuKhoa: ["roblox"]);
        Assert.False(m1.CanAnh);
        Assert.DoesNotContain("ai-canh-bao", _lk.Topic);
        Toi(30);
        var m2 = await Gui("game", 0.93, maMau: "2222222222222222", tuKhoa: ["roblox"]);
        Assert.Equal(new KetQuaMauManHinh("da-nhan", true), m2);
        // Cảnh báo được lưu + gửi ngay, đang chờ ảnh.
        var tin = TinGui("ai-canh-bao").Last();
        Assert.Equal(("man-hinh-choi", true, JsonValueKind.Null), (tin.GetProperty("loai").GetString(), tin.GetProperty("choAnh").GetBoolean(),
            tin.GetProperty("anh").ValueKind));
        Assert.Equal("Màn hình: trò chơi (roblox) — 2 lần liên tiếp, khoảng 20 giây", tin.GetProperty("lyDo").GetString());
        Assert.Equal("mobileclip-s0-fp16+ppocrv4-det544", tin.GetProperty("moHinh").GetString());
        Assert.Equal([DanhTinhGv], NguoiNhanTopic("ai-canh-bao").Distinct());
        var id = tin.GetProperty("id").GetString()!;
        // Sai mã / mẫu cũ / học sinh khác → 404; mã sai dạng → 400.
        Assert.Equal(404, await Ma(() => GuiAnh("1111111111111111")));
        Assert.Equal(404, await Ma(() => GuiAnh("2222222222222222", hs: _hs2)));
        Assert.Equal(400, await Ma(() => GuiAnh("../../etc")));
        // Ảnh sai: 415 / quá rộng 413 (trả chỗ, vẫn gửi lại được trong hạn).
        Assert.Equal(415, await Ma(() => GuiAnh("2222222222222222", [0x89, 0x50, 0x4E, 0x47])));
        Assert.Equal(415, await Ma(() => GuiAnh("2222222222222222", Jpeg(), kieu: "image/png")));
        Assert.Equal(413, await Ma(() => GuiAnh("2222222222222222", Jpeg(1920, 1080))));
        var anh = Jpeg(960, 540);
        var kq = Json(await GuiAnh("2222222222222222", anh));
        Assert.Equal(id, kq.GetProperty("canhBao").EnumerateArray().Single().GetString());
        tin = TinGui("ai-canh-bao").Last();
        Assert.Equal((id, false, id + ".jpg"), (tin.GetProperty("id").GetString(), tin.GetProperty("choAnh").GetBoolean(), tin.GetProperty("anh").GetString()));
        Assert.Equal(anh, File.ReadAllBytes(_ai.DuongDanAnh(_gv, LopId, id + ".jpg")));
        Assert.Equal(403, Ma(() => _ai.DuongDanAnh(_hs, LopId, id + ".jpg")));
        var cb = _khoAi.TimCanhBao(LopId, id)!;
        Assert.Equal((id + ".jpg", false), (cb.Anh, cb.ChoAnh));
        Assert.Equal(2, File.ReadAllLines(Path.Combine(_khoAi.ThuMuc, "canh-bao", LopId.ToString("N"), "2026-11-25.jsonl")).Length);
        // Lần 2 → 404.
        Assert.Equal(404, await Ma(() => GuiAnh("2222222222222222", anh)));
        // GET /ai
        var d = Json(_ai.DuLieuNguoiDay(_gv, LopId));
        var hv = d.GetProperty("hocVien").EnumerateArray().Single();
        Assert.Equal(("choi", "game", "day-du"), (hv.GetProperty("trangThai").GetString(), hv.GetProperty("manHinh").GetProperty("nhan").GetString(),
            hv.GetProperty("manHinh").GetProperty("bac").GetString()));
        Assert.Equal("day-du", hv.GetProperty("may").GetProperty("manHinh").GetProperty("bac").GetString());
        Assert.Equal(id, d.GetProperty("canhBao").EnumerateArray().Single().GetProperty("id").GetString());
        await _ai.MotChuKy();
        Assert.Equal(DanhTinhHs, TinGui("ai").Last().GetProperty("hocVien")[0].GetProperty("danhTinh").GetString());
    }

    [Fact]
    public async Task Het_han_anh_thi_khong_co_anh()
    {
        _o.HanAnhGiay = 10;
        await BatGiamSat();
        await Gui("game", maMau: "1111111111111111");
        Toi(30);
        Assert.True((await Gui("game", maMau: "2222222222222222")).CanAnh);
        var id = TinGui("ai-canh-bao").Last().GetProperty("id").GetString()!;
        Toi(10);
        await _ai.MotChuKy();
        Assert.True(_khoAi.TimCanhBao(LopId, id)!.ChoAnh);                  // đúng hạn: còn chờ
        Toi(0.5);
        Assert.Equal(404, await Ma(() => GuiAnh("2222222222222222")));     // quá HanAnhGiay
        await _ai.MotChuKy();
        var tin = TinGui("ai-canh-bao").Last();
        Assert.Equal((id, false, JsonValueKind.Null), (tin.GetProperty("id").GetString(), tin.GetProperty("choAnh").GetBoolean(),
            tin.GetProperty("anh").ValueKind));
        Assert.False(_khoAi.TimCanhBao(LopId, id)!.ChoAnh);
    }

    [Fact]
    public async Task Canh_bao_cam_xin_anh_cua_mau_ke_tiep()
    {
        _o.VangMatGiay = 6;
        _o.ChuKyCamGiay = 3;
        await BatGiamSat();
        var l = _kho.Lay(LopId);
        await Gui("code", maMau: "1111111111111111");
        await _ai.NhanCam(_hs, l, CamHopLe(soMau: 3, coMat: 0) with { Tu = _gio.Luc.AddSeconds(-3), Den = _gio.Luc });
        Toi(3);
        await _ai.NhanCam(_hs, l, CamHopLe(soMau: 3, coMat: 0) with { Tu = _gio.Luc.AddSeconds(-3), Den = _gio.Luc });
        var tin = TinGui("ai-canh-bao").Last();
        Assert.Equal(("khong-thay-mat", true), (tin.GetProperty("loai").GetString(), tin.GetProperty("choAnh").GetBoolean()));
        Assert.Equal("vang-mat", l.GiamSatAi.HocVien[DanhTinhHs].TrangThai);
        // Mẫu màn hình kế tiếp (kể cả bậc "tat") nhận canAnh.
        Toi(27);
        Assert.True((await Gui(MauJson(bac: "tat", chuKy: 30, maMau: "3333333333333333"))).CanAnh);
        Json(await GuiAnh("3333333333333333"));
        Assert.NotNull(_khoAi.TimCanhBao(LopId, tin.GetProperty("id").GetString()!)!.Anh);
        Toi(60);
        Assert.False((await Gui("code", maMau: "4444444444444444")).CanAnh); // không còn gì chờ
    }

    [Fact]
    public async Task Canh_bao_cam_khong_co_mau_ke_thi_het_han()
    {
        _o.VangMatGiay = 6;
        _o.ChuKyCamGiay = 3;
        await BatGiamSat();
        var l = _kho.Lay(LopId);
        await Gui("code");                                                   // chu kỳ 10 → hạn mẫu kế 2 × 10 + 30 = 50 s
        await _ai.NhanCam(_hs, l, CamHopLe(soMau: 3, coMat: 0) with { Tu = _gio.Luc.AddSeconds(-6), Den = _gio.Luc });
        var id = TinGui("ai-canh-bao").Last().GetProperty("id").GetString()!;
        Toi(50);
        await _ai.MotChuKy();
        Assert.True(_khoAi.TimCanhBao(LopId, id)!.ChoAnh);
        Toi(1);
        await _ai.MotChuKy();
        Assert.False(_khoAi.TimCanhBao(LopId, id)!.ChoAnh);
        Toi(1);
        Assert.False((await Gui("code", maMau: "5555555555555555")).CanAnh);
    }

    [Fact]
    public async Task Danh_gia_qua_api()
    {
        await BatGiamSat();
        await Gui("video", tuKhoa: ["youtube"]);
        Toi(30);
        await Gui("video", tuKhoa: ["youtube"], maMau: "2222222222222222");
        Json(await GuiAnh("2222222222222222"));
        var id = _khoAi.DanhSach(LopId, TimeSpan.FromHours(1)).Single().Id;
        Assert.Equal(400, await Ma(() => _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(null, null))));
        Assert.Equal(400, await Ma(() => _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(false, null))));
        Assert.Equal(400, await Ma(() => _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(false, "la"))));
        Assert.Equal(404, await Ma(() => _ai.DanhGia(_gv, LopId, "khong-co", new YeuCauDanhGiaAi(true, null))));
        Assert.Equal(404, await Ma(() => _ai.DanhGia(_gv, LopId, "20261125-140000-000-abcdef", new YeuCauDanhGiaAi(true, null))));
        var soCanhBao = _lk.Topic.Count(t => t == "ai-canh-bao");
        var cb = await _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(true, "code"));
        Assert.True(cb.DanhGia!.Dung);
        Assert.Null(cb.DanhGia.NhanDung);
        Assert.True(File.Exists(Path.Combine(_khoAi.ThuMuc, "nhan", "video", $"{LopId:N}-{id}.jpg")));
        cb = await _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(false, "hoc"));
        Assert.True(File.Exists(Path.Combine(_khoAi.ThuMuc, "nhan", "hoc", $"{LopId:N}-{id}.jpg")));
        Assert.Equal(soCanhBao + 2, _lk.Topic.Count(t => t == "ai-canh-bao"));
    }

    // ---------- Camera (mục 43.2) ----------

    static YeuCauCam CamHopLe(int soMau = 5, int coMat = 5, int nhinNgoai = 0, string? tat = null) =>
        new(Luc.AddSeconds(-12), Luc, soMau, coMat, 0, nhinNgoai, 0, 2, 0, 35, tat);

    [Fact]
    public void Kiem_tin_hieu_cam()
    {
        Assert.Equal(5, DieuPhoiAi.KiemCam(CamHopLe()).SoMau);
        Assert.Equal(BacAi.DayDu, DieuPhoiAi.KiemCam(CamHopLe()).Bac);
        Assert.Equal(0, DieuPhoiAi.KiemCam(CamHopLe(0, 0, tat: "khong-cam") with { SoMauDienThoai = 0 }).SoMau);
        Assert.Equal("khong-ho-tro", DieuPhoiAi.KiemCam(CamHopLe(0, 0, tat: "khong-ho-tro") with { SoMauDienThoai = 0 }).Tat);
        var moi = DieuPhoiAi.KiemCam(CamHopLe() with { Bac = "toi-thieu", SoMauMat = 0, Thieu = ["cui", "nham-mat", "dien-thoai"], SoMauDienThoai = 0 });
        Assert.Equal(("toi-thieu", 0, 3), (moi.Bac, moi.SoMauMat!.Value, moi.Thieu!.Count));
        YeuCauCam[] sai =
        [
            CamHopLe() with { Tu = null },
            CamHopLe() with { Den = Luc.AddSeconds(-13) },
            CamHopLe() with { Tu = Luc.AddSeconds(-61) },
            CamHopLe() with { SoMau = null },
            CamHopLe() with { SoMau = 61 },
            CamHopLe() with { CoMat = 6 },
            CamHopLe() with { NhinNgoai = -1 },
            CamHopLe() with { SoMauDienThoai = 6 },
            CamHopLe() with { DienThoai = 3 },
            CamHopLe() with { Tat = "la" },
            CamHopLe() with { Bac = "tat" },
            CamHopLe() with { SoMauMat = 6 },
            CamHopLe() with { SoMauMat = 1, NhamMat = 2 },
            CamHopLe() with { Thieu = ["mui"] },
            CamHopLe() with { Thieu = ["cui", "cui"] },
        ];
        foreach (var yc in sai) Assert.Equal(400, Ma(() => DieuPhoiAi.KiemCam(yc)));
        Assert.Equal(400, Ma(() => DieuPhoiAi.KiemCam(null)));
    }

    [Fact]
    public async Task Cam_gioi_han_tan_suat_va_may_cam()
    {
        _o.ChuKyCamGiay = 3;
        await BatGiamSat();
        var l = _kho.Lay(LopId);
        await _ai.NhanCam(_hs, l, CamHopLe() with { Bac = "nhe", SoMauMat = 2 });
        Toi(1);
        Assert.Equal(429, await Ma(() => _ai.NhanCam(_hs, l, CamHopLe())));
        var d = Json(_ai.DuLieuNguoiDay(_gv, LopId)).GetProperty("hocVien").EnumerateArray().Single();
        Assert.Equal("""{"bac":"nhe","thieu":[],"tat":null}""", d.GetProperty("may").GetProperty("cam").GetRawText());
    }

    [Fact]
    public async Task Tab_an_qua_trang_thai_va_chu_ky_nen()
    {
        _o.TabAnGiay = 6;
        await BatGiamSat();
        var l = _kho.Lay(LopId);
        await Gui();                                                         // khac
        await _ai.NhanTab(_hs, l, true);
        Toi(6);
        await _ai.MotChuKy();
        Assert.Equal("tab-an", TinGui("ai-canh-bao").Last().GetProperty("loai").GetString());
    }

    [Fact]
    public async Task Tat_giam_sat_xoa_trang_thai_ai_va_bo_cho_anh()
    {
        await BatGiamSat();
        await Gui("game", maMau: "1111111111111111");
        Toi(30);
        Assert.True((await Gui("game", maMau: "2222222222222222")).CanAnh);
        var id = TinGui("ai-canh-bao").Last().GetProperty("id").GetString()!;
        var l = _kho.Lay(LopId);
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(false, null));
        Assert.Empty(l.GiamSatAi.HocVien);
        Assert.Equal(AiLop.Tat, l.AnhChup().Ai);
        Assert.Empty(Json(_ai.DuLieuNguoiDay(_gv, LopId)).GetProperty("hocVien").EnumerateArray());
        Assert.False(_khoAi.TimCanhBao(LopId, id)!.ChoAnh);                 // không còn ai gửi ảnh
        Assert.Equal(409, await Ma(() => GuiAnh("2222222222222222")));
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(true, null));
        Assert.Equal(404, await Ma(() => GuiAnh("2222222222222222")));
        Toi(20);
        await _ai.MotChuKy();
        Assert.DoesNotContain("chat", _lk.Topic);                            // hàng chờ chat của trạng thái cũ đã bỏ
    }

    // ---------- Chat (mục 45) ----------

    /// <summary>Tạo cảnh báo chơi cho học sinh (2 mẫu chơi liên tiếp).</summary>
    async Task TaoCanhBaoChoi(LopTruyCap hs, string nhan = "game")
    {
        await Gui(nhan, maMau: "1111111111111111", hs: hs);
        Toi(15);
        await Gui(nhan, maMau: "2222222222222222", hs: hs);
    }

    [Fact]
    public async Task Canh_bao_vao_chat_chi_nguoi_day_sau_khi_gom()
    {
        await BatGiamSat();
        await TaoCanhBaoChoi(_hs);
        await _ai.MotChuKy();
        Assert.DoesNotContain("chat", _lk.Topic);                            // chưa đủ ChatGomGiay (10 s)
        Toi(10);
        await _ai.MotChuKy();
        var tin = TinGui("chat").Single();
        Assert.Equal("nguoi-day", tin.GetProperty("pham").GetString());
        var tu = tin.GetProperty("tu");
        Assert.Equal(("tro-ly-ai", "Trợ lý AI", "he-thong"), (tu.GetProperty("danhTinh").GetString(), tu.GetProperty("ten").GetString(),
            tu.GetProperty("vaiTro").GetString()));
        Assert.Equal("Bé An — Màn hình: trò chơi — 2 lần liên tiếp, khoảng 20 giây", tin.GetProperty("noiDung").GetString());
        var cb = tin.GetProperty("canhBao").EnumerateArray().Single();
        Assert.Equal((DanhTinhHs, "Bé An", "man-hinh-choi"), (cb.GetProperty("danhTinh").GetString(), cb.GetProperty("hoTen").GetString(),
            cb.GetProperty("loai").GetString()));
        Assert.Equal(_khoAi.DanhSach(LopId, TimeSpan.FromHours(1)).Single().Id, cb.GetProperty("id").GetString());
        // Gói LiveKit chỉ tới người dạy (không bao giờ cả phòng).
        Assert.Equal([DanhTinhGv], NguoiNhanTopic("chat"));
        // Lịch sử: người dạy thấy, học sinh không.
        Assert.Single(_chat.LichSu(LopId, DanhTinhGv, true));
        Assert.Empty(_chat.LichSu(LopId, DanhTinhHs, false));
        Assert.Empty(_chat.LichSu(LopId, "tro-ly-ai", false));
        // Đánh giá / ảnh tới không tạo tin chat mới.
        Json(await GuiAnh("2222222222222222"));
        await _ai.DanhGia(_gv, LopId, cb.GetProperty("id").GetString()!, new YeuCauDanhGiaAi(true, null));
        Toi(60);
        await _ai.MotChuKy();
        Assert.Single(TinGui("chat"));
    }

    [Fact]
    public async Task Gom_nhieu_canh_bao_thanh_mot_tin_va_gioi_han_moi_phut()
    {
        _o.ChatGomGiay = 1;
        _o.ChatToiDaMoiPhut = 2;
        _o.ChanLapPhut = 0;
        await BatGiamSat();
        await TaoCanhBaoChoi(_hs);
        await Gui("video", maMau: "1111111111111111", hs: _hs2);
        Toi(15);
        await Gui("video", maMau: "2222222222222222", hs: _hs2);
        Toi(1);
        await _ai.MotChuKy();
        var tin = TinGui("chat").Single();
        Assert.Equal("2 cảnh báo AI: Bé An (màn hình: trò chơi); Bé Bình (màn hình: xem video)", tin.GetProperty("noiDung").GetString());
        Assert.Equal(2, tin.GetProperty("canhBao").GetArrayLength());
        // Tin thứ hai trong phút: được; tin thứ ba: chờ (không mất, gộp sau).
        Toi(15); await Gui("game", maMau: "3333333333333333"); Toi(1); await _ai.MotChuKy();
        Assert.Equal(2, TinGui("chat").Count());
        Toi(15); await Gui("game", maMau: "4444444444444444"); Toi(1); await _ai.MotChuKy();
        Toi(15); await Gui("game", maMau: "5555555555555555"); Toi(1); await _ai.MotChuKy();
        Assert.Equal(2, TinGui("chat").Count());
        Toi(30);
        await _ai.MotChuKy();
        var cuoi = TinGui("chat").Last();
        Assert.StartsWith("2 cảnh báo AI: Bé An (màn hình: trò chơi); Bé An (màn hình: trò chơi)", cuoi.GetProperty("noiDung").GetString());
    }

    [Fact]
    public async Task Tat_bao_chat_thi_khong_vao_chat_bat_lai_thi_co()
    {
        await BatGiamSat(baoChat: false);
        await TaoCanhBaoChoi(_hs);
        Toi(20);
        await _ai.MotChuKy();
        Assert.Contains("ai-canh-bao", _lk.Topic);
        Assert.DoesNotContain("chat", _lk.Topic);
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, null, true));
        _o.ChanLapPhut = 0;
        Toi(15);
        await Gui("game", maMau: "3333333333333333");
        Toi(10);
        await _ai.MotChuKy();
        Assert.Single(TinGui("chat"));
        // Đang có hàng chờ mà tắt baoChat → bỏ hàng chờ.
        Toi(15);
        await Gui("game", maMau: "4444444444444444");
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, null, false));
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(null, null, true));
        Toi(20);
        await _ai.MotChuKy();
        Assert.Single(TinGui("chat"));
    }

    [Fact]
    public async Task Che_do_chat_tat_khong_anh_huong_tin_ai()
    {
        await BatGiamSat();
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.CheDoChat = CheDoChat.Tat;
        await TaoCanhBaoChoi(_hs);
        Toi(10);
        await _ai.MotChuKy();
        Assert.Single(TinGui("chat"));
    }

    [Fact]
    public void Noi_dung_tin_gop_cat_20_muc_va_1000_ky_tu()
    {
        CanhBaoAi Cb(int i, string loai = LoaiCanhBao.NhinNgoai, string? ten = null) =>
            new($"20261125-140000-000-{i:x6}", Luc.UtcDateTime, LopId, $"hv-{i}", ten ?? $"Học sinh {i}", loai, "Nhìn ra chỗ khác hơn 1 phút",
                null, null, [], null, null);
        var ds = Enumerable.Range(1, 25).Select(i => Cb(i)).ToList();
        var nd = BaoChatAi.NoiDung(ds);
        Assert.StartsWith("25 cảnh báo AI: Học sinh 1 (nhìn ra chỗ khác); Học sinh 2 (nhìn ra chỗ khác)", nd);
        Assert.EndsWith("Học sinh 20 (nhìn ra chỗ khác) … và 5 cảnh báo khác", nd);
        var dai = Enumerable.Range(1, 20).Select(i => Cb(i, ten: new string('A', 80))).ToList();
        nd = BaoChatAi.NoiDung(dai);
        Assert.True(nd.Length <= LuatChat.DaiToiDa);
        Assert.Contains("cảnh báo khác", nd);
        Assert.Equal("Học sinh — Nhìn ra chỗ khác hơn 1 phút", BaoChatAi.NoiDung([Cb(1, ten: "") with { HoTen = null }]));
        Assert.Equal(["không thấy mặt", "nhìn ra chỗ khác", "nhắm mắt", "điện thoại", "rời trang lớp học", "màn hình: mạng xã hội / chat"],
            new[] { LoaiCanhBao.KhongThayMat, LoaiCanhBao.NhinNgoai, LoaiCanhBao.NhamMat, LoaiCanhBao.DienThoai, LoaiCanhBao.TabAn }
                .Select(x => BaoChatAi.LoaiNgan(Cb(1, x))).Append(BaoChatAi.LoaiNgan(Cb(1, LoaiCanhBao.ManHinhChoi) with { Nhan = "mang-xa-hoi" })));
    }

    // ---------- Ảnh JPEG ----------

    [Fact]
    public void Doc_chieu_rong_jpeg()
    {
        Assert.Equal(640, DieuPhoiAi.RongJpeg(Jpeg()));
        Assert.Equal(1280, DieuPhoiAi.RongJpeg(Jpeg(1280, 720)));
        Assert.Null(DieuPhoiAi.RongJpeg([0xFF, 0xD8, 0xFF, 0xDA, 0, 2]));   // SOS trước SOF
        Assert.Null(DieuPhoiAi.RongJpeg([0xFF, 0xD8, 0x00]));
        Assert.Null(DieuPhoiAi.RongJpeg([0xFF, 0xD8, 0xFF, 0xC0, 0x00, 0x11, 8]));   // cụt
        Assert.Equal((1280, 720), DieuPhoiAi.KichThuocJpeg(Jpeg(1280, 720)));
    }

    [Fact]
    public async Task Anh_qua_cao_413()
    {
        await BatGiamSat();
        await Gui("game", 0.93, maMau: "1111111111111111");
        Toi(30);
        Assert.True((await Gui("game", 0.93, maMau: "2222222222222222")).CanAnh);
        // 1280×65500 một màu: nén vài KB nhưng giải nén ~335 MB trên trang người dạy.
        Assert.Equal(413, await Ma(() => GuiAnh("2222222222222222", Jpeg(1280, 65500))));
        Assert.Equal(413, await Ma(() => GuiAnh("2222222222222222", Jpeg(960, 0))));
        // Màn hình dọc thu về rộng 960 vẫn nhận (trả chỗ sau lần sai).
        Json(await GuiAnh("2222222222222222", Jpeg(960, 1707)));
    }

    // ---------- Tắt giám sát giữa chừng / mất tín hiệu / đánh giá trước khi có ảnh ----------

    [Fact]
    public async Task Bat_giam_sat_sau_khi_hoc_sinh_vao_van_tao_dong_mat_tin_hieu()
    {
        _kho.Lay(LopId);
        var l = _kho.Lay(LopId);
        lock (l.Khoa) l.DangTrongPhong.Add(DanhTinhHs);                       // vào lớp khi chưa giám sát
        await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(true, null));       // bật sau; học sinh chặn /ai/*, tab không đổi
        await _ai.MotChuKy();
        Assert.True(l.GiamSatAi.HocVien.ContainsKey(DanhTinhHs));
        Toi(150 + 2 * _o.ChuKyNheGiay);
        await _ai.MotChuKy();
        var hv = Json(_ai.DuLieuNguoiDay(_gv, LopId)).GetProperty("hocVien").EnumerateArray().Single();
        Assert.Equal(DanhTinhHs, hv.GetProperty("danhTinh").GetString());
        var man = hv.GetProperty("may").GetProperty("manHinh");
        Assert.Equal(("tat", "mat-tin-hieu"), (man.GetProperty("bac").GetString(), man.GetProperty("lyDo").GetString()));
    }

    [Fact]
    public async Task Danh_gia_truoc_khi_co_anh_thi_anh_toi_sau_van_vao_bo_mau()
    {
        await BatGiamSat();
        await Gui("game", 0.93, maMau: "1111111111111111");
        Toi(30);
        Assert.True((await Gui("game", 0.93, maMau: "2222222222222222")).CanAnh);
        var id = TinGui("ai-canh-bao").Last().GetProperty("id").GetString()!;
        await _ai.DanhGia(_gv, LopId, id, new YeuCauDanhGiaAi(true, null));   // còn "Đang chờ ảnh…"
        var manifest = Path.Combine(_khoAi.ThuMuc, "nhan", "manifest.jsonl");
        Assert.Equal(JsonValueKind.Null, JsonDocument.Parse(File.ReadAllLines(manifest).Single()).RootElement.GetProperty("tep").ValueKind);
        var anh = Jpeg(960, 540);
        Json(await GuiAnh("2222222222222222", anh));
        var dong = File.ReadAllLines(manifest);
        Assert.Equal(2, dong.Length);
        var tep = JsonDocument.Parse(dong[1]).RootElement.GetProperty("tep").GetString()!;
        Assert.Equal($"game/{LopId:N}-{id}.jpg", tep);
        Assert.Equal(anh, File.ReadAllBytes(Path.Combine(_khoAi.ThuMuc, "nhan", tep)));
    }

    [Fact]
    public async Task Tat_giam_sat_luc_dang_gui_canh_bao_thi_het_cho_anh()
    {
        await BatGiamSat();
        await Gui("game", 0.93, maMau: "1111111111111111");
        Toi(30);
        // Tắt giám sát đúng lúc máy chủ đang gửi ai-canh-bao (sau khi lưu, trước XinAnh).
        var daTat = false;
        _lk.TruocKhiGui = async topic =>
        {
            if (topic != "ai-canh-bao" || daTat) return;
            daTat = true;
            await _ai.DatCaiDat(_gv, LopId, new YeuCauCaiDatAi(false, null));
        };
        var kq = await Gui("game", 0.93, maMau: "2222222222222222");
        Assert.Equal(new KetQuaMauManHinh("bo-qua", false), kq);
        var tin = TinGui("ai-canh-bao").Last();
        Assert.False(tin.GetProperty("choAnh").GetBoolean());               // người dạy không còn thấy "Đang chờ ảnh…"
        Assert.False(_khoAi.TimCanhBao(LopId, tin.GetProperty("id").GetString()!)!.ChoAnh);
    }

    [Fact]
    public async Task Don_dep_xoa_chat_ngay_cu_ca_tin_ai_lan_tin_thuong()
    {
        // Chat chỉ dùng trong buổi: qua ngày là lần dọn đầu tiên xoá hết, cả tin AI (tên học sinh + lý do) lẫn tin thường.
        await BatGiamSat();
        await TaoCanhBaoChoi(_hs);
        Toi(10);
        await _ai.MotChuKy();
        _chat.Them(LopId, LuatChat.Tao(_gv.Nguoi, CheDoChat.CaLop, new YeuCauChat("Chào cả lớp", null), _ => null, _gio.GetUtcNow()));
        Assert.Equal(2, _chat.LichSu(LopId, DanhTinhGv, true).Count);
        var dir = Path.Combine(_tam.DuongDan, "chat", LopId.ToString());
        var don = new DonDepNhanDien(_khoAi, _o, _gio, NullLogger<DonDepNhanDien>.Instance, _chat);
        don.MotLan();
        Assert.Equal(2, _chat.LichSu(LopId, DanhTinhGv, true).Count);       // cùng ngày: giữ
        Toi(3600 * 24);
        don.MotLan();
        Assert.False(Directory.Exists(dir) && Directory.GetFiles(dir, "*.jsonl").Length > 0);
        Assert.Empty(_chat.LichSu(LopId, DanhTinhGv, true));
        Assert.Empty(new KhoChat(Path.Combine(_tam.DuongDan, "chat"), _gio).LichSu(LopId, DanhTinhGv, true));
    }
}
