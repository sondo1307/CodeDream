using System.Collections.Concurrent;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.LienKet;

/// <summary>
/// Chương nào học sinh được học: QLĐT đặt theo khoá học (tab "Quyền học code" ở trang Khoá học),
/// trả về trong /tich-hop/hoc-code/hoc-sinh/{id} ô muc_hoc_code. Học viên chưa vào lớp nào: rỗng (trừ phần mở thêm riêng).
/// Mỗi mục là tên nhóm ("Newbie", "Toán và Python"…: mở mọi chương của nhóm, kể cả chương thêm sau) hoặc id một chương.
/// Thầy cô, quản trị và người chưa đăng nhập không bị giới hạn.
/// </summary>
/// <param name="boQuaMucHocCode">Web thương hiệu khác (ThuongHieu:BoQuaMucHocCode): học sinh học mọi chương, không hỏi QLĐT.</param>
public sealed class QuyenMuc(IQldtClient qldt, TimeProvider clock, ILogger<QuyenMuc> log, BaiHocStore? baiHoc = null, bool boQuaMucHocCode = false)
{
    public const string LoiChuaMo = "Bài này chưa mở cho khoá học của em. Em hỏi thầy cô nhé.";
    /// <summary>Mỗi trang gọi vài API cùng lúc: giữ kết quả 60 giây để không phải hỏi QLĐT mỗi lần.</summary>
    public static readonly TimeSpan GiuTrongBoNho = TimeSpan.FromSeconds(60);

    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, HashSet<string>? Muc)> _nho = new();

    /// <summary>Id các chương được học; null = được học mọi chương.</summary>
    public async Task<HashSet<string>?> MucDuocHocAsync(NguoiDungHienTai? nd, CancellationToken ct = default)
    {
        if (boQuaMucHocCode || nd is null || !nd.LaHocSinh) return null;
        var bayGio = clock.GetUtcNow();
        var coNho = _nho.TryGetValue(nd.UserId, out var cu);
        if (coNho && bayGio - cu.Luc < GiuTrongBoNho) return cu.Muc;
        try
        {
            var hs = await qldt.HocSinhAsync(nd.UserId, ct);
            var muc = MoRongNhom(hs.MucHocCode, baiHoc);
            _nho[nd.UserId] = (bayGio, muc);
            return muc;
        }
        catch (QldtException e) when (e.Status == 404)
        {
            // QLĐT trả lời rõ: tài khoản chưa gắn hồ sơ học viên → chưa có lớp nào → không mở bài nào.
            var rong = new HashSet<string>(StringComparer.Ordinal);
            _nho[nd.UserId] = (bayGio, rong);
            return rong;
        }
        catch (Exception e) when (e is QldtException or HttpRequestException || (e is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // QLĐT lỗi / chậm: không phải bằng chứng "chưa có lớp". Dùng kết quả lần trước; chưa có thì báo chưa tải được
            // (không mở hết bài, cũng không khoá nhầm học sinh đang có lớp) và không ghi nhớ để lần sau hỏi lại ngay.
            log.LogWarning("Không lấy được quyền học code của {UserId} từ QLĐT: {Loi}", nd.UserId, e.Message);
            if (coNho)
            {
                _nho[nd.UserId] = (bayGio, cu.Muc);
                return cu.Muc;
            }
            throw new ChuaTaiDuocQuyenException();
        }
    }

    /// <summary>Thêm id các chương thuộc nhóm có tên trong danh sách (QLĐT tick theo nhóm).</summary>
    public static HashSet<string>? MoRongNhom(IEnumerable<string>? muc, BaiHocStore? s)
    {
        if (muc is null) return null;
        var kq = new HashSet<string>(muc, StringComparer.Ordinal);
        if (s is not null)
            foreach (var c in s.DanhSachChuong())
                if (kq.Contains(ChuongTichHop.NhomCua(c.Ten))) kq.Add(c.Id);
        return kq;
    }

    /// <summary>Bài không thuộc chương nào (bài làm quen) luôn được học.</summary>
    public static bool DuocHoc(HashSet<string>? muc, string? chuong) => muc is null || chuong is null || muc.Contains(chuong);

    /// <summary>Bài có id này có được học không. Bài không tồn tại: trả true để endpoint tự báo "không có bài".</summary>
    public async Task<bool> DuocHocBaiAsync(NguoiDungHienTai? nd, BaiHocStore s, string? baiId, CancellationToken ct = default) =>
        baiId is null || s.Lay(baiId) is not { } b || DuocHoc(await MucDuocHocAsync(nd, ct), b.Chuong);
}

/// <summary>QLĐT đang lỗi và chưa có kết quả cũ: chưa biết học sinh học lớp nào. Máy chủ trả 503 với <see cref="Exception.Message"/>.</summary>
public sealed class ChuaTaiDuocQuyenException()
    : Exception("Chưa tải được bài tập của lớp em (máy chủ quản lý đang bận). Em tải lại trang sau ít phút nhé.");

/// <summary>Chương gửi sang QLĐT để dựng ma trận khoá học × chương.</summary>
public sealed record ChuongChoQldt(string Id, string Ten, string TenDayDu, string Nhom, int ThuTu, int SoBai);

public static class ChuongTichHop
{
    static readonly System.Text.RegularExpressions.Regex TienTo = new(@"^(Toán và Python|Newbie|Basic|SQL|DeepCode) · ");

    /// <summary>Nhóm chương, giống hàm nhomCua trong wwwroot/index.html.</summary>
    public static string NhomCua(string ten) =>
        ten.StartsWith("Toán và Python", StringComparison.Ordinal) ? "Toán và Python"
        : ten.StartsWith("SQL", StringComparison.Ordinal) ? "SQL · Cơ sở dữ liệu"
        : ten.StartsWith("Newbie", StringComparison.Ordinal) ? "Newbie"
        : ten.StartsWith("Basic", StringComparison.Ordinal) ? "Basic"
        : ten.StartsWith("DeepCode", StringComparison.Ordinal) ? "Python cùng DeepCode"
        : "Đề thi";

    /// <summary>Tên chương bỏ tiền tố nhóm, giống danh sách bài ở index.html.</summary>
    public static string TenNgan(string ten) => TienTo.Replace(ten, "", 1);

    public static IReadOnlyList<ChuongChoQldt> DanhSach(BaiHocStore s) =>
        s.DanhSachChuong().OrderBy(c => c.ThuTu)
            .Select(c => new ChuongChoQldt(c.Id, TenNgan(c.Ten), c.Ten, NhomCua(c.Ten), c.ThuTu, c.SoBai)).ToList();
}
