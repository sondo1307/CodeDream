using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TienDo;

namespace CodeDream.HocCode.PhieuLuu;

public sealed record YeuCauNopGame(string ManId, string Code, string? NgonNgu = null);

/// <summary>Một màn trong danh sách của người đang đăng nhập (theo thứ tự lộ trình).</summary>
public sealed record ManCuaToi(string Id, string Ten, string KhaiNiem, List<string>? Lenh, List<string>? CuPhap,
    string? Chuong, string? TenChuong, string? Sau, string? TenBaiSau, string TrangThai, int ConThieu, IReadOnlyList<bool> Sao);

/// <summary>Trạng thái khoá/mở các màn cho từng người: ghép lộ trình, tiến độ bài code, sao game và quyền khoá học.</summary>
public sealed class PhieuLuuDichVu(PhieuLuuStore man, LoTrinhPhieuLuu loTrinh, TienDoPhieuLuuStore tienDo, BaiHocStore bai,
    BaiNopStore nop, QuyenMuc quyen)
{
    public async Task<IReadOnlyList<TrangThaiGame>> TrangThaiAsync(NguoiDungHienTai nd, CancellationToken ct)
    {
        var muc = nd.LaNguoiDay ? null : await quyen.MucDuocHocAsync(nd, ct);
        return loTrinh.TinhTrangThai(bai, nop.TrangThai(nd.UserId), tienDo.Cua(nd.UserId), muc, nd.LaNguoiDay);
    }

    /// <summary>Màn trong lộ trình (chương được học) theo thứ tự; thầy cô thấy thêm màn chưa xếp vào lộ trình ở cuối.</summary>
    public async Task<IReadOnlyList<ManCuaToi>> DanhSachAsync(NguoiDungHienTai nd, CancellationToken ct)
    {
        var tatCa = man.DanhSach().ToDictionary(m => m.Id);
        var tenChuong = bai.DanhSachChuong().ToDictionary(c => c.Id, c => c.Ten);
        var trongLoTrinh = (await TrangThaiAsync(nd, ct)).Where(t => tatCa.ContainsKey(t.ManId)).Select(t =>
        {
            var m = tatCa[t.ManId];
            return new ManCuaToi(m.Id, m.Ten, m.KhaiNiem, m.Lenh, m.CuPhap, t.Chuong, tenChuong.GetValueOrDefault(t.Chuong),
                t.Sau, bai.Lay(t.Sau)?.TieuDe, t.TrangThai, t.ConThieu, t.Sao);
        }).ToList();
        if (!nd.LaNguoiDay) return trongLoTrinh;
        var daXep = loTrinh.Chuong.Values.SelectMany(c => c).SelectMany(c => c.Man).ToHashSet();
        var sao = tienDo.Cua(nd.UserId);
        return [.. trongLoTrinh, .. man.DanhSach().Where(m => !daXep.Contains(m.Id)).Select(m =>
            new ManCuaToi(m.Id, m.Ten, m.KhaiNiem, m.Lenh, m.CuPhap, null, null, null, null,
                sao.GetValueOrDefault(m.Id)?.Sao is [true, ..] ? "xong" : "mo", 0, sao.GetValueOrDefault(m.Id)?.Sao ?? [false, false, false]))];
    }

    /// <summary>Lý do học sinh chưa chơi được màn; null = chơi được (thầy cô luôn chơi được).</summary>
    public static string? LyDoChuaMo(NguoiDungHienTai nd, IReadOnlyList<TrangThaiGame> ds, string manId)
    {
        if (nd.LaNguoiDay) return null;
        var t = ds.FirstOrDefault(x => x.ManId == manId);
        if (t is null) return "Màn này chưa có trong khoá học của em.";
        if (t.TrangThai != "khoa") return null;
        return t.ConThieu > 0
            ? $"Màn này chưa mở: em làm đúng thêm {t.ConThieu} bài phía trên trong chương rồi quay lại nhé."
            : "Màn này chưa mở: em qua màn game đứng ngay trước trong chương đã nhé.";
    }
}

