namespace CodeDream.HocOnline.NhanDien;

/// <summary>(v6, mục 44) Máy chủ đã xin ảnh của mẫu <c>MaMau</c> (trả <c>canAnh: true</c>); các cảnh báo dùng chung ảnh đó.</summary>
public sealed class YeuCauAnhAi(string maMau, DateTimeOffset hetLuc, List<string> canhBao)
{
    public string MaMau { get; } = maMau;
    public DateTimeOffset HetLuc { get; } = hetLuc;
    public List<string> CanhBao { get; } = canhBao;
    /// <summary>Đang đọc thân ảnh (lần gửi thứ hai trong lúc này → 404).</summary>
    public bool DangNhan { get; set; }
}

/// <summary>(v6, mục 44) Cảnh báo không phải màn hình chờ mẫu màn hình kế tiếp để xin ảnh.</summary>
public sealed class ChoMauKeAi(DateTimeOffset hetLuc)
{
    public DateTimeOffset HetLuc { get; set; } = hetLuc;
    public List<string> CanhBao { get; } = [];
}

/// <summary>Trạng thái AI của một học sinh (chỉ trong bộ nhớ, mục 27.1). Đọc / sửa khi giữ <see cref="TrangThaiAiLop.Khoa"/>.</summary>
public sealed class HocVienAi(string danhTinh, DateTimeOffset taoLuc)
{
    public string DanhTinh { get; } = danhTinh;
    public string? HoTen { get; set; }
    public DateTimeOffset TaoLuc { get; } = taoLuc;

    // Màn hình: nhãn của mẫu có nhãn gần nhất (null khi mẫu gần nhất là bậc "tat").
    public string? Nhan { get; set; }
    public double DoTinCay { get; set; }
    public IReadOnlyList<string> TuKhoa { get; set; } = [];
    public string? Luat { get; set; }
    public string? MoHinh { get; set; }
    public DateTimeOffset? ManHinhLuc { get; set; }
    /// <summary>Chu kỳ / bậc của mẫu có nhãn (hiệu lực = 2 × chu kỳ của chính mẫu đó, mục 43.3).</summary>
    public double NhanChuKy { get; set; }
    public string NhanBac { get; set; } = BacAi.DayDu;
    public int ChoiLienTiep { get; set; }

    // Mẫu màn hình gần nhất, kể cả bậc "tat" (mục 46 <c>may.manHinh</c>).
    public DateTimeOffset? MauLuc { get; set; }
    public string? MauBac { get; set; }
    public string? MauLyDo { get; set; }
    public double? MauChuKy { get; set; }
    /// <summary>Đang trong phòng mà lâu không có mẫu màn hình nào (mục 43.3: <c>mat-tin-hieu</c>).</summary>
    public bool MatTinHieuManHinh { get; set; }

    // Ảnh bằng chứng theo yêu cầu (mục 44). Máy chủ không giữ ảnh nào trong bộ nhớ.
    public YeuCauAnhAi? YeuCauAnh { get; set; }
    public ChoMauKeAi? ChoMauKe { get; set; }

    // Camera (giờ máy chủ)
    public CamDto? Cam { get; set; }
    public string? CamTat { get; set; }
    public string CamBac { get; set; } = BacAi.DayDu;
    public IReadOnlyList<string> CamThieu { get; set; } = [];
    public DateTimeOffset? CamLuc { get; set; }
    public DateTimeOffset? KhongMatTu { get; set; }
    public DateTimeOffset? NhinNgoaiTu { get; set; }
    public DateTimeOffset? NhamMatTu { get; set; }
    public List<(DateTimeOffset Luc, int So)> DienThoai { get; } = [];
    public bool DienThoaiCuoi { get; set; }

    // Tab
    public bool TabAn { get; set; }
    public DateTimeOffset? TabAnTu { get; set; }

    /// <summary>Mẫu màn hình hoặc cửa sổ cam gần nhất.</summary>
    public DateTimeOffset? TinHieuCuoi { get; set; }

    public string? TrangThai { get; set; }
    public DateTimeOffset TrangThaiTu { get; set; }
    public List<DoanAi> Doan { get; } = [];
    /// <summary>Lần báo gần nhất theo loại cảnh báo (chặn lặp).</summary>
    public Dictionary<string, DateTimeOffset> DaBao { get; } = [];
    /// <summary>Dòng đã đổi, chưa gửi tin <c>ai</c>.</summary>
    public bool Doi { get; set; }
}

