using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.Qldt;

namespace CodeDream.HocOnline.Lop;

/// <summary>Luật tự ghi hình (mục 17), hàm thuần.</summary>
public static class TuGhiHinh
{
    public const int SoLanToiDa = 3;
    public static readonly TimeSpan CachLanLoi = TimeSpan.FromSeconds(60);

    /// <summary>Bật egress khi tất cả đúng (mục 17).</summary>
    public static bool CanTuGhi(MocBuoi? buoi, DateTimeOffset t, bool daKetThuc, bool coNguoiDayPhongChinh, bool dangGhi,
        bool dangBatDauGhi, bool gvDaDung, int soLanTuGhi, DateTimeOffset? loiCuoiLuc) =>
        buoi is not null && buoi.S <= t && t < buoi.D && !daKetThuc && coNguoiDayPhongChinh && !dangGhi && !dangBatDauGhi
        && !gvDaDung && soLanTuGhi < SoLanToiDa && (loiCuoiLuc is null || t - loiCuoiLuc >= CachLanLoi);
}

/// <summary>
/// Hẹn giờ của lớp (mục 12.4): chạy mỗi LichHoc:ChuKyGiay giây, đặt buổi hiện tại, quét người trong phòng (điểm danh),
/// kiểm trình chiếu, tự ghi hình, báo sắp kết thúc, tự kết thúc + chốt điểm danh, gửi lại hàng đợi QLĐT.
/// </summary>
public sealed class DongHoLop(KhoTrangThaiLop kho, KhoLich lich, KhoBuoi khoBuoi, DiemDanhLop diemDanh, DieuPhoiLop dp,
    QuanTriPhong qt, KhoBang khoBang, LichHocOptions o, TimeProvider gio, ILogger<DongHoLop> log, CheDoThu? cheDoThu = null,
    VaoLopGv? vaoLopGv = null, KhoChat? chat = null, GiamSatThietBi? thietBi = null, KhoCauHoi? cauHoi = null)
    : BackgroundService
{
    /// <summary>Tự kết thúc (t ≥ D): dấu "đã kết thúc" của lớp chỉ giữ chừng này (cho các lệnh lạc của học sinh nhận 410).</summary>
    static readonly TimeSpan GiuDauSauTuKetThuc = TimeSpan.FromMinutes(2);
    public const string LoiKhongCoGv = "Buổi học không có thầy cô vào lớp nên chưa tự chốt điểm danh. Kiểm tra lại trong QLĐT.";

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        // Khởi động: lớp đã kết thúc (file buổi có ketThucLuc, chưa tới D) → học sinh vẫn 410 (tới D, hoặc tới lúc buổi sau mở).
        var now = gio.GetUtcNow();
        foreach (var f in khoBuoi.TatCa())
        {
            DateTime? kt;
            DateTimeOffset tuDong;
            lock (f.Khoa) (kt, tuDong) = (f.KetThucLuc, f.TuDongLuc);
            if (kt is not null && now < tuDong) kho.DanhDauKetThuc(f.LopId, await HanDauKetThuc(f, now, stop));
        }
        var chuKy = TimeSpan.FromSeconds(Math.Max(0.2, o.ChuKyGiay));
        while (!stop.IsCancellationRequested)
        {
            try { await MotChuKy(stop); }
            catch (Exception e) when (!stop.IsCancellationRequested) { log.LogWarning(e, "Chu kỳ hẹn giờ lớp lỗi"); }
            try { await Task.Delay(chuKy, gio, stop); }
            catch (TaskCanceledException) { return; }
        }
    }

    bool DaKetThucBuoi(Guid lopId, Guid buoiId)
    {
        if (khoBuoi.Tim(lopId, buoiId) is not { } f) return false;
        lock (f.Khoa) return f.KetThucLuc is not null;
    }

    /// <summary>Một chu kỳ (internal để thử).</summary>
    internal async Task MotChuKy(CancellationToken ct)
    {
        if (o.Bat) await KhoiPhucLop(ct);
        foreach (var l in kho.TatCa())
        {
            if (kho.Tim(l.LopId) != l) continue;
            await Buoc("lịch", l.LopId, () => CapNhatBuoi(l, ct));
            await Buoc("quét phòng", l.LopId, () => QuetPhong(l, ct));
            await Buoc("tự ghi", l.LopId, () => ThuTuGhi(l));
            await Buoc("báo sắp kết thúc", l.LopId, () => BaoSapKetThuc(l));
        }
        foreach (var f in khoBuoi.TatCa())
        {
            await Buoc("tự kết thúc", f.LopId, () => TuKetThuc(f));
            if (diemDanh.CoViecCho(f)) diemDanh.KichHoat(f);
            if (vaoLopGv?.CoViecCho(f) == true) vaoLopGv.KichHoat(f);
        }
    }

    async Task Buoc(string ten, Guid lopId, Func<Task> viec)
    {
        try { await viec(); }
        catch (Exception e) { log.LogWarning(e, "Hẹn giờ lớp {Lop}: bước {Buoc} lỗi", lopId, ten); }
    }

    /// <summary>Sau khi máy chủ khởi động lại: buổi đang diễn ra có file, chưa kết thúc, phòng chính còn → dựng lại trạng thái lớp.</summary>
    async Task KhoiPhucLop(CancellationToken ct)
    {
        var now = gio.GetUtcNow();
        foreach (var f in khoBuoi.TatCa())
        {
            if (kho.Tim(f.LopId) is not null || kho.DaKetThuc(f.LopId)) continue;
            bool dangDienRa;
            lock (f.Khoa) dangDienRa = f.KetThucLuc is null && f.BatDau.AddMinutes(-o.MoTruocPhut) <= now && now < f.TuDongLuc;
            if (!dangDienRa) continue;
            try
            {
                if ((await qt.PhongDangCo([TenPhong.Chinh(f.LopId)], ct)).Count > 0) kho.Lay(f.LopId);
            }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogDebug(e, "Hỏi phòng lỗi"); }
        }
    }

    /// <summary>
    /// Dấu "đã kết thúc" của lớp (học sinh 410) khi kết thúc buổi <paramref name="f"/>: tới D của buổi (tự kết thúc: thêm
    /// <see cref="GiuDauSauTuKetThuc"/>), nhưng không quá lúc mở của buổi khác chưa hết (buổi sau cùng ngày / buổi chồng nhau).
    /// </summary>
    async Task<DateTimeOffset> HanDauKetThuc(FileBuoi f, DateTimeOffset now, CancellationToken ct)
    {
        DateTimeOffset tuDong;
        lock (f.Khoa) tuDong = f.TuDongLuc;
        var han = now < tuDong ? tuDong : now + GiuDauSauTuKetThuc;
        if (!o.Bat) return han;
        try
        {
            foreach (var b in (await lich.Lay(f.LopId, ct)).Where(b => b.CoHoc && b.Id != f.BuoiId))
            {
                var m = TinhLich.Moc(b, o);
                if (m.D > now && m.M < han) han = m.M > now ? m.M : now;
            }
        }
        catch (QldtException e) { log.LogDebug(e, "Lấy lịch lớp {Lop} lỗi", f.LopId); }
        return han;
    }

    /// <summary>Dấu "đã kết thúc" khi kết thúc lớp lúc không có buổi: 6 giờ, nhưng không quá M của buổi chưa hết của lớp.</summary>
    async Task<DateTimeOffset> HanKhongCoBuoi(Guid lopId, DateTimeOffset now, CancellationToken ct)
    {
        var han = now + KhoTrangThaiLop.GiuKetThuc;
        if (!o.Bat) return han;
        try
        {
            foreach (var b in (await lich.Lay(lopId, ct)).Where(b => b.CoHoc))
            {
                var m = TinhLich.Moc(b, o);
                if (m.D > now && m.M < han) han = m.M > now ? m.M : now;
            }
        }
        catch (QldtException e) { log.LogDebug(e, "Lấy lịch lớp {Lop} lỗi", lopId); }
        return han;
    }

    /// <summary>Bước 1: tính buổi hiện tại; khác trangThai.buoi thì đặt lại và phát trạng thái. QLĐT đổi giờ thì cập nhật file buổi.</summary>
    public async Task CapNhatBuoi(LopDangHoc l, CancellationToken ct)
    {
        KetQuaLich k;
        if (!o.Bat) k = await lich.Tinh(l.LopId, null, ct);
        else
        {
            var ds = await lich.Lay(l.LopId, ct);
            DongBoMoc(l.LopId, ds);
            k = TinhLich.Tinh(ds, gio.GetUtcNow(), o, id => DaKetThucBuoi(l.LopId, id));
        }
        if (DatBuoi(l, k.HienTai)) await dp.PhatTrangThai(l);
    }

    /// <summary>File buổi (chưa chốt) của lớp: chép mốc giờ mới nhất của buổi trong lịch QLĐT <paramref name="ds"/>.</summary>
    void DongBoMoc(Guid lopId, List<BuoiQldt> ds)
    {
        foreach (var f in khoBuoi.TatCa().Where(f => f.LopId == lopId))
        {
            bool daChot;
            lock (f.Khoa) daChot = f.Chot.ChotLuc is not null;
            if (!daChot && ds.FirstOrDefault(b => b.Id == f.BuoiId) is { CoHoc: true } b) khoBuoi.CapNhatMoc(f, TinhLich.Moc(b, o));
        }
    }

    /// <summary>Đặt buổi hiện tại của lớp. true = đổi (cần phát trạng thái).</summary>
    public static bool DatBuoi(LopDangHoc l, MocBuoi? moi)
    {
        lock (l.Khoa)
        {
            var cu = l.Buoi;
            if (cu?.Id == moi?.Id && cu?.S == moi?.S && cu?.E == moi?.E && cu?.D == moi?.D) return false;
            // Sang buổi khác, hoặc QLĐT đổi giờ làm D khác: lời "sắp tự kết thúc lúc …" cũ không còn đúng.
            if (cu?.Id != moi?.Id || cu?.D != moi?.D) l.SapKetThuc = null;
            l.Buoi = moi;
            return true;
        }
    }

    /// <summary>Bước 2 + 3: quét người trong các phòng của lớp (ghi vào lớp), kiểm người đang trình chiếu.</summary>
    public async Task QuetPhong(LopDangHoc l, CancellationToken ct)
    {
        List<string> phong;
        MocBuoi? b;
        lock (l.Khoa) { phong = l.CacPhong(); b = l.Buoi; }
        var co = await qt.PhongDangCo(phong, ct);
        var nguoi = new Dictionary<string, List<NguoiTrongPhong>>();
        foreach (var p in co) nguoi[p] = await qt.DanhSachNguoi(p, ct);
        var chinh = nguoi.TryGetValue(l.PhongChinh, out var dsChinh) ? dsChinh : [];
        var trong = nguoi.Values.SelectMany(x => x).Where(n => n.DanhTinh.StartsWith("hv-", StringComparison.Ordinal)).ToList();
        var coGv = nguoi.Values.SelectMany(x => x).Any(n => n.DanhTinh.StartsWith("gv-", StringComparison.Ordinal));
        var now = gio.GetUtcNow();
        bool boTrinhChieu;
        lock (l.Khoa)
        {
            l.DangTrongPhong = [.. trong.Select(n => n.DanhTinh)];
            l.CoNguoiDayPhongChinh = chinh.Any(n => n.DanhTinh.StartsWith("gv-", StringComparison.Ordinal));
            boTrinhChieu = false;
            if (l.TrinhChieu is { } tc)
            {
                var conChieu = l.PhongCuaHocSinh(tc.DanhTinh).Phong == l.PhongChinh
                    && chinh.Any(n => n.DanhTinh == tc.DanhTinh && n.CoManHinh);
                l.TrinhChieuVang = conChieu ? 0 : l.TrinhChieuVang + 1;
                if (l.TrinhChieuVang >= 2) { l.TrinhChieu = null; l.TrinhChieuVang = 0; boTrinhChieu = true; }
            }
        }
        if (boTrinhChieu) await dp.PhatTrangThai(l);
        // Khoá mic: học sinh vào bằng mã cũ, ở phòng nhóm, hay lần khoá trước gọi LiveKit lỗi → bỏ quyền mic lại mỗi chu kỳ.
        try { await dp.ApKhoaMic(l, nguoi, ct); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        { log.LogWarning(e, "Áp khoá mic lớp {Lop} lỗi", l.LopId); }
        // (mục 56) Học sinh tắt camera / chia sẻ màn hình bắt buộc: báo người dạy, quá hạn thì cho ra (lỗi không chặn điểm danh).
        if (thietBi is not null)
        {
            try { await thietBi.Quet(l, nguoi, now); }
            catch (Exception e) { log.LogWarning(e, "Kiểm thiết bị bắt buộc lớp {Lop} lỗi", l.LopId); }
        }
        if (b is null) return;
        // Người dạy có mặt từ giờ bắt đầu: buổi có dạy (mới được tự chốt điểm danh lúc D).
        if (coGv && now >= b.S && khoBuoi.Tim(l.LopId, b.Id) is { } fb)
        {
            bool moi;
            lock (fb.Khoa)
            {
                moi = fb.GvCoMatLuc is null;
                if (moi) fb.GvCoMatLuc = now.UtcDateTime;
            }
            if (moi) khoBuoi.Luu(fb);
        }
        foreach (var n in trong)
            if (Guid.TryParseExact(n.DanhTinh[3..], "N", out var hv)) diemDanh.GhiVao(l.LopId, b, hv, n.VaoLuc ?? now);
        // (v5) Giờ vào lớp của người dạy (mục 35.1): từ lúc mở lớp M, mọi danh tính gv-… ở bất kỳ phòng nào của lớp.
        if (vaoLopGv is not null && now >= b.M)
            foreach (var g in nguoi.Values.SelectMany(x => x).Where(n => n.DanhTinh.StartsWith("gv-", StringComparison.Ordinal))
                         .GroupBy(n => n.DanhTinh))
                if (Guid.TryParseExact(g.Key[3..], "N", out var gv))
                    vaoLopGv.GhiVao(l.LopId, b, gv, g.Min(n => n.VaoLuc ?? now));
    }

    /// <summary>Bước 4: tự ghi hình khi đủ điều kiện (mục 17).</summary>
    public async Task ThuTuGhi(LopDangHoc l)
    {
        await dp.NhanLaiGhi(l, CancellationToken.None);
        MocBuoi? b;
        bool coGv, dangGhi, dangBatDau, ghiTuDong;
        string? egress;
        Guid? ghiBuoi;
        lock (l.Khoa)
            (b, coGv, egress, dangBatDau, ghiTuDong, ghiBuoi) =
                (l.Buoi, l.CoNguoiDayPhongChinh, l.EgressId, l.DangBatDauGhi, l.GhiTuDong, l.GhiBuoiId);
        dangGhi = egress is not null;
        if (b is null || khoBuoi.Tim(l.LopId, b.Id) is not { } f) return;
        var now = gio.GetUtcNow();
        // Buổi chồng nhau: tự ghi của buổi trước còn chạy khi buổi mới đã bắt đầu → dừng, ghi file mới theo buổi mới.
        if (egress is not null && ghiTuDong && ghiBuoi is { } gb && gb != b.Id && b.S <= now)
        {
            log.LogInformation("Lớp {Lop} sang buổi {Buoi}: dừng tự ghi của buổi trước", l.LopId, b.Id);
            await qt.DungGhi(egress, CancellationToken.None);
            lock (l.Khoa) if (l.EgressId == egress) { l.EgressId = null; l.BatDauGhiLuc = null; l.GhiTuDong = false; l.GhiBuoiId = null; }
            await dp.PhatTrangThai(l);
            dangGhi = false;
        }
        lock (f.Khoa)
        {
            var g = f.GhiHinh;
            var loiCuoi = g.LoiCuoiLuc is { } lc ? new DateTimeOffset(DateTime.SpecifyKind(lc, DateTimeKind.Utc)) : (DateTimeOffset?)null;
            if (!TuGhiHinh.CanTuGhi(b, now, f.KetThucLuc is not null, coGv, dangGhi, dangBatDau, g.GvDaDung, g.SoLanTuGhi, loiCuoi)) return;
        }
        try
        {
            await dp.BatDauGhi(l, tuDong: true, CancellationToken.None);
            lock (f.Khoa) f.GhiHinh.SoLanTuGhi++;
            log.LogInformation("Tự ghi hình lớp {Lop} buổi {Buoi}", l.LopId, b.Id);
        }
        catch (LoiApi e) when (e.Status == 409) { return; }
        catch (Exception e)
        {
            lock (f.Khoa) f.GhiHinh.LoiCuoiLuc = gio.GetUtcNow().UtcDateTime;
            log.LogWarning(e, "Tự ghi hình lớp {Lop} lỗi", l.LopId);
        }
        khoBuoi.Luu(f);
    }

    /// <summary>Người dạy vừa /vao: thử tự ghi ngay khi người dạy đã kết nối phòng chính (không đợi chu kỳ).</summary>
    public void TuGhiSauKhiVao(LopDangHoc l)
    {
        _ = Task.Run(async () =>
        {
            foreach (var doi in new[] { 1.0, 1.5, 2.5 })
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(doi), gio);
                    if (kho.Tim(l.LopId) != l) return;
                    await QuetPhong(l, CancellationToken.None);
                    await ThuTuGhi(l);
                    lock (l.Khoa) if (l.EgressId is not null || l.CoNguoiDayPhongChinh) return;
                }
                catch (Exception e) { log.LogDebug(e, "Tự ghi sau khi vào lớp {Lop} lỗi", l.LopId); }
            }
        });
    }

    /// <summary>Bước 5: còn ≤ CanhBaoTruocPhut tới lúc tự kết thúc → sapKetThuc + gửi sap-ket-thuc (một lần mỗi buổi).</summary>
    public async Task BaoSapKetThuc(LopDangHoc l)
    {
        MocBuoi? b;
        lock (l.Khoa) b = l.Buoi;
        if (b is null || khoBuoi.Tim(l.LopId, b.Id) is not { } f) return;
        var now = gio.GetUtcNow();
        if (now < b.CanhBao) return;
        // Buổi khác mở trước D (buổi sau cùng ngày, chồng nhau): tới D lớp không tự kết thúc nên không báo.
        if (await CoBuoiKhacMoTruoc(l.LopId, b)) return;
        bool guiTin;
        lock (f.Khoa)
        {
            if (f.KetThucLuc is not null) return;
            guiTin = !f.DaCanhBao;
            f.DaCanhBao = true;
        }
        bool doi;
        lock (l.Khoa)
        {
            doi = l.SapKetThuc != b.D;
            l.SapKetThuc = b.D;
        }
        if (guiTin) khoBuoi.Luu(f);
        if (doi) await dp.PhatTrangThai(l);
        if (guiTin) await dp.Gui(l, "sap-ket-thuc", new { luc = b.D.UtcDateTime }, null, CancellationToken.None);
    }

    async Task<bool> CoBuoiKhacMoTruoc(Guid lopId, MocBuoi b)
    {
        if (!o.Bat) return false;
        try
        {
            return (await lich.Lay(lopId, CancellationToken.None)).Where(x => x.CoHoc && x.Id != b.Id).Select(x => TinhLich.Moc(x, o))
                .Any(m => m.M <= b.D && m.D > b.D && !DaKetThucBuoi(lopId, m.Id));
        }
        catch (QldtException) { return false; }
    }

    /// <summary>
    /// Bước 6: t ≥ D và buổi đã bắt đầu online (có file) → tự kết thúc lớp (nếu chưa) rồi chốt điểm danh. Trước đó lấy lại
    /// giờ buổi từ QLĐT (đổi giờ thì D mới). Chỉ tự chốt khi buổi có thầy cô vào lớp (GvCoMatLuc), không thì ghi lỗi chốt.
    /// </summary>
    async Task TuKetThuc(FileBuoi f)
    {
        var now = gio.GetUtcNow();
        DateTimeOffset tuDong;
        bool conViec;
        lock (f.Khoa)
        {
            tuDong = f.TuDongLuc;
            conViec = f.KetThucLuc is null || f.Chot.ChotLuc is null && !f.Chot.CanChot && f.Chot.Loi is null;
        }
        if (now < tuDong || !conViec) return;
        if (o.Bat)
        {
            try { DongBoMoc(f.LopId, await lich.Lay(f.LopId, CancellationToken.None)); }
            catch (QldtException e) { log.LogDebug(e, "Lấy lịch lớp {Lop} lỗi", f.LopId); }
            lock (f.Khoa) tuDong = f.TuDongLuc;
            if (now < tuDong) return;
        }
        bool chuaKetThuc, canChot;
        lock (f.Khoa)
        {
            chuaKetThuc = f.KetThucLuc is null;
            canChot = f.Chot.ChotLuc is null && !f.Chot.CanChot && f.Chot.Loi is null;
        }
        if (chuaKetThuc)
        {
            // Lớp đang ở buổi khác (buổi chồng nhau) thì không đóng lớp, chỉ chốt buổi này.
            var l = kho.Tim(f.LopId);
            MocBuoi? dangHoc = null;
            if (l is not null) lock (l.Khoa) dangHoc = l.Buoi;
            // (mục 12.5) Chế độ thử: lượt thử dựng sau D của buổi này (chưa từng ở buổi này) không bị đóng theo buổi này.
            // Lớp dựng trước D (vd khôi phục sau khởi động lại mà QLĐT chưa trả lịch nên chưa đặt được buổi) vẫn đóng như thường.
            var luotThuKhac = false;
            if (cheDoThu?.Bat == true && l is not null)
                lock (l.Khoa) luotThuKhac = !l.BuoiDaCo.Contains(f.BuoiId) && (l.TaoLuc is null || l.TaoLuc >= tuDong);
            if ((dangHoc is null || dangHoc.Id == f.BuoiId) && !luotThuKhac)
            {
                log.LogInformation("Tự kết thúc lớp {Lop} (hết giờ buổi {Buoi})", f.LopId, f.BuoiId);
                await KetThuc(f.LopId, tuDong: true, f);
                return;
            }
            lock (f.Khoa) f.KetThucLuc = now.UtcDateTime;
            khoBuoi.Luu(f);
            canChot = true;
        }
        if (canChot && !KhongCoGv(f)) await diemDanh.Chot(f, TimeSpan.FromSeconds(1));
    }

    /// <summary>Buổi chưa có thầy cô: không tự chốt, ghi lỗi chốt (thầy cô / nhân viên kiểm trong QLĐT, hoặc bấm "Ghi lại"). true = không có.</summary>
    bool KhongCoGv(FileBuoi f)
    {
        lock (f.Khoa)
        {
            if (f.GvCoMatLuc is not null) return false;
            if (f.Chot.ChotLuc is null) f.Chot.Loi = LoiKhongCoGv;
        }
        log.LogWarning("Buổi {Buoi} lớp {Lop} không có thầy cô vào lớp: không tự chốt điểm danh", f.BuoiId, f.LopId);
        khoBuoi.Luu(f);
        return true;
    }

    /// <summary>
    /// Kết thúc lớp (người dạy bấm hoặc tự kết thúc): dừng ghi, báo ket-thuc, xoá phòng, xoá bảng trắng, xoá chat; có buổi thì ghi
    /// ketThucLuc vào file buổi và (t ≥ S) chốt điểm danh. Trả (daChot, loi).
    /// </summary>
    public async Task<(bool DaChot, string? Loi)> KetThuc(Guid lopId, bool tuDong, FileBuoi? fileBuoi = null)
    {
        MocBuoi? b = null;
        if (kho.Tim(lopId) is { } l) lock (l.Khoa) b = l.Buoi;
        var f = fileBuoi ?? (b is not null ? khoBuoi.LayHoacTao(lopId, b) : null);
        var now = gio.GetUtcNow();
        // Có buổi: dấu "đã kết thúc" theo buổi (không chặn buổi sau của lớp); không có buổi: 6 giờ như bản 2, nhưng không quá
        // lúc mở của buổi tới (kết thúc lượt chế độ thử / quản trị ngoài giờ không chặn học sinh của buổi thật sau đó).
        DateTimeOffset? hetHan = f is not null ? await HanDauKetThuc(f, now, CancellationToken.None)
            : await HanKhongCoBuoi(lopId, now, CancellationToken.None);
        if (f is not null)
        {
            lock (f.Khoa) f.KetThucLuc = now.UtcDateTime;
            khoBuoi.Luu(f);
        }
        Exception? loiLiveKit = null;
        try { await dp.KetThucLop(lopId, tuDong, hetHan); }
        catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { loiLiveKit = e; }
        try { khoBang.XoaKhiKetThuc(lopId); }
        catch (Exception e) { log.LogWarning(e, "Xoá bảng trắng lớp {Lop} lỗi", lopId); }
        // Chat chỉ dùng trong buổi: kết thúc lớp là xoá hết (bộ nhớ + file).
        try { chat?.XoaLop(lopId); }
        catch (Exception e) { log.LogWarning(e, "Xoá chat lớp {Lop} lỗi", lopId); }
        // (mục 57) Câu hỏi nhanh cũng chỉ trong buổi (người dạy tải CSV trước khi kết thúc).
        cauHoi?.XoaLop(lopId);
        // LiveKit lỗi vẫn chốt điểm danh (trạng thái lớp đã xoá), rồi mới báo lỗi.
        DateTimeOffset batDau = default;
        if (f is not null) lock (f.Khoa) batDau = f.BatDau;
        var kq = f is null || now < batDau ? (false, (string?)null)
            : tuDong && KhongCoGv(f) ? (false, LoiKhongCoGv)
            : await diemDanh.Chot(f, TimeSpan.FromSeconds(tuDong ? 1 : 8));
        if (loiLiveKit is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(loiLiveKit);
        return kq;
    }
}