public static class PhieuLuuEndpoints
{
    /// <summary>
    /// /api/phieu-luu/...: danh sách màn kèm trạng thái khoá, một màn (không có lời giải mẫu; khoá thì 403), nộp (máy chủ
    /// chạy lại luật chơi trong hộp cách ly rồi mới ghi sao) và luật chơi cho worker Pyodide. Như mọi /api khác, phải đăng nhập.
    /// </summary>
    public static void MapPhieuLuu(this RouteGroupBuilder api)
    {
        // Học viên không thấy game (trừ khi bật ThuongHieu:PhieuLuuChoHocVien): danh sách rỗng, mọi API khác 403.
        api.MapGet("/phieu-luu/man", async (HttpContext ctx, PhieuLuuDichVu dv, ThuongHieuOptions th) =>
            NguoiDungHienTai.Tu(ctx.User) is not { } nd ? Results.Unauthorized()
            : !DuocChoi(nd, th) ? Results.Ok(Array.Empty<ManCuaToi>())
            : Results.Ok(await dv.DanhSachAsync(nd, ctx.RequestAborted)));

        api.MapGet("/phieu-luu/man/{id}", async (string id, HttpContext ctx, PhieuLuuStore s, PhieuLuuDichVu dv, ThuongHieuOptions th) =>
        {
            if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Results.Unauthorized();
            if (!DuocChoi(nd, th)) return ChuaMo();
            if (s.Lay(id) is not { } m) return Results.NotFound(new { loi = "Không có màn này." });
            return PhieuLuuDichVu.LyDoChuaMo(nd, await dv.TrangThaiAsync(nd, ctx.RequestAborted), (string)m["id"]!) is { } lyDo
                ? Results.Json(new { loi = lyDo }, statusCode: 403)
                : Results.Ok(m);
        });

        api.MapGet("/phieu-luu/luat-choi.py", (HttpContext ctx, PhieuLuuStore s, ThuongHieuOptions th) =>
            NguoiDungHienTai.Tu(ctx.User) is { } nd && DuocChoi(nd, th) ? Results.Text(s.LuatChoi, "text/x-python; charset=utf-8") : ChuaMo());

        // Ngôn ngữ chơi được: Python (chạy ngay trên trình duyệt) và các ngôn ngữ có thư viện robo mà máy chấm chạy được.
        api.MapGet("/phieu-luu/ngon-ngu", (HttpContext ctx, PhieuLuuStore s, BoChayCode b, ThuongHieuOptions th) =>
            NguoiDungHienTai.Tu(ctx.User) is not { } nd || !DuocChoi(nd, th) ? ChuaMo() : Results.Ok(b.DanhSach().Where(n => n.Id == "python" || s.NgonNgu.ContainsKey(n.Id))
                .Select(n => new { n.Id, n.Ten, n.CoSan, n.LyDo, trinhDuyet = n.Id == "python", huongDan = s.HuongDan[n.Id]?.DeepClone() })));

        // Chạy bản đồ mẫu ở máy chủ (ngôn ngữ phải biên dịch; Python chạy trên trình duyệt). Không ghi sao.
        api.MapPost("/phieu-luu/chay", async (YeuCauNopGame yc, HttpContext ctx, PhieuLuuStore s, PhieuLuuDichVu dv, BoChayCode b,
            ThuongHieuOptions th) =>
        {
            if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Results.Unauthorized();
            if (!DuocChoi(nd, th)) return ChuaMo();
            if (s.LayDayDu(yc.ManId ?? "") is not { } m) return Results.NotFound(new { loi = "Không có màn này." });
            if (PhieuLuuDichVu.LyDoChuaMo(nd, await dv.TrangThaiAsync(nd, ctx.RequestAborted), (string)m["id"]!) is { } lyDo)
                return Results.Json(new { loi = lyDo }, statusCode: 403);
            if (KiemYeuCau(yc, s, b, ctx) is { } sai) return sai;
            var r = await ChamAsync(s, b, m, yc.Code, yc.NgonNgu ?? "python", "chay", ctx.RequestAborted);
            if (r.Loi is { } loi) return loi;
            return r.LoiBienDich is { } bd ? Results.Ok(new { loiBienDich = bd }) : Results.Ok(r.KetQuaChay);
        });

        api.MapPost("/phieu-luu/nop", async (YeuCauNopGame yc, HttpContext ctx, PhieuLuuStore s, PhieuLuuDichVu dv,
            TienDoPhieuLuuStore td, BoChayCode b, ThuongHieuOptions th) =>
        {
            if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Results.Unauthorized();
            if (!DuocChoi(nd, th)) return ChuaMo();
            if (s.LayDayDu(yc.ManId ?? "") is not { } m) return Results.NotFound(new { loi = "Không có màn này." });
            var manId = (string)m["id"]!;
            var truoc = await dv.TrangThaiAsync(nd, ctx.RequestAborted);
            if (PhieuLuuDichVu.LyDoChuaMo(nd, truoc, manId) is { } lyDo) return Results.Json(new { loi = lyDo }, statusCode: 403);
            if (KiemYeuCau(yc, s, b, ctx) is { } sai) return sai;

            // Không huỷ theo RequestAborted: em có rời trang giữa chừng thì lần nộp vẫn được chấm và ghi.
            var r = await ChamAsync(s, b, m, yc.Code, yc.NgonNgu ?? "python", "cham", CancellationToken.None);
            if (r.Loi is { } loi) return loi;
            if (r.LoiBienDich is { } bd) return Results.Ok(new { loiBienDich = bd, sao = td.Cua(nd.UserId).GetValueOrDefault(manId)?.Sao ?? [false, false, false] });
            var cham = r.Cham!;
            var kq = td.Ghi(nd.UserId, manId, cham.Qua, cham.Qua && cham.Gon, cham.Qua && cham.Nhanh);
            var sau = await dv.TrangThaiAsync(nd, CancellationToken.None);
            var khoaTruoc = truoc.Where(t => t.TrangThai == "khoa").Select(t => t.ManId).ToHashSet();
            return Results.Ok(new
            {
                qua = cham.Qua,
                gon = cham.Gon,
                nhanh = cham.Nhanh,
                soDong = cham.SoDong,
                banDo = cham.BanDo,
                // Chấm xong mới trả hình các bản đồ (không kèm mã cửa) để trang vẽ lại Robo đi trên từng bản đồ.
                hinh = new JsonArray([.. m["banDo"]!.AsArray().Select(bd =>
                {
                    var h = bd!.DeepClone().AsObject();   // hình, bảng, tranh, hộp, quái, đất... trừ mã cửa
                    h.Remove("maCua");
                    return (JsonNode)h;
                })]),
                quaGio = r.QuaGio,
                sao = kq.Sao,
                vuaMo = sau.Where(t => t.TrangThai == "mo" && khoaTruoc.Contains(t.ManId)).Select(t => t.ManId).ToList(),
            });
        });
    }

