using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>(v5) Giờ vào lớp của người dạy (thiet-ke.md mục 34–36, 38.2).</summary>
public sealed class VaoLopGvTests : IDisposable
{
    static readonly TimeSpan Vn7 = TimeSpan.FromHours(7);
    static readonly DateTimeOffset S = new(2026, 11, 22, 19, 30, 0, Vn7);
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    static readonly Guid Gv1 = Guid.Parse("10000000-0000-0000-0000-000000000001");
    static readonly Guid Admin1 = Guid.Parse("10000000-0000-0000-0000-000000000002");
    static readonly string K1 = Gv1.ToString("N"), K2 = Admin1.ToString("N");
    static readonly string DanhTinhGv1 = NguoiDung.DanhTinhNguoiDay(Gv1), DanhTinhAdmin1 = NguoiDung.DanhTinhNguoiDay(Admin1);

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(S.AddMinutes(5));
    readonly LiveKitGia _lk = new();
    readonly QldtGia _qldt = new();
    readonly LichHocOptions _o = new();
    readonly KhoTrangThaiLop _kho;
    readonly KhoBuoi _khoBuoi;
    readonly QuanTriPhong _qt;
    readonly VaoLopGv _vao;
    readonly DongHoLop _dongHo;
    readonly BuoiQldt _buoi = new(Guid.Parse("50000000-0000-0000-0000-000000000001"), S, 120, S.AddMinutes(120), "theo_ke_hoach", null, true);
    readonly LopQldt _lop = new(LopId, "Python tối T3", "PY-T3", "dang_hoc", null, new NguoiQldt(Gv1, "Nguyễn Văn Giáo"), null, null, "online");

