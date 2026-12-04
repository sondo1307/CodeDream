using System.Runtime.ExceptionServices;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

/// <summary>Người đang gọi API và lớp (đã kiểm: lớp của người này, lớp online).</summary>
public sealed record LopTruyCap(NguoiDung Nguoi, LopQldt Lop)
{
    public void ChiNguoiDay() { if (!Nguoi.LaNguoiDay) throw LoiApi.KhongCoQuyen("Chỉ người dạy làm được việc này."); }
    public void ChiHocSinh() { if (!Nguoi.LaHocSinh) throw LoiApi.KhongCoQuyen("Chỉ học sinh làm được việc này."); }

    /// <summary>
    /// Mọi API của học sinh: phải là học sinh, lớp chưa kết thúc (410, không dựng lại trạng thái lớp),
    /// không bị mời ra (403). Trả trạng thái lớp.
    /// </summary>
    public LopDangHoc HocSinhDangHoc(KhoTrangThaiLop kho)
    {
        ChiHocSinh();
        var l = kho.LayChoHocSinh(Lop.Id);
        KhongBiMoiRa(l);
        return l;
    }

    /// <summary>Học sinh đang bị mời ra → 403 (người dạy thì luôn qua).</summary>
    public void KhongBiMoiRa(LopDangHoc l)
    {
        if (!Nguoi.LaHocSinh) return;
        lock (l.Khoa)
            if (l.BiMoiRa.Contains(Nguoi.DanhTinh))
                throw LoiApi.KhongCoQuyen("Giáo viên đã mời bạn ra khỏi lớp. Nhờ giáo viên cho vào lại nhé.");
    }

    /// <summary>
    /// (A4) Người dạy thay chỉ điều khiển lớp trong buổi mình dạy thay (<c>day_thay_buoi</c>); buổi khác của lớp → 403.
    /// QLĐT cũ không gửi danh sách buổi thì như trước (cả lớp). Chế độ thử, lúc không có buổi nào đang diễn ra: người có buổi dạy thay
    /// trong lớp vẫn vào / điều khiển được (như người dạy chính, mục 12.5).
    /// </summary>
    public void DungBuoiDayThay(MocBuoi? buoi, bool cheDoThu = false)
    {
        if (!Nguoi.LaNguoiDay || !Lop.DayThay || Nguoi.VaiTro == VaiTro.QuanTri || Lop.DayThayBuoi is null) return;
        if (buoi is not null && Lop.DayThayBuoi.Contains(buoi.Id)) return;
        if (buoi is null && cheDoThu && Lop.DayThayBuoi.Count > 0) return;
        throw LoiApi.KhongCoQuyen(buoi is null
            ? "Chưa tới buổi bạn dạy thay. Lớp mở cho bạn từ 15 phút trước giờ bắt đầu buổi đó."
            : "Bạn dạy thay buổi khác của lớp này, chưa điều khiển được buổi học lúc này.");
    }

    public void DungBuoiDayThay(LopDangHoc? l, bool cheDoThu = false)
    {
        MocBuoi? b = null;
        if (l is not null) lock (l.Khoa) b = l.Buoi;
        DungBuoiDayThay(b, cheDoThu);
    }

    /// <summary>Danh tính → học viên (theo danh sách lớp QLĐT trả cho người dạy; học sinh không có danh sách này).</summary>
    public Dictionary<string, HocVienQldt> HocVien() =>
        (Lop.HocVien ?? []).GroupBy(h => NguoiDung.DanhTinhHocSinh(h.Id)).ToDictionary(g => g.Key, g => g.First());
}

/// <summary>Kiểm quyền vào lớp theo danh sách lớp QLĐT trả cho từng người (mục 2 của thiết kế).</summary>
public sealed class QuyenLop(IQldtClient qldt)
{
    public async Task<List<LopQldt>> LopCuaToi(NguoiDung nd, CancellationToken ct) =>
        nd.LaHocSinh ? (await qldt.HocSinhAsync(nd.UserId, ct: ct)).Lop : await qldt.LopCuaNguoiDayAsync(nd.UserId, ct: ct);

