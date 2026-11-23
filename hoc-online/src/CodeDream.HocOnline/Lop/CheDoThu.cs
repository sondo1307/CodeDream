using System.Text.Json;
using CodeDream.HocOnline.DangNhap;

namespace CodeDream.HocOnline.Lop;

public sealed record YeuCauCheDoThu(bool? Bat);

/// <summary>Trạng thái chế độ thử (trả cho trình duyệt).</summary>
public sealed record CheDoThuDto(bool Bat, DateTime? DoiLuc, string? NguoiDoi);

/// <summary>
/// (v3, mục 12.5) Chế độ thử: công tắc chung cho cả máy chủ, chỉ <c>quan-tri</c> bật / tắt. Bật thì học sinh và thầy cô
/// vào được lớp của mình bất cứ lúc nào (bỏ qua khoá giờ học 423), nhưng buổi hiện tại vẫn tính theo lịch thật:
/// ngoài cửa sổ của mọi buổi thì không có buổi → không điểm danh, không tự ghi hình, không tự kết thúc.
/// Lưu ở <c>du-lieu/che-do-thu.json</c> (còn sau khi khởi động lại); chưa có file thì lấy <c>LichHoc:CheDoThu</c>.
/// </summary>
public sealed class CheDoThu
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    readonly string? _file;
    readonly TimeProvider _gio;
    readonly ILogger? _log;
    readonly Lock _khoa = new();
    CheDoThuDto _tt;

    public CheDoThu(string? file, bool macDinh, TimeProvider gio, ILogger<CheDoThu>? log = null)
    {
        _file = file;
        _gio = gio;
        _log = log;
        _tt = new CheDoThuDto(macDinh, null, null);
        if (file is null || !File.Exists(file)) return;
        try
        {
            if (JsonSerializer.Deserialize<CheDoThuDto>(File.ReadAllText(file), Json) is { } doc) _tt = doc;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            _log?.LogWarning(e, "Đọc file chế độ thử {File} lỗi, dùng cấu hình (Bat = {Bat})", file, macDinh);
        }
    }

    public bool Bat { get { lock (_khoa) return _tt.Bat; } }
    public CheDoThuDto TrangThai { get { lock (_khoa) return _tt; } }

    /// <summary>Bật / tắt (chỉ quản trị: kiểm ở endpoint). Ghi file (tạm rồi đổi tên).</summary>
    public CheDoThuDto Dat(bool bat, string nguoiDoi)
    {
        CheDoThuDto moi;
        lock (_khoa)
        {
            moi = _tt = new CheDoThuDto(bat, _gio.GetUtcNow().UtcDateTime, nguoiDoi);
            if (_file is not null)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                    var tam = _file + ".tam";
                    File.WriteAllText(tam, JsonSerializer.Serialize(moi, Json));
                    File.Move(tam, _file, overwrite: true);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    _log?.LogWarning(e, "Ghi file chế độ thử {File} lỗi", _file);
                }
            }
        }
        _log?.LogWarning("Chế độ thử (bỏ qua giờ học) {TrangThai} bởi {Nguoi}", bat ? "BẬT" : "TẮT", nguoiDoi);
        return moi;
    }

    public static void MapCheDoThu(WebApplication app)
    {
        // Ai đã đăng nhập cũng xem được (trang hiện dải "Chế độ thử"); chỉ quan-tri đổi được.
        app.MapGet("/api/che-do-thu", (HttpContext ctx, CheDoThu cdt) =>
        {
            _ = NguoiDung.Tu(ctx.User) ?? throw new LoiApi(401, "Bạn cần đăng nhập trước.");
            return cdt.TrangThai;
        });
        app.MapMethods("/api/che-do-thu", [HttpMethods.Put, HttpMethods.Post], (YeuCauCheDoThu yc, HttpContext ctx, CheDoThu cdt) =>
        {
            var nd = NguoiDung.Tu(ctx.User) ?? throw new LoiApi(401, "Bạn cần đăng nhập trước.");
            if (nd.VaiTro != VaiTro.QuanTri) throw LoiApi.KhongCoQuyen("Chỉ quản trị bật / tắt được chế độ thử.");
            if (yc.Bat is not { } bat) throw LoiApi.SaiDuLieu("Thiếu bat (true / false).");
            return cdt.Dat(bat, nd.HoTen);
        });
    }
}

/// <summary>Luật vào lớp theo lịch + chế độ thử (mục 12.3, 12.5), hàm thuần.</summary>
public static class LuatVaoLop
{
    /// <summary>/vao trả 423: lớp khoá theo lịch, người vào không phải quan-tri và chế độ thử đang tắt.</summary>
    public static bool BiKhoa(KetQuaLich k, string vaiTro, bool cheDoThu) => k.Khoa && vaiTro != VaiTro.QuanTri && !cheDoThu;

    /// <summary>
    /// Học sinh, chế độ thử, ngoài mọi buổi (không có buổi hiện tại): dấu "đã kết thúc" trong bộ nhớ (410) không chặn
    /// (kết thúc một lượt thử rồi vào lượt mới). Trong cửa sổ của một buổi thật thì như thường.
    /// </summary>
    public static bool BoQuaDauKetThuc(bool laHocSinh, bool cheDoThu, MocBuoi? hienTai) => laHocSinh && cheDoThu && hienTai is null;
}
