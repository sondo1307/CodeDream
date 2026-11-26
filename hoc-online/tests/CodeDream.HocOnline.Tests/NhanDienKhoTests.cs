using System.Text.Json;
using CodeDream.HocOnline.NhanDien;

namespace CodeDream.HocOnline.Tests;

/// <summary>(v4) Lưu trữ giám sát AI (mục 29): cài đặt lớp, cảnh báo jsonl, đánh giá → mẫu có nhãn + manifest, dọn.</summary>
public sealed class NhanDienKhoTests : IDisposable
{
    static readonly Guid LopId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    static readonly DateTimeOffset Luc = new(2026, 11, 25, 14, 30, 12, 123, TimeSpan.Zero);
    const string D = "hv-30000000000000000000000000000001";

    readonly ThuMucTam _tam = new();
    readonly GioCoDinh _gio = new(Luc);
    readonly NhanDienOptions _o = new();
    readonly KhoAi _kho;

    public NhanDienKhoTests() => _kho = new KhoAi(Path.Combine(_tam.DuongDan, "nhan-dien"), _o, _gio);
    public void Dispose() => _tam.Dispose();

    static readonly NguoiDanhGia Gv = new("gv-20000000000000000000000000000001", "Cô Giáo");
    static byte[] Jpeg(int co = 100) => [0xFF, 0xD8, 0xFF, .. new byte[co - 3]];

    /// <summary>(v6) Lưu cảnh báo chờ ảnh rồi ảnh tới (nếu có) qua CapNhatAnh.</summary>
    CanhBaoAi Luu(string loai = LoaiCanhBao.ManHinhChoi, string? nhan = "game", byte[]? anh = null)
    {
        var cb = _kho.LuuCanhBao(LopId, new CanhBaoMoi(D, "Bé An", loai, "lý do", nhan, nhan is null ? null : 0.93456,
            nhan is null ? [] : ["roblox"], nhan is null ? null : "tu-khoa", "mobileclip-s0-fp16"), choAnh: anh is not null);
        return anh is null ? cb : Assert.Single(_kho.CapNhatAnh(LopId, [cb.Id], anh));
    }

    string Duong(params string[] p) => Path.Combine([_tam.DuongDan, "nhan-dien", .. p]);

    [Fact]
    public void Cai_dat_lop_mac_dinh_bat_luu_va_doc_lai()
    {
        // (v7) Lớp chưa có file cài đặt → giám sát bật, làm game tắt, báo chat bật; chưa ghi file.
        Assert.Equal(CaiDatLopAi.MacDinh, _kho.CaiDat(LopId));
        Assert.Equal((true, false, true), (CaiDatLopAi.MacDinh.GiamSat, CaiDatLopAi.MacDinh.LamGame, CaiDatLopAi.MacDinh.BaoChat));
        Assert.Equal(new AiLop(true, false), _kho.TrangThai(LopId));
        Assert.False(File.Exists(Duong("lop", LopId.ToString("N") + ".json")));
        var c = _kho.DatCaiDat(LopId, false, null, "Cô Giáo");               // người dạy tắt → lưu tắt
        Assert.Equal((false, false, "Cô Giáo", Luc.UtcDateTime), (c.GiamSat, c.LamGame, c.NguoiDoi, c.DoiLuc));
        Assert.True(File.Exists(Duong("lop", LopId.ToString("N") + ".json")));
        Assert.Equal(AiLop.Tat, new KhoAi(Duong(), _o, _gio).TrangThai(LopId));   // khởi động lại vẫn tắt
        _kho.DatCaiDat(LopId, true, null, "Cô Giáo");
        _kho.DatCaiDat(LopId, null, true, "Thầy B");
        var lai = new KhoAi(Duong(), _o, _gio);                              // khởi động lại
        Assert.Equal(new AiLop(true, true), lai.TrangThai(LopId));
        _o.Bat = false;                                                      // toàn cục tắt → luôn tắt
        Assert.Equal(AiLop.Tat, lai.TrangThai(LopId));
        Assert.Equal(AiLop.Tat, new KhoAi(Duong(), _o, _gio).TrangThai(Guid.NewGuid()));   // kể cả lớp chưa cài đặt
    }

