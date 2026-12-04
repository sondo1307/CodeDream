using System.Security.Cryptography;
using System.Text.Json;
using CodeDream.HocOnline.DangNhap;
using CodeDream.HocOnline.LiveKit;
using CodeDream.HocOnline.NhanDien;

namespace CodeDream.HocOnline.Lop;

public sealed record YeuCauTrangThai(string? Tab, bool? Tay);
public sealed record YeuCauAnhLoi(string? Loai, string? Loi, string? Yc, string? Tab);
public sealed record YeuCauDanhTinh(string? DanhTinh);
public sealed record YeuCauLenh(string? Loai, List<string>? Toi);
public sealed record YeuCauTatMic(string? DanhTinh, string? TrackSid);
public sealed record YeuCauKhoaMic(bool Khoa);
public sealed record YeuCauCheDoChat(string? CheDo);
public sealed record YeuCauCoPhep(string? DanhTinh, bool CoPhep);

public static partial class LopEndpoints
{
    static readonly TimeSpan HanMa = TimeSpan.FromHours(6);
    /// <summary>Lệnh kiem-tra: học sinh gửi ảnh / báo lỗi trong chừng này.</summary>
    static readonly TimeSpan HanAnh = TimeSpan.FromMinutes(2);
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>Địa chỉ trình duyệt kết nối LiveKit: cấu hình, hoặc ws(s)://{tên máy đang mở web}:7880.</summary>
    static string UrlTrinhDuyet(LiveKitOptions lk, HttpContext ctx) => !string.IsNullOrEmpty(lk.UrlTrinhDuyet) ? lk.UrlTrinhDuyet
        : $"{(ctx.Request.IsHttps ? "wss" : "ws")}://{ctx.Request.Host.Host}:7880";

