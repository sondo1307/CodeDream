using System.Text.Json;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.PhieuLuu;

/// <summary>Một chỗ chèn game trong chương: ngay sau bài <see cref="Sau"/>, gồm một hoặc nhiều màn liên tiếp.</summary>
public sealed record ChoGame(string Sau, IReadOnlyList<string> Man);

/// <summary>
/// Trạng thái một màn với một người dùng: "xong" (đã qua), "mo" (chơi được), "khoa".
/// <see cref="ConThieu"/>: số bài code phía trên trong chương còn chưa làm đúng (0 = đủ bài, có thể vẫn khoá vì màn game trước chưa qua).
/// </summary>
public sealed record TrangThaiGame(string ManId, string Chuong, string Sau, string TrangThai, int ConThieu, IReadOnlyList<bool> Sao);

/// <summary>
/// Lộ trình Robo phiêu lưu của một thương hiệu (Data/phieu-luu.json): màn game chèn vào danh sách bài của chương nào,
/// sau bài nào. Màn mở khi học sinh đã làm đúng mọi bài của chương tới bài "sau" và đã qua mọi màn game đứng trước trong
/// chương (kể cả màn trước trong cùng chỗ), để các em học code xong rồi mới chơi, không chơi quá mức.
/// </summary>
public sealed class LoTrinhPhieuLuu
{
    public IReadOnlyDictionary<string, IReadOnlyList<ChoGame>> Chuong { get; }

    public LoTrinhPhieuLuu(IReadOnlyDictionary<string, IReadOnlyList<ChoGame>> chuong) => Chuong = chuong;

    public static LoTrinhPhieuLuu TuFile(string duongDan)
    {
        if (!File.Exists(duongDan)) return new(new Dictionary<string, IReadOnlyList<ChoGame>>());
        using var doc = JsonDocument.Parse(File.ReadAllText(duongDan));
        var chuong = new Dictionary<string, IReadOnlyList<ChoGame>>();
        foreach (var c in doc.RootElement.GetProperty("chuong").EnumerateObject())
            chuong[c.Name] = c.Value.EnumerateArray().Select(x => new ChoGame(
                x.GetProperty("sau").GetString() ?? throw new InvalidDataException($"{duongDan}: thiếu \"sau\" ở chương {c.Name}"),
                x.GetProperty("man").EnumerateArray().Select(m => m.GetString() ?? "").Where(m => m != "").ToList())).ToList();
        return new(chuong);
    }

    /// <summary>
    /// Trạng thái mọi màn trong lộ trình, theo thứ tự chương rồi thứ tự trong chương.
    /// <paramref name="mucDuocHoc"/>: chương học sinh được học (null = mọi chương); chương không được học thì bỏ qua.
    /// <paramref name="moHet"/>: thầy cô, quản trị: màn chưa qua đều "mo".
    /// </summary>
    public IReadOnlyList<TrangThaiGame> TinhTrangThai(BaiHocStore bai, IReadOnlyDictionary<string, TrangThaiBai> tienDoBai,
        IReadOnlyDictionary<string, KetQuaGame> tienDoGame, HashSet<string>? mucDuocHoc, bool moHet)
    {
        var thuTuChuong = bai.DanhSachChuong().ToDictionary(c => c.Id, c => c.ThuTu);
        var baiTheoChuong = bai.DanhSach().Where(b => b.Chuong is not null).GroupBy(b => b.Chuong!)
            .ToDictionary(g => g.Key, g => g.OrderBy(b => b.ThuTu).Select(b => b.Id).ToList());
        var kq = new List<TrangThaiGame>();
        foreach (var (chuong, cacCho) in Chuong.Where(c => thuTuChuong.ContainsKey(c.Key)).OrderBy(c => thuTuChuong[c.Key]))
        {
            if (!QuyenMuc.DuocHoc(mucDuocHoc, chuong)) continue;
            var dsBai = baiTheoChuong.GetValueOrDefault(chuong) ?? [];
            var quaHetGameTruoc = true;
            foreach (var cho in cacCho)
            {
                var viTri = dsBai.IndexOf(cho.Sau);
                // Bài "sau" không có trong chương (lộ trình sai): coi như phải làm hết chương.
                var canLam = viTri < 0 ? dsBai : dsBai.Take(viTri + 1);
                var conThieu = canLam.Count(id => tienDoBai.GetValueOrDefault(id)?.TrangThai != "dung");
                foreach (var man in cho.Man)
                {
                    var g = tienDoGame.GetValueOrDefault(man);
                    var xong = g?.Sao is [true, ..];
                    var trangThai = xong ? "xong" : moHet || (conThieu == 0 && quaHetGameTruoc) ? "mo" : "khoa";
                    kq.Add(new(man, chuong, cho.Sau, trangThai, conThieu, g?.Sao ?? [false, false, false]));
                    quaHetGameTruoc &= xong;
                }
            }
        }
        return kq;
    }
}
