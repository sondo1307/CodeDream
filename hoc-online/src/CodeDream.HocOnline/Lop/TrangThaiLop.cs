using System.Collections.Concurrent;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.NhanDien;

namespace CodeDream.HocOnline.Lop;

public static class TenPhong
{
    public static string Chinh(Guid lopId) => $"lop-{lopId:N}";
    public static string Nhom(Guid lopId, int so) => $"lop-{lopId:N}-n{so}";
}

public static class CheDoChat
{
    public const string CaLop = "ca-lop";
    public const string ChiGv = "chi-gv";
    public const string Tat = "tat";
    public static readonly string[] TatCa = [CaLop, ChiGv, Tat];
}

public sealed record NhomLop(int So, string Ten, IReadOnlyList<string> HocVien);
/// <summary>HetLuc: giờ UTC (JSON có đuôi Z), null = không giới hạn.</summary>
public sealed record ChiaNhom(DateTime? HetLuc, IReadOnlyList<NhomLop> Ds);

public sealed record BangTrangThai(bool Hien, bool HocSinhVe);
public sealed record TrinhChieuDto(string DanhTinh, string HoTen);

/// <summary>
/// Phần trạng thái gửi cho trình duyệt (metadata của mọi phòng của lớp, trường trangThai của /vao).
/// (v3) thêm ghiTuDong, buoi, sapKetThuc (UTC Z), bang, trinhChieu (mục 6). (v4) thêm ai {giamSat, lamGame} (mục 28.3).
/// (mục 56) thêm thietBi {cam, manHinh, hanhDong, choGiay}: học sinh phải bật gì, tắt thì làm gì. (mục 58) thietBi thêm choDiDong.
/// </summary>
public sealed record TrangThaiLopDto(bool KhoaMic, string CheDoChat, bool GhiHinh, ChiaNhom? Nhom,
    bool GhiTuDong, BuoiTrangThai? Buoi, DateTime? SapKetThuc, BangTrangThai Bang, TrinhChieuDto? TrinhChieu, AiLop Ai,
    ThietBiLop? ThietBi = null);