/// <summary>Trạng thái AI của một lớp đang học (gắn vào LopDangHoc: kết thúc lớp / tắt giám sát là mất).</summary>
public sealed class TrangThaiAiLop
{
    public object Khoa { get; } = new();
    public Dictionary<string, HocVienAi> HocVien { get; } = [];
    /// <summary>Danh tính người dạy nhận tin (cập nhật mỗi lần có yêu cầu kèm danh sách lớp QLĐT).</summary>
    public IReadOnlyCollection<string> NguoiDay { get; set; } = [];
    public DateTimeOffset? GuiAiLuc { get; set; }
    /// <summary>Lần đầu thấy lớp đang giám sát (với trạng thái này): mốc "giám sát ≥ 2 phút" của <c>mat-tin-hieu</c>.</summary>
    public DateTimeOffset? GiamSatTu { get; set; }
    /// <summary>(v6, mục 45.2) Cảnh báo mới chờ gộp vào tin chat, kèm lúc vào hàng chờ.</summary>
    public List<(CanhBaoAi CanhBao, DateTimeOffset Luc)> ChatCho { get; } = [];
    /// <summary>Lúc gửi các tin chat AI gần đây (giới hạn ChatToiDaMoiPhut).</summary>
    public List<DateTimeOffset> ChatDaGui { get; } = [];
}

/// <summary>Bối cảnh khi tính: lớp làm game, học sinh đang ở phòng của lớp, lúc bắt đầu giám sát.</summary>
public sealed record NguCanhAi(bool LamGame, IReadOnlySet<string> DangTrongPhong, DateTimeOffset? GiamSatTu = null);

/// <summary>Cảnh báo vừa phát sinh (chưa có id / chưa lưu).</summary>
public sealed record CanhBaoMoi(string DanhTinh, string? HoTen, string Loai, string LyDo, string? Nhan, double? DoTinCay,
    IReadOnlyList<string> TuKhoa, string? Luat, string? MoHinh = null);

/// <summary>
/// Hợp nhất tín hiệu (mẫu màn hình do máy học sinh tự phân loại, cửa sổ cam, tab) thành trạng thái + dòng thời gian + cảnh báo
/// (mục 27, v6 mục 43.3). Lớp thuần: không I/O, giờ lấy từ <see cref="TimeProvider"/>. Mọi hàm tự giữ khoá của lớp.
/// </summary>
public sealed class HopNhatAi(NhanDienOptions o, TimeProvider gio)
{
    public const int DoanToiDa = 500;
    /// <summary>Cửa sổ cam dài nhất được nhận (mục 28.1).</summary>
    public static readonly TimeSpan CuaSoCamToiDa = TimeSpan.FromSeconds(60);
    /// <summary>Lớp phải giám sát chừng này mới xét <c>mat-tin-hieu</c> (mục 43.3).</summary>
    public static readonly TimeSpan GiamSatToiThieuMatTinHieu = TimeSpan.FromMinutes(2);
    /// <summary>Cộng thêm vào 2 × chu kỳ: hạn mẫu kế (mục 43.3, 44).</summary>
    public static readonly TimeSpan DuThemMauKe = TimeSpan.FromSeconds(30);
    const double TiLeCo = 0.8;
    /// <summary>Kiểm hợp lý hạ độ tin cậy về mức này (mục 43.3).</summary>
    public const double DoTinCayKhongHopLy = 0.5;

    static TimeSpan Giay(double s) => TimeSpan.FromSeconds(s);

    HocVienAi Lay(TrangThaiAiLop lop, string danhTinh, string? hoTen, DateTimeOffset now)
    {
        if (!lop.HocVien.TryGetValue(danhTinh, out var hv)) lop.HocVien[danhTinh] = hv = new HocVienAi(danhTinh, now);
        if (!string.IsNullOrEmpty(hoTen)) hv.HoTen = hoTen;
        return hv;
    }

    /// <summary>Chu kỳ màn hình học sinh đang chạy (mẫu gần nhất; chưa có thì ChuKyNheGiay).</summary>
    public double ChuKyCua(HocVienAi hv) => hv.MauChuKy ?? o.ChuKyNheGiay;

