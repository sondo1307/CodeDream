using CodeDream.HocCode.AI;

namespace CodeDream.HocCode.TroGiang;

/// <summary>Cấu hình "TroGiang" trong appsettings.</summary>
public sealed class TroGiangOptions
{
    /// <summary>Model trả lời học sinh.</summary>
    public ChonModel TraLoi { get; set; } = new() { NhaCungCap = "gemini", Model = "gemini-3.8-flash" };
    /// <summary>Model rẻ đọc lại câu trả lời để chặn lộ lời giải.</summary>
    public ChonModel KiemTra { get; set; } = new() { NhaCungCap = "gemini", Model = "gemini-3.1-flash-lite" };
    /// <summary>Model trả lời riêng cho lỗi cú pháp (CE); null = dùng TraLoi. Lỗi đơn giản không cần model mạnh.</summary>
    public ChonModel? TraLoiLoiCuPhap { get; set; }

    public int MaxTokensTraLoi { get; set; } = 1500;
    public int MaxTokensKiemTra { get; set; } = 400;

    /// <summary>Số tin nhắn gần nhất gửi kèm. Lịch sử dài là chỗ tốn token nhất của chat.</summary>
    public int SoTinNhanLichSu { get; set; } = 8;
    /// <summary>Code dài hơn thì chỉ gửi đoạn quanh dòng lỗi.</summary>
    public int SoDongCodeToiDa { get; set; } = 300;
    public int SoKyTuCauHoiToiDa { get; set; } = 500;

    public int SoCauMoiNgayMoiHocVien { get; set; } = 30;
    public int SoCauMoiNgayMoiIp { get; set; } = 100;

    /// <summary>Bỏ lượt kiểm tra bằng model cho câu bậc 1 không có code (chỉ là câu hỏi gợi mở).</summary>
    public bool BoQuaKiemTraBac1KhongCode { get; set; } = true;
    /// <summary>Số câu trả lời lưu sẵn: cùng bài, cùng code, cùng câu hỏi thì không gọi lại model.</summary>
    public int SoCauTraLoiLuuSan { get; set; } = 2000;
}
