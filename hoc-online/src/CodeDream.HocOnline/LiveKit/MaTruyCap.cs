using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CodeDream.HocOnline.LiveKit;

public sealed class LiveKitOptions
{
    public string UrlMayChu { get; set; } = "http://localhost:7880";
    public string UrlTrinhDuyet { get; set; } = "";
    public string ApiKey { get; set; } = "devkey";
    public string ApiSecret { get; set; } = "secret";
}

/// <summary>Quyền trong phòng LiveKit (trường "video" của mã truy cập).</summary>
public sealed record QuyenPhong(
    string Phong,
    bool VaoPhong = true,
    bool DuocPhat = true,
    bool DuocNhan = true,
    bool GuiDuLieu = true,
    bool SuaThongTinMinh = true,
    bool QuanTriPhong = false,
    bool TaoPhong = false,
    string[]? NguonDuocPhat = null,
    bool GhiHinh = false,
    bool LietKePhong = false,
    TimeSpan? HanToiDa = null)
{
    /// <summary>Hạn mã vào phòng của học sinh. Mã chỉ cần còn hạn lúc kết nối: LiveKit tự cấp mã mới cho người đang
    /// trong phòng, nên mã lộ ra (log, máy dùng chung) chỉ dùng lại được trong chừng này.</summary>
    public static readonly TimeSpan HanMaHocSinh = TimeSpan.FromMinutes(10);

    /// <summary>Học sinh: chỉ phát cam, mic, màn hình; không tự gửi dữ liệu, không tự sửa tên/metadata/thuộc tính
    /// (mọi thứ đi qua máy chủ để kiểm được chế độ chat và tên không giả được).
    /// <paramref name="khoaMic"/>: lớp đang khoá mic → mã không cho phát mic (LiveKit chặn cả khi trình duyệt cố bật).</summary>
    public static QuyenPhong HocSinh(string phong, bool khoaMic = false) => new(phong, GuiDuLieu: false, SuaThongTinMinh: false,
        NguonDuocPhat: khoaMic ? ["camera", "screen_share"] : ["camera", "microphone", "screen_share"], HanToiDa: HanMaHocSinh);

    /// <summary>Người dạy: phát mọi nguồn, gửi dữ liệu, sửa thông tin của mình.</summary>
    public static QuyenPhong NguoiDay(string phong) => new(phong);
}

/// <summary>Mã truy cập LiveKit: JWT ký HS256 bằng ApiSecret (theo đặc tả access token của LiveKit).</summary>
public sealed class MaTruyCap(LiveKitOptions o, TimeProvider gio)
{
    /// <summary>Tạo mã; hạn không quá <see cref="QuyenPhong.HanToiDa"/> (nếu có).</summary>
    public string Tao(string danhTinh, string ten, QuyenPhong quyen, TimeSpan han, string? metadata = null)
    {
        if (quyen.HanToiDa is { } toiDa && han > toiDa) han = toiDa;
        var bay = gio.GetUtcNow().ToUnixTimeSeconds();
        var video = new JsonObject
        {
            ["room"] = quyen.Phong,
            ["roomJoin"] = quyen.VaoPhong,
            ["canPublish"] = quyen.DuocPhat,
            ["canSubscribe"] = quyen.DuocNhan,
            ["canPublishData"] = quyen.GuiDuLieu,
            ["canUpdateOwnMetadata"] = quyen.SuaThongTinMinh,
        };
        if (quyen.QuanTriPhong) video["roomAdmin"] = true;
        if (quyen.TaoPhong) video["roomCreate"] = true;
        if (quyen.GhiHinh) video["roomRecord"] = true;
        if (quyen.LietKePhong) video["roomList"] = true;
        if (quyen.NguonDuocPhat is { } nguon) video["canPublishSources"] = new JsonArray([.. nguon.Select(n => (JsonNode)n)]);
        var noiDung = new JsonObject
        {
            ["iss"] = o.ApiKey,
            ["sub"] = danhTinh,
            ["name"] = ten,
            // Lùi nbf 1 giờ: đồng hồ máy ảo Docker (LiveKit) có lúc chậm hơn máy này vài chục phút → "token is not valid yet".
            ["nbf"] = bay - 3600,
            ["exp"] = bay + (long)han.TotalSeconds,
            ["video"] = video,
        };
        if (metadata is not null) noiDung["metadata"] = metadata;
        return Ky(noiDung);
    }

    /// <summary>Mã quản trị phòng, dùng khi máy chủ gọi API RoomService (LiveKit chỉ cho quản trị đúng phòng ghi trong mã).</summary>
    public string TaoQuanTri(string phong) =>
        Tao("may-chu", "Máy chủ", new QuyenPhong(phong, VaoPhong: false, DuocPhat: false, DuocNhan: false,
            GuiDuLieu: false, SuaThongTinMinh: false, QuanTriPhong: true, TaoPhong: true, LietKePhong: true), TimeSpan.FromMinutes(5));

    /// <summary>Mã gọi API Egress (ghi hình).</summary>
    public string TaoGhiHinh() =>
        Tao("may-chu", "Máy chủ", new QuyenPhong("", VaoPhong: false, DuocPhat: false, DuocNhan: false,
            GuiDuLieu: false, SuaThongTinMinh: false, GhiHinh: true), TimeSpan.FromMinutes(5));

    /// <summary>Kiểm tra chữ ký và hạn; trả về (danh tính, phòng) hoặc null.</summary>
    public (string DanhTinh, string Phong)? Doc(string jwt)
    {
        var phan = jwt.Split('.');
        if (phan.Length != 3) return null;
        var chuKy = ChuKy(phan[0] + "." + phan[1]);
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(chuKy), Encoding.ASCII.GetBytes(phan[2])))
            return null;
        try
        {
            var nd = JsonNode.Parse(Base64UrlGiai(phan[1]))!.AsObject();
            var bay = gio.GetUtcNow().ToUnixTimeSeconds();
            if ((long?)nd["exp"] is not { } exp || exp < bay) return null;
            if ((string?)nd["iss"] != o.ApiKey) return null;
            var danhTinh = (string?)nd["sub"];
            var phong = (string?)nd["video"]?["room"];
            return danhTinh is null || phong is null ? null : (danhTinh, phong);
        }
        catch (JsonException) { return null; }
    }

    string Ky(JsonObject noiDung)
    {
        var dau = Base64Url(Encoding.UTF8.GetBytes("""{"alg":"HS256","typ":"JWT"}"""));
        var than = Base64Url(Encoding.UTF8.GetBytes(noiDung.ToJsonString()));
        return $"{dau}.{than}.{ChuKy(dau + "." + than)}";
    }

    string ChuKy(string s) => Base64Url(HMACSHA256.HashData(Encoding.UTF8.GetBytes(o.ApiSecret), Encoding.ASCII.GetBytes(s)));

    static string Base64Url(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    static byte[] Base64UrlGiai(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='));
    }
}