    /// <summary>Hạn chờ mẫu màn hình kế tiếp: 2 × chu kỳ + 30 s.</summary>
    public TimeSpan HanMauKe(HocVienAi hv) => Giay(2 * ChuKyCua(hv)) + DuThemMauKe;

    /// <summary>
    /// Kiểm hợp lý (mục 43.3): luật nhận ra màn hình học mà nhãn ngoài nhóm học → khac, 0; nhãn chơi đủ ngưỡng mà xác suất của nhãn
    /// không lớn nhất → hạ độ tin cậy về 0,5.
    /// </summary>
    public (string Nhan, double DoTinCay) KiemHopLy(MauManHinh m)
    {
        var nhan = m.Nhan ?? NhanAi.Khac;
        var dtc = m.DoTinCay ?? 0;
        if (m.Luat is { } luat && BacAi.LuatHoc.Contains(luat) && !NhanAi.HocTap.Contains(nhan)) return (NhanAi.Khac, 0);
        if (NhanAi.Choi.Contains(nhan) && dtc >= o.NguongChoi && m.XacSuat is { Count: > 0 } xs
            && xs.GetValueOrDefault(nhan) < xs.Values.Max())
            dtc = Math.Min(dtc, DoTinCayKhongHopLy);
        return (nhan, dtc);
    }

    /// <summary>Một mẫu màn hình (đã kiểm hợp lệ). Bậc "tat": là tín hiệu nhưng không có nhãn.</summary>
    public List<CanhBaoMoi> NhanManHinh(TrangThaiAiLop lop, string danhTinh, string? hoTen, MauManHinh mau, NguCanhAi nc)
    {
        var now = gio.GetUtcNow();
        lock (lop.Khoa)
        {
            var hv = Lay(lop, danhTinh, hoTen, now);
            hv.TinHieuCuoi = now;
            DatTab(hv, mau.TabAn, now);
            (hv.MauLuc, hv.MauBac, hv.MauLyDo, hv.MauChuKy) = (now, mau.Bac, mau.LyDo, mau.ChuKyGiay);
            hv.MatTinHieuManHinh = false;
            hv.Doi = true;
            var moi = new List<CanhBaoMoi>();
            if (mau.Bac == BacAi.Tat)
            {
                // Không có nhãn: màn hình không quyết định trạng thái; chuỗi "chơi liên tiếp" giữ nguyên (như ảnh chưa phân loại của v4).
                hv.Nhan = null;
                hv.ManHinhLuc = null;
            }
            else
            {
                var (nhan, dtc) = KiemHopLy(mau);
                (hv.Nhan, hv.DoTinCay, hv.TuKhoa, hv.Luat, hv.MoHinh, hv.ManHinhLuc, hv.NhanChuKy, hv.NhanBac) =
                    (nhan, dtc, mau.TuKhoa, mau.Luat, mau.MoHinh, now, mau.ChuKyGiay, mau.Bac);
                if (NhanAi.LaChoi(nhan, nc.LamGame) && dtc >= o.NguongChoi) hv.ChoiLienTiep++;
                else hv.ChoiLienTiep = 0;
                if (hv.ChoiLienTiep >= Math.Max(1, o.NguongChoiLienTiep) && DuocBao(hv, LoaiCanhBao.ManHinhChoi, now))
                    moi.Add(new CanhBaoMoi(danhTinh, hv.HoTen, LoaiCanhBao.ManHinhChoi,
                        $"Màn hình: {NhanCoTuKhoa(nhan, mau.TuKhoa)} — {hv.ChoiLienTiep} lần liên tiếp, " +
                        $"khoảng {ThoiLuong(hv.ChoiLienTiep * mau.ChuKyGiay)}",
                        nhan, dtc, mau.TuKhoa, mau.Luat, mau.MoHinh));
            }
            moi.AddRange(Danh(hv, nc, now));
            return moi;
        }
    }

