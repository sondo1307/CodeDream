namespace CodeDream.HocOnline.Lop;

public sealed record NhomGui(string? Ten, List<string>? HocVien);
public sealed record YeuCauChiaNhom(List<NhomGui>? Ds, int? Phut);

/// <summary>Kiểm yêu cầu chia nhóm: 2–20 nhóm, học sinh thuộc lớp, mỗi em chỉ ở một nhóm, thời gian 1–300 phút hoặc không giới hạn.</summary>
public static class ChiaNhomHopLe
{
    public const int ItNhat = 2, NhieuNhat = 20, PhutToiDa = 300;

    public static ChiaNhom Kiem(YeuCauChiaNhom yc, IReadOnlySet<string> hocVienCuaLop, DateTimeOffset now)
    {
        var ds = yc.Ds ?? [];
        if (ds.Count is < ItNhat or > NhieuNhat) throw LoiApi.SaiDuLieu($"Chia từ {ItNhat} đến {NhieuNhat} nhóm.");
        if (yc.Phut is < 0 or > PhutToiDa) throw LoiApi.SaiDuLieu($"Thời gian chia nhóm từ 1 đến {PhutToiDa} phút (để trống = không giới hạn).");

        var daXep = new HashSet<string>();
        var nhom = new List<NhomLop>();
        for (var i = 0; i < ds.Count; i++)
        {
            var ten = (ds[i].Ten ?? "").Trim();
            if (ten == "") ten = $"Nhóm {i + 1}";
            if (ten.Length > 40) throw LoiApi.SaiDuLieu("Tên nhóm tối đa 40 ký tự.");
            var hv = new List<string>();
            foreach (var d in ds[i].HocVien ?? [])
            {
                if (!hocVienCuaLop.Contains(d)) throw LoiApi.SaiDuLieu("Có học sinh không thuộc lớp này.");
                if (!daXep.Add(d)) throw LoiApi.SaiDuLieu("Một học sinh chỉ được ở một nhóm.");
                hv.Add(d);
            }
            nhom.Add(new NhomLop(i + 1, ten, hv));
        }
        DateTime? hetLuc = yc.Phut is int p and > 0 ? now.UtcDateTime.AddMinutes(p) : null;
        return new ChiaNhom(hetLuc, nhom);
    }
}
