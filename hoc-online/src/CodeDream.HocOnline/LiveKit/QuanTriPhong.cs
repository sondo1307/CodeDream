using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CodeDream.HocOnline.LiveKit;

/// <summary>Nguon (v3): nguồn track như LiveKit trả (SCREEN_SHARE / "3", CAMERA / "1"…).</summary>
public sealed record TrackTrongPhong(string Sid, bool LaMic, bool TatTieng, string? Nguon = null)
{
    public bool LaManHinh => Nguon is "SCREEN_SHARE" or "3";
    /// <summary>(mục 56) Track camera.</summary>
    public bool LaCam => Nguon is "CAMERA" or "1";
}

/// <summary>VaoLuc (v3): joined_at của LiveKit (giây Unix; có joined_at_ms thì lấy mili giây). Ten (mục 56): name của người trong phòng.
/// DuocPhatMic: quyền phát mic hiện tại theo permission.can_publish_sources (null = LiveKit không trả permission).</summary>
public sealed record NguoiTrongPhong(string DanhTinh, IReadOnlyList<TrackTrongPhong> Track, DateTimeOffset? VaoLuc = null, string? Ten = null,
    bool? DuocPhatMic = null)
{
    /// <summary>Đang phát mic không tắt tiếng.</summary>
    public bool DangPhatMic => Track.Any(t => t.LaMic && !t.TatTieng);
    public bool CoManHinh => Track.Any(t => t.LaManHinh);
    /// <summary>(mục 56) Đang phát camera / màn hình (có track và không tạm tắt).</summary>
    public bool DangPhatCam => Track.Any(t => t.LaCam && !t.TatTieng);
    public bool DangPhatManHinh => Track.Any(t => t.LaManHinh && !t.TatTieng);
}

/// <summary>
/// Gọi API của LiveKit (Twirp, JSON theo tên trường trong proto: snake_case) bằng mã quản trị.
/// RoomService: livekit_room.proto; Egress: livekit_egress.proto.
/// </summary>
public sealed class QuanTriPhong(HttpClient http, LiveKitOptions o, MaTruyCap ma)
{
    async Task<JsonElement> Goi(string dichVu, string phuongThuc, string token, object duLieu, CancellationToken ct)
    {
        using var yc = new HttpRequestMessage(HttpMethod.Post, $"{o.UrlMayChu.TrimEnd('/')}/twirp/livekit.{dichVu}/{phuongThuc}")
        {
            Content = JsonContent.Create(duLieu),
        };
        yc.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var tl = await http.SendAsync(yc, ct);
        var text = await tl.Content.ReadAsStringAsync(ct);
        if (!tl.IsSuccessStatusCode)
            throw new LoiLiveKit((int)tl.StatusCode, $"LiveKit {phuongThuc} trả {(int)tl.StatusCode}: {text}", dichVu == "Egress");
        try { return text.Length == 0 ? default : JsonDocument.Parse(text).RootElement.Clone(); }
        catch (JsonException) { return default; }
    }

    Task<JsonElement> Phong(string phong, string phuongThuc, object duLieu, CancellationToken ct) =>
        Goi("RoomService", phuongThuc, ma.TaoQuanTri(phong), duLieu, ct);

    /// <summary>Gọi; LiveKit trả 404 (không có phòng / người) thì trả false thay vì ném lỗi.</summary>
    async Task<bool> PhongBoQua404(string phong, string phuongThuc, object duLieu, CancellationToken ct)
    {
        try { await Phong(phong, phuongThuc, duLieu, ct); return true; }
        catch (LoiLiveKit e) when (e.MaTrangThai == 404) { return false; }
    }

    /// <summary>Tạo phòng nếu chưa có. LiveKit trả phòng cũ (không đổi metadata) nếu đã có: trả về metadata hiện tại của phòng.</summary>
    public async Task<string> TaoPhong(string phong, string metadata, CancellationToken ct)
    {
        var r = await Phong(phong, "CreateRoom", new { name = phong, metadata, empty_timeout = 600, departure_timeout = 120 }, ct);
        return r.ValueKind == JsonValueKind.Object && r.TryGetProperty("metadata", out var m) ? m.GetString() ?? "" : "";
    }

