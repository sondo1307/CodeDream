using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>LiveKit giả: trả lời Twirp RoomService / Egress, ghi lại các lần gọi.</summary>
sealed class LiveKitGia : HttpMessageHandler
{
    public readonly ConcurrentDictionary<string, string> NguoiTrongPhong = new(); // phòng → JSON participants
    public readonly ConcurrentQueue<(string PhuongThuc, JsonElement Than)> DaGoi = new();
    /// <summary>Trả lời ListEgress theo room_name (egress đang chạy), JSON items.</summary>
    public string? GhiDangChay;
    /// <summary>Phương thức Twirp trả 503 (giả LiveKit lỗi).</summary>
    public readonly ConcurrentDictionary<string, bool> Loi = new();
    /// <summary>Chạy trước khi ghi nhận một SendData (theo topic): giả việc khác chen vào lúc máy chủ đang gửi.</summary>
    public Func<string, Task>? TruocKhiGui;

    public IEnumerable<string> Topic => DaGoi.Where(g => g.PhuongThuc == "SendData").Select(g => g.Than.GetProperty("topic").GetString()!);

    public string DuLieuGui(string topic) => Encoding.UTF8.GetString(Convert.FromBase64String(
        DaGoi.Last(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == topic).Than.GetProperty("data").GetString()!));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var phuongThuc = request.RequestUri!.Segments[^1];
        var than = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct)).RootElement.Clone();
        if (TruocKhiGui is { } truoc && phuongThuc == "SendData") await truoc(than.GetProperty("topic").GetString()!);
        DaGoi.Enqueue((phuongThuc, than));
        if (Loi.ContainsKey(phuongThuc))
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
        string tra = phuongThuc switch
        {
            "ListRooms" => JsonSerializer.Serialize(new
            {
                rooms = NguoiTrongPhong.Keys.Where(p => !than.TryGetProperty("names", out var n)
                    || n.EnumerateArray().Any(x => x.GetString() == p)).Select(p => new { name = p }),
            }),
            "ListParticipants" => NguoiTrongPhong.TryGetValue(than.GetProperty("room").GetString()!, out var ds) ? ds : """{"participants":[]}""",
            "StartRoomCompositeEgress" => """{"egress_id":"EG_1"}""",
            "ListEgress" when than.TryGetProperty("room_name", out _) && GhiDangChay is not null => GhiDangChay,
            _ => "{}",
        };
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(tra, Encoding.UTF8, "application/json") };
    }
}

/// <summary>QLĐT giả trong bộ nhớ cho thử đơn vị.</summary>
sealed class QldtGia : IQldtClient
{
    public List<BuoiQldt> Lich = [];
    public readonly ConcurrentQueue<YeuCauDiemDanhOnline> DaGhi = new();
    public Func<YeuCauDiemDanhOnline, KetQuaDiemDanhOnline>? Ghi;
    /// <summary>(v5) A6 đã nhận; GhiGv: trả lời tuỳ chỉnh (ném QldtException để giả lỗi).</summary>
    public readonly ConcurrentQueue<YeuCauGvVaoLop> DaGhiGv = new();
    public Func<YeuCauGvVaoLop, KetQuaGvVaoLop>? GhiGv;

