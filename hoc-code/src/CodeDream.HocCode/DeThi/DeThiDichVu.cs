using System.Collections.Concurrent;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.SoanBai;

namespace CodeDream.HocCode.DeThi;

/// <summary>
/// Thầy cô lưu đề. <see cref="Bai"/>: mã bài và điểm (bài riêng hay bài ngân hàng do máy chủ tự xác định).
/// <see cref="CongKhai"/>: chế độ của đề trong ngân hàng đề (null = giữ như cũ; đề mới mặc định riêng).
/// <see cref="PhienBanLop"/>: phiên bản tập lớp lúc trang mở đề (null = coi như mới nhất). Khác bản hiện tại (thầy cô khác vừa thêm / bỏ lớp)
/// thì lớp do người khác giao luôn giữ nguyên, trang cũ không gỡ mất lớp nó chưa thấy.
/// </summary>
public sealed record YeuCauLuuDe(string? Ten, string? MoTa, List<BaiTrongDe>? Bai, int ThoiGianPhut,
    DateTimeOffset? MoLuc, DateTimeOffset? DongLuc, List<Guid>? LopIds, int? PhienBan, bool? CongKhai = null, int? PhienBanLop = null);

/// <summary>
/// Thầy cô giao / bỏ giao đề cho các lớp mình phụ trách: <see cref="LopIds"/> = các lớp của mình muốn giao. Không cần phiên bản: máy chủ
/// ghép trên bản hiện tại và người không sửa được đề chỉ bỏ giao được lớp do chính mình giao.
/// </summary>
public sealed record YeuCauGiaoLop(List<Guid>? LopIds);

public sealed record YeuCauNopThi(string? BaiId, string? NgonNgu, string? Code);

/// <summary>Kết quả nộp trong lúc thi: như bài thường (tests, tomTat, test ẩn đã che) kèm điểm lần này và điểm của bài.</summary>
public sealed record KetQuaNopThi(IReadOnlyList<KetQuaTest> Tests, TomTatCham TomTat, decimal Diem, decimal DiemBai, decimal DiemToiDa);

public sealed record BaiChoHocSinh(string Id, string TieuDe, decimal Diem, decimal? DiemDat, int SoLanNop);
public sealed record LuotChoHocSinh(DateTimeOffset BatDauLuc, DateTimeOffset HetHanLuc, DateTimeOffset? KetThucLuc, bool DangLam, int ConLaiGiay, decimal TongDiem);

/// <summary>
/// Đề như học sinh thấy. <see cref="Bai"/> chỉ có khi em đã bắt đầu làm (hoặc thầy cô xem thử); trước đó chỉ có tên, giờ mở, thời gian.
/// </summary>
public sealed record DeChoHocSinh(string Id, string Ten, string? MoTa, int ThoiGianPhut, DateTimeOffset MoLuc, DateTimeOffset DongLuc,
    string TrangThai, int SoBai, decimal TongDiem, DateTimeOffset BayGio, LuotChoHocSinh? Luot, IReadOnlyList<BaiChoHocSinh>? Bai, bool LaXemThu);

/// <summary>Một bài trong đề, đã ghép code khởi đầu của chương (nếu có), để hiện ở trang làm bài.</summary>
public sealed record BaiTrongLuot(BaiHoc Bai, int SoTestAn, bool CoKiemTra, decimal Diem);

public sealed record CotBai(string Id, string TieuDe, decimal Diem, bool Rieng);
public sealed record DongKetQua(Guid? UserId, string HoTen, string Lop, string TrangThai, DateTimeOffset? BatDauLuc, DateTimeOffset? KetThucLuc,
    int? ThoiGianLamGiay, DateTimeOffset? NopCuoiLuc, IReadOnlyDictionary<string, decimal?> Diem, IReadOnlyDictionary<string, int> SoLanNop, decimal TongDiem);
public sealed record KetQuaDe(string DeId, string Ten, decimal TongDiemToiDa, DateTimeOffset BayGio, IReadOnlyList<CotBai> Bai, IReadOnlyList<DongKetQua> HocSinh);

/// <summary>
/// Đề thi / bài kiểm tra trong web học code. Phân quyền:
/// thầy cô, quản trị tạo đề; chỉ người tạo đề và quản trị sửa/xoá được; thầy cô phụ trách một lớp được giao thì xem đề và kết quả lớp mình.
/// Ngân hàng đề: đề riêng (mặc định) chỉ người tạo và quản trị thấy; đề công khai mọi thầy cô thấy, xem được nội dung (không có test ẩn,
/// lời giải) và giao / bỏ giao cho lớp mình phụ trách (<see cref="GiaoLopAsync"/>), không sửa nội dung, không gỡ lớp người khác.
/// Học sinh chỉ thấy đề giao cho lớp em đang học (QLĐT), chỉ xem bài trong lúc làm (đã bấm bắt đầu, còn giờ); giờ bắt đầu do máy chủ ghi,
/// hết giờ (hoặc tới giờ đóng đề) thì không nộp được nữa. Test ẩn không bao giờ gửi cho học sinh, kể cả trong kết quả chấm.
/// </summary>
public sealed class DeThiDichVu(DeThiStore store, BaiHocStore kho, IQldtClient qldt, TimeProvider clock, ILogger<DeThiDichVu>? log = null)
{
    public const int SoBaiToiDa = 50;
    public const int SoLanNopMoiBaiToiDa = 50;
    public const int KyTuCodeToiDa = 100_000;
    public const int PhutToiDa = 24 * 60;
    public const decimal DiemMacDinh = 10;
    public const string LoiKhongPhaiThayCo = "Chỉ thầy cô hoặc quản trị mới quản lý được đề thi.";
    public const string LoiKhongThay = "Không có bài kiểm tra này (hoặc chưa giao cho lớp của em).";
    public const string NhomBaiRieng = "Bài riêng của đề";
    /// <summary>Lớp của học sinh hỏi QLĐT, giữ 60 giây (mỗi trang gọi vài API cùng lúc).</summary>
    public static readonly TimeSpan GiuLopHocSinh = TimeSpan.FromSeconds(60);
    static readonly TimeSpan GioVn = TimeSpan.FromHours(7);