    /// <summary>Thầy cô, quản trị luôn chơi được; học viên chỉ khi bật ThuongHieu:PhieuLuuChoHocVien.</summary>
    public static bool DuocChoi(NguoiDungHienTai nd, ThuongHieuOptions th) => nd.LaNguoiDay || th.PhieuLuuChoHocVien;

    static IResult ChuaMo() => Results.Json(new { loi = "Robo phiêu lưu chưa mở cho học viên." }, statusCode: 403);

    static IResult? KiemYeuCau(YeuCauNopGame yc, PhieuLuuStore s, BoChayCode b, HttpContext ctx)
    {
        if (yc.Code is not { Length: > 0 and <= 20_000 }) return Results.BadRequest(new { loi = "Code trống hoặc quá dài." });
        var nn = yc.NgonNgu ?? "python";
        if (nn != "python" && !s.NgonNgu.ContainsKey(nn)) return Results.BadRequest(new { loi = $"Robo chưa hiểu ngôn ngữ '{nn}'." });
        if (nn != "python" && s.NgonNgu[nn].Id != nn) return Results.BadRequest(new { loi = $"Tên ngôn ngữ viết thường: '{s.NgonNgu[nn].Id}'." });
        // Như /api/nop: có hộp cách ly thì ai cũng chấm được; không có thì chỉ chính máy chủ (code chạy thẳng trên máy).
        var ip = ctx.Connection.RemoteIpAddress;
        if (!b.CoCachLy && (ip is null || !IPAddress.IsLoopback(ip)))
            return Results.Json(new { loi = "Máy chủ chưa bật hộp cách ly nên chưa chấm được màn game (chỉ chấm được khi mở web trên chính máy chủ)." }, statusCode: 403);
        return null;
    }

    public sealed record LoiBienDichGame(string ThongBao, int? Dong);

    sealed record KetQuaGame(IResult? Loi, KetQuaCham? Cham, JsonObject? KetQuaChay, LoiBienDichGame? LoiBienDich, bool QuaGio);