/// <summary>
/// Trạng thái một lớp đang học, giữ trong bộ nhớ (khởi động lại máy chủ thì về mặc định).
/// Mọi thao tác đọc/sửa phải giữ <see cref="Khoa"/>.
/// </summary>
public sealed class LopDangHoc(Guid lopId)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public Guid LopId { get; } = lopId;
    public object Khoa { get; } = new();
    /// <summary>Giữ thứ tự khi ghi metadata phòng (hai lần đổi liền nhau không bị đè ngược).</summary>
    public SemaphoreSlim CuaPhat { get; } = new(1, 1);

    public bool KhoaMic { get; set; }
    public string CheDoChat { get; set; } = Lop.CheDoChat.CaLop;
    public string? EgressId { get; set; }
    /// <summary>Đang gọi Egress để bắt đầu ghi (giữ chỗ: yêu cầu thứ hai trả 409, không bắt đầu egress thứ hai).</summary>
    public bool DangBatDauGhi { get; set; }
    public DateTimeOffset? BatDauGhiLuc { get; set; }
    public ChiaNhom? Nhom { get; private set; }
    /// <summary>Tăng mỗi lần bắt đầu / kết thúc chia nhóm (để hẹn giờ cũ không kết thúc nhầm nhóm mới).</summary>
    public int TheHeNhom { get; private set; }

    /// <summary>Học sinh bị mời ra, không được vào lại cho tới khi người dạy cho phép.</summary>
    public HashSet<string> BiMoiRa { get; } = [];
    /// <summary>Phòng của mã truy cập cấp gần nhất cho từng học sinh.</summary>
    public Dictionary<string, string> PhongHocVien { get; } = [];
    /// <summary>Người dạy đã vào lớp (kể cả admin không có tên trong lớp).</summary>
    public HashSet<string> NguoiDayDaVao { get; } = [];
    /// <summary>Phòng nhóm đã dùng (để gửi trạng thái cuối và xoá khi kết thúc).</summary>
    public HashSet<string> PhongNhomDaDung { get; } = [];
    // ----- (v3) -----
    /// <summary>Buổi QLĐT đang diễn ra (mục 12); null = không có buổi → không điểm danh, không tự ghi.</summary>
    public MocBuoi? Buoi
    {
        get => _buoi;
        set { _buoi = value; if (value is not null) BuoiDaCo.Add(value.Id); }
    }
    MocBuoi? _buoi;
    /// <summary>
    /// Các buổi trạng thái lớp này đã từng có làm buổi hiện tại (mục 12.5: lượt chế độ thử ngoài giờ không bị tự kết thúc
    /// theo một buổi nó chưa từng ở trong).
    /// </summary>
    public HashSet<Guid> BuoiDaCo { get; } = [];
    /// <summary>Lúc dựng trạng thái lớp này (null: không rõ). Mục 12.5: chỉ lượt dựng sau D của buổi mới là lượt thử khác buổi đó.</summary>
    public DateTimeOffset? TaoLuc { get; init; }
    /// <summary>Có khi còn ≤ CanhBaoTruocPhut tới lúc tự kết thúc.</summary>
    public DateTimeOffset? SapKetThuc { get; set; }
    /// <summary>Egress đang chạy là do máy chủ tự bật (mục 17).</summary>
    public bool GhiTuDong { get; set; }
    public bool BangHien { get; set; }
    public bool BangHocSinhVe { get; set; }
    /// <summary>Học sinh đang được trình chiếu (mục 16).</summary>
    public TrinhChieuDto? TrinhChieu { get; set; }
    /// <summary>Số lần quét liền nhau không thấy người trình chiếu có màn hình ở phòng chính (2 lần → bỏ trình chiếu).</summary>
    public int TrinhChieuVang { get; set; }
    /// <summary>Học sinh đang ở một phòng của lớp (theo lần quét gần nhất của DongHoLop).</summary>
    public HashSet<string> DangTrongPhong { get; set; } = [];
    /// <summary>Phòng chính có người dạy (theo lần quét gần nhất).</summary>
    public bool CoNguoiDayPhongChinh { get; set; }
    /// <summary>Đã hỏi LiveKit egress đang chạy của phòng chính (nhận lại egress sau khi máy chủ khởi động lại) chưa.</summary>
    public bool DaNhanLaiGhi { get; set; }
    /// <summary>Buổi lúc bắt đầu egress đang chạy (tự ghi sang buổi mới thì ghi file mới).</summary>
    public Guid? GhiBuoiId { get; set; }

    // ----- (v4) Giám sát AI -----
    /// <summary>Cài đặt AI của lớp gửi trong metadata (toàn cục tắt → luôn tắt).</summary>
    public AiLop Ai { get; set; } = AiLop.Tat;
    /// <summary>Trạng thái AI từng học sinh (dòng thời gian, ảnh gần nhất): mất khi kết thúc lớp / tắt giám sát.</summary>
    public TrangThaiAiLop GiamSatAi { get; set; } = new();

    // ----- (mục 56) Bắt buộc camera / chia sẻ màn hình -----
    /// <summary>Cài đặt thiết bị của lớp gửi trong metadata (theo file cài đặt lớp lúc dựng trạng thái, đổi bằng PUT /thiet-bi).</summary>
    public ThietBiLop ThietBi { get; set; } = ThietBiLop.MacDinh;
    /// <summary>Học sinh đang tắt thiết bị bắt buộc (máy chủ thấy qua LiveKit hoặc học sinh tự báo): danh tính → vi phạm.</summary>
    public Dictionary<string, ViPhamThietBi> ViPhamThietBi { get; } = [];
    /// <summary>Lần gần nhất báo vào chat người dạy theo học sinh (không báo dồn khi em bật / tắt liên tục).</summary>
    public Dictionary<string, DateTimeOffset> BaoChatThietBiLuc { get; } = [];
    /// <summary>
    /// Học sinh đã bị cho ra vì tắt thiết bị: danh tính → lúc cho ra. Bỏ khi máy chủ thấy em phát đủ. Còn trong đây mà vào lại vẫn thiếu
    /// (hanhDong = moi-ra) thì bị gỡ ngay sau <see cref="LuatThietBi.ChoLucVaoLai"/>, không được thêm choGiay.
    /// </summary>
    public Dictionary<string, DateTimeOffset> RaViThietBi { get; } = [];
    /// <summary>
    /// (mục 58) Học sinh vào lần gần nhất bằng thiết bị không chia sẻ được màn hình (điện thoại / máy tính bảng, trình duyệt tự khai ở
    /// POST /vao): danh tính → họ tên. Lớp bật <see cref="ThietBiLop.ChoDiDong"/> thì em được miễn chia sẻ màn hình.
    /// </summary>
    public Dictionary<string, string?> DiDong { get; } = [];

    /// <summary>Ảnh kiểm tra đang chờ: học sinh → mã yc của lệnh kiem-tra gần nhất, hạn, loại ảnh chưa gửi.</summary>
    readonly Dictionary<string, (string Yc, DateTimeOffset HetLuc, HashSet<string> ConLoai)> _choAnh = [];

    public string PhongChinh => TenPhong.Chinh(LopId);

    public TrangThaiLopDto AnhChup() => new(KhoaMic, CheDoChat, EgressId is not null, Nhom,
        EgressId is not null && GhiTuDong, Buoi is { } b ? TinhLich.TrangThai(b) : null, SapKetThuc?.UtcDateTime,
        new BangTrangThai(BangHien, BangHocSinhVe), TrinhChieu, Ai, ThietBi);
    public string Metadata() => JsonSerializer.Serialize(AnhChup(), Json);

    /// <summary>Phòng chính + phòng nhóm đang chia.</summary>
    public List<string> CacPhong() => [PhongChinh, .. (Nhom?.Ds ?? []).Select(n => TenPhong.Nhom(LopId, n.So))];

    /// <summary>Học sinh phải ở phòng nào theo nhóm đang chia.</summary>
    public (string Phong, int? NhomSo) PhongCuaHocSinh(string danhTinh) =>
        Nhom?.Ds.FirstOrDefault(n => n.HocVien.Contains(danhTinh)) is { } n
            ? (TenPhong.Nhom(LopId, n.So), n.So) : (PhongChinh, null);

    public void DatNhom(ChiaNhom? nhom)
    {
        Nhom = nhom;
        TheHeNhom++;
        foreach (var n in nhom?.Ds ?? []) PhongNhomDaDung.Add(TenPhong.Nhom(LopId, n.So));
    }

    /// <summary>Lệnh kiem-tra: mỗi học sinh được gửi một ảnh (hoặc một báo lỗi) cho mỗi loại, trước <paramref name="hetLuc"/>.</summary>
    public void HenAnh(IEnumerable<string> hocSinh, string yc, DateTimeOffset hetLuc)
    {
        foreach (var d in hocSinh) _choAnh[d] = (yc, hetLuc, [.. AnhKiemTra.CacLoai]);
    }

    /// <summary>Nhận một ảnh / báo lỗi đang chờ (dùng mất chỗ). false: không có lệnh, sai mã, hết hạn hoặc đã gửi loại này.</summary>
    public bool NhanAnh(string danhTinh, string? yc, string loai, DateTimeOffset now)
    {
        if (!_choAnh.TryGetValue(danhTinh, out var c) || c.Yc != yc) return false;
        if (now > c.HetLuc) { _choAnh.Remove(danhTinh); return false; }
        return c.ConLoai.Remove(loai);
    }

    /// <summary>Trả lại chỗ khi lưu ảnh lỗi (để học sinh còn báo lỗi được qua /anh-loi).</summary>
    public void TraLaiAnh(string danhTinh, string yc, string loai)
    {
        if (_choAnh.TryGetValue(danhTinh, out var c) && c.Yc == yc) c.ConLoai.Add(loai);
    }

    /// <summary>Học sinh đang ở phòng khác phòng phải ở (cần gửi chuyen-phong), theo phòng hiện tại.</summary>
    public Dictionary<string, List<string>> CanChuyenPhong() =>
        PhongHocVien.Where(kv => PhongCuaHocSinh(kv.Key).Phong != kv.Value)
            .GroupBy(kv => kv.Value).ToDictionary(g => g.Key, g => g.Select(kv => kv.Key).ToList());
}