    [Fact]
    public void Id_canh_bao_dung_dang_va_ten_anh()
    {
        var cb = Luu(anh: Jpeg());
        Assert.Matches(@"^20261125-143012-123-[0-9a-f]{6}$", cb.Id);
        Assert.True(KhoAi.IdHopLe(cb.Id));
        Assert.False(KhoAi.IdHopLe("../20261125-143012-123-abcdef"));
        Assert.Equal(cb.Id + ".jpg", cb.Anh);
        Assert.Equal(0.935, cb.DoTinCay);
        Assert.Equal("tu-khoa", cb.Luat);
        Assert.NotNull(_kho.DuongDanAnh(LopId, cb.Anh!));
        Assert.True(File.Exists(Duong("canh-bao", LopId.ToString("N"), "2026-11-25.jsonl")));
        // Tên ảnh không an toàn / lớp khác → không có.
        Assert.Null(_kho.DuongDanAnh(LopId, "../" + cb.Anh));
        Assert.Null(_kho.DuongDanAnh(LopId, ".." ));
        Assert.Null(_kho.DuongDanAnh(LopId, cb.Id + ".png"));
        Assert.Null(_kho.DuongDanAnh(Guid.NewGuid(), cb.Anh!));
        Assert.Null(Luu(LoaiCanhBao.KhongThayMat, null).Anh);
    }

    [Fact]
    public void Jsonl_lay_dong_sau_cung_va_danh_sach_24_gio()
    {
        var a = Luu(anh: Jpeg());
        _gio.Luc = Luc.AddMinutes(1);
        var b = Luu(LoaiCanhBao.KhongThayMat, null);
        _kho.DanhGia(LopId, a.Id, true, null, Gv);
        File.AppendAllText(Duong("canh-bao", LopId.ToString("N"), "2026-11-25.jsonl"), "{ hỏng\n");
        var ds = _kho.DanhSach(LopId, TimeSpan.FromHours(24));
        Assert.Equal([b.Id, a.Id], ds.Select(c => c.Id));                    // mới trước, mỗi id một bản
        Assert.True(ds[1].DanhGia!.Dung);
        Assert.Equal(Gv, ds[1].DanhGia!.Boi);
        Assert.NotNull(_kho.TimCanhBao(LopId, a.Id)!.DanhGia);
        // Qua nửa đêm UTC vẫn đọc file hôm trước; quá 24 giờ thì thôi.
        _gio.Luc = Luc.AddHours(12);
        Assert.Equal(2, _kho.DanhSach(LopId, TimeSpan.FromHours(24)).Count);
        _gio.Luc = Luc.AddHours(24).AddMinutes(0.5);
        Assert.Equal([b.Id], _kho.DanhSach(LopId, TimeSpan.FromHours(24)).Select(c => c.Id));
        Assert.Null(_kho.TimCanhBao(LopId, "20261125-000000-000-abcdef"));
    }

