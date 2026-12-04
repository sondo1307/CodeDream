using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using CodeDream.Shared.Validation;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Endpoints;

using Api = CodeDream.Api.Infrastructure.Api;

public static class LopHocEndpoints
{
    public static void MapLopHoc(this RouteGroupBuilder api)
    {
        var lh = api.MapGroup("/lop-hoc").RequireLogin();

        lh.MapGet("", async (HttpContext c, LopHocService svc) =>
        {
            HocVienEndpoints.KiemTraThamSoTrang(c);
            // Scope theo vai trò: quản lý chỉ thấy lớp mình quản lý, GV lớp mình dạy (bỏ qua filter client).
            var pv = PhamViLop.Tinh(c.NguoiDung());
            if (pv.TuChoi) return Api.Page(Array.Empty<object>(), 0, new PhanTrang(1, 20));
            var p = PhanTrang.From(c);
            var (ds, tong) = await svc.DanhSach(c.Q("tu_khoa"), c.Q("khoa_hoc_id"),
                pv.GiaoVienId?.ToString() ?? c.Q("giao_vien_id"), pv.QuanLyId?.ToString() ?? c.Q("quan_ly_id"), c.Q("trang_thai"), p, c.Q("tro_giang_id"));
            return Api.Page(ds, tong, p);
        }).Can(Modules.LopLich, Actions.View);

        // Không chọn quản lý: hệ thống tự giao cho quản lý đang ít lớp nhất.
        lh.MapPost("", async (HttpContext c, LopHocService svc, PhanBoQuanLyService phanBo) =>
        {
            var input = await c.BodyHopLe<TaoLopHocInput>();
            var tuDong = string.IsNullOrEmpty(input.QuanLyId) && await phanBo.ChonQuanLy() is { } ql
                ? ql : (Guid?)null;
            if (tuDong is { } q) input.QuanLyId = q.ToString();
            var lop = await svc.Tao(input);
            if (tuDong is { } nguoi && nguoi != c.NguoiDung().Id) await phanBo.BaoTuDongGiao(nguoi, lop.Ten);
            return Api.Created(lop);
        }).Can(Modules.LopLich, Actions.Create);

        // Admin: thay link học của mọi lớp online bằng link web học online (sao lưu link cũ trước). Không tự chạy lúc khởi động.
        lh.MapPost("/gan-link-hoc-online", async (LopHocService svc) =>
        {
            var kq = await svc.GanLinkHocOnline();
            return Api.OkMsg(kq.SoLopOnline == 0 ? "Chưa có lớp online nào"
                : kq.SoLopDoi == 0 ? $"Cả {kq.SoLopOnline} lớp online đã có link học online, không có gì phải đổi"
                : $"Đã gán link học online cho {kq.SoLopDoi}/{kq.SoLopOnline} lớp online ({kq.SoBuoiDoi} buổi chưa dạy đổi theo). Link cũ sao lưu ở du-lieu/sao-luu/{kq.FileSaoLuu}", kq);
        }).RequireRole(Roles.Admin);

        // GV chỉ xem lớp mình dạy; người dạy thay vài buổi vẫn mở được lớp (chỉ thấy buổi của mình).
        lh.MapGet("/{id}", async (HttpContext c, LopHocService svc, AppDb db) =>
        {
            var id = c.RouteId();
            await db.KiemTraXemLop(c.NguoiDung(), id);
            return Api.Ok(await svc.LayTheoId(id));
        }).Can(Modules.LopLich, Actions.View);

        lh.MapPut("/{id}", async (HttpContext c, LopHocService svc, LuuFileLopService luuFile) =>
        {
            var id = c.RouteId();
            var lop = await svc.CapNhat(id, await c.Body<CapNhatLopHocInput>());
            await luuFile.DoiTenLop(id);   // đổi tên lớp → đổi tên thư mục lớp trong Lưu trữ (lỗi chỉ ghi log)
            return Api.Ok(lop);
        }).Can(Modules.LopLich, Actions.Update);

        lh.MapDelete("/{id}", async (HttpContext c, LopHocService svc) =>
        {
            await svc.Xoa(c.RouteId());
            return Api.OkMsg("Đã xóa lớp học");
        }).Can(Modules.LopLich, Actions.Delete);

        // Giờ vào lớp online của người dạy theo buổi (qldt/docs/tru-luong-gv.md §8): chỉ Admin / Quản lý của lớp.
        lh.MapGet("/{id}/gv-vao-lop", async (HttpContext c, GvVaoLopService svc) =>
            Api.Ok(await svc.CuaLop(c.NguoiDung(), c.RouteId()))).Can(Modules.LopLich, Actions.View);

        // Đánh giá cuối khoá: xem như xem lớp; ghi: GV/trợ giảng/QL của lớp hoặc Admin (kiểm tra trong service).
        lh.MapGet("/{id}/danh-gia-cuoi-khoa", async (HttpContext c, CuoiKhoaService svc) =>
            Api.Ok(await svc.Lay(c.NguoiDung(), c.RouteId()))).Can(Modules.LopLich, Actions.View);
        lh.MapPut("/{id}/danh-gia-cuoi-khoa", async (HttpContext c, CuoiKhoaService svc) =>
            Api.Ok(await svc.Luu(c.NguoiDung(), c.RouteId(), await c.Body<LuuDanhGiaCuoiKhoaInput>())));

        // Phiếu đánh giá chi tiết (cuối khoá / học thử) của một học viên; loai = cuoi_khoa | hoc_thu.
        lh.MapGet("/{id}/phieu-danh-gia/{hvId:guid}", async (HttpContext c, Guid hvId, string loai, CuoiKhoaService svc) =>
            Api.Ok(await svc.LayPhieu(c.NguoiDung(), c.RouteId(), hvId, loai))).Can(Modules.LopLich, Actions.View);
        lh.MapPut("/{id}/phieu-danh-gia/{hvId:guid}", async (HttpContext c, Guid hvId, string loai, CuoiKhoaService svc) =>
            Api.Ok(await svc.LuuPhieu(c.NguoiDung(), c.RouteId(), hvId, loai, await c.Body<LuuPhieuDanhGiaInput>())));
        // Tự lưu phiếu đã lưu thành PDF vào thư mục lớp (trình duyệt gọi ngay sau khi lưu phiếu; lỗi không ảnh hưởng phiếu).
        lh.MapPost("/{id}/phieu-danh-gia/{hvId:guid}/luu-file", async (HttpContext c, Guid hvId, string loai, CuoiKhoaService svc, LuuFileLopService luuFile) =>
            Api.Ok(await svc.LuuFilePhieu(c.NguoiDung(), c.RouteId(), hvId, loai, (await c.Body<LuuFilePhieuInput>()).TenThuongHieu, luuFile, c.RequestAborted)));

        // Thư mục của lớp trong Lưu trữ trên máy chủ ("Lớp học / <tên lớp>" + 4 thư mục con), tạo nếu chưa có.
        lh.MapGet("/{id}/thu-muc-luu-tru", async (HttpContext c, AppDb db, LuuFileLopService luuFile) =>
        {
            var id = c.RouteId();
            if (!await db.LopHocs.AnyAsync(l => l.Id == id)) throw ApiException.NotFound("Không tìm thấy lớp");
            await db.KiemTraXemLop(c.NguoiDung(), id);
            return Api.Ok(await luuFile.ThuMucMayChu(id, c.RequestAborted));
        }).Can(Modules.LopLich, Actions.View);

        // Lưu file vào thư mục lớp (multipart, trường "files"), theo chế độ lưu (máy chủ / Google Drive / cả hai).
        // thu_muc = video_anh (mặc định) cho người dạy / quản lý của lớp; Admin được ghi cả 3 thư mục đánh giá.
        // Chỉ nhận ảnh, video, PDF; mỗi file không quá LUU_TRU_TOI_DA_MB.
        lh.MapPost("/{id}/luu-tru/tai-len", async (HttpContext c, AppDb db, LuuFileLopService luuFile) =>
        {
            var id = c.RouteId();
            var user = c.NguoiDung();
            var thuMuc = c.Q("thu_muc") is { Length: > 0 } t ? t : ThuMucLop.VideoAnh;
            if (!ThuMucLop.LaThuMucCon(thuMuc)) throw ApiException.BadRequest("Thư mục lớp không hợp lệ");
            if (!await db.LopHocs.AnyAsync(l => l.Id == id)) throw ApiException.NotFound("Không tìm thấy lớp");
            if (!await db.DuocGhiFileLop(user, id))
                throw ApiException.Forbidden("Chỉ giáo viên, trợ giảng hoặc quản lý của lớp được lưu file vào thư mục lớp");
            if (thuMuc != ThuMucLop.VideoAnh && !user.CoVaiTro(Roles.Admin))
                throw ApiException.Forbidden("Thư mục đánh giá do hệ thống tự lưu, chỉ tải ảnh / video vào \"Video + ảnh\"");

            var form = await LuuTruEndpoints.DocFormTaiLen(c, luuFile.ToiDaMoiFile);
            var tens = form.Files.Select(f => luuFile.KiemTraFileTaiLen(f.FileName, f.Length)).ToList();   // kiểm tra hết trước khi lưu
            var ds = new List<KetQuaLuuFileLop>();
            for (var i = 0; i < form.Files.Count; i++)
            {
                var f = form.Files[i];
                await using var noi = f.OpenReadStream();
                ds.Add(await luuFile.Luu(new YeuCauLuuFileLop(id, thuMuc, tens[i], LuuTruService.LoaiTheoTen(tens[i]),
                    NguoiId: user.Id), noi, c.RequestAborted));
            }
            return Api.Created(ds);
        }).RequireLogin();

        lh.MapPost("/{id}/dong-lop", async (HttpContext c, CuoiKhoaService svc) =>
            Api.Ok(await svc.DongLop(c.RouteId()))).Can(Modules.LopLich, Actions.Update);

        lh.MapPost("/{id}/mo-lai", async (HttpContext c, CuoiKhoaService svc) =>
            Api.Ok(await svc.MoLaiLop(c.RouteId()))).Can(Modules.LopLich, Actions.Update);

        lh.MapPost("/{id}/chuyen-chinh-thuc", async (HttpContext c, CuoiKhoaService svc) =>
            Api.Ok(await svc.ChuyenChinhThuc(c.RouteId()))).Can(Modules.LopLich, Actions.Update);

        lh.MapPost("/{id}/sinh-lich", async (HttpContext c, LopHocService svc) =>
        {
            var id = c.RouteId();
            // Go bỏ qua lỗi đọc body: body rỗng/sai coi như mặc định.
            SinhLichInput input;
            try
            {
                input = await c.Body<SinhLichInput>();
            }
            catch (ApiException)
            {
                input = new SinhLichInput();
            }
            return Api.OkMsg("Đã sinh lịch buổi học", await svc.SinhLich(id, input));
        }).Can(Modules.LopLich, Actions.Update);

        // Go lấy id thô: id sai đi tới truy vấn và thành 500, không phải 400.
        lh.MapGet("/{id}/buoi-hoc", async (HttpContext c, BuoiHocService svc, AppDb db) =>
        {
            var lopId = c.Request.RouteValues["id"]?.ToString() ?? "";
            // Người dạy thay chỉ thấy các buổi mình dạy của lớp.
            var chiDayThay = Guid.TryParse(lopId, out var id) && await db.KiemTraXemLop(c.NguoiDung(), id);
            var gv = chiDayThay ? c.NguoiDung().Id.ToString() : "";
            return Api.Ok(await svc.DanhSach(new LichQuery(LopHocId: lopId, GiaoVienId: gv), "Không lấy được danh sách buổi học"));
        }).Can(Modules.LopLich, Actions.View);

        // Người dạy thay cần danh sách học viên để điểm danh, đánh giá buổi mình dạy.
        lh.MapGet("/{id}/ghi-danh", async (HttpContext c, GhiDanhService svc, AppDb db) =>
        {
            var id = c.RouteId();
            await db.KiemTraXemLop(c.NguoiDung(), id);
            return Api.Ok(await svc.DanhSachTheoLop(id));
        }).Can(Modules.LopLich, Actions.View);

        // Tóm tắt học code theo tuần của lớp (tab "Học code" ở chi tiết lớp; xuất CSV ở giao diện). Người chỉ dạy thay không xem.
        lh.MapGet("/{id}/hoc-code-tuan", async (HttpContext c, HocCodeTuanService svc, AppDb db) =>
        {
            var id = c.RouteId();
            if (await db.KiemTraXemLop(c.NguoiDung(), id)) throw ApiException.Forbidden("Bạn chỉ dạy thay một số buổi của lớp này");
            return Api.Ok(await svc.CuaLop(id, CongPhEndpoints.SoTuan(c), c.RequestAborted));
        }).Can(Modules.LopLich, Actions.View);

        lh.MapGet("/{id}/chuyen-can", async (HttpContext c, DiemDanhService svc, AppDb db) =>
        {
            var id = c.RouteId();
            if (await db.KiemTraXemLop(c.NguoiDung(), id)) throw ApiException.Forbidden("Bạn chỉ dạy thay một số buổi của lớp này");
            return Api.Ok(await svc.ThongKeTheoLop(id));
        }).Can(Modules.DiemDanh, Actions.View);
    }