    readonly ConcurrentDictionary<Guid, (DateTimeOffset Luc, HashSet<Guid> Lop)> _lopHs = new();

    public DeThiStore Store => store;
    public BaiHocStore Kho => kho;
    DateTimeOffset BayGio => clock.GetUtcNow();
    static string Gio(DateTimeOffset t) => $"{t.ToOffset(GioVn):HH:mm dd/MM/yyyy}";

    // ============================================================ thầy cô

    static void BatBuocNguoiDay(NguoiDungHienTai nd)
    {
        if (!nd.LaNguoiDay) throw new LoiDeThi(LoiKhongPhaiThayCo, 403);
    }

    static bool LaQuanTri(NguoiDungHienTai nd) => nd.VaiTro == VaiTroHocCode.QuanTri;

    /// <summary>Sửa / xoá đề, soạn bài riêng: người tạo đề hoặc quản trị.</summary>
    public static bool DuocSua(NguoiDungHienTai nd, DeKiemTra de) => nd.LaNguoiDay && (LaQuanTri(nd) || de.NguoiTaoId == nd.UserId);

    /// <summary>Thêm đề vào lớp mình dạy: người sửa được đề, hoặc mọi thầy cô khi đề công khai.</summary>
    public static bool DuocGiaoLop(NguoiDungHienTai nd, DeKiemTra de) => nd.LaNguoiDay && (DuocSua(nd, de) || de.CongKhai);

    static bool DuocXem(NguoiDungHienTai nd, DeKiemTra de, IReadOnlyCollection<LopQldt> lopCuaToi) =>
        DuocGiaoLop(nd, de) || de.Lop.Any(l => lopCuaToi.Any(x => x.Id == l.Id));

    /// <summary>
    /// Lớp người dạy phụ trách còn mở. <paramref name="caKetThuc"/>: quản trị thấy thêm lớp đã kết thúc (chỉ dùng để xem kết quả;
    /// giao đề vẫn chỉ cho lớp còn mở).
    /// </summary>
    Task<List<LopQldt>> LopCuaToiAsync(NguoiDungHienTai nd, CancellationToken ct, bool caKetThuc = false) =>
        qldt.LopXemDuocAsync(nd, caKetThuc, ct: ct);

    /// <summary>Mã các lớp thầy cô phụ trách (để chỉ cho người không sửa được đề thấy phần lớp của mình).</summary>
    public async Task<HashSet<Guid>> IdLopCuaToiAsync(NguoiDungHienTai nd, CancellationToken ct = default) =>
        nd.LaNguoiDay ? (await LopCuaToiAsync(nd, ct)).Select(l => l.Id).ToHashSet() : [];

    /// <summary>
    /// Lớp của đề mà người xem được thấy: người sửa được đề thấy hết; thầy cô khác chỉ thấy lớp mình phụ trách
    /// (không lộ lớp nào của đồng nghiệp đang dùng đề).
    /// </summary>
    public static IReadOnlyList<LopDuocGiao> LopHienCho(NguoiDungHienTai nd, DeKiemTra de, IReadOnlySet<Guid> lopCuaToi) =>
        DuocSua(nd, de) ? de.Lop : de.Lop.Where(l => lopCuaToi.Contains(l.Id)).ToList();

    /// <summary>
    /// Đề thầy cô thấy: quản trị thấy mọi đề; thầy cô thấy đề mình tạo, đề công khai trong ngân hàng đề và đề (kể cả đề riêng)
    /// đang giao cho lớp mình phụ trách.
    /// </summary>
    public async Task<IReadOnlyList<DeKiemTra>> CuaThayCoAsync(NguoiDungHienTai nd, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        List<LopQldt> lop = LaQuanTri(nd) ? [] : await LopCuaToiAsync(nd, ct);
        return store.TatCa().Where(d => DuocXem(nd, d, lop)).OrderByDescending(d => d.MoLuc).ThenBy(d => d.Ten).ToList();
    }

