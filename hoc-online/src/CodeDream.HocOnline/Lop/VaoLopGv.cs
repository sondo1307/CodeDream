using System.Collections.Concurrent;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

// ======================= Giờ vào lớp của người dạy (bản 5, mục 34–36) =======================

/// <summary>Giờ vào lớp của một người dạy trong buổi (file buổi, trường gvVao, khoá = userId:N).</summary>
public sealed class GvVaoBuoi
{
    /// <summary>UTC (Z). Lần đầu máy chủ thấy người này ở một phòng của lớp (đã kẹp về M); không bao giờ đổi về muộn hơn.</summary>
    public DateTime? VaoLuc { get; set; }
    public bool CanGui { get; set; }
    /// <summary>UTC (Z). Giờ vào QLĐT đã nhận gần nhất (thành công).</summary>
    public DateTime? DaGuiGioVao { get; set; }
    /// <summary>cho-ghi | da-ghi | loi | null.</summary>
    public string? DongBo { get; set; }
    public string? Loi { get; set; }
    public int LanThu { get; set; }
    public DateTime? ThuLaiLuc { get; set; }
    /// <summary>Phút muộn QLĐT tính (theo giờ buổi của QLĐT).</summary>
    public int? PhutMuonQldt { get; set; }
    /// <summary>nguoi_day | khac (QLĐT quyết).</summary>
    public string? VaiTroQldt { get; set; }
}

/// <summary>/da-vao của người dạy: gvVaoLop (mục 35.1).</summary>
public sealed record GvVaoLopDto(DateTime VaoLuc, int PhutMuon, DateTimeOffset BatDau, string GioBatDau);

/// <summary>Luật thuần của giờ vào lớp người dạy (mục 35.2). Mọi hàm gọi khi đang giữ <see cref="FileBuoi.Khoa"/>.</summary>
public static class LuatVaoLopGv
{
    public const string LoiKhongCoNguoi = "QLĐT không có người dùng này";
    /// <summary>QLĐT nhận tối đa 50 dòng mỗi yêu cầu A6.</summary>
    public const int ToiDaMoiLan = 50;

    static DateTimeOffset Utc(DateTime d) => new(DateTime.SpecifyKind(d, DateTimeKind.Utc));

    /// <summary>Ghi một lần thấy người dạy (đã kẹp về M): giữ sớm nhất (sớm hơn ≥ 1 giây mới đổi). true = đổi (cần gửi QLĐT).</summary>
    public static bool GhiVao(GvVaoBuoi d, DateTimeOffset luc)
    {
        if (d.VaoLuc is { } cu && Utc(cu) - luc < TimeSpan.FromSeconds(1)) return false;
        d.VaoLuc = luc.UtcDateTime;
        d.CanGui = true;
        d.LanThu = 0;
        d.ThuLaiLuc = null;
        d.DongBo = "cho-ghi";
        d.Loi = null;
        return true;
    }

    /// <summary>Phút muộn của dòng so với giờ bắt đầu S (null khi chưa vào).</summary>
    public static int? PhutMuon(GvVaoBuoi? d, DateTimeOffset s) => d?.VaoLuc is { } v ? LuatDiemDanh.PhutMuon(Utc(v), s) : null;

    /// <summary>
    /// QLĐT đổi S của buổi (gọi trong <see cref="LuatDiemDanh.DoiMoc"/>): giờ vào sớm hơn lúc mở lớp mới thì bỏ (quét sau ghi lại
    /// nếu còn trong phòng), còn lại gửi lại (QLĐT tự tính phút muộn theo giờ mới).
    /// </summary>
    public static void DoiMoc(FileBuoi f, MocBuoi m)
    {
        foreach (var k in f.GvVao.Keys.ToList())
        {
            var d = f.GvVao[k];
            if (d.VaoLuc is { } v && v < m.M.UtcDateTime) { f.GvVao.Remove(k); continue; }
            if (d.VaoLuc is null) continue;
            d.CanGui = true;
            d.LanThu = 0;
            d.ThuLaiLuc = null;
            d.Loi = null;
            d.DongBo = "cho-ghi";
        }
    }

