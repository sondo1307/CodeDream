using CodeDream.HocCode.AI;

namespace CodeDream.HocCode.TroGiang;

public enum NacModel { Re, Vua, Manh }

/// <summary>Cấu hình "TroGiang" trong appsettings.</summary>
public sealed class TroGiangOptions
{
    /// <summary>
    /// Nhà cung cấp mặc định cho các nấc. "tu-dong": bên đã điền key trong api-keys.json.
    /// Mỗi ô model có thể ghi kèm nhà cung cấp riêng dạng "claude:claude-haiku-5-5" để ghép nhiều bên.
    /// </summary>
    public string NhaCungCap { get; set; } = "gemini";
    /// <summary>Nấc Rẻ: lỗi cú pháp, gợi ý bậc 1. Để trống = lấy từ api-keys.json hoặc mặc định.</summary>
    public string ModelRe { get; set; } = "";
    /// <summary>Nấc Vừa: gợi ý bậc 2–3, chấm điểm trong bộ kiểm thử.</summary>
    public string ModelVua { get; set; } = "";
    /// <summary>Nấc Mạnh: gợi ý bậc 4 (giả mã) và lỗi quá thời gian (cần nghĩ về độ phức tạp).</summary>
    public string ModelManh { get; set; } = "";
    /// <summary>Lượt kiểm tra lộ lời giải. Để trống = dùng nấc Rẻ.</summary>
    public string ModelKiemTra { get; set; } = "";
    /// <summary>false: mọi câu trả lời dùng nấc Vừa (chỉ còn mức suy nghĩ thay đổi theo loại câu).</summary>
    public bool ChiaNacModel { get; set; } = true;
    /// <summary>Đặt mức suy nghĩ theo loại câu: CE/gợi ý đầu = low, gợi ý sâu = medium, TLE = high.</summary>
    public bool ChinhEffortTheoLoaiCau { get; set; } = true;
    /// <summary>Lỗi hay gặp đã có gợi ý giáo viên soạn sẵn thì trả luôn, không gọi model.</summary>
    public bool DungGoiYSoanSan { get; set; } = true;
    /// <summary>
    /// "vi" (mặc định) hoặc "en": hướng dẫn hệ thống bằng tiếng Anh, Robo vẫn trả lời tiếng Việt.
    /// Đo ngày 05/11/2026 với Gemini Flash-Lite: "en" chỉ bớt ~8% token vào (803 → 736/lượt)
    /// nhưng tỷ lệ đạt bộ kiểm thử giảm 100% → 60% (5 ca), nên giữ "vi".
    /// </summary>
    public string NgonNguHuongDan { get; set; } = "vi";
    /// <summary>Bấm "Gợi ý thêm" liên tục với cùng một bài nộp: phải chờ bấy nhiêu giây (hoặc sửa code) mới lên bậc.</summary>
    public int GiayChoGoiYThem { get; set; } = 20;
    /// <summary>
    /// Bật giới hạn "Phân tích lỗi sai" cho mỗi học viên ở mỗi bài (0 = không giới hạn). Chỉ tính lần phân tích mới:
    /// nhắc lại phân tích cũ khi kết quả chạy y hệt và lần gọi model bị lỗi không tính.
    /// Khi <see cref="GioiHanPhanTichTheoSao"/> bật thì số lần theo độ khó của bài, con số ở đây chỉ dùng khi tắt.
    /// </summary>
    public int SoLanPhanTichMoiBai { get; set; } = 2;
    /// <summary>Số lần phân tích mỗi bài = max(1, số sao − 1): bài 1–2 sao 1 lần, 3 sao 2 lần, 5 sao 4 lần.</summary>
    public bool GioiHanPhanTichTheoSao { get; set; } = true;

    /// <summary>Số lần "Phân tích lỗi sai" tối đa ở bài này; 0 = không giới hạn.</summary>
    public int SoLanPhanTich(int doKho) =>
        SoLanPhanTichMoiBai <= 0 ? 0 : GioiHanPhanTichTheoSao ? Math.Max(1, doKho - 1) : SoLanPhanTichMoiBai;
    /// <summary>
    /// Tổng thời gian tối đa cho một câu hỏi (gọi model, thử lại, lùi nấc, kiểm tra lộ lời giải).
    /// Quá hạn thì báo học sinh thử lại thay vì để "Robo đang suy nghĩ…" treo mãi.
    /// </summary>
    public int GiayToiDaMotCau { get; set; } = 40;

    public int MaxTokensTraLoi { get; set; } = 3000;
    /// <summary>Lượt kiểm tra chỉ trả về {"lo_loi_giai": true/false}; phần dư là chỗ cho model suy nghĩ ngắn.</summary>
    public int MaxTokensKiemTra { get; set; } = 200;
    /// <summary>Lượt chấm điểm của bộ kiểm thử (có thêm nhận xét).</summary>
    public int MaxTokensChamDiem { get; set; } = 800;

    /// <summary>Số tin nhắn gần nhất gửi kèm. Lịch sử dài là chỗ tốn token nhất của chat.</summary>
    public int SoTinNhanLichSu { get; set; } = 12;
    /// <summary>Code dài hơn thì chỉ gửi đoạn quanh dòng lỗi.</summary>
    public int SoDongCodeToiDa { get; set; } = 300;
    public int SoKyTuCauHoiToiDa { get; set; } = 500;

    public int SoCauMoiNgayMoiHocVien { get; set; } = 30;
    public int SoCauMoiNgayMoiIp { get; set; } = 100;

    /// <summary>Bỏ lượt kiểm tra bằng model cho câu trả lời ngắn và không có code.</summary>
    public bool BoQuaKiemTraCauNganKhongCode { get; set; } = true;
    public int SoChuCauNgan { get; set; } = 60;
    /// <summary>Số câu trả lời lưu sẵn: cùng bài, cùng code, cùng câu hỏi thì không gọi lại model.</summary>
    public int SoCauTraLoiLuuSan { get; set; } = 2000;

    public string ModelCua(NacModel nac) => nac switch { NacModel.Re => ModelRe, NacModel.Manh => ModelManh, _ => ModelVua };
    public ChonModel Chon(NacModel nac) => Tach(ModelCua(nac));
    public ChonModel ChonKiemTra() => Tach(string.IsNullOrWhiteSpace(ModelKiemTra) ? ModelRe : ModelKiemTra);

    /// <summary>
    /// "claude:claude-haiku-5-5" → nhà cung cấp "claude", model "claude-haiku-5-5"; không có tiền tố thì dùng <see cref="NhaCungCap"/>.
    /// Dấu ":" sau dấu "/" thuộc tên model (OpenRouter: "qwen/qwen3-coder:free"), không phải tiền tố.
    /// </summary>
    public ChonModel Tach(string model)
    {
        var i = model.IndexOf(':');
        return CoTienTo(model)
            ? new() { NhaCungCap = model[..i].Trim(), Model = model[(i + 1)..].Trim() }
            : new() { NhaCungCap = NhaCungCap, Model = model.Trim() };
    }

    /// <summary>Ô model có ghi kèm nhà cung cấp ("claude:claude-haiku-5-5") không.</summary>
    public bool CoTienTo(string model) => model.IndexOf(':') is var i && i > 0 && !model.AsSpan(0, i).Contains('/');

    public TroGiangOptions Sao() => (TroGiangOptions)MemberwiseClone();
}
