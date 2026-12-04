using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.LienKet;

/// <summary>
/// QLĐT hỏi tiến độ làm bài theo tuần (vẽ biểu đồ cho giáo viên / phụ huynh): mỗi tài khoản (QLĐT user id), mỗi tuần
/// có bao nhiêu lần nộp và bao nhiêu bài lần đầu làm đúng. <see cref="BaiIds"/> null/rỗng = mọi bài; <see cref="SoTuan"/> null = 8.
/// </summary>
public sealed record TienDoTuanYeuCau(List<Guid>? UserIds, List<string>? BaiIds, int? SoTuan);

/// <summary>Một tuần của một học sinh: số lần nộp trong tuần; số bài khác nhau có lần nộp đúng (AC) ĐẦU TIÊN rơi vào tuần đó.</summary>
public sealed record TienDoMotTuan(int SoNop, int SoDungMoi);

/// <summary>
/// <see cref="Tuan"/>: ngày thứ Hai đầu mỗi tuần (giờ Việt Nam, "yyyy-MM-dd"), cũ → mới, phần tử cuối là tuần hiện tại.
/// <see cref="HocSinh"/>: user id → danh sách cùng độ dài, cùng thứ tự với <see cref="Tuan"/>.
/// </summary>
public sealed record TienDoTuanKetQua(List<string> Tuan, Dictionary<Guid, List<TienDoMotTuan>> HocSinh);

public static class TienDoTuanTichHop
{
    public const int SoTaiKhoanToiDa = 200, SoBaiToiDa = 500, SoTuanMacDinh = 8, SoTuanToiDa = 26;
    static readonly TimeSpan GioVietNam = TimeSpan.FromHours(7);   // Việt Nam không đổi giờ mùa hè

    /// <summary>Ngày (giờ Việt Nam) của một thời điểm.</summary>
    public static DateOnly NgayVn(DateTimeOffset luc) => DateOnly.FromDateTime(luc.ToOffset(GioVietNam).DateTime);

    /// <summary>Thứ Hai đầu tuần chứa <paramref name="ngay"/> (tuần tính từ thứ Hai đến Chủ nhật).</summary>
    public static DateOnly ThuHai(DateOnly ngay) => ngay.AddDays(-(((int)ngay.DayOfWeek + 6) % 7));

    /// <summary>Tính theo mọi lần nộp đã lưu trong <see cref="BaiNopStore"/>; lần nộp cũ hơn tuần đầu tiên không tính vào tuần nào
    /// (nhưng vẫn dùng để biết bài đã đúng từ trước, không đếm lại là "đúng mới").</summary>
    public static TienDoTuanKetQua Tinh(TienDoTuanYeuCau yc, BaiNopStore nop, DateTimeOffset bayGio)
    {
        var users = (yc.UserIds ?? []).Distinct().ToList();
        var baiIds = (yc.BaiIds ?? []).Select(b => b?.Trim() ?? "").Where(b => b != "").ToHashSet(StringComparer.Ordinal);
        var soTuan = yc.SoTuan ?? SoTuanMacDinh;
        if (users.Count > SoTaiKhoanToiDa) throw new ArgumentException($"Tối đa {SoTaiKhoanToiDa} tài khoản mỗi lần.");
        if (baiIds.Count > SoBaiToiDa) throw new ArgumentException($"Tối đa {SoBaiToiDa} bài mỗi lần.");
        if (soTuan < 1 || soTuan > SoTuanToiDa) throw new ArgumentException($"Số tuần từ 1 đến {SoTuanToiDa}.");

        var dau = ThuHai(NgayVn(bayGio)).AddDays(-7 * (soTuan - 1));
        var tuan = Enumerable.Range(0, soTuan).Select(i => dau.AddDays(7 * i).ToString("yyyy-MM-dd")).ToList();
        // Chỉ số tuần của một thời điểm; -1 = ngoài khoảng (trước tuần đầu, hoặc sau bây giờ do lệch giờ).
        int ChiSo(DateTimeOffset luc)
        {
            var i = (NgayVn(luc).DayNumber - dau.DayNumber) / 7;
            return NgayVn(luc) < dau || i >= soTuan ? -1 : i;
        }

        var hocSinh = new Dictionary<Guid, List<TienDoMotTuan>>();
        foreach (var u in users)
        {
            var dsNop = nop.TatCa(u).Where(n => baiIds.Count == 0 || baiIds.Contains(n.BaiId)).ToList();
            var soNop = new int[soTuan];
            var dungMoi = new int[soTuan];
            foreach (var n in dsNop)
                if (ChiSo(n.Luc) is var i and >= 0) soNop[i]++;
            // Lần đúng đầu tiên của từng bài.
            foreach (var g in dsNop.Where(n => n.Loai == "AC").GroupBy(n => n.BaiId))
                if (ChiSo(g.Min(n => n.Luc)) is var i and >= 0) dungMoi[i]++;
            hocSinh[u] = Enumerable.Range(0, soTuan).Select(i => new TienDoMotTuan(soNop[i], dungMoi[i])).ToList();
        }
        return new TienDoTuanKetQua(tuan, hocSinh);
    }
}
