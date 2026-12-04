using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.Json;
using CodeDream.HocOnline.LiveKit;

namespace CodeDream.HocOnline.Lop;

/// <summary>(mục 56) Học sinh tắt thiết bị bắt buộc thì: chỉ cảnh báo, hoặc cảnh báo rồi cho ra khỏi lớp sau <c>choGiay</c> giây.</summary>
public static class HanhDongThietBi
{
    public const string CanhBao = "canh-bao";
    public const string MoiRa = "moi-ra";
    public static readonly string[] TatCa = [CanhBao, MoiRa];
}

/// <summary>(mục 56) Loại thiết bị trong <c>thieu</c> (thứ tự cố định).</summary>
public static class LoaiThietBi
{
    public const string Cam = "cam";
    public const string ManHinh = "man-hinh";
    public static readonly string[] TatCa = [Cam, ManHinh];
}

/// <summary>
/// (mục 56) Trường <c>thietBi</c> của TrangThaiLop: học sinh phải bật camera (<c>cam</c>) / chia sẻ toàn màn hình (<c>manHinh</c>);
/// tắt thì <c>hanhDong</c> (canh-bao | moi-ra), cho ra sau <c>choGiay</c> giây nếu không bật lại.
/// (mục 58) <c>choDiDong</c>: học sinh vào bằng điện thoại / máy tính bảng (trình duyệt không chia sẻ được màn hình) được miễn chia sẻ
/// màn hình; tắt (mặc định) thì lớp bắt chia sẻ màn hình không nhận các em này.
/// </summary>
public sealed record ThietBiLop(bool Cam, bool ManHinh, string HanhDong, int ChoGiay, bool ChoDiDong = false)
{
    public const int ChoGiayMacDinh = 60;
    public const int ChoGiayToiThieu = 10;
    public const int ChoGiayToiDa = 600;
    /// <summary>Như trước khi có cài đặt: bắt bật cả hai, tắt thì chỉ chặn màn hình học sinh bằng cảnh báo (không cho ra).</summary>
    public static readonly ThietBiLop MacDinh = new(true, true, HanhDongThietBi.CanhBao, ChoGiayMacDinh);

    public bool CoYeuCau() => Cam || ManHinh;
    public bool CanLoai(string loai) => loai == LoaiThietBi.Cam ? Cam : loai == LoaiThietBi.ManHinh && ManHinh;

    /// <summary>(mục 58) Yêu cầu áp cho một học sinh: em vào bằng thiết bị không chia sẻ được màn hình và lớp cho phép → bỏ màn hình.</summary>
    public ThietBiLop Cua(bool diDong) => diDong && ChoDiDong && ManHinh ? this with { ManHinh = false } : this;

    /// <summary>(mục 58) Em vào bằng thiết bị không chia sẻ được màn hình mà lớp bắt chia sẻ màn hình và không cho phép → không vào được.</summary>
    public bool ChanDiDong(bool diDong) => diDong && ManHinh && !ChoDiDong;
}

/// <summary>Cài đặt thiết bị của một lớp (du-lieu/thiet-bi-lop/{lopId:N}.json).</summary>
public sealed record CaiDatThietBiLop(bool Cam, bool ManHinh, string HanhDong, int ChoGiay, DateTime? DoiLuc = null, string? NguoiDoi = null,
    bool ChoDiDong = false)
{
    public static readonly CaiDatThietBiLop MacDinh = new(ThietBiLop.MacDinh.Cam, ThietBiLop.MacDinh.ManHinh,
        ThietBiLop.MacDinh.HanhDong, ThietBiLop.MacDinh.ChoGiay);
    public ThietBiLop TrangThai() => new(Cam, ManHinh, HanhDong, ChoGiay, ChoDiDong);
}

public sealed record YeuCauCaiDatThietBi(bool? Cam, bool? ManHinh, string? HanhDong, int? ChoGiay, bool? ChoDiDong = null);
/// <summary>Học sinh tự báo: <c>thieu</c> = thiết bị bắt buộc đang tắt (rỗng = đã bật lại); <c>hetGio</c> = hết thời gian chờ, xin ra.</summary>
public sealed record YeuCauBaoThietBi(List<string>? Thieu, bool? HetGio);