    public async Task<DeKiemTra> DeThayCoXemAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        var de = store.Lay(id) ?? throw new LoiDeThi("Không có đề thi này.", 404);
        if (!DuocGiaoLop(nd, de) && !DuocXem(nd, de, await LopCuaToiAsync(nd, ct))) throw new LoiDeThi("Không có đề thi này.", 404);
        return de;
    }

    public DeKiemTra DeDuocSua(NguoiDungHienTai nd, string id)
    {
        BatBuocNguoiDay(nd);
        var de = store.Lay(id) ?? throw new LoiDeThi("Không có đề thi này.", 404);
        if (!DuocSua(nd, de)) throw new LoiDeThi("Chỉ người tạo đề hoặc quản trị mới sửa được đề này.", 403);
        return de;
    }

    /// <summary>Lỗi của thông tin đề (rỗng = hợp lệ); không xét lớp và bài riêng.</summary>
    public List<string> KiemTra(YeuCauLuuDe yc, DeKiemTra? cu)
    {
        var loi = new List<string>();
        if (string.IsNullOrWhiteSpace(yc.Ten)) loi.Add("Đề cần có tên.");
        else if (yc.Ten.Trim().Length > 200) loi.Add("Tên đề dài quá 200 ký tự.");
        if (yc.MoTa is { Length: > 5000 }) loi.Add("Mô tả dài quá 5000 ký tự.");
        if (yc.ThoiGianPhut < 1 || yc.ThoiGianPhut > PhutToiDa) loi.Add($"Thời gian làm bài từ 1 đến {PhutToiDa} phút.");
        if (yc.MoLuc is null || yc.DongLuc is null) loi.Add("Chọn giờ mở và giờ đóng đề.");
        else if (yc.DongLuc <= yc.MoLuc) loi.Add("Giờ đóng đề phải sau giờ mở.");
        var bai = yc.Bai ?? [];
        if (bai.Count > SoBaiToiDa) loi.Add($"Tối đa {SoBaiToiDa} bài mỗi đề.");
        var daCo = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (b, i) in bai.Select((b, i) => (b, i + 1)))
        {
            if (b is null || string.IsNullOrWhiteSpace(b.BaiId)) { loi.Add($"Bài {i}: thiếu mã bài."); continue; }
            if (!daCo.Add(b.BaiId)) loi.Add($"Bài '{b.BaiId}' có hai lần trong đề.");
            if (cu?.LayBaiRieng(b.BaiId) is null && kho.Lay(b.BaiId) is null) loi.Add($"Không có bài '{b.BaiId}' trong ngân hàng bài.");
            if (b.Diem <= 0 || b.Diem > 1000 || decimal.Round(b.Diem, 2) != b.Diem) loi.Add($"Bài '{b.BaiId}': điểm phải lớn hơn 0, tối đa 1000, nhiều nhất 2 chữ số thập phân.");
        }
        return loi;
    }

    /// <summary>Danh sách bài theo yêu cầu; bài riêng của đề luôn ở trong đề (bỏ bằng nút Xoá bài riêng), thiếu thì thêm vào cuối.</summary>
    static List<BaiTrongDe> GhepBai(IEnumerable<BaiTrongDe> yc, DeKiemTra? cu)
    {
        var ds = yc.Select(b => new BaiTrongDe(b.BaiId, b.Diem, cu?.LayBaiRieng(b.BaiId) is not null)).ToList();
        foreach (var r in cu?.BaiRieng ?? [])
            if (!ds.Any(b => b.BaiId == r.Bai.Id))
                ds.Add(cu!.Bai.FirstOrDefault(b => b.BaiId == r.Bai.Id) ?? new BaiTrongDe(r.Bai.Id, DiemMacDinh, true));
        return ds;
    }

    /// <summary>Tạo (<paramref name="id"/> null) hoặc sửa đề. Lớp: chỉ giao / bỏ giao lớp mình phụ trách; lớp người khác đã giao giữ nguyên.</summary>
    public async Task<DeKiemTra> LuuAsync(NguoiDungHienTai nd, string? id, YeuCauLuuDe yc, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        var cu = id is null ? null : DeDuocSua(nd, id);
        // So phiên bản trước khi kiểm tra bài: trang mở từ trước khi xoá một bài riêng (ở trang Soạn bài) phải nhận lời nhắc tải lại,
        // không phải lỗi "không có bài trong ngân hàng".
        if (cu is not null && yc.PhienBan is int pbTruoc && pbTruoc != cu.PhienBan) throw LoiNguoiKhacVuaSua(cu);
        var cuaToi = (await LopCuaToiAsync(nd, ct)).ToDictionary(l => l.Id);
        var loi = KiemTra(yc, cu);
        var lopMinh = new List<LopDuocGiao>();
        foreach (var lid in (yc.LopIds ?? []).Distinct())
        {
            if (cuaToi.TryGetValue(lid, out var l)) lopMinh.Add(new(l.Id, l.Ten, nd.UserId));
            else if (cu?.Lop.Any(x => x.Id == lid) != true && !loi.Contains(LoiLopLa)) loi.Add(LoiLopLa);
        }
        if (loi.Count > 0) throw new LoiDeThi(string.Join("\n", loi));

        var idMoi = id ?? DeThiStore.TaoId();
        return store.CapNhat(idMoi, hienTai =>
        {
            if (cu is not null && hienTai is null) throw new LoiDeThi("Đề thi này vừa bị xoá.", 404);
            if (cu is null && hienTai is not null) throw new LoiDeThi("Trùng mã đề, bấm lưu lại.", 409);
            if (hienTai is not null && yc.PhienBan is int pb && pb != hienTai.PhienBan) throw LoiNguoiKhacVuaSua(hienTai);
            var luc = BayGio;
            var cuLop = hienTai?.Lop ?? [];
            // Trang mở trước khi tập lớp đổi (thầy cô khác vừa thêm / bỏ lớp): chỉ bỏ được lớp do mình giao (hoặc lớp cũ chưa ghi người giao),
            // lớp người khác giao mà trang có thể chưa thấy thì giữ nguyên.
            var lopMoiNhat = hienTai is null || yc.PhienBanLop is not int pbl || pbl == hienTai.PhienBanLop;
            var lop = GhepLop(cuLop, l => cuaToi.ContainsKey(l.Id) && (lopMoiNhat || l.NguoiGiaoId is null || l.NguoiGiaoId == nd.UserId), lopMinh);
            return new DeKiemTra(idMoi, yc.Ten!.Trim(), string.IsNullOrWhiteSpace(yc.MoTa) ? null : yc.MoTa.Replace("\r\n", "\n").Trim(),
                GhepBai(yc.Bai ?? [], hienTai), yc.ThoiGianPhut, yc.MoLuc!.Value.ToUniversalTime(), yc.DongLuc!.Value.ToUniversalTime(),
                lop,
                hienTai?.BaiRieng ?? [],
                hienTai?.NguoiTaoId ?? nd.UserId, hienTai?.NguoiTao ?? nd.HoTen, hienTai?.TaoLuc ?? luc,
                nd.UserId, nd.HoTen, luc, (hienTai?.PhienBan ?? 0) + 1, yc.CongKhai ?? hienTai?.CongKhai ?? false,
                (hienTai?.PhienBanLop ?? 0) + (CungLop(lop, cuLop) ? 0 : 1));
        })!;
    }

    static bool CungLop(IReadOnlyList<LopDuocGiao> a, IReadOnlyList<LopDuocGiao> b) => a.Select(l => l.Id).SequenceEqual(b.Select(l => l.Id));

    /// <summary>
    /// Lớp của đề sau khi một thầy cô chọn lại các lớp mình phụ trách: lớp đang giao mà người này không được bỏ (<paramref name="duocBo"/> sai:
    /// lớp mình không phụ trách, lớp người khác giao...) giữ nguyên; lớp được bỏ theo <paramref name="lopMinh"/>. Lớp đã có giữ chỗ và
    /// giữ người giao (chỉ cập nhật tên), lớp mới thêm vào cuối.
    /// </summary>
    static List<LopDuocGiao> GhepLop(IReadOnlyList<LopDuocGiao> hienTai, Func<LopDuocGiao, bool> duocBo, IReadOnlyList<LopDuocGiao> lopMinh)
    {
        var ds = hienTai.Where(l => !duocBo(l) || lopMinh.Any(x => x.Id == l.Id))
            .Select(l => lopMinh.FirstOrDefault(x => x.Id == l.Id) is { } m ? l with { Ten = m.Ten } : l).ToList();
        ds.AddRange(lopMinh.Where(l => !ds.Any(x => x.Id == l.Id)));
        return ds;
    }

    /// <summary>
    /// Giao / bỏ giao đề cho các lớp mình phụ trách, không đụng nội dung đề (luồng của thầy cô không phải chủ đề, dùng với đề công khai).
    /// Người không sửa được đề chỉ bỏ giao được lớp do chính mình giao: lớp chủ đề (hay thầy cô khác) giao giữ nguyên, kể cả khi mình là
    /// trợ giảng, quản lý hay dạy thay lớp đó. Đề đã chuyển về riêng: không giao thêm lớp được nữa (lớp đã giao vẫn giữ để học sinh làm tiếp).
    /// Không tăng phiên bản nội dung (trang sửa đề của chủ đề đang mở không bị báo "vừa sửa"), chỉ tăng <see cref="DeKiemTra.PhienBanLop"/>.
    /// </summary>
    public async Task<DeKiemTra> GiaoLopAsync(NguoiDungHienTai nd, string id, YeuCauGiaoLop yc, CancellationToken ct = default)
    {
        await DeThayCoXemAsync(nd, id, ct);
        var cuaToi = (await LopCuaToiAsync(nd, ct)).ToDictionary(l => l.Id);
        var lopMinh = new List<LopDuocGiao>();
        foreach (var lid in (yc.LopIds ?? []).Distinct())
            lopMinh.Add(cuaToi.TryGetValue(lid, out var l) ? new(l.Id, l.Ten, nd.UserId) : throw new LoiDeThi(LoiLopLa));

        return store.CapNhat(id, hienTai =>
        {
            if (hienTai is null) throw new LoiDeThi("Đề thi này vừa bị xoá.", 404);
            if (!DuocGiaoLop(nd, hienTai) && lopMinh.Any(l => !hienTai.Lop.Any(x => x.Id == l.Id)))
                throw new LoiDeThi(LoiDeDaRieng, 403);
            var sua = DuocSua(nd, hienTai);
            var lop = GhepLop(hienTai.Lop, l => cuaToi.ContainsKey(l.Id) && (sua || l.NguoiGiaoId == nd.UserId), lopMinh);
            if (CungLop(lop, hienTai.Lop)) return null;   // không đổi gì: không ghi
            return hienTai with { Lop = lop, PhienBanLop = hienTai.PhienBanLop + 1 };
        })!;
    }

    public const string LoiDeDaRieng = "Đề này đã được người tạo chuyển về riêng: không giao thêm lớp được nữa (lớp đã giao vẫn giữ).";

    const string LoiLopLa = "Chỉ giao được đề cho lớp bạn đang phụ trách.";

    static LoiDeThi LoiNguoiKhacVuaSua(DeKiemTra de) =>
        new($"{de.NguoiSua} vừa sửa đề này lúc {Gio(de.LucSua)}. Tải lại đề để xem bản mới rồi sửa tiếp.", 409);

    public bool Xoa(NguoiDungHienTai nd, string id)
    {
        DeDuocSua(nd, id);
        return store.Xoa(id);
    }

    // ------------------------------------------------------------ bài riêng của đề

    public (DeKiemTra De, BanSoanBai Ban) XemBaiRieng(NguoiDungHienTai nd, string deId, string baiId)
    {
        var de = DeDuocSua(nd, deId);
        return (de, de.LayBaiRieng(baiId) ?? throw new LoiDeThi("Đề không có bài riêng này.", 404));
    }

    /// <summary>Mã gợi ý cho bài riêng mới: &lt;mã đề&gt;-b&lt;số&gt; (không trùng bài nào trong kho), đứng sau các bài riêng đã có.</summary>
    public (string Id, int ThuTu) GoiYBaiRieng(NguoiDungHienTai nd, string deId)
    {
        var de = DeDuocSua(nd, deId);
        var n = de.BaiRieng.Count + 1;
        string id;
        do id = $"{de.Id}-b{n++}"; while (kho.Lay(id) is not null || de.LayBaiRieng(id) is not null);
        return (id, de.BaiRieng.Select(b => b.Bai.ThuTu).DefaultIfEmpty(0).Max() + 1);
    }

    /// <summary>
    /// Thêm / sửa bài riêng của đề (cùng dạng và cùng luật kiểm tra với trang Soạn bài). Bài mới được thêm vào cuối đề với
    /// <see cref="DiemMacDinh"/> điểm. Không tăng phiên bản của đề: trang sửa đề đang mở không bị báo "người khác vừa sửa".
    /// </summary>
    public BanSoanBai LuuBaiRieng(NguoiDungHienTai nd, string deId, YeuCauLuuBai yc, bool laMoi, IReadOnlyCollection<string> ngonNgu)
    {
        DeDuocSua(nd, deId);
        BanSoanBai? kq = null;
        store.CapNhat(deId, de =>
        {
            if (de is null) throw new LoiDeThi("Không có đề thi này.", 404);
            var id = yc.Id ?? "";
            var cu = de.LayBaiRieng(id);
            var loi = new List<string>();
            if (!SoanBaiStore.IdDung(id)) loi.Add("Mã bài chỉ gồm chữ thường không dấu, số, '-' hoặc '_' (tối đa 64 ký tự).");
            else if (laMoi && (cu is not null || kho.Lay(id) is not null)) loi.Add($"Đã có bài mã '{id}'. Chọn mã khác.");
            else if (!laMoi && cu is null) loi.Add($"Đề không có bài riêng mã '{id}'.");
            ChuongHoc? ch = null;
            if (!string.IsNullOrWhiteSpace(yc.Chuong) && (ch = kho.LayChuong(yc.Chuong)) is null) loi.Add("Chương này không có trong kho bài.");
            if (ch is null && !(yc.CodeMau ?? []).Any(kv => !string.IsNullOrWhiteSpace(kv.Value)))
                loi.Add("Bài không theo chương nào cần ít nhất một ô code khởi đầu (hoặc chọn chương để dùng code chung của chương).");
            if (laMoi && de.Bai.Count >= SoBaiToiDa) loi.Add($"Tối đa {SoBaiToiDa} bài mỗi đề.");
            loi.AddRange(SoanBaiStore.KiemTraNoiDung(yc, ngonNgu, choGiu: !laMoi, cu?.TestAn.Count ?? 0, coKiemTra: false));
            if (loi.Count > 0) throw new LoiDeThi(string.Join("\n", loi));
            if (!laMoi && yc.PhienBan is int pb && pb != cu!.PhienBan)
                throw new LoiDeThi($"{cu.NguoiSua} vừa sửa bài này lúc {Gio(cu.LucSua)}. Tải lại bài để xem bản mới rồi sửa tiếp.", 409);

            var testAn = SoanBaiStore.DoiTestVoi(yc.TestAn ?? [], () => cu?.TestAn ?? []);
            var bai = SoanBaiStore.TaoBai(yc, SoanBaiStore.DoiTestVoi(yc.Tests ?? [], () => []));
            var luc = BayGio;
            var lan = new LanSuaBai(nd.UserId, nd.HoTen, luc, laMoi ? "them" : "sua");
            kq = new BanSoanBai(bai, testAn,
                string.IsNullOrWhiteSpace(yc.LoiGiaiMau) ? null : yc.LoiGiaiMau.Replace("\r\n", "\n"),
                string.IsNullOrWhiteSpace(yc.LoiGiaiMau) ? null : yc.NgonNguLoiGiai,
                LaBaiMoi: true, (cu?.PhienBan ?? 0) + 1, nd.UserId, nd.HoTen, luc,
                [.. (cu?.LichSu ?? []).TakeLast(SoanBaiStore.SoLanSuaGiuLai - 1), lan]);
            var rieng = laMoi ? [.. de.BaiRieng, kq] : de.BaiRieng.Select(b => b.Bai.Id == id ? kq : b).ToList();
            return de with { BaiRieng = rieng, Bai = laMoi ? [.. de.Bai, new BaiTrongDe(id, DiemMacDinh, true)] : de.Bai };
        });
        return kq!;
    }

    /// <summary>
    /// Xoá bài riêng khỏi đề (lần nộp cũ của học sinh vẫn giữ trong lượt làm, chỉ không tính điểm nữa). Danh sách bài của đề đổi nên
    /// tăng phiên bản: trang sửa đề đang mở ở tab khác nhận lời nhắc "vừa sửa, tải lại" thay vì lỗi không có bài.
    /// </summary>
    public bool XoaBaiRieng(NguoiDungHienTai nd, string deId, string baiId)
    {
        DeDuocSua(nd, deId);
        var co = false;
        store.CapNhat(deId, de =>
        {
            if (de?.LayBaiRieng(baiId) is null) return null;
            co = true;
            return de with
            {
                BaiRieng = de.BaiRieng.Where(b => b.Bai.Id != baiId).ToList(), Bai = de.Bai.Where(b => b.BaiId != baiId).ToList(),
                NguoiSuaId = nd.UserId, NguoiSua = nd.HoTen, LucSua = BayGio, PhienBan = de.PhienBan + 1,
            };
        });
        return co;
    }

    /// <summary>Bài riêng như học sinh thấy: ghép code khởi đầu, khái niệm... của chương nếu bài chọn chương.</summary>
    public BaiHoc GhepBaiRieng(BaiHoc tho) =>
        tho.Chuong is { } c && kho.LayChuong(c) is { } ch ? BaiHocStore.GhepChuong(tho, ch) : tho with { Tests = tho.Tests ?? [] };

    // ------------------------------------------------------------ kết quả

    /// <summary>
    /// Kết quả theo đề: từng học sinh các lớp được giao mà người xem phụ trách (quản trị: mọi lớp được giao, kể cả lớp đã kết thúc), điểm từng bài
    /// (lần nộp cao nhất), tổng điểm, thời gian làm. Người tạo đề / quản trị thấy thêm lượt của em không còn trong lớp.
    /// </summary>
    public async Task<KetQuaDe> KetQuaAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        var de = await DeThayCoXemAsync(nd, id, ct);
        var bayGio = BayGio;
        var lop = (await LopCuaToiAsync(nd, ct, caKetThuc: true)).Where(l => de.Lop.Any(x => x.Id == l.Id)).ToList();
        var luot = store.LuotCua(de.Id).ToDictionary(l => l.UserId);
        var dong = new List<DongKetQua>();
        var daCo = new HashSet<Guid>();
        foreach (var l in lop)
            foreach (var hv in l.HocVien ?? [])
            {
                if (hv.UserId is { } u && !daCo.Add(u)) continue;   // học hai lớp cùng được giao: một dòng
                dong.Add(Dong(de, hv.HoTen, l.Ten, hv.UserId, hv.UserId is { } x ? luot.GetValueOrDefault(x) : null, bayGio));
            }
        var vi = StringComparer.Create(new System.Globalization.CultureInfo("vi-VN"), false);
        var ds = dong.OrderBy(d => d.Lop, vi).ThenBy(d => d.HoTen, vi).ToList();
        // Người tạo đề / quản trị: thêm (cuối bảng) lượt của em không thuộc lớp mình phụ trách hoặc đã rời lớp.
        if (DuocSua(nd, de))
            ds.AddRange(luot.Values.Where(l => !daCo.Contains(l.UserId)).OrderBy(l => l.HoTen, vi)
                .Select(l => Dong(de, l.HoTen, "(không thuộc lớp bạn phụ trách)", l.UserId, l, bayGio)));
        return new KetQuaDe(de.Id, de.Ten, de.TongDiem, bayGio,
            de.Bai.Select(b => new CotBai(b.BaiId, TieuDe(de, b), b.Diem, b.Rieng)).ToList(), ds);
    }

    static DongKetQua Dong(DeKiemTra de, string hoTen, string lop, Guid? userId, LuotThi? l, DateTimeOffset bayGio)
    {
        var ketThuc = l is null ? null : LuatDeThi.LucKetThuc(de, l, bayGio);
        var trangThai = l is null ? "chua-lam" : ketThuc is null ? "dang-lam" : "da-xong";
        return new DongKetQua(userId, hoTen, lop, trangThai, l?.BatDauLuc, ketThuc,
            l is null ? null : (int)((ketThuc ?? bayGio) - l.BatDauLuc).TotalSeconds,
            l?.LanNop.Count > 0 ? l.LanNop.Max(x => x.Luc) : null,
            de.Bai.ToDictionary(b => b.BaiId, b => LuatDeThi.DiemBai(b, l)),
            de.Bai.ToDictionary(b => b.BaiId, b => l?.LanNop.Count(x => x.BaiId == b.BaiId) ?? 0),
            LuatDeThi.TongDiem(de, l));
    }

    /// <summary>Các lần nộp (kèm code) của một học sinh trong đề, mới nhất trước.</summary>
    public async Task<IReadOnlyList<LanNopThi>> LanNopCuaHocSinhAsync(NguoiDungHienTai nd, string id, Guid userId, CancellationToken ct = default)
    {
        var de = await DeThayCoXemAsync(nd, id, ct);
        if (!DuocSua(nd, de))
        {
            var lop = (await LopCuaToiAsync(nd, ct)).Where(l => de.Lop.Any(x => x.Id == l.Id));
            if (!lop.Any(l => (l.HocVien ?? []).Any(h => h.UserId == userId))) throw new LoiDeThi("Học viên này không ở lớp bạn phụ trách.", 403);
        }
        return (store.LayLuot(de.Id, userId)?.LanNop ?? []).OrderByDescending(x => x.Luc).ToList();
    }

    public string TieuDe(DeKiemTra de, BaiTrongDe b) =>
        (b.Rieng ? de.LayBaiRieng(b.BaiId)?.Bai.TieuDe : kho.Lay(b.BaiId)?.TieuDe) ?? $"(bài {b.BaiId} không còn)";

    // ============================================================ học sinh

    /// <summary>Id các lớp em đang học (hỏi QLĐT, giữ 60 giây). QLĐT lỗi: dùng kết quả cũ, chưa có thì báo 503.</summary>
    public async Task<HashSet<Guid>> LopCuaHocSinhAsync(NguoiDungHienTai nd, CancellationToken ct = default)
    {
        var bayGio = BayGio;
        var coNho = _lopHs.TryGetValue(nd.UserId, out var cu);
        if (coNho && bayGio - cu.Luc < GiuLopHocSinh) return cu.Lop;
        try
        {
            var lop = (await qldt.HocSinhAsync(nd.UserId, ct)).Lop.Select(l => l.Id).ToHashSet();
            _lopHs[nd.UserId] = (bayGio, lop);
            return lop;
        }
        catch (QldtException e) when (e.Status == 404)
        {
            _lopHs[nd.UserId] = (bayGio, []);
            return [];
        }
        catch (Exception e) when (e is QldtException or HttpRequestException || (e is TaskCanceledException && !ct.IsCancellationRequested))
        {
            log?.LogWarning("Không lấy được lớp của {UserId} từ QLĐT: {Loi}", nd.UserId, e.Message);
            if (coNho) return cu.Lop;
            throw new ChuaTaiDuocQuyenException();
        }
    }

    /// <summary>Đề em được giao (thầy cô: các đề mình xem được, để xem thử như học sinh).</summary>
    public async Task<IReadOnlyList<DeChoHocSinh>> DanhSachAsync(NguoiDungHienTai nd, CancellationToken ct = default)
    {
        if (nd.LaNguoiDay) return (await CuaThayCoAsync(nd, ct)).Select(d => ChoHocSinh(nd, d, coBai: false)).ToList();
        if (!nd.LaHocSinh) return [];
        var lop = await LopCuaHocSinhAsync(nd, ct);
        return store.TatCa().Where(d => d.Lop.Any(l => lop.Contains(l.Id)))
            .OrderBy(d => LuatDeThi.TrangThai(d, BayGio) switch { LuatDeThi.DangMo => 0, LuatDeThi.SapMo => 1, _ => 2 })
            .ThenBy(d => d.MoLuc).Select(d => ChoHocSinh(nd, d, coBai: false)).ToList();
    }

    /// <summary>Đề em được xem (giao cho lớp em). Không được giao thì báo "không có" (không lộ đề có tồn tại hay không).</summary>
    public async Task<DeKiemTra> DeHocSinhXemAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        if (nd.LaNguoiDay) return await DeThayCoXemAsync(nd, id, ct);
        if (!nd.LaHocSinh || store.Lay(id) is not { } de) throw new LoiDeThi(LoiKhongThay, 404);
        var lop = await LopCuaHocSinhAsync(nd, ct);
        if (!de.Lop.Any(l => lop.Contains(l.Id))) throw new LoiDeThi(LoiKhongThay, 404);
        return de;
    }

    public async Task<DeChoHocSinh> XemAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default) =>
        ChoHocSinh(nd, await DeHocSinhXemAsync(nd, id, ct), coBai: true);

    DeChoHocSinh ChoHocSinh(NguoiDungHienTai nd, DeKiemTra de, bool coBai)
    {
        var bayGio = BayGio;
        var xemThu = nd.LaNguoiDay;
        var l = xemThu ? null : store.LayLuot(de.Id, nd.UserId);
        LuotChoHocSinh? luot = null;
        if (l is not null)
        {
            var het = LuatDeThi.HetHan(de, l);
            var dangLam = LuatDeThi.DangLam(de, l, bayGio);
            luot = new(l.BatDauLuc, het, LuatDeThi.LucKetThuc(de, l, bayGio), dangLam,
                dangLam ? (int)Math.Ceiling((het - bayGio).TotalSeconds) : 0, LuatDeThi.TongDiem(de, l));
        }
        // Danh sách bài: chỉ khi em đã bắt đầu (đang làm: để chọn bài; xong rồi: xem điểm từng bài) hoặc thầy cô xem thử.
        var bai = coBai && (xemThu || l is not null)
            ? de.Bai.Select(b => new BaiChoHocSinh(b.BaiId, TieuDe(de, b), b.Diem, LuatDeThi.DiemBai(b, l), l?.LanNop.Count(x => x.BaiId == b.BaiId) ?? 0)).ToList()
            : null;
        return new DeChoHocSinh(de.Id, de.Ten, de.MoTa, de.ThoiGianPhut, de.MoLuc, de.DongLuc, LuatDeThi.TrangThai(de, bayGio),
            de.Bai.Count, de.TongDiem, bayGio, luot, bai, xemThu);
    }

    /// <summary>Bấm "Bắt đầu": máy chủ ghi giờ bắt đầu (bấm lại không tính lại giờ). Chỉ trong khung giờ mở đề.</summary>
    public async Task<LuotThi> BatDauAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        if (!nd.LaHocSinh) throw new LoiDeThi("Chỉ học sinh mới làm bài kiểm tra; thầy cô xem thử đề ở trang này.", 403);
        var de = await DeHocSinhXemAsync(nd, id, ct);
        var bayGio = BayGio;
        return store.CapNhatLuot(de.Id, nd.UserId, cu =>
        {
            if (cu is not null) return cu;
            var tt = LuatDeThi.TrangThai(de, bayGio);
            if (tt == LuatDeThi.SapMo) throw new LoiDeThi($"Bài kiểm tra mở lúc {Gio(de.MoLuc)}.", 403);
            if (tt == LuatDeThi.DaDong) throw new LoiDeThi("Bài kiểm tra đã đóng.", 403);
            if (de.Bai.Count == 0) throw new LoiDeThi("Đề chưa có bài nào, em báo thầy cô nhé.", 409);
            return new LuotThi(de.Id, nd.UserId, nd.HoTen, bayGio, null, []);
        })!;
    }

    /// <summary>Em nộp bài sớm (kết thúc lượt làm): sau đó không nộp thêm được.</summary>
    public async Task<LuotThi> KetThucAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        if (!nd.LaHocSinh) throw new LoiDeThi("Chỉ học sinh mới làm bài kiểm tra.", 403);
        var de = await DeHocSinhXemAsync(nd, id, ct);
        var bayGio = BayGio;
        return store.CapNhatLuot(de.Id, nd.UserId, cu =>
            cu is null ? throw new LoiDeThi("Em chưa bắt đầu làm bài.", 409)
            : cu.KetThucLuc is not null || !LuatDeThi.DangLam(de, cu, bayGio) ? cu
            : cu with { KetThucLuc = bayGio })!;
    }

    /// <summary>Lượt em đang làm được (đã bắt đầu, chưa kết thúc, còn giờ), không thì báo lý do.</summary>
    LuotThi LuotDangLam(DeKiemTra de, NguoiDungHienTai nd, DateTimeOffset bayGio)
    {
        var luot = store.LayLuot(de.Id, nd.UserId) ?? throw new LoiDeThi("Em bấm \"Bắt đầu làm bài\" trước đã nhé.", 403);
        if (!LuatDeThi.DangLam(de, luot, bayGio))
            throw new LoiDeThi(luot.KetThucLuc is not null ? "Em đã nộp bài kiểm tra này rồi." : "Đã hết giờ làm bài, không nộp được nữa.", 403);
        return luot;
    }

    /// <summary>Một bài trong đề để làm: học sinh chỉ xem được trong lúc làm; thầy cô xem thử lúc nào cũng được.</summary>
    public async Task<BaiTrongLuot> LayBaiAsync(NguoiDungHienTai nd, string deId, string baiId, CancellationToken ct = default)
    {
        var de = await DeHocSinhXemAsync(nd, deId, ct);
        if (!nd.LaNguoiDay) LuotDangLam(de, nd, BayGio);
        var muc = de.Bai.FirstOrDefault(b => b.BaiId == baiId) ?? throw new LoiDeThi("Bài này không có trong đề.", 404);
        var (bai, testAn, kiem) = NoiDung(de, muc);
        return new BaiTrongLuot(bai, muc.Rieng ? testAn().Count : kho.SoTestAn(muc.BaiId), kiem is not null, muc.Diem);
    }

    (BaiHoc Bai, Func<IReadOnlyList<TestCongKhai>> TestAn, string? BaiIdKiemTra) NoiDung(DeKiemTra de, BaiTrongDe muc)
    {
        if (muc.Rieng)
        {
            var ban = de.LayBaiRieng(muc.BaiId) ?? throw new LoiDeThi("Bài này không còn trong đề.", 404);
            return (GhepBaiRieng(ban.Bai), () => ban.TestAn, null);
        }
        var b = kho.Lay(muc.BaiId) ?? throw new LoiDeThi("Bài này không còn trong ngân hàng bài.", 404);
        return (b, () => kho.TestAn(muc.BaiId), kho.ChuongTrinhKiemTra(muc.BaiId) is null ? null : muc.BaiId);
    }

    /// <summary>Hàm chấm: bài (đã ghép chương), test ẩn, mã bài có chương trình kiểm tra riêng (null nếu không).</summary>
    public delegate Task<KetQuaNop> HamCham(BaiHoc bai, IReadOnlyList<TestCongKhai> testAn, string? baiIdKiemTra);

    /// <summary>
    /// Nộp một bài trong lúc thi: giờ nộp là lúc máy chủ nhận (chấm xong sau hạn vẫn tính). Hết giờ, đã kết thúc, chưa bắt đầu
    /// hay không phải học sinh thì không nộp được. Trả kết quả đã che test ẩn và điểm.
    /// </summary>
    public async Task<KetQuaNopThi> NopAsync(NguoiDungHienTai nd, string deId, YeuCauNopThi yc, HamCham cham, CancellationToken ct = default)
    {
        if (!nd.LaHocSinh) throw new LoiDeThi("Chỉ học sinh mới nộp bài kiểm tra (thầy cô bấm Chạy để thử với ví dụ).", 403);
        var lucNop = BayGio;
        var de = await DeHocSinhXemAsync(nd, deId, ct);
        var luot = LuotDangLam(de, nd, lucNop);
        var muc = de.Bai.FirstOrDefault(b => b.BaiId == yc.BaiId) ?? throw new LoiDeThi("Bài này không có trong đề.", 404);
        if (string.IsNullOrWhiteSpace(yc.Code)) throw new LoiDeThi("Em chưa viết code.");
        if (yc.Code.Length > KyTuCodeToiDa) throw new LoiDeThi("Code dài quá.");
        if (string.IsNullOrWhiteSpace(yc.NgonNgu)) throw new LoiDeThi("Em chọn ngôn ngữ trước đã.");
        var (bai, testAn, kiem) = NoiDung(de, muc);
        if (!bai.CodeMau.ContainsKey(yc.NgonNgu)) throw new LoiDeThi("Bài này không làm bằng ngôn ngữ đó.");

        // Mỗi em chỉ một lần chấm chạy cùng lúc trong một đề: gửi dồn nhiều yêu cầu không chiếm máy chấm và không vượt giới hạn số lần nộp.
        var khoa = (de.Id, nd.UserId);
        if (!_dangCham.TryAdd(khoa, 0)) throw new LoiDeThi("Lần nộp trước của em đang được chấm, em đợi xong rồi nộp tiếp nhé.", 429);
        try
        {
            // Đọc lại lượt sau khi giữ chỗ: lần nộp vừa chấm xong ngay trước đó đã được ghi.
            luot = store.LayLuot(de.Id, nd.UserId) ?? luot;
            if (luot.LanNop.Count(l => l.BaiId == muc.BaiId) >= SoLanNopMoiBaiToiDa)
                throw new LoiDeThi($"Mỗi bài nộp tối đa {SoLanNopMoiBaiToiDa} lần.", 429);

            var kq = await cham(bai, testAn(), kiem);
            var lan = new LanNopThi(Guid.NewGuid().ToString("N"), muc.BaiId, lucNop, yc.NgonNgu, yc.Code, kq.TomTat.Loai, kq.TomTat.SoDung,
                kq.TomTat.Tong, kq.Tests.Count == 0 ? 0 : kq.Tests.Max(t => t.ThoiGianMs));
            var moi = store.CapNhatLuot(de.Id, nd.UserId, cu => (cu ?? luot) with { LanNop = [.. (cu ?? luot).LanNop, lan] })!;
            var che = CheTestAn(kq);
            return new KetQuaNopThi(che.Tests, che.TomTat, LuatDeThi.DiemLan(muc.Diem, lan.SoDung, lan.Tong), LuatDeThi.DiemBai(muc, moi) ?? 0, muc.Diem);
        }
        finally { _dangCham.TryRemove(khoa, out _); }
    }

    /// <summary>(đề, học sinh) đang có một lần nộp được chấm.</summary>
    readonly ConcurrentDictionary<(string DeId, Guid UserId), byte> _dangCham = new();

    /// <summary>Các lần em nộp một bài trong đề (kèm code để mở lại), mới nhất trước.</summary>
    public async Task<IReadOnlyList<LanNopThi>> LanNopCuaToiAsync(NguoiDungHienTai nd, string deId, string baiId, CancellationToken ct = default)
    {
        var de = await DeHocSinhXemAsync(nd, deId, ct);
        return (store.LayLuot(de.Id, nd.UserId)?.LanNop ?? []).Where(l => l.BaiId == baiId).OrderByDescending(l => l.Luc).ToList();
    }

    /// <summary>
    /// Kết quả chấm gửi học sinh trong lúc thi: test ẩn chỉ còn tên, kết quả, thời gian (không đầu vào, đáp án, đầu ra, thông báo lỗi
    /// khi chạy — có thể lộ dữ liệu test); lỗi biên dịch vẫn hiện để em sửa.
    /// </summary>
    public static KetQuaNop CheTestAn(KetQuaNop kq)
    {
        var tests = kq.Tests.Select(t => t.An
            ? t with { DauVao = null, DauRa = null, MongDoi = null, ThongBaoLoi = t.Loai == "CE" ? t.ThongBaoLoi : null }
            : t).ToList();
        var sai = tests.FirstOrDefault(t => t.Loai != "AC");
        var tomTat = sai is { An: true }
            ? kq.TomTat with { Text = $"{sai.Loai} {sai.Ten}", Loi = sai.Loai == "CE" ? kq.TomTat.Loi : null }
            : kq.TomTat;
        return new KetQuaNop(tests, tomTat);
    }

    /// <summary>
    /// Em đang làm bài kiểm tra có bài này (còn giờ): nộp bài kiểu thường (trả cả test ẩn) tạm khoá cho bài đó. Robo khoá theo <see cref="DangThi"/>.
    /// </summary>
    public bool DangThiBai(Guid userId, string? baiId)
    {
        if (baiId is null) return false;
        var bayGio = BayGio;
        return store.LuotCuaHocSinh(userId).Any(l => store.Lay(l.DeId) is { } de && LuatDeThi.DangLam(de, l, bayGio) && de.Bai.Any(b => b.BaiId == baiId));
    }

    /// <summary>
    /// Bài ngân hàng đang nằm trong một đề chưa đóng (sắp mở hoặc đang mở): nộp bài kiểu thường (/api/nop) phải che dữ liệu test ẩn
    /// với mọi người không phải thầy cô — em chưa bắt đầu, đã nộp xong hay ở lớp khác đều không lấy được đáp án test ẩn để chuyền cho bạn.
    /// </summary>
    public bool BaiTrongDeChuaDong(string? baiId)
    {
        if (baiId is null) return false;
        var bayGio = BayGio;
        return store.TatCa().Any(de => LuatDeThi.TrangThai(de, bayGio) != LuatDeThi.DaDong && de.Bai.Any(b => !b.Rieng && b.BaiId == baiId));
    }

    /// <summary>
    /// Em đang làm một bài kiểm tra bất kỳ (đã bắt đầu, chưa kết thúc, còn giờ): Robo khoá ở MỌI bài, không chỉ bài trong đề — không thì
    /// em mở một bài luyện tập khác rồi dán đề và code bài thi vào để hỏi.
    /// </summary>
    public bool DangThi(Guid userId)
    {
        var bayGio = BayGio;
        return store.LuotCuaHocSinh(userId).Any(l => store.Lay(l.DeId) is { } de && LuatDeThi.DangLam(de, l, bayGio));
    }

    public const string LoiDangThi = "Em đang làm bài kiểm tra có bài này: nộp bài thường tạm khoá tới khi hết giờ. Em làm ở trang bài kiểm tra nhé.";
    public const string LoiDangThiRobo = "Em đang làm bài kiểm tra: Robo tạm nghỉ tới khi em nộp bài hoặc hết giờ nhé.";
}