    /// <summary>Một cửa sổ tín hiệu cam (đã kiểm hợp lệ). Mốc thời gian quy về giờ máy chủ: cửa sổ kết thúc lúc nhận.</summary>
    public List<CanhBaoMoi> NhanCam(TrangThaiAiLop lop, string danhTinh, string? hoTen, TinHieuCam c, NguCanhAi nc)
    {
        var now = gio.GetUtcNow();
        lock (lop.Khoa)
        {
            var hv = Lay(lop, danhTinh, hoTen, now);
            hv.TinHieuCuoi = now;
            hv.Doi = true;
            var dai = c.Tu is { } t && c.Den is { } d && d > t ? d - t : TimeSpan.Zero;
            if (dai > CuaSoCamToiDa) dai = CuaSoCamToiDa;
            var tu = now - dai;
            var thieu = c.Thieu ?? [];
            var soMauMat = c.SoMauMat ?? c.SoMau;
            hv.CamLuc = now;
            hv.CamTat = c.Tat;
            hv.CamBac = c.Bac;
            hv.CamThieu = thieu;
            bool Nua(int x, int soMau) => soMau > 0 && x > 0 && x * 2 >= soMau;
            hv.Cam = new CamDto(now.UtcDateTime, Nua(c.CoMat, c.SoMau), c.NhieuMat > 0, Nua(c.NhinNgoai, c.SoMau),
                Nua(c.NhamMat, soMauMat), c.DienThoai > 0, c.Tat);
            if (c.Tat is not null)
            {
                // Camera không phân tích: bỏ mọi luật camera.
                hv.KhongMatTu = hv.NhinNgoaiTu = hv.NhamMatTu = null;
                hv.DienThoai.Clear();
                hv.DienThoaiCuoi = false;
            }
            else
            {
                if (c.SoMau >= 2)
                {
                    hv.KhongMatTu = NoiMoc(hv.KhongMatTu, (double)(c.SoMau - c.CoMat) / c.SoMau, tu);
                    hv.NhinNgoaiTu = NoiMoc(hv.NhinNgoaiTu, (double)c.NhinNgoai / c.SoMau, tu);
                }
                // Nhắm mắt chỉ đo trên mẫu có landmarker (mục 43.2); bậc không có tín hiệu này → bỏ luật.
                if (thieu.Contains("nham-mat")) hv.NhamMatTu = null;
                else if (soMauMat >= (c.SoMauMat is null ? 2 : 1))
                    hv.NhamMatTu = NoiMoc(hv.NhamMatTu, (double)c.NhamMat / soMauMat, tu);
                if (thieu.Contains("dien-thoai"))
                {
                    hv.DienThoai.Clear();
                    hv.DienThoaiCuoi = false;
                }
                else
                {
                    if (c.DienThoai > 0) hv.DienThoai.Add((now, c.DienThoai));
                    if (c.SoMauDienThoai > 0 || c.DienThoai > 0) hv.DienThoaiCuoi = c.DienThoai > 0;
                }
            }
            return Danh(hv, nc, now);
        }
    }

    /// <summary>Cửa sổ đạt (tỉ lệ ≥ 0,8): giữ / đặt mốc; không đạt: xoá mốc.</summary>
    static DateTimeOffset? NoiMoc(DateTimeOffset? moc, double tiLe, DateTimeOffset tu) => tiLe >= TiLeCo ? moc ?? tu : null;

    public List<CanhBaoMoi> NhanTab(TrangThaiAiLop lop, string danhTinh, string? hoTen, bool an, NguCanhAi nc)
    {
        var now = gio.GetUtcNow();
        lock (lop.Khoa)
        {
            var hv = Lay(lop, danhTinh, hoTen, now);
            DatTab(hv, an, now);
            return Danh(hv, nc, now);
        }
    }

    static void DatTab(HocVienAi hv, bool an, DateTimeOffset now)
    {
        if (an == hv.TabAn) return;
        hv.TabAn = an;
        hv.TabAnTu = an ? now : null;
        hv.Doi = true;
    }

    /// <summary>
    /// Tính lại mọi học sinh (chu kỳ: hết hạn tín hiệu cũ, ngưỡng thời gian). Học sinh đang trong phòng mà chưa có dòng (lớp bật giám sát
    /// sau khi em đã vào, hoặc tắt rồi bật lại; em chặn /ai/* thì không bao giờ tự tạo dòng) cũng được tạo dòng để còn xét
    /// <c>mat-tin-hieu</c> (mục 43.3).
    /// </summary>
    public List<CanhBaoMoi> TinhLai(TrangThaiAiLop lop, NguCanhAi nc)
    {
        var now = gio.GetUtcNow();
        lock (lop.Khoa)
        {
            foreach (var d in nc.DangTrongPhong)
                if (d.StartsWith("hv-", StringComparison.Ordinal) && !lop.HocVien.ContainsKey(d)) Lay(lop, d, null, now);
            return [.. lop.HocVien.Values.ToList().SelectMany(hv => Danh(hv, nc, now))];
        }
    }

