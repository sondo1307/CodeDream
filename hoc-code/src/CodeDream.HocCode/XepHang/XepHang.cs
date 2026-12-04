using System.Globalization;
using System.Text.Json;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.XepHang;

/// <summary>
/// Lớp thầy cô tắt bảng xếp hạng với học sinh: một file JSON (du-lieu/xep-hang-an.json) chứa id các lớp đang ẩn.
/// Ghi ra file tạm rồi đổi tên (ADR 0003). Thầy cô vẫn xem được bảng của lớp đang ẩn.
/// </summary>
public sealed class AnXepHangStore
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    readonly string? _file;
    readonly HashSet<Guid> _an;
    readonly Lock _khoa = new();

    /// <param name="file">null = chỉ giữ trong bộ nhớ (dùng cho test).</param>
    public AnXepHangStore(string? file)
    {
        _file = file;
        _an = [];
        if (file is null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
        if (!File.Exists(file)) return;
        try { _an = JsonSerializer.Deserialize<HashSet<Guid>>(File.ReadAllText(file), Json) ?? []; }
        catch (JsonException) { File.Move(file, $"{file}.hong-{DateTime.UtcNow:yyyyMMddHHmmss}", overwrite: true); }
    }

    public bool An(Guid lopId)
    {
        lock (_khoa) return _an.Contains(lopId);
    }

    public void Dat(Guid lopId, bool an)
    {
        lock (_khoa)
        {
            var moi = new HashSet<Guid>(_an);
            if (!(an ? moi.Add(lopId) : moi.Remove(lopId))) return;
            if (_file is not null)
            {
                var tam = _file + ".tmp";
                File.WriteAllText(tam, JsonSerializer.Serialize(moi.Order(), Json));
                File.Move(tam, _file, overwrite: true);
            }
            if (an) _an.Add(lopId); else _an.Remove(lopId);
        }
    }
}

/// <summary>Một dòng bảng xếp hạng. <see cref="Hang"/> null: chưa có điểm (0 bài) nên chưa xếp hạng.
/// <see cref="DatLuc"/>: lúc đạt số điểm hiện tại (lần đúng đầu tiên muộn nhất trong các bài được tính), để phân hạng khi hoà.</summary>
public sealed record DongXepHang(int? Hang, Guid UserId, string HoTen, string TenGon, int Diem, DateTimeOffset? DatLuc);

/// <summary>Dòng học sinh thấy: không có mã tài khoản, chỉ tên rút gọn.</summary>
public sealed record DongXepHangHocSinh(int? Hang, string Ten, int Diem, bool LaToi);

/// <param name="Top">Tối đa 10 hạng đầu (chỉ em có điểm).</param>
/// <param name="Toi">Dòng của chính em (kể cả khi ngoài top 10 hoặc chưa có điểm).</param>
public sealed record BangHocSinh(IReadOnlyList<DongXepHangHocSinh> Top, DongXepHangHocSinh? Toi, int SoHocSinh);

public sealed record XepHangChoHocSinh(Guid LopId, string Ten, bool An, string Tuan, BangHocSinh? TuanNay, BangHocSinh? Tong);

/// <param name="SoHuyHieu">Số huy hiệu đã đạt của từng em (user id → số).</param>
public sealed record XepHangChoThayCo(Guid LopId, string Ten, bool An, string Tuan, IReadOnlyList<DongXepHang> TuanNay,
    IReadOnlyList<DongXepHang> Tong, IReadOnlyDictionary<Guid, int> SoHuyHieu);

public sealed record LopXepHang(Guid Id, string Ten, string? MaLop, bool An);

/// <summary>
/// Tính bảng xếp hạng một lớp: chỉ bài thuộc chương khoá học của lớp (giống tiến độ lớp), điểm = số bài đúng.
/// "Tổng": mọi bài đúng; "Tuần này": bài có lần đúng đầu tiên rơi vào tuần hiện tại (thứ Hai → Chủ nhật, giờ Việt Nam),
/// để em mới vào lớp cũng có cơ hội đứng đầu. Hoà điểm: ai đạt số điểm đó trước xếp trên; trùng cả lúc đạt thì cùng hạng.
/// </summary>
public static class XepHangTinh
{
    public const int SoTop = 10;