    [Fact]
    public void Danh_gia_chep_roi_chuyen_mau_va_ghi_manifest()
    {
        var cb = Luu(anh: Jpeg());
        var ten = $"{LopId:N}-{cb.Id}.jpg";
        var dg = _kho.DanhGia(LopId, cb.Id, true, null, Gv)!;
        Assert.Null(dg.DanhGia!.NhanDung);
        Assert.True(File.Exists(Duong("nhan", "game", ten)));
        Assert.True(File.Exists(Duong("bang-chung", LopId.ToString("N"), cb.Anh!)));   // bằng chứng vẫn còn (chép)
        // Đánh giá lại: sai, thật ra đang viết code → chuyển file.
        _gio.Luc = Luc.AddMinutes(2);
        var lai = _kho.DanhGia(LopId, cb.Id, false, "code", Gv)!;
        Assert.Equal("code", lai.DanhGia!.NhanDung);
        Assert.False(File.Exists(Duong("nhan", "game", ten)));
        Assert.True(File.Exists(Duong("nhan", "code", ten)));
        var dong = File.ReadAllLines(Duong("nhan", "manifest.jsonl")).Select(l => JsonDocument.Parse(l).RootElement).ToList();
        Assert.Equal(2, dong.Count);
        Assert.Equal(("game/" + ten, "game", true), (dong[0].GetProperty("tep").GetString(), dong[0].GetProperty("nhan").GetString(),
            dong[0].GetProperty("dung").GetBoolean()));
        Assert.Equal(("code/" + ten, "code", false, "game"), (dong[1].GetProperty("tep").GetString(), dong[1].GetProperty("nhan").GetString(),
            dong[1].GetProperty("dung").GetBoolean(), dong[1].GetProperty("nhanAi").GetString()));
        Assert.Equal(Gv.DanhTinh, dong[1].GetProperty("boi").GetString());
        Assert.Equal(D, dong[1].GetProperty("danhTinh").GetString());
        Assert.DoesNotContain("Bé An", File.ReadAllText(Duong("nhan", "manifest.jsonl")));   // không có họ tên
        Assert.DoesNotContain("Cô Giáo", File.ReadAllText(Duong("nhan", "manifest.jsonl")));
        // jsonl không có BOM (Python json.loads / JS JSON.parse đọc từng dòng).
        foreach (var f in new[] { Duong("nhan", "manifest.jsonl") }.Concat(Directory.GetFiles(Duong("canh-bao"), "*.jsonl", SearchOption.AllDirectories)))
            Assert.NotEqual(0xEF, File.ReadAllBytes(f)[0]);
        // Bằng chứng hết hạn: mẫu đã có vẫn chuyển được.
        File.Delete(Duong("bang-chung", LopId.ToString("N"), cb.Anh!));
        _kho.DanhGia(LopId, cb.Id, false, "hoc", Gv);
        Assert.True(File.Exists(Duong("nhan", "hoc", ten)));
    }

    [Fact]
    public void Danh_gia_canh_bao_khong_co_anh_va_khong_co_canh_bao()
    {
        var cb = Luu(LoaiCanhBao.KhongThayMat, null);
        var dg = _kho.DanhGia(LopId, cb.Id, true, null, Gv)!;
        Assert.True(dg.DanhGia!.Dung);
        var dong = JsonDocument.Parse(File.ReadAllLines(Duong("nhan", "manifest.jsonl")).Single()).RootElement;
        Assert.Equal(JsonValueKind.Null, dong.GetProperty("tep").ValueKind);
        Assert.Equal(LoaiCanhBao.KhongThayMat, dong.GetProperty("nhan").GetString());     // không có nhan → nhãn là loai
        Assert.Null(_kho.DanhGia(LopId, "20261125-143012-123-000000", true, null, Gv));
        Assert.Null(_kho.DanhGia(Guid.NewGuid(), cb.Id, true, null, Gv));
    }

    [Fact]
    public void Don_theo_ngay_khong_dung_nhan()
    {
        var cu = Luu(anh: Jpeg());
        _kho.DanhGia(LopId, cu.Id, true, null, Gv);
        _gio.Luc = Luc.AddDays(6);
        var moi = Luu(anh: Jpeg());
        Assert.Equal(0, _kho.DonDep());                                      // 6 ngày: còn giữ
        _gio.Luc = Luc.AddDays(8);
        Assert.Equal(2, _kho.DonDep());                                      // ảnh + jsonl của ngày cũ
        Assert.Null(_kho.DuongDanAnh(LopId, cu.Anh!));
        Assert.NotNull(_kho.DuongDanAnh(LopId, moi.Anh!));
        Assert.Null(_kho.TimCanhBao(LopId, cu.Id));
        Assert.NotNull(_kho.TimCanhBao(LopId, moi.Id));
        Assert.True(File.Exists(Duong("nhan", "game", $"{LopId:N}-{cu.Id}.jpg")));   // mẫu có nhãn không tự xoá
        Assert.True(File.Exists(Duong("nhan", "manifest.jsonl")));
    }

    [Fact]
    public void Don_theo_so_ngay_cau_hinh()
    {
        _o.GiuBangChungNgay = 1;                                             // NhanDien:GiuBangChungNgay đổi được
        var cb = Luu(anh: Jpeg());
        _gio.Luc = Luc.AddHours(23);
        Assert.Equal(0, _kho.DonDep());
        Assert.NotNull(_kho.DuongDanAnh(LopId, cb.Anh!));
        _gio.Luc = Luc.AddHours(49);
        Assert.Equal(2, _kho.DonDep());                                      // ảnh + jsonl
        Assert.Null(_kho.DuongDanAnh(LopId, cb.Anh!));                       // GET /ai/anh → 404
        Assert.Empty(_kho.DanhSach(LopId, TimeSpan.FromDays(30), 200));
    }