    /// <summary>Thông tin chung của lớp; mọi người trong phòng nhận qua RoomMetadataChanged. Phòng chưa có: false.</summary>
    public Task<bool> DatThongTinPhong(string phong, string metadata, CancellationToken ct) =>
        PhongBoQua404(phong, "UpdateRoomMetadata", new { room = phong, metadata }, ct);

    /// <summary>
    /// Gửi dữ liệu RELIABLE. <paramref name="toi"/> null hoặc rỗng = cả phòng.
    /// Lưu ý: LiveKit chờ vài giây rồi trả 503 nếu phòng không có, nên chỉ gửi tới phòng đã biết là đang có (xem <see cref="PhongDangCo"/>).
    /// </summary>
    public Task GuiDuLieu(string phong, string topic, byte[] duLieu, IReadOnlyCollection<string>? toi, CancellationToken ct) =>
        Phong(phong, "SendData", new
        {
            room = phong,
            data = Convert.ToBase64String(duLieu),
            kind = "RELIABLE",
            destination_identities = toi ?? [],
            topic,
        }, ct);

    /// <summary>Đặt thuộc tính (attributes) của người trong phòng; giá trị "" là xoá. Người chưa vào phòng: false.</summary>
    public Task<bool> DatThuocTinh(string phong, string danhTinh, IReadOnlyDictionary<string, string> thuocTinh, CancellationToken ct) =>
        PhongBoQua404(phong, "UpdateParticipant", new { room = phong, identity = danhTinh, attributes = thuocTinh }, ct);

    /// <summary>
    /// Tắt tiếng một track. Người không còn trong phòng: false. (MutePublishedTrack với người không có thì LiveKit
    /// chờ 3 giây rồi trả 503, nên hỏi GetParticipant trước khi chưa chắc người đó đang ở trong phòng.)
    /// </summary>
    public async Task<bool> TatTiengTrack(string phong, string danhTinh, string trackSid, CancellationToken ct, bool daBietCoMat = false)
    {
        if (!daBietCoMat && !await PhongBoQua404(phong, "GetParticipant", new { room = phong, identity = danhTinh }, ct)) return false;
        return await PhongBoQua404(phong, "MutePublishedTrack", new { room = phong, identity = danhTinh, track_sid = trackSid, muted = true }, ct);
    }

    /// <summary>
    /// Gỡ học sinh khỏi mọi phòng trong danh sách đang có mặt (phòng / người không có thì bỏ qua).
    /// Hỏi GetParticipant trước (như <see cref="TatTiengTrack"/>) để không chờ LiveKit trả 503. Trả số phòng đã gỡ.
    /// </summary>
    public async Task<int> MoiRa(IEnumerable<string> phong, string danhTinh, CancellationToken ct)
    {
        var co = await PhongDangCo(phong, ct);
        var kq = await Task.WhenAll(co.Select(async p =>
            await PhongBoQua404(p, "GetParticipant", new { room = p, identity = danhTinh }, ct)
            && await PhongBoQua404(p, "RemoveParticipant", new { room = p, identity = danhTinh }, ct)));
        return kq.Count(x => x);
    }

    public Task<bool> XoaPhong(string phong, CancellationToken ct) =>
        PhongBoQua404(phong, "DeleteRoom", new { room = phong }, ct);

    public async Task<List<NguoiTrongPhong>> DanhSachNguoi(string phong, CancellationToken ct)
    {
        var r = await Phong(phong, "ListParticipants", new { room = phong }, ct);
        return DocNguoi(r);
    }

