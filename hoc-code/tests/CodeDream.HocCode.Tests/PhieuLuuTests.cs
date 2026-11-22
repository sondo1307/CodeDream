using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CodeDream.HocCode.PhieuLuu;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Robo phiêu lưu: chạy luật chơi PhieuLuu/luat_choi.py bằng python3, đúng file trình duyệt chạy bằng Pyodide.
/// Mọi màn phải qua được bằng lời giải mẫu với đủ 3 sao, code mẫu chưa qua, chép cứng đường đi của bản đồ mẫu thì trượt
/// ở bản đồ ẩn; các tình huống thua báo đúng loại và dòng.
/// </summary>
public class PhieuLuuTests
{
    static string ThuMuc()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(d!.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d.FullName, "src", "CodeDream.HocCode", "PhieuLuu");
    }

    static readonly PhieuLuuStore Store = PhieuLuuStore.TuThuMuc(ThuMuc());

    static JsonObject Luat(string viec, string code, JsonNode man, bool tach = false)
    {
        var psi = new ProcessStartInfo(OperatingSystem.IsWindows() ? "python" : "python3")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
        };
        psi.ArgumentList.Add("-I");
        psi.ArgumentList.Add(Path.Combine(ThuMuc(), "luat_choi.py"));
        using var p = Process.Start(psi)!;
        p.StandardInput.Write(JsonSerializer.Serialize(new { viec, code, man, tach }));
        p.StandardInput.Close();
        var ra = p.StandardOutput.ReadToEndAsync();
        var loi = p.StandardError.ReadToEndAsync();
        if (!p.WaitForExit(30_000)) { p.Kill(true); throw new TimeoutException("luat_choi.py chạy quá 30 giây"); }
        Assert.True(p.ExitCode == 0, loi.Result);
        return JsonNode.Parse(ra.Result)!.AsObject();
    }

    static bool Dung(JsonObject kq, string ten) => kq[ten]?.GetValue<bool>() == true;

    [Fact]
    public void DanhSach_DuMan_SapTheoThuTu_KhongTrungId()
    {
        var ds = Store.DanhSach();
        Assert.True(ds.Count >= 6, $"Chỉ có {ds.Count} màn");
        Assert.Equal(ds.OrderBy(m => m.ThuTu).Select(m => m.Id), ds.Select(m => m.Id));
        Assert.Equal(ds.Count, ds.Select(m => m.Id).Distinct().Count());
        Assert.Contains("def cham(", Store.LuatChoi);
    }

    [Fact]
    public void ManGuiTrinhDuyet_KhongCoLoiGiaiMau()
    {
        foreach (var m in Store.DanhSach())
        {
            var man = Store.Lay(m.Id)!;
            Assert.False(man.ContainsKey("loiGiaiMau"), m.Id);
            var bd = man["banDo"]!.AsArray();
            Assert.NotNull(bd[0]!["o"]);
            // Bản đồ ẩn chỉ còn số bước tối đa: không lộ hình, số trên bảng, mã cửa.
            for (var i = 1; i < bd.Count; i++)
                Assert.True(bd[i]!.AsObject().Select(kv => kv.Key).Order().SequenceEqual(["an", "buocToiDa"]), $"{m.Id} bản đồ {i + 1}");
            Assert.Equal(Store.LayDayDu(m.Id)!["banDo"]!.AsArray().Count, bd.Count);
            Assert.False(string.IsNullOrWhiteSpace(Store.LoiGiaiMau(m.Id)), $"{m.Id}: thiếu lời giải mẫu");
        }
        Assert.Null(Store.Lay("khong-co"));
    }

    [Fact]
    public void MoiMan_LoiGiaiMauDu3Sao_CodeMauChuaQua_ChepCungThiTruot()
    {
        var hong = new List<string>();
        foreach (var tt in Store.DanhSach())
        {
            var man = Store.LayDayDu(tt.Id)!;
            var loiGiai = Store.LoiGiaiMau(tt.Id)!;
            var kq = Luat("cham", loiGiai, man);
            if (!Dung(kq, "qua") || !Dung(kq, "gon") || !Dung(kq, "nhanh"))
                hong.Add($"{tt.Id}: lời giải mẫu chưa đủ 3 sao: {kq.ToJsonString()[..Math.Min(500, kq.ToJsonString().Length)]}");
            else
            {
                // Ngưỡng sao vừa khít lời giải mẫu thì sao Gọn/Nhanh mới có ý nghĩa.
                if ((int?)man["sao"]!["gon"] != (int?)kq["soDong"]) hong.Add($"{tt.Id}: sao.gon khác số dòng lời giải mẫu ({kq["soDong"]})");
                var bd = man["banDo"]!.AsArray();
                for (var i = 0; i < bd.Count; i++)
                    if ((int?)bd[i]!["buocToiDa"] != (int?)kq["banDo"]![i]!["soBuoc"])
                        hong.Add($"{tt.Id}: bản đồ {i + 1} buocToiDa khác số bước lời giải mẫu ({kq["banDo"]![i]!["soBuoc"]})");
            }
            if (man["banDo"]!.AsArray().Count < 3 && tt.Id is not ("ve-dich" or "hanh-lang-da-quy"))
                hong.Add($"{tt.Id}: cần ít nhất 3 bản đồ (1 mẫu + 2 ẩn)");
            if (Dung(Luat("cham", (string?)man["codeMau"] ?? "", man), "qua"))
                hong.Add($"{tt.Id}: code mẫu đã qua màn");

            // Chép đúng các bước lời giải mẫu đi trên bản đồ mẫu: phải trượt ở ít nhất một bản đồ ẩn.
            if (man["banDo"]!.AsArray().Count < 2) continue;
            var buoc = Luat("chay", loiGiai, man)["suKien"]!.AsArray().Select(e => (string?)e!["loai"] switch
            {
                "di" => $"robo.di_{e!["huong"]}()",
                "nhay" => $"robo.nhay(\"{e!["huong"]}\")",
                "nhat" or "nhat-hut" => "robo.nhat()",
                "mo-cua" => $"robo.mo_cua({e!["ma"]!.ToJsonString()})",   // chép cả mã cửa của bản đồ mẫu
                "to" => $"robo.to_mau({e!["mau"]!.ToJsonString()})",
                "nhac-hop" => "robo.nhac_hop()",
                "dat-hop" => "robo.dat_hop()",
                "doi" => "robo.doi()",
                "gieo" => "robo.gieo()",
                "tuoi" or "tuoi-hut" => "robo.tuoi()",
                "thu" => "robo.thu_hoach()",
                _ => null,
            }).OfType<string>();
            if (Dung(Luat("cham", string.Join('\n', buoc), man), "qua"))
                hong.Add($"{tt.Id}: chép cứng đường đi của bản đồ mẫu mà vẫn qua màn (bản đồ ẩn chưa đủ khác)");
        }
        Assert.True(hong.Count == 0, string.Join("\n", hong));
    }

    static JsonObject Man(string banDo, string? lenh, string? cuPhap, bool nhatHet)
    {
        var m = new JsonObject
        {
            ["id"] = "thu",
            ["mucTieu"] = new JsonObject { ["denDich"] = true, ["nhatHet"] = nhatHet },
            ["sao"] = new JsonObject { ["gon"] = 5 },
            ["banDo"] = new JsonArray(new JsonObject
            {
                ["o"] = new JsonArray(banDo.Split('|').Select(h => (JsonNode)h).ToArray()),
                ["buocToiDa"] = 10,
            }),
        };
        if (lenh is not null) m["lenh"] = new JsonArray(lenh.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => (JsonNode)t).ToArray());
        if (cuPhap is not null) m["cuPhap"] = new JsonArray(cuPhap.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => (JsonNode)t).ToArray());
        return m;
    }

    const string HanhLang = "#####|#R.C#|#####";

    [Theory]
    [InlineData("robo.di_phai()\nrobo.di_phai()", HanhLang, null, null, false, "thang", 0)]
    [InlineData("robo.di_phai()", HanhLang, null, null, false, "chua-xong", 0)]
    [InlineData("robo.di_len()", HanhLang, null, null, false, "dam-tuong", 1)]
    // Chạm cờ giữa chừng chưa thắng: đi lố là đâm tường (không thì robo.di_phai(20) qua mọi đường hầm ngắn hơn).
    [InlineData("robo.di_phai(2)\nrobo.di_phai()", HanhLang, null, null, false, "dam-tuong", 2)]
    [InlineData("robo.di_phai()", "#####|#R^C#|#####", null, null, false, "roi-bay", 1)]
    [InlineData("robo.nhay('phai')\nrobo.di_phai()", "######|#R^.C#|######", null, null, false, "thang", 0)]
    [InlineData("robo.nhay('phai')", "######|#R#.C#|######", null, null, false, "dam-tuong", 1)]
    [InlineData("robo.nhat()\nrobo.di_phai()\nrobo.nhat()\nrobo.di_phai()", "#####|#R*C#|#####", null, null, true, "thang", 0)]
    [InlineData("robo.di_phai(2)", "#####|#R*C#|#####", null, null, true, "chua-xong", 0)]
    [InlineData("robo.co_tuong(\"phai\")", HanhLang, "di_phai", null, false, "khoa-lenh", 1)]
    [InlineData("robo.di_phai()\nfor i in range(1):\n    robo.di_phai()", HanhLang, null, "", false, "khoa-cu-phap", 2)]
    [InlineData("while True:\n    pass", HanhLang, null, null, false, "qua-lau", 0)]
    [InlineData("while not robo.co_tuong('phai'):\n    pass", HanhLang, null, null, false, "qua-lau", 0)]
    [InlineData("while True:\n    robo.di_phai()\n    robo.di_trai()", HanhLang, null, null, false, "qua-so-buoc", 0)]
    // Bắt lỗi bằng try/except không xoá được lần đâm tường.
    [InlineData("try:\n    robo.di_len()\nexcept BaseException:\n    pass\nrobo.di_phai(2)", HanhLang, null, null, false, "dam-tuong", 2)]
    [InlineData("robo.di_phai(\n", HanhLang, null, null, false, "loi-cu-phap", 1)]
    [InlineData("x = y + 1", HanhLang, null, null, false, "loi-chay", 1)]
    [InlineData("robo.di_thang()", HanhLang, null, null, false, "loi-chay", 1)]
    [InlineData("robo.co_tuong('cheo')", HanhLang, null, null, false, "loi-chay", 1)]
    [InlineData("robo.co_tuong('phải')\nrobo.di_phai(2)", HanhLang, null, null, false, "thang", 0)]
    public void TinhHuong(string code, string banDo, string? lenh, string? cuPhap, bool nhatHet, string loai, int dong)
    {
        var kq = Luat("chay", code, Man(banDo, lenh, cuPhap, nhatHet));
        Assert.True((string?)kq["loai"] == loai, kq.ToJsonString());
        if (dong > 0) Assert.Equal(dong, (int?)kq["dong"]);
    }

    [Theory]
    [InlineData("robo.di_phai()\nx = robo.doc_bang()\nrobo.di_phai()\nrobo.mo_cua(x * 2)\nrobo.di_phai(2)", "thang", 0)]
    [InlineData("robo.di_phai(2)\nrobo.mo_cua(15)", "sai-ma", 2)]
    [InlineData("robo.di_phai(2)\nrobo.mo_cua(\"14\")", "sai-ma", 2)]          // chuỗi "14" không phải số 14
    [InlineData("robo.di_phai(3)", "dam-tuong", 1)]                          // cửa còn khoá chặn như tường
    [InlineData("robo.doc_bang()", "loi-chay", 1)]                           // không đứng trên bảng
    [InlineData("robo.mo_cua(14)", "loi-chay", 1)]                           // không đứng sát cửa
    public void BangVaCua(string code, string loai, int dong)
    {
        var man = Man("#######|#RB.DC#|#######", null, null, false);
        man["banDo"]![0]!["bang"] = new JsonObject { ["1,2"] = 7 };
        man["banDo"]![0]!["maCua"] = 14;
        var kq = Luat("chay", code, man);
        Assert.True((string?)kq["loai"] == loai, kq.ToJsonString());
        if (dong > 0) Assert.Equal(dong, (int?)kq["dong"]);
    }

    /// <summary>
    /// Máy chủ chấm tách tiến trình: code học sinh không sửa được trạng thái luật chơi, không in kết quả giả được.
    /// </summary>
    [Theory]
    [InlineData("t = robo._tg\nt.vi_tri = t.co")]
    [InlineData("import sys, os\nsys.__stdout__.write('{\"het\": true}\\n')\nsys.__stdout__.flush()\nos._exit(0)")]
    [InlineData("import sys, json\nsys.__stdout__.write(json.dumps({'goi': '__init__', 'doi': []}) + '\\n')\nsys.__stdout__.flush()\nrobo.di_phai()")]
    [InlineData("eval('robo.di_phai(2)')")]
    public void TachTienTrinh_KhongGianLanDuoc(string code)
    {
        var kq = Luat("cham", code, Man(HanhLang, null, null, false), tach: true);
        Assert.False(Dung(kq, "qua"), kq.ToJsonString());
    }

    [Fact]
    public void TachTienTrinh_LoiGiaiMauVanDu3Sao_VaChanVongLapVoHan()
    {
        var man = Store.LayDayDu("bay-doi-cho")!;
        var kq = Luat("cham", Store.LoiGiaiMau("bay-doi-cho")!, man, tach: true);
        Assert.True(Dung(kq, "qua") && Dung(kq, "gon") && Dung(kq, "nhanh"), kq.ToJsonString());
        var lau = Luat("cham", "x = sum(range(10 ** 12))", man, tach: true);
        Assert.All(lau["banDo"]!.AsArray(), b => Assert.Equal("qua-lau", (string?)b!["loai"]));
        var gop = Luat("chay", "print('a'); robo.di_phai(); robo.di_phai()", Man(HanhLang, null, null, false), tach: true);
        Assert.Equal("thang", (string?)gop["loai"]);
        Assert.Equal(3, (int?)gop["soDong"]);   // đếm câu lệnh: gộp bằng ; không ăn gian sao Gọn
        Assert.Equal("a", (string?)gop["suKien"]![0]!["chu"]);
    }

    [Fact]
    public void Print_HienDungLuc_ThieuNgoac_CoCanhBao()
    {
        var kq = Luat("chay", "print('xin chào')\nrobo.di_phai\nrobo.di_phai(2)", Man(HanhLang, null, null, false));
        Assert.Equal("thang", (string?)kq["loai"]);
        var inRa = kq["suKien"]!.AsArray().Single(e => (string?)e!["loai"] == "in")!;
        Assert.Equal("xin chào", (string?)inRa["chu"]);
        Assert.Equal(1, (int?)inRa["dong"]);
        Assert.Equal(2, (int?)kq["canhBao"]![0]!["dong"]);
        Assert.Equal(2, (int?)kq["soBuoc"]);
    }
}
