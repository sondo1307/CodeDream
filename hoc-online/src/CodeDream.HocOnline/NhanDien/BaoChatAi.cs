using System.Security.Cryptography;
using System.Text;
using CodeDream.HocOnline.Lop;

namespace CodeDream.HocOnline.NhanDien;

/// <summary>
/// (v6, mục 45) Cảnh báo AI vào khung chat của lớp, chỉ người dạy thấy (phạm vi <see cref="LuatChat.NguoiDay"/>, người gửi
/// <see cref="LuatChat.TroLyAi"/>). Chỉ cảnh báo MỚI tạo vào hàng chờ (đánh giá Đúng / Sai, cập nhật ảnh không tạo tin). Hàng chờ của lớp
/// được gộp thành một tin khi cảnh báo cũ nhất đã chờ ≥ ChatGomGiay và lớp gửi chưa tới ChatToiDaMoiPhut tin AI trong 60 s gần nhất —
/// không mất cảnh báo, chỉ gộp. Hàng chờ nằm trong <see cref="TrangThaiAiLop"/>: tắt giám sát / kết thúc lớp là bỏ; tắt baoChat thì
/// <see cref="Bo"/>. Chế độ chat của lớp (kể cả tắt) không ảnh hưởng tin AI. Không ảnh, không chữ OCR trong chat.
/// </summary>
public static class BaoChatAi
{
    /// <summary>Liệt kê tối đa chừng này cảnh báo trong nội dung một tin.</summary>
    public const int LietKeToiDa = 20;
    /// <summary>Trường canhBao của một tin giữ tối đa chừng này cảnh báo.</summary>
    public const int CanhBaoMotTinToiDa = 200;
    static readonly TimeSpan MotPhut = TimeSpan.FromMinutes(1);

    /// <summary>Thêm cảnh báo mới vào hàng chờ chat của lớp.</summary>
    public static void Them(TrangThaiAiLop ai, CanhBaoAi cb, DateTimeOffset now)
    {
        lock (ai.Khoa) ai.ChatCho.Add((cb, now));
    }

    /// <summary>Bỏ hàng chờ (tắt baoChat).</summary>
    public static void Bo(TrangThaiAiLop ai)
    {
        lock (ai.Khoa) ai.ChatCho.Clear();
    }

    /// <summary>
    /// Đủ điều kiện thì gộp cả hàng chờ thành một tin (xoá hàng chờ, ghi lần gửi), không thì null. Người gọi lưu
    /// (<see cref="KhoChat.Them"/>) rồi gửi topic <c>chat</c> tới người dạy.
    /// </summary>
    public static TinNhan? LayTin(TrangThaiAiLop ai, NhanDienOptions o, DateTimeOffset now)
    {
        List<CanhBaoAi> ds;
        lock (ai.Khoa)
        {
            if (ai.ChatCho.Count == 0) return null;
            if (now - ai.ChatCho.Min(x => x.Luc) < TimeSpan.FromSeconds(o.ChatGomGiay)) return null;
            ai.ChatDaGui.RemoveAll(t => now - t >= MotPhut);
            if (ai.ChatDaGui.Count >= Math.Max(1, o.ChatToiDaMoiPhut)) return null;
            ds = [.. ai.ChatCho.OrderBy(x => x.Luc).Select(x => x.CanhBao)];
            ai.ChatCho.Clear();
            ai.ChatDaGui.Add(now);
        }
        return TaoTin(ds, now);
    }

    public static TinNhan TaoTin(IReadOnlyList<CanhBaoAi> ds, DateTimeOffset now) => new(
        Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8)), now.UtcDateTime, LuatChat.TroLyAi, NoiDung(ds), LuatChat.NguoiDay, null,
        [.. ds.Take(CanhBaoMotTinToiDa).Select(c => new CanhBaoTrongTin(c.Id, c.DanhTinh, Ten(c), c.Loai, c.LyDo))]);

    static string Ten(CanhBaoAi c) => string.IsNullOrWhiteSpace(c.HoTen) ? "Học sinh" : c.HoTen;

    /// <summary>
    /// 1 cảnh báo: "{hoTen} — {lyDo}". Nhiều: "{n} cảnh báo AI: {hoTen1} ({loaiNgan1}); …" (tối đa 20, thừa thì "… và {k} cảnh báo khác"),
    /// không quá <see cref="LuatChat.DaiToiDa"/> ký tự.
    /// </summary>
    public static string NoiDung(IReadOnlyList<CanhBaoAi> ds)
    {
        if (ds.Count == 1) return CatDai($"{Ten(ds[0])} — {ds[0].LyDo}", LuatChat.DaiToiDa);
        var dau = $"{ds.Count} cảnh báo AI: ";
        var phan = ds.Select(c => $"{Ten(c)} ({LoaiNgan(c)})").ToList();
        // Lấy nhiều mục nhất (≤ 20) mà cả tin (kèm đuôi "… và k cảnh báo khác" nếu thiếu) vẫn ≤ 1000 ký tự.
        for (var n = Math.Min(LietKeToiDa, phan.Count); n >= 1; n--)
        {
            var sb = new StringBuilder(dau).Append(string.Join("; ", phan.Take(n)));
            if (n < phan.Count) sb.Append($" … và {phan.Count - n} cảnh báo khác");
            if (sb.Length <= LuatChat.DaiToiDa) return sb.ToString();
        }
        return CatDai(dau + phan[0], LuatChat.DaiToiDa);
    }

    /// <summary>Tên loại ngắn trong tin gộp (mục 45.1).</summary>
    public static string LoaiNgan(CanhBaoAi c) => c.Loai switch
    {
        LoaiCanhBao.ManHinhChoi => "màn hình: " + NhanAi.TiengViet(c.Nhan),
        LoaiCanhBao.KhongThayMat => "không thấy mặt",
        LoaiCanhBao.NhinNgoai => "nhìn ra chỗ khác",
        LoaiCanhBao.NhamMat => "nhắm mắt",
        LoaiCanhBao.DienThoai => "điện thoại",
        LoaiCanhBao.TabAn => "rời trang lớp học",
        _ => c.Loai,
    };

    static string CatDai(string s, int toiDa) => s.Length <= toiDa ? s : s[..(toiDa - 1)] + "…";
}