/// <summary>Một học sinh đang tắt thiết bị bắt buộc. Đọc / sửa khi giữ <see cref="LopDangHoc.Khoa"/>.</summary>
public sealed class ViPhamThietBi(DateTimeOffset tu, IReadOnlyList<string> thieu, string? hoTen)
{
    public DateTimeOffset Tu { get; } = tu;
    /// <summary>
    /// Mốc tính hạn cho ra (<see cref="LuatThietBi.HetLuc"/>): bằng <see cref="Tu"/>, đặt lại về lúc đổi cài đặt khi người dạy chuyển sang
    /// moi-ra / đổi choGiay (em đang tắt sẵn vẫn được đủ choGiay giây, không bị cho ra ngay).
    /// </summary>
    public DateTimeOffset HanTu { get; set; } = tu;
    public IReadOnlyList<string> Thieu { get; set; } = thieu;
    public string? HoTen { get; set; } = hoTen;
    /// <summary>Đang gỡ em ra khỏi lớp (một lần).</summary>
    public bool DangMoiRa { get; set; }
}

/// <summary>
/// Tin <c>thiet-bi</c> gửi người dạy. <c>ketQua</c>: <c>vi-pham</c> (bắt đầu tắt / đổi loại đang tắt), <c>bat-lai</c>, <c>da-roi</c> (em rời lớp,
/// bỏ theo dõi), <c>moi-ra</c> (máy chủ đã cho em ra); (mục 58) <c>di-dong</c> (em vào bằng điện thoại / máy tính bảng, không chia sẻ
/// được màn hình), <c>may-tinh</c> (em vào lại bằng máy chia sẻ được). <c>hetLuc</c>: lúc em bị cho ra nếu không bật lại (chỉ khi hanhDong = moi-ra).
/// </summary>
public sealed record TinThietBi(string DanhTinh, string? HoTen, IReadOnlyList<string> Thieu, DateTime? Tu, DateTime? HetLuc, string KetQua);

/// <summary>(mục 56) Luật thiết bị bắt buộc, hàm thuần.</summary>
public static class LuatThietBi
{
    /// <summary>Mới vào phòng chưa đủ chừng này thì máy chủ chưa xét (trình duyệt đang phát track lúc vào).</summary>
    public static readonly TimeSpan ChoLucVao = TimeSpan.FromSeconds(20);
    /// <summary>Em vừa bị cho ra vì thiết bị mà vào lại: chỉ chờ chừng này (đủ để trình duyệt phát track) rồi xét, thiếu thì gỡ ngay.</summary>
    public static readonly TimeSpan ChoLucVaoLai = TimeSpan.FromSeconds(10);
    /// <summary>
    /// Máy chủ tự cho ra muộn hơn hạn của trình duyệt chừng này: trình duyệt tự xin ra đúng hạn; máy chủ chỉ chặn trình duyệt không làm theo
    /// (quét phòng mỗi LichHoc:ChuKyGiay giây nên thực tế còn muộn thêm tới một chu kỳ).
    /// </summary>
    public static readonly TimeSpan DuPhongMayChu = TimeSpan.FromSeconds(15);
    /// <summary>Mỗi học sinh tối đa một tin chat "bắt đầu tắt" trong chừng này (tin "đã cho ra" luôn gửi).</summary>
    public static readonly TimeSpan BaoChatCach = TimeSpan.FromMinutes(2);

    public static List<string> Thieu(ThietBiLop yc, bool coCam, bool coManHinh)
    {
        var ds = new List<string>();
        if (yc.Cam && !coCam) ds.Add(LoaiThietBi.Cam);
        if (yc.ManHinh && !coManHinh) ds.Add(LoaiThietBi.ManHinh);
        return ds;
    }

    /// <summary>Thiết bị bắt buộc mà người này không phát trên LiveKit (không có track, hoặc track đang tạm tắt).</summary>
    public static List<string> Thieu(ThietBiLop yc, NguoiTrongPhong n) => Thieu(yc, n.DangPhatCam, n.DangPhatManHinh);

    /// <summary>Lọc danh sách học sinh tự báo: chỉ loại hợp lệ, đang bắt buộc, không trùng, theo thứ tự cố định.</summary>
    public static List<string> Loc(ThietBiLop yc, IEnumerable<string?>? bao)
    {
        var co = new HashSet<string>((bao ?? []).OfType<string>());
        return [.. LoaiThietBi.TatCa.Where(x => co.Contains(x) && yc.CanLoai(x))];
    }

    /// <summary>Lúc bị cho ra nếu không bật lại (theo hạn của trình duyệt); chỉ cảnh báo → null.</summary>
    public static DateTimeOffset? HetLuc(ThietBiLop yc, DateTimeOffset tu) =>
        yc.HanhDong == HanhDongThietBi.MoiRa ? tu + TimeSpan.FromSeconds(yc.ChoGiay) : null;

    /// <summary>Máy chủ tự cho ra: hanhDong = moi-ra và đã tắt quá choGiay + <see cref="DuPhongMayChu"/>.</summary>
    public static bool MayChuMoiRa(ThietBiLop yc, DateTimeOffset tu, DateTimeOffset now) =>
        HetLuc(yc, tu) is { } h && now >= h + DuPhongMayChu;