    internal static List<NguoiTrongPhong> DocNguoi(JsonElement r)
    {
        var ds = new List<NguoiTrongPhong>();
        if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("participants", out var ps) || ps.ValueKind != JsonValueKind.Array) return ds;
        foreach (var p in ps.EnumerateArray())
        {
            var track = new List<TrackTrongPhong>();
            if (p.TryGetProperty("tracks", out var ts) && ts.ValueKind == JsonValueKind.Array)
                foreach (var t in ts.EnumerateArray())
                {
                    var loai = Chu(t, "type");
                    var nguon = Chu(t, "source");
                    var laMic = nguon is "MICROPHONE" or "2" || (nguon is null or "" or "UNKNOWN" or "0" && loai is "AUDIO" or "0");
                    track.Add(new TrackTrongPhong(Chu(t, "sid") ?? "", laMic,
                        t.TryGetProperty("muted", out var m) && m.ValueKind == JsonValueKind.True, nguon));
                }
            DateTimeOffset? vaoLuc = null;
            if (long.TryParse(Chu(p, "joined_at_ms"), out var ms) && ms > 0) vaoLuc = DateTimeOffset.FromUnixTimeMilliseconds(ms);
            else if (long.TryParse(Chu(p, "joined_at"), out var giay) && giay > 0) vaoLuc = DateTimeOffset.FromUnixTimeSeconds(giay);
            ds.Add(new NguoiTrongPhong(Chu(p, "identity") ?? "", track, vaoLuc, Chu(p, "name") is { Length: > 0 } ten ? ten : null,
                DocQuyenMic(p)));
        }
        return ds;
    }

    /// <summary>
    /// Quyền phát mic theo permission của người trong phòng. Không có permission: null. can_publish = false: false.
    /// can_publish_sources rỗng hoặc không có = mọi nguồn (quy ước LiveKit); có danh sách thì phải chứa MICROPHONE (2).
    /// </summary>
    internal static bool? DocQuyenMic(JsonElement p)
    {
        if (!p.TryGetProperty("permission", out var q) || q.ValueKind != JsonValueKind.Object) return null;
        if (q.TryGetProperty("can_publish", out var cp) && cp.ValueKind == JsonValueKind.False) return false;
        if (!q.TryGetProperty("can_publish_sources", out var ns) || ns.ValueKind != JsonValueKind.Array || ns.GetArrayLength() == 0)
            return true;
        return ns.EnumerateArray().Any(n => n.ValueKind switch
        {
            JsonValueKind.String => n.GetString() is "MICROPHONE" or "2",
            JsonValueKind.Number => n.GetRawText() == "2",
            _ => false,
        });
    }

    /// <summary>
    /// Cho / không cho học sinh phát mic (khoá mic cả lớp). Permission gửi đủ các ô giống mã của học sinh
    /// (<see cref="QuyenPhong.HocSinh"/>) vì UpdateParticipant thay cả permission. Bỏ quyền mic thì LiveKit tự gỡ track mic
    /// đang phát và từ chối mọi lần phát mic sau đó. Người không còn trong phòng: false.
    /// </summary>
    public Task<bool> DatQuyenMicHocSinh(string phong, string danhTinh, bool choMic, CancellationToken ct) =>
        PhongBoQua404(phong, "UpdateParticipant", new
        {
            room = phong,
            identity = danhTinh,
            permission = new
            {
                can_subscribe = true,
                can_publish = true,
                can_publish_data = false,
                can_update_metadata = false,
                can_publish_sources = choMic ? new[] { "CAMERA", "MICROPHONE", "SCREEN_SHARE" } : new[] { "CAMERA", "SCREEN_SHARE" },
            },
        }, ct);

    static string? Chu(JsonElement e, string ten) =>
        e.TryGetProperty(ten, out var v) ? v.ValueKind switch
        {
            JsonValueKind.String => v.GetString(),
            JsonValueKind.Number => v.GetRawText(),
            _ => null,
        } : null;

    /// <summary>Những phòng trong danh sách đang có trên LiveKit.</summary>
    public async Task<HashSet<string>> PhongDangCo(IEnumerable<string> phong, CancellationToken ct)
    {
        var ten = phong.Distinct().ToArray();
        if (ten.Length == 0) return [];
        var r = await Goi("RoomService", "ListRooms", ma.TaoQuanTri(""), new { names = ten }, ct);
        return [.. TenPhong(r)];
    }

    /// <summary>Mọi phòng đang có trên LiveKit (để tìm phòng nhóm còn sót sau khi máy chủ khởi động lại).</summary>
    public async Task<List<string>> TatCaPhong(CancellationToken ct) =>
        TenPhong(await Goi("RoomService", "ListRooms", ma.TaoQuanTri(""), new { }, ct));

    static List<string> TenPhong(JsonElement r) =>
        r.ValueKind == JsonValueKind.Object && r.TryGetProperty("rooms", out var rs) && rs.ValueKind == JsonValueKind.Array
            ? [.. rs.EnumerateArray().Select(x => Chu(x, "name")).OfType<string>()] : [];

    // ---------- Egress (ghi hình) ----------

    /// <summary>Ghi cả phòng (RoomComposite, bố cục "speaker") ra file MP4. Trả về egress_id.</summary>
    public async Task<string> BatDauGhi(string phong, string duongDanFile, CancellationToken ct)
    {
        var r = await Goi("Egress", "StartRoomCompositeEgress", ma.TaoGhiHinh(), new
        {
            room_name = phong,
            layout = "speaker",
            file_outputs = new[] { new { file_type = "MP4", filepath = duongDanFile } },
        }, ct);
        return (r.ValueKind == JsonValueKind.Object ? Chu(r, "egress_id") : null)
            ?? throw new LoiLiveKit(502, "Egress không trả egress_id", true);
    }

    /// <summary>Dừng ghi. Đã dừng / không có: false.</summary>
    public async Task<bool> DungGhi(string egressId, CancellationToken ct)
    {
        try { await Goi("Egress", "StopEgress", ma.TaoGhiHinh(), new { egress_id = egressId }, ct); return true; }
        catch (LoiLiveKit e) when (e.MaTrangThai is 404 or 412 or 400) { return false; }
    }

    /// <summary>Trạng thái egress (EGRESS_ACTIVE, EGRESS_COMPLETE...), null nếu không thấy (kể cả LiveKit trả 404).</summary>
    public async Task<string?> TrangThaiGhi(string egressId, CancellationToken ct)
    {
        JsonElement r;
        try { r = await Goi("Egress", "ListEgress", ma.TaoGhiHinh(), new { egress_id = egressId }, ct); }
        catch (LoiLiveKit e) when (e.MaTrangThai == 404) { return null; } // egress không còn: coi như đã dừng
        if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array) return null;
        return items.EnumerateArray().Where(i => Chu(i, "egress_id") == egressId).Select(i => Chu(i, "status")).FirstOrDefault();
    }

    /// <summary>
    /// Egress đang chạy của phòng (ListEgress room_name + active). Dùng khi máy chủ khởi động lại giữa buổi: nhận lại
    /// egress cũ thay vì bật thêm egress thứ hai. BatDau từ started_at (nano giây).
    /// </summary>
    public async Task<List<(string Id, DateTimeOffset? BatDau)>> GhiDangChay(string phong, CancellationToken ct)
    {
        var r = await Goi("Egress", "ListEgress", ma.TaoGhiHinh(), new { room_name = phong, active = true }, ct);
        if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array) return [];
        var ds = new List<(string, DateTimeOffset?)>();
        foreach (var i in items.EnumerateArray())
        {
            if (Chu(i, "room_name") != phong || !DangChay(Chu(i, "status")) || Chu(i, "egress_id") is not { Length: > 0 } id) continue;
            DateTimeOffset? batDau = long.TryParse(Chu(i, "started_at"), out var ns) && ns > 0
                ? DateTimeOffset.FromUnixTimeMilliseconds(ns / 1_000_000) : null;
            ds.Add((id, batDau));
        }
        return ds;
    }

    /// <summary>Egress còn đang chạy (chưa xong / chưa lỗi).</summary>
    public static bool DangChay(string? trangThai) =>
        trangThai is "EGRESS_STARTING" or "EGRESS_ACTIVE" or "EGRESS_ENDING" or "0" or "1" or "2";
}

public sealed class LoiLiveKit(int maTrangThai, string thongDiep, bool laGhiHinh = false) : Exception(thongDiep)
{
    public int MaTrangThai { get; } = maTrangThai;
    /// <summary>Lỗi từ dịch vụ Egress (ghi hình).</summary>
    public bool LaGhiHinh { get; } = laGhiHinh;
}
