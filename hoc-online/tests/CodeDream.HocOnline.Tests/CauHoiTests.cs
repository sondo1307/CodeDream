using System.Text;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Lop;
using CodeDream.HocOnline.Qldt;
using Microsoft.Extensions.Logging.Abstractions;

namespace CodeDream.HocOnline.Tests;

/// <summary>(mục 57) Câu hỏi trắc nghiệm / bình chọn nhanh: tạo, trả lời, đóng, quyền, phát LiveKit, CSV, xoá khi kết thúc lớp.</summary>
public sealed class CauHoiTests : IDisposable
{
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000057");
    static readonly Guid GvId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    static readonly Guid Hv1 = Guid.Parse("30000000-0000-0000-0000-000000000001");
    static readonly Guid Hv2 = Guid.Parse("30000000-0000-0000-0000-000000000002");
    static readonly Guid Hv3 = Guid.Parse("30000000-0000-0000-0000-000000000003");
    static readonly DateTimeOffset Luc = new(2026, 12, 3, 13, 0, 0, TimeSpan.Zero);

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(Luc);
    readonly LiveKitGia _lk = new();
    readonly KhoTrangThaiLop _kho;
    readonly KhoCauHoi _khoCh;
    readonly DieuPhoiLop _dp;
    readonly DieuPhoiCauHoi _ch;
    readonly QuanTriPhong _qt;
    readonly LopQldt _lop = new(LopId, "Python T3", "PY-01", "dang_hoc", null, new NguoiQldt(GvId, "Cô Giáo"), null, null, "online",
        [new HocVienQldt(Hv1, "Bé An", null, null), new HocVienQldt(Hv2, "Bé Bình", null, null), new HocVienQldt(Hv3, "=Bé Cúc", null, null)]);
    readonly LopTruyCap _gv;
    readonly LopTruyCap _hs1;
    readonly LopTruyCap _hs2;

    public CauHoiTests()
    {
        _kho = new KhoTrangThaiLop(_gio);
        _khoCh = new KhoCauHoi(_gio, id => _kho.Tim(id) is not null, _kho.DaKetThuc);
        var lkOpt = new LiveKitOptions { UrlMayChu = "http://livekit.gia" };
        _qt = new QuanTriPhong(new HttpClient(_lk), lkOpt, new MaTruyCap(lkOpt, _gio));
        _dp = new DieuPhoiLop(_qt, _kho, new KhoGhiHinh(Path.Combine(_tam.DuongDan, "ghi"), "/out", "CodeDream", _gio), _gio,
            NullLogger<DieuPhoiLop>.Instance);
        _ch = new DieuPhoiCauHoi(_khoCh, _kho, _dp, _gio, NullLogger<DieuPhoiCauHoi>.Instance) { HenGioNen = false };
        _gv = new LopTruyCap(new NguoiDung(GvId, "Cô Giáo", VaiTro.ThayCo, null), _lop);
        _hs1 = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé An", VaiTro.HocSinh, Hv1), _lop with { HocVien = null });
        _hs2 = new LopTruyCap(new NguoiDung(Guid.NewGuid(), "Bé Bình", VaiTro.HocSinh, Hv2), _lop with { HocVien = null });
        _lk.NguoiTrongPhong[TenPhong.Chinh(LopId)] = """{"participants":[]}""";
    }

    public void Dispose() => _tam.Dispose();

    static NguoiDung Gv => new(GvId, "Cô Giáo", VaiTro.ThayCo, null);

    static YeuCauTaoCauHoi Yc(string noiDung = "2 + 2 = ?", string[]? luaChon = null, bool nhieu = false, int[]? dung = null,
        int? hen = null, bool an = false, bool thiDua = false) =>
        new(noiDung, [.. luaChon ?? ["3", "4", "5"]], nhieu, dung is null ? null : [.. dung], hen, an, thiDua);

    static YeuCauTraLoi Chon(params int[] i) => new([.. i]);

    LopDangHoc Lop => _kho.Lay(LopId);

