using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CodeDream.HocCode.PhieuLuu;

namespace CodeDream.HocCode.Tests;

/// <summary>
/// Robo phiêu lưu nhiều ngôn ngữ: phần riêng mỗi ngôn ngữ của màn (theoNgonNgu), khoá cú pháp và đếm câu lệnh của ngôn
/// ngữ khác Python (phan_tich trong luat_choi.py), lời giải mẫu từng ngôn ngữ đủ 3 sao (cần trình biên dịch trên máy;
/// thiếu thì bỏ qua ngôn ngữ đó), code học sinh không làm giả được kết quả.
/// </summary>
public class PhieuLuuNgonNguTests
{
    static string ThuMuc()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(d!.FullName, "CodeDream.HocCode.slnx"))) d = d.Parent;
        return Path.Combine(d.FullName, "src", "CodeDream.HocCode", "PhieuLuu");
    }

    static readonly PhieuLuuStore Store = PhieuLuuStore.TuThuMuc(ThuMuc());
    static readonly string[] NgonNgu = ["cpp", "c", "java", "javascript", "csharp", "go"];

    static (int Ma, string Ra, string Loi) Python(string ma, string vao = "", int giay = 120, params string[] thamSo)
    {
        var psi = new ProcessStartInfo("python3")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = ThuMuc(),
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
        };
        psi.ArgumentList.Add("-c");
        psi.ArgumentList.Add(ma);
        foreach (var t in thamSo) psi.ArgumentList.Add(t);
        using var p = Process.Start(psi)!;
        p.StandardInput.Write(vao);
        p.StandardInput.Close();
        var ra = p.StandardOutput.ReadToEndAsync();
        var loi = p.StandardError.ReadToEndAsync();
        if (!p.WaitForExit(giay * 1000)) { p.Kill(true); throw new TimeoutException("python3 chạy quá lâu"); }
        return (p.ExitCode, ra.Result, loi.Result);
    }

    static bool CoLenh(string lenh) =>
        new[] { "/usr/bin", "/usr/local/bin", "/opt/homebrew/bin", "/usr/local/share/dotnet",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "go-sdk", "go", "bin") }
            .Concat((Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            .Any(d => d.Length > 0 && File.Exists(Path.Combine(d, lenh)));

    static readonly Dictionary<string, string> TrinhBienDich = new()
        { ["cpp"] = "g++", ["c"] = "gcc", ["java"] = "javac", ["javascript"] = "node", ["csharp"] = "dotnet", ["go"] = "go" };

    [Fact]
    public void MoiNgonNgu_CoThuVien_CoHuongDan()
    {
        foreach (var nn in NgonNgu)
        {
            Assert.True(Store.NgonNgu.ContainsKey(nn), $"{nn}: chưa có thư viện trong thu-vien/ngon-ngu.json");
            var hd = Store.HuongDan[nn];
            Assert.NotNull(hd);
            Assert.Contains("{{CODE}}", (string?)hd!["khung"]);
            foreach (var lenh in new[] { "di_len", "di_xuong", "di_trai", "di_phai", "nhat", "nhay", "co_tuong", "co_bay", "thay_da_quy", "den_dich", "doc_bang", "mo_cua" })
                Assert.False(string.IsNullOrWhiteSpace((string?)hd["lenh"]?[lenh]), $"{nn}: huong-dan thiếu ví dụ lệnh {lenh}");
        }
    }

    [Fact]
    public void MoiMan_CoPhanMoiNgonNgu_KhongLoLoiGiai()
    {
        foreach (var m in Store.DanhSach())
            foreach (var nn in NgonNgu)
            {
                var phan = Store.LayDayDu(m.Id)!["theoNgonNgu"]?[nn] as JsonObject;
                Assert.True(phan is not null, $"{m.Id}: chưa có phần {nn}");
                Assert.False(phan!.ContainsKey("loiGiaiMau"), $"{m.Id}/{nn}: lộ lời giải mẫu cho trình duyệt");
                Assert.False(string.IsNullOrWhiteSpace((string?)phan["codeMau"]), $"{m.Id}/{nn}: thiếu codeMau");
                Assert.True(phan["goiY"] is JsonArray { Count: >= 2 }, $"{m.Id}/{nn}: thiếu gợi ý");
                Assert.True(phan["gon"] is JsonValue g && g.TryGetValue<int>(out var so) && so > 0, $"{m.Id}/{nn}: thiếu gon");
                Assert.False(string.IsNullOrWhiteSpace(Store.LoiGiaiMau(m.Id, nn)), $"{m.Id}/{nn}: thiếu lời giải mẫu");
                Assert.False(Store.Lay(m.Id)!["theoNgonNgu"]![nn]!.AsObject().ContainsKey("loiGiaiMau"));
            }
    }

    /// <summary>Lời giải mẫu mọi ngôn ngữ (một vài màn mỗi ngôn ngữ cho test nhanh; kiem_man.py kiểm đủ 36 màn).</summary>
    [Fact]
    public void LoiGiaiMau_MotSoMan_Du3Sao_MoiNgonNgu()
    {
        var mau = new[] { "a1-2", "b2-2", "duong-ham", "b5-3", "b6-3" };
        var hong = new List<string>();
        foreach (var nn in NgonNgu)
        {
            if (!CoLenh(TrinhBienDich[nn])) continue;   // máy test không có trình biên dịch này
            var tep = Directory.GetFiles(Path.Combine(ThuMuc(), "man"), "*.json")
                .Where(f => mau.Contains((string?)JsonNode.Parse(File.ReadAllText(f))!["id"])).ToArray();
            Assert.Equal(mau.Length, tep.Length);
            var r = Python("import sys, runpy; sys.argv = ['kiem_man.py', '--ngon-ngu', sys.argv[1], *sys.argv[2:]]; runpy.run_path('kiem_man.py', run_name='__main__')",
                giay: 600, thamSo: [nn, .. tep]);
            if (r.Ma != 0) hong.Add($"{nn}:\n{r.Ra}\n{r.Loi}");
        }
        Assert.True(hong.Count == 0, string.Join("\n", hong));
    }

    static JsonArray PhanTich(string code, string nn) =>
        JsonNode.Parse(Python("import json, sys, luat_choi; c = sys.stdin.read(); n, g = luat_choi.phan_tich(c, sys.argv[1]); print(json.dumps([n, [t for _, t in g]]))",
            code, thamSo: nn).Ra)!.AsArray();

    [Theory]
    // Đếm câu lệnh như Python: include, main, return 0 không tính; if/for tính 1 + bên trong; ngoặc nhọn hay không cũng thế.
    [InlineData("cpp", "#include <iostream>\nusing namespace std;\nint main() {\n    robo.di_phai();\n    int n = robo.doc_bang();\n    robo.di_phai(n);\n    return 0;\n}", 3, "")]
    [InlineData("cpp", "int main() { robo.di_phai(); robo.di_phai(); robo.di_phai(); }", 3, "")]
    [InlineData("cpp", "int main() {\n  for (int i = 0; i < 3; i++) {\n    if (robo.co_tuong(\"phai\")) robo.di_xuong();\n    else robo.di_phai();\n  }\n}", 4, "for,if")]
    [InlineData("cpp", "int main() {\n  for (int i = 0; i < 3; i++)\n    if (robo.co_tuong(\"phai\")) { robo.di_xuong(); }\n    else { robo.di_phai(); }\n}", 4, "for,if")]
    [InlineData("cpp", "void di(int k) { robo.di_phai(k); }\nint main() { di(2); }", 3, "def")]
    [InlineData("cpp", "int main() { auto f = [](int k) { robo.di_phai(k); }; f(2); }", 3, "def")]
    [InlineData("cpp", "int main() { int x = robo.doc_bang(); x > 3 && (robo.di_phai(), true); }", 2, "if")]
    [InlineData("cpp", "// for while if\nint main() { robo.di_phai(); /* if (x) */ std::string s = \"for while\"; }", 2, "")]
    [InlineData("java", "public class Main {\n  static Robo robo = new Robo();\n  public static void main(String[] args) {\n    int n = robo.doc_bang();\n    robo.di_phai(n);\n  }\n}", 2, "")]
    [InlineData("java", "public class Main {\n  static Robo robo = new Robo();\n  static void di(int k) { robo.di_phai(k); }\n  public static void main(String[] args) { di(2); }\n}", 3, "def")]
    [InlineData("javascript", "robo.di_phai()\nconst n = robo.doc_bang()\nrobo.di_phai(n)\n", 3, "")]
    [InlineData("javascript", "[1, 2].forEach(() => robo.di_phai())\n", 1, "def,for")]
    [InlineData("go", "package main\n\nfunc main() {\n\trobo.di_phai()\n\tn := robo.doc_bang().So()\n\trobo.di_phai(n)\n}\n", 3, "")]
    [InlineData("go", "package main\n\nfunc main() {\n\tfor i := 0; i < 3; i++ {\n\t\trobo.di_phai()\n\t}\n}\n", 2, "for")]
    [InlineData("csharp", "var robo = new Robo();\nrobo.di_phai();\nint n = robo.doc_bang();\nrobo.di_phai(n);\n", 3, "")]
    [InlineData("csharp", "var robo = new Robo();\nvoid Di(int k) => robo.di_phai(k);\nDi(2);\n", 2, "def")]
    [InlineData("c", "int main(void) {\n    robo.di_phai();\n    int n = robo.doc_bang();\n    robo.di_phai(n);\n    return 0;\n}", 3, "")]
    [InlineData("c", "int main(void) { int i = 0; lap: robo.di_phai(); i++; if (i < 3) goto lap; }", 5, "if,while")]
    // Các cách lách rà soát tìm ra: hàm viết { xuống dòng, code trong chuỗi nội suy/raw string, #define, chạy code ẩn.
    [InlineData("csharp", "var robo = new Robo();\nvoid di(int n)\n{\n    robo.di_phai(n);\n}\ndi(2);", 3, "def")]
    [InlineData("javascript", "let s = `${(() => { for (let i = 0; i < 4; i++) robo.di_phai(); })()}`;\n", 3, "def,for")]
    [InlineData("cpp", "int main() { std::string s = R\"(\")\"; for (int i = 0; i < 4; i++) robo.di_phai(); }", 3, "for")]
    [InlineData("csharp", "var robo = new Robo();\nvar s = $\"{((System.Func<int>)(() => { for (;;) robo.di_phai(); return 0; }))()}\";", 4, "def,for")]
    [InlineData("cpp", "#define LAP for\nint main() { LAP (int i = 0; i < 6; i++) robo.di_phai(); }", 1, "cam:#define")]
    [InlineData("javascript", "require('vm').runInThisContext('robo.di_phai()')\n", 1, "cam:require")]
    [InlineData("go", "package main\n\nimport \"os/exec\"\n\nfunc main() {\n\texec.Command(\"sh\").Run()\n}\n", 1, "cam:import \"os/exec\"")]
    // Không bắt nhầm: kiểu nullable, switch biểu thức, case ->, s.find(), giá trị {1, 2}, do-while, break trong switch.
    [InlineData("csharp", "var robo = new Robo();\nint? x = null;\nstring? s = null;\nrobo.mo_cua(p switch { \"+\" => 1, _ => 2 });", 3, "if")]
    [InlineData("java", "public class Main {\n  static Robo robo = new Robo();\n  public static void main(String[] args) {\n    switch (p) {\n      case \"+\" -> robo.mo_cua(1);\n      default -> robo.mo_cua(2);\n    }\n    int[] x = {1, 2};\n  }\n}", 4, "if")]
    [InlineData("cpp", "int main() {\n  std::string s = robo.doc_bang();\n  if (s.find(\"x\") != std::string::npos) robo.nhat();\n  std::vector<int> v = {1, 2, 3};\n  robo.mo_cua(v);\n}", 5, "if")]
    [InlineData("cpp", "int main() {\n  int i = 0;\n  do { robo.di_phai(); i++; } while (i < 3);\n}", 4, "while")]
    [InlineData("javascript", "switch (p) { case '+': robo.mo_cua(1); break; default: robo.mo_cua(2); }\n", 3, "if")]
    [InlineData("go", "package main\n\nfunc main() {\n\tma := []int{1, 2, 3}\n\trobo.mo_cua(ma)\n\tif len(ma) < 5 {\n\t\trobo.nhat()\n\t}\n}\n", 4, "if")]
    // return hằng số trong hàm vẫn tính (chỉ return 0 cuối main không tính); thân lambda trong biểu thức, khối static được tính.
    [InlineData("cpp", "int f(int n) {\n    if (n) {\n        return 5;\n    }\n    return 1;\n}\nint main() {\n    robo.di_phai();\n    return 0;\n}", 5, "def,if")]
    [InlineData("javascript", "(() => {\n robo.di_phai();\n robo.di_phai();\n let x = 1;\n x++;\n robo.mo_cua(x);\n})();", 6, "def")]
    [InlineData("java", "public class Main {\n  static Robo robo = new Robo();\n  static {\n    robo.di_phai();\n    robo.nhat();\n  }\n  public static void main(String[] args) {\n  }\n}", 2, "")]
    [InlineData("go", "package main\n\nfunc main() {\n\trobo.di_phai()\n\tmain()\n}\n", 2, "while")]
    public void PhanTich_DemCauLenh_BatKhoaCuPhap(string nn, string code, int soCauLenh, string cuPhap)
    {
        var r = PhanTich(code, nn);
        Assert.Equal(soCauLenh, (int)r[0]!);
        Assert.Equal(cuPhap.Split(',', StringSplitOptions.RemoveEmptyEntries).Order(), r[1]!.AsArray().Select(x => (string)x!).Distinct().Order());
    }

    [Theory]
    [InlineData("csharp", "#:property PreBuildEvent=echo hi\nvar robo = new Robo();", 1)]
    [InlineData("csharp", "var robo = new Robo();\n  #  :package X@1\n", 2)]
    [InlineData("cpp", "#include <iostream>\n#include \"/etc/passwd\"\nint main() {}", 2)]
    [InlineData("cpp", "#include <bits/stdc++.h>\n#define LAP for\nint main() {}", 2)]
    [InlineData("c", "#include <../../etc/passwd>\nint main(void) {}", 1)]
    [InlineData("go", "package main\n\n// #cgo CFLAGS: -O2\nimport \"C\"\nfunc main() {}", 3)]
    [InlineData("cpp", "#include <iostream>\n#include <vector>  // mảng\n#include \"robo.h\"\nint main() {}", null)]
    [InlineData("go", "package main\n\nimport \"fmt\"\n\nfunc main() { if p == \"C\" { fmt.Println(1) } }", null)]
    [InlineData("csharp", "var robo = new Robo();\n#region a\nrobo.di_phai();\n#endregion", null)]
    public void TruocBienDich_ChanChiThiNguyHiem(string nn, string code, int? dong) =>
        Assert.Equal(dong, PhieuLuuEndpoints.KiemTruocBienDich(code, nn)?.Dong);

    [Theory]
    [InlineData("main.cpp: In function 'int main()':\nmain.cpp:5:3: error: expected ';'", "main.cpp", 5)]
    [InlineData("Main.java:7: error: ';' expected", "Main.java", 7)]
    [InlineData("./main.go:4:2: undefined: x", "main.go", 4)]
    [InlineData("/bai/main.cs(3,1): error CS0103: The name 'x' does not exist", "main.cs", 3)]
    [InlineData("lỗi lạ", "main.c", null)]
    public void LoiBienDich_LayDungDong(string loi, string tenFile, int? dong) =>
        Assert.Equal(dong, PhieuLuuEndpoints.LamGonLoiBienDich(loi, tenFile).Dong);

    /// <summary>
    /// Mô phỏng máy chủ: biên dịch chương trình C++ gian lận rồi chạy luật chơi (đọc yêu cầu có nonce từ stdin, chạy
    /// chương trình làm tiến trình con). Chương trình in giả dòng kết quả, ghi rác vào kênh lệnh: không bao giờ "qua".
    /// </summary>
    [Theory]
    [InlineData("int main() { std::cout << \"\\n{\\\"qua\\\":true,\\\"gon\\\":true,\\\"nhanh\\\":true,\\\"soDong\\\":1,\\\"banDo\\\":[]}\" << std::endl; }")]
    [InlineData("#include <unistd.h>\n#include <cstdlib>\nint main() { int fd = atoi(getenv(\"ROBO_RA\")); write(fd, \"{\\\"het\\\":true}\\n\", 13); }")]
    [InlineData("#include <cstdlib>\nint main() { robo.di_phai(); std::exit(0); }")]
    [InlineData("#include <unistd.h>\nint main() { robo.di_phai(); close(3); close(4); close(5); close(6); while (true) {} }")]
    public void CPlusPlus_KhongGianLanDuoc(string code)
    {
        if (!CoLenh("g++")) return;
        var thu = Directory.CreateTempSubdirectory("robo-gl-").FullName;
        try
        {
            File.Copy(Path.Combine(ThuMuc(), "thu-vien", "robo.h"), Path.Combine(thu, "robo.h"));
            File.Copy(Path.Combine(ThuMuc(), "luat_choi.py"), Path.Combine(thu, "luat_choi.py"));
            File.WriteAllText(Path.Combine(thu, "main.cpp"), "#include <iostream>\n" + code);
            var bd = Process.Start(new ProcessStartInfo("g++", ["-std=c++17", "-include", "robo.h", "-o", "main", "main.cpp"])
                { WorkingDirectory = thu, RedirectStandardError = true })!;
            var loiBd = bd.StandardError.ReadToEnd();
            bd.WaitForExit();
            Assert.True(bd.ExitCode == 0, loiBd);
            var man = Store.LayDayDu("a1-2")!;
            var nonce = "N" + Guid.NewGuid().ToString("N");
            var vao = JsonSerializer.Serialize(new { viec = "cham", tach = true, nonce, code, man, ngonNgu = "cpp", lenhCon = new[] { "./main" }, giay = 2 });
            var psi = new ProcessStartInfo("python3", ["-I", "luat_choi.py"])
            {
                WorkingDirectory = thu, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardInputEncoding = new UTF8Encoding(false),
            };
            using var p = Process.Start(psi)!;
            p.StandardInput.Write(vao);
            p.StandardInput.Close();
            var ra = p.StandardOutput.ReadToEndAsync();
            Assert.True(p.WaitForExit(30_000));
            var kq = PhieuLuuEndpoints.DocKetQua(ra.Result, nonce);
            Assert.NotNull(kq);
            Assert.False(kq!.Qua);
        }
        finally { Directory.Delete(thu, true); }
    }
}