    /// <summary>Lần đúng đầu tiên của từng bài (chỉ bài <paramref name="cuaLop"/>).</summary>
    public static Dictionary<string, DateTimeOffset> DungDau(IEnumerable<BaiNop> ds, Func<string, bool> cuaLop) =>
        ds.Where(n => n.Loai == "AC" && cuaLop(n.BaiId)).GroupBy(n => n.BaiId).ToDictionary(g => g.Key, g => g.Min(n => n.Luc));

    /// <summary>Điểm và lúc đạt điểm: số bài có lần đúng đầu tiên từ <paramref name="tu"/> (null = mọi lúc).</summary>
    public static (int Diem, DateTimeOffset? DatLuc) Diem(Dictionary<string, DateTimeOffset> dungDau, DateTimeOffset? tu)
    {
        var luc = dungDau.Values.Where(l => tu is null || l >= tu).ToList();
        return (luc.Count, luc.Count == 0 ? null : luc.Max());
    }

    /// <summary>Sắp xếp và đánh hạng (kiểu thi đấu 1, 2, 2, 4). Em 0 điểm đứng cuối theo tên, không có hạng.</summary>
    public static List<DongXepHang> Xep(IEnumerable<(Guid UserId, string HoTen, int Diem, DateTimeOffset? DatLuc)> hs)
    {
        var vi = StringComparer.Create(new CultureInfo("vi-VN"), false);
        var ds = hs.ToList();
        var tenGon = TenRutGon(ds.Select(h => h.HoTen).ToList());
        var sx = ds.Select((h, i) => (h, Gon: tenGon[i]))
            .OrderByDescending(x => x.h.Diem).ThenBy(x => x.h.Diem > 0 ? x.h.DatLuc : null)
            .ThenBy(x => TenGoi(x.h.HoTen), vi).ThenBy(x => x.h.HoTen, vi).ThenBy(x => x.h.UserId).ToList();
        var kq = new List<DongXepHang>();
        for (var i = 0; i < sx.Count; i++)
        {
            var (h, gon) = sx[i];
            int? hang = h.Diem <= 0 ? null
                : i > 0 && kq[i - 1].Diem == h.Diem && kq[i - 1].DatLuc == h.DatLuc ? kq[i - 1].Hang : i + 1;
            kq.Add(new DongXepHang(hang, h.UserId, h.HoTen, gon, h.Diem, h.DatLuc));
        }
        return kq;
    }

    /// <summary>Bảng học sinh thấy: top 10 (theo hạng) và dòng của em.</summary>
    public static BangHocSinh ChoHocSinh(IReadOnlyList<DongXepHang> bang, Guid toi)
    {
        DongXepHangHocSinh Doi(DongXepHang d) => new(d.Hang, d.TenGon, d.Diem, d.UserId == toi);
        return new BangHocSinh(bang.Where(d => d.Hang is <= SoTop).Select(Doi).ToList(),
            bang.FirstOrDefault(d => d.UserId == toi) is { } t ? Doi(t) : null, bang.Count);
    }