    /// <summary>Các tin SendData theo topic: (phòng, người nhận, JSON).</summary>
    List<(string Phong, string[] Toi, JsonElement Json)> Tin(string topic) =>
        [.. _lk.DaGoi.Where(g => g.PhuongThuc == "SendData" && g.Than.GetProperty("topic").GetString() == topic).Select(g => (
            g.Than.GetProperty("room").GetString()!,
            g.Than.GetProperty("destination_identities").EnumerateArray().Select(x => x.GetString()!).ToArray(),
            JsonDocument.Parse(Convert.FromBase64String(g.Than.GetProperty("data").GetString()!)).RootElement.Clone()))];

    // ---------- Luật ----------

    [Fact]
    public void Tao_hop_le_cat_khoang_trang_sap_dap_an_hen_gio()
    {
        var c = LuatCauHoi.Tao(Yc("  Chọn số chẵn ", ["1", " 2 ", "4"], nhieu: true, dung: [2, 1], hen: 30), Gv, 1, Luc);
        Assert.Equal("Chọn số chẵn", c.NoiDung);
        Assert.Equal(["1", "2", "4"], c.LuaChon);
        Assert.Equal([1, 2], c.DapAnDung);
        Assert.Equal(Luc.UtcDateTime.AddSeconds(30), c.HetLuc);
        Assert.False(c.BinhChon);
        Assert.Equal("Cô Giáo", c.NguoiTao);

        var binhChon = LuatCauHoi.Tao(Yc("Em hiểu chưa?", ["Hiểu", "Chưa hiểu"], hen: 0), Gv, 2, Luc);
        Assert.True(binhChon.BinhChon);
        Assert.Null(binhChon.HetLuc);
    }

    public static TheoryData<YeuCauTaoCauHoi?> YeuCauSai => new()
    {
        null,
        Yc(""),
        Yc("   "),
        Yc(new string('x', LuatCauHoi.NoiDungToiDa + 1)),
        Yc(luaChon: ["một"]),
        Yc(luaChon: ["1", "2", "3", "4", "5", "6", "7"]),
        Yc(luaChon: ["a", " "]),
        Yc(luaChon: ["a", new string('b', LuatCauHoi.LuaChonToiDa + 1)]),
        Yc(luaChon: ["Có", "có"]),
        Yc(dung: [3]),
        Yc(dung: [-1]),
        Yc(dung: [0, 1]),                   // một đáp án mà hai đáp án đúng
        Yc(nhieu: true, dung: [1, 1]),
        Yc(hen: 5),
        Yc(hen: 601),
        new("x", null, null, null, null, null),
        Yc(hen: 30, thiDua: true),                  // (mục 59) thi đua mà không có đáp án đúng
        Yc(dung: [1], thiDua: true),                // thi đua mà không hẹn giờ
        Yc(dung: [1], hen: 0, thiDua: true),
    };

