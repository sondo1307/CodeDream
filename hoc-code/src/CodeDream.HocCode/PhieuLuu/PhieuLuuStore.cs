using System.Text.Json.Nodes;

namespace CodeDream.HocCode.PhieuLuu;

/// <summary>
/// Màn chơi "Robo phiêu lưu" (bản thử): mỗi màn một file JSON trong PhieuLuu/man/, luật chơi PhieuLuu/luat_choi.py
/// (cách soạn màn: PhieuLuu/README.md). Hai thương hiệu dùng chung. Code học sinh chạy và được chấm ngay trong trình
/// duyệt, nên trình duyệt nhận cả bản đồ ẩn; chỉ lời giải mẫu ở lại máy chủ (để test kiểm màn nào cũng qua được).
/// </summary>
public sealed class PhieuLuuStore
{
    readonly List<JsonObject> _man;

    /// <summary>Mã nguồn luat_choi.py, gửi cho worker Pyodide của trang phieu-luu.html.</summary>
    public string LuatChoi { get; }

    /// <summary>Ngôn ngữ chơi được ngoài Python (PhieuLuu/thu-vien/ngon-ngu.json), theo id ngôn ngữ của trang bài code.</summary>
    public IReadOnlyDictionary<string, CachChayGame> NgonNgu { get; }

    /// <summary>Hướng dẫn từng ngôn ngữ cho trang chơi (PhieuLuu/thu-vien/huong-dan/&lt;id&gt;.json): khung code, ví dụ lệnh, cách đọc bảng.</summary>
    public JsonObject HuongDan { get; }

    PhieuLuuStore(List<JsonObject> man, string luatChoi, Dictionary<string, CachChayGame> ngonNgu, JsonObject huongDan) =>
        (_man, LuatChoi, NgonNgu, HuongDan) = (man, luatChoi, ngonNgu, huongDan);

    public static PhieuLuuStore TuThuMuc(string thuMuc)
    {
        var thuMucMan = Path.Combine(thuMuc, "man");
        List<JsonObject> man = !Directory.Exists(thuMucMan) ? [] : Directory.GetFiles(thuMucMan, "*.json").Select(f =>
        {
            var m = JsonNode.Parse(File.ReadAllText(f)) as JsonObject ?? throw new InvalidDataException($"{f}: không phải JSON object");
            if (string.IsNullOrWhiteSpace((string?)m["id"]) || m["banDo"] is not JsonArray { Count: > 0 })
                throw new InvalidDataException($"{f}: thiếu id hoặc banDo");
            return m;
        }).OrderBy(m => (int?)m["thuTu"] ?? 0).ToList();
        var luat = Path.Combine(thuMuc, "luat_choi.py");
        var huongDan = new JsonObject();
        var thuMucHd = Path.Combine(thuMuc, "thu-vien", "huong-dan");
        if (Directory.Exists(thuMucHd))
            foreach (var f in Directory.GetFiles(thuMucHd, "*.json").Order())
                huongDan[Path.GetFileNameWithoutExtension(f)] = JsonNode.Parse(File.ReadAllText(f));
        return new PhieuLuuStore(man, File.Exists(luat) ? File.ReadAllText(luat) : "", DocNgonNgu(Path.Combine(thuMuc, "thu-vien")), huongDan);
    }

