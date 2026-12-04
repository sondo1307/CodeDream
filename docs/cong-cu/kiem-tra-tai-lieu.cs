// Kiểm tra nhất quán bộ tài liệu docs/. Không sửa file nào.
// Chạy từ gốc repo:   dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs
// Thoát mã 0 khi không có lỗi, 1 khi có lỗi.
//
//  MA      Mọi mã yêu cầu được tham chiếu đều được định nghĩa (ô đầu một dòng bảng, hoặc đầu tiêu đề);
//          không định nghĩa một mã hai lần; không dùng mã kiểu cũ không có tiền tố hệ thống.
//  RTM     Mọi mã UR-, FR- được định nghĩa đều có trong 12-ma-tran-truy-vet.md.
//  LIENKET Mọi liên kết nội bộ (file và #mục) đều mở được.
//  NGUON   Mọi trích dẫn `đường-dẫn:dòng` trỏ tới file có thật (tính từ gốc repo), dòng nằm trong file.
//  API     Mọi route trong code (MapGet/Post/Put/Delete/Patch/MapHub) có trong 07*.md và 04*.md.
//  CHM     Tài liệu có "Cần xác nhận" thì phải có mục "Câu hỏi mở".
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;
var goc = Directory.GetCurrentDirectory();
while (!File.Exists(Path.Combine(goc, "CodeDream.slnx")))
{
    var cha = Directory.GetParent(goc)?.FullName ?? throw new Exception("Chạy lệnh này trong repo CodeDream.");
    goc = cha;
}
var docs = Path.Combine(goc, "docs");
const string RTM = "12-ma-tran-truy-vet.md";

const string HE = "(?:HC|DC|QL|HO|TH)";
const string LOAI = "(?:BR|UR|FR|NFR|TC|RR)";
var reMa = new Regex(@"(?<![\w-])(" + HE + "-" + LOAI + @"(?:-[A-Z0-9]+)+)(?![\w-])");
var reMaDu = new Regex("^" + HE + "-" + LOAI + "(?:-[A-Z0-9]+)+$");
var reMaCu = new Regex(@"(?<![\w-])((?:BR|UR|FR|NFR|TC)-[A-Z0-9]+(?:-[A-Z0-9]+)*)(?![\w-])");
var reLink = new Regex(@"(?<!!)\[[^\]]*\]\(([^)\s]+)(?:\s+""[^""]*"")?\)");
const string DUOI = "(?:cs|razor|js|mjs|cjs|ts|json|ps1|py|sh|ya?ml|html|css|md|csproj|slnx|sql|toml|txt|conf)";
var reNguon = new Regex(@"((?:[\w.@-]+/)+[\w.@-]+\." + DUOI + @"):(\d+)(?:\s*[-–]\s*(\d+))?");
var reRoute = new Regex(@"(\w+)\s*\.\s*Map(Get|Post|Put|Delete|Patch|Hub<[^>]*>)\s*\(\s*""([^""]*)""");
var reGroup = new Regex(@"(?:var\s+)?(\w+)\s*=\s*(\w+)\s*\.\s*MapGroup\s*\(\s*""([^""]*)""");

var loi = new List<string>();
void Bao(string loai, string noi, string tin) => loi.Add($"[{loai}] {noi}: {tin}");
string Rel(string p) => Path.GetRelativePath(goc, p).Replace('\\', '/');
string BoCode(string t) => Regex.Replace(t, "```.*?```", m => new string('\n', m.Value.Count(c => c == '\n')), RegexOptions.Singleline);

var files = Directory.EnumerateFiles(docs, "*.md", SearchOption.AllDirectories)
    .Where(f => !Rel(f).Split('/').Any(s => s.StartsWith('.') || s.StartsWith('_')))
    .OrderBy(f => f, StringComparer.Ordinal).ToList();
var noiDung = files.ToDictionary(f => f, File.ReadAllText);

