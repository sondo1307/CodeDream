using System.Security.Claims;
using System.Text.Json;
using CodeDream.HocCode.ChayCode;
using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Models;
using CodeDream.HocCode.SoanBai;

namespace CodeDream.HocCode.DeThi;

/// <summary>
/// API đề thi / bài kiểm tra.
/// /api/de-thi/...: học sinh xem đề được giao, bắt đầu, làm và nộp bài (thầy cô dùng để xem thử như học sinh, không nộp được).
/// /api/quan-ly-de-thi/...: thầy cô, quản trị tạo / sửa đề, soạn bài riêng của đề (cùng dạng API với /api/soan-bai để dùng lại
/// trang Soạn bài), xem kết quả. Học sinh gọi nhóm này luôn nhận 403.
/// </summary>
public static class DeThiEndpoints
{
    public static void MapDeThi(RouteGroupBuilder api)
    {
        // ---------- Học sinh ----------
        var hs = api.MapGroup("/de-thi");
        hs.MapGet("", (HttpContext ctx, DeThiDichVu dv) => Chay(ctx, async nd => await dv.DanhSachAsync(nd, ctx.RequestAborted)));
        hs.MapGet("/{id}", (string id, HttpContext ctx, DeThiDichVu dv) => Chay(ctx, async nd => await dv.XemAsync(nd, id, ctx.RequestAborted)));
        hs.MapPost("/{id}/bat-dau", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => { await dv.BatDauAsync(nd, id, ctx.RequestAborted); return await dv.XemAsync(nd, id, ctx.RequestAborted); }));
        hs.MapPost("/{id}/ket-thuc", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => { await dv.KetThucAsync(nd, id, ctx.RequestAborted); return await dv.XemAsync(nd, id, ctx.RequestAborted); }));
        hs.MapGet("/{id}/bai/{baiId}", (string id, string baiId, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => BaiChoHocSinh(await dv.LayBaiAsync(nd, id, baiId, ctx.RequestAborted))));
        hs.MapGet("/{id}/bai-nop/{baiId}", (string id, string baiId, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await dv.LanNopCuaToiAsync(nd, id, baiId, ctx.RequestAborted)));
        hs.MapPost("/{id}/nop", (string id, YeuCauNopThi yc, HttpContext ctx, DeThiDichVu dv, ChamBai cham, BoChayCode b) =>
        {
            if (!QuyenChay.Duoc(ctx, b, yc.NgonNgu ?? ""))
                return Task.FromResult(Loi("Chỉ chấm bài được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly).", 403));
            return Chay(ctx, async nd => await dv.NopAsync(nd, id, yc,
                (bai, testAn, kiem) => cham.ChamAsync(kiem, bai.SoSanh, bai.Tests, testAn, yc.NgonNgu!, yc.Code!, ctx.RequestAborted), ctx.RequestAborted));
        });

        // ---------- Thầy cô ----------
        var tc = api.MapGroup("/quan-ly-de-thi");
        tc.MapGet("", (HttpContext ctx, DeThiDichVu dv) => Chay(ctx, async nd =>
        {
            var ds = await dv.CuaThayCoAsync(nd, ctx.RequestAborted);
            var lop = ds.All(d => DeThiDichVu.DuocSua(nd, d)) ? new HashSet<Guid>() : await dv.IdLopCuaToiAsync(nd, ctx.RequestAborted);
            return ds.Select(d => TomTat(d, nd, dv, lop)).ToList();
        }));
        tc.MapGet("/{id}", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await ChiTietAsync(await dv.DeThayCoXemAsync(nd, id, ctx.RequestAborted), nd, dv, ctx.RequestAborted)));
        tc.MapPost("", (YeuCauLuuDe yc, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await ChiTietAsync(await dv.LuuAsync(nd, null, yc, ctx.RequestAborted), nd, dv, ctx.RequestAborted)));
        tc.MapPut("/{id}", (string id, YeuCauLuuDe yc, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await ChiTietAsync(await dv.LuuAsync(nd, id, yc, ctx.RequestAborted), nd, dv, ctx.RequestAborted)));
        // Chỉ đổi các lớp mình phụ trách được giao đề (thầy cô thêm đề công khai vào lớp mình), không nhận nội dung đề.
        tc.MapPut("/{id}/lop", (string id, YeuCauGiaoLop yc, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await ChiTietAsync(await dv.GiaoLopAsync(nd, id, yc, ctx.RequestAborted), nd, dv, ctx.RequestAborted)));
        tc.MapDelete("/{id}", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, nd => Task.FromResult<object>(dv.Xoa(nd, id) ? new { daXoa = true } : throw new LoiDeThi("Không có đề thi này.", 404))));
        tc.MapGet("/{id}/ket-qua", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await dv.KetQuaAsync(nd, id, ctx.RequestAborted)));
        tc.MapGet("/{id}/ket-qua/{userId:guid}", (string id, Guid userId, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, async nd => await dv.LanNopCuaHocSinhAsync(nd, id, userId, ctx.RequestAborted)));

        // Bài riêng của đề: cùng đường dẫn con và dạng dữ liệu với /api/soan-bai (trang soan-bai.html?de=<mã đề> dùng lại).
        var br = tc.MapGroup("/{id}/bai-rieng");
        br.MapGet("/cay", (string id, HttpContext ctx, DeThiDichVu dv) => Chay(ctx, nd => Task.FromResult(CayBaiRieng(dv.DeDuocSua(nd, id), dv))));
        br.MapGet("/bai/{baiId}", (string id, string baiId, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, nd => { var (de, ban) = dv.XemBaiRieng(nd, id, baiId); return Task.FromResult(NoiDungBaiRieng(de, ban, dv)); }));
        br.MapGet("/bai-moi", (string id, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, nd => { var (ma, thuTu) = dv.GoiYBaiRieng(nd, id); return Task.FromResult<object>(new { id = ma, thuTu, chuong = (object?)null }); }));
        br.MapPost("/bai", (string id, YeuCauLuuBai yc, HttpContext ctx, DeThiDichVu dv, BoChayCode b) =>
            Chay(ctx, nd => Task.FromResult(LuuBaiRieng(dv, nd, id, yc, laMoi: true, b))));
        br.MapPut("/bai/{baiId}", (string id, string baiId, YeuCauLuuBai yc, HttpContext ctx, DeThiDichVu dv, BoChayCode b) =>
            Chay(ctx, nd => Task.FromResult(LuuBaiRieng(dv, nd, id, yc with { Id = baiId }, laMoi: false, b))));
        br.MapDelete("/bai/{baiId}", (string id, string baiId, HttpContext ctx, DeThiDichVu dv) =>
            Chay(ctx, nd => Task.FromResult<object>(dv.XoaBaiRieng(nd, id, baiId) ? new { conBai = false } : throw new LoiDeThi("Đề không có bài riêng này.", 404))));
        br.MapPost("/chay-thu", (string id, YeuCauChayThu yc, HttpContext ctx, DeThiDichVu dv, ChamBai cham, BoChayCode b) =>
        {
            if (!QuyenChay.Duoc(ctx, b, yc.NgonNgu ?? ""))
                return Task.FromResult(Loi("Chỉ chạy thử được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly).", 403));
            return Chay(ctx, async nd => await ChayThuBaiRiengAsync(dv, nd, id, yc, cham, ctx.RequestAborted));
        });
    }

    static IResult Loi(string message, int status) => Results.Json(new { loi = message }, statusCode: status);

    static async Task<IResult> Chay(HttpContext ctx, Func<NguoiDungHienTai, Task<object>> lam)
    {
        if (NguoiDungHienTai.Tu(ctx.User) is not { } nd) return Loi("Em cần đăng nhập trước.", 401);
        try { return Results.Ok(await lam(nd)); }
        catch (LoiDeThi e) { return Loi(e.Message, e.Status); }
        catch (LoiSoanBai e) { return Loi(e.Message, e.Status); }
        catch (QldtException e) { return Loi(e.Message, e.Status); }
        catch (ArgumentException e) { return Loi(e.Message, 400); }
        catch (InvalidOperationException e) { return Loi(e.Message, 503); }
    }

    /// <summary>Bài như /api/bai-hoc/{id}: không gợi ý soạn sẵn, test ẩn chỉ báo số lượng; kèm điểm tối đa của bài trong đề.</summary>
    public static object BaiChoHocSinh(BaiTrongLuot b)
    {
        var json = JsonSerializer.SerializeToNode(b.Bai, JsonSerializerOptions.Web)!.AsObject();
        json["soTestAn"] = b.SoTestAn;
        json["coKiemTra"] = b.CoKiemTra;
        json["diemToiDa"] = b.Diem;
        json.Remove("goiYSoanSan");
        return json;
    }

    /// <summary>
    /// Lớp của đề cho người xem (<see cref="DeThiDichVu.LopHienCho"/>): người không sửa được đề chỉ thấy lớp mình phụ trách;
    /// <c>banGiao</c> = lớp do chính người xem giao (người không sửa được đề chỉ bỏ giao được những lớp này).
    /// </summary>
    static object[] LopCho(DeKiemTra d, NguoiDungHienTai nd, IReadOnlySet<Guid> lopCuaToi) =>
        DeThiDichVu.LopHienCho(nd, d, lopCuaToi).Select(l => (object)new { l.Id, l.Ten, banGiao = l.NguoiGiaoId == nd.UserId }).ToArray();

    /// <summary>Số lượt làm: người sửa được đề thấy cả đề; thầy cô khác xem theo lớp mình ở tab Kết quả (null ở đây).</summary>
    static int? SoLuot(DeKiemTra d, NguoiDungHienTai nd, DeThiDichVu dv) => DeThiDichVu.DuocSua(nd, d) ? dv.Store.LuotCua(d.Id).Count : null;

    static object TomTat(DeKiemTra d, NguoiDungHienTai nd, DeThiDichVu dv, IReadOnlySet<Guid> lopCuaToi) => new
    {
        d.Id, d.Ten, d.ThoiGianPhut, d.MoLuc, d.DongLuc, lop = LopCho(d, nd, lopCuaToi), soBai = d.Bai.Count, d.TongDiem, d.NguoiTao, d.LucSua, d.CongKhai,
        cuaToi = d.NguoiTaoId == nd.UserId,
        trangThai = LuatDeThi.TrangThai(d, DateTimeOffset.UtcNow), duocSua = DeThiDichVu.DuocSua(nd, d), soLuot = SoLuot(d, nd, dv),
    };

    static async Task<object> ChiTietAsync(DeKiemTra d, NguoiDungHienTai nd, DeThiDichVu dv, CancellationToken ct) =>
        ChiTiet(d, nd, dv, DeThiDichVu.DuocSua(nd, d) ? null : await dv.IdLopCuaToiAsync(nd, ct));

    /// <summary>
    /// Đề để sửa / xem: thông tin, bài (tên, chương, số test), lớp, chế độ công khai. Không kèm test ẩn hay lời giải của bài riêng
    /// (người xem đề công khai cũng chỉ nhận đúng phần này). Người không sửa được đề chỉ thấy lớp mình phụ trách
    /// (<paramref name="lopCuaToi"/>) cùng số lớp khác, không thấy số lượt làm của cả đề.
    /// </summary>
    internal static object ChiTiet(DeKiemTra d, NguoiDungHienTai nd, DeThiDichVu dv, IReadOnlySet<Guid>? lopCuaToi = null) => new
    {
        d.Id, d.Ten, d.MoTa, d.ThoiGianPhut, d.MoLuc, d.DongLuc, lop = LopCho(d, nd, lopCuaToi ?? new HashSet<Guid>()),
        soLopKhac = d.Lop.Count - DeThiDichVu.LopHienCho(nd, d, lopCuaToi ?? new HashSet<Guid>()).Count,
        d.TongDiem, d.PhienBan, d.PhienBanLop, d.NguoiTao, d.NguoiSua, d.LucSua,
        d.CongKhai, cuaToi = d.NguoiTaoId == nd.UserId, duocGiaoLop = DeThiDichVu.DuocGiaoLop(nd, d),
        trangThai = LuatDeThi.TrangThai(d, DateTimeOffset.UtcNow), duocSua = DeThiDichVu.DuocSua(nd, d), soLuot = SoLuot(d, nd, dv),
        bai = d.Bai.Select(b =>
        {
            var ban = b.Rieng ? d.LayBaiRieng(b.BaiId) : null;
            var bk = b.Rieng ? null : dv.Kho.Lay(b.BaiId);
            var chuong = (ban?.Bai.Chuong ?? bk?.Chuong) is { } c ? dv.Kho.LayChuong(c)?.Ten : null;
            return new
            {
                b.BaiId, b.Diem, b.Rieng, tieuDe = dv.TieuDe(d, b), chuong, maGoc = ban?.Bai.MaGoc ?? bk?.MaGoc,
                soVidu = (ban?.Bai.Tests ?? bk?.Tests)?.Count ?? 0,
                soTestAn = ban?.TestAn.Count ?? (bk is null ? 0 : dv.Kho.SoTestAn(b.BaiId)),
                conBai = ban is not null || bk is not null,
            };
        }),
    };

    /// <summary>Cây cho trang Soạn bài ở chế độ đề thi: một "chương" gồm các bài riêng; <c>chuongThat</c> để chọn chương lấy code khởi đầu.</summary>
    internal static object CayBaiRieng(DeKiemTra de, DeThiDichVu dv) => new
    {
        de = new { de.Id, de.Ten },
        chuong = new[]
        {
            new
            {
                id = de.Id, ten = de.Ten, tenNgan = de.Ten, nhom = DeThiDichVu.NhomBaiRieng, thuTu = 0,
                bai = de.BaiRieng.OrderBy(b => b.Bai.ThuTu).Select(b => new
                {
                    b.Bai.Id, b.Bai.TieuDe, b.Bai.ThuTu, soHienThi = b.Bai.ThuTu, b.Bai.DoKho, b.Bai.MaGoc,
                    daSoan = true, laBaiMoi = true, nguoiSua = b.NguoiSua, lucSua = b.LucSua,
                }).ToList(),
            },
        },
        chuongThat = dv.Kho.DanhSachChuong().OrderBy(c => c.ThuTu)
            .Select(c => new
            {
                c.Id, c.Ten, tenNgan = ChuongTichHop.TenNgan(c.Ten), nhom = ChuongTichHop.NhomCua(c.Ten),
                macDinh = SoanBaiEndpoints.MacDinhChuong(dv.Kho.LayChuong(c.Id)),
            }),
    };

    /// <summary>Như SoanBaiEndpoints.XemBai: đủ mọi thứ để soạn bài riêng (chỉ người sửa được đề mới gọi được).</summary>
    static object NoiDungBaiRieng(DeKiemTra de, BanSoanBai ban, DeThiDichVu dv)
    {
        var bai = ban.Bai;
        var ch = bai.Chuong is { } c ? dv.Kho.LayChuong(c) : null;
        static string Dau(string x) => x.Length <= SoanBaiEndpoints.KyTuGuiToiDa ? x : x[..SoanBaiEndpoints.KyTuGuiToiDa];
        return new
        {
            bai = bai with { GoiYSoanSan = bai.GoiYSoanSan ?? [], Tests = bai.Tests ?? [] },
            chuong = ch is null ? null : new { ch.Id, ch.Ten, ch.NhomTuoi, ch.CodeMau, ch.KhaiNiemChuaDay, ch.BacGoiYToiDa, ch.SoBaiDau },
            testAn = ban.TestAn.Select((t, i) => t.DauVao.Length > SoanBaiEndpoints.KyTuGuiToiDa || t.MongDoi.Length > SoanBaiEndpoints.KyTuGuiToiDa
                ? (object)new { giu = i, lon = true, dauVao = Dau(t.DauVao), mongDoi = Dau(t.MongDoi), doDaiVao = t.DauVao.Length, doDaiRa = t.MongDoi.Length }
                : new { dauVao = t.DauVao, mongDoi = t.MongDoi }),
            loiGiaiMau = ban.LoiGiaiMau,
            ngonNguLoiGiai = ban.NgonNguLoiGiai,
            nguonLoiGiai = ban.LoiGiaiMau is null ? null : "ban-soan",
            coKiemTra = false,
            coBanGoc = false,
            daSoan = true,
            laBaiMoi = true,
            phienBan = ban.PhienBan,
            nguoiSua = ban.NguoiSua,
            lucSua = ban.LucSua,
            lichSu = ban.LichSu.Reverse().Take(10),
            diem = de.Bai.FirstOrDefault(b => b.BaiId == bai.Id)?.Diem,
        };
    }

    static object LuuBaiRieng(DeThiDichVu dv, NguoiDungHienTai nd, string deId, YeuCauLuuBai yc, bool laMoi, BoChayCode b)
    {
        var ban = dv.LuuBaiRieng(nd, deId, yc, laMoi, b.DanhSach().Select(n => n.Id).ToList());
        var (de, moi) = dv.XemBaiRieng(nd, deId, ban.Bai.Id);
        return NoiDungBaiRieng(de, moi, dv);
    }

    /// <summary>Chạy thử lời giải bài riêng với các test đang soạn, bằng đúng bộ chấm khi học sinh nộp.</summary>
    public static async Task<object> ChayThuBaiRiengAsync(DeThiDichVu dv, NguoiDungHienTai nd, string deId, YeuCauChayThu yc, ChamBai cham, CancellationToken ct)
    {
        var de = dv.DeDuocSua(nd, deId);
        if (string.IsNullOrWhiteSpace(yc.Code)) throw new LoiDeThi("Chưa có lời giải để chạy thử.");
        if (string.IsNullOrWhiteSpace(yc.NgonNgu)) throw new LoiDeThi("Chọn ngôn ngữ của lời giải.");
        var soSanh = yc.SoSanh ?? "token";
        if (!SoanBaiStore.CachSoSanh.Contains(soSanh) || soSanh == "kiem-tra") throw new LoiDeThi("Cách so đáp án không hợp lệ.");
        var cu = yc.BaiId is { } id ? de.LayBaiRieng(id) : null;
        var tests = SoanBaiStore.DoiTestVoi(yc.Tests ?? [], () => []);
        var testAn = SoanBaiStore.DoiTestVoi(yc.TestAn ?? [], () => cu?.TestAn ?? []);
        if (tests.Count + testAn.Count == 0) throw new LoiDeThi("Chưa có test nào để chạy thử.");
        if (tests.Count + testAn.Count > SoanBaiStore.SoTestToiDa) throw new LoiDeThi($"Tối đa {SoanBaiStore.SoTestToiDa} test.");
        return await cham.ChamAsync(null, soSanh, tests, testAn, yc.NgonNgu, yc.Code, ct);
    }
}
