using System.Security.Claims;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;

namespace CodeDream.HocCode.SoanBai;

/// <summary>Chạy thử lời giải với bộ test đang soạn (chưa lưu). <see cref="BaiId"/>: bài đang sửa (để giữ test ẩn lớn, dùng chương trình kiểm tra riêng).</summary>
public sealed record YeuCauChayThu(string? BaiId, string? NgonNgu, string? Code, string? SoSanh, List<TestSoan>? Tests, List<TestSoan>? TestAn);

/// <summary>
/// API trang soạn bài (/api/soan-bai/...). Chỉ thầy cô, quản trị: học sinh luôn nhận 403, không bao giờ thấy test ẩn hay lời giải mẫu
/// qua đây. Các hàm xử lý để public static để kiểm thử phân quyền không cần dựng máy chủ.
/// </summary>
public static class SoanBaiEndpoints
{
    public const string LoiKhongPhaiThayCo = "Chỉ thầy cô hoặc quản trị mới dùng được trang soạn bài.";
    /// <summary>Test lớn hơn ngần này ký tự chỉ gửi đoạn đầu để xem; khi lưu trang gửi lại "giữ nguyên test cũ".</summary>
    public const int KyTuGuiToiDa = 20_000;

    public static void MapSoanBai(RouteGroupBuilder api)
    {
        var g = api.MapGroup("/soan-bai");
        g.MapGet("/cay", (HttpContext ctx, SoanBaiStore s) => Cay(ctx.User, s));
        g.MapGet("/bai/{id}", (string id, HttpContext ctx, SoanBaiStore s) => XemBai(id, ctx.User, s));
        g.MapGet("/bai-moi", (string chuong, HttpContext ctx, SoanBaiStore s) => BaiMoi(chuong, ctx.User, s));
        g.MapPost("/bai", (YeuCauLuuBai yc, HttpContext ctx, SoanBaiStore s, BoChayCode b) =>
            Luu(yc, laMoi: true, ctx.User, s, b.DanhSach().Select(n => n.Id).ToList()));
        g.MapPut("/bai/{id}", (string id, YeuCauLuuBai yc, HttpContext ctx, SoanBaiStore s, BoChayCode b) =>
            Luu(yc with { Id = id }, laMoi: false, ctx.User, s, b.DanhSach().Select(n => n.Id).ToList()));
        g.MapDelete("/bai/{id}", (string id, HttpContext ctx, SoanBaiStore s) => Bo(id, ctx.User, s));
        g.MapPost("/bai/{id}/nhan-ban", (string id, HttpContext ctx, SoanBaiStore s) => NhanBan(id, ctx.User, s));
        g.MapPut("/thu-tu", (YeuCauSapXep yc, HttpContext ctx, SoanBaiStore s) => SapXep(yc, ctx.User, s));
        g.MapPost("/chay-thu", async (YeuCauChayThu yc, HttpContext ctx, SoanBaiStore s, ChamBai cham, BoChayCode b) =>
        {
            if (ThayCo(ctx.User) is null) return Loi(LoiKhongPhaiThayCo, 403);
            if (!QuyenChay.Duoc(ctx, b, yc.NgonNgu ?? ""))
                return Loi("Chỉ chạy thử được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly).", 403);
            return await ChayThuAsync(yc, ctx.User, s, cham, ctx.RequestAborted);
        });
    }

    static NguoiDungHienTai? ThayCo(ClaimsPrincipal u) => NguoiDungHienTai.Tu(u) is { LaNguoiDay: true } nd ? nd : null;

    static IResult Loi(string message, int status) => Results.Json(new { loi = message }, statusCode: status);