    static bool DenHan(DateTime? thuLai, DateTimeOffset now) => thuLai is null || thuLai <= now.UtcDateTime;

    /// <summary>Có dòng đang chờ tới hạn gửi.</summary>
    public static bool CoViecCho(FileBuoi f, DateTimeOffset now) =>
        f.GvVao.Values.Any(d => d.CanGui && d.VaoLuc is not null && DenHan(d.ThuLaiLuc, now));

    /// <summary>
    /// Yêu cầu A6 gộp mọi dòng canGui tới hạn (<paramref name="batBuoc"/>: bỏ qua giờ thử lại), tối đa 50 dòng; null khi không có gì.
    /// gio_vao = vaoLuc đổi sang +07:00. <paramref name="dongGui"/>: khoá (userId:N) của các dòng trong yêu cầu.
    /// </summary>
    public static YeuCauGvVaoLop? DungYeuCau(FileBuoi f, DateTimeOffset now, bool batBuoc, out List<string> dongGui)
    {
        dongGui = [];
        var items = new List<MucGvVaoLop>();
        foreach (var (k, d) in f.GvVao.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            if (!d.CanGui) continue;
            if (d.VaoLuc is not { } v || !Guid.TryParseExact(k, "N", out var id)) { d.CanGui = false; continue; }
            if (!batBuoc && !DenHan(d.ThuLaiLuc, now)) continue;
            if (items.Count >= ToiDaMoiLan) break;
            dongGui.Add(k);
            items.Add(new MucGvVaoLop(id, Vn.Gio(Utc(v))));
        }
        return items.Count == 0 ? null : new YeuCauGvVaoLop(items);
    }

    /// <summary>Áp kết quả A6 thành công. Dòng có vaoLuc đổi trong lúc chờ QLĐT thì vẫn còn phải gửi.</summary>
    public static void ApKetQua(FileBuoi f, YeuCauGvVaoLop daGui, KetQuaGvVaoLop kq)
    {
        var theoNguoi = kq.KetQua.GroupBy(k => k.NguoiDungId).ToDictionary(g => g.Key, g => g.Last());
        foreach (var muc in daGui.Items)
        {
            if (!f.GvVao.TryGetValue(muc.NguoiDungId.ToString("N"), out var d)) continue;
            theoNguoi.TryGetValue(muc.NguoiDungId, out var k);
            d.LanThu = 0;
            d.ThuLaiLuc = null;
            if (k is { KetQua: "bo_qua" })
            {
                d.CanGui = false;
                d.DongBo = "loi";
                d.Loi = LoiKhongCoNguoi;
                continue;
            }
            d.DaGuiGioVao = muc.GioVao.UtcDateTime;
            d.DongBo = "da-ghi";
            d.Loi = null;
            if (k is not null)
            {
                d.PhutMuonQldt = k.PhutMuon;
                d.VaiTroQldt = k.VaiTro;
            }
            d.CanGui = d.VaoLuc is { } v && v != d.DaGuiGioVao;
            if (d.CanGui) d.DongBo = "cho-ghi";
        }
    }

    /// <summary>
    /// Lỗi 400 của QLĐT do kiểm giờ (giờ vào ngoài khoảng giờ của buổi — lịch QLĐT vừa đổi mà lịch ở đây chưa đồng bộ — hoặc
    /// "ở tương lai" do lệch đồng hồ): có thể hết sau, nên thử lại theo lịch lùi thay vì thôi hẳn.
    /// </summary>
    public static bool LoiGioCoTheHet(string loi) =>
        loi.Contains("ngoài khoảng giờ", StringComparison.Ordinal) || loi.Contains("ở tương lai", StringComparison.Ordinal);

