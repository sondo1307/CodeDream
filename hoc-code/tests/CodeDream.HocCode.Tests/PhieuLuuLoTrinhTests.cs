using System.Text.Json.Nodes;
using CodeDream.HocCode.PhieuLuu;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Robo phiêu lưu trong khoá học: lộ trình (Data/phieu-luu.json) khớp kho bài và kho màn, màn dùng đúng kiến thức chương,
/// khoá/mở đúng luật (làm đúng hết bài phía trên, qua màn game trước), sao ghi theo tài khoản.
/// </summary>
public class PhieuLuuLoTrinhTests
{
    static string Goc()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(d!.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d.FullName, "src", "CodeDream.HocCode");
    }

    static readonly BaiHocStore Bai = BaiHocStore.TuThuMuc(Path.Combine(Goc(), "Data"));
    static readonly PhieuLuuStore Man = PhieuLuuStore.TuThuMuc(Path.Combine(Goc(), "PhieuLuu"));
    static readonly LoTrinhPhieuLuu LoTrinh = LoTrinhPhieuLuu.TuFile(Path.Combine(Goc(), "Data", "phieu-luu.json"));
    static readonly DateTimeOffset Luc = DateTimeOffset.Parse("2026-11-22T08:00:00Z");

    static List<string> BaiCua(string chuong) =>
        Bai.DanhSach().Where(b => b.Chuong == chuong).OrderBy(b => b.ThuTu).Select(b => b.Id).ToList();

    [Fact]
    public void LoTrinh_KhopKhoBai_VaKhoMan()
    {
        var hong = new List<string>();
        var daGap = new HashSet<string>();
        var coMan = Man.DanhSach().Select(m => m.Id).ToHashSet();
        Assert.NotEmpty(LoTrinh.Chuong);
        foreach (var (chuong, cacCho) in LoTrinh.Chuong)
        {
            var ds = BaiCua(chuong);
            if (ds.Count == 0) { hong.Add($"{chuong}: không có chương này"); continue; }
            var truoc = -1;
            foreach (var cho in cacCho)
            {
                var vt = ds.IndexOf(cho.Sau);
                if (vt < 0) { hong.Add($"{chuong}: không có bài {cho.Sau}"); continue; }
                // Cứ khoảng 7–10 bài thì một màn: không để quá 10 bài liền không có game, không chèn sát nhau.
                if (vt - truoc > 10 || vt - truoc < 2 && ds.Count > 2) hong.Add($"{chuong}: {vt - truoc} bài trước chỗ chèn sau {cho.Sau}");
                truoc = vt;
                if (cho.Man.Count == 0) hong.Add($"{chuong}: chỗ sau {cho.Sau} không có màn");
                foreach (var m in cho.Man)
                {
                    if (!coMan.Contains(m)) hong.Add($"{chuong}: chưa có file màn {m}");
                    if (!daGap.Add(m)) hong.Add($"màn {m} xuất hiện hai lần");
                }
            }
            if (truoc != ds.Count - 1) hong.Add($"{chuong}: chỗ chèn cuối chưa nằm sau bài cuối chương");
            if (cacCho[^1].Man.Count < 2) hong.Add($"{chuong}: cuối chương nên có ít nhất 2 màn liên tiếp");
        }
        Assert.True(hong.Count == 0, string.Join("\n", hong));
    }

    static readonly HashSet<string> LenhCoBan = ["di_len", "di_xuong", "di_trai", "di_phai", "nhat", "nhay", "co_tuong", "co_bay",
        "thay_da_quy", "den_dich", "doc_bang", "mo_cua"];

    /// <summary>Màn chỉ dùng cú pháp chương đã dạy (theo khaiNiemChuaDay), lệnh và cú pháp không bớt đi khi học tiếp.</summary>
    [Fact]
    public void MoiMan_DungKienThucChuong_TangDanTheoLoTrinh()
    {
        var chuaDay = new Dictionary<string, string[]>
        {
            ["câu lệnh if"] = ["if"], ["câu lệnh if/else"] = ["if"], ["vòng lặp for/while"] = ["for", "while"],
            ["hàm tự viết (def)"] = ["def"], ["hàm tự viết"] = ["def"],
        };
        var thuTu = Bai.DanhSachChuong().ToDictionary(c => c.Id, c => c.ThuTu);
        var hong = new List<string>();
        HashSet<string> lenhTruoc = [], cuPhapTruoc = [];
        string? khoaTruoc = null;
        // Mỗi khoá (tp-, newbie-, basic-: phần trước dấu "-" của id chương) tăng dần riêng.
        foreach (var (chuong, cacCho) in LoTrinh.Chuong.OrderBy(c => c.Key.Split('-')[0]).ThenBy(c => thuTu.GetValueOrDefault(c.Key)))
        {
            if (chuong.Split('-')[0] != khoaTruoc) { lenhTruoc = []; cuPhapTruoc = []; khoaTruoc = chuong.Split('-')[0]; }
            var ch = JsonNode.Parse(File.ReadAllText(Path.Combine(Goc(), "Data", "chuong", chuong, "chuong.json")))!;
            var chua = ch["khaiNiemChuaDay"]!.AsArray().SelectMany(k => chuaDay.GetValueOrDefault((string)k! ?? "", [])).ToHashSet();
            var duocDay = new[] { "if", "for", "while", "def" }.Where(t => !chua.Contains(t)).ToHashSet();
            foreach (var id in cacCho.SelectMany(c => c.Man))
            {
                if (Man.Lay(id) is not { } m) continue;   // thiếu file: test trên đã báo
                var cuPhap = m["cuPhap"]?.AsArray().Select(x => (string)x!).ToHashSet();
                // Lệnh của kiểu chơi thêm (vẽ tranh, kho hộp, quái, nông trại) màn nào cần thì có: chỉ xét 12 lệnh cơ bản.
                var lenh = m["lenh"]?.AsArray().Select(x => (string)x!).Where(x => LenhCoBan.Contains(x)).ToHashSet();
                if (cuPhap is null || lenh is null) { hong.Add($"{id}: phải ghi rõ lenh và cuPhap"); continue; }
                if (!cuPhap.SetEquals(duocDay)) hong.Add($"{id} ({chuong}): cuPhap [{string.Join(",", cuPhap)}] khác bộ chương [{string.Join(",", duocDay)}]");
                if (!lenhTruoc.IsSubsetOf(lenh)) hong.Add($"{id}: thiếu lệnh màn trước đã có: {string.Join(",", lenhTruoc.Except(lenh))}");
                if (!cuPhapTruoc.IsSubsetOf(cuPhap)) hong.Add($"{id}: thiếu cú pháp màn trước đã có");
                lenhTruoc = lenh;
                cuPhapTruoc = cuPhap;
            }
        }
        Assert.True(hong.Count == 0, string.Join("\n", hong));
    }

    // ---------- Khoá / mở (chương tp-b4 có đúng 2 bài: mpfuncfactor, mpfuncpernum) ----------

    static readonly LoTrinhPhieuLuu HaiMan = new(new Dictionary<string, IReadOnlyList<ChoGame>>
    {
        ["tp-b4"] = [new ChoGame("mpfuncpernum", ["g1", "g2"])],
        ["tp-b1"] = [new ChoGame("mpcandy", ["g3"])],
    });

    static Dictionary<string, TrangThaiBai> Dung(params string[] ids) =>
        ids.ToDictionary(id => id, _ => new TrangThaiBai("dung", 1, 1, 1, Luc));

    static Dictionary<string, KetQuaGame> Qua(params string[] ids) =>
        ids.ToDictionary(id => id, _ => new KetQuaGame([true, false, false], 1, Luc));

    static string TT(IReadOnlyList<TrangThaiGame> ds, string id) => ds.Single(t => t.ManId == id).TrangThai;

    [Fact]
    public void ChuaLamBai_KhoaHet_BaoSoBaiConThieu()
    {
        var ds = HaiMan.TinhTrangThai(Bai, Dung(), Qua(), null, moHet: false);
        Assert.Equal("khoa", TT(ds, "g1"));
        Assert.Equal("khoa", TT(ds, "g2"));
        Assert.Equal(2, ds.Single(t => t.ManId == "g1").ConThieu);
        // Chỉ đếm bài tới chỗ chèn: tp-b1 chèn sau bài thứ 2 (mpcandy).
        Assert.Equal(2, ds.Single(t => t.ManId == "g3").ConThieu);
    }

    [Fact]
    public void LamDungMotPhan_VanKhoa()
    {
        var ds = HaiMan.TinhTrangThai(Bai, new Dictionary<string, TrangThaiBai>
        {
            ["mpfuncfactor"] = new("dung", 1, 1, 1, Luc), ["mpfuncpernum"] = new("sai", 3, 2, 5, Luc),
        }, Qua(), null, moHet: false);
        Assert.Equal("khoa", TT(ds, "g1"));
        Assert.Equal(1, ds.Single(t => t.ManId == "g1").ConThieu);
    }

    [Fact]
    public void DungHetBai_MoManDau_ManSauChoQuaManTruoc()
    {
        var ds = HaiMan.TinhTrangThai(Bai, Dung("mpfuncfactor", "mpfuncpernum"), Qua(), null, moHet: false);
        Assert.Equal("mo", TT(ds, "g1"));
        Assert.Equal("khoa", TT(ds, "g2"));
        Assert.Equal(0, ds.Single(t => t.ManId == "g2").ConThieu);

        ds = HaiMan.TinhTrangThai(Bai, Dung("mpfuncfactor", "mpfuncpernum"), Qua("g1"), null, moHet: false);
        Assert.Equal("xong", TT(ds, "g1"));
        Assert.Equal("mo", TT(ds, "g2"));
    }

    [Fact]
    public void ThayCo_MoHet_ChuongKhongDuocHoc_An()
    {
        var thayCo = HaiMan.TinhTrangThai(Bai, Dung(), Qua(), null, moHet: true);
        Assert.All(thayCo, t => Assert.Equal("mo", t.TrangThai));
        var hocSinh = HaiMan.TinhTrangThai(Bai, Dung(), Qua(), ["tp-b1"], moHet: false);
        Assert.Equal(["g3"], hocSinh.Select(t => t.ManId));
    }

    [Fact]
    public void ManTruocChuaQua_KhoaCaChoSau()
    {
        var lt = new LoTrinhPhieuLuu(new Dictionary<string, IReadOnlyList<ChoGame>>
        {
            ["tp-b4"] = [new ChoGame("mpfuncfactor", ["g1"]), new ChoGame("mpfuncpernum", ["g2"])],
        });
        var ds = lt.TinhTrangThai(Bai, Dung("mpfuncfactor", "mpfuncpernum"), Qua(), null, moHet: false);
        Assert.Equal("mo", TT(ds, "g1"));
        Assert.Equal("khoa", TT(ds, "g2"));   // đủ bài nhưng chưa qua màn game ở chỗ trước
    }

    [Fact]
    public void TienDo_GopSao_LuuFile_DocLai()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "phieu-luu-" + Guid.NewGuid().ToString("N"));
        var hv = Guid.NewGuid();
        try
        {
            var s = new TienDoPhieuLuuStore(thuMuc);
            s.Ghi(hv, "a1-2", qua: true, gon: false, nhanh: true);
            var kq = s.Ghi(hv, "a1-2", qua: false, gon: true, nhanh: false);   // lần sau kém hơn: sao cũ vẫn giữ
            Assert.Equal([true, true, true], kq.Sao);
            Assert.Equal(2, kq.SoLanNop);
            var doiLai = new TienDoPhieuLuuStore(thuMuc).Cua(hv);
            Assert.Equal([true, true, true], doiLai["a1-2"].Sao);
            Assert.Empty(new TienDoPhieuLuuStore(thuMuc).Cua(Guid.NewGuid()));
        }
        finally { Directory.Delete(thuMuc, recursive: true); }
    }

    [Fact]
    public void DocKetQua_ChiNhanDongCoNonce_DungKieu()
    {
        var kq = PhieuLuuEndpoints.DocKetQua("em in ra\n{\"qua\": true, \"gon\": true, \"nhanh\": true}\nN1{\"qua\": false, \"gon\": false, \"nhanh\": false, \"soDong\": 4, \"banDo\": []}\n", "N1");
        Assert.NotNull(kq);
        Assert.False(kq.Qua);   // dòng giả không có nonce bị bỏ qua
        Assert.Equal(4, kq.SoDong);
    }

    [Theory]
    [InlineData("", "N1")]
    [InlineData("{\"qua\": true, \"gon\": true, \"nhanh\": true}", "N1")]                 // không có nonce
    [InlineData("N1{\"qua\": \"x\", \"gon\": true, \"nhanh\": true}", "N1")]             // sai kiểu
    [InlineData("N1{\"qua\": true}", "N1")]                                                    // thiếu trường
    [InlineData("N1Traceback", "N1")]
    [InlineData("{\"qua\": true, \"gon\": true, \"nhanh\": true}", "")]                   // nonce rỗng: không nhận gì
    public void DocKetQua_Hong_TraNull(string dauRa, string nonce) => Assert.Null(PhieuLuuEndpoints.DocKetQua(dauRa, nonce));
}
