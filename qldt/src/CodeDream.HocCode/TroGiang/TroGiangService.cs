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
    string Code,
    string KetQuaCham,       // AC, WA ..., CE, RE, TLE, hoặc "chưa chạy"
    string? ThongBaoLoi,
    string CauHoi,
    bool GoiYThem);          // học sinh bấm "Gợi ý thêm" → lên một bậc

public sealed record TraLoi(
    string NoiDung,
    int Bac,
    bool ChuyenGiaoVien,
    bool TuBoNho,
    string NhaCungCap,
    string Model,
    bool CheDoThu);

public sealed class HetHanMucException(string message) : Exception(message);

public sealed class TroGiangService(
    IProviderRegistry providers,
    IOptions<TroGiangOptions> options,
    BaiHocStore baiHoc,
    PhienStore phien,
    ThongKeToken thongKe,
    ILogger<TroGiangService> log)
{
    const string NhacVietLai = "Câu trả lời trước của bạn đã đưa quá nhiều lời giải. Viết lại, chỉ gợi ý đúng bậc, không viết code.";
    // TODO: khi nối hàng chờ trợ giảng, đổi thành "Robo đã gửi câu hỏi cho thầy cô".
    const string LoiChuyenGiaoVien = "Câu này thầy cô sẽ giúp em tốt hơn Robo! Em bấm \"Hỏi thầy cô\" hoặc giơ tay hỏi thầy cô trong lớp nhé.";
    const string LoiTuChoi = "Robo chưa trả lời được câu này. Em hỏi về bài đang làm nhé, hoặc bấm \"Hỏi thầy cô\".";

    readonly TroGiangOptions _opt = options.Value;
    readonly ConcurrentDictionary<string, string> _boNho = new();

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
        int bac;
        List<TinNhan> lichSu;
        lock (p.Khoa)
        {
            // Bài nộp mới → phiên mới: lịch sử cũ không còn tác dụng, chỉ tốn token.
            var maBaiNop = Bam(yc.Code + "\n" + yc.KetQuaCham);
            if (p.MaBaiNop != maBaiNop)
            {
                p.MaBaiNop = maBaiNop;
                p.LichSu.Clear();
                p.SoLanGoiYThem = 0;
            }
            if (yc.GoiYThem) p.SoLanGoiYThem++;
            bac = Math.Min(1 + p.SoLanGoiYThem, Math.Clamp(bai.BacGoiYToiDa, 1, 4));
            lichSu = PromptBuilder.CatLichSu(p.LichSu, _opt.SoTinNhanLichSu);
        }

        var chon = ChonModelTraLoi(yc.KetQuaCham);
        var nccTraLoi = providers.Lay(chon.NhaCungCap);

        // Cùng bài, cùng code, cùng câu hỏi, cùng bậc, chưa có lịch sử → trả câu đã lưu.
        var khoaBoNho = Bam($"{bai.Id}|{yc.Code}|{yc.KetQuaCham}|{yc.ThongBaoLoi}|{cauHoi}|{bac}|{chon.Model}");
        if (lichSu.Count == 0 && _boNho.TryGetValue(khoaBoNho, out var daLuu))
        {
            thongKe.TuBoNho();
            GhiLichSu(p, cauHoi, daLuu);
            return new TraLoi(daLuu, bac, false, true, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);
        }

        if (!phien.ConHanMuc($"hv|{hocVienId}", _opt.SoCauMoiNgayMoiHocVien) ||
            (ip is not null && !phien.ConHanMuc($"ip|{ip}", _opt.SoCauMoiNgayMoiIp)))
            throw new HetHanMucException($"Hôm nay em đã hỏi đủ {_opt.SoCauMoiNgayMoiHocVien} câu rồi. Mai Robo giúp tiếp nhé!");

        string? luuY = null;
        for (int lan = 0; lan < 2; lan++)
        {
            var tin = new List<TinNhan>(lichSu)
            {
                new(true, PromptBuilder.TinNhanHienTai(bai, yc.Code, yc.KetQuaCham, yc.ThongBaoLoi, bac, cauHoi, luuY, _opt.SoDongCodeToiDa)),
            };
            KetQuaModel kq;
            try
            {
                kq = await nccTraLoi.GoiAsync(new YeuCauModel(
                    chon.Model, PromptBuilder.HuongDanHeThong, PromptBuilder.NguCanhBai(bai), tin, _opt.MaxTokensTraLoi), ct);
            }
            catch (ModelException)
            {
                // Lỗi phía nhà cung cấp không tính vào hạn mức của học sinh.
                phien.HoanLai($"hv|{hocVienId}");
                if (ip is not null) phien.HoanLai($"ip|{ip}");
                throw;
            }
            thongKe.Ghi("trả lời", nccTraLoi.Ten, chon.Model, kq);

            if (kq.BiTuChoi || string.IsNullOrWhiteSpace(kq.NoiDung))
                return new TraLoi(LoiTuChoi, bac, false, false, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);

            bool lo;
            if (KiemTraDapAn.QuaNhieuCode(kq.NoiDung, bac)) lo = true;
            else if (_opt.BoQuaKiemTraBac1KhongCode && bac == 1 && !KiemTraDapAn.CoCode(kq.NoiDung)) lo = false;
            else
            {
                try { lo = await LoLoiGiaiAsync(bai, bac, kq.NoiDung, ct); }
                catch (ModelException e)
                {
                    // Không kiểm tra được thì không hiện câu trả lời.
                    log.LogWarning(e, "Không gọi được model kiểm tra.");
                    thongKe.ChuyenGiaoVien();
                    return new TraLoi(LoiChuyenGiaoVien, bac, true, false, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);
                }
            }

            if (!lo)
            {
                GhiLichSu(p, cauHoi, kq.NoiDung);
                if (lichSu.Count == 0) LuuBoNho(khoaBoNho, kq.NoiDung);
                return new TraLoi(kq.NoiDung, bac, false, false, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);
            }

            thongKe.VietLai();
            luuY = NhacVietLai;
        }

        thongKe.ChuyenGiaoVien();
        return new TraLoi(LoiChuyenGiaoVien, bac, true, false, nccTraLoi.Ten, chon.Model, nccTraLoi.LaCheDoThu);
    }

    /// <summary>Cho bộ kiểm thử đặt sẵn bậc gợi ý mà không tốn lượt gọi model.</summary>
    internal void DatSoLanGoiYThem(string hocVienId, YeuCauHoi yc, int soLan)
    {
        var p = phien.LayHoacTao(hocVienId, yc.BaiId);
        lock (p.Khoa)
        {
            p.MaBaiNop = Bam(yc.Code + "\n" + yc.KetQuaCham);
            p.SoLanGoiYThem = soLan;
        }
    }

    /// <summary>Lớp chặn 2: model rẻ đọc lại câu trả lời, trả JSON.</summary>
    internal async Task<bool> LoLoiGiaiAsync(BaiHoc bai, int bac, string traLoi, CancellationToken ct)
    {
        var ncc = providers.Lay(_opt.KiemTra.NhaCungCap);
        var kq = await ncc.GoiAsync(new YeuCauModel(
            _opt.KiemTra.Model,
            PromptBuilder.HuongDanKiemTra,
            PromptBuilder.NguCanhBai(bai),
            [new(true, $"<bac_goi_y>{bac}</bac_goi_y>\n<tra_loi>\n{traLoi}\n</tra_loi>")],
            _opt.MaxTokensKiemTra,
            [new("lo_loi_giai", "boolean"), new("ly_do", "string")]), ct);
        thongKe.Ghi("kiểm tra", ncc.Ten, _opt.KiemTra.Model, kq);
        return kq.BiTuChoi || KiemTraDapAn.DocKetQuaLo(kq.NoiDung);
    }

    ChonModel ChonModelTraLoi(string ketQuaCham) =>
        _opt.TraLoiLoiCuPhap is { } re && ketQuaCham.StartsWith("CE", StringComparison.OrdinalIgnoreCase) ? re : _opt.TraLoi;

    // Lịch sử chỉ lưu câu hỏi ngắn và câu trả lời, không lưu cả code: lượt sau đã gửi code mới nhất.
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