    /// <summary>A6 lỗi. <paramref name="coDinh"/> (404/409, 400 không do kiểm giờ): không thử lại. Quá E + 48 giờ: thôi, ghi "Hết hạn".</summary>
    public static void ApLoi(FileBuoi f, IReadOnlyCollection<string> dongGui, string loi, bool coDinh, DateTimeOffset now)
    {
        var hetHan = now > f.KetThuc + LuatDiemDanh.HanGhi;
        foreach (var k in dongGui)
        {
            if (!f.GvVao.TryGetValue(k, out var d)) continue;
            if (coDinh || hetHan)
            {
                d.CanGui = false;
                d.DongBo = "loi";
                d.Loi = hetHan ? LuatDiemDanh.HetHan : loi;
            }
            else
            {
                d.LanThu++;
                d.ThuLaiLuc = (now + LuatDiemDanh.ThuLaiSau(d.LanThu)).UtcDateTime;
                d.DongBo = "cho-ghi";
            }
        }
    }
}

/// <summary>
/// Ghi giờ vào lớp của người dạy và gửi QLĐT (A6, mục 35): lưu file buổi trước, rồi hàng đợi riêng (mỗi buổi một yêu cầu A6 một lúc,
/// không chặn A3). Khởi động lại: file buổi nạp lại, <see cref="DongHoLop"/> thấy dòng canGui và gửi tiếp.
/// </summary>
public sealed class VaoLopGv(IQldtClient qldt, KhoBuoi khoBuoi, TimeProvider gio, ILogger<VaoLopGv> log)
{
    sealed class HangDoi
    {
        public readonly SemaphoreSlim Cua = new(1, 1);
        public volatile bool ChayLai;
    }

    readonly ConcurrentDictionary<Guid, HangDoi> _hangDoi = new();

    /// <summary>
    /// Thấy người dạy <paramref name="userId"/> trong lớp lúc <paramref name="luc"/> (joined_at, hoặc giờ máy chủ) khi buổi
    /// <paramref name="b"/> là buổi hiện tại. Giữ giờ sớm nhất (không sớm hơn M). Trả giờ vào đang giữ + phút muộn.
    /// Lần đầu vào từ giờ kết thúc E trở đi (chào lớp, xem phòng sau giờ học…) không ghi (mục 35.1): null — như chưa vào lớp,
    /// để vào sau giờ học không bị tính muộn (trừ lương) nặng hơn không vào.
    /// </summary>
    public GvVaoLopDto? GhiVao(Guid lopId, MocBuoi b, Guid userId, DateTimeOffset luc)
    {
        var gioGhi = LuatDiemDanh.GioVaoGhiNhan(luc, b.M);
        var k = userId.ToString("N");
        var f = khoBuoi.LayHoacTao(lopId, b);
        bool doi;
        DateTime vao;
        DateTimeOffset s;
        lock (f.Khoa)
        {
            if (!f.GvVao.TryGetValue(k, out var d))
            {
                if (gioGhi >= b.E) return null;
                f.GvVao[k] = d = new GvVaoBuoi();
            }
            doi = LuatVaoLopGv.GhiVao(d, gioGhi);
            vao = DateTime.SpecifyKind(d.VaoLuc!.Value, DateTimeKind.Utc);
            s = f.BatDau;
        }
        if (doi)
        {
            log.LogInformation("Người dạy {Nguoi} vào lớp {Lop} buổi {Buoi} lúc {Vao:O}", userId, lopId, b.Id, vao);
            khoBuoi.Luu(f); // lưu trước, rồi mới gửi QLĐT
            KichHoat(f);
        }
        return new GvVaoLopDto(vao, LuatDiemDanh.PhutMuon(new DateTimeOffset(vao), s), s, Vn.HHmm(s));
    }

    /// <summary>Có dòng đang chờ tới hạn gửi.</summary>
    public bool CoViecCho(FileBuoi f)
    {
        var now = gio.GetUtcNow();
        lock (f.Khoa) return LuatVaoLopGv.CoViecCho(f, now);
    }

    /// <summary>Gửi hàng đợi của buổi ở nền (không đợi).</summary>
    public void KichHoat(FileBuoi f) => _ = GuiNgay(f);