// ---- 1. Mã ----
var dinhNghia = new Dictionary<string, string>();
var thamChieu = new List<(string ma, string noi)>();
foreach (var (p, t) in noiDung)
{
    var ten = Path.GetFileName(p);
    var dongs = BoCode(t).Split('\n');
    for (int i = 0; i < dongs.Length; i++)
    {
        var dong = dongs[i].TrimEnd('\r');
        var noi = $"{Rel(p)}:{i + 1}";
        foreach (Match m in reMa.Matches(dong)) thamChieu.Add((m.Groups[1].Value, noi));
        if (ten != RTM && ten != "README.md" && !ten.StartsWith("00-"))
        {
            foreach (var mm in new[] {
                Regex.Match(dong, @"^\|\s*\**\s*(?:<a [^>]*></a>\s*)?\**([A-Z][A-Z0-9-]+)\**\s*\|"),
                Regex.Match(dong + " ", @"^#{1,6}\s+\**([A-Z][A-Z0-9-]+)\**[\s:·—-]") })
            {
                if (!mm.Success || !reMaDu.IsMatch(mm.Groups[1].Value)) continue;
                var ma = mm.Groups[1].Value;
                if (dinhNghia.TryGetValue(ma, out var cu) && cu != noi) Bao("MA", noi, $"{ma} định nghĩa lại (đã có ở {cu})");
                else dinhNghia[ma] = noi;
            }
        }
        if (ten != RTM)
            foreach (Match m in reMaCu.Matches(dong))
                Bao("MA", noi, $"mã kiểu cũ không có tiền tố hệ thống: {m.Groups[1].Value}");
    }
}
foreach (var (ma, noi) in thamChieu)
    if (!dinhNghia.ContainsKey(ma)) Bao("MA", noi, $"{ma} được tham chiếu nhưng không được định nghĩa ở đâu");

// ---- 2. RTM ----
var rtm = Path.Combine(docs, RTM);
if (!noiDung.ContainsKey(rtm)) Bao("RTM", "docs", $"thiếu {RTM}");
else
{
    var co = reMa.Matches(BoCode(noiDung[rtm])).Select(m => m.Groups[1].Value).ToHashSet();
    foreach (var (ma, noi) in dinhNghia.OrderBy(x => x.Key, StringComparer.Ordinal))
        if (Regex.IsMatch(ma, "-(UR|FR)-") && !co.Contains(ma)) Bao("RTM", noi, $"{ma} không có trong ma trận truy vết");
}

// ---- 3. Liên kết ----
string Slug(string s)
{
    var sb = new StringBuilder();
    foreach (var ch in s.Trim().ToLowerInvariant())
    {
        var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
        if (char.IsLetterOrDigit(ch) || ch == '-' || ch == '_' || ch == ' ' ||
            cat is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark)
            sb.Append(ch);
    }
    return sb.ToString().Replace(' ', '-');
}
HashSet<string> Anchors(string text)
{
    var dem = new Dictionary<string, int>();
    var outp = new HashSet<string>();
    foreach (var raw in BoCode(text).Split('\n'))
    {
        var m = Regex.Match(raw.TrimEnd('\r'), @"^#{1,6}\s+(.*?)\s*#*\s*$");
        if (!m.Success) continue;
        var td = Regex.Replace(m.Groups[1].Value, @"\[([^\]]*)\]\([^)]*\)", "$1");
        td = Regex.Replace(td, "<[^>]+>", "").Replace("`", "").Replace("*", "");
        var s = Slug(td.Normalize(NormalizationForm.FormC));
        dem.TryGetValue(s, out var n);
        outp.Add(n == 0 ? s : $"{s}-{n}");
        dem[s] = n + 1;
    }
    foreach (Match m in Regex.Matches(text, @"<a\s+(?:id|name)=""([^""]+)""")) outp.Add(m.Groups[1].Value);
    return outp;
}
var cacheAnchor = new Dictionary<string, HashSet<string>>();
foreach (var (p, t) in noiDung)
{
    var dongs = BoCode(t).Split('\n');
    for (int i = 0; i < dongs.Length; i++)
        foreach (Match m in reLink.Matches(dongs[i]))
        {
            var dich = m.Groups[1].Value.Trim('<', '>');
            if (Regex.IsMatch(dich, "^[a-zA-Z]+:") || dich.StartsWith("//")) continue;
            var cat = dich.IndexOf('#');
            var duong = cat >= 0 ? dich[..cat] : dich;
            var neo = cat >= 0 ? dich[(cat + 1)..] : "";
            duong = Uri.UnescapeDataString(duong);
            var dichP = duong.Length > 0 ? Path.GetFullPath(Path.Combine(Path.GetDirectoryName(p)!, duong)) : p;
            if (!File.Exists(dichP) && !Directory.Exists(dichP)) { Bao("LIENKET", $"{Rel(p)}:{i + 1}", $"không có file: {dich}"); continue; }
            if (neo.Length > 0 && dichP.EndsWith(".md"))
            {
                if (!cacheAnchor.TryGetValue(dichP, out var a)) cacheAnchor[dichP] = a = Anchors(File.ReadAllText(dichP));
                var n2 = Uri.UnescapeDataString(neo).ToLowerInvariant().Normalize(NormalizationForm.FormC);
                if (!a.Contains(n2)) Bao("LIENKET", $"{Rel(p)}:{i + 1}", $"không có mục #{neo} trong {Rel(dichP)}");
            }
        }
}