    /// <summary>Áp yêu cầu PUT /thiet-bi lên cài đặt cũ. Sai → 400.</summary>
    public static CaiDatThietBiLop Ap(CaiDatThietBiLop cu, YeuCauCaiDatThietBi? yc, string nguoiDoi, DateTimeOffset now)
    {
        if (yc is null || yc.Cam is null && yc.ManHinh is null && yc.HanhDong is null && yc.ChoGiay is null && yc.ChoDiDong is null)
            throw LoiApi.SaiDuLieu("Thiếu cam, manHinh, hanhDong, choGiay hoặc choDiDong.");
        if (yc.HanhDong is { } h && !HanhDongThietBi.TatCa.Contains(h)) throw LoiApi.SaiDuLieu("hanhDong phải là canh-bao hoặc moi-ra.");
        if (yc.ChoGiay is { } g && g is < ThietBiLop.ChoGiayToiThieu or > ThietBiLop.ChoGiayToiDa)
            throw LoiApi.SaiDuLieu($"Thời gian chờ phải từ {ThietBiLop.ChoGiayToiThieu} tới {ThietBiLop.ChoGiayToiDa} giây.");
        return new CaiDatThietBiLop(yc.Cam ?? cu.Cam, yc.ManHinh ?? cu.ManHinh, yc.HanhDong ?? cu.HanhDong, yc.ChoGiay ?? cu.ChoGiay,
            now.UtcDateTime, nguoiDoi, yc.ChoDiDong ?? cu.ChoDiDong);
    }

    /// <summary>(mục 58) Học sinh vào bằng thiết bị không chia sẻ được màn hình mà lớp không nhận → 403 kèm lời hướng dẫn.</summary>
    public const string LoiDiDong = "Lớp này bắt buộc chia sẻ toàn màn hình, mà điện thoại / máy tính bảng không chia sẻ được màn hình. "
        + "Hãy vào lớp bằng máy tính (Chrome, Edge hoặc Firefox), hoặc nhờ thầy cô bật \"Cho học sinh dùng điện thoại, máy tính bảng\".";

    public static string NoiDungChatDiDong(string hoTen, ThietBiLop yc) =>
        $"{hoTen} vào lớp bằng điện thoại / máy tính bảng nên không chia sẻ màn hình"
        + (yc.ManHinh ? " (lớp đang cho phép)." : ".");

    /// <summary>File cài đặt bị sửa tay sai: hành động lạ → chỉ cảnh báo, thời gian chờ kẹp vào khoảng cho phép.</summary>
    public static CaiDatThietBiLop ChuanHoa(CaiDatThietBiLop c) => c with
    {
        HanhDong = HanhDongThietBi.TatCa.Contains(c.HanhDong) ? c.HanhDong : HanhDongThietBi.CanhBao,
        ChoGiay = Math.Clamp(c.ChoGiay, ThietBiLop.ChoGiayToiThieu, ThietBiLop.ChoGiayToiDa),
    };

    /// <summary>"tắt camera" / "dừng chia sẻ màn hình" / "tắt camera và dừng chia sẻ màn hình".</summary>
    public static string MoTa(IReadOnlyCollection<string> thieu) =>
        string.Join(" và ", LoaiThietBi.TatCa.Where(thieu.Contains).Select(x => x == LoaiThietBi.Cam ? "tắt camera" : "dừng chia sẻ màn hình"));

    public static string NoiDungChatViPham(string hoTen, IReadOnlyCollection<string> thieu, ThietBiLop yc) =>
        $"{hoTen} đã {MoTa(thieu)}." + (yc.HanhDong == HanhDongThietBi.MoiRa
            ? $" Không bật lại trong {yc.ChoGiay} giây thì em sẽ bị cho ra khỏi lớp." : " Đã nhắc em bật lại.");

    public static string NoiDungChatMoiRa(string hoTen, IReadOnlyCollection<string> thieu, ThietBiLop yc) =>
        $"{hoTen} đã bị cho ra khỏi lớp vì {MoTa(thieu)} quá {yc.ChoGiay} giây. Em vào lại được khi bật lại.";
}