    /// <summary>
    /// Chạy luật chơi ở máy chủ: Python thì luật chơi tự chạy code học sinh ở tiến trình con; ngôn ngữ khác thì biên dịch
    /// code cùng thư viện robo rồi luật chơi chạy chương trình làm tiến trình con. Code học sinh chỉ gửi lệnh; luật chơi tự
    /// quyết thắng thua và in kết quả trên dòng bắt đầu bằng nonce (code học sinh không biết nonce nên không in giả được).
    /// viec: "cham" (mọi bản đồ) hoặc "chay" (chỉ bản đồ mẫu).
    /// </summary>
    static async Task<KetQuaGame> ChamAsync(PhieuLuuStore s, BoChayCode b, JsonObject m, string code, string ngonNgu, string viec, CancellationToken ct)
    {
        var nonce = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
        KetQuaChay r;
        try
        {
            if (ngonNgu == "python")
            {
                // Luật chơi (luat_choi.py, ~90 KB) là file chạy chứ không phải code học sinh: ghi thành file rồi chạy, không qua
                // giới hạn độ dài code của ChayAsync. Code học sinh nằm trong yêu cầu JSON (đã giới hạn 20.000 ký tự).
                var vao = JsonSerializer.Serialize(new { viec, tach = true, nonce, code, man = m, chiSo = 0 });
                r = await b.ChayTepAsync(new Dictionary<string, string>(), [], null, ["python3", "-I", "luat_choi.py"], vao, 5, ct,
                    tepSauBienDich: new Dictionary<string, string> { ["luat_choi.py"] = s.LuatChoi });
            }
            else
            {
                var cc = s.NgonNgu[ngonNgu];
                // Chỉ thị biên dịch lạ (#:property của C#, #define, #include đường dẫn, cgo...) có thể chạy lệnh hay đọc file khi
                // biên dịch: từ chối trước khi biên dịch.
                if (KiemTruocBienDich(code, ngonNgu) is { } cam) return new(null, null, null, cam, false);
                var tep = new Dictionary<string, string>(cc.Tep)
                {
                    [cc.TenFileCode] = cc.NoiVao is null ? code : code.TrimEnd('\n') + "\n\n" + cc.NoiVao,
                };
                var vao = JsonSerializer.Serialize(new { viec, tach = true, nonce, code, man = m, chiSo = 0, ngonNgu = cc.Id, lenhCon = cc.Chay, giay = cc.Giay });
                // Luật chơi chỉ ghi vào thư mục sau khi biên dịch xong: bước biên dịch không sửa được nó.
                r = await b.ChayTepAsync(tep, cc.BienDich, cc.GiayBienDich, ["python3", "-I", "luat_choi.py"], vao, (int)Math.Ceiling(cc.Giay) + 3, ct,
                    tepSauBienDich: new Dictionary<string, string> { ["luat_choi.py"] = s.LuatChoi });
                if (r.LoaiLoi == "CE") return new(null, null, null, LamGonLoiBienDich(r.ThongBaoLoi ?? "", cc.TenFileCode), false);
            }
        }
        catch (ArgumentException e) { return new(Results.BadRequest(new { loi = e.Message }), null, null, null, false); }
        catch (InvalidOperationException e) { return new(Results.Json(new { loi = e.Message }, statusCode: 503), null, null, null, false); }

        if (viec == "chay")
        {
            var o = r.LoaiLoi is null ? DocDongKetQua(r.DauRa, nonce) : null;
            if (o is null && r.LoaiLoi == "TLE")
                o = new JsonObject { ["loai"] = "qua-lau", ["thongBao"] = "Code chạy quá lâu nên đã dừng: có thể vòng lặp không bao giờ dừng.",
                    ["dong"] = null, ["o"] = null, ["soBuoc"] = 0, ["soDong"] = 0, ["suKien"] = new JsonArray(), ["canhBao"] = new JsonArray() };
            return o is null
                ? new(Results.Json(new { loi = "Máy chủ chưa chạy được code, em thử lại sau nhé.", chiTiet = r.ThongBaoLoi }, statusCode: 503), null, null, null, false)
                : new(null, null, o, null, r.LoaiLoi == "TLE");
        }
        var cham = r.LoaiLoi is null ? DocKetQua(r.DauRa, nonce) : null;
        if (cham is null)
        {
            // Quá giờ cả lần chạy (vd một phép tính rất lâu): tính là một lần nộp chưa qua. Lỗi khác: máy chấm hỏng.
            if (r.LoaiLoi != "TLE")
                return new(Results.Json(new { loi = "Máy chủ chưa chấm được màn này, em thử lại sau nhé.", chiTiet = r.ThongBaoLoi }, statusCode: 503), null, null, null, false);
            cham = new KetQuaCham(false, false, false, 0, new JsonArray());
        }
        return new(null, cham, null, null, r.LoaiLoi == "TLE");
    }