    /// <summary>Gửi hàng đợi A6 của buổi: mỗi buổi một yêu cầu một lúc; đang gửi thì đánh dấu chạy lại và đợi lần đó xong.</summary>
    public async Task GuiNgay(FileBuoi f, bool batBuoc = false)
    {
        var h = _hangDoi.GetOrAdd(f.BuoiId, _ => new HangDoi());
        h.ChayLai = true;
        await h.Cua.WaitAsync();
        try
        {
            for (var vong = 0; vong < 5 && (batBuoc || h.ChayLai || CoViecCho(f)); vong++)
            {
                h.ChayLai = false;
                if (!await GuiMotLan(f, batBuoc)) break;
                batBuoc = false;
            }
        }
        catch (Exception e) { log.LogWarning(e, "Gửi giờ vào lớp người dạy buổi {Buoi} lỗi", f.BuoiId); }
        finally { h.Cua.Release(); }
    }

    /// <summary>Một yêu cầu A6. true = đã gửi (thành công hay lỗi).</summary>
    async Task<bool> GuiMotLan(FileBuoi f, bool batBuoc)
    {
        var now = gio.GetUtcNow();
        YeuCauGvVaoLop? yc;
        List<string> dongGui;
        DateTimeOffset ketThuc;
        lock (f.Khoa)
        {
            yc = LuatVaoLopGv.DungYeuCau(f, now, batBuoc, out dongGui);
            ketThuc = f.KetThuc;
        }
        if (yc is null) return false;
        if (now > ketThuc + LuatDiemDanh.HanGhi)
        {
            lock (f.Khoa) LuatVaoLopGv.ApLoi(f, dongGui, LuatDiemDanh.HetHan, true, now);
            khoBuoi.Luu(f);
            log.LogWarning("Giờ vào lớp người dạy buổi {Buoi} lớp {Lop}: hết hạn ghi sang QLĐT", f.BuoiId, f.LopId);
            return true;
        }
        await Gui(f, yc, dongGui);
        return true;
    }

    /// <summary>
    /// Gửi một yêu cầu A6 và áp kết quả. QLĐT kiểm cả yêu cầu: một dòng sai → 400 cho cả yêu cầu, nên khi yêu cầu nhiều dòng bị 400
    /// thì gửi lại từng dòng (dòng đúng vẫn được ghi, chỉ dòng sai nhận lỗi).
    /// </summary>
    async Task Gui(FileBuoi f, YeuCauGvVaoLop yc, List<string> dongGui)
    {
        try
        {
            var kq = await qldt.GhiGvVaoLopAsync(f.BuoiId, yc);
            lock (f.Khoa) LuatVaoLopGv.ApKetQua(f, yc, kq);
            khoBuoi.Luu(f);
            log.LogInformation("Đã ghi giờ vào lớp người dạy sang QLĐT: lớp {Lop}, buổi {Buoi}, {SoDong} dòng", f.LopId, f.BuoiId, yc.Items.Count);
        }
        catch (QldtException e) when (e.Status == 400 && yc.Items.Count > 1)
        {
            log.LogWarning("Ghi giờ vào lớp người dạy buổi {Buoi} sang QLĐT bị từ chối ({Loi}): gửi lại từng dòng", f.BuoiId, e.Message);
            for (var i = 0; i < yc.Items.Count; i++) await Gui(f, new YeuCauGvVaoLop([yc.Items[i]]), [dongGui[i]]);
        }
        catch (QldtException e)
        {
            var coDinh = e.Status is 404 or 409 || (e.Status == 400 && !LuatVaoLopGv.LoiGioCoTheHet(e.Message));
            log.LogWarning("Ghi giờ vào lớp người dạy buổi {Buoi} sang QLĐT lỗi ({Ma}): {Loi}", f.BuoiId, e.Status, e.Message);
            lock (f.Khoa) LuatVaoLopGv.ApLoi(f, dongGui, e.Message, coDinh, gio.GetUtcNow());
            khoBuoi.Luu(f);
        }
    }
}