    [Fact]
    public void Don_theo_dung_luong_moi_lop()
    {
        _o.BangChungToiDaMb = 2500 / 1024.0 / 1024.0;                       // 2 500 byte
        var a = Luu(anh: Jpeg(1000));
        _gio.Luc = Luc.AddSeconds(1);
        var b = Luu(anh: Jpeg(1000));
        _gio.Luc = Luc.AddSeconds(2);
        var c = Luu(anh: Jpeg(1000));                                        // 3 000 > 2 500: xoá cũ nhất ngay khi ghi
        Assert.Null(_kho.DuongDanAnh(LopId, a.Anh!));
        Assert.NotNull(_kho.DuongDanAnh(LopId, b.Anh!));
        Assert.NotNull(_kho.DuongDanAnh(LopId, c.Anh!));
        _o.BangChungToiDaMb = 1500 / 1024.0 / 1024.0;
        Assert.Equal(1, _kho.DonDep());
        Assert.Null(_kho.DuongDanAnh(LopId, b.Anh!));
        Assert.NotNull(_kho.DuongDanAnh(LopId, c.Anh!));
    }

    [Fact]
    public void Bao_chat_mac_dinh_bat_file_cu_thieu_truong_cung_bat()
    {
        Assert.True(_kho.CaiDat(LopId).BaoChat);
        Directory.CreateDirectory(Duong("lop"));
        File.WriteAllText(Duong("lop", LopId.ToString("N") + ".json"), """{"giamSat":true,"lamGame":false}""");
        var lai = new KhoAi(Duong(), _o, _gio);
        Assert.True(lai.CaiDat(LopId).BaoChat);
        Assert.False(lai.DatCaiDat(LopId, null, null, "Cô", baoChat: false).BaoChat);
        Assert.True(lai.CaiDat(LopId).GiamSat);                              // giữ trường khác
        Assert.False(new KhoAi(Duong(), _o, _gio).CaiDat(LopId).BaoChat);
    }

    [Fact]
    public void File_truoc_v7_giam_sat_tat_thua_huong_thanh_bat_file_v7_tat_giu_tat()
    {
        // (v7) v6 ghi cả bản ghi khi chỉ đổi "làm game" → giamSat:false thừa hưởng mặc định cũ; không có phienBan → dùng mặc định v7 (bật).
        Directory.CreateDirectory(Duong("lop"));
        var f = Duong("lop", LopId.ToString("N") + ".json");
        File.WriteAllText(f, """{"giamSat":false,"lamGame":true,"doiLuc":"2026-11-01T00:00:00Z","nguoiDoi":"Cô","baoChat":false}""");
        var c = new KhoAi(Duong(), _o, _gio).CaiDat(LopId);
        Assert.Equal((true, true, false), (c.GiamSat, c.LamGame, c.BaoChat));
        Assert.Equal(new AiLop(true, true), new KhoAi(Duong(), _o, _gio).TrangThai(LopId));
        // Ghi từ v7 mang phienBan 7 → tắt của người dạy được giữ sau khởi động lại.
        var kho = new KhoAi(Duong(), _o, _gio);
        Assert.Equal(CaiDatLopAi.PhienBanHienTai, kho.DatCaiDat(LopId, null, null, "Cô", baoChat: true).PhienBan);
        Assert.True(new KhoAi(Duong(), _o, _gio).CaiDat(LopId).GiamSat);
        kho.DatCaiDat(LopId, false, null, "Cô");
        Assert.Contains("\"phienBan\":7", File.ReadAllText(f));
        Assert.False(new KhoAi(Duong(), _o, _gio).CaiDat(LopId).GiamSat);
    }