    [Theory]
    [MemberData(nameof(YeuCauSai))]
    public void Tao_sai_du_lieu_400(YeuCauTaoCauHoi? yc) =>
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.Tao(yc, Gv, 1, Luc)).Status);

    [Fact]
    public void Gioi_han_do_dai_dung_bien()
    {
        var c = LuatCauHoi.Tao(Yc(new string('x', LuatCauHoi.NoiDungToiDa), ["a", new string('b', LuatCauHoi.LuaChonToiDa), "c", "d", "e", "f"]),
            Gv, 1, Luc);
        Assert.Equal(6, c.LuaChon.Count);
    }

    [Fact]
    public void Tra_loi_kiem_mot_hay_nhieu_dap_an()
    {
        var mot = LuatCauHoi.Tao(Yc(dung: [1]), Gv, 1, Luc);
        Assert.Equal([1], LuatCauHoi.KiemTraLoi(mot, Chon(1), Luc));
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.KiemTraLoi(mot, Chon(0, 1), Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.KiemTraLoi(mot, Chon(), Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.KiemTraLoi(mot, null, Luc)).Status);
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.KiemTraLoi(mot, Chon(3), Luc)).Status);

        var nhieu = LuatCauHoi.Tao(Yc(nhieu: true, dung: [0, 2]), Gv, 1, Luc);
        Assert.Equal([0, 2], LuatCauHoi.KiemTraLoi(nhieu, Chon(2, 0), Luc));
        Assert.Equal(400, Assert.Throws<LoiApi>(() => LuatCauHoi.KiemTraLoi(nhieu, Chon(2, 2), Luc)).Status);
        Assert.True(LuatCauHoi.Cham(nhieu, [0, 2]));
        Assert.False(LuatCauHoi.Cham(nhieu, [0]));            // thiếu một đáp án đúng là sai
        Assert.False(LuatCauHoi.Cham(nhieu, [0, 1, 2]));      // thừa cũng sai
        Assert.Null(LuatCauHoi.Cham(LuatCauHoi.Tao(Yc(), Gv, 1, Luc), [0]));   // bình chọn không chấm
    }

    [Fact]
    public void Hoc_sinh_khong_thay_dap_an_dung_truoc_khi_dong()
    {
        var c = LuatCauHoi.Tao(Yc(dung: [1]), Gv, 1, Luc);
        c.TraLoi["hv-1"] = new("hv-1", "An", [0], Luc.UtcDateTime);
        var mo = LuatCauHoi.ChoHocSinh(c, "hv-1");
        Assert.Null(mo.DapAnDung);
        Assert.Null(mo.KetQua);
        Assert.Null(mo.Dung);
        Assert.False(mo.BinhChon);
        Assert.Equal([0], mo.CuaToi);
        Assert.DoesNotContain("\"traLoi\"", JsonSerializer.Serialize(mo, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

        c.DongLuc = Luc.UtcDateTime;
        var dong = LuatCauHoi.ChoHocSinh(c, "hv-1");
        Assert.Equal([1], dong.DapAnDung);
        Assert.Equal(new[] { 1, 0, 0 }, dong.KetQua!.Dem);
        Assert.False(dong.Dung);
        Assert.Null(LuatCauHoi.ChoHocSinh(c, "hv-chua").Dung);      // chưa trả lời: không chấm
        Assert.Null(LuatCauHoi.ChoHocSinh(c, null).CuaToi);          // tin phát cả lớp: không phần riêng
    }

    [Fact]
    public void An_ket_qua_hoc_sinh_chi_thay_dap_an_va_dung_sai_cua_minh()
    {
        var c = LuatCauHoi.Tao(Yc(dung: [1], an: true), Gv, 1, Luc);
        c.TraLoi["hv-1"] = new("hv-1", "An", [1], Luc.UtcDateTime);
        c.DongLuc = Luc.UtcDateTime;
        var hs = LuatCauHoi.ChoHocSinh(c, "hv-1");
        Assert.Null(hs.KetQua);
        Assert.Equal([1], hs.DapAnDung);
        Assert.True(hs.Dung);
        Assert.Equal(1, LuatCauHoi.ChoNguoiDay(c).KetQua.SoTraLoi);   // người dạy luôn thấy
    }

    // ---------- Kho ----------

    [Fact]
    public void Doi_dap_an_toi_khi_dong_roi_409()
    {
        var c = _khoCh.Tao(LopId, Yc(dung: [1]), Gv);
        var hs = _hs1.Nguoi;
        _khoCh.TraLoi(LopId, c.Id, hs, Chon(0));
        var (cua, _) = _khoCh.TraLoi(LopId, c.Id, hs, Chon(1));   // đổi đáp án
        Assert.Equal([1], cua.CuaToi);
        Assert.Single(c.TraLoi);
        Assert.NotNull(_khoCh.Dong(LopId, c.Id, tuDong: false));
        Assert.Null(_khoCh.Dong(LopId, c.Id, tuDong: false));      // đóng lần hai: không phát lại
        Assert.Equal(409, Assert.Throws<LoiApi>(() => _khoCh.TraLoi(LopId, c.Id, hs, Chon(0))).Status);
        Assert.Equal(404, Assert.Throws<LoiApi>(() => _khoCh.TraLoi(LopId, "khong-co", hs, Chon(0))).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => _khoCh.TraLoi(LopId, c.Id, Gv, Chon(0))).Status);
    }

    [Fact]
    public void Chi_mot_cau_dang_mo_va_lop_ket_thuc_410()
    {
        var c = _khoCh.Tao(LopId, Yc(), Gv);
        Assert.Equal(409, Assert.Throws<LoiApi>(() => _khoCh.Tao(LopId, Yc(), Gv)).Status);
        _khoCh.Dong(LopId, c.Id, false);
        Assert.Equal(2, _khoCh.Tao(LopId, Yc(), Gv).Stt);
        _kho.Xoa(LopId);                                             // lớp kết thúc
        Assert.Equal(410, Assert.Throws<LoiApi>(() => _khoCh.Tao(LopId, Yc(), Gv)).Status);
    }

    [Fact]
    public void Het_gio_khong_nhan_tra_loi_va_tu_dong_dung_gio_hen()
    {
        var c = _khoCh.Tao(LopId, Yc(hen: 30), Gv);
        _gio.Luc = Luc.AddSeconds(29);
        _khoCh.TraLoi(LopId, c.Id, _hs1.Nguoi, Chon(0));
        _gio.Luc = Luc.AddSeconds(30);
        Assert.Equal(409, Assert.Throws<LoiApi>(() => _khoCh.TraLoi(LopId, c.Id, _hs2.Nguoi, Chon(0))).Status);
        _khoCh.Tao(LopId, Yc("câu mới"), Gv);                        // câu hết giờ không chặn câu mới
        _gio.Luc = Luc.AddSeconds(45);
        var (lop, dong) = Assert.Single(_khoCh.DongHetGio());
        Assert.Equal(LopId, lop);
        Assert.Same(c, dong);
        Assert.True(c.TuDong);
        Assert.Equal(Luc.UtcDateTime.AddSeconds(30), c.DongLuc);
        Assert.Empty(_khoCh.DongHetGio());
    }

    [Fact]
    public void Buoi_cu_khong_ket_thuc_dung_cach_thi_bo()
    {
        _khoCh.Tao(LopId, Yc(), Gv);
        _gio.Luc = Luc.AddHours(7);                                  // lớp không đang mở (chưa có trạng thái lớp), quá 6 giờ
        Assert.Equal(0, _khoCh.Doc(LopId, ds => ds.Count));

        _ = Lop;                                                     // lớp đang mở thì giữ
        _khoCh.Tao(LopId, Yc(), Gv);
        _gio.Luc = Luc.AddHours(20);
        Assert.Equal(1, _khoCh.Doc(LopId, ds => ds.Count));
    }

    // ---------- Điều phối: quyền + LiveKit ----------

    [Fact]
    public async Task Quyen_chi_nguoi_day_tao_dong_tai_csv_chi_hoc_sinh_tra_loi()
    {
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiApi>(() => _ch.Tao(_hs1, Yc()))).Status);
        var c = await _ch.Tao(_gv, Yc());
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiApi>(() => _ch.Dong(_hs1, c.Id))).Status);
        Assert.Equal(403, Assert.Throws<LoiApi>(() => _ch.Csv(_hs1)).Status);
        Assert.Equal(403, (await Assert.ThrowsAsync<LoiApi>(() => _ch.TraLoi(_gv, Lop, c.Id, Chon(0)))).Status);
    }

    [Fact]
    public async Task Tao_phat_ca_lop_khong_dap_an_nguoi_day_nhan_day_du_ca_phong_nhom()
    {
        var l = Lop;
        lock (l.Khoa) l.DatNhom(new ChiaNhom(null, [new NhomLop(1, "Nhóm 1", ["hv-x"])]));
        var nhom = TenPhong.Nhom(LopId, 1);
        _lk.NguoiTrongPhong[nhom] = """{"participants":[]}""";

        var c = await _ch.Tao(_gv, Yc(dung: [1], hen: 60));
        var caLop = Tin("cau-hoi");
        Assert.Equal(2, caLop.Count);                                // phòng chính + phòng nhóm
        Assert.Contains(caLop, x => x.Phong == nhom);
        Assert.All(caLop, x =>
        {
            Assert.Empty(x.Toi);                                     // cả lớp
            Assert.Equal(JsonValueKind.Null, x.Json.GetProperty("dapAnDung").ValueKind);
            Assert.False(x.Json.TryGetProperty("traLoi", out _));
            Assert.Equal(c.Id, x.Json.GetProperty("id").GetString());
        });
        var gv = Tin("cau-hoi-gv");
        Assert.All(gv, x => Assert.Equal([NguoiDung.DanhTinhNguoiDay(GvId)], x.Toi));
        Assert.Equal(1, gv[0].Json.GetProperty("dapAnDung")[0].GetInt32());
    }

    [Fact]
    public async Task Tra_loi_chi_bao_nguoi_day_dong_thi_cong_bo_ket_qua()
    {
        var c = await _ch.Tao(_gv, Yc(dung: [1]));
        var cua = await _ch.TraLoi(_hs1, Lop, c.Id, Chon(1));
        Assert.Equal([1], cua.CuaToi);
        Assert.Null(cua.DapAnDung);
        var tl = Assert.Single(Tin("cau-hoi-tl"));
        Assert.Equal([NguoiDung.DanhTinhNguoiDay(GvId)], tl.Toi);
        Assert.Equal("Bé An", tl.Json.GetProperty("traLoi").GetProperty("hoTen").GetString());
        await _ch.TraLoi(_hs2, Lop, c.Id, Chon(0));

        var gv = await _ch.Dong(_gv, c.Id);
        Assert.True(gv.Dong);
        Assert.Equal(new[] { 1, 1, 0 }, gv.KetQua.Dem);
        var ketQua = Tin("cau-hoi").Last().Json;
        Assert.True(ketQua.GetProperty("dong").GetBoolean());
        Assert.Equal(1, ketQua.GetProperty("dapAnDung")[0].GetInt32());
        Assert.Equal(2, ketQua.GetProperty("ketQua").GetProperty("soTraLoi").GetInt32());
        Assert.DoesNotContain("Bé", ketQua.GetRawText());          // học sinh không thấy ai chọn gì

        var xem = JsonSerializer.SerializeToElement(await _ch.Xem(_hs1, Lop), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.True(xem.GetProperty("hienTai").GetProperty("dung").GetBoolean());
        var xem2 = JsonSerializer.SerializeToElement(await _ch.Xem(_hs2, Lop), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.False(xem2.GetProperty("hienTai").GetProperty("dung").GetBoolean());
    }

    [Fact]
    public async Task Hoc_sinh_vao_muon_van_thay_cau_dang_mo_va_gioi_han_tan_suat()
    {
        var c = await _ch.Tao(_gv, Yc());
        var xem = JsonSerializer.SerializeToElement(await _ch.Xem(_hs2, Lop), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(c.Id, xem.GetProperty("hienTai").GetProperty("id").GetString());
        Assert.False(xem.GetProperty("hienTai").GetProperty("dong").GetBoolean());
        for (var i = 0; i < 10; i++) await _ch.TraLoi(_hs2, Lop, c.Id, Chon(i % 3));
        Assert.Equal(429, (await Assert.ThrowsAsync<LoiApi>(() => _ch.TraLoi(_hs2, Lop, c.Id, Chon(0)))).Status);
    }

    [Fact]
    public async Task Het_gio_doc_lai_thi_tu_dong_va_phat()
    {
        var c = await _ch.Tao(_gv, Yc(hen: 10));
        _gio.Luc = Luc.AddSeconds(11);
        var xem = JsonSerializer.SerializeToElement(await _ch.Xem(_gv, Lop), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var cau = xem.GetProperty("ds")[0];
        Assert.True(cau.GetProperty("dong").GetBoolean());
        Assert.True(cau.GetProperty("tuDong").GetBoolean());
        Assert.True(Tin("cau-hoi").Last().Json.GetProperty("dong").GetBoolean());
        Assert.Equal(c.Id, Tin("cau-hoi-gv").Last().Json.GetProperty("id").GetString());
    }

    [Fact]
    public async Task Csv_co_bom_ca_em_chua_tra_loi_va_chong_chen_cong_thuc()
    {
        var c = await _ch.Tao(_gv, Yc("Chọn, đúng \"4\"", dung: [1]));
        await _ch.TraLoi(_hs1, Lop, c.Id, Chon(1));
        await _ch.Dong(_gv, c.Id);
        var c2 = await _ch.Tao(_gv, Yc("Em hiểu chưa?", ["Hiểu", "Chưa hiểu"]));
        await _ch.TraLoi(_hs2, Lop, c2.Id, Chon(0));

        var b = _ch.Csv(_gv);
        Assert.Equal(Encoding.UTF8.GetPreamble(), b[..3]);
        var dong = Encoding.UTF8.GetString(b[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.StartsWith("Câu,Nội dung câu hỏi", dong[0]);
        Assert.Equal(1 + 3 + 3, dong.Length);                        // 2 câu × 3 học sinh trong danh sách lớp
        Assert.Contains(dong, d => d.StartsWith("1,\"Chọn, đúng \"\"4\"\"\",Một đáp án,B. 4,Bé An,B. 4,Đúng,", StringComparison.Ordinal));
        Assert.Contains(dong, d => d.Contains("Bé Bình,,Chưa trả lời", StringComparison.Ordinal));
        Assert.Contains(dong, d => d.Contains(",'=Bé Cúc,", StringComparison.Ordinal));   // tên bắt đầu bằng "=" không thành công thức
        Assert.Contains(dong, d => d.StartsWith("2,Em hiểu chưa?,Bình chọn,,Bé Bình,A. Hiểu,,", StringComparison.Ordinal));
        Assert.Equal("'-1", LuatCauHoi.O("-1"));
        Assert.Equal("'@x", LuatCauHoi.O("@x"));
    }

    // ---------- (mục 59) Thi đua kiểu Kahoot ----------

    [Fact]
    public void Thi_dua_diem_theo_toc_do_sai_0_cau_thuong_khong_diem()
    {
        var c = LuatCauHoi.Tao(Yc(dung: [1], hen: 20, thiDua: true), Gv, 1, Luc);
        Assert.True(c.TinhDiem);
        var t0 = Luc.UtcDateTime;
        Assert.Equal(1000, LuatCauHoi.Diem(c, [1], t0));                 // đúng ngay
        Assert.Equal(750, LuatCauHoi.Diem(c, [1], t0.AddSeconds(10)));   // nửa thời gian
        Assert.Equal(500, LuatCauHoi.Diem(c, [1], t0.AddSeconds(20)));   // sát giờ
        Assert.Equal(500, LuatCauHoi.Diem(c, [1], t0.AddSeconds(99)));   // (không xảy ra: quá giờ bị 409) vẫn kẹp
        Assert.Equal(1000, LuatCauHoi.Diem(c, [1], t0.AddSeconds(-3)));  // đồng hồ lệch: kẹp về 0
        Assert.Equal(988, LuatCauHoi.Diem(c, [1], t0.AddSeconds(0.5)));  // 987,5 làm tròn lên
        Assert.Equal(0, LuatCauHoi.Diem(c, [0], t0));                    // sai
        Assert.Null(LuatCauHoi.Diem(LuatCauHoi.Tao(Yc(dung: [1], hen: 20), Gv, 1, Luc), [1], t0));   // không thi đua

        // Thân POST từ trang (JSON camelCase): tinhDiem vắng = câu thường.
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        Assert.True(JsonSerializer.Deserialize<YeuCauTaoCauHoi>("""{"noiDung":"x","tinhDiem":true}""", web)!.TinhDiem);
        Assert.Null(JsonSerializer.Deserialize<YeuCauTaoCauHoi>("""{"noiDung":"x"}""", web)!.TinhDiem);

        var nhieu = LuatCauHoi.Tao(Yc(nhieu: true, dung: [0, 2], hen: 30, thiDua: true), Gv, 2, Luc);
        Assert.Equal(0, LuatCauHoi.Diem(nhieu, [0], t0));                // thiếu một đáp án đúng: 0
        Assert.Equal(1000, LuatCauHoi.Diem(nhieu, [0, 2], t0));
    }

    [Fact]
    public void Thi_dua_chi_gui_mot_lan_luu_diem_luc_may_chu_nhan()
    {
        var c = _khoCh.Tao(LopId, Yc(dung: [1], hen: 20, thiDua: true), Gv);
        _gio.Luc = Luc.AddSeconds(4);
        var (cua, t) = _khoCh.TraLoi(LopId, c.Id, _hs1.Nguoi, Chon(1));
        Assert.Equal(900, t.Diem);
        Assert.True(cua.ThiDua);
        Assert.Null(cua.Diem);                                           // đang mở: không lộ đúng / sai qua điểm
        Assert.Equal(409, Assert.Throws<LoiApi>(() => _khoCh.TraLoi(LopId, c.Id, _hs1.Nguoi, Chon(0))).Status);
        Assert.Equal([1], c.TraLoi[_hs1.Nguoi.DanhTinh].Chon);           // lần đầu giữ nguyên
        _khoCh.TraLoi(LopId, c.Id, _hs2.Nguoi, Chon(0));
        Assert.Equal(0, c.TraLoi[_hs2.Nguoi.DanhTinh].Diem);
    }

    /// <summary>Câu thi đua (đúng đáp án B = 1), hẹn 20 s; mỗi (học sinh, giây) trả lời rồi đóng.</summary>
    async Task<CauHoiGvDto> CauThiDua(params (LopTruyCap Hs, int Chon, int Giay)[] tl)
    {
        _gio.Luc = Luc;
        var c = await _ch.Tao(_gv, Yc(dung: [1], hen: 20, thiDua: true));
        var moLuc = _gio.Luc;
        foreach (var (hs, chon, giay) in tl)
        {
            _gio.Luc = moLuc.AddSeconds(giay);
            await _ch.TraLoi(hs, Lop, c.Id, Chon(chon));
        }
        return await _ch.Dong(_gv, c.Id);
    }

    [Fact]
    public async Task Bang_xep_hang_cong_cac_cau_da_dong_xep_theo_diem_roi_so_cau_dung()
    {
        await CauThiDua((_hs1, 1, 0), (_hs2, 1, 10));                    // An 1000, Bình 750
        await CauThiDua((_hs1, 0, 0), (_hs2, 1, 19));                    // An 0, Bình 525 (giây 20 là hết giờ)
        var c3 = await _ch.Tao(_gv, Yc(dung: [1], hen: 20, thiDua: true));   // đang mở: chưa tính
        await _ch.TraLoi(_hs1, Lop, c3.Id, Chon(1));

        var bang = _khoCh.Doc(LopId, LuatCauHoi.BangXepHang);
        Assert.Equal(2, bang.Count);
        Assert.Equal(("Bé Bình", 1275, 2, 1), (bang[0].HoTen, bang[0].Diem, bang[0].SoDung, bang[0].Hang));
        Assert.Equal(("Bé An", 1000, 1, 2), (bang[1].HoTen, bang[1].Diem, bang[1].SoDung, bang[1].Hang));

        // Hạng bằng nhau khi cùng điểm và cùng số câu đúng; tên chỉ để xếp thứ tự.
        var a = LuatCauHoi.Tao(Yc(dung: [1], hen: 20, thiDua: true), Gv, 1, Luc);
        a.TraLoi["c"] = new("c", "Cúc", [1], Luc.UtcDateTime, 800);
        a.TraLoi["b"] = new("b", "Bình", [1], Luc.UtcDateTime, 800);
        a.TraLoi["d"] = new("d", "Dũng", [0], Luc.UtcDateTime, 0);
        a.DongLuc = Luc.UtcDateTime;
        var hoa = LuatCauHoi.BangXepHang([a]);
        Assert.Equal([(1, "Bình"), (1, "Cúc"), (3, "Dũng")], hoa.Select(x => (x.Hang, x.HoTen)));
    }

    [Fact]
    public async Task Dong_cau_thi_dua_phat_top_khong_danh_tinh_hoc_sinh_thay_hang_cua_minh()
    {
        await CauThiDua((_hs1, 1, 0), (_hs2, 0, 1));
        var tin = Tin("cau-hoi").Last().Json;
        Assert.True(tin.GetProperty("thiDua").GetBoolean());
        Assert.Equal(JsonValueKind.Null, tin.GetProperty("diem").ValueKind);           // tin cả lớp: không phần riêng
        var bxh = tin.GetProperty("bangXepHang");
        Assert.Equal(2, bxh.GetProperty("soNguoi").GetInt32());
        Assert.Equal(1, bxh.GetProperty("soCau").GetInt32());
        Assert.Equal(JsonValueKind.Null, bxh.GetProperty("toi").ValueKind);
        var top = bxh.GetProperty("top");
        Assert.Equal("Bé An", top[0].GetProperty("hoTen").GetString());
        Assert.Equal(1000, top[0].GetProperty("diem").GetInt32());
        Assert.False(top[0].TryGetProperty("danhTinh", out _));                       // bạn khác chỉ thấy tên + điểm

        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var hs2 = JsonSerializer.SerializeToElement(await _ch.Xem(_hs2, Lop), web).GetProperty("hienTai");
        Assert.Equal(0, hs2.GetProperty("diem").GetInt32());
        Assert.Equal(2, hs2.GetProperty("bangXepHang").GetProperty("toi").GetProperty("hang").GetInt32());
        var gv = JsonSerializer.SerializeToElement(await _ch.Xem(_gv, Lop), web);
        Assert.Equal(2, gv.GetProperty("bangXepHang").GetArrayLength());
        Assert.Equal(1000, gv.GetProperty("ds")[0].GetProperty("traLoi")[0].GetProperty("diem").GetInt32());

        // Câu thường (không thi đua) sau đó: không có bảng xếp hạng.
        var thuong = await _ch.Tao(_gv, Yc(dung: [1]));
        await _ch.Dong(_gv, thuong.Id);
        Assert.Equal(JsonValueKind.Null, Tin("cau-hoi").Last().Json.GetProperty("bangXepHang").ValueKind);
    }

    [Fact]
    public async Task Thi_dua_an_ket_qua_khong_phat_top_nhung_em_van_biet_hang_minh()
    {
        _gio.Luc = Luc;
        var c = await _ch.Tao(_gv, Yc(dung: [1], hen: 20, an: true, thiDua: true));
        await _ch.TraLoi(_hs1, Lop, c.Id, Chon(1));
        await _ch.Dong(_gv, c.Id);
        Assert.Equal(JsonValueKind.Null, Tin("cau-hoi").Last().Json.GetProperty("bangXepHang").GetProperty("top").ValueKind);
        var hs = JsonSerializer.SerializeToElement(await _ch.Xem(_hs1, Lop), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(1, hs.GetProperty("hienTai").GetProperty("bangXepHang").GetProperty("toi").GetProperty("hang").GetInt32());
    }

    [Fact]
    public async Task Csv_co_cot_diem_thi_dua()
    {
        await CauThiDua((_hs1, 1, 10));
        var dong = Encoding.UTF8.GetString(_ch.Csv(_gv)[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.EndsWith(",Điểm thi đua", dong[0]);
        Assert.Contains(dong, d => d.StartsWith("1,2 + 2 = ?,Thi đua · Một đáp án,B. 4,Bé An,B. 4,Đúng,", StringComparison.Ordinal) && d.EndsWith(",750"));
        Assert.Contains(dong, d => d.Contains("Bé Bình,,Chưa trả lời,,0", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Ket_thuc_lop_xoa_cau_hoi_che_do_thu_ngoai_gio_van_chay()
    {
        // Chế độ thử ngoài giờ: lớp không có buổi (Buoi = null), câu hỏi vẫn chạy đủ.
        var qldt = new QldtGia();
        var o = new LichHocOptions();
        var khoBuoi = new KhoBuoi(Path.Combine(_tam.DuongDan, "buoi"), _gio);
        var dd = new DiemDanhLop(qldt, khoBuoi, _kho, _dp, o, _gio, NullLogger<DiemDanhLop>.Instance);
        var dongHo = new DongHoLop(_kho, new KhoLich(qldt, o, _gio), khoBuoi, dd, _dp, _qt,
            new KhoBang(Path.Combine(_tam.DuongDan, "bang"), new BangTrangOptions(), _gio), o, _gio, NullLogger<DongHoLop>.Instance,
            new CheDoThu(null, true, _gio), cauHoi: _khoCh);
        Assert.Null(Lop.Buoi);
        var c = await _ch.Tao(_gv, Yc());
        await _ch.TraLoi(_hs1, Lop, c.Id, Chon(0));
        Assert.Equal(1, _khoCh.Doc(LopId, ds => ds.Count));

        await dongHo.KetThuc(LopId, tuDong: false);
        Assert.Equal(0, _khoCh.Doc(LopId, ds => ds.Count));
        Assert.Equal(410, (await Assert.ThrowsAsync<LoiApi>(() => _ch.Tao(_gv, Yc()))).Status);   // tạo sau khi kết thúc
        Assert.Equal(410, Assert.Throws<LoiApi>(() => _hs1.HocSinhDangHoc(_kho)).Status);          // học sinh không trả lời được nữa
        _kho.MoLai(LopId);                                                                          // buổi sau: từ đầu
        Assert.Equal(1, (await _ch.Tao(_gv, Yc())).Stt);
    }
}