    public async Task<LopTruyCap> KiemTra(HttpContext ctx, Guid lopId)
    {
        var nd = NguoiDung.Tu(ctx.User) ?? throw new LoiApi(401, "Bạn cần đăng nhập trước.");
        return new LopTruyCap(nd, Chon(await LopCuaToi(nd, ctx.RequestAborted), lopId));
    }

    /// <summary>Lớp không có trong danh sách của mình → 404; lớp học tại trung tâm (không online) → 403.</summary>
    public static LopQldt Chon(IEnumerable<LopQldt> lopCuaToi, Guid lopId)
    {
        var lop = lopCuaToi.FirstOrDefault(l => l.Id == lopId)
            ?? throw LoiApi.KhongThay("Không có lớp này, hoặc bạn không thuộc lớp này.");
        if (!lop.LaOnline) throw LoiApi.KhongCoQuyen("Lớp này học tại trung tâm, không học online.");
        return lop;
    }
}

/// <summary>Đẩy trạng thái lớp và dữ liệu xuống các phòng LiveKit của lớp; điều phối chia nhóm, kết thúc lớp.</summary>
public sealed class DieuPhoiLop(QuanTriPhong qt, KhoTrangThaiLop kho, KhoGhiHinh ghi, TimeProvider gio, ILogger<DieuPhoiLop> log)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    /// <summary>Kết thúc chia nhóm xong thì đợi chừng này mới xoá phòng nhóm (để học sinh kịp chuyển phòng).</summary>
    static readonly TimeSpan HoanXoaPhongNhom = TimeSpan.FromSeconds(30);

    /// <summary>Tạo phòng (nếu chưa có) và bảo đảm metadata phòng là trạng thái lớp hiện tại.</summary>
    public async Task DamBaoPhong(LopDangHoc l, string phong, CancellationToken ct)
    {
        await l.CuaPhat.WaitAsync(ct);
        try
        {
            string meta;
            lock (l.Khoa) meta = l.Metadata();
            var cu = await qt.TaoPhong(phong, meta, ct);
            if (cu != meta) await qt.DatThongTinPhong(phong, meta, ct);
        }
        finally { l.CuaPhat.Release(); }
    }

    /// <summary>Ghi trạng thái lớp vào metadata mọi phòng của lớp (+ <paramref name="themPhong"/>). Phòng chưa có thì bỏ qua.</summary>
    public async Task PhatTrangThai(LopDangHoc l, IEnumerable<string>? themPhong = null)
    {
        await l.CuaPhat.WaitAsync();
        try
        {
            string meta;
            List<string> phong;
            lock (l.Khoa)
            {
                meta = l.Metadata();
                phong = [.. l.CacPhong().Concat(themPhong ?? []).Distinct()];
            }
            await Task.WhenAll(phong.Select(p => qt.DatThongTinPhong(p, meta, CancellationToken.None)));
        }
        finally { l.CuaPhat.Release(); }
    }

    /// <summary>
    /// Khoá mic cả lớp do máy chủ LiveKit thi hành, không dựa vào trình duyệt học sinh: lớp đang khoá thì mọi học sinh
    /// (mọi phòng của lớp) mất quyền phát mic (LiveKit gỡ track mic đang phát, chặn lần bật sau); mở khoá thì trả lại quyền.
    /// Chỉ gọi LiveKit cho người có quyền lệch với trạng thái lớp. <paramref name="nguoi"/>: danh sách người theo phòng đã
    /// lấy sẵn (chu kỳ quét phòng), null = tự hỏi LiveKit. Trả số học sinh đã đổi quyền.
    /// </summary>
    public async Task<int> ApKhoaMic(LopDangHoc l, IReadOnlyDictionary<string, List<NguoiTrongPhong>>? nguoi, CancellationToken ct)
    {
        bool khoa;
        List<string> phong;
        lock (l.Khoa) { khoa = l.KhoaMic; phong = l.CacPhong(); }
        if (nguoi is null)
        {
            var ds = new Dictionary<string, List<NguoiTrongPhong>>();
            foreach (var p in await qt.PhongDangCo(phong, ct)) ds[p] = await qt.DanhSachNguoi(p, ct);
            nguoi = ds;
        }
        var soDoi = 0;
        foreach (var (p, dsNguoi) in nguoi)
            foreach (var n in dsNguoi.Where(n => n.DanhTinh.StartsWith("hv-", StringComparison.Ordinal)))
            {
                // Khoá: còn quyền mic (hoặc không rõ) hay còn track mic đang phát → bỏ quyền. Mở: chỉ trả khi đang bị bỏ.
                var canDoi = khoa ? n.DuocPhatMic != false || n.DangPhatMic : n.DuocPhatMic == false;
                if (!canDoi) continue;
                if (await qt.DatQuyenMicHocSinh(p, n.DanhTinh, choMic: !khoa, ct)) soDoi++;
                if (khoa)
                    foreach (var tr in n.Track.Where(t => t.LaMic && !t.TatTieng))
                        await qt.TatTiengTrack(p, n.DanhTinh, tr.Sid, ct, daBietCoMat: true);
            }
        return soDoi;
    }

    /// <summary>Gửi dữ liệu tới mọi phòng đang có của lớp, lọc theo danh tính (null = mọi người).</summary>
    public async Task Gui(LopDangHoc l, string topic, object noiDung, IReadOnlyCollection<string>? toi, CancellationToken ct)
    {
        if (toi is { Count: 0 }) return;
        List<string> phong;
        lock (l.Khoa) phong = l.CacPhong();
        var co = await qt.PhongDangCo(phong, ct);
        var duLieu = JsonSerializer.SerializeToUtf8Bytes(noiDung, Json);
        await Task.WhenAll(co.Select(p => qt.GuiDuLieu(p, topic, duLieu, toi, ct)));
    }

    /// <summary>Gửi chuyen-phong cho học sinh đang ở sai phòng so với nhóm đang chia.</summary>
    async Task GuiChuyenPhong(LopDangHoc l, CancellationToken ct)
    {
        Dictionary<string, List<string>> theoPhong;
        lock (l.Khoa) theoPhong = l.CanChuyenPhong();
        if (theoPhong.Count == 0) return;
        var co = await qt.PhongDangCo(theoPhong.Keys, ct);
        var duLieu = "{}"u8.ToArray();
        await Task.WhenAll(theoPhong.Where(kv => co.Contains(kv.Key))
            .Select(kv => qt.GuiDuLieu(kv.Key, "chuyen-phong", duLieu, kv.Value, ct)));
    }

    /// <summary>Danh tính người dạy của lớp: GV/trợ giảng/quản lý theo QLĐT + người dạy đã vào (admin...).</summary>
    public static IReadOnlyCollection<string> NguoiDay(LopDangHoc l, LopQldt lop)
    {
        var ds = new HashSet<string>(lop.NguoiDay.Select(n => NguoiDung.DanhTinhNguoiDay(n.Id)));
        lock (l.Khoa) ds.UnionWith(l.NguoiDayDaVao);
        return ds;
    }

    /// <summary>
    /// Tạo phòng nhóm trước (lỗi thì chưa đổi gì), rồi mới đổi trạng thái. Đã đổi thì các bước sau chạy hết
    /// (không theo yêu cầu bị huỷ, bước lỗi không chặn bước sau); có lỗi thì ném lỗi đầu tiên sau cùng.
    /// </summary>
    public async Task BatDauNhom(LopDangHoc l, ChiaNhom nhom, CancellationToken ct)
    {
        foreach (var n in nhom.Ds) await DamBaoPhong(l, TenPhong.Nhom(l.LopId, n.So), ct);
        List<string> phongCu;
        int theHe;
        lock (l.Khoa)
        {
            phongCu = l.CacPhong().Skip(1).ToList();
            l.DatNhom(nhom);
            l.TrinhChieu = null; // (v3) chia nhóm thì thôi trình chiếu
            theHe = l.TheHeNhom;
        }
        if (nhom.HetLuc is { } het) HenKetThucNhom(l, theHe, het);
        var loi = new List<Exception>();
        await Thu(() => PhatTrangThai(l, phongCu), loi);
        await Thu(() => GuiChuyenPhong(l, CancellationToken.None), loi);
        HenXoaPhongNhom(l, phongCu);
        if (loi.Count > 0) ExceptionDispatchInfo.Throw(loi[0]);
    }

    void HenKetThucNhom(LopDangHoc l, int theHe, DateTime het)
    {
        var doi = het - gio.GetUtcNow().UtcDateTime;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(doi > TimeSpan.Zero ? doi : TimeSpan.Zero, gio);
                if (kho.Tim(l.LopId) == l) await KetThucNhom(l, theHe);
            }
            catch (Exception e) { log.LogWarning(e, "Tự kết thúc chia nhóm lớp {Lop} lỗi", l.LopId); }
        });
    }

    /// <summary>Gom về phòng chính. <paramref name="theHe"/> khác lần chia hiện tại (đã chia lại) thì thôi.</summary>
    public async Task KetThucNhom(LopDangHoc l, int? theHe)
    {
        List<string> phongNhom;
        lock (l.Khoa)
        {
            if (l.Nhom is null || theHe is { } h && h != l.TheHeNhom) return;
            phongNhom = l.CacPhong().Skip(1).ToList();
            l.DatNhom(null);
        }
        var loi = new List<Exception>();
        await Thu(() => PhatTrangThai(l, phongNhom), loi);
        await Thu(() => GuiChuyenPhong(l, CancellationToken.None), loi);
        HenXoaPhongNhom(l, phongNhom);
        if (loi.Count > 0) ExceptionDispatchInfo.Throw(loi[0]);
    }

    async Task Thu(Func<Task> viec, List<Exception> loi)
    {
        try { await viec(); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
        {
            log.LogWarning(e, "Gọi LiveKit lỗi");
            loi.Add(e);
        }
    }

    /// <summary>
    /// Xoá phòng nhóm không còn dùng sau một lúc (người dạy đóng kết nối khi thấy nhom = null).
    /// Lớp đã kết thúc (trạng thái lớp đã đổi) thì thôi: phòng đã xoá hết, tên phòng có thể đang là nhóm của buổi mới.
    /// </summary>
    void HenXoaPhongNhom(LopDangHoc l, List<string> phong)
    {
        if (phong.Count == 0) return;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(HoanXoaPhongNhom, gio);
                if (kho.Tim(l.LopId) != l) return;
                List<string> xoa;
                lock (l.Khoa) xoa = [.. phong.Except(l.CacPhong())];
                foreach (var p in xoa) await qt.XoaPhong(p, CancellationToken.None);
            }
            catch (Exception e) { log.LogWarning(e, "Xoá phòng nhóm lớp {Lop} lỗi", l.LopId); }
        });
    }

    /// <summary>
    /// Bắt đầu ghi phòng chính (dùng chung cho POST /ghi-hinh và tự ghi, mục 17). Đang ghi / đang bắt đầu ghi → 409.
    /// Có buổi thì tên file gắn giờ bắt đầu buổi. Trả egress_id.
    /// </summary>
    public async Task<string> BatDauGhi(LopDangHoc l, bool tuDong, CancellationToken ct)
    {
        await NhanLaiGhi(l, ct);
        // Giữ chỗ: hai người bấm cùng lúc thì người sau nhận 409 ngay, không bắt đầu egress thứ hai.
        DateTimeOffset? batDauBuoi;
        lock (l.Khoa)
        {
            if (l.EgressId is not null || l.DangBatDauGhi) throw new LoiApi(409, "Lớp đang ghi hình rồi.");
            l.DangBatDauGhi = true;
            batDauBuoi = l.Buoi?.S;
        }
        Guid? buoiId;
        lock (l.Khoa) buoiId = l.Buoi?.Id;
        string egressId;
        try
        {
            await DamBaoPhong(l, l.PhongChinh, ct);
            var (_, duongDan) = ghi.FileMoi(l.LopId, batDauBuoi);
            // Từ lúc gọi Egress thì không theo yêu cầu bị huỷ: egress đã chạy thì phải được ghi nhận (để còn dừng được).
            egressId = await qt.BatDauGhi(l.PhongChinh, duongDan, CancellationToken.None);
            bool conLop;
            lock (l.Khoa)
            {
                conLop = kho.Tim(l.LopId) == l; // lớp kết thúc trong lúc chờ Egress
                if (conLop) { l.EgressId = egressId; l.BatDauGhiLuc = gio.GetUtcNow(); l.GhiTuDong = tuDong; l.GhiBuoiId = buoiId; }
            }
            if (!conLop)
            {
                await qt.DungGhi(egressId, CancellationToken.None);
                throw new LoiApi(410, "Lớp học đã kết thúc.");
            }
        }
        finally { lock (l.Khoa) l.DangBatDauGhi = false; }
        TheoDoiGhi(l, egressId);
        await PhatTrangThai(l);
        return egressId;
    }

    /// <summary>
    /// Một lần cho mỗi trạng thái lớp (sau khi máy chủ khởi động lại thì EgressId mất): hỏi LiveKit egress đang chạy của phòng
    /// chính, có thì nhận lại (để dừng được, không bật egress thứ hai); thừa thì dừng bớt. LiveKit lỗi: bỏ qua.
    /// </summary>
    public async Task NhanLaiGhi(LopDangHoc l, CancellationToken ct)
    {
        lock (l.Khoa)
        {
            if (l.DaNhanLaiGhi) return;
            l.DaNhanLaiGhi = true;
        }
        List<(string Id, DateTimeOffset? BatDau)> ds;
        try { ds = await qt.GhiDangChay(l.PhongChinh, ct); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException)
        {
            log.LogDebug(e, "Hỏi egress đang chạy của lớp {Lop} lỗi", l.LopId);
            return;
        }
        if (ds.Count == 0) return;
        string? nhan = null;
        lock (l.Khoa)
        {
            if (l.EgressId is null && !l.DangBatDauGhi && kho.Tim(l.LopId) == l)
            {
                var (id, batDau) = ds[0];
                (l.EgressId, l.BatDauGhiLuc, l.GhiTuDong, l.GhiBuoiId) = (id, batDau ?? gio.GetUtcNow(), false, l.Buoi?.Id);
                nhan = id;
            }
        }
        foreach (var (id, _) in ds.Where(e => e.Id != nhan && e.Id != EgressDangGhi(l)))
        {
            try { await qt.DungGhi(id, CancellationToken.None); log.LogWarning("Dừng egress thừa {Egress} của lớp {Lop}", id, l.LopId); }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Dừng egress thừa lỗi"); }
        }
        if (nhan is null) return;
        log.LogInformation("Nhận lại egress {Egress} đang ghi lớp {Lop}", nhan, l.LopId);
        TheoDoiGhi(l, nhan);
        await PhatTrangThai(l);
    }

    static string? EgressDangGhi(LopDangHoc l) { lock (l.Khoa) return l.EgressId; }

    /// <summary>Hỏi egress đang ghi còn chạy không; đã dừng / lỗi / không thấy thì bỏ trạng thái ghi và phát. true = đã bỏ.</summary>
    public async Task<bool> DoiChieuGhi(LopDangHoc l, CancellationToken ct)
    {
        string? egressId;
        lock (l.Khoa) egressId = l.EgressId;
        if (egressId is null || QuanTriPhong.DangChay(await qt.TrangThaiGhi(egressId, ct))) return false;
        bool doi;
        lock (l.Khoa)
        {
            doi = l.EgressId == egressId;
            if (doi) { l.EgressId = null; l.BatDauGhiLuc = null; l.GhiTuDong = false; l.GhiBuoiId = null; }
        }
        if (doi) await PhatTrangThai(l);
        return doi;
    }

    /// <summary>Trong lúc ghi, cứ <see cref="ChuKyDoiChieuGhi"/> hỏi lại egress (egress tự dừng khi lỗi, phòng đóng...).</summary>
    public void TheoDoiGhi(LopDangHoc l, string egressId)
    {
        _ = Task.Run(async () =>
        {
            while (true)
            {
                try
                {
                    await Task.Delay(ChuKyDoiChieuGhi, gio);
                    lock (l.Khoa) if (l.EgressId != egressId) return;
                    if (kho.Tim(l.LopId) != l) return;
                    if (await DoiChieuGhi(l, CancellationToken.None)) return;
                }
                catch (Exception e) { log.LogWarning(e, "Đối chiếu ghi hình lớp {Lop} lỗi", l.LopId); }
            }
        });
    }

    static readonly TimeSpan ChuKyDoiChieuGhi = TimeSpan.FromSeconds(15);

    /// <summary>
    /// Dừng ghi hình, xoá mọi phòng của lớp (kể cả phòng nhóm còn sót), xoá trạng thái lớp.
    /// (v3) <paramref name="tuDong"/>: máy chủ tự kết thúc (gửi ket-thuc {tuDong:true}); <paramref name="hetHanDau"/>: dấu
    /// "đã kết thúc" giữ tới lúc này (có buổi: D của buổi).
    /// </summary>
    public async Task KetThucLop(Guid lopId, bool tuDong = false, DateTimeOffset? hetHanDau = null)
    {
        // Xoá trạng thái trước (đánh dấu "đã kết thúc"): từ đây học sinh /vao bị 410, ghi hình đang bắt đầu tự dừng
        // (POST /ghi-hinh thấy lớp đã đổi). Sau đó không theo yêu cầu bị huỷ nữa để dọn cho hết.
        var l = kho.Tim(lopId);
        kho.Xoa(lopId, hetHanDau);
        var ct = CancellationToken.None;
        var phong = new HashSet<string> { TenPhong.Chinh(lopId) };
        string? egress = null;
        if (l is not null)
            lock (l.Khoa)
            {
                egress = l.EgressId;
                phong.UnionWith(l.CacPhong());
                phong.UnionWith(l.PhongNhomDaDung);
            }
        if (egress is not null)
        {
            try { await qt.DungGhi(egress, ct); }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Dừng ghi hình lớp {Lop} lỗi", lopId); }
        }
        var tienTo = TenPhong.Chinh(lopId) + "-n";
        phong.UnionWith((await qt.TatCaPhong(ct)).Where(p => p.StartsWith(tienTo, StringComparison.Ordinal)));
        // Báo "ket-thuc" trước để trình duyệt tự ngắt cho gọn, rồi mới xoá phòng. Xoá ngay thì LiveKit cắt kết nối
        // giữa chừng (trình duyệt báo lỗi DataChannel) và người trong phòng không biết là lớp đã kết thúc hay rớt mạng.
        try
        {
            var co = await qt.PhongDangCo(phong, ct);
            if (co.Count > 0)
            {
                var tin = tuDong ? """{"tuDong":true}"""u8.ToArray() : "{}"u8.ToArray();
                await Task.WhenAll(co.Select(p => qt.GuiDuLieu(p, "ket-thuc", tin, null, ct)));
                await Task.Delay(ChoNgatTruocKhiXoa, gio, ct);
            }
        }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException) { log.LogWarning(e, "Báo kết thúc lớp {Lop} lỗi", lopId); }
        await Task.WhenAll(phong.Select(p => qt.XoaPhong(p, ct)));
    }

    /// <summary>Báo kết thúc lớp xong thì đợi chừng này cho trình duyệt tự ngắt rồi mới xoá phòng.</summary>
    static readonly TimeSpan ChoNgatTruocKhiXoa = TimeSpan.FromSeconds(1.5);
}