    /// <summary>Tính trạng thái, nối dòng thời gian, xét cảnh báo camera / tab của một học sinh. Gọi khi giữ khoá.</summary>
    List<CanhBaoMoi> Danh(HocVienAi hv, NguCanhAi nc, DateTimeOffset now)
    {
        var camHieuLuc = hv.Cam is not null && hv.CamTat is null && hv.CamLuc is { } cl && now - cl <= Giay(o.MatTinHieuGiay);
        var camCuoi = hv.CamLuc ?? now;
        bool Lau(DateTimeOffset? tu, double giay) => camHieuLuc && tu is { } t && camCuoi - t >= Giay(giay);
        var khongMatLau = Lau(hv.KhongMatTu, o.VangMatGiay);
        var nhinNgoaiLau = Lau(hv.NhinNgoaiTu, o.NhinNgoaiGiay);
        var nhamMatLau = Lau(hv.NhamMatTu, o.NhamMatGiay);
        hv.DienThoai.RemoveAll(x => now - x.Luc > Giay(o.DienThoaiCuaSoGiay));
        var soDienThoai = hv.CamTat is null ? hv.DienThoai.Sum(x => x.So) : 0;
        // Còn hiệu lực = tuổi ≤ 2 × chu kỳ của chính mẫu đó + 30 s (mục 43.3, 53): như hạn mẫu kế — mẫu kế hẹn chu kỳ SAU khi mẫu trước xong
        // (chờ ảnh bằng chứng + xử lý + OCR tới ~12 s), nên ở chu kỳ 10 s khoảng cách thật có thể > 20 s; không cộng thì nhãn chớp sang khong-ro.
        var manHinhHieuLuc = hv.Nhan is not null && hv.ManHinhLuc is { } ml && now - ml <= Giay(2 * hv.NhanChuKy) + DuThemMauKe;
        var manHinhHoc = manHinhHieuLuc && NhanAi.LaHoc(hv.Nhan, nc.LamGame);
        var coTinHieu = hv.TinHieuCuoi is { } th && now - th <= Giay(o.MatTinHieuGiay);
        var trongPhong = nc.DangTrongPhong.Contains(hv.DanhTinh);

        // mat-tin-hieu: đang trong phòng, lớp giám sát ≥ 2 phút, quá 2 × chu kỳ + 30 s không có mẫu màn hình nào.
        var mat = false;
        if (trongPhong && nc.GiamSatTu is { } gs && now - gs >= GiamSatToiThieuMatTinHieu)
        {
            var moc = hv.MauLuc ?? (gs > hv.TaoLuc ? gs : hv.TaoLuc);
            mat = now - moc > HanMauKe(hv);
        }
        if (mat != hv.MatTinHieuManHinh) { hv.MatTinHieuManHinh = mat; hv.Doi = true; }

        string tt;
        if (!trongPhong || !coTinHieu || khongMatLau) tt = TrangThaiAi.VangMat;
        else if (manHinhHieuLuc && NhanAi.LaChoi(hv.Nhan, nc.LamGame) && hv.DoTinCay >= o.NguongChoi) tt = TrangThaiAi.Choi;
        else if (manHinhHoc && !(camHieuLuc && (nhinNgoaiLau || nhamMatLau || hv.DienThoaiCuoi))) tt = TrangThaiAi.Hoc;
        else tt = TrangThaiAi.KhongRo;
        NoiDoan(hv, tt, now);

        var moi = new List<CanhBaoMoi>();
        if (!coTinHieu) return moi;
        void Bao(string loai, string lyDo)
        {
            if (DuocBao(hv, loai, now)) moi.Add(new CanhBaoMoi(hv.DanhTinh, hv.HoTen, loai, lyDo, null, null, [], null));
        }
        if (khongMatLau) Bao(LoaiCanhBao.KhongThayMat, $"Không thấy mặt trước camera {ThoiLuong(o.VangMatGiay)}");
        if (nhinNgoaiLau) Bao(LoaiCanhBao.NhinNgoai, $"Nhìn ra chỗ khác hơn {ThoiLuong(o.NhinNgoaiGiay)}");
        if (nhamMatLau) Bao(LoaiCanhBao.NhamMat, $"Nhắm mắt hơn {ThoiLuong(o.NhamMatGiay)}");
        if (soDienThoai >= Math.Max(1, o.DienThoaiSoLan))
            Bao(LoaiCanhBao.DienThoai, $"Có điện thoại trong tay ({soDienThoai} lần trong {ThoiLuong(o.DienThoaiCuaSoGiay)})");
        // Tab ẩn: chỉ khi màn hình (còn hiệu lực) không phải học, và AI màn hình của học sinh này không đang tắt
        // (mẫu gần nhất bậc "tat": làm bài ở cửa sổ khác là bình thường, mục 43.3).
        if (hv.TabAn && hv.TabAnTu is { } ta && now - ta >= Giay(o.TabAnGiay) && hv.MauBac != BacAi.Tat && !manHinhHoc)
            Bao(LoaiCanhBao.TabAn, $"Rời trang lớp học hơn {ThoiLuong(o.TabAnGiay)}, màn hình: " +
                (manHinhHieuLuc ? NhanCoTuKhoa(hv.Nhan, hv.TuKhoa) : "chưa có kết quả AI"));
        return moi;
    }

