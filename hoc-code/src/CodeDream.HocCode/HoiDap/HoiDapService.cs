using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;

namespace CodeDream.HocCode.HoiDap;

public sealed class LoiHoiDap(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed record YeuCauHoiThayCo(
    string BaiId, string NgonNgu, string Code, string KetQuaCham, string? ThongBaoLoi,
    string NoiDung, Guid? LopId = null, List<string>? GoiYCuaRobo = null, List<TestDaChay>? Tests = null);

/// <summary>Gửi kèm code mới thì gửi luôn kết quả chấm và các test của lần chạy gần nhất.</summary>
public sealed record TinNhanMoi(string NoiDung, string? Code = null, string? KetQuaCham = null, string? ThongBaoLoi = null, List<TestDaChay>? Tests = null);

/// <summary>
/// Học sinh gửi câu hỏi cho thầy cô của lớp mình (lấy từ QLĐT), thầy cô trả lời.
/// Mọi kiểm tra quyền nằm ở đây: học sinh chỉ thấy câu của mình; thầy cô chỉ thấy câu của lớp mình dạy.
/// </summary>
public sealed class HoiDapService(HoiDapStore store, IQldtClient qldt, BaiHocStore baiHoc, LienKetQldtOptions lienKet,
    TimeProvider clock, ILogger<HoiDapService> log)
{
    public const int SoCauMoiNgayToiDa = 10;
    const int SoKyTuToiDa = 2000;
    public const int SoTestToiDa = 30;
    public const int SoKyTuMoiOTest = 4000;

    // ---------- Học sinh ----------

    public async Task<CauHoiThayCo> GuiCauHoiAsync(NguoiDungHienTai hs, YeuCauHoiThayCo yc, CancellationToken ct = default)
    {
        if (!hs.LaHocSinh || hs.HocVienId is null) throw new LoiHoiDap("Chỉ học sinh đã đăng nhập mới gửi câu hỏi được.", 403);
        var noiDung = (yc.NoiDung ?? "").Trim();
        if (noiDung.Length == 0) throw new LoiHoiDap("Em viết câu hỏi cho thầy cô nhé.");
        if (noiDung.Length > SoKyTuToiDa) noiDung = noiDung[..SoKyTuToiDa];
        if (yc.Code.Length > 20_000) throw new LoiHoiDap("Code quá dài.");
        var bai = baiHoc.Lay(yc.BaiId) ?? throw new LoiHoiDap("Không có bài học này.");

        var homNay = clock.GetUtcNow().AddHours(7).Date;
        var soCauHomNay = store.Loc(c => c.HocSinhUserId == hs.UserId && c.TaoLuc.AddHours(7).Date == homNay).Count;
        if (soCauHomNay >= SoCauMoiNgayToiDa) throw new LoiHoiDap($"Hôm nay em đã gửi {SoCauMoiNgayToiDa} câu cho thầy cô rồi, mai gửi tiếp nhé.", 429);

        var hocSinh = await qldt.HocSinhAsync(hs.UserId, ct);
        if (hocSinh.Lop.Count == 0) throw new LoiHoiDap("Em chưa có lớp nào đang học trên hệ thống, nên chưa gửi được cho thầy cô.");
        var lop = yc.LopId is { } lopId
            ? hocSinh.Lop.FirstOrDefault(l => l.Id == lopId) ?? throw new LoiHoiDap("Em không học lớp này.", 403)
            : hocSinh.Lop[0];
        var nguoiDay = lop.NguoiDay.Distinct().ToList();
        if (nguoiDay.Count == 0) throw new LoiHoiDap("Lớp của em chưa có thầy cô phụ trách trên hệ thống.");

        var now = clock.GetUtcNow();
        var cau = store.Them(new CauHoiThayCo
        {
            HocSinhUserId = hs.UserId, HocVienId = hs.HocVienId.Value, HocSinhTen = hocSinh.HoTen,
            LopId = lop.Id, LopTen = lop.Ten, NguoiDayIds = nguoiDay,
            BaiId = bai.Id, BaiTen = bai.TieuDe, NgonNgu = yc.NgonNgu, Code = yc.Code,
            KetQuaCham = Cat(yc.KetQuaCham, SoKyTuMoiOTest) ?? "", ThongBaoLoi = Cat(yc.ThongBaoLoi, SoKyTuMoiOTest), Tests = GonTests(yc.Tests),
            GoiYCuaRobo = (yc.GoiYCuaRobo ?? []).TakeLast(3).Select(s => s.Length > 600 ? s[..600] : s).ToList(),
            TaoLuc = now, CapNhatLuc = now, HocSinhDocLuc = now,
            TinNhan = [new TinNhanHoiDap { Tu = "hoc-sinh", NguoiGuiId = hs.UserId, TenNguoiGui = hocSinh.HoTen, NoiDung = noiDung, Luc = now }],
        });

        // Báo vào chuông thông báo của QLĐT; lỗi thông báo không làm hỏng việc gửi câu hỏi.
        foreach (var id in nguoiDay)
        {
            try
            {
                await qldt.GuiThongBaoAsync(id, $"Câu hỏi mới: {hocSinh.HoTen} ({lop.Ten})",
                    $"{bai.TieuDe}: {(noiDung.Length > 120 ? noiDung[..120] + "…" : noiDung)}",
                    $"{lienKet.DiaChiWebHocCode.TrimEnd('/')}/thay-co/#{cau.Id}", ct);
            }
            catch (QldtException e) { log.LogWarning("Không gửi được thông báo QLĐT cho {Id}: {Loi}", id, e.Message); }
        }
        return cau;
    }

    public List<CauHoiThayCo> CuaHocSinh(NguoiDungHienTai hs, string? baiId) =>
        store.Loc(c => c.HocSinhUserId == hs.UserId && (baiId is null || c.BaiId == baiId));

    public CauHoiThayCo XemCuaHocSinh(NguoiDungHienTai hs, string id)
    {
        var c = store.Lay(id);
        if (c is null || c.HocSinhUserId != hs.UserId) throw new LoiHoiDap("Không tìm thấy câu hỏi.", 404);
        return store.Sua(id, x => x.HocSinhDocLuc = clock.GetUtcNow())!;
    }

    public CauHoiThayCo HocSinhNhanTiep(NguoiDungHienTai hs, string id, TinNhanMoi tn)
    {
        var c = store.Lay(id);
        if (c is null || c.HocSinhUserId != hs.UserId) throw new LoiHoiDap("Không tìm thấy câu hỏi.", 404);
        var (noiDung, code) = KiemTra(tn);
        var now = clock.GetUtcNow();
        return store.Sua(id, x =>
        {
            x.TinNhan.Add(new TinNhanHoiDap { Tu = "hoc-sinh", NguoiGuiId = hs.UserId, TenNguoiGui = x.HocSinhTen, NoiDung = noiDung, Code = code, Luc = now });
            if (code is not null)
            {
                x.Code = code;
                // Code mới thì kết quả chấm cũ không còn đúng: thay bằng lần chạy gần nhất em gửi kèm (không có thì xoá).
                x.KetQuaCham = Cat(tn.KetQuaCham, SoKyTuMoiOTest) ?? "chưa chạy";
                x.ThongBaoLoi = Cat(tn.ThongBaoLoi, SoKyTuMoiOTest);
                x.Tests = GonTests(tn.Tests);
            }
            if (x.TrangThai == TrangThaiCauHoi.DaXong) x.TrangThai = TrangThaiCauHoi.DangTraoDoi; // hỏi tiếp thì mở lại
            x.CapNhatLuc = now;
            x.HocSinhDocLuc = now;
        })!;
    }

    // ---------- Thầy cô ----------

    // Quản trị xem mọi câu hỏi (kể cả của lớp đã kết thúc) nên không cần hỏi QLĐT.
    async Task<HashSet<Guid>> LopDuocXemAsync(NguoiDungHienTai nd, CancellationToken ct) =>
        nd.VaiTro == VaiTroHocCode.QuanTri ? [] : (await qldt.LopCuaNguoiDayAsync(nd.UserId, ct: ct)).Select(l => l.Id).ToHashSet();

    bool DuocXem(NguoiDungHienTai nd, CauHoiThayCo c, HashSet<Guid> lop) =>
        nd.VaiTro == VaiTroHocCode.QuanTri || c.NguoiDayIds.Contains(nd.UserId) || lop.Contains(c.LopId);

    void BatBuocNguoiDay(NguoiDungHienTai nd)
    {
        if (!nd.LaNguoiDay) throw new LoiHoiDap("Chỉ thầy cô mới dùng được trang này.", 403);
    }

    public async Task<List<CauHoiThayCo>> CuaThayCoAsync(NguoiDungHienTai nd, string? trangThai, Guid? lopId, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        var lop = await LopDuocXemAsync(nd, ct);
        return store.Loc(c => DuocXem(nd, c, lop)
            && (trangThai is null or "" || c.TrangThai == trangThai)
            && (lopId is null || c.LopId == lopId));
    }

    public async Task<CauHoiThayCo> XemCuaThayCoAsync(NguoiDungHienTai nd, string id, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        var c = store.Lay(id);
        if (c is null || !DuocXem(nd, c, await LopDuocXemAsync(nd, ct))) throw new LoiHoiDap("Không tìm thấy câu hỏi.", 404);
        return store.Sua(id, x => x.ThayCoDocLuc = clock.GetUtcNow())!;
    }

    public async Task<CauHoiThayCo> ThayCoTraLoiAsync(NguoiDungHienTai nd, string id, TinNhanMoi tn, CancellationToken ct = default)
    {
        var c = await XemCuaThayCoAsync(nd, id, ct);
        var (noiDung, _) = KiemTra(tn with { Code = null });
        var now = clock.GetUtcNow();
        return store.Sua(c.Id, x =>
        {
            x.TinNhan.Add(new TinNhanHoiDap { Tu = "thay-co", NguoiGuiId = nd.UserId, TenNguoiGui = nd.HoTen, NoiDung = noiDung, Luc = now });
            if (x.TrangThai == TrangThaiCauHoi.Moi) x.TrangThai = TrangThaiCauHoi.DangTraoDoi;
            x.CapNhatLuc = now;
            x.ThayCoDocLuc = now;
        })!;
    }

    public async Task<CauHoiThayCo> DoiTrangThaiAsync(NguoiDungHienTai nd, string id, string trangThai, CancellationToken ct = default)
    {
        if (!TrangThaiCauHoi.TatCa.Contains(trangThai)) throw new LoiHoiDap("Trạng thái không hợp lệ.");
        var c = await XemCuaThayCoAsync(nd, id, ct);
        return store.Sua(c.Id, x => { x.TrangThai = trangThai; x.CapNhatLuc = clock.GetUtcNow(); })!;
    }

    /// <summary>
    /// Lớp ở cột phải trang thầy cô. <paramref name="caKetThuc"/>: quản trị thấy thêm lớp đã kết thúc (thầy cô thường bỏ qua cờ).
    /// </summary>
    public async Task<List<LopQldt>> LopCuaThayCoAsync(NguoiDungHienTai nd, bool caKetThuc = false, CancellationToken ct = default)
    {
        BatBuocNguoiDay(nd);
        return await qldt.LopXemDuocAsync(nd, caKetThuc, boQuaBoNho: true, ct: ct);
    }

    static string? Cat(string? s, int toiDa) => s is null || s.Length <= toiDa ? s : s[..toiDa] + "...";

    /// <summary>
    /// Giữ tối đa SoTestToiDa test, ưu tiên test sai (bài nhiều test ẩn: test sai thường nằm sau test thứ 30),
    /// giữ nguyên thứ tự; mỗi ô tối đa SoKyTuMoiOTest ký tự (test lớn chỉ giữ phần đầu).
    /// </summary>
    public static List<TestDaChay> GonTests(List<TestDaChay>? ds)
    {
        var co = (ds ?? []).Where(t => t is not null).Select((t, i) => (t, i)).ToList();
        static bool Dung(TestDaChay t) => t.Loai is "AC" or "OK";
        var giu = co.Where(x => !Dung(x.t)).Take(SoTestToiDa).ToList();
        giu.AddRange(co.Where(x => Dung(x.t)).Take(SoTestToiDa - giu.Count));
        return giu.OrderBy(x => x.i).Select(x => x.t).Select(t => new TestDaChay
    {
        Ten = Cat(t.Ten ?? "", 60)!,
        DauVao = Cat(t.DauVao, SoKyTuMoiOTest),
        MongDoi = Cat(t.MongDoi, SoKyTuMoiOTest),
        DauRa = Cat(t.DauRa, SoKyTuMoiOTest),
        Loai = Cat(t.Loai ?? "", 10)!,
        ThongBaoLoi = Cat(t.ThongBaoLoi, SoKyTuMoiOTest),
        An = t.An,
    }).ToList();
    }

    static (string NoiDung, string? Code) KiemTra(TinNhanMoi tn)
    {
        var noiDung = (tn.NoiDung ?? "").Trim();
        if (noiDung.Length == 0) throw new LoiHoiDap("Tin nhắn đang trống.");
        if (noiDung.Length > SoKyTuToiDa) noiDung = noiDung[..SoKyTuToiDa];
        if (tn.Code is { Length: > 20_000 }) throw new LoiHoiDap("Code quá dài.");
        return (noiDung, string.IsNullOrWhiteSpace(tn.Code) ? null : tn.Code);
    }
}