    public static void MapBuoiHoc(this RouteGroupBuilder api)
    {
        var bh = api.MapGroup("/buoi-hoc").RequireLogin();

        // GET /buoi-hoc?giao_vien_id=&phong=&lop_hoc_id=&tu=&den= (FR-LH-04)
        bh.MapGet("", async (HttpContext c, BuoiHocService svc) =>
        {
            var giaoVienId = c.Q("giao_vien_id");
            var quanLyId = c.Q("quan_ly_id");
            // Thời gian sai định dạng bị bỏ qua như Go.
            DateTimeOffset? tu = Rfc3339Converter.TryParse(c.Q("tu"), out var t1) ? t1 : null;
            DateTimeOffset? den = Rfc3339Converter.TryParse(c.Q("den"), out var t2) ? t2 : null;

            // Scope theo vai trò: quản lý/GV mặc định chỉ thấy lớp của mình.
            var pv = PhamViLop.Tinh(c.NguoiDung());
            if (pv.TuChoi) return Api.Ok(Array.Empty<object>());
            if (pv.QuanLyId is not null)
            {
                quanLyId = pv.QuanLyId.Value.ToString();
                giaoVienId = "";
            }
            if (pv.GiaoVienId is not null)
            {
                giaoVienId = pv.GiaoVienId.Value.ToString();
                quanLyId = "";
            }
            return Api.Ok(await svc.DanhSach(new LichQuery(c.Q("lop_hoc_id"), giaoVienId, quanLyId, c.Q("phong"), tu, den, c.Q("tro_giang_id"))));
        }).Can(Modules.LopLich, Actions.View);

        bh.MapGet("/{id}", async (HttpContext c, BuoiHocService svc, AppDb db) =>
        {
            var b = await svc.LayTheoId(c.RouteId());
            if (PhamViLop.Tinh(c.NguoiDung()).GiaoVienId is not null) await db.KiemTraBuoi(c.NguoiDung(), b, ghi: false);
            return Api.Ok(b);
        }).Can(Modules.LopLich, Actions.View);

        bh.MapPut("/{id}", async (HttpContext c, BuoiHocService svc) =>
        {
            var id = c.RouteId();
            return Api.Ok(await svc.CapNhat(id, await c.Body<DoiLichBuoiInput>(), c.NguoiDung()));
        }).Can(Modules.LopLich, Actions.Update);

        // Điểm danh gắn với buổi học (module diem_danh).
        bh.MapPost("/{id}/diem-danh", async (HttpContext c, DiemDanhService svc) =>
        {
            if (!Guid.TryParse(c.Request.RouteValues["id"]?.ToString(), out var buoiId))
                throw ApiException.BadRequest("ID buổi học không hợp lệ");
            var input = await c.BodyHopLe<DiemDanhBuoiInput>();
            return Api.OkMsg("Đã điểm danh", await svc.DiemDanhBuoi(c.NguoiDung(), buoiId, input));
        }).Can(Modules.DiemDanh, Actions.Update);

        bh.MapGet("/{id}/diem-danh", async (HttpContext c, DiemDanhService svc) =>
            Api.Ok(await svc.DanhSachTheoBuoi(c.NguoiDung(), c.RouteId())))
            .Can(Modules.DiemDanh, Actions.View);

        // Điểm danh giáo viên (giờ vào lớp) của buổi (qldt/docs/tru-luong-gv.md §8b): xem như xem điểm danh (Admin, Quản lý của lớp,
        // người dạy buổi chỉ thấy dòng của mình); nhập / sửa / xoá tay chỉ Admin.
        bh.MapGet("/{id}/gv-vao-lop", async (HttpContext c, GvVaoLopService svc) =>
            Api.Ok(await svc.CuaBuoi(c.NguoiDung(), c.RouteId())))
            .Can(Modules.DiemDanh, Actions.View);

        bh.MapPut("/{id}/gv-vao-lop/{nguoiId:guid}", async (HttpContext c, Guid nguoiId, GvVaoLopService svc) =>
            Api.Ok(await svc.GhiThuCong(c.NguoiDung(), c.RouteId(), nguoiId, await c.Body<GhiGvVaoLopInput>())))
            .RequireRole(Roles.Admin);

        bh.MapDelete("/{id}/gv-vao-lop/{nguoiId:guid}", async (HttpContext c, Guid nguoiId, GvVaoLopService svc) =>
        {
            await svc.XoaGioVao(c.RouteId(), nguoiId);
            return Api.OkMsg("Đã xoá giờ vào lớp");
        }).RequireRole(Roles.Admin);

        // Đánh giá học sinh sau buổi học; quyền theo buổi kiểm tra trong DanhGiaBuoiService.
        bh.MapGet("/{id}/danh-gia", async (HttpContext c, DanhGiaBuoiService svc) =>
            Api.Ok(await svc.Lay(c.NguoiDung(), c.RouteId())))
            .Can(Modules.DiemDanh, Actions.View);

        bh.MapPut("/{id}/danh-gia", async (HttpContext c, DanhGiaBuoiService svc) =>
            Api.OkMsg("Đã lưu đánh giá", await svc.Luu(c.NguoiDung(), c.RouteId(), await c.Body<LuuDanhGiaBuoiInput>())))
            .Can(Modules.DiemDanh, Actions.Update);

        // Tự lưu ảnh đánh giá (PNG, thân request là ảnh) vào "Đánh giá cuối giờ" của lớp; trình duyệt gọi ngay sau khi lưu đánh giá.
        bh.MapPost("/{id}/danh-gia/anh", async (HttpContext c, DanhGiaBuoiService svc, LuuFileLopService luuFile) =>
        {
            var toiDa = Math.Min(DanhGiaBuoiService.AnhToiDaByte, luuFile.ToiDaMoiFile);
            if (c.Request.ContentLength > toiDa) throw ApiException.BadRequest($"Ảnh đánh giá vượt quá {toiDa / 1024 / 1024} MB");
            if (c.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } gioiHan)
                gioiHan.MaxRequestBodySize = toiDa + 1024;
            return Api.Ok(await svc.LuuAnh(c.NguoiDung(), c.RouteId(), c.Request.Body, luuFile, c.RequestAborted));
        }).Can(Modules.DiemDanh, Actions.Update);

