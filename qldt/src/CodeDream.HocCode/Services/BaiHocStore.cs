using System.Text.Json;
using CodeDream.HocCode.Models;

namespace CodeDream.HocCode.Services;

public sealed class BaiHocStore
{
    readonly Dictionary<string, BaiHoc> _bai;

    public BaiHocStore(IEnumerable<BaiHoc> bai) => _bai = bai.ToDictionary(b => b.Id);

    public static BaiHocStore TuFile(string duongDan)
    {
        var json = File.ReadAllText(duongDan);
        var bai = JsonSerializer.Deserialize<List<BaiHoc>>(json, JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException($"Không đọc được {duongDan}");
        return new BaiHocStore(bai);
    }

    public IReadOnlyList<BaiHocTomTat> DanhSach() =>
        _bai.Values.Select(b => new BaiHocTomTat(b.Id, b.TieuDe, b.MoTaNgan, b.NhomTuoi)).ToList();

    public BaiHoc? Lay(string id) => _bai.GetValueOrDefault(id);
}