    public VaoLopGvTests()
    {
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        _qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        _kho = new KhoTrangThaiLop(_gio);
        _khoBuoi = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio);
        var dp = new DieuPhoiLop(_qt, _kho, new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio), _gio,
            NullLogger<DieuPhoiLop>.Instance);
        var dd = new DiemDanhLop(_qldt, _khoBuoi, _kho, dp, _o, _gio, NullLogger<DiemDanhLop>.Instance);
        _vao = new VaoLopGv(_qldt, _khoBuoi, _gio, NullLogger<VaoLopGv>.Instance);
        var khoBang = new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio);
        _dongHo = new DongHoLop(_kho, new KhoLich(_qldt, _o, _gio), _khoBuoi, dd, dp, _qt, khoBang, _o, _gio,
            NullLogger<DongHoLop>.Instance, null, _vao);
        _qldt.Lich = [_buoi];
    }

    public void Dispose() => _tam.Dispose();

    MocBuoi Moc => TinhLich.Moc(_buoi, _o);

    static FileBuoi TaoFile() => new()
    {
        LopId = LopId, BuoiId = Guid.NewGuid(), BatDau = S, KetThuc = S.AddMinutes(120), TuDongLuc = S.AddMinutes(150),
    };

    static GvVaoBuoi Dong(FileBuoi f, string k)
    {
        if (!f.GvVao.TryGetValue(k, out var d)) f.GvVao[k] = d = new GvVaoBuoi();
        return d;
    }

    static string Nguoi(params (string DanhTinh, DateTimeOffset Vao)[] ds) => JsonSerializer.Serialize(new
    {
        participants = ds.Select(d => new { identity = d.DanhTinh, joined_at = d.Vao.ToUnixTimeSeconds().ToString(), tracks = Array.Empty<object>() }),
    });

    static async Task DoiDen(Func<bool> dk, int ms = 3000)
    {
        for (var het = DateTime.UtcNow.AddMilliseconds(ms); DateTime.UtcNow < het; await Task.Delay(20))
            if (dk()) return;
        Assert.Fail("Hết giờ đợi");
    }

    static KetQuaGvVaoLop KetQua(Guid buoi, params (Guid Id, string KetQua, int? Phut, string? VaiTro)[] ds) =>
        new(buoi, [.. ds.Select(d => new KetQuaMucGvVaoLop(d.Id, d.KetQua, null, null, d.Phut, d.VaiTro, null))]);

    // ---------- Luật thuần ----------

    [Fact]
    public void Giu_gio_vao_som_nhat()
    {
        var d = new GvVaoBuoi();
        Assert.True(LuatVaoLopGv.GhiVao(d, S.AddMinutes(3)));
        Assert.True(d.CanGui);
        Assert.Equal("cho-ghi", d.DongBo);
        d.CanGui = false;
        Assert.False(LuatVaoLopGv.GhiVao(d, S.AddMinutes(9)));                       // vào lại muộn hơn: không đổi
        Assert.False(LuatVaoLopGv.GhiVao(d, S.AddMinutes(3).AddMilliseconds(-500))); // sớm hơn < 1 giây: không đổi
        Assert.False(d.CanGui);
        Assert.Equal(S.AddMinutes(3).UtcDateTime, d.VaoLuc);
        Assert.True(LuatVaoLopGv.GhiVao(d, S.AddMinutes(2)));                        // joined_at sớm hơn: lấy sớm nhất
        Assert.Equal(S.AddMinutes(2).UtcDateTime, d.VaoLuc);
        Assert.True(d.CanGui);
    }

    [Theory]
    [InlineData(-600, 0)]
    [InlineData(0, 0)]
    [InlineData(59, 0)]
    [InlineData(60, 1)]
    [InlineData(12 * 60 + 10, 12)]
    public void Phut_muon(int giay, int phut)
    {
        var d = new GvVaoBuoi();
        LuatVaoLopGv.GhiVao(d, S.AddSeconds(giay));
        Assert.Equal(phut, LuatVaoLopGv.PhutMuon(d, S));
        Assert.Null(LuatVaoLopGv.PhutMuon(null, S));
    }

    [Fact]
    public void Doi_gio_buoi_bo_dong_truoc_luc_mo_moi_va_gui_lai_dong_con_lai()
    {
        var f = TaoFile();
        LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(-10));   // vào theo lịch cũ (từ M cũ)
        LuatVaoLopGv.GhiVao(Dong(f, K2), S.AddMinutes(20));
        foreach (var d in f.GvVao.Values) { d.CanGui = false; d.DongBo = "da-ghi"; }
        // QLĐT lùi buổi 10 phút: M mới = 19:25; giờ vào 19:20 trước M mới → bỏ; 19:50 → gửi lại.
        var moi = TinhLich.Moc(_buoi with { Id = f.BuoiId, NgayGio = S.AddMinutes(10), KetThuc = S.AddMinutes(130) }, _o);
        Assert.True(LuatDiemDanh.DoiMoc(f, moi));
        Assert.False(f.GvVao.ContainsKey(K1));
        Assert.True(f.GvVao[K2].CanGui);
        Assert.Equal("cho-ghi", f.GvVao[K2].DongBo);

        // Chỉ đổi E (S giữ nguyên): không gửi lại.
        f.GvVao[K2].CanGui = false;
        Assert.True(LuatDiemDanh.DoiMoc(f, TinhLich.Moc(_buoi with { Id = f.BuoiId, NgayGio = S.AddMinutes(10), KetThuc = S.AddMinutes(150) }, _o)));
        Assert.False(f.GvVao[K2].CanGui);
    }

    [Fact]
    public void Dung_yeu_cau_gop_dong_toi_han_va_bat_buoc()
    {
        var f = TaoFile();
        var now = S.AddMinutes(5);
        LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(3).AddSeconds(20));
        LuatVaoLopGv.GhiVao(Dong(f, K2), S.AddMinutes(-1));
        var yc = LuatVaoLopGv.DungYeuCau(f, now, false, out var dongGui)!;
        Assert.Equal([K1, K2], dongGui);
        Assert.Equal([Gv1, Admin1], yc.Items.Select(i => i.NguoiDungId));
        Assert.Equal(Vn7, yc.Items[0].GioVao.Offset);
        Assert.Equal(S.AddMinutes(3).AddSeconds(20), yc.Items[0].GioVao);
        var json = JsonSerializer.Serialize(yc, QldtClient.Json);
        Assert.Contains("\"nguoi_dung_id\":\"10000000-0000-0000-0000-000000000001\"", json);
        Assert.Contains("\"gio_vao\":\"2026-11-22T19:33:20+07:00\"", json);

        f.GvVao[K1].ThuLaiLuc = now.AddSeconds(10).UtcDateTime;               // chưa tới hạn thử lại
        Assert.Equal([K2], (LuatVaoLopGv.DungYeuCau(f, now, false, out var g2) is not null ? g2 : []));
        LuatVaoLopGv.DungYeuCau(f, now, true, out var g3);                    // bắt buộc: gửi cả dòng chưa tới hạn
        Assert.Equal([K1, K2], g3);
        foreach (var d in f.GvVao.Values) d.CanGui = false;
        Assert.Null(LuatVaoLopGv.DungYeuCau(f, now, true, out _));
        Assert.False(LuatVaoLopGv.CoViecCho(f, now));
    }

    [Fact]
    public void Ap_ket_qua_da_ghi_giu_nguyen_bo_qua_va_doi_luc_dang_gui()
    {
        var f = TaoFile();
        var k3 = Guid.NewGuid();
        LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(12));
        LuatVaoLopGv.GhiVao(Dong(f, K2), S.AddMinutes(1));
        LuatVaoLopGv.GhiVao(Dong(f, k3.ToString("N")), S);
        var yc = LuatVaoLopGv.DungYeuCau(f, S.AddMinutes(13), false, out _)!;
        // Trong lúc chờ QLĐT: thấy admin1 vào sớm hơn (joined_at) → vẫn phải gửi lại.
        LuatVaoLopGv.GhiVao(f.GvVao[K2], S.AddSeconds(30));
        LuatVaoLopGv.ApKetQua(f, yc, KetQua(f.BuoiId, (Gv1, "da_ghi", 12, "nguoi_day"), (Admin1, "giu_nguyen", 1, "khac"), (k3, "bo_qua", null, null)));

        var d1 = f.GvVao[K1];
        Assert.Equal((false, "da-ghi", 12, "nguoi_day"), (d1.CanGui, d1.DongBo, d1.PhutMuonQldt, d1.VaiTroQldt));
        Assert.Equal(d1.VaoLuc, d1.DaGuiGioVao);
        var d2 = f.GvVao[K2];
        Assert.Equal((true, "cho-ghi", "khac"), (d2.CanGui, d2.DongBo, d2.VaiTroQldt));
        var d3 = f.GvVao[k3.ToString("N")];
        Assert.Equal((false, "loi", LuatVaoLopGv.LoiKhongCoNguoi), (d3.CanGui, d3.DongBo, d3.Loi));
    }

    [Fact]
    public void Ap_loi_tam_thu_lai_co_dinh_khong_thu_qua_han_thi_thoi()
    {
        var f = TaoFile();
        LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(2));
        var now = S.AddMinutes(3);
        var giay = new List<double>();
        for (var i = 0; i < 5; i++)
        {
            LuatVaoLopGv.DungYeuCau(f, now, true, out var dg);
            LuatVaoLopGv.ApLoi(f, dg, "QLĐT tắt", false, now);
            giay.Add((f.GvVao[K1].ThuLaiLuc!.Value - now.UtcDateTime).TotalSeconds);
        }
        Assert.Equal([5, 15, 60, 120, 120], giay);
        Assert.True(f.GvVao[K1].CanGui);
        Assert.False(LuatVaoLopGv.CoViecCho(f, now));
        Assert.True(LuatVaoLopGv.CoViecCho(f, now.AddSeconds(120)));

        LuatVaoLopGv.ApLoi(f, [K1], "Buổi học đã hủy", true, now);           // 409: không thử lại
        Assert.Equal((false, "loi", "Buổi học đã hủy"), (f.GvVao[K1].CanGui, f.GvVao[K1].DongBo, f.GvVao[K1].Loi));

        LuatVaoLopGv.GhiVao(f.GvVao[K1], S.AddMinutes(1));
        LuatVaoLopGv.ApLoi(f, [K1], "QLĐT tắt", false, f.KetThuc + LuatDiemDanh.HanGhi + TimeSpan.FromSeconds(1));
        Assert.Equal((false, LuatDiemDanh.HetHan), (f.GvVao[K1].CanGui, f.GvVao[K1].Loi));
    }

    [Fact]
    public void Luu_nap_file_buoi_giu_gv_vao_va_file_cu_khong_co_truong_nap_duoc()
    {
        var f = _khoBuoi.LayHoacTao(LopId, Moc);
        lock (f.Khoa) LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(4));
        _khoBuoi.Luu(f);
        var duong = Path.Combine(_tam.DuongDan, "buoi", LopId.ToString("N"), _buoi.Id.ToString("N") + ".json");
        var json = File.ReadAllText(duong);
        Assert.Contains("\"gvVao\"", json);
        var nap = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio).Tim(LopId, _buoi.Id)!;
        Assert.Equal(S.AddMinutes(4).UtcDateTime, nap.GvVao[K1].VaoLuc);
        Assert.True(nap.GvVao[K1].CanGui);

        // File bản 3/4 (không có gvVao).
        var cu = System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();
        cu.Remove("gvVao");
        File.WriteAllText(duong, cu.ToJsonString());
        var nap2 = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio).Tim(LopId, _buoi.Id)!;
        Assert.Empty(nap2.GvVao);
    }

    // ---------- Dịch vụ + quét phòng ----------

    [Fact]
    public async Task Quet_phong_ghi_nguoi_day_tu_luc_mo_lop_va_gui_qldt()
    {
        var l = _kho.Lay(LopId);
        l.Buoi = Moc;
        // gv1 ngồi sẵn từ trước lúc mở lớp; admin1 (quan-tri) vào sau S 3 phút; học sinh không phải người dạy.
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhGv1, Moc.M.AddMinutes(-30)), (DanhTinhAdmin1, S.AddMinutes(3)),
            ("hv-30000000000000000000000000000001", S));
        _gio.Luc = Moc.M.AddSeconds(-1);                     // trước M: không ghi
        await _dongHo.QuetPhong(l, default);
        Assert.Null(_khoBuoi.Tim(LopId, _buoi.Id)?.GvVao.GetValueOrDefault(K1));

        _gio.Luc = S.AddMinutes(4);
        await _dongHo.QuetPhong(l, default);
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        Assert.Equal(Moc.M.UtcDateTime, f.GvVao[K1].VaoLuc);           // kẹp về M
        Assert.Equal(S.AddMinutes(3).UtcDateTime, f.GvVao[K2].VaoLuc);  // quan-tri cũng ghi
        Assert.Equal(2, f.GvVao.Count);
        await DoiDen(() => f.GvVao.Values.All(d => d.DongBo == "da-ghi"));
        var items = _qldt.DaGhiGv.SelectMany(y => y.Items).ToList();
        Assert.Contains(items, i => i.NguoiDungId == Gv1 && i.GioVao == Moc.M);
        Assert.Contains(items, i => i.NguoiDungId == Admin1 && i.GioVao == S.AddMinutes(3));

        // Quét lại: không gửi thêm.
        var so = _qldt.DaGhiGv.Count;
        await _dongHo.QuetPhong(l, default);
        await Task.Delay(100);
        Assert.Equal(so, _qldt.DaGhiGv.Count);
    }

    [Fact]
    public async Task Quet_phong_khong_co_buoi_thi_khong_ghi_va_nguoi_day_o_phong_nhom_van_ghi()
    {
        var l = _kho.Lay(LopId);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhGv1, S));
        await _dongHo.QuetPhong(l, default);                // b = null (chế độ thử ngoài giờ)
        Assert.Empty(_khoBuoi.TatCa());
        Assert.Empty(_qldt.DaGhiGv);

        l.Buoi = Moc;
        l.DatNhom(new ChiaNhom(null, [new NhomLop(1, "Nhóm 1", [])]));
        _lk.NguoiTrongPhong.Clear();
        _lk.NguoiTrongPhong[TenPhong.Nhom(LopId, 1)] = Nguoi((DanhTinhGv1, S.AddMinutes(2)));
        await _dongHo.QuetPhong(l, default);
        Assert.Equal(S.AddMinutes(2).UtcDateTime, _khoBuoi.Tim(LopId, _buoi.Id)!.GvVao[K1].VaoLuc);
    }

    [Fact]
    public async Task Qldt_loi_tam_thi_thu_lai_qua_chu_ky_dong_ho()
    {
        var lan = 0;
        _qldt.GhiGv = yc => ++lan == 1 ? throw new QldtException("QLĐT tắt", 503)
            : new KetQuaGvVaoLop(_buoi.Id, [.. yc.Items.Select(i => new KetQuaMucGvVaoLop(i.NguoiDungId, "da_ghi", null, i.GioVao, 7, "nguoi_day",
                new KhoanTruQldt(50000, "ap_dung")))]);
        var kq = _vao.GhiVao(LopId, Moc, Gv1, S.AddMinutes(7).AddSeconds(5));
        Assert.Equal((7, "19:30"), (kq!.PhutMuon, kq.GioBatDau));
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        await DoiDen(() => f.GvVao[K1].LanThu == 1);
        Assert.False(_vao.CoViecCho(f));
        _gio.Luc = _gio.Luc.AddSeconds(5);
        Assert.True(_vao.CoViecCho(f));
        await _dongHo.MotChuKy(default);
        await DoiDen(() => f.GvVao[K1].DongBo == "da-ghi");
        Assert.Equal(7, f.GvVao[K1].PhutMuonQldt);
        Assert.Equal(2, _qldt.DaGhiGv.Count);
    }

    [Fact]
    public async Task Qldt_loi_co_dinh_khong_thu_lai()
    {
        _qldt.GhiGv = _ => throw new QldtException("Buổi học đã hủy", 409);
        _vao.GhiVao(LopId, Moc, Gv1, S);
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        await DoiDen(() => f.GvVao[K1].DongBo == "loi");
        Assert.Equal("Buổi học đã hủy", f.GvVao[K1].Loi);
        _gio.Luc = _gio.Luc.AddMinutes(10);
        Assert.False(_vao.CoViecCho(f));
    }

    [Fact]
    public async Task Lan_dau_vao_tu_gio_ket_thuc_khong_ghi_con_dong_da_co_van_giu()
    {
        // E = S + 120: vào lần đầu lúc E (chào lớp sau giờ học) → không ghi, không gửi QLĐT (như chưa vào lớp).
        _gio.Luc = S.AddMinutes(125);
        Assert.Null(_vao.GhiVao(LopId, Moc, Gv1, S.AddMinutes(120)));
        Assert.Null(_vao.GhiVao(LopId, Moc, Gv1, S.AddMinutes(124)));
        var f = _khoBuoi.Tim(LopId, _buoi.Id)!;
        Assert.False(f.GvVao.ContainsKey(K1));
        // Vào trước E thì ghi; thấy lại sau E (đang ngồi trong phòng) không đổi giờ đã có.
        Assert.Equal(119, _vao.GhiVao(LopId, Moc, Admin1, S.AddMinutes(119).AddSeconds(30))!.PhutMuon);
        Assert.Equal(119, _vao.GhiVao(LopId, Moc, Admin1, S.AddMinutes(122))!.PhutMuon);
        await DoiDen(() => _qldt.DaGhiGv.Count == 1);
        Assert.DoesNotContain(_qldt.DaGhiGv, y => y.Items.Any(i => i.NguoiDungId == Gv1));
    }

    [Fact]
    public async Task Qldt_400_ca_yeu_cau_thi_gui_lai_tung_dong_loi_gio_thi_thu_lai()
    {
        // QLĐT kiểm cả yêu cầu: dòng của Admin1 sai giờ → 400 cho cả hai dòng. Gửi lại từng dòng: Gv1 vẫn được ghi.
        _qldt.GhiGv = yc =>
        {
            if (yc.Items.Any(i => i.NguoiDungId == Admin1))
                throw new QldtException("Dữ liệu giờ vào lớp không hợp lệ: gio_vao ngoài khoảng giờ của buổi học", 400);
            return new KetQuaGvVaoLop(_buoi.Id, [.. yc.Items.Select(i => new KetQuaMucGvVaoLop(i.NguoiDungId, "da_ghi", null, i.GioVao, 3, "nguoi_day", null))]);
        };
        var f = _khoBuoi.LayHoacTao(LopId, Moc);
        lock (f.Khoa)
        {
            LuatVaoLopGv.GhiVao(Dong(f, K1), S.AddMinutes(3));
            LuatVaoLopGv.GhiVao(Dong(f, K2), S.AddMinutes(4));
        }
        await _vao.GuiNgay(f);
        Assert.Equal("da-ghi", f.GvVao[K1].DongBo);
        Assert.Equal(3, f.GvVao[K1].PhutMuonQldt);
        // Lỗi kiểm giờ có thể hết (lịch chưa đồng bộ, lệch đồng hồ): chờ thử lại, không thôi hẳn.
        Assert.Equal(("cho-ghi", 1, true), (f.GvVao[K2].DongBo, f.GvVao[K2].LanThu, f.GvVao[K2].CanGui));
        Assert.Equal(3, _qldt.DaGhiGv.Count);

        // 400 khác (không do kiểm giờ) của một dòng: dòng đó thôi hẳn.
        _qldt.GhiGv = _ => throw new QldtException("Dữ liệu giờ vào lớp không hợp lệ: nguoi_dung_id sai", 400);
        await _vao.GuiNgay(f, batBuoc: true);
        Assert.Equal(("loi", false), (f.GvVao[K2].DongBo, f.GvVao[K2].CanGui));
        Assert.Equal("da-ghi", f.GvVao[K1].DongBo);
    }

    [Theory]
    [InlineData("Dữ liệu giờ vào lớp không hợp lệ: gio_vao ngoài khoảng giờ của buổi học", true)]
    [InlineData("Dữ liệu giờ vào lớp không hợp lệ: gio_vao ở tương lai", true)]
    [InlineData("Dữ liệu giờ vào lớp không hợp lệ: thiếu items", false)]
    public void Loi_gio_co_the_het(string loi, bool coTheHet) => Assert.Equal(coTheHet, LuatVaoLopGv.LoiGioCoTheHet(loi));

    // ---------- /da-vao của người dạy ----------

    [Fact]
    public async Task Da_vao_nguoi_day_409_khi_chua_o_phong_roi_tra_gv_vao_lop()
    {
        var t = new LopTruyCap(new NguoiDung(Gv1, "Nguyễn Văn Giáo", VaiTro.ThayCo, null), _lop);
        Assert.Equal(409, (await Assert.ThrowsAsync<LoiApi>(() => LopEndpoints.NguoiDayDaVao(t, _kho, _qt, _vao, _gio, default))).Status);
        var l = _kho.Lay(LopId);
        // Không có buổi hiện tại: gvVaoLop = null.
        var r0 = JsonSerializer.SerializeToElement(await LopEndpoints.NguoiDayDaVao(t, _kho, _qt, _vao, _gio, default),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(JsonValueKind.Null, r0.GetProperty("gvVaoLop").ValueKind);

        l.Buoi = Moc;
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi(("hv-30000000000000000000000000000001", S));
        Assert.Equal(409, (await Assert.ThrowsAsync<LoiApi>(() => LopEndpoints.NguoiDayDaVao(t, _kho, _qt, _vao, _gio, default))).Status);

        var vao = S.AddMinutes(12).AddSeconds(10);
        _gio.Luc = vao.AddSeconds(2);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhGv1, vao));
        var r = JsonSerializer.SerializeToElement(await LopEndpoints.NguoiDayDaVao(t, _kho, _qt, _vao, _gio, default),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var g = r.GetProperty("gvVaoLop");
        Assert.Equal(12, g.GetProperty("phutMuon").GetInt32());
        Assert.Equal("19:30", g.GetProperty("gioBatDau").GetString());
        Assert.Equal(vao.UtcDateTime, g.GetProperty("vaoLuc").GetDateTime().ToUniversalTime());
        Assert.EndsWith("Z", g.GetProperty("vaoLuc").GetString());
        Assert.Equal(S, g.GetProperty("batDau").GetDateTimeOffset());
        Assert.Equal(JsonValueKind.Null, r.GetProperty("diemDanh").ValueKind);
        await DoiDen(() => _qldt.DaGhiGv.Any(y => y.Items.Any(i => i.NguoiDungId == Gv1 && i.GioVao == vao)));
    }

    [Fact]
    public async Task Da_vao_quan_tri_khong_day_buoi_van_ghi_nhung_khong_bao_vao_muon()
    {
        var t = new LopTruyCap(new NguoiDung(Admin1, "Quản Trị", VaiTro.QuanTri, null), _lop);
        var l = _kho.Lay(LopId);
        l.Buoi = Moc;
        var vao = S.AddMinutes(40);
        _gio.Luc = vao.AddSeconds(2);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhAdmin1, vao));
        var r = JsonSerializer.SerializeToElement(await LopEndpoints.NguoiDayDaVao(t, _kho, _qt, _vao, _gio, default),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(JsonValueKind.Null, r.GetProperty("gvVaoLop").ValueKind);
        // Vẫn ghi để QLĐT quyết vai trò (khac, không trừ lương).
        await DoiDen(() => _qldt.DaGhiGv.Any(y => y.Items.Any(i => i.NguoiDungId == Admin1)));

        // GV lớp trong buổi có người dạy thay (nguoi_day của buổi chỉ có người thay): cũng không báo.
        var thay = new NguoiQldt(Guid.Parse("10000000-0000-0000-0000-000000000009"), "Người Dạy Thay");
        l.Buoi = TinhLich.Moc(_buoi with { GiaoVienThay = thay, NguoiDay = [thay] }, _o);
        var tGv = new LopTruyCap(new NguoiDung(Gv1, "Nguyễn Văn Giáo", VaiTro.ThayCo, null), _lop);
        _lk.NguoiTrongPhong[l.PhongChinh] = Nguoi((DanhTinhGv1, vao));
        _gio.Luc = _gio.Luc.AddSeconds(5);
        var r2 = JsonSerializer.SerializeToElement(await LopEndpoints.NguoiDayDaVao(tGv, _kho, _qt, _vao, _gio, default),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(JsonValueKind.Null, r2.GetProperty("gvVaoLop").ValueKind);
    }

    // ---------- QldtClient ----------

    [Fact]
    public void Qldt_client_doc_ket_qua_a6()
    {
        var co = JsonDocument.Parse("""
            { "buoi_id": "50000000-0000-0000-0000-000000000001", "ket_qua": [
              { "nguoi_dung_id": "10000000-0000-0000-0000-000000000001", "ket_qua": "da_ghi", "ly_do": null,
                "gio_vao": "2026-11-22T19:42:10+07:00", "phut_muon": 12, "vai_tro": "nguoi_day",
                "khoan_tru": { "so_tien": 50000, "trang_thai": "ap_dung" } },
              { "nguoi_dung_id": "10000000-0000-0000-0000-000000000002", "ket_qua": "giu_nguyen", "ly_do": "som_hon_da_co",
                "gio_vao": "2026-11-22T19:31:00+07:00", "phut_muon": 1, "vai_tro": "khac", "khoan_tru": null },
              { "nguoi_dung_id": "10000000-0000-0000-0000-000000000009", "ket_qua": "bo_qua", "ly_do": "khong_co_nguoi",
                "gio_vao": null, "phut_muon": null, "vai_tro": null } ] }
            """).RootElement;
        var kq = QldtClient.DocKetQuaGvVaoLop(co);
        Assert.Equal(_buoi.Id, kq.BuoiId);
        Assert.Equal(3, kq.KetQua.Count);
        Assert.Equal((12, "nguoi_day", 50000m, "ap_dung"), (kq.KetQua[0].PhutMuon, kq.KetQua[0].VaiTro, kq.KetQua[0].KhoanTru!.SoTien,
            kq.KetQua[0].KhoanTru!.TrangThai));
        Assert.Equal(new DateTimeOffset(2026, 11, 22, 19, 42, 10, Vn7), kq.KetQua[0].GioVao);
        Assert.Null(kq.KetQua[1].KhoanTru);
        Assert.Equal(("bo_qua", "khong_co_nguoi", (int?)null), (kq.KetQua[2].KetQua, kq.KetQua[2].LyDo, kq.KetQua[2].PhutMuon));
        Assert.Throws<QldtException>(() => QldtClient.DocKetQuaGvVaoLop(JsonDocument.Parse("[]").RootElement));
        Assert.Throws<QldtException>(() => QldtClient.DocKetQuaGvVaoLop(JsonDocument.Parse("""{"buoi_id":"x"}""").RootElement));
    }

    [Fact]
    public void Qldt_client_doc_json_a6_cua_qldt_that()
    {
        // Chép nguyên "data" do QLĐT thật trả (API build scratch + Postgres vứt đi): khoan_tru có thêm id, ly_do_mien, tinh_vao_luong.
        var kq = QldtClient.DocKetQuaGvVaoLop(JsonDocument.Parse("""
            {"buoi_id": "39405890-7cdd-4293-abbc-72c34a13332c", "ket_qua": [{"nguoi_dung_id": "e789b943-4a24-4e82-9927-46807d70155d",
             "ket_qua": "giu_nguyen", "ly_do": "som_hon_da_co", "gio_vao": "2026-11-25T16:42:56+07:00", "phut_muon": 12, "vai_tro": "nguoi_day",
             "khoan_tru": {"id": "adce4a9b-5ba4-4005-9de1-d43723e2e105", "so_tien": 50000, "trang_thai": "mien",
             "ly_do_mien": "Mạng nhà GV mất điện, đã báo trước", "tinh_vao_luong": false}},
             {"nguoi_dung_id": "284c7cfb-0517-4a7b-9d6b-dd98e39283ee", "ket_qua": "bo_qua", "ly_do": "khong_co_nguoi", "gio_vao": null,
             "phut_muon": null, "vai_tro": null, "khoan_tru": null}]}
            """).RootElement);
        Assert.Equal(Guid.Parse("39405890-7cdd-4293-abbc-72c34a13332c"), kq.BuoiId);
        Assert.Equal(("giu_nguyen", 12, 50000m, "mien"), (kq.KetQua[0].KetQua, kq.KetQua[0].PhutMuon, kq.KetQua[0].KhoanTru!.SoTien,
            kq.KetQua[0].KhoanTru!.TrangThai));
        Assert.Equal(new DateTimeOffset(2026, 11, 25, 16, 42, 56, Vn7), kq.KetQua[0].GioVao);
        Assert.Equal(("bo_qua", (DateTimeOffset?)null, (KhoanTruQldt?)null), (kq.KetQua[1].KetQua, kq.KetQua[1].GioVao, kq.KetQua[1].KhoanTru));
    }
}