    static string[] Tu(string hoTen) => (hoTen ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    static string TenGoi(string hoTen) => Tu(hoTen) is { Length: > 0 } t ? t[^1] : "";
    static string ChuDau(string tu) => tu.Length == 0 ? "" : char.ToUpper(tu[0], new CultureInfo("vi-VN")) + ".";

    /// <summary>
    /// Tên hiển thị rút gọn để bảo vệ trẻ: tên gọi + chữ cái đầu của họ ("Nguyễn Văn An" → "An N."). Trùng trong lớp thì thêm
    /// chữ cái đầu tên đệm ("An N.V."); vẫn trùng thì đánh số ("An N.V. (2)").
    /// </summary>
    public static List<string> TenRutGon(IReadOnlyList<string> hoTen)
    {
        static string Muc1(string ht) => Tu(ht) is { Length: > 1 } t ? $"{t[^1]} {ChuDau(t[0])}" : Tu(ht).FirstOrDefault() ?? "?";
        static string Muc2(string ht) => Tu(ht) is { Length: > 2 } t ? $"{t[^1]} {string.Concat(t[..^1].Select(ChuDau))}" : Muc1(ht);
        var kq = hoTen.Select(Muc1).ToList();
        var trung = kq.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        for (var i = 0; i < kq.Count; i++) if (trung.Contains(kq[i])) kq[i] = Muc2(hoTen[i]);
        foreach (var g in kq.Select((t, i) => (t, i)).GroupBy(x => x.t).Where(g => g.Count() > 1))
        {
            var so = 1;
            foreach (var (t, i) in g.Skip(1)) kq[i] = $"{t} ({++so})";
        }
        return kq;
    }
}

/// <summary>
/// Bảng xếp hạng theo lớp QLĐT và quyền xem: học sinh chỉ lớp mình đang học (QLĐT /hoc-sinh), thầy cô lớp mình phụ trách
/// (LopCuaNguoiDayAsync), quản trị mọi lớp (kể cả lớp đã kết thúc). Danh sách học viên của lớp lấy từ danh sách lớp của
/// người dạy lớp đó (QLĐT chưa có API lấy học viên theo lớp cho học sinh), có bộ nhớ đệm 2 phút của QldtClient.
/// </summary>
public sealed class XepHangDichVu(IQldtClient qldt, BaiNopStore nop, AnXepHangStore an, BaiHocStore? baiHoc = null,
    HuyHieuDichVu? huyHieu = null, TimeProvider? gio = null)
{
    public const string LoiKhongHocLop = "Em không học lớp này.";
    public const string LoiDaAn = "Thầy cô đang tắt bảng xếp hạng của lớp này.";

    readonly TimeProvider _gio = gio ?? TimeProvider.System;

    /// <summary>Thứ Hai đầu tuần hiện tại (giờ Việt Nam) và lúc 0 giờ ngày đó.</summary>
    (string Chu, DateTimeOffset Luc) TuanNay()
    {
        var thuHai = TienDoTuanTichHop.ThuHai(TienDoTuanTichHop.NgayVn(_gio.GetUtcNow()));
        var luc = new DateTimeOffset(thuHai.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7));
        return (thuHai.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), luc);
    }

    HashSet<string>? MucCua(LopQldt lop) => baiHoc is null ? null : QuyenMuc.MoRongNhom(lop.MucHocCode, baiHoc);

    (List<DongXepHang> TuanNay, List<DongXepHang> Tong) Tinh(LopQldt lop, DateTimeOffset tuTuan)
    {
        var muc = MucCua(lop);
        bool CuaLop(string baiId) => muc is null || baiHoc is null || QuyenMuc.DuocHoc(muc, baiHoc.Lay(baiId)?.Chuong);
        // Em chưa có tài khoản web học code thì không có bài nộp: không đưa vào bảng.
        var hs = (lop.HocVien ?? []).Where(h => h.UserId is not null).DistinctBy(h => h.UserId)
            .Select(h => (h, DungDau: XepHangTinh.DungDau(nop.TatCa(h.UserId!.Value), CuaLop))).ToList();
        var tuan = XepHangTinh.Xep(hs.Select(x =>
        {
            var (d, l) = XepHangTinh.Diem(x.DungDau, tuTuan);
            return (x.h.UserId!.Value, x.h.HoTen, d, l);
        }));
        var tong = XepHangTinh.Xep(hs.Select(x =>
        {
            var (d, l) = XepHangTinh.Diem(x.DungDau, null);
            return (x.h.UserId!.Value, x.h.HoTen, d, l);
        }));
        return (tuan, tong);
    }

    // ---------- Học sinh ----------

    /// <summary>Các lớp em đang học (để chọn khi học nhiều lớp).</summary>
    public async Task<IReadOnlyList<LopXepHang>> LopCuaHocSinhAsync(NguoiDungHienTai nd, CancellationToken ct = default)
    {
        if (!nd.LaHocSinh) throw new LoiHoiDap("Mục này dành cho học sinh.", 403);
        var hs = await qldt.HocSinhAsync(nd.UserId, ct);
        return hs.Lop.Select(l => new LopXepHang(l.Id, l.Ten, l.MaLop, an.An(l.Id))).ToList();
    }

    public async Task<XepHangChoHocSinh> CuaHocSinhAsync(NguoiDungHienTai nd, Guid lopId, CancellationToken ct = default)
    {
        if (!nd.LaHocSinh) throw new LoiHoiDap("Mục này dành cho học sinh.", 403);
        var hs = await qldt.HocSinhAsync(nd.UserId, ct);
        var lopTom = hs.Lop.FirstOrDefault(l => l.Id == lopId) ?? throw new LoiHoiDap(LoiKhongHocLop, 403);
        var (tuanChu, tuanLuc) = TuanNay();
        if (an.An(lopId)) return new XepHangChoHocSinh(lopId, lopTom.Ten, true, tuanChu, null, null);
        var lop = await LopDayDuAsync(lopTom, ct);
        if (!(lop.HocVien ?? []).Any(h => h.UserId == nd.UserId)) throw new LoiHoiDap(LoiKhongHocLop, 403);
        var (tuan, tong) = Tinh(lop, tuanLuc);
        return new XepHangChoHocSinh(lopId, lop.Ten, false, tuanChu,
            XepHangTinh.ChoHocSinh(tuan, nd.UserId), XepHangTinh.ChoHocSinh(tong, nd.UserId));
    }

    /// <summary>Lớp kèm học viên và chương của khoá: hỏi lần lượt người dạy của lớp (giáo viên, trợ giảng, quản lý).</summary>
    async Task<LopQldt> LopDayDuAsync(LopQldt lopTom, CancellationToken ct)
    {
        foreach (var id in lopTom.NguoiDay.Distinct())
        {
            List<LopQldt> ds;
            try { ds = await qldt.LopCuaNguoiDayAsync(id, ct: ct); }
            catch (QldtException e) when (e.Status == 404) { continue; }   // tài khoản người dạy đã bị xoá
            if (ds.FirstOrDefault(l => l.Id == lopTom.Id) is { } lop) return lop;
        }
        throw new LoiHoiDap("Lớp này chưa có thầy cô phụ trách trên QLĐT nên chưa có bảng xếp hạng.", 404);
    }

    // ---------- Thầy cô, quản trị ----------

    /// <summary>Giống tiến độ lớp: thầy cô chỉ lớp mình phụ trách còn mở; quản trị mọi lớp, kể cả lớp đã kết thúc.</summary>
    async Task<LopQldt> LopDuocXemAsync(NguoiDungHienTai nd, Guid lopId, CancellationToken ct)
    {
        if (!nd.LaNguoiDay) throw new LoiHoiDap("Chỉ thầy cô mới dùng được trang này.", 403);
        var ds = await qldt.LopXemDuocAsync(nd, caKetThuc: true, ct: ct);
        return ds.FirstOrDefault(l => l.Id == lopId)
            ?? throw (nd.VaiTro == VaiTroHocCode.QuanTri
                ? new LoiHoiDap("Không tìm thấy lớp này trên QLĐT.", 404)
                : new LoiHoiDap("Bạn không phụ trách lớp này (hoặc lớp đã kết thúc).", 403));
    }

    public async Task<XepHangChoThayCo> CuaThayCoAsync(NguoiDungHienTai nd, Guid lopId, CancellationToken ct = default)
    {
        var lop = await LopDuocXemAsync(nd, lopId, ct);
        var (tuanChu, tuanLuc) = TuanNay();
        var (tuan, tong) = Tinh(lop, tuanLuc);
        var muc = MucCua(lop);
        var soHuyHieu = huyHieu is null ? new Dictionary<Guid, int>()
            : tong.ToDictionary(d => d.UserId, d => huyHieu.Xem(d.UserId, muc, ghiNhan: false).Count(h => h.Dat));
        return new XepHangChoThayCo(lop.Id, lop.Ten, an.An(lop.Id), tuanChu, tuan, tong, soHuyHieu);
    }

    public async Task<object> DatAnAsync(NguoiDungHienTai nd, Guid lopId, bool anDi, CancellationToken ct = default)
    {
        var lop = await LopDuocXemAsync(nd, lopId, ct);
        an.Dat(lop.Id, anDi);
        return new { lopId = lop.Id, an = anDi };
    }

    /// <summary>Huy hiệu của một em trong lớp (không đánh dấu đã báo: em vẫn nhận thông báo khi tự xem).</summary>
    public async Task<IReadOnlyList<HuyHieu>> HuyHieuHocVienAsync(NguoiDungHienTai nd, Guid lopId, Guid userId, CancellationToken ct = default)
    {
        var lop = await LopDuocXemAsync(nd, lopId, ct);
        if (!(lop.HocVien ?? []).Any(h => h.UserId == userId)) throw new LoiHoiDap("Học viên này không ở trong lớp.", 403);
        if (huyHieu is null) return [];
        return huyHieu.Xem(userId, MucCua(lop), ghiNhan: false);
    }
}