/// <param name="khiTao">(v4) Chạy khi dựng trạng thái lớp mới (đặt <see cref="LopDangHoc.Ai"/> theo cài đặt lớp).</param>
public sealed class KhoTrangThaiLop(TimeProvider gio, Action<LopDangHoc>? khiTao = null)
{
    /// <summary>Lớp vừa kết thúc: học sinh không vào lại được (410) cho tới khi người dạy mở lại (/vao), tối đa chừng này.</summary>
    public static readonly TimeSpan GiuKetThuc = TimeSpan.FromHours(6);

    readonly ConcurrentDictionary<Guid, LopDangHoc> _lop = new();
    /// <summary>Lớp đã kết thúc → hết hạn dấu (v3: có buổi thì tới lúc tự kết thúc D của buổi, không thì 6 giờ).</summary>
    readonly ConcurrentDictionary<Guid, DateTimeOffset> _ketThucLuc = new();
    /// <summary>Học sinh báo trạng thái (tab, tay): tối đa 20 lần / 10 giây / người.</summary>
    readonly GioiHanTanSuat _trangThai = new(gio, 20, TimeSpan.FromSeconds(10));

    /// <summary>Trạng thái lớp (tạo mới nếu chưa có). Học sinh dùng <see cref="LayChoHocSinh"/>.</summary>
    public LopDangHoc Lay(Guid lopId) => _lop.GetOrAdd(lopId, id =>
    {
        var l = new LopDangHoc(id) { TaoLuc = gio.GetUtcNow() };
        khiTao?.Invoke(l);
        return l;
    });
    public LopDangHoc? Tim(Guid lopId) => _lop.TryGetValue(lopId, out var l) ? l : null;