    /// <summary>
    /// Chặn trước khi biên dịch những chỉ thị làm trình biên dịch chạy lệnh hay đọc file của máy chấm: C# "#:" (file-based
    /// app: #:property PreBuildEvent, #:package, #:sdk), "#!"; C/C++ mọi chỉ thị trừ #include thư viện chuẩn; Go cgo và
    /// //go:. Luật chơi (phan_tich) chặn thêm lúc chạy. Null = được biên dịch.
    /// </summary>
    public static LoiBienDichGame? KiemTruocBienDich(string code, string ngonNgu)
    {
        var dong = code.Split('\n');
        for (var i = 0; i < dong.Length; i++)
        {
            var d = dong[i].Trim();
            switch (ngonNgu)
            {
                case "csharp" when d.StartsWith('#') && d.Length > 1 && (d[1..].TrimStart().StartsWith(':') || d[1..].TrimStart().StartsWith('!')):
                    return new("Màn chơi không dùng chỉ thị #: hay #! của C#. Em viết thẳng code ra nhé.", i + 1);
                case "c" or "cpp" when d.StartsWith('#'):
                    var m = System.Text.RegularExpressions.Regex.Match(d, @"^#\s*include\s*(<[A-Za-z0-9_+./-]+>|""robo\.h"")\s*(//.*)?$");
                    if (!m.Success || d.Contains(".."))
                        return new(d.Replace(" ", "").StartsWith("#include")
                            ? "Màn chơi chỉ cho #include thư viện chuẩn, ví dụ #include <iostream> hay #include <vector>."
                            : $"Màn chơi không dùng chỉ thị {d.Split(' ', 2)[0]} (chỉ dùng #include). Em viết thẳng code ra nhé.", i + 1);
                    break;
                case "go" when System.Text.RegularExpressions.Regex.IsMatch(d, @"^(_\s+)?""C""$|^import\s+(_\s+)?""C""|#cgo|//\s*go:"):
                    return new("Màn chơi không dùng cgo (import \"C\") hay chỉ thị //go:.", i + 1);
            }
        }
        return null;
    }

    /// <summary>Lỗi biên dịch: bỏ đường dẫn, lấy dòng lỗi đầu tiên trong code học sinh (không phải thư viện robo).</summary>
    public static LoiBienDichGame LamGonLoiBienDich(string loi, string tenFile)
    {
        var ten = System.Text.RegularExpressions.Regex.Escape(tenFile);
        var m = System.Text.RegularExpressions.Regex.Match(loi, $@"{ten}(?::(\d+)|\((\d+),)");
        int? dong = m.Success && int.TryParse(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value, out var d) ? d : null;
        var gon = string.Join('\n', loi.Split('\n').Select(x => x.TrimEnd()).Where(x => x.Length > 0).Distinct().Take(30));
        return new(gon.Length > 3000 ? gon[..3000] + "…" : gon, dong);
    }

    static JsonObject? DocDongKetQua(string dauRa, string nonce)
    {
        var dong = dauRa.Split('\n', StringSplitOptions.TrimEntries).LastOrDefault(d => nonce.Length > 0 && d.StartsWith(nonce, StringComparison.Ordinal));
        if (dong is null) return null;
        try { return JsonNode.Parse(dong[nonce.Length..]) as JsonObject is { } o && o["loai"] is JsonValue ? o : null; }
        catch (JsonException) { return null; }
    }

    public sealed record KetQuaCham(bool Qua, bool Gon, bool Nhanh, int SoDong, JsonArray BanDo);

    /// <summary>
    /// Kết quả luật chơi: dòng bắt đầu bằng <paramref name="nonce"/> (luật chơi in, code học sinh không biết nonce).
    /// Null nếu không có dòng đó hoặc sai kiểu.
    /// </summary>
    public static KetQuaCham? DocKetQua(string dauRa, string nonce)
    {
        var dong = dauRa.Split('\n', StringSplitOptions.TrimEntries).LastOrDefault(d => nonce.Length > 0 && d.StartsWith(nonce, StringComparison.Ordinal));
        if (dong is null) return null;
        try
        {
            if (JsonNode.Parse(dong[nonce.Length..]) is not JsonObject o) return null;
            static bool? Bool(JsonNode? n) => n is JsonValue v && v.TryGetValue<bool>(out var x) ? x : null;
            if (Bool(o["qua"]) is not { } qua || Bool(o["gon"]) is not { } gon || Bool(o["nhanh"]) is not { } nhanh) return null;
            var soDong = o["soDong"] is JsonValue sv && sv.TryGetValue<int>(out var sd) ? sd : 0;
            return new(qua, gon, nhanh, soDong, o["banDo"] as JsonArray ?? []);
        }
        catch (JsonException) { return null; }
    }
}