    static string Ngau() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(6));

    static string? Tab(string? t) => t is "an" or "hien" ? t : null;

    static string HocSinhHopLe(string? danhTinh) =>
        danhTinh is { Length: > 3 and <= 64 } d && d.StartsWith("hv-", StringComparison.Ordinal)
            ? d : throw LoiApi.SaiDuLieu("Danh tính học sinh không hợp lệ.");

    public static void MapLop(this WebApplication app)
    {
        // Link cố định của lớp: chuyển sang trang theo vai trò (trang tự gọi /vao và báo lỗi nếu không vào được).
        app.MapGet("/lop/{id:guid}", (Guid id, HttpContext ctx) =>
            NguoiDung.Tu(ctx.User) is { } nd
                ? Results.Redirect(nd.LaNguoiDay ? $"/giao-vien.html?lop={id}" : $"/hoc-vien.html?lop={id}")
                : Results.Redirect("/dang-nhap.html?tiep=" + Uri.EscapeDataString($"/lop/{id}")));

        app.MapGet("/api/lop", async (HttpContext ctx, QuyenLop quyen) =>
        {
            var nd = NguoiDung.Tu(ctx.User) ?? throw new LoiApi(401, "Bạn cần đăng nhập trước.");
            var ds = await quyen.LopCuaToi(nd, ctx.RequestAborted);
            return ds.Where(l => l.LaOnline).Select(l => new
            {
                id = l.Id, ten = l.Ten, maLop = l.MaLop, khoaHoc = l.KhoaHoc, giaoVien = l.GiaoVien?.HoTen, link = $"/lop/{l.Id}",
            });
        });

        var g = app.MapGroup("/api/lop/{id:guid}");

        // ---------- Chung ----------

        // (mục 58) diDong=true: học sinh vào bằng thiết bị không chia sẻ được màn hình (trình duyệt tự khai).
        g.MapPost("/vao", async (Guid id, string? phong, bool? diDong, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho,
            DieuPhoiLop dp, MaTruyCap ma, LiveKitOptions lk, KhoLich lich, KhoBuoi khoBuoi, DiemDanhLop diemDanh, DongHoLop dongHo,
            CheDoThu cheDoThu, GiamSatThietBi thietBi) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var nd = t.Nguoi;
            // (v3) Lịch: khoá → 423 kèm lich (quan-tri không bị khoá; chế độ thử: không ai bị khoá, mục 12.5).
            var thu = cheDoThu.Bat;
            var (k, lichDto) = await TinhLichLop(id, nd, lich, khoBuoi, thu, ctx.RequestAborted);
            if (LuatVaoLop.BiKhoa(k, nd.VaiTro, thu))
                throw new LoiApi(423, k.Loi ?? "Lớp chưa mở.") { Them = new() { ["lich"] = lichDto } };
            // Buổi hiện tại vẫn theo lịch thật: chế độ thử ngoài giờ → null (không điểm danh, không tự ghi, không tự kết thúc).
            var hienTai = k.HienTai;
            if (nd.LaNguoiDay)
            {
                t.DungBuoiDayThay(hienTai, thu);
                // Người dạy vào là mở lại lớp (cả buổi đã bấm kết thúc, còn trong cửa sổ của buổi).
                kho.MoLai(id);
                if (hienTai is not null)
                {
                    var f = khoBuoi.LayHoacTao(id, hienTai);
                    bool moLai;
                    lock (f.Khoa) { moLai = f.KetThucLuc is not null; f.KetThucLuc = null; }
                    if (moLai) khoBuoi.Luu(f);
                }
                diemDanh.NhoTen(id, (t.Lop.HocVien ?? []).Select(h => (h.Id, h.HoTen)));
            }
            else if (hienTai is not null && khoBuoi.Tim(id, hienTai.Id) is { } fb)
            {
                bool daKetThuc;
                lock (fb.Khoa) daKetThuc = fb.KetThucLuc is not null;
                if (daKetThuc) throw new LoiApi(410, "Lớp học đã kết thúc.");
            }
            // Học sinh không dựng lại lớp vừa kết thúc (410). Chế độ thử ngoài mọi buổi: vào lượt thử mới được.
            if (LuatVaoLop.BoQuaDauKetThuc(nd.LaHocSinh, thu, hienTai)) kho.MoLai(id);
            var l = nd.LaHocSinh ? kho.LayChoHocSinh(id) : kho.Lay(id);
            if (nd.LaHocSinh && nd.HocVienId is { } hvId) diemDanh.NhoTen(id, [(hvId, nd.HoTen)]);
            var doiBuoi = DongHoLop.DatBuoi(l, hienTai);
            string tenPhong;
            int? nhomSo;
            lock (l.Khoa)
            {
                if (nd.LaHocSinh)
                {
                    if (l.BiMoiRa.Contains(nd.DanhTinh))
                        throw LoiApi.KhongCoQuyen("Giáo viên đã mời bạn ra khỏi lớp. Nhờ giáo viên cho vào lại nhé.");
                    if (l.ThietBi.ChanDiDong(diDong == true)) throw LoiApi.KhongCoQuyen(LuatThietBi.LoiDiDong);
                    (tenPhong, nhomSo) = l.PhongCuaHocSinh(nd.DanhTinh);
                    l.PhongHocVien[nd.DanhTinh] = tenPhong;
                }
                else
                {
                    if (phong is null or "" or "chinh") (tenPhong, nhomSo) = (l.PhongChinh, null);
                    else if (int.TryParse(phong, out var so) && l.Nhom?.Ds.Any(n => n.So == so) == true)
                        (tenPhong, nhomSo) = (TenPhong.Nhom(id, so), so);
                    else throw LoiApi.KhongThay("Nhóm này không còn (đã kết thúc chia nhóm).");
                    l.NguoiDayDaVao.Add(nd.DanhTinh);
                }
            }
            await dp.DamBaoPhong(l, tenPhong, ctx.RequestAborted);
            if (nd.LaHocSinh) await thietBi.GhiDiDong(l, nd.DanhTinh, nd.HoTen, diDong == true);
            if (doiBuoi) await dp.PhatTrangThai(l);
            if (nd.LaNguoiDay && hienTai is not null) dongHo.TuGhiSauKhiVao(l);

            bool khoaMic;
            lock (l.Khoa) khoaMic = l.KhoaMic;
            var quyenPhong = nd.LaHocSinh ? QuyenPhong.HocSinh(tenPhong, khoaMic) : QuyenPhong.NguoiDay(tenPhong);
            var token = ma.Tao(nd.DanhTinh, nd.HoTen, quyenPhong, HanMa, JsonSerializer.Serialize(new { vaiTro = nd.VaiTro }));
            TrangThaiLopDto trangThai;
            lock (l.Khoa) trangThai = l.AnhChup();
            return Results.Ok(new
            {
                token,
                url = UrlTrinhDuyet(lk, ctx),
                phong = tenPhong,
                nhomSo,
                vaiTro = nd.VaiTro,
                ban = new { danhTinh = nd.DanhTinh, hoTen = nd.HoTen },
                lop = new { id = t.Lop.Id, ten = t.Lop.Ten, maLop = t.Lop.MaLop, khoaHoc = t.Lop.KhoaHoc },
                trangThai,
                nguoiDay = DieuPhoiLop.NguoiDay(l, t.Lop),
                lich = lichDto,
            });
        });

        // (v3) Lịch của lớp (mục 12.3): ai trong lớp cũng xem được, kể cả khi lớp khoá / đã kết thúc.
        g.MapGet("/lich", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoLich lich, KhoBuoi khoBuoi, CheDoThu cheDoThu) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var (_, dto) = await TinhLichLop(id, t.Nguoi, lich, khoBuoi, cheDoThu.Bat, ctx.RequestAborted);
            return dto;
        });

        g.MapGet("/chat", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoChat chat, KhoTrangThaiLop kho) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            if (kho.Tim(id) is { } l) t.KhongBiMoiRa(l);
            return chat.LichSu(id, t.Nguoi.DanhTinh, t.Nguoi.LaNguoiDay);
        });

        g.MapPost("/chat", async (Guid id, YeuCauChat yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho,
            KhoChat chat, DieuPhoiLop dp, GioiHanChat gioiHan, TimeProvider gio, ILogger<KhoChat> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            // Lớp vừa kết thúc (chưa mở lại): không nhận tin, không dựng lại trạng thái lớp (chat chỉ trong buổi).
            if (!t.Nguoi.LaHocSinh && kho.DaKetThuc(id)) throw new LoiApi(410, "Lớp học đã kết thúc.");
            var l = t.Nguoi.LaHocSinh ? t.HocSinhDangHoc(kho) : kho.Lay(id);
            string cheDo;
            lock (l.Khoa) cheDo = l.CheDoChat;
            var hocVien = t.Nguoi.LaNguoiDay ? t.HocVien() : [];
            var tin = LuatChat.Tao(t.Nguoi, cheDo, yc, d => hocVien.TryGetValue(d, out var h) ? h.HoTen : null, gio.GetUtcNow());
            if (!gioiHan.Thu(t.Nguoi.DanhTinh)) throw new LoiApi(429, "Bạn gửi nhanh quá, đợi vài giây rồi gửi tiếp nhé.");
            if (!chat.Them(id, tin)) throw new LoiApi(410, "Lớp học đã kết thúc.");
            // Tin đã lưu: gửi qua LiveKit lỗi thì vẫn trả tin (người nhận thấy khi tải lại lịch sử), không để gửi lại thành trùng.
            try { await dp.Gui(l, "chat", tin, LuatChat.NguoiNhan(tin, DieuPhoiLop.NguoiDay(l, t.Lop)), CancellationToken.None); }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Gửi tin chat lớp {Lop} qua LiveKit lỗi", id); }
            return tin;
        });

        // ---------- Học sinh ----------

        g.MapPost("/trang-thai", async (Guid id, YeuCauTrangThai yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, QuanTriPhong qt,
            DieuPhoiAi ai) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            if (!kho.ThuTrangThai(t.Nguoi.DanhTinh)) throw new LoiApi(429, "Bạn thao tác nhanh quá, đợi vài giây nhé.");
            var thuocTinh = new Dictionary<string, string>();
            if (Tab(yc.Tab) is { } tab) thuocTinh["tab"] = tab;
            if (yc.Tay is { } tay) thuocTinh["tay"] = tay ? "1" : "";
            if (thuocTinh.Count == 0) throw LoiApi.SaiDuLieu("Không có gì để cập nhật.");
            // (v4) Tab ẩn / hiện cũng vào trạng thái AI (mục 28.1), trước khi gọi LiveKit.
            if (thuocTinh.TryGetValue("tab", out var tabAi)) await ai.NhanTab(t, l, tabAi == "an");
            var phong = PhongHienTai(l, t.Nguoi.DanhTinh);
            // Chưa kết nối phòng (LiveKit 404): bỏ qua, không phải lỗi.
            var daCapNhat = await qt.DatThuocTinh(phong, t.Nguoi.DanhTinh, thuocTinh, ctx.RequestAborted);
            return Results.Ok(new { daCapNhat });
        });

        g.MapPost("/anh", async (Guid id, string? loai, string? yc, string? tab, HttpContext ctx, QuyenLop quyen,
            KhoTrangThaiLop kho, AnhKiemTra anhKt, DieuPhoiLop dp, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            var d = t.Nguoi.DanhTinh;
            if (loai is null || !AnhKiemTra.CacLoai.Contains(loai)) throw LoiApi.SaiDuLieu("Loại ảnh không hợp lệ.");
            if (ctx.Request.ContentLength is null) throw new LoiApi(411, "Thiếu độ dài ảnh.");
            if (ctx.Request.ContentLength > AnhKiemTra.CoToiDa) throw new LoiApi(413, "Ảnh quá lớn (tối đa 3 MB).");
            if (ctx.Request.ContentType?.Split(';')[0].Trim() != "image/jpeg") throw new LoiApi(415, "Chỉ nhận ảnh JPEG.");
            NhanAnh(l, d, yc, loai, gio);
            Anh anh;
            try { anh = await anhKt.Luu(id, d, loai, ctx.Request.Body, ctx.RequestAborted); }
            catch { lock (l.Khoa) l.TraLaiAnh(d, yc!, loai); throw; } // còn báo lỗi được qua /anh-loi
            await dp.Gui(l, "anh", new { danhTinh = d, loai, ten = anh.Ten, tab = Tab(tab), yc },
                DieuPhoiLop.NguoiDay(l, t.Lop), CancellationToken.None);
            return Results.Ok(new { ten = anh.Ten });
        });

        g.MapPost("/anh-loi", async (Guid id, YeuCauAnhLoi yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp,
            TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            var l = t.HocSinhDangHoc(kho);
            if (yc.Loai is null || !AnhKiemTra.CacLoai.Contains(yc.Loai)) throw LoiApi.SaiDuLieu("Loại ảnh không hợp lệ.");
            NhanAnh(l, t.Nguoi.DanhTinh, yc.Yc, yc.Loai, gio);
            await dp.Gui(l, "anh", new
            {
                danhTinh = t.Nguoi.DanhTinh, loai = yc.Loai, loi = CatNgan(yc.Loi, 300) ?? "Không chụp được",
                tab = Tab(yc.Tab), yc = yc.Yc,
            }, DieuPhoiLop.NguoiDay(l, t.Lop), CancellationToken.None);
            return Results.Ok(new { });
        });

        // (v3) Học sinh báo đã kết nối phòng xong (mục 14.2): ghi nhận giờ vào lớp cho điểm danh.
        g.MapPost("/da-vao", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, QuanTriPhong qt,
            DiemDanhLop diemDanh, VaoLopGv vaoLopGv, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            // (v5) Người dạy báo đã kết nối phòng xong (mục 35.1): ghi giờ vào lớp gửi QLĐT.
            if (t.Nguoi.LaNguoiDay) return Results.Ok(await NguoiDayDaVao(t, kho, qt, vaoLopGv, gio, ctx.RequestAborted));
            var l = t.HocSinhDangHoc(kho);
            var d = t.Nguoi.DanhTinh;
            if (!kho.ThuTrangThai(d)) throw new LoiApi(429, "Bạn thao tác nhanh quá, đợi vài giây nhé.");
            MocBuoi? b;
            lock (l.Khoa) b = l.Buoi;
            if (b is null) return Results.Ok(new { diemDanh = (object?)null });
            List<NguoiTrongPhong> ds;
            try { ds = await qt.DanhSachNguoi(PhongHienTai(l, d), ctx.RequestAborted); }
            catch (LoiLiveKit e) when (e.MaTrangThai == 404) { ds = []; }
            var n = ds.FirstOrDefault(x => x.DanhTinh == d) ?? throw new LoiApi(409, "Bạn chưa vào phòng");
            lock (l.Khoa) l.DangTrongPhong.Add(d);
            var dong = diemDanh.GhiVao(id, b, t.Nguoi.HocVienId!.Value, n.VaoLuc ?? gio.GetUtcNow());
            return Results.Ok(new { diemDanh = (object?)new { trangThai = dong.TrangThai, vaoLuc = dong.VaoLuc, phutMuon = dong.PhutMuon } });
        });

        // ---------- Người dạy ----------

        g.MapGet("/hoc-vien", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            lock (l.Khoa)
                return t.HocVien().Select(kv => new
                {
                    danhTinh = kv.Key, hocVienId = kv.Value.Id, hoTen = kv.Value.HoTen, truong = kv.Value.Truong,
                    biMoiRa = l.BiMoiRa.Contains(kv.Key),
                }).OrderBy(h => h.hoTen).ToList();
        });

        g.MapPost("/lenh", async (Guid id, YeuCauLenh yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp,
            TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            if (yc.Loai is not ("kiem-tra" or "moi-mic")) throw LoiApi.SaiDuLieu("Lệnh không hợp lệ.");
            var hocVien = t.HocVien();
            var toi = (yc.Toi ?? []).OfType<string>().Distinct().ToList();
            if (toi.Count == 0) throw LoiApi.SaiDuLieu("Chưa chọn học sinh.");
            if (toi.Any(d => !hocVien.ContainsKey(d))) throw LoiApi.SaiDuLieu("Có học sinh không thuộc lớp này.");
            var ma = Ngau();
            var l = kho.Lay(id);
            object noiDung = new { };
            if (yc.Loai == "kiem-tra")
            {
                // Chỉ nhận ảnh / báo lỗi trả lời lệnh này (mỗi loại một lần, trong HanAnh): chặn học sinh gửi ảnh tuỳ ý.
                lock (l.Khoa) l.HenAnh(toi, ma, gio.GetUtcNow() + HanAnh);
                noiDung = new { yc = ma };
            }
            await dp.Gui(l, yc.Loai, noiDung, toi, ctx.RequestAborted);
            return Results.Ok(new { yc = ma });
        });

        g.MapPost("/tat-mic", async (Guid id, YeuCauTatMic yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, QuanTriPhong qt) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            if (string.IsNullOrWhiteSpace(yc.TrackSid)) throw LoiApi.SaiDuLieu("Thiếu mã track.");
            var daTat = await qt.TatTiengTrack(PhongHienTai(kho.Lay(id), d), d, yc.TrackSid, ctx.RequestAborted);
            return Results.Ok(new { daTat });
        });

        g.MapPost("/tat-mic-ca-lop", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, QuanTriPhong qt) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            List<string> phong;
            lock (l.Khoa) phong = l.CacPhong();
            var soMic = 0;
            foreach (var p in await qt.PhongDangCo(phong, ctx.RequestAborted))
                foreach (var ng in await qt.DanhSachNguoi(p, ctx.RequestAborted))
                {
                    if (!ng.DanhTinh.StartsWith("hv-", StringComparison.Ordinal)) continue;
                    foreach (var tr in ng.Track.Where(x => x.LaMic && !x.TatTieng))
                        if (await qt.TatTiengTrack(p, ng.DanhTinh, tr.Sid, ctx.RequestAborted, daBietCoMat: true)) soMic++;
                }
            return Results.Ok(new { soMic });
        });

        g.MapPut("/khoa-mic", async (Guid id, YeuCauKhoaMic yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            lock (l.Khoa) l.KhoaMic = yc.Khoa;
            await dp.PhatTrangThai(l);
            // Máy chủ LiveKit bỏ / trả quyền phát mic của học sinh ngay (chu kỳ quét phòng làm lại nếu lần này lỗi).
            await dp.ApKhoaMic(l, null, ctx.RequestAborted);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });

        g.MapPut("/che-do-chat", async (Guid id, YeuCauCheDoChat yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            if (yc.CheDo is null || !CheDoChat.TatCa.Contains(yc.CheDo)) throw LoiApi.SaiDuLieu("Chế độ chat không hợp lệ.");
            var l = kho.Lay(id);
            lock (l.Khoa) l.CheDoChat = yc.CheDo;
            await dp.PhatTrangThai(l);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });

        g.MapPost("/ha-tay", async (Guid id, YeuCauDanhTinh yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, QuanTriPhong qt) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            var daCapNhat = await qt.DatThuocTinh(PhongHienTai(kho.Lay(id), d), d, new Dictionary<string, string> { ["tay"] = "" }, ctx.RequestAborted);
            return Results.Ok(new { daCapNhat });
        });

        g.MapPost("/moi-ra", async (Guid id, YeuCauDanhTinh yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho,
            QuanTriPhong qt, DieuPhoiLop dp, TimeProvider gio, ILogger<DieuPhoiLop> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            var l = kho.Lay(id);
            List<string> phong;
            bool boTrinhChieu;
            lock (l.Khoa)
            {
                l.BiMoiRa.Add(d);
                phong = l.CacPhong();
                if (l.PhongHocVien.Remove(d, out var p)) phong.Add(p);
                boTrinhChieu = l.TrinhChieu?.DanhTinh == d;
                if (boTrinhChieu) l.TrinhChieu = null;
            }
            if (boTrinhChieu)
            {
                try { await dp.PhatTrangThai(l); }
                catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Phát trạng thái lỗi"); }
            }
            // Báo trước để trình duyệt học sinh tự ngắt cho gọn (gỡ thẳng thì kết nối bị cắt giữa chừng), rồi vẫn gỡ khỏi
            // mọi phòng của lớp (chính + nhóm). Đã cấm vào lại thì làm cho hết, không theo yêu cầu bị huỷ.
            try
            {
                await dp.Gui(l, "moi-ra", new { }, [d], CancellationToken.None);
                await Task.Delay(TimeSpan.FromSeconds(1), gio);
            }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException or TaskCanceledException) { log.LogWarning(e, "Báo mời ra lỗi"); }
            await qt.MoiRa(phong, d, CancellationToken.None);
            return Results.Ok(new { });
        });

        g.MapPost("/cho-vao-lai", async (Guid id, YeuCauDanhTinh yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var d = HocSinhHopLe(yc.DanhTinh);
            var l = kho.Lay(id);
            lock (l.Khoa) l.BiMoiRa.Remove(d);
            return Results.Ok(new { });
        });

        g.MapPost("/nhom", async (Guid id, YeuCauChiaNhom yc, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var nhom = ChiaNhomHopLe.Kiem(yc, t.HocVien().Keys.ToHashSet(), gio.GetUtcNow());
            var l = kho.Lay(id);
            await dp.BatDauNhom(l, nhom, ctx.RequestAborted);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });

        g.MapDelete("/nhom", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            await dp.KetThucNhom(l, null);
            lock (l.Khoa) return Results.Ok(l.AnhChup());
        });

        g.MapPost("/ghi-hinh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp,
            QuanTriPhong qt, KhoGhiHinh ghi, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            await dp.BatDauGhi(l, tuDong: false, ctx.RequestAborted);
            return Results.Ok(TinhTrangGhi(l, ghi));
        });

        g.MapDelete("/ghi-hinh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp, QuanTriPhong qt,
            KhoGhiHinh ghi, KhoBuoi khoBuoi, TimeProvider gio) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            string? egressId;
            MocBuoi? b;
            lock (l.Khoa) (egressId, b) = (l.EgressId, l.Buoi);
            // (v3) Người dạy tự dừng ghi trong giờ học: không tự ghi lại trong buổi đó. Dừng bản ghi thử trước giờ học
            // (hoặc bấm dừng khi không ghi) thì vẫn tự ghi lúc vào giờ.
            if (b is not null && egressId is not null && gio.GetUtcNow() >= b.S)
            {
                var f = khoBuoi.LayHoacTao(id, b);
                lock (f.Khoa) f.GhiHinh.GvDaDung = true;
                khoBuoi.Luu(f);
            }
            if (egressId is not null) await qt.DungGhi(egressId, CancellationToken.None);
            lock (l.Khoa) if (l.EgressId == egressId) { l.EgressId = null; l.BatDauGhiLuc = null; l.GhiTuDong = false; l.GhiBuoiId = null; }
            await dp.PhatTrangThai(l);
            return Results.Ok(TinhTrangGhi(l, ghi));
        });

        g.MapGet("/ghi-hinh", async (Guid id, HttpContext ctx, QuyenLop quyen, KhoTrangThaiLop kho, DieuPhoiLop dp,
            QuanTriPhong qt, KhoGhiHinh ghi, ILogger<KhoGhiHinh> log) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            var l = kho.Lay(id);
            // Egress có thể tự dừng (lỗi, phòng đóng): hỏi lại để trạng thái "đang ghi" không bị treo (ngoài TheoDoiGhi chạy nền).
            try { await dp.DoiChieuGhi(l, ctx.RequestAborted); }
            catch (Exception e) when (e is LoiLiveKit or HttpRequestException) { log.LogWarning(e, "Hỏi trạng thái ghi hình lỗi"); }
            return Results.Ok(TinhTrangGhi(l, ghi));
        });

        g.MapGet("/ghi-hinh/{ten}", async (Guid id, string ten, HttpContext ctx, QuyenLop quyen, KhoGhiHinh ghi) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return ghi.DuongDan(id, ten) is { } p
                ? Results.File(p, "video/mp4", enableRangeProcessing: true)
                : throw LoiApi.KhongThay("Không có file ghi hình này.");
        });

        g.MapGet("/anh/{ten}", async (Guid id, string ten, HttpContext ctx, QuyenLop quyen, AnhKiemTra anhKt) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            return anhKt.DuongDan(id, ten) is { } p ? Results.File(p, "image/jpeg") : throw LoiApi.KhongThay("Không có ảnh này.");
        });

        g.MapPost("/ket-thuc", async (Guid id, HttpContext ctx, QuyenLop quyen, DongHoLop dongHo, KhoTrangThaiLop kho, CheDoThu cheDoThu) =>
        {
            var t = await quyen.KiemTra(ctx, id);
            t.ChiNguoiDay();
            t.DungBuoiDayThay(kho.Tim(id), cheDoThu.Bat);
            var (daChot, loi) = await dongHo.KetThuc(id, tuDong: false);
            return Results.Ok(new { diemDanh = new { daChot, loi } });
        });

        MapDiemDanh(g);
        MapBang(g);
        MapTrinhChieu(g);
        MapThuMuc(g);
        MapThietBi(g);
        MapCauHoi(g);
    }

    /// <summary>Dùng một chỗ ảnh đang chờ của lệnh kiem-tra; không có → 409.</summary>
    static void NhanAnh(LopDangHoc l, string danhTinh, string? yc, string loai, TimeProvider gio)
    {
        bool duoc;
        lock (l.Khoa) duoc = l.NhanAnh(danhTinh, yc, loai, gio.GetUtcNow());
        if (!duoc) throw new LoiApi(409, "Không có yêu cầu kiểm tra nào đang chờ ảnh này (có thể đã hết hạn).");
    }

    /// <summary>(v5) /da-vao của người dạy: thấy mình trong phòng chính (không thấy thì mọi phòng của lớp) → ghi giờ vào lớp.</summary>
    internal static async Task<object> NguoiDayDaVao(LopTruyCap t, KhoTrangThaiLop kho, QuanTriPhong qt, VaoLopGv vaoLopGv, TimeProvider gio,
        CancellationToken ct)
    {
        var d = t.Nguoi.DanhTinh;
        if (!kho.ThuTrangThai(d)) throw new LoiApi(429, "Bạn thao tác nhanh quá, đợi vài giây nhé.");
        var l = kho.Tim(t.Lop.Id) ?? throw new LoiApi(409, "Bạn chưa vào phòng");
        MocBuoi? b;
        string chinh;
        List<string> cacPhong;
        lock (l.Khoa) { b = l.Buoi; chinh = l.PhongChinh; cacPhong = l.CacPhong(); }
        if (b is null || gio.GetUtcNow() < b.M) return new { diemDanh = (object?)null, gvVaoLop = (GvVaoLopDto?)null };
        async Task<NguoiTrongPhong?> Tim(string phong)
        {
            try { return (await qt.DanhSachNguoi(phong, ct)).FirstOrDefault(x => x.DanhTinh == d); }
            catch (LoiLiveKit e) when (e.MaTrangThai == 404) { return null; }
        }
        var n = await Tim(chinh);
        foreach (var p in cacPhong.Where(p => p != chinh))
        {
            if (n is not null) break;
            n = await Tim(p);
        }
        if (n is null) throw new LoiApi(409, "Bạn chưa vào phòng");
        var vao = vaoLopGv.GhiVao(t.Lop.Id, b, t.Nguoi.UserId, n.VaoLuc ?? gio.GetUtcNow());
        // Báo "vào muộn" chỉ cho người dạy buổi này (nguoi_day của buổi; QLĐT cũ thiếu thì GV dạy thay ?? GV lớp, trợ giảng). Quản trị,
        // quản lý vào xem, GV lớp trong buổi có người dạy thay vẫn được ghi (QLĐT xếp vai_tro = khac, không trừ lương) nhưng không nhận báo.
        var nguoiDayBuoi = b.Buoi.NguoiDay ?? new[] { b.Buoi.GiaoVienThay ?? t.Lop.GiaoVien, t.Lop.TroGiang }.OfType<Qldt.NguoiQldt>().ToList();
        if (!nguoiDayBuoi.Any(x => x.Id == t.Nguoi.UserId)) vao = null;
        return new { diemDanh = (object?)null, gvVaoLop = vao };
    }

    static string PhongHienTai(LopDangHoc l, string danhTinh)
    {
        lock (l.Khoa) return l.PhongHocVien.TryGetValue(danhTinh, out var p) ? p : l.PhongChinh;
    }

    static object TinhTrangGhi(LopDangHoc l, KhoGhiHinh ghi)
    {
        bool dangGhi;
        DateTimeOffset? batDau;
        lock (l.Khoa) (dangGhi, batDau) = (l.EgressId is not null, l.BatDauGhiLuc);
        return new
        {
            dangGhi,
            batDauLuc = batDau?.UtcDateTime,
            files = ghi.DanhSach(l.LopId).Select(f => new { ten = f.Ten, coByte = f.CoByte, luc = f.Luc, buoiLuc = f.BuoiLuc }),
        };
    }

    /// <summary>Tính lịch của lớp cho người này (mục 12.2–12.3).</summary>
    static async Task<(KetQuaLich, LichLop)> TinhLichLop(Guid id, NguoiDung nd, KhoLich lich, KhoBuoi khoBuoi, bool cheDoThu,
        CancellationToken ct)
    {
        var k = await lich.Tinh(id, b => khoBuoi.Tim(id, b) is { } f && DaKetThuc(f), ct);
        return (k, TinhLich.ThanhDto(k, lich.BayGio, nd.VaiTro == VaiTro.QuanTri, cheDoThu));
    }

    static bool DaKetThuc(FileBuoi f) { lock (f.Khoa) return f.KetThucLuc is not null; }

    static string? CatNgan(string? s, int toiDa) => s is null ? null : s.Length <= toiDa ? s : s[..toiDa];
}

/// <summary>Chat: tối đa 10 tin / 10 giây / người.</summary>
public sealed class GioiHanChat(TimeProvider gio)
{
    readonly GioiHanTanSuat _g = new(gio, 10, TimeSpan.FromSeconds(10));
    public bool Thu(string danhTinh) => _g.Thu(danhTinh);
}