    /// <summary>Nhóm → chương → bài (chỉ bài theo chương: bài lẻ của bộ kiểm thử không soạn ở đây).</summary>
    public static IResult Cay(ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is null) return Loi(LoiKhongPhaiThayCo, 403);
        var ban = s.TatCa();
        var bai = s.Kho.DanhSach().Where(b => b.Chuong is not null).ToLookup(b => b.Chuong!);
        return Results.Ok(new
        {
            chuong = s.Kho.DanhSachChuong().OrderBy(c => c.ThuTu).Select(c => new
            {
                c.Id, c.Ten, tenNgan = ChuongTichHop.TenNgan(c.Ten), nhom = ChuongTichHop.NhomCua(c.Ten), c.ThuTu,
                // Giá trị mặc định của chương: đổi chương trên trang soạn thì lấy đúng code khởi đầu, nhóm tuổi... của chương mới.
                macDinh = MacDinhChuong(s.Kho.LayChuong(c.Id), s.Kho),
                bai = bai[c.Id].Select(b => new
                {
                    b.Id, b.TieuDe, b.ThuTu, b.SoHienThi, b.DoKho, b.MaGoc,
                    // Số test (chỉ số lượng, không gửi dữ liệu test ẩn): trang Đề thi hiện ngay khi chọn bài vào đề chưa lưu.
                    soVidu = s.Kho.Lay(b.Id)?.Tests?.Count ?? 0,
                    soTestAn = s.Kho.SoTestAn(b.Id),
                    daSoan = ban.ContainsKey(b.Id),
                    laBaiMoi = ban.TryGetValue(b.Id, out var x) && x.LaBaiMoi,
                    nguoiSua = x?.NguoiSua,
                    lucSua = x?.LucSua,
                }),
            }),
        });
    }

    /// <summary>Đủ mọi thứ của một bài để soạn: bài như file, chương (giá trị mặc định), test ẩn, gợi ý, lời giải mẫu, ai sửa lúc nào.</summary>
    public static IResult XemBai(string id, ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is null) return Loi(LoiKhongPhaiThayCo, 403);
        if (s.Kho.LayTho(id) is not { } bai) return Loi("Không có bài này.", 404);
        return Results.Ok(NoiDungBai(bai, s));
    }

    /// <summary>Giá trị mặc định của chương mà bài kế thừa (code khởi đầu chung, nhóm tuổi, khái niệm chưa dạy, bậc gợi ý, số bài đầu).</summary>
    public static object? MacDinhChuong(ChuongHoc? ch, Services.BaiHocStore? kho = null) =>
        ch is null ? null : new { ch.Id, ch.Ten, ch.NhomTuoi, ch.CodeMau, ch.KhaiNiemChuaDay, ch.BacGoiYToiDa, SoBaiDau = kho?.SoBaiDau(ch.Id) ?? ch.SoBaiDau };

    static object NoiDungBai(BaiHoc bai, SoanBaiStore s)
    {
        var ch = bai.Chuong is { } c ? s.Kho.LayChuong(c) : null;
        var ban = s.Lay(bai.Id);
        var (loiGiai, ngonNguLoiGiai, nguonLoiGiai) = s.LoiGiai(bai.Id);
        static string Dau(string x) => x.Length <= KyTuGuiToiDa ? x : x[..KyTuGuiToiDa];
        return new
        {
            bai = bai with { GoiYSoanSan = bai.GoiYSoanSan ?? [], Tests = bai.Tests ?? [] },
            chuong = MacDinhChuong(ch, s.Kho),
            testAn = s.Kho.TestAn(bai.Id).Select((t, i) => t.DauVao.Length > KyTuGuiToiDa || t.MongDoi.Length > KyTuGuiToiDa
                ? (object)new { giu = i, lon = true, dauVao = Dau(t.DauVao), mongDoi = Dau(t.MongDoi), doDaiVao = t.DauVao.Length, doDaiRa = t.MongDoi.Length }
                : new { dauVao = t.DauVao, mongDoi = t.MongDoi }),
            loiGiaiMau = loiGiai,
            ngonNguLoiGiai,
            nguonLoiGiai,
            coKiemTra = s.Kho.ChuongTrinhKiemTra(bai.Id) is not null,
            coBanGoc = s.Kho.CoBanGoc(bai.Id),
            daSoan = ban is not null,
            laBaiMoi = ban?.LaBaiMoi == true,
            phienBan = s.PhienBanHienTai(bai.Id),
            nguoiSua = ban?.NguoiSua,
            lucSua = ban?.LucSua,
            lichSu = (ban?.LichSu ?? []).Reverse().Take(10),
        };
    }

    /// <summary>Mã và thứ tự gợi ý cho bài mới cuối chương.</summary>
    public static IResult BaiMoi(string chuong, ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is null) return Loi(LoiKhongPhaiThayCo, 403);
        try
        {
            var (id, thuTu) = s.GoiYBaiMoi(chuong);
            var ch = s.Kho.LayChuong(chuong)!;
            return Results.Ok(new { id, thuTu, chuong = MacDinhChuong(ch, s.Kho) });
        }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
    }

    public static IResult Luu(YeuCauLuuBai yc, bool laMoi, ClaimsPrincipal u, SoanBaiStore s, IReadOnlyCollection<string> ngonNgu)
    {
        if (ThayCo(u) is not { } nd) return Loi(LoiKhongPhaiThayCo, 403);
        try
        {
            var ban = s.Luu(yc, nd, laMoi, ngonNgu);
            return Results.Ok(NoiDungBai(s.Kho.LayTho(ban.Bai.Id)!, s));
        }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
    }

    public static IResult Bo(string id, ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is not { } nd) return Loi(LoiKhongPhaiThayCo, 403);
        try { return s.Bo(id, nd) ? Results.Ok(new { conBai = s.Kho.Lay(id) is not null }) : Loi("Bài này chưa có bản soạn nào.", 404); }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
    }

    /// <summary>Nhân bản bài (cùng quyền với sửa bài): trả nội dung bản sao để trang mở ngay.</summary>
    public static IResult NhanBan(string id, ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is not { } nd) return Loi(LoiKhongPhaiThayCo, 403);
        try
        {
            var ban = s.NhanBan(id, nd);
            return Results.Ok(NoiDungBai(s.Kho.LayTho(ban.Bai.Id)!, s));
        }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
    }

    /// <summary>Lưu thứ tự bài kéo thả; trả lại cây bài mới.</summary>
    public static IResult SapXep(YeuCauSapXep yc, ClaimsPrincipal u, SoanBaiStore s)
    {
        if (ThayCo(u) is not { } nd) return Loi(LoiKhongPhaiThayCo, 403);
        try { s.SapXep(yc.Chuong, nd); }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
        return Cay(u, s);
    }

    /// <summary>Chấm lời giải với các test đang soạn bằng đúng bộ chấm khi học sinh nộp bài.</summary>
    public static async Task<IResult> ChayThuAsync(YeuCauChayThu yc, ClaimsPrincipal u, SoanBaiStore s, ChamBai cham, CancellationToken ct)
    {
        if (ThayCo(u) is null) return Loi(LoiKhongPhaiThayCo, 403);
        if (string.IsNullOrWhiteSpace(yc.Code)) return Loi("Chưa có lời giải để chạy thử.", 400);
        if (string.IsNullOrWhiteSpace(yc.NgonNgu)) return Loi("Chọn ngôn ngữ của lời giải.", 400);
        var soSanh = yc.SoSanh ?? "token";
        if (!SoanBaiStore.CachSoSanh.Contains(soSanh)) return Loi("Cách so đáp án không hợp lệ.", 400);
        var baiCu = yc.BaiId is { } id && s.Kho.Lay(id) is not null ? id : null;
        try
        {
            var tests = s.DoiTest(yc.Tests ?? [], null);
            var testAn = s.DoiTest(yc.TestAn ?? [], baiCu);
            if (tests.Count + testAn.Count == 0) return Loi("Chưa có test nào để chạy thử.", 400);
            if (tests.Count + testAn.Count > SoanBaiStore.SoTestToiDa) return Loi($"Tối đa {SoanBaiStore.SoTestToiDa} test.", 400);
            return Results.Ok(await cham.ChamAsync(baiCu, soSanh, tests, testAn, yc.NgonNgu, yc.Code, ct));
        }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
        catch (ArgumentException e) { return Loi(e.Message, 400); }
        catch (InvalidOperationException e) { return Loi(e.Message, 503); }
    }
}