    /// <summary>Như <see cref="Lay"/>, nhưng lớp vừa kết thúc (người dạy chưa mở lại) thì 410, không dựng lại trạng thái.</summary>
    public LopDangHoc LayChoHocSinh(Guid lopId)
    {
        if (DaKetThuc(lopId)) throw new LoiApi(410, "Lớp học đã kết thúc.");
        return Lay(lopId);
    }

    /// <summary>Lớp đang có dấu "đã kết thúc" (người dạy chưa mở lại).</summary>
    public bool DaKetThuc(Guid lopId)
    {
        if (!_ketThucLuc.TryGetValue(lopId, out var hetHan)) return false;
        if (gio.GetUtcNow() < hetHan) return true;
        _ketThucLuc.TryRemove(lopId, out _);
        return false;
    }

    /// <summary>Mọi lớp đang có trạng thái trong bộ nhớ.</summary>
    public List<LopDangHoc> TatCa() => [.. _lop.Values];

    /// <summary>(v3) Đặt dấu "đã kết thúc" tới <paramref name="hetHan"/> (nạp lại từ file buổi khi khởi động).</summary>
    public void DanhDauKetThuc(Guid lopId, DateTimeOffset hetHan) => _ketThucLuc[lopId] = hetHan;

    /// <summary>Người dạy vào lớp: bỏ dấu "đã kết thúc".</summary>
    public void MoLai(Guid lopId) => _ketThucLuc.TryRemove(lopId, out _);

    /// <summary>Xoá trạng thái lớp và đánh dấu "đã kết thúc" tới <paramref name="hetHan"/> (mặc định 6 giờ).</summary>
    public void Xoa(Guid lopId, DateTimeOffset? hetHan = null)
    {
        _ketThucLuc[lopId] = hetHan ?? gio.GetUtcNow() + GiuKetThuc;
        _lop.TryRemove(lopId, out _);
    }

    public bool ThuTrangThai(string danhTinh) => _trangThai.Thu(danhTinh);
}
