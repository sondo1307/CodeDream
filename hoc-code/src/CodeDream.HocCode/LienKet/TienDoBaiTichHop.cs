using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.LienKet;

/// <summary>QLĐT hỏi tiến độ BTVN: với mỗi tài khoản (QLĐT user id), mỗi bài được giao đã làm đúng / nộp sai / chưa làm.</summary>
public sealed record TienDoBaiYeuCau(List<Guid>? UserIds, List<string>? BaiIds);

public sealed record TienDoBaiMotBai(string BaiId, string? TieuDe, string TrangThai /* dung | sai | chua */, DateTimeOffset? LanCuoi);

public sealed record TienDoBaiHocSinh(Guid UserId, int Xong, int Tong, List<TienDoBaiMotBai> Bai);

public static class TienDoBaiTichHop
{
    public const int SoTaiKhoanToiDa = 500, SoBaiToiDa = 100;

    /// <summary>Bài không có trong kho bài vẫn được tính (trạng thái theo lịch sử nộp), TieuDe = null để QLĐT biết mã sai.</summary>
    public static List<TienDoBaiHocSinh> Tinh(TienDoBaiYeuCau yc, BaiNopStore nop, BaiHocStore bai)
    {
        var users = (yc.UserIds ?? []).Distinct().ToList();
        var baiIds = (yc.BaiIds ?? []).Select(b => b?.Trim() ?? "").Where(b => b != "").Distinct().ToList();
        if (users.Count > SoTaiKhoanToiDa) throw new ArgumentException($"Tối đa {SoTaiKhoanToiDa} tài khoản mỗi lần.");
        if (baiIds.Count > SoBaiToiDa) throw new ArgumentException($"Tối đa {SoBaiToiDa} bài mỗi lần.");

        var tieuDe = baiIds.ToDictionary(b => b, b => bai.Lay(b)?.TieuDe);
        return users.Select(u =>
        {
            var tt = nop.TrangThai(u);
            var ds = baiIds.Select(b => tt.TryGetValue(b, out var t)
                ? new TienDoBaiMotBai(b, tieuDe[b], t.TrangThai, t.LanCuoi)
                : new TienDoBaiMotBai(b, tieuDe[b], "chua", null)).ToList();
            return new TienDoBaiHocSinh(u, ds.Count(x => x.TrangThai == "dung"), ds.Count, ds);
        }).ToList();
    }
}