    public Task<DangNhapQldt> DangNhapAsync(string taiKhoan, string matKhau, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<HocSinhQldt> HocSinhAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<List<LopQldt>> LopCuaNguoiDayAsync(Guid userId, bool boQuaBoNho = false, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<List<BuoiQldt>> LichCuaLopAsync(Guid lopId, DateTimeOffset tu, DateTimeOffset den, CancellationToken ct = default) => Task.FromResult(Lich);
    public Task<DiemDanhBuoiQldt> DiemDanhBuoiAsync(Guid buoiId, CancellationToken ct = default) =>
        Task.FromResult(new DiemDanhBuoiQldt(Lich.First(b => b.Id == buoiId), [], [], []));
    public Task<KetQuaDiemDanhOnline> GhiDiemDanhOnlineAsync(Guid buoiId, YeuCauDiemDanhOnline yc, CancellationToken ct = default)
    {
        DaGhi.Enqueue(yc);
        return Task.FromResult(Ghi?.Invoke(yc) ?? new KetQuaDiemDanhOnline(buoiId,
            [.. yc.Items.Select(i => new KetQuaMucDiemDanh(i.HocVienId, i.TrangThai, "da_ghi", null))], []));
    }
    public Task<KetQuaGvVaoLop> GhiGvVaoLopAsync(Guid buoiId, YeuCauGvVaoLop yc, CancellationToken ct = default)
    {
        DaGhiGv.Enqueue(yc);
        return Task.FromResult(GhiGv?.Invoke(yc) ?? new KetQuaGvVaoLop(buoiId,
            [.. yc.Items.Select(i => new KetQuaMucGvVaoLop(i.NguoiDungId, "da_ghi", null, i.GioVao, 0, "nguoi_day", null))]));
    }
}

public sealed partial class V3Tests : IDisposable
{
    static readonly TimeSpan Vn7 = TimeSpan.FromHours(7);
    static readonly DateTimeOffset S = new(2026, 11, 22, 19, 30, 0, Vn7);
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    static readonly Guid Hv1 = Guid.Parse("30000000-0000-0000-0000-000000000001");
    const string DanhTinhHv1 = "hv-30000000000000000000000000000001";

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(S.AddMinutes(5));
    readonly LiveKitGia _lk = new();
    readonly QldtGia _qldt = new();
    readonly LichHocOptions _o = new();
    readonly KhoTrangThaiLop _kho;
    readonly KhoBuoi _khoBuoi;
    readonly DieuPhoiLop _dp;
    readonly DiemDanhLop _dd;
    readonly DongHoLop _dongHo;
    readonly BuoiQldt _buoi = new(Guid.Parse("50000000-0000-0000-0000-000000000001"), S, 120, S.AddMinutes(120), "theo_ke_hoach", null, true);

    public V3Tests()
    {
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        var qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        _kho = new KhoTrangThaiLop(_gio);
        _khoBuoi = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio);
        var ghi = new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio);
        _dp = new DieuPhoiLop(qt, _kho, ghi, _gio, NullLogger<DieuPhoiLop>.Instance);
        _dd = new DiemDanhLop(_qldt, _khoBuoi, _kho, _dp, _o, _gio, NullLogger<DiemDanhLop>.Instance);
        var khoBang = new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio);
        _dongHo = new DongHoLop(_kho, new KhoLich(_qldt, _o, _gio), _khoBuoi, _dd, _dp, qt, khoBang, _o, _gio, NullLogger<DongHoLop>.Instance);
        _qldt.Lich = [_buoi];
    }

    public void Dispose() => _tam.Dispose();

    static string Nguoi(params (string DanhTinh, long JoinedAt, bool ManHinh)[] ds) => JsonSerializer.Serialize(new
    {
        participants = ds.Select(d => new
        {
            identity = d.DanhTinh,
            joined_at = d.JoinedAt.ToString(), // Twirp trả int64 dạng chuỗi
            tracks = d.ManHinh ? new object[] { new { sid = "TR_s", type = "VIDEO", source = "SCREEN_SHARE" } } : [],
        }),
    });

    [Fact]
    public void Can_tu_ghi_moi_nhanh()
    {
        var m = TinhLich.Moc(_buoi, _o);
        var t = S.AddMinutes(1);
        bool Can(MocBuoi? b = null, DateTimeOffset? luc = null, bool daKetThuc = false, bool coGv = true, bool dangGhi = false,
            bool dangBatDau = false, bool gvDaDung = false, int soLan = 0, DateTimeOffset? loiCuoi = null) =>
            TuGhiHinh.CanTuGhi(b ?? m, luc ?? t, daKetThuc, coGv, dangGhi, dangBatDau, gvDaDung, soLan, loiCuoi);
        Assert.True(Can());
        Assert.False(TuGhiHinh.CanTuGhi(null, t, false, true, false, false, false, 0, null));
        Assert.False(Can(luc: S.AddSeconds(-1)));   // trước giờ học
        Assert.True(Can(luc: S));
        Assert.True(Can(luc: m.D.AddSeconds(-1)));
        Assert.False(Can(luc: m.D));
        Assert.False(Can(daKetThuc: true));
        Assert.False(Can(coGv: false));
        Assert.False(Can(dangGhi: true));
        Assert.False(Can(dangBatDau: true));
        Assert.False(Can(gvDaDung: true));
        Assert.True(Can(soLan: 2));
        Assert.False(Can(soLan: 3));
        Assert.False(Can(loiCuoi: t.AddSeconds(-59)));
        Assert.True(Can(loiCuoi: t.AddSeconds(-60)));
    }

    [Fact]
    public void Ten_file_ghi_hinh_co_buoi_va_buoi_luc()
    {
        var gio = new GioCoDinh(new DateTimeOffset(2026, 11, 22, 12, 30, 12, 345, TimeSpan.Zero));
        var k = new KhoGhiHinh(Path.Combine(_tam.DuongDan, "g"), "/out", "CodeDream", gio);
        var (ten, egress) = k.FileMoi(LopId, S);
        Assert.Equal("buoi-20261122-1930_20261122-193012-345.mp4", ten); // phần lúc ghi cũng giờ VN, máy ở UTC
        Assert.Equal($"/out/CodeDream/{LopId:N}/{ten}", egress);
        Assert.True(TenFileAnToan.HopLe(ten, ".mp4"));
        Assert.Equal(S, KhoGhiHinh.BuoiLuc(ten));
        Assert.Equal(Vn7, KhoGhiHinh.BuoiLuc(ten)!.Value.Offset);
        Assert.Null(KhoGhiHinh.BuoiLuc("20261122-123012-345.mp4"));
        Assert.Null(KhoGhiHinh.BuoiLuc("buoi-2026xx22-1930_1.mp4"));
        // Buổi bắt đầu giờ UTC vẫn đặt tên theo giờ VN.
        Assert.StartsWith("buoi-20261122-1930_", k.FileMoi(LopId, S.ToUniversalTime()).Ten);

        Directory.CreateDirectory(k.ThuMucLop(LopId));
        foreach (var f in new[] { "20261122-110000-000.mp4", "buoi-20261122-1930_20261122-123012-345.mp4", "buoi-20261123-0800_20261122-100000-000.mp4" })
            File.WriteAllBytes(Path.Combine(k.ThuMucLop(LopId), f), [1]);
        var ds = k.DanhSach(LopId);
        Assert.Equal(["buoi-20261122-1930_20261122-123012-345.mp4", "20261122-110000-000.mp4", "buoi-20261123-0800_20261122-100000-000.mp4"],
            ds.Select(f => f.Ten));
        Assert.Equal([S, null, new DateTimeOffset(2026, 11, 23, 8, 0, 0, Vn7)], ds.Select(f => f.BuoiLuc));
    }

    [Fact]
    public void Doc_nguoi_trong_phong_joined_at_so_va_chuoi_va_nguon_track()
    {
        var json = JsonDocument.Parse("""
            {"participants":[
              {"identity":"hv-1","joined_at":"1795350000","tracks":[{"sid":"TR_s","type":"VIDEO","source":"SCREEN_SHARE"},
                                                                    {"sid":"TR_c","type":1,"source":1}]},
              {"identity":"hv-2","joined_at":1795350060,"tracks":[{"sid":"TR_s2","type":1,"source":3}]},
              {"identity":"gv-1","joined_at":"1795350000","joined_at_ms":"1795350000123"},
              {"identity":"EG_1"}]}
            """).RootElement;
        var ds = QuanTriPhong.DocNguoi(json);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1795350000), ds[0].VaoLuc);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1795350060), ds[1].VaoLuc);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1795350000123), ds[2].VaoLuc);
        Assert.Null(ds[3].VaoLuc);
        Assert.Equal(["SCREEN_SHARE", "1"], ds[0].Track.Select(t => t.Nguon));
        Assert.True(ds[0].CoManHinh);
        Assert.True(ds[1].CoManHinh);
        Assert.False(ds[2].CoManHinh);
        Assert.False(ds[0].Track[1].LaManHinh);
    }

    [Fact]
    public void Trang_thai_lop_v3_trong_metadata()
    {
        var l = new LopDangHoc(LopId);
        var m = TinhLich.Moc(_buoi, _o);
        l.Buoi = m;
        l.SapKetThuc = m.D;
        l.EgressId = "EG_1";
        l.GhiTuDong = true;
        l.BangHien = true;
        l.TrinhChieu = new TrinhChieuDto(DanhTinhHv1, "Trần Bé An");
        var j = JsonDocument.Parse(l.Metadata()).RootElement;
        Assert.Equal(["khoaMic", "cheDoChat", "ghiHinh", "nhom", "ghiTuDong", "buoi", "sapKetThuc", "bang", "trinhChieu", "ai", "thietBi"],
            j.EnumerateObject().Select(p => p.Name));
        Assert.True(j.GetProperty("ghiTuDong").GetBoolean());
        var b = j.GetProperty("buoi");
        Assert.Equal("2026-11-22T19:30:00+07:00", b.GetProperty("batDau").GetString());
        Assert.Equal("2026-11-22T21:30:00+07:00", b.GetProperty("ketThuc").GetString());
        Assert.Equal("2026-11-22T22:00:00+07:00", b.GetProperty("tuDongLuc").GetString());
        Assert.Equal("Chủ nhật 22/11 · 19:30–21:30", b.GetProperty("nhan").GetString());
        Assert.Equal("2026-11-22T15:00:00Z", j.GetProperty("sapKetThuc").GetString());
        Assert.True(j.GetProperty("bang").GetProperty("hien").GetBoolean());
        Assert.False(j.GetProperty("bang").GetProperty("hocSinhVe").GetBoolean());
        Assert.Equal("Trần Bé An", j.GetProperty("trinhChieu").GetProperty("hoTen").GetString());
        l.EgressId = null; // không ghi thì ghiTuDong = false
        Assert.False(JsonDocument.Parse(l.Metadata()).RootElement.GetProperty("ghiTuDong").GetBoolean());
    }

    [Fact]
    public void Dat_buoi_bo_sap_ket_thuc_khi_doi_buoi()
    {
        var l = new LopDangHoc(LopId);
        var m = TinhLich.Moc(_buoi, _o);
        Assert.True(DongHoLop.DatBuoi(l, m));
        Assert.False(DongHoLop.DatBuoi(l, m));
        l.SapKetThuc = m.D;
        Assert.False(DongHoLop.DatBuoi(l, TinhLich.Moc(_buoi, _o)));
        Assert.NotNull(l.SapKetThuc);
        Assert.True(DongHoLop.DatBuoi(l, TinhLich.Moc(_buoi with { KetThuc = S.AddMinutes(150) }, _o))); // đổi giờ: phát lại
        Assert.Null(l.SapKetThuc);                                       // D khác: bỏ lời sắp kết thúc cũ
        Assert.True(DongHoLop.DatBuoi(l, null));
        Assert.Null(l.SapKetThuc);
    }

    [Fact]
    public void Lop_ket_thuc_giu_dau_toi_luc_tu_ket_thuc()
    {
        var kho = new KhoTrangThaiLop(_gio);
        kho.Lay(LopId);
        kho.Xoa(LopId, _gio.Luc.AddMinutes(30));
        Assert.True(kho.DaKetThuc(LopId));
        Assert.Equal(410, Assert.Throws<LoiApi>(() => kho.LayChoHocSinh(LopId)).Status);
        _gio.Luc = _gio.Luc.AddMinutes(31);
        Assert.False(kho.DaKetThuc(LopId));
        kho.DanhDauKetThuc(LopId, _gio.Luc.AddMinutes(1)); // nạp lại từ file buổi khi khởi động
        Assert.Equal(410, Assert.Throws<LoiApi>(() => kho.LayChoHocSinh(LopId)).Status);
    }

    [Fact]
    public async Task Quet_phong_ghi_vao_lop_va_bo_trinh_chieu_sau_hai_lan_vang()
    {
        var l = _kho.Lay(LopId);
        l.Buoi = TinhLich.Moc(_buoi, _o);
        l.NguoiDayDaVao.Add("gv-1");
        l.TrinhChieu = new TrinhChieuDto(DanhTinhHv1, "Trần Bé An");
        var vao = S.AddMinutes(3).AddSeconds(20);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhHv1, vao.ToUnixTimeSeconds(), true), ("gv-1", vao.ToUnixTimeSeconds(), false));

        await _dongHo.QuetPhong(l, default);
        Assert.Contains(DanhTinhHv1, l.DangTrongPhong);
        Assert.True(l.CoNguoiDayPhongChinh);
        Assert.NotNull(l.TrinhChieu);
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        Assert.Equal(vao.UtcDateTime, f.Dong(Hv1).VaoLuc);
        await DoiDen(() => _qldt.DaGhi.Count >= 1);
        var muc = Assert.Single(Assert.Single(_qldt.DaGhi).Items);
        Assert.Equal(("tre", vao), (muc.TrangThai, muc.GioVao));
        await DoiDen(() => f.Dong(Hv1).DongBo == "da-ghi");
        await DoiDen(() => _lk.Topic.Contains("diem-danh"));
        Assert.Contains("\"trangThai\":\"muon\"", _lk.DuLieuGui("diem-danh"));

        // Quét lại (em vẫn ở đó): không gửi QLĐT lần nữa.
        await _dongHo.QuetPhong(l, default);
        await Task.Delay(100);
        Assert.Single(_qldt.DaGhi);

        // Hết track màn hình: lần quét đầu còn giữ, lần thứ hai bỏ trình chiếu và phát trạng thái.
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhHv1, vao.ToUnixTimeSeconds(), false), ("gv-1", vao.ToUnixTimeSeconds(), false));
        await _dongHo.QuetPhong(l, default);
        Assert.NotNull(l.TrinhChieu);
        var soMeta = _lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata");
        await _dongHo.QuetPhong(l, default);
        Assert.Null(l.TrinhChieu);
        Assert.True(_lk.DaGoi.Count(g => g.PhuongThuc == "UpdateRoomMetadata") > soMeta);
    }

    [Fact]
    public async Task Hang_doi_gui_lai_khi_qldt_loi_tam_roi_thanh_cong()
    {
        var lan = 0;
        _qldt.Ghi = yc => ++lan == 1 ? throw new QldtException("QLĐT tắt", 503)
            : new KetQuaDiemDanhOnline(_buoi.Id, [.. yc.Items.Select(i => new KetQuaMucDiemDanh(i.HocVienId, i.TrangThai, "da_ghi", null))], []);
        var b = TinhLich.Moc(_buoi, _o);
        var dong = _dd.GhiVao(LopId, b, Hv1, S.AddSeconds(40));
        Assert.Equal(("co-mat", 0), (dong.TrangThai, dong.PhutMuon));
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        await DoiDen(() => f.Dong(Hv1).LanThu == 1);
        Assert.Equal("cho-ghi", f.Dong(Hv1).DongBo);
        Assert.False(_dd.CoViecCho(f));
        _gio.Luc = _gio.Luc.AddSeconds(5);
        Assert.True(_dd.CoViecCho(f));
        await _dd.GuiNgay(f);
        Assert.Equal("da-ghi", f.Dong(Hv1).DongBo);
        Assert.Equal(2, _qldt.DaGhi.Count);

        // Lỗi cố định: không thử lại; "Ghi lại" (DongBo) gửi lại.
        _qldt.Ghi = _ => throw new QldtException("Lớp này không học online", 409);
        _dd.GhiVao(LopId, b, Hv1, S.AddSeconds(10)); // thấy sớm hơn: gửi lại giờ vào sớm hơn
        await DoiDen(() => f.Dong(Hv1).DongBo == "loi");
        Assert.Equal("Lớp này không học online", f.Dong(Hv1).Loi);
        _gio.Luc = _gio.Luc.AddMinutes(10);
        Assert.False(_dd.CoViecCho(f));
    }

    [Fact]
    public async Task Tu_ket_thuc_luc_D_gui_ket_thuc_tu_dong_va_chot_diem_danh()
    {
        var m = TinhLich.Moc(_buoi, _o);
        var l = _kho.Lay(LopId);
        l.Buoi = m;
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("gv-1", S.ToUnixTimeSeconds(), false)); // thầy cô trong lớp
        _dd.GhiVao(LopId, m, Hv1, S.AddMinutes(2));
        await DoiDen(() => _qldt.DaGhi.Count >= 1);

        // Tới lúc cảnh báo: sapKetThuc + sap-ket-thuc (một lần).
        _gio.Luc = m.CanhBao;
        await _dongHo.MotChuKy(default);
        Assert.Equal(m.D, l.SapKetThuc);
        Assert.Single(_lk.Topic, t => t == "sap-ket-thuc");
        await _dongHo.MotChuKy(default);
        Assert.Single(_lk.Topic, t => t == "sap-ket-thuc");

        _gio.Luc = m.D;
        await _dongHo.MotChuKy(default);
        Assert.Null(_kho.Tim(LopId));
        Assert.Equal("""{"tuDong":true}""", _lk.DuLieuGui("ket-thuc"));
        await DoiDen(() => _qldt.DaGhi.Any(y => y.KetThuc));
        var chot = _qldt.DaGhi.Last(y => y.KetThuc);
        Assert.Equal((Hv1, "tre"), (Assert.Single(chot.Items).HocVienId, chot.Items[0].TrangThai));
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        await DoiDen(() => f.Chot.ChotLuc is not null);
        Assert.NotNull(f.KetThucLuc);

        // Chu kỳ sau: không kết thúc / chốt lại.
        var soLan = _qldt.DaGhi.Count;
        await _dongHo.MotChuKy(default);
        Assert.Equal(soLan, _qldt.DaGhi.Count);
    }

    [Fact]
    public async Task Buoi_khong_ai_vao_thi_khong_ghi_gi_sang_qldt()
    {
        var l = _kho.Lay(LopId);
        l.Buoi = TinhLich.Moc(_buoi, _o);
        _gio.Luc = l.Buoi.D.AddMinutes(1);
        await _dongHo.MotChuKy(default);
        Assert.Empty(_qldt.DaGhi);
        Assert.Null(_khoBuoi.Tim(LopId, _buoi.Id));
    }

    static async Task DoiDen(Func<bool> dieuKien)
    {
        for (var i = 0; i < 100 && !dieuKien(); i++) await Task.Delay(30);
        Assert.True(dieuKien());
    }
}