/// <summary>
/// Cài đặt thiết bị theo lớp trên đĩa (như cài đặt AI của lớp): chưa có file → <see cref="CaiDatThietBiLop.MacDinh"/>; đọc lỗi → mặc định,
/// không lưu bộ đệm để lần sau đọc lại.
/// </summary>
public sealed class KhoCaiDatThietBi(string thuMuc, TimeProvider gio, ILogger<KhoCaiDatThietBi>? log = null)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    readonly ConcurrentDictionary<Guid, CaiDatThietBiLop> _caiDat = new();
    readonly Lock _ghi = new();

    string FileCaiDat(Guid lopId) => Path.Combine(thuMuc, lopId.ToString("N") + ".json");

    public CaiDatThietBiLop CaiDat(Guid lopId)
    {
        if (_caiDat.TryGetValue(lopId, out var daCo)) return daCo;
        var f = FileCaiDat(lopId);
        try
        {
            if (!File.Exists(f)) return _caiDat.GetOrAdd(lopId, CaiDatThietBiLop.MacDinh);
            var c = JsonSerializer.Deserialize<CaiDatThietBiLop>(File.ReadAllText(f), Json)
                ?? throw new JsonException("Cài đặt thiết bị là null.");
            return _caiDat.GetOrAdd(lopId, LuatThietBi.ChuanHoa(c));
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            log?.LogWarning(e, "Đọc cài đặt thiết bị lớp {Lop} lỗi: tạm dùng mặc định, lần sau đọc lại", lopId);
            return CaiDatThietBiLop.MacDinh;
        }
    }

    /// <summary>Áp yêu cầu (kiểm bằng <see cref="LuatThietBi.Ap"/>), ghi file (tạm rồi đổi tên). Trả cài đặt mới.</summary>
    public CaiDatThietBiLop Dat(Guid lopId, YeuCauCaiDatThietBi? yc, string nguoiDoi)
    {
        lock (_ghi)
        {
            var moi = LuatThietBi.Ap(CaiDat(lopId), yc, nguoiDoi, gio.GetUtcNow());
            var f = FileCaiDat(lopId);
            Directory.CreateDirectory(thuMuc);
            var tam = f + ".tmp";
            File.WriteAllText(tam, JsonSerializer.Serialize(moi, Json));
            File.Move(tam, f, overwrite: true);
            _caiDat[lopId] = moi;
            return moi;
        }
    }
}