        // Danh sách bài web học code để chọn BTVN ở bảng đánh giá (chỉ người đánh giá được buổi); giữ 5 phút trong HocCodeClient.
        bh.MapGet("/{id}/bai-hoc-code", async (HttpContext c, DanhGiaBuoiService svc, HocCodeClient hocCode) =>
            Api.Ok(await svc.BaiHocCode(c.NguoiDung(), c.RouteId(), hocCode, c.RequestAborted)))
            .Can(Modules.DiemDanh, Actions.Update);
    }

    public static void MapGhiDanh(this RouteGroupBuilder api)
    {
        var gd = api.MapGroup("/ghi-danh").RequireLogin();

        gd.MapPost("", async (HttpContext c, GhiDanhService svc) =>
            Api.Created(await svc.Tao(await c.BodyHopLe<GhiDanhInput>())))
            .Can(Modules.LopLich, Actions.Create);

        // Ghi danh nhiều học viên một lần: trả kết quả từng em (thành công / lý do lỗi), cùng quyền với ghi danh đơn.
        gd.MapPost("/nhieu", async (HttpContext c, GhiDanhService svc) =>
            Api.Ok(await svc.TaoNhieu(await c.BodyHopLe<GhiDanhNhieuInput>())))
            .Can(Modules.LopLich, Actions.Create);

        gd.MapPost("/{id}/chuyen-lop", async (HttpContext c, GhiDanhService svc) =>
        {
            var id = c.RouteId();
            var input = await c.BodyHopLe<ChuyenLopInput>();
            return Api.Ok(await svc.ChuyenLop(id, Guid.Parse(input.LopMoiId), c.NguoiDung()));
        }).Can(Modules.LopLich, Actions.Update);

        gd.MapPut("/{id}/trang-thai", async (HttpContext c, GhiDanhService svc) =>
        {
            var id = c.RouteId();
            string? trangThai;
            try
            {
                trangThai = (await c.Body<CapNhatTrangThaiGhiDanhInput>()).TrangThai;
            }
            catch (ApiException)
            {
                trangThai = null;
            }
            if (string.IsNullOrEmpty(trangThai)) throw ApiException.BadRequest("Thiếu trạng thái");
            return Api.Ok(await svc.CapNhatTrangThai(id, trangThai, c.NguoiDung()));
        }).Can(Modules.LopLich, Actions.Update);

        // Bỏ học viên khỏi lớp (ghi nhầm lớp). Ghi danh đã có thanh toán thì không xoá, đổi trạng thái sang Nghỉ.
        gd.MapDelete("/{id}", async (HttpContext c, GhiDanhService svc) =>
        {
            await svc.Xoa(c.RouteId(), c.NguoiDung());
            return Api.OkMsg("Đã bỏ học viên khỏi lớp");
        }).Can(Modules.LopLich, Actions.Delete);

        // Học phí theo ghi danh (module hoc_phi).
        gd.MapGet("/{id}/thanh-toan", async (HttpContext c, TaiChinhService svc) =>
            Api.Ok(await svc.LichSuThanhToan(c.RouteId())))
            .Can(Modules.HocPhi, Actions.View);

        gd.MapGet("/{id}/cong-no", async (HttpContext c, TaiChinhService svc) =>
            Api.Ok(await svc.CongNoGhiDanh(c.RouteId())))
            .Can(Modules.HocPhi, Actions.View);
    }
}