    static Dictionary<string, CachChayGame> DocNgonNgu(string thuMuc)
    {
        var f = Path.Combine(thuMuc, "ngon-ngu.json");
        var kq = new Dictionary<string, CachChayGame>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(f)) return kq;
        var goc = JsonNode.Parse(File.ReadAllText(f))!.AsObject();
        foreach (var (id, n) in goc)
        {
            if (id.StartsWith('_') || n is not JsonObject o) continue;
            static List<string> Ds(JsonNode? x) => x is JsonArray a ? a.Select(v => (string)v!).ToList() : [];
            // Thiếu file thư viện thì ngôn ngữ đó chưa chơi được (không hiện trong ô chọn), các ngôn ngữ khác vẫn chạy.
            var tep = new Dictionary<string, string>();
            var du = true;
            if (o["tep"] is JsonObject t)
                foreach (var (nguon, dich) in t)
                    if (File.Exists(Path.Combine(thuMuc, nguon))) tep[(string)dich!] = File.ReadAllText(Path.Combine(thuMuc, nguon));
                    else du = false;
            string? noi = null;
            if ((string?)o["noiVao"] is { } nv)
                if (File.Exists(Path.Combine(thuMuc, nv))) noi = File.ReadAllText(Path.Combine(thuMuc, nv));
                else du = false;
            if (!du) continue;
            kq[id] = new CachChayGame(id, (string)o["code"]!, tep, noi, Ds(o["bienDich"]), Ds(o["chay"]),
                (double?)o["giay"] ?? 3, (int?)o["giayBienDich"]);
        }
        return kq;
    }

    /// <summary>Danh sách màn, kèm lệnh và cú pháp mỗi màn mở (null = mở hết) để trang biết màn nào cho trang bị mới.</summary>
    public IReadOnlyList<ManTomTat> DanhSach() => _man.Select(m => new ManTomTat((string)m["id"]!, (int?)m["thuTu"] ?? 0,
        (string?)m["ten"] ?? "", (string?)m["khaiNiem"] ?? "", Chuoi(m["lenh"]), Chuoi(m["cuPhap"]))).ToList();

    static List<string>? Chuoi(JsonNode? n) => n is JsonArray a ? a.Select(x => (string?)x ?? "").ToList() : null;

    /// <summary>
    /// Màn gửi cho trình duyệt: bản đồ mẫu đầy đủ; bản đồ ẩn chỉ còn số bước tối đa ({"an": true, "buocToiDa"}), không
    /// lộ hình, số trên bảng, mã cửa (máy chủ chấm xong mới trả hình về để vẽ). Không có lời giải mẫu. Null nếu không có.
    /// </summary>
    public JsonObject? Lay(string id)
    {
        if (LayDayDu(id) is not { } ban) return null;
        var bd = ban["banDo"]!.AsArray();
        for (var i = 1; i < bd.Count; i++)
            bd[i] = new JsonObject { ["an"] = true, ["buocToiDa"] = bd[i]?["buocToiDa"]?.DeepClone() };
        return ban;
    }

    /// <summary>Màn đủ mọi bản đồ (để máy chủ chấm), không có lời giải mẫu.</summary>
    public JsonObject? LayDayDu(string id)
    {
        if (Tim(id) is not { } m) return null;
        var ban = m.DeepClone().AsObject();
        ban.Remove("loiGiaiMau");
        if (ban["theoNgonNgu"] is JsonObject theo)
            foreach (var (_, n) in theo) (n as JsonObject)?.Remove("loiGiaiMau");
        return ban;
    }

    /// <summary>Lời giải mẫu của màn bằng ngôn ngữ đó (python: loiGiaiMau; khác: theoNgonNgu.&lt;id&gt;.loiGiaiMau).</summary>
    public string? LoiGiaiMau(string id, string ngonNgu = "python") => ngonNgu == "python"
        ? (string?)Tim(id)?["loiGiaiMau"]
        : (string?)Tim(id)?["theoNgonNgu"]?[ngonNgu]?["loiGiaiMau"];

    JsonObject? Tim(string id) => _man.FirstOrDefault(m => string.Equals((string?)m["id"], id, StringComparison.OrdinalIgnoreCase));
}

/// <summary>Cách biên dịch, chạy code Robo phiêu lưu của một ngôn ngữ: file thư viện (tên → nội dung) chép cạnh code,
/// hoặc nối vào cuối code (<see cref="NoiVao"/>); <see cref="Giay"/> là thời gian chạy cả màn.</summary>
public sealed record CachChayGame(string Id, string TenFileCode, IReadOnlyDictionary<string, string> Tep, string? NoiVao,
    IReadOnlyList<string> BienDich, IReadOnlyList<string> Chay, double Giay, int? GiayBienDich);

public sealed record ManTomTat(string Id, int ThuTu, string Ten, string KhaiNiem, List<string>? Lenh, List<string>? CuPhap);