/// <summary>
/// (mục 56) Bắt buộc camera / chia sẻ màn hình. Không tin trình duyệt: máy chủ tự thấy học sinh tắt qua danh sách track LiveKit mỗi lần
/// <see cref="DongHoLop"/> quét phòng (<see cref="Quet"/>), học sinh tự báo chỉ để biết sớm hơn (<see cref="NhanBao"/>: báo "đã bật lại" thì
/// hỏi LiveKit cho chắc). Bắt đầu / hết tắt → tin <c>thiet-bi</c> tới người dạy (+ tin chat chỉ người dạy thấy). hanhDong = moi-ra: trình
/// duyệt học sinh tự xin ra đúng hạn (<c>hetGio</c>), máy chủ tự gỡ khỏi mọi phòng của lớp khi quá hạn + <see cref="LuatThietBi.DuPhongMayChu"/>.
/// Cho ra không cấm vào lại: em bật lại thiết bị ở phòng chờ rồi vào như thường; vào lại mà vẫn thiếu (moi-ra) thì bị gỡ ngay sau
/// <see cref="LuatThietBi.ChoLucVaoLai"/> (<see cref="LopDangHoc.RaViThietBi"/>).
/// </summary>
public sealed class GiamSatThietBi(KhoCaiDatThietBi khoCaiDat, KhoTrangThaiLop khoLop, DieuPhoiLop dp, QuanTriPhong qt, TimeProvider gio,
    ILogger<GiamSatThietBi> log, KhoChat? chat = null)
{
    /// <summary>Báo trước cho học sinh rồi đợi chừng này mới gỡ (như mời ra).</summary>
    public TimeSpan ChoTruocKhiGo { get; init; } = TimeSpan.FromSeconds(1);

    public ThietBiLop TrangThai(Guid lopId) => khoCaiDat.CaiDat(lopId).TrangThai();

    /// <summary>
    /// GET /thiet-bi: ai trong lớp cũng xem được cài đặt (phòng chờ cần biết); người dạy thêm danh sách đang vi phạm và (mục 58) học sinh
    /// vào bằng điện thoại / máy tính bảng.
    /// </summary>
    public object Xem(LopTruyCap t, Guid lopId)
    {
        var c = khoCaiDat.CaiDat(lopId);
        if (!t.Nguoi.LaNguoiDay) return c.TrangThai();
        var viPham = new List<TinThietBi>();
        var diDong = new List<object>();
        if (khoLop.Tim(lopId) is { } l)
            lock (l.Khoa)
            {
                viPham.AddRange(l.ViPhamThietBi.Select(kv => Tin(l, kv.Key, kv.Value, "vi-pham")));
                diDong.AddRange(l.DiDong.Select(kv => new { danhTinh = kv.Key, hoTen = kv.Value }));
            }
        return new { c.Cam, c.ManHinh, c.HanhDong, c.ChoGiay, c.ChoDiDong, c.DoiLuc, c.NguoiDoi, viPham, diDong };
    }

    /// <summary>PUT /thiet-bi (người dạy): lưu, cập nhật metadata lớp đang học; vi phạm không còn bắt buộc thì bỏ (báo người dạy).</summary>
    public async Task<object> DatCaiDat(LopTruyCap t, Guid lopId, YeuCauCaiDatThietBi? yc)
    {
        t.ChiNguoiDay();
        var c = khoCaiDat.Dat(lopId, yc, t.Nguoi.HoTen);
        log.LogInformation("Lớp {Lop}: bắt camera {Cam}, bắt màn hình {ManHinh} (cho điện thoại {ChoDiDong}), {HanhDong} sau {ChoGiay} giây ({Nguoi})", lopId, c.Cam,
            c.ManHinh, c.ChoDiDong, c.HanhDong, c.ChoGiay, t.Nguoi.DanhTinh);
        string? canhBao = null;
        if (khoLop.Tim(lopId) is { } l)
        {
            var tb = c.TrangThai();
            var now = gio.GetUtcNow();
            var bo = new List<TinThietBi>();
            var doiHan = new List<TinThietBi>();
            lock (l.Khoa)
            {
                var cu = l.ThietBi;
                // Chuyển sang moi-ra / đổi thời gian chờ: em đang tắt được tính lại đủ choGiay từ bây giờ (hộp xác nhận hứa như vậy).
                var datLaiHan = tb.HanhDong == HanhDongThietBi.MoiRa && (cu.HanhDong != tb.HanhDong || cu.ChoGiay != tb.ChoGiay);
                l.ThietBi = tb;
                if (datLaiHan) l.RaViThietBi.Clear();   // em đã vào lại (hồi chỉ cảnh báo) cũng được đủ choGiay mới
                foreach (var (d, vp) in l.ViPhamThietBi.ToList())
                {
                    if (vp.DangMoiRa) continue;
                    var con = vp.Thieu.Where(tb.Cua(l.DiDong.ContainsKey(d)).CanLoai).ToList();
                    if (con.Count > 0)
                    {
                        vp.Thieu = con;
                        if (datLaiHan) { vp.HanTu = now; doiHan.Add(Tin(l, d, vp, "vi-pham")); }
                        continue;
                    }
                    l.ViPhamThietBi.Remove(d);
                    bo.Add(Tin(l, d, vp, "bat-lai", []));
                }
            }
            try { await dp.PhatTrangThai(l); }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
            {
                log.LogWarning(e, "Phát cài đặt thiết bị lớp {Lop} lỗi", lopId);
                canhBao = "Đã lưu cài đặt nhưng chưa báo được tới học sinh đang trong lớp. Học sinh vào lớp sau sẽ theo cài đặt mới.";
            }
            foreach (var tin in bo.Concat(doiHan)) await BaoNguoiDay(l, tin, []);
        }
        return new { c.Cam, c.ManHinh, c.HanhDong, c.ChoGiay, c.ChoDiDong, c.DoiLuc, c.NguoiDoi, canhBao };
    }

    /// <summary>
    /// POST /thiet-bi/bao (học sinh). Báo đang tắt: tin ngay (bất lợi cho chính em). Báo đã bật lại: hỏi LiveKit, chỉ bỏ vi phạm khi LiveKit cũng
    /// thấy em đang phát đủ. <c>hetGio</c> (hanhDong = moi-ra): cho em ra luôn.
    /// </summary>
    public async Task<object> NhanBao(LopTruyCap t, LopDangHoc l, YeuCauBaoThietBi? yc, CancellationToken ct)
    {
        var d = t.Nguoi.DanhTinh;
        if (!khoLop.ThuTrangThai(d)) throw new LoiApi(429, "Bạn thao tác nhanh quá, đợi vài giây nhé.");
        var now = gio.GetUtcNow();
        ThietBiLop tb;
        lock (l.Khoa) tb = l.ThietBi.Cua(l.DiDong.ContainsKey(d));   // (mục 58) em dùng điện thoại: có thể được miễn màn hình
        var thieu = LuatThietBi.Loc(tb, yc?.Thieu);
        if (thieu.Count == 0)
        {
            bool dangViPham;
            lock (l.Khoa) dangViPham = l.ViPhamThietBi.ContainsKey(d);
            if (!dangViPham) return KetQua(l, d);
            var n = await TimNguoi(l, d, ct);
            var con = n is null ? null : LuatThietBi.Thieu(tb, n);
            TinThietBi? het = null;
            lock (l.Khoa)
                if (con is { Count: 0 } && l.ViPhamThietBi.Remove(d, out var vp))
                    het = Tin(l, d, vp, "bat-lai", []);
            if (het is not null) await BaoNguoiDay(l, het, []);
            return KetQua(l, d);
        }
        var tin = GhiViPham(l, d, t.Nguoi.HoTen, thieu, now);
        if (tin is not null) await BaoViPham(l, tin, tb, []);
        if (yc?.HetGio == true && tb.HanhDong == HanhDongThietBi.MoiRa)
        {
            await MoiRa(l, d, []);
            return new { thieu, tu = (DateTime?)null, hetLuc = (DateTime?)null, roi = true };
        }
        return KetQua(l, d);
    }

    object KetQua(LopDangHoc l, string d)
    {
        lock (l.Khoa)
        {
            if (!l.ViPhamThietBi.TryGetValue(d, out var vp)) return new { thieu = Array.Empty<string>(), tu = (DateTime?)null, hetLuc = (DateTime?)null, roi = false };
            return new { thieu = vp.Thieu.ToArray(), tu = (DateTime?)vp.Tu.UtcDateTime, hetLuc = LuatThietBi.HetLuc(l.ThietBi, vp.HanTu)?.UtcDateTime, roi = false };
        }
    }

    /// <summary>
    /// (mục 58) POST /vao của học sinh: ghi em vào bằng thiết bị không chia sẻ được màn hình (<paramref name="diDong"/>) hay không. Đổi so với
    /// trước thì báo người dạy (tin <c>thiet-bi</c> <c>di-dong</c> / <c>may-tinh</c>; vào bằng điện thoại thêm tin chat chỉ người dạy thấy).
    /// Trình duyệt tự khai: em khai gian chỉ được miễn màn hình khi lớp bật cho phép, và người dạy luôn thấy em được đánh dấu điện thoại.
    /// </summary>
    public async Task GhiDiDong(LopDangHoc l, string d, string? hoTen, bool diDong)
    {
        bool doi;
        ThietBiLop tb;
        lock (l.Khoa)
        {
            tb = l.ThietBi;
            if (diDong) { doi = !l.DiDong.ContainsKey(d); l.DiDong[d] = hoTen; }
            else doi = l.DiDong.Remove(d);
        }
        if (!doi) return;
        var tin = new TinThietBi(d, hoTen, [], null, null, diDong ? "di-dong" : "may-tinh");
        await BaoNguoiDay(l, tin, []);
        if (diDong) await BaoChat(l, d, LuatThietBi.NoiDungChatDiDong(TenHs(hoTen), tb), batBuoc: true, []);
    }

    /// <summary>Bắt đầu (hoặc đổi loại) vi phạm; trả tin cần báo người dạy, null nếu không có gì mới.</summary>
    static TinThietBi? GhiViPham(LopDangHoc l, string d, string? hoTen, List<string> thieu, DateTimeOffset now)
    {
        lock (l.Khoa)
        {
            if (l.ViPhamThietBi.TryGetValue(d, out var vp))
            {
                if (hoTen is not null) vp.HoTen ??= hoTen;
                if (vp.DangMoiRa || vp.Thieu.SequenceEqual(thieu)) return null;
                vp.Thieu = thieu;
            }
            else l.ViPhamThietBi[d] = vp = new ViPhamThietBi(now, thieu, hoTen);
            return Tin(l, d, vp, "vi-pham");
        }
    }

    /// <summary>
    /// Một lần quét phòng (gọi từ <see cref="DongHoLop.QuetPhong"/>): <paramref name="nguoi"/> = phòng → người trong phòng. Gọi khi KHÔNG giữ khoá.
    /// </summary>
    public async Task Quet(LopDangHoc l, IReadOnlyDictionary<string, List<NguoiTrongPhong>> nguoi, DateTimeOffset now)
    {
        var tatCa = nguoi.Values.SelectMany(x => x).ToList();
        var gv = tatCa.Where(n => n.DanhTinh.StartsWith("gv-", StringComparison.Ordinal)).Select(n => n.DanhTinh).Distinct().ToList();
        // Một em có thể đang ở hai phòng một lúc (đang chuyển phòng): lấy chỗ em phát đủ nhất.
        var hs = tatCa.Where(n => n.DanhTinh.StartsWith("hv-", StringComparison.Ordinal)).GroupBy(n => n.DanhTinh)
            .ToDictionary(g => g.Key, g => g.ToList());
        var viPham = new List<TinThietBi>();
        var bao = new List<TinThietBi>();
        var moiRa = new List<string>();
        ThietBiLop tb;
        lock (l.Khoa)
        {
            tb = l.ThietBi;
            foreach (var (d, vp) in l.ViPhamThietBi.ToList())
            {
                if (vp.DangMoiRa || hs.ContainsKey(d) && tb.CoYeuCau()) continue;
                l.ViPhamThietBi.Remove(d);
                bao.Add(Tin(l, d, vp, hs.ContainsKey(d) ? "bat-lai" : "da-roi", []));
            }
            if (tb.CoYeuCau())
                foreach (var (d, ds) in hs)
                {
                    // Mới vào: chưa xét (trừ khi em đang có vi phạm từ trước, vd tự báo). Vừa bị cho ra vì thiết bị: chỉ chờ ngắn.
                    var vaoLai = l.RaViThietBi.ContainsKey(d);
                    var cho = vaoLai ? LuatThietBi.ChoLucVaoLai : LuatThietBi.ChoLucVao;
                    if (!l.ViPhamThietBi.ContainsKey(d) && ds.All(n => n.VaoLuc is { } v && now - v < cho)) continue;
                    var ycHs = tb.Cua(l.DiDong.ContainsKey(d));   // (mục 58)
                    var thieu = ds.Select(n => LuatThietBi.Thieu(ycHs, n)).MinBy(x => x.Count)!;
                    if (thieu.Count == 0)
                    {
                        l.RaViThietBi.Remove(d);
                        if (l.ViPhamThietBi.Remove(d, out var cu)) bao.Add(Tin(l, d, cu, "bat-lai", []));
                        continue;
                    }
                    if (!l.ViPhamThietBi.TryGetValue(d, out var vp))
                    {
                        l.ViPhamThietBi[d] = vp = new ViPhamThietBi(now, thieu, ds.Select(n => n.Ten).FirstOrDefault(x => x is not null));
                        viPham.Add(Tin(l, d, vp, "vi-pham"));
                    }
                    else if (!vp.DangMoiRa && !vp.Thieu.SequenceEqual(thieu))
                    {
                        vp.Thieu = thieu;
                        viPham.Add(Tin(l, d, vp, "vi-pham"));
                    }
                    vp.HoTen ??= ds.Select(n => n.Ten).FirstOrDefault(x => x is not null);
                    // Vào lại mà vẫn chưa bật (hanhDong = moi-ra): gỡ ngay, không cho thêm choGiay (không tin trình duyệt tự bắt bật ở phòng chờ).
                    if (!vp.DangMoiRa && (vaoLai && tb.HanhDong == HanhDongThietBi.MoiRa || LuatThietBi.MayChuMoiRa(tb, vp.HanTu, now))) moiRa.Add(d);
                }
        }
        foreach (var tin in bao) await BaoNguoiDay(l, tin, gv);
        foreach (var tin in viPham) await BaoViPham(l, tin, tb, gv);
        foreach (var d in moiRa)
        {
            log.LogInformation("Lớp {Lop}: cho {DanhTinh} ra khỏi lớp vì tắt thiết bị bắt buộc quá hạn (trình duyệt không tự ra)", l.LopId, d);
            await MoiRa(l, d, gv);
        }
    }

    /// <summary>
    /// Cho em ra khỏi lớp vì tắt thiết bị quá hạn: báo <c>thiet-bi-moi-ra</c> cho em, đợi rồi gỡ khỏi mọi phòng của lớp (không cấm vào lại),
    /// báo người dạy (+ chat). Gọi một lần cho mỗi vi phạm (<see cref="ViPhamThietBi.DangMoiRa"/>).
    /// </summary>
    async Task MoiRa(LopDangHoc l, string d, IEnumerable<string> gvThem)
    {
        ViPhamThietBi? vp;
        List<string> phong;
        ThietBiLop tb;
        lock (l.Khoa)
        {
            if (!l.ViPhamThietBi.TryGetValue(d, out vp) || vp.DangMoiRa) return;
            vp.DangMoiRa = true;
            l.RaViThietBi[d] = gio.GetUtcNow();
            tb = l.ThietBi;
            phong = l.CacPhong();
            if (l.PhongHocVien.TryGetValue(d, out var p)) phong.Add(p);
        }
        var lyDo = $"Bạn đã {LuatThietBi.MoTa([.. vp.Thieu])} quá {tb.ChoGiay} giây nên bị cho ra khỏi lớp.";
        try
        {
            await dp.Gui(l, "thiet-bi-moi-ra", new { thieu = vp.Thieu, lyDo }, [d], CancellationToken.None);
            await Task.Delay(ChoTruocKhiGo, gio);
        }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Báo cho ra (thiết bị) lỗi"); }
        try { await qt.MoiRa(phong, d, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Gỡ {DanhTinh} khỏi lớp lỗi", d); }
        TinThietBi tin;
        lock (l.Khoa)
        {
            tin = Tin(l, d, vp, "moi-ra");
            if (l.ViPhamThietBi.TryGetValue(d, out var hienTai) && ReferenceEquals(hienTai, vp)) l.ViPhamThietBi.Remove(d);
        }
        await BaoNguoiDay(l, tin, gvThem);
        await BaoChat(l, d, LuatThietBi.NoiDungChatMoiRa(TenHs(vp.HoTen), vp.Thieu.ToList(), tb), batBuoc: true, gvThem);
    }

    static string TenHs(string? hoTen) => string.IsNullOrWhiteSpace(hoTen) ? "Học sinh" : hoTen;

    static TinThietBi Tin(LopDangHoc l, string d, ViPhamThietBi vp, string ketQua, IReadOnlyList<string>? thieu = null) =>
        new(d, vp.HoTen, thieu ?? vp.Thieu, vp.Tu.UtcDateTime, ketQua == "vi-pham" ? LuatThietBi.HetLuc(l.ThietBi, vp.HanTu)?.UtcDateTime : null, ketQua);

    async Task BaoViPham(LopDangHoc l, TinThietBi tin, ThietBiLop tb, IEnumerable<string> gvThem)
    {
        await BaoNguoiDay(l, tin, gvThem);
        await BaoChat(l, tin.DanhTinh, LuatThietBi.NoiDungChatViPham(TenHs(tin.HoTen), tin.Thieu.ToList(), tb), batBuoc: false, gvThem);
    }

    static IReadOnlyCollection<string> NguoiDay(LopDangHoc l, IEnumerable<string> gvThem)
    {
        var ds = new HashSet<string>(gvThem);
        lock (l.Khoa) ds.UnionWith(l.NguoiDayDaVao);
        return ds;
    }

    async Task BaoNguoiDay(LopDangHoc l, TinThietBi tin, IEnumerable<string> gvThem)
    {
        var toi = NguoiDay(l, gvThem);
        if (toi.Count == 0) return;
        try { await dp.Gui(l, "thiet-bi", tin, toi, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Gửi thiet-bi lớp {Lop} lỗi", l.LopId); }
    }

    /// <summary>Tin chat chỉ người dạy thấy. Tin "bắt đầu tắt": mỗi em tối đa một tin / <see cref="LuatThietBi.BaoChatCach"/>.</summary>
    async Task BaoChat(LopDangHoc l, string d, string noiDung, bool batBuoc, IEnumerable<string> gvThem)
    {
        if (chat is null) return;
        var now = gio.GetUtcNow();
        lock (l.Khoa)
        {
            if (!batBuoc && l.BaoChatThietBiLuc.TryGetValue(d, out var truoc) && now - truoc < LuatThietBi.BaoChatCach) return;
            l.BaoChatThietBiLuc[d] = now;
        }
        var tin = new TinNhan(Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8)), now.UtcDateTime, LuatChat.NhacThietBi,
            noiDung.Length <= LuatChat.DaiToiDa ? noiDung : noiDung[..LuatChat.DaiToiDa], LuatChat.NguoiDay, null);
        try { if (!chat.Them(l.LopId, tin)) return; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log.LogWarning(e, "Lưu tin chat thiết bị lớp {Lop} lỗi", l.LopId); }
        var toi = LuatChat.NguoiNhan(tin, NguoiDay(l, gvThem)) ?? [];
        if (toi.Count == 0) return;
        try { await dp.Gui(l, "chat", tin, toi, CancellationToken.None); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Gửi chat thiết bị lớp {Lop} lỗi", l.LopId); }
    }

    /// <summary>Người <paramref name="d"/> trong phòng em đang ở (không thấy thì mọi phòng của lớp). LiveKit lỗi / không có → null.</summary>
    async Task<NguoiTrongPhong?> TimNguoi(LopDangHoc l, string d, CancellationToken ct)
    {
        List<string> phong;
        lock (l.Khoa)
        {
            phong = l.CacPhong();
            if (l.PhongHocVien.TryGetValue(d, out var p)) phong.Insert(0, p);
        }
        foreach (var p in phong.Distinct())
        {
            try
            {
                if ((await qt.DanhSachNguoi(p, ct)).FirstOrDefault(n => n.DanhTinh == d) is { } n) return n;
            }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogDebug(e, "Hỏi người trong phòng {Phong} lỗi", p); }
        }
        return null;
    }
}