// ---- 4. Nguồn ----
var soDong = new Dictionary<string, int>();
foreach (var (p, t) in noiDung)
{
    var dongs = t.Split('\n');
    for (int i = 0; i < dongs.Length; i++)
        foreach (Match m in reNguon.Matches(dongs[i]))
        {
            var duong = m.Groups[1].Value;
            if (duong.StartsWith("http") || duong.StartsWith("www.")) continue;
            var f = Path.Combine(goc, duong);
            if (!File.Exists(f)) { Bao("NGUON", $"{Rel(p)}:{i + 1}", $"không có file (đường dẫn phải tính từ gốc repo): {duong}"); continue; }
            if (!soDong.TryGetValue(f, out var n)) soDong[f] = n = File.ReadLines(f).Count();
            foreach (var g in new[] { m.Groups[2], m.Groups[3] })
                if (g.Success && (int.Parse(g.Value) < 1 || int.Parse(g.Value) > n))
                    Bao("NGUON", $"{Rel(p)}:{i + 1}", $"{duong}:{g.Value} vượt quá số dòng ({n})");
        }
}

// ---- 5. API ----
string Chuan(string r)
{
    r = Regex.Replace(r, @"\{[^}]*\}", "{}");
    r = Regex.Replace(r, "/+", "/").TrimEnd('/');
    return r.Length == 0 ? "/" : r;
}
HashSet<string> Paths(string prefix) => noiDung.Where(x => Path.GetFileName(x.Key).StartsWith(prefix))
    .SelectMany(x => Regex.Matches(x.Value, @"(/[\w{}:.?*/-]*)").Select(m => Chuan(m.Groups[1].Value.Split('?')[0]))).ToHashSet();
var tapApi = Paths("07");
var tapPq = Paths("04");
var gocApi = new Dictionary<string, string> { ["hoc-code"] = "/api", ["qldt"] = "/api/v1", ["hoc-online"] = "" };
var routeCode = new List<(string r, string noi, string method)>();
foreach (var (duAn, tienTo) in gocApi)
    foreach (var fp in Directory.EnumerateFiles(Path.Combine(goc, duAn, "src"), "*.cs", SearchOption.AllDirectories))
    {
        if (Rel(fp).Split('/').Any(s => s is "bin" or "obj" or "node_modules" or "wwwroot")) continue;
        var t = File.ReadAllText(fp);
        var nhom = new Dictionary<string, string> { ["app"] = "", ["api"] = tienTo };
        if (duAn == "hoc-code" && Path.GetFileName(fp) == "Program.cs") nhom["api"] = "";
        foreach (Match m in reGroup.Matches(t))
            nhom[m.Groups[1].Value] = (nhom.TryGetValue(m.Groups[2].Value, out var g) ? g : "") + m.Groups[3].Value;
        foreach (Match m in reRoute.Matches(t))
        {
            var dong = t[..m.Index].Count(c => c == '\n') + 1;
            var lit = m.Groups[3].Value;
            var full = (nhom.TryGetValue(m.Groups[1].Value, out var g) ? g : "") + (lit.Length > 0 && !lit.StartsWith('/') ? "/" : "") + lit;
            routeCode.Add((Chuan(full), $"{Rel(fp)}:{dong}", m.Groups[2].Value.Split('<')[0].ToUpperInvariant()));
        }
    }
foreach (var (r, noi, method) in routeCode)
{
    if (!tapApi.Contains(r)) Bao("API", noi, $"{method} {r} chưa có trong đặc tả API (07*.md)");
    if (!tapPq.Contains(r)) Bao("API", noi, $"{method} {r} chưa có trong ma trận phân quyền (04*.md)");
}

// ---- 6. Câu hỏi mở ----
foreach (var (p, t) in noiDung)
    if (t.Contains("Cần xác nhận") && !Regex.IsMatch(t, @"^#{1,6}.*Câu hỏi mở", RegexOptions.Multiline))
        Bao("CHM", Rel(p), "có 'Cần xác nhận' nhưng không có mục 'Câu hỏi mở'");

foreach (var x in loi) Console.WriteLine(x);
Console.WriteLine($"\n{files.Count} file, {dinhNghia.Count} mã định nghĩa, {thamChieu.Count} lượt tham chiếu, {routeCode.Count} route trong code. Lỗi: {loi.Count}");
foreach (var g in loi.GroupBy(x => x[..(x.IndexOf(']') + 1)]).OrderBy(g => g.Key)) Console.WriteLine($"  {g.Key} {g.Count()}");
return loi.Count == 0 ? 0 : 1;
