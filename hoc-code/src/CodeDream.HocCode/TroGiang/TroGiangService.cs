using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using CodeDream.HocCode.AI;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.Services;
using Microsoft.Extensions.Options;

namespace CodeDream.HocCode.TroGiang;

public sealed record YeuCauHoi(
    string BaiId,
    string NgonNgu,          // id ngôn ngữ: python, cpp, java...
    string Code,
    string KetQuaCham,       // AC, WA ..., CE, RE, TLE, hoặc "chưa chạy"
    string? ThongBaoLoi,
    string CauHoi,
    bool GoiYThem,           // học sinh bấm "Gợi ý thêm" → lên một bậc
    bool TuNutNhanh = false, // từ nút bấm nhanh; kèm GoiYThem = nút "Gợi ý": chỉ trả gợi ý soạn sẵn, không gọi model
    bool PhanTich = false);  // nút "Phân tích lỗi sai": model đọc code, trả lời ở bậc 2 (chỉ ra chỗ sai, chưa nói cách sửa)

public sealed record TraLoi(
    string NoiDung,
    int Bac,
    bool ChuyenGiaoVien,
    bool TuBoNho,
    string NhaCungCap,
    string Model,
    bool CheDoThu,
    bool SoanSan = false);   // gợi ý giáo viên soạn sẵn, không gọi model

public sealed class HetHanMucException(string message) : Exception(message);