    static void NoiDoan(HocVienAi hv, string tt, DateTimeOffset now)
    {
        var luc = now.UtcDateTime;
        if (hv.TrangThai == tt && hv.Doan.Count > 0)
        {
            hv.Doan[^1] = hv.Doan[^1] with { Den = luc };
            return;
        }
        if (hv.Doan.Count > 0) hv.Doan[^1] = hv.Doan[^1] with { Den = luc };
        hv.TrangThai = tt;
        hv.TrangThaiTu = now;
        hv.Doan.Add(new DoanAi(luc, luc, tt));
        if (hv.Doan.Count > DoanToiDa) hv.Doan.RemoveRange(0, hv.Doan.Count - DoanToiDa);
        hv.Doi = true;
    }

    /// <summary>Mỗi (học sinh, loại) không báo lại trong ChanLapPhut.</summary>
    bool DuocBao(HocVienAi hv, string loai, DateTimeOffset now)
    {
        if (hv.DaBao.TryGetValue(loai, out var cuoi) && now - cuoi < TimeSpan.FromMinutes(o.ChanLapPhut)) return false;
        hv.DaBao[loai] = now;
        return true;
    }

    /// <summary>Bậc AI ở máy học sinh cho người dạy (mục 46).</summary>
    public static MayDto May(HocVienAi hv) => new(
        hv.MatTinHieuManHinh ? new MayManHinhDto(BacAi.Tat, BacAi.MatTinHieu, hv.MauChuKy)
            : hv.MauBac is { } b ? new MayManHinhDto(b, hv.MauLyDo, hv.MauChuKy) : null,
        hv.CamLuc is null ? null : new MayCamDto(hv.CamBac, hv.CamThieu, hv.CamTat));

    /// <summary>Dòng cho người dạy; <paramref name="doanTu"/>: chỉ lấy đoạn kết thúc sau lúc này (tin <c>ai</c> gọn).</summary>
    public static DongAi Dong(HocVienAi hv, DateTimeOffset? doanTu = null) => new(
        hv.DanhTinh, hv.TrangThai ?? TrangThaiAi.KhongRo, hv.TrangThaiTu.UtcDateTime,
        hv.Nhan is { } n && hv.ManHinhLuc is { } ml ? new ManHinhDto(n, Math.Round(hv.DoTinCay, 3), hv.TuKhoa, ml.UtcDateTime, hv.NhanBac) : null,
        hv.Cam, hv.TabAn,
        doanTu is { } tu ? [.. hv.Doan.Where(d => d.Den >= tu.UtcDateTime)] : [.. hv.Doan],
        May(hv));

    /// <summary>"trò chơi (roblox, minecraft)": tối đa 2 từ khoá.</summary>
    public static string NhanCoTuKhoa(string? nhan, IReadOnlyList<string>? tuKhoa) =>
        NhanAi.TiengViet(nhan) + (tuKhoa is { Count: > 0 } tk ? $" ({string.Join(", ", tk.Take(2))})" : "");

    /// <summary>"30 giây", "1 phút", "1,5 phút".</summary>
    public static string ThoiLuong(double giay) =>
        giay < 60 ? $"{So(giay)} giây" : $"{So(giay / 60)} phút";

    static string So(double x) => Math.Round(x, 1).ToString(System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
}