    [Fact]
    public void File_cai_dat_doc_loi_tam_tat_khong_nho_va_khong_ghi_de_thanh_bat()
    {
        Directory.CreateDirectory(Duong("lop"));
        var f = Duong("lop", LopId.ToString("N") + ".json");
        File.WriteAllText(f, """{"giamSat":fal""");                       // hỏng
        var kho = new KhoAi(Duong(), _o, _gio);
        Assert.Equal(CaiDatLopAi.LoiDoc, kho.CaiDat(LopId));
        Assert.Equal(AiLop.Tat, kho.TrangThai(LopId));                     // đọc lỗi → tắt, như trước v7
        File.WriteAllText(f, "null");
        Assert.False(kho.CaiDat(LopId).GiamSat);                            // JSON null cũng là lỗi
        File.WriteAllText(f, """{"giamSat":true,"lamGame":true,"phienBan":7}""");
        Assert.Equal(new AiLop(true, true), kho.TrangThai(LopId));         // không nhớ lỗi: lần sau đọc lại được

        var kho2 = new KhoAi(Duong(), _o, _gio);
        File.WriteAllText(f, """{"giamSat":fal""");
        var c = kho2.DatCaiDat(LopId, null, null, "Cô", baoChat: false);    // đổi công tắc khác khi file hỏng → không thành bật
        Assert.False(c.GiamSat);
        Assert.False(new KhoAi(Duong(), _o, _gio).CaiDat(LopId).GiamSat);
    }

    [Fact]
    public void Cho_anh_roi_anh_toi_dung_chung_ten_canh_bao_dau()
    {
        var a = _kho.LuuCanhBao(LopId, new CanhBaoMoi(D, "Bé An", LoaiCanhBao.ManHinhChoi, "x", "game", 0.9, [], "clip", "m1"), choAnh: true);
        _gio.Luc = Luc.AddSeconds(1);
        var b = _kho.LuuCanhBao(LopId, new CanhBaoMoi(D, "Bé An", LoaiCanhBao.TabAn, "y", null, null, [], null), choAnh: true);
        Assert.True(a.ChoAnh);
        Assert.Null(a.Anh);
        Assert.Equal("m1", a.MoHinh);
        var ds = _kho.CapNhatAnh(LopId, [a.Id, b.Id], Jpeg());
        Assert.Equal([a.Id + ".jpg", a.Id + ".jpg"], ds.Select(c => c.Anh));
        Assert.All(ds, c => Assert.False(c.ChoAnh));
        Assert.All(_kho.DanhSach(LopId, TimeSpan.FromHours(1)), c => Assert.Equal(a.Id + ".jpg", c.Anh));
        Assert.Equal(4, File.ReadAllLines(Duong("canh-bao", LopId.ToString("N"), "2026-11-25.jsonl")).Length);   // dòng mới, đọc dòng sau cùng
        // Đánh giá: manifest có moHinh.
        _kho.DanhGia(LopId, a.Id, true, null, Gv);
        var dong = JsonDocument.Parse(File.ReadAllLines(Duong("nhan", "manifest.jsonl")).Single()).RootElement;
        Assert.Equal("m1", dong.GetProperty("moHinh").GetString());
        Assert.Equal($"game/{LopId:N}-{a.Id}.jpg", dong.GetProperty("tep").GetString());
    }

    [Fact]
    public void Het_han_cho_anh_va_cho_anh_qua_lau_thanh_khong_co_anh()
    {
        var a = _kho.LuuCanhBao(LopId, new CanhBaoMoi(D, null, LoaiCanhBao.NhinNgoai, "x", null, null, [], null), choAnh: true);
        var b = _kho.LuuCanhBao(LopId, new CanhBaoMoi(D, null, LoaiCanhBao.NhamMat, "y", null, null, [], null), choAnh: true);
        var het = Assert.Single(_kho.CapNhatAnh(LopId, [a.Id, "20261125-000000-000-abcdef"], null));   // id không có: bỏ qua
        Assert.Equal((false, (string?)null), (het.ChoAnh, het.Anh));
        Assert.True(_kho.TimCanhBao(LopId, b.Id)!.ChoAnh);
        // Không ai cập nhật nữa (máy chủ khởi động lại / lớp kết thúc): quá lâu thì coi như không có ảnh.
        _gio.Luc = Luc.AddMinutes(10);
        Assert.False(_kho.TimCanhBao(LopId, b.Id)!.ChoAnh);
        Assert.All(_kho.DanhSach(LopId, TimeSpan.FromHours(1)), c => Assert.False(c.ChoAnh));
    }
}