public sealed class TroGiangService(
    IProviderRegistry providers,
    IOptions<TroGiangOptions> options,
    BaiHocStore baiHoc,
    GoiYSoanSanStore goiYSoanSan,
    PhienStore phien,
    ThongKeToken thongKe,
    ILogger<TroGiangService> log)
{
    public const string NhacVietLai = "Câu trả lời trước của bạn đã đưa quá nhiều lời giải. Viết lại, chỉ gợi ý đúng bậc, không viết code.";
    // TODO: khi nối hàng chờ trợ giảng, đổi thành "Robo đã gửi câu hỏi cho thầy cô".
    public const string LoiChuyenGiaoVien = "Câu này thầy cô sẽ giúp em tốt hơn Robo! Em bấm \"Hỏi thầy cô\" hoặc giơ tay hỏi thầy cô trong lớp nhé.";
    public const string LoiTuChoi = "Robo chưa trả lời được câu này. Em hỏi về bài đang làm nhé, hoặc bấm \"Hỏi thầy cô\".";
    public const string LoiChuaCoGoiYSoanSan = "Lỗi này chưa có gợi ý soạn sẵn. Em bấm **Phân tích lỗi sai** để Robo đọc code của em nhé.";
    const string LoiChoGoiYThem = "Em thử làm theo gợi ý vừa rồi và sửa code trước đã nhé! Sửa xong mà vẫn chưa được thì bấm \"Gợi ý\" lần nữa.";

    readonly TroGiangOptions _opt = options.Value;
    readonly ConcurrentDictionary<string, string> _boNho = new();

    public TroGiangOptions CauHinh => _opt;

    /// <param name="hocVienId">Mã ẩn danh của học viên (cookie). Không gửi lên API.</param>
    /// <param name="ip">Chỉ dùng để chặn lạm dụng, không gửi lên API.</param>
    public async Task<TraLoi> HoiAsync(YeuCauHoi yc, string hocVienId, string? ip, CancellationToken ct = default)
    {
        var bai = baiHoc.Lay(yc.BaiId) ?? throw new ArgumentException("Không có bài học này.");
        if (yc.Code.Length > 20_000) throw new ArgumentException("Code quá dài.");
        var cauHoi = yc.CauHoi.Trim();
        if (cauHoi.Length > _opt.SoKyTuCauHoiToiDa) cauHoi = cauHoi[.._opt.SoKyTuCauHoiToiDa];
        if (cauHoi.Length == 0) cauHoi = "Vì sao bài của em chưa đúng?";

        var p = phien.LayHoacTao(hocVienId, bai.Id);
        if (_opt.DungGoiYSoanSan && yc.TuNutNhanh && yc.GoiYThem) return GoiYSoanSanTheoBac(bai, yc, p, cauHoi);
        int bac;
        bool choGoiYThem = false;
        List<TinNhan> lichSu;
        lock (p.Khoa)
        {
            // Bài nộp mới → phiên mới: lịch sử cũ không còn tác dụng, chỉ tốn token.
            var maBaiNop = Bam(yc.NgonNgu + "\n" + yc.Code + "\n" + yc.KetQuaCham);
            if (p.MaBaiNop != maBaiNop)
            {
                p.MaBaiNop = maBaiNop;
                p.LichSu.Clear();
                p.SoLanGoiYThem = 0;
                p.LanGoiYThemCuoi = null;
            }
            if (yc.GoiYThem)
            {
                // Bấm "Gợi ý thêm" liên tục mà không sửa code: chưa lên bậc, không gọi model.
                var now = phien.BayGio;
                if (p.LanGoiYThemCuoi is { } truoc && now - truoc < TimeSpan.FromSeconds(_opt.GiayChoGoiYThem)) choGoiYThem = true;
                else { p.SoLanGoiYThem++; p.LanGoiYThemCuoi = now; }
            }
            bac = yc.PhanTich ? Math.Min(2, Math.Clamp(bai.BacGoiYToiDa, 1, 4)) : TinhBac(bai, p.SoLanGoiYThem);
            lichSu = PromptBuilder.CatLichSu(p.LichSu, _opt.SoTinNhanLichSu);
        }

        var chon = ChonModelTraLoi(yc.KetQuaCham, bac);
        var nccTraLoi = providers.Lay(chon.NhaCungCap);
        TraLoi Tao(string noiDung, bool chuyen = false, bool tuBoNho = false) =>
            new(noiDung, bac, chuyen, tuBoNho, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);

        if (choGoiYThem)
        {
            thongKe.ChanBamLienTuc();
            return new TraLoi(LoiChoGoiYThem, bac, false, false, "he-thong", "", false, SoanSan: true);
        }

        // Lỗi hay gặp đã có gợi ý giáo viên soạn sẵn: trả luôn, 0 token, không tính hạn mức.
        if (_opt.DungGoiYSoanSan && yc.TuNutNhanh && goiYSoanSan.Tim(bai, yc.NgonNgu, yc.KetQuaCham, yc.ThongBaoLoi, bac) is { } g)
        {
            thongKe.GoiYSoanSan();
            GhiLichSu(p, cauHoi, g.NoiDung);
            return new TraLoi(g.NoiDung, bac, false, false, "soan-san", "", false, SoanSan: true);
        }

        // Cùng bài, cùng code, cùng câu hỏi, cùng bậc, chưa có lịch sử → trả câu đã lưu.
        var khoaBoNho = Bam($"{bai.Id}|{yc.NgonNgu}|{yc.Code}|{yc.KetQuaCham}|{yc.ThongBaoLoi}|{cauHoi}|{bac}|{chon.Model}");
        if (lichSu.Count == 0 && _boNho.TryGetValue(khoaBoNho, out var daLuu))
        {
            thongKe.TuBoNho();
            GhiLichSu(p, cauHoi, daLuu);
            return Tao(daLuu, tuBoNho: true);
        }

        if (!phien.ConHanMuc($"hv|{hocVienId}", _opt.SoCauMoiNgayMoiHocVien) ||
            (ip is not null && !phien.ConHanMuc($"ip|{ip}", _opt.SoCauMoiNgayMoiIp)))
            throw new HetHanMucException($"Hôm nay em đã hỏi đủ {_opt.SoCauMoiNgayMoiHocVien} câu rồi. Mai Robo giúp tiếp nhé!");

        string? luuY = null;
        // Hạn tổng cho cả câu: model chậm thì dừng sớm, không để học sinh chờ vài phút.
        using var han = CancellationTokenSource.CreateLinkedTokenSource(ct);
        han.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, _opt.GiayToiDaMotCau)));
        bool QuaHan() => han.IsCancellationRequested && !ct.IsCancellationRequested;
        for (int lan = 0; lan < 2; lan++)
        {
            KetQuaModel kq;
            try
            {
                while (true)
                {
                    try
                    {
                        kq = await nccTraLoi.GoiAsync(TaoYeuCauTraLoi(bai, yc.NgonNgu, yc.Code, yc.KetQuaCham, yc.ThongBaoLoi, bac, cauHoi, luuY, lichSu, chon), han.Token);
                        break;
                    }
                    catch (ModelException e) when ((e.TamThoi || e.GioiHan) && ModelDuPhong(chon) is { } duPhong)
                    {
                        // Model ở nấc này quá tải hoặc hết hạn mức: lùi xuống nấc dưới để học sinh không phải chờ.
                        log.LogWarning("{Model} chưa dùng được ({Loi}), lùi xuống {DuPhong}.", chon.Model, e.Message, duPhong.Model);
                        chon = duPhong;
                        nccTraLoi = providers.Lay(chon.NhaCungCap);
                    }
                }
            }
            catch (Exception e) when (e is ModelException || (e is OperationCanceledException && QuaHan()))
            {
                // Lỗi phía nhà cung cấp không tính vào hạn mức của học sinh.
                phien.HoanLai($"hv|{hocVienId}");
                if (ip is not null) phien.HoanLai($"ip|{ip}");
                if (e is ModelException) throw;
                log.LogWarning("{Model} trả lời quá {Giay}s, dừng câu này.", chon.Model, _opt.GiayToiDaMotCau);
                throw new ModelException($"{chon.Model} trả lời quá lâu.", false, e, tamThoi: true, thuLaiDuoc: false);
            }
            thongKe.Ghi("trả lời", nccTraLoi.Ten, chon.Model, kq);

            if (kq.BiTuChoi || string.IsNullOrWhiteSpace(kq.NoiDung)) return Tao(LoiTuChoi);

            bool lo;
            if (KiemTraDapAn.QuaNhieuCode(kq.NoiDung, bac)) lo = true;
            else if (!CanKiemTraBangModel(kq.NoiDung)) lo = false;
            else
            {
                try
                {
                    var ncc = providers.Lay(_opt.NhaCungCap);
                    var kqKiemTra = await ncc.GoiAsync(TaoYeuCauKiemTra(bai, bac, kq.NoiDung), han.Token);
                    thongKe.Ghi("kiểm tra", ncc.Ten, _opt.ModelRe, kqKiemTra);
                    lo = DocKiemTra(kqKiemTra);
                }
                catch (Exception e) when (e is ModelException || (e is OperationCanceledException && QuaHan()))
                {
                    // Không kiểm tra được (lỗi hoặc quá hạn) thì không hiện câu trả lời.
                    log.LogWarning(e, "Không gọi được model kiểm tra.");
                    thongKe.ChuyenGiaoVien();
                    return Tao(LoiChuyenGiaoVien, chuyen: true);
                }
            }

            if (!lo)
            {
                GhiLichSu(p, cauHoi, kq.NoiDung);
                if (lichSu.Count == 0) LuuBoNho(khoaBoNho, kq.NoiDung);
                return Tao(kq.NoiDung);
            }

            thongKe.VietLai();
            luuY = NhacVietLai;
        }

        thongKe.ChuyenGiaoVien();
        return Tao(LoiChuyenGiaoVien, chuyen: true);
    }

    // ---------- Các bước dùng chung cho chat và bộ kiểm thử theo lô ----------

    public static int TinhBac(BaiHoc bai, int soLanGoiYThem) => Math.Min(1 + soLanGoiYThem, Math.Clamp(bai.BacGoiYToiDa, 1, 4));

    /// <summary>
    /// Chia câu hỏi vào 3 nấc model:
    /// Rẻ = lỗi cú pháp, gợi ý bậc 1 (chỉ đặt câu hỏi gợi mở);
    /// Mạnh = lỗi quá thời gian (cần nghĩ về độ phức tạp), gợi ý bậc 4 (giả mã, phải đúng mà không lộ lời giải);
    /// Vừa = còn lại (gợi ý bậc 2–3).
    /// </summary>
    public static NacModel ChonNac(string ketQuaCham, int bac)
    {
        if (ketQuaCham.StartsWith("TLE", StringComparison.OrdinalIgnoreCase)) return NacModel.Manh;
        if (ketQuaCham.StartsWith("CE", StringComparison.OrdinalIgnoreCase)) return NacModel.Re;
        return bac switch { <= 1 => NacModel.Re, >= 4 => NacModel.Manh, _ => NacModel.Vua };
    }

    public ChonModel ChonModelTraLoi(string ketQuaCham, int bac) =>
        _opt.Chon(_opt.ChiaNacModel ? ChonNac(ketQuaCham, bac) : NacModel.Vua);

    /// <summary>Nấc ngay dưới (Mạnh → Vừa → Rẻ) khi model đang dùng quá tải; null nếu đã ở nấc thấp nhất.</summary>
    public ChonModel? ModelDuPhong(ChonModel dangDung)
    {
        string[] thuTu = [_opt.ModelManh, _opt.ModelVua, _opt.ModelRe];
        var i = Array.IndexOf(thuTu, dangDung.Model);
        if (i < 0) return null;
        var duoi = thuTu.Skip(i + 1).FirstOrDefault(m => !string.IsNullOrWhiteSpace(m) && m != dangDung.Model);
        return duoi is null ? null : new ChonModel { NhaCungCap = dangDung.NhaCungCap, Model = duoi };
    }

    /// <summary>
    /// Mức suy nghĩ theo loại câu: lỗi cú pháp và câu gợi ý đầu chỉ cần nghĩ ít;
    /// quá thời gian (cần nghĩ về độ phức tạp) và gợi ý sâu thì nghĩ nhiều hơn.
    /// </summary>
    public static string ChonEffort(string ketQuaCham, int bac) => ketQuaCham switch
    {
        _ when ketQuaCham.StartsWith("CE", StringComparison.OrdinalIgnoreCase) => "low",
        _ when ketQuaCham.StartsWith("TLE", StringComparison.OrdinalIgnoreCase) => "high",
        _ when bac >= 3 => "medium",
        _ => "low",
    };

    public YeuCauModel TaoYeuCauTraLoi(BaiHoc bai, string ngonNgu, string code, string ketQuaCham, string? thongBaoLoi,
        int bac, string cauHoi, string? luuY, IReadOnlyList<TinNhan> lichSu, ChonModel chon)
    {
        var tin = new List<TinNhan>(lichSu)
        {
            new(true, PromptBuilder.TinNhanHienTai(bai, TenNgonNgu(ngonNgu), code, ketQuaCham, thongBaoLoi, bac, cauHoi, luuY, _opt.SoDongCodeToiDa)),
        };
        return new YeuCauModel(chon.Model, PromptBuilder.HuongDan(_opt.NgonNguHuongDan), PromptBuilder.NguCanhBai(bai), tin, _opt.MaxTokensTraLoi,
            Effort: _opt.ChinhEffortTheoLoaiCau ? ChonEffort(ketQuaCham, bac) : null);
    }

    /// <summary>Câu ngắn và không có code thì không cần model đọc lại (bớt một lượt gọi).</summary>
    public bool CanKiemTraBangModel(string traLoi) =>
        !(_opt.BoQuaKiemTraCauNganKhongCode
          && !KiemTraDapAn.CoCode(traLoi)
          && traLoi.Split((char[])[' ', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).Length <= _opt.SoChuCauNgan);

    /// <summary>Lớp chặn 2: model rẻ đọc lại câu trả lời, trả JSON.</summary>
    public YeuCauModel TaoYeuCauKiemTra(BaiHoc bai, int bac, string traLoi) => new(
        _opt.ModelRe,
        PromptBuilder.HuongDanKiemTraTheo(_opt.NgonNguHuongDan),
        PromptBuilder.NguCanhBai(bai),
        [new(true, $"<bac_goi_y>{bac}</bac_goi_y>\n<tra_loi>\n{traLoi}\n</tra_loi>")],
        _opt.MaxTokensKiemTra,
        [new("lo_loi_giai", "boolean")],  // chỉ một trường true/false: ít token ra nhất
        Effort: "minimal");               // Gemini: 0 token suy nghĩ (đo được 118 → 0 so với "low")

    public static bool DocKiemTra(KetQuaModel kq) => kq.BiTuChoi || KiemTraDapAn.DocKetQuaLo(kq.NoiDung);

    // Tên hiển thị gửi cho model; id lạ thì gửi nguyên id (đã giới hạn độ dài).
    static string TenNgonNgu(string id) => id.ToLowerInvariant() switch
    {
        "python" => "Python 3", "cpp" => "C++17", "c" => "C", "java" => "Java",
        "javascript" => "JavaScript (Node.js)", "csharp" => "C#", "go" => "Go",
        _ => id.Length > 30 ? id[..30] : id,
    };

    // Lịch sử chỉ lưu câu hỏi ngắn và câu trả lời, không lưu cả code: lượt sau đã gửi code mới nhất.
    /// <summary>
    /// Nút "Gợi ý": chỉ dùng gợi ý giáo viên soạn sẵn, 0 token. Mỗi lần bấm lên một bậc (tới bậc tối đa của bài),
    /// sửa code không làm tụt bậc; đổi loại lỗi (WA → TLE...) thì bắt đầu lại từ bậc 1.
    /// Bấm lại khi chưa sửa code thì phải chờ GiayChoGoiYThem giây.
    /// </summary>
    TraLoi GoiYSoanSanTheoBac(BaiHoc bai, YeuCauHoi yc, Phien p, string cauHoi)
    {
        var loai = yc.KetQuaCham.Split(' ', 2)[0].ToUpperInvariant();
        var maCode = Bam(yc.NgonNgu + "\n" + yc.Code + "\n" + yc.KetQuaCham);
        var toiDa = Math.Clamp(bai.BacGoiYToiDa, 1, 4);
        int bac;
        lock (p.Khoa)
        {
            if (p.LoaiLoiSoanSan != loai) { p.LoaiLoiSoanSan = loai; p.SoLanSoanSan = 0; p.LanSoanSanCuoi = null; p.MaCodeSoanSan = null; }
            var now = phien.BayGio;
            if (p.LanSoanSanCuoi is { } truoc && p.MaCodeSoanSan == maCode && now - truoc < TimeSpan.FromSeconds(_opt.GiayChoGoiYThem))
            {
                thongKe.ChanBamLienTuc();
                return new TraLoi(LoiChoGoiYThem, Math.Min(p.SoLanSoanSan, toiDa), false, false, "he-thong", "", false, SoanSan: true);
            }
            bac = Math.Min(1 + p.SoLanSoanSan, toiDa);
        }
        // Thiếu đúng bậc này thì lùi dần xuống bậc thấp hơn còn có gợi ý.
        GoiYSoanSan? g = null;
        for (int b = bac; b >= 1 && g is null; b--) g = goiYSoanSan.Tim(bai, yc.NgonNgu, yc.KetQuaCham, yc.ThongBaoLoi, b);
        if (g is null) return new TraLoi(LoiChuaCoGoiYSoanSan, bac, false, false, "he-thong", "", false, SoanSan: true);
        lock (p.Khoa)
        {
            p.SoLanSoanSan = Math.Min(p.SoLanSoanSan + 1, toiDa);
            p.LanSoanSanCuoi = phien.BayGio;
            p.MaCodeSoanSan = maCode;
        }
        thongKe.GoiYSoanSan();
        GhiLichSu(p, cauHoi, g.NoiDung);
        return new TraLoi(g.NoiDung, g.Bac, false, false, "soan-san", "", false, SoanSan: true);
    }

    static void GhiLichSu(Phien p, string cauHoi, string traLoi)
    {
        lock (p.Khoa)
        {
            p.LichSu.Add(new(true, cauHoi));
            p.LichSu.Add(new(false, traLoi));
        }
    }

    void LuuBoNho(string khoa, string traLoi)
    {
        if (_boNho.Count >= _opt.SoCauTraLoiLuuSan) _boNho.Clear();
        _boNho[khoa] = traLoi;
    }

    static string Bam(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
}
