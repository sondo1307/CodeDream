using CodeDream.Api.Data;

namespace CodeDream.Api.Infrastructure;

/// <summary>
/// Tên nghiệp vụ của từng thao tác ghi (theo route), hiện ở Nhật ký thao tác: mỗi request là một mục mang tên này,
/// mọi thay đổi kéo theo (vd xoá lớp kéo theo xoá buổi học) gộp vào bên trong. Thêm endpoint ghi mới thì thêm tên ở đây.
/// </summary>
public static class TenThaoTac
{
    private static readonly Dictionary<string, string> Ten = new()
    {
        ["POST /api/v1/auth/login"] = "Đăng nhập",
        ["POST /api/v1/auth/doi-mat-khau"] = "Đổi mật khẩu",
        ["POST /api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau"] = "Học sinh tự đặt lại mật khẩu (quên mật khẩu)",
        ["POST /api/v1/tich-hop/hoc-code/hoc-sinh/doi-mat-khau"] = "Học sinh tự đổi mật khẩu (web học code)",
        ["POST /api/v1/auth/nhan-vien"] = "Tạo tài khoản nhân sự",
        ["POST /api/v1/nhan-su/{id}/cap-lai-mat-khau"] = "Cấp lại mật khẩu nhân sự",
        ["PUT /api/v1/nhan-su/{id}"] = "Sửa nhân sự",
        ["DELETE /api/v1/nhan-su/{id}"] = "Xoá nhân sự",
        ["POST /api/v1/giao-vien"] = "Thêm giáo viên",
        ["PUT /api/v1/giao-vien/{id}"] = "Sửa giáo viên",
        ["DELETE /api/v1/giao-vien/{id}"] = "Xoá giáo viên",
        ["POST /api/v1/bac-giao-vien"] = "Thêm bậc lương",
        ["PUT /api/v1/bac-giao-vien/{id}"] = "Sửa bậc lương",
        ["DELETE /api/v1/bac-giao-vien/{id}"] = "Xoá bậc lương",
        ["PUT /api/v1/bao-cao/luong-gv/{id}/don-gia"] = "Đặt đơn giá lương",
        ["POST /api/v1/bao-cao/tra-luong/{id}"] = "Đánh dấu đã trả lương",
        ["DELETE /api/v1/bao-cao/tra-luong/{id}"] = "Huỷ đánh dấu đã trả lương",
        ["POST /api/v1/bao-cao/khoan-cong"] = "Thêm khoản cộng lương",
        ["PUT /api/v1/bao-cao/khoan-cong/{id}"] = "Sửa khoản cộng lương",
        ["DELETE /api/v1/bao-cao/khoan-cong/{id}"] = "Xoá khoản cộng lương",
        ["PUT /api/v1/bao-cao/phan-hoi-luong/{id}/da-xem"] = "Đánh dấu đã xem phản hồi lương",
        ["PUT /api/v1/bao-cao/phan-hoi-luong/{id}/da-sua"] = "Đã sửa theo phản hồi lương",
        ["PUT /api/v1/bao-cao/phan-hoi-luong/{id}/dong"] = "Đóng phản hồi lương",
        ["POST /api/v1/luong-cua-toi/xac-nhan"] = "Xác nhận lương",
        ["POST /api/v1/luong-cua-toi/phan-hoi"] = "Phản hồi lương",
        ["POST /api/v1/co-so"] = "Thêm cơ sở",
        ["PUT /api/v1/co-so/{id}"] = "Sửa cơ sở",
        ["DELETE /api/v1/co-so/{id}"] = "Xoá cơ sở",
        ["POST /api/v1/giam-sat"] = "Ghi lỗi giám sát",
        ["PUT /api/v1/giam-sat/{id}"] = "Sửa lỗi giám sát",
        ["DELETE /api/v1/giam-sat/{id}"] = "Xoá lỗi giám sát",
        ["POST /api/v1/crm/leads"] = "Thêm lead",
        ["PUT /api/v1/crm/leads/{id}"] = "Sửa lead",
        ["DELETE /api/v1/crm/leads/{id}"] = "Xoá lead",
        ["POST /api/v1/crm/leads/{id}/chot"] = "Chốt lead",
        ["POST /api/v1/danh-gia"] = "Thêm đánh giá",
        ["PUT /api/v1/danh-gia/{id}"] = "Sửa đánh giá",
        ["DELETE /api/v1/danh-gia/{id}"] = "Xoá đánh giá",
        ["POST /api/v1/danh-gia/bao-cao-tien-do"] = "Gửi báo cáo tiến độ",
        ["POST /api/v1/don-nghi-gv"] = "Gửi đơn xin nghỉ",
        ["PUT /api/v1/don-nghi-gv/{id}/huy"] = "Huỷ đơn xin nghỉ",
        ["PUT /api/v1/don-nghi-gv/{id}/duyet"] = "Duyệt đơn xin nghỉ",
        ["POST /api/v1/don-tu"] = "Gửi đơn từ",
        ["PUT /api/v1/don-tu/{id}/huy"] = "Huỷ đơn từ",
        ["PUT /api/v1/don-tu/{id}/duyet"] = "Duyệt đơn từ",
        ["POST /api/v1/cong-viec/cot"] = "Thêm cột công việc",
        ["PUT /api/v1/cong-viec/cot/{id}"] = "Sửa cột công việc",
        ["DELETE /api/v1/cong-viec/cot/{id}"] = "Xoá cột công việc",
        ["PUT /api/v1/cong-viec/cot/{id}/di-chuyen"] = "Sắp xếp cột công việc",
        ["POST /api/v1/cong-viec/the"] = "Thêm thẻ công việc",
        ["PUT /api/v1/cong-viec/the/{id}"] = "Sửa thẻ công việc",
        ["DELETE /api/v1/cong-viec/the/{id}"] = "Xoá thẻ công việc",
        ["PUT /api/v1/cong-viec/the/{id}/di-chuyen"] = "Kéo thẻ công việc",
        ["POST /api/v1/gop-y"] = "Gửi góp ý",
        ["PUT /api/v1/gop-y/{id}"] = "Xử lý góp ý",
        ["PUT /api/v1/ho-so"] = "Sửa hồ sơ cá nhân",
        ["POST /api/v1/hoc-vien"] = "Thêm học viên",
        ["PUT /api/v1/hoc-vien/{id}"] = "Sửa học viên",
        ["POST /api/v1/hoc-vien/{id}/tai-khoan-hoc-code"] = "Cấp lại mật khẩu học code",
        ["POST /api/v1/hoc-vien/tai-khoan-hoc-code/cap-bu"] = "Cấp bù tài khoản học code",
        ["DELETE /api/v1/hoc-vien/{id}"] = "Xoá học viên",
        ["POST /api/v1/phu-huynh"] = "Thêm phụ huynh",
        ["PUT /api/v1/phu-huynh/{id}"] = "Sửa phụ huynh",
        ["DELETE /api/v1/phu-huynh/{id}"] = "Xoá phụ huynh",
        ["POST /api/v1/phu-huynh/{id}/lien-ket-con"] = "Liên kết con",
        ["POST /api/v1/phu-huynh/{id}/huy-lien-ket-con"] = "Huỷ liên kết con",
        ["POST /api/v1/khoa-hoc"] = "Thêm khoá học",
        ["PUT /api/v1/khoa-hoc/{id}"] = "Sửa khoá học",
        ["PUT /api/v1/khoa-hoc/{id}/khung-chuong-trinh"] = "Lưu khung chương trình",
        ["PUT /api/v1/khoa-hoc/muc-hoc-code"] = "Lưu quyền học code của khoá học",
        ["PUT /api/v1/khoa-hoc/muc-hoc-code/hoc-vien/{id}"] = "Lưu quyền học code mở thêm cho học viên",
        ["DELETE /api/v1/khoa-hoc/{id}"] = "Xoá khoá học",
        ["POST /api/v1/lop-hoc"] = "Mở lớp",
        ["PUT /api/v1/lop-hoc/{id}"] = "Sửa lớp",
        ["DELETE /api/v1/lop-hoc/{id}"] = "Xoá lớp",
        ["PUT /api/v1/lop-hoc/{id}/danh-gia-cuoi-khoa"] = "Lưu đánh giá cuối khoá",
        ["POST /api/v1/lop-hoc/{id}/dong-lop"] = "Đóng lớp",
        ["POST /api/v1/lop-hoc/{id}/mo-lai"] = "Mở lại lớp",
        ["POST /api/v1/lop-hoc/{id}/chuyen-chinh-thuc"] = "Chuyển lớp thử sang chính thức",
        ["POST /api/v1/lop-hoc/{id}/sinh-lich"] = "Sinh lịch buổi học",
        ["POST /api/v1/lop-hoc/gan-link-hoc-online"] = "Gán link học online cho các lớp online",
        ["PUT /api/v1/buoi-hoc/{id}"] = "Sửa buổi học",
        ["POST /api/v1/buoi-hoc/{id}/diem-danh"] = "Điểm danh",
        ["PUT /api/v1/buoi-hoc/{id}/danh-gia"] = "Đánh giá buổi học",
        ["POST /api/v1/ghi-danh"] = "Ghi danh",
        ["POST /api/v1/ghi-danh/nhieu"] = "Ghi danh nhiều học viên",
        ["POST /api/v1/ghi-danh/{id}/chuyen-lop"] = "Chuyển lớp",
        ["PUT /api/v1/ghi-danh/{id}/trang-thai"] = "Đổi trạng thái ghi danh",
        ["DELETE /api/v1/ghi-danh/{id}"] = "Xoá học viên khỏi lớp",
        ["POST /api/v1/bao-luu"] = "Bảo lưu khoá học",
        ["PUT /api/v1/bao-luu/{id}"] = "Sửa / gia hạn bảo lưu",
        ["POST /api/v1/bao-luu/{id}/hoc-lai"] = "Học lại từ bảo lưu",
        ["POST /api/v1/bao-luu/{id}/huy"] = "Huỷ bảo lưu",
        ["POST /api/v1/tai-tuc"] = "Tái tục khoá học",
        ["PUT /api/v1/tai-tuc/{id}/cham-soc"] = "Ghi chăm sóc tái tục",
        ["PUT /api/v1/bao-luu-tai-tuc/cau-hinh"] = "Cấu hình bảo lưu & tái tục",
        ["PUT /api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId:guid}"] = "Lưu phiếu đánh giá học sinh",
        ["POST /api/v1/luu-tru/thu-muc"] = "Tạo thư mục",
        ["POST /api/v1/luu-tru/tai-len"] = "Tải file lên",
        ["POST /api/v1/luu-tru/{id}/ma-tai-xuong"] = "Tải file xuống",
        ["PUT /api/v1/luu-tru/{id}/doi-ten"] = "Đổi tên file",
        ["PUT /api/v1/luu-tru/{id}/di-chuyen"] = "Di chuyển file",
        ["DELETE /api/v1/luu-tru/{id}"] = "Chuyển file vào thùng rác",
        ["POST /api/v1/luu-tru/{id}/khoi-phuc"] = "Khôi phục file",
        ["DELETE /api/v1/luu-tru/{id}/vinh-vien"] = "Xoá vĩnh viễn file",
        ["PUT /api/v1/luu-tru/cau-hinh"] = "Đổi nơi lưu file đánh giá",
        ["PUT /api/v1/luu-tru/cau-hinh/drive"] = "Đổi cấu hình Google Drive",
        ["POST /api/v1/luu-tru/cau-hinh/drive/kiem-tra"] = "Kiểm tra kết nối Google Drive",
        ["POST /api/v1/luu-tru/hang-doi-drive/gui-lai"] = "Gửi lại các file Google Drive lỗi",
        ["POST /api/v1/luu-tru/hang-doi-drive/{id}/gui-lai"] = "Gửi lại file Google Drive",
        ["POST /api/v1/luu-tru/hang-doi-drive/{id}/luu-may-chu"] = "Lưu file Drive chưa gửi vào máy chủ",
        ["DELETE /api/v1/luu-tru/hang-doi-drive/{id}"] = "Bỏ file khỏi hàng đợi Google Drive",
        ["POST /api/v1/buoi-hoc/{id}/danh-gia/anh"] = "Lưu ảnh đánh giá buổi học vào thư mục lớp",
        ["POST /api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId:guid}/luu-file"] = "Lưu phiếu đánh giá (PDF) vào thư mục lớp",
        ["POST /api/v1/lop-hoc/{id}/luu-tru/tai-len"] = "Tải ảnh / video vào thư mục lớp",
        ["PUT /api/v1/phan-bo-quan-ly/so-lop-toi-da"] = "Đặt số lớp tối đa của quản lý",
        ["POST /api/v1/phan-bo-quan-ly/chia-deu"] = "Chia đều lớp cho quản lý",
        ["PUT /api/v1/phan-bo-quan-ly/lop/{id}"] = "Đổi quản lý lớp",
        ["POST /api/v1/thanh-toan"] = "Thu học phí",
        ["POST /api/v1/thanh-toan/hoan"] = "Hoàn học phí",
        ["POST /api/v1/cong-no/nhac-phi"] = "Nhắc phí",
        ["POST /api/v1/tich-hop/hoc-code/thong-bao"] = "Web học code gửi thông báo",
        ["POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online"] = "Lớp học online ghi điểm danh",
        ["POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop"] = "Lớp học online ghi giờ vào lớp của giáo viên",
        ["PUT /api/v1/buoi-hoc/{id}/gv-vao-lop/{nguoiId:guid}"] = "Nhập giờ vào lớp của giáo viên (Admin)",
        ["DELETE /api/v1/buoi-hoc/{id}/gv-vao-lop/{nguoiId:guid}"] = "Xoá giờ vào lớp của giáo viên",
        ["PUT /api/v1/tru-luong/loi/{ma}"] = "Sửa cấu hình trừ lương",
        ["POST /api/v1/tru-luong/tinh-lai"] = "Tính lại khoản trừ lương",
        ["POST /api/v1/tru-luong/khoan"] = "Thêm khoản trừ lương",
        ["PUT /api/v1/tru-luong/khoan/{id}/mien"] = "Miễn khoản trừ lương",
        ["PUT /api/v1/tru-luong/khoan/{id}/bo-mien"] = "Bỏ miễn khoản trừ lương",
        ["DELETE /api/v1/tru-luong/khoan/{id}"] = "Xoá khoản trừ lương",
        ["POST /api/v1/tich-hop/tuyen-sinh/lead"] = "Web tuyển sinh tạo lead",
        ["PUT /api/v1/tich-hop/tuyen-sinh/lead/{id}"] = "Web tuyển sinh cập nhật lead",
        ["PUT /api/v1/zalo/cau-hinh"] = "Cấu hình Zalo OA",
        ["POST /api/v1/zalo/ket-noi"] = "Kết nối Zalo OA",
        ["POST /api/v1/zalo/ngat-ket-noi"] = "Ngắt kết nối Zalo OA",
        ["DELETE /api/v1/zalo/cau-hinh"] = "Xoá cấu hình Zalo OA",
        ["POST /api/v1/zalo/phu-huynh/{id}/ma-lien-ket"] = "Tạo mã liên kết Zalo",
        ["DELETE /api/v1/zalo/phu-huynh/{id}/lien-ket"] = "Huỷ liên kết Zalo",
        ["POST /api/v1/zalo/phu-huynh/{id}/gui-thu"] = "Gửi thử Zalo",
        ["POST /api/v1/zalo/webhook"] = "Zalo OA gửi sự kiện",
        ["POST /api/v1/zalo/hoc-sinh/{id}/ma-lien-ket"] = "Tạo mã liên kết Zalo học sinh",
        ["DELETE /api/v1/zalo/hoc-sinh/{id}/lien-ket"] = "Huỷ liên kết Zalo học sinh",
        ["POST /api/v1/zalo/hoc-sinh/{id}/gui-thu"] = "Gửi thử Zalo học sinh",
        ["PUT /api/v1/zalo/nhac-tu-dong"] = "Cấu hình tự động gửi Zalo",
        ["POST /api/v1/zalo/giao-vien/{id}/ma-lien-ket"] = "Tạo mã liên kết Zalo giáo viên",
        ["DELETE /api/v1/zalo/giao-vien/{id}/lien-ket"] = "Huỷ liên kết Zalo giáo viên",
        ["POST /api/v1/zalo/giao-vien/{id}/gui-thu"] = "Gửi thử Zalo giáo viên",
        ["POST /api/v1/nhap/{loai}"] = "Import dữ liệu",
    };

    /// <summary>Tên thao tác từ đường dẫn đã ghi (vd "POST /api/v1/lop-hoc/{guid}/dong-lop"), cho dòng nhật ký cũ chưa có tên.</summary>
    public static string? TuDuongDan(string? duongDan)
    {
        if (string.IsNullOrEmpty(duongDan)) return null;
        var mau = System.Text.RegularExpressions.Regex.Replace(duongDan,
            "/[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}(?=/|$)", "/{id}");
        return Ten.GetValueOrDefault(mau);
    }

    /// <summary>Nguồn cho các thao tác hệ thống khác gọi vào (không có người đăng nhập).</summary>
    private static string? Nguon(string path) =>
        path.StartsWith("/api/v1/tich-hop/tuyen-sinh") ? "Web tuyển sinh (tích hợp)"
        : path.StartsWith("/api/v1/tich-hop/hoc-code/buoi/") ? "Lớp học online (tích hợp)"
        : path.StartsWith("/api/v1/tich-hop/hoc-code") ? "Web học code (tích hợp)"
        : path.StartsWith("/api/v1/zalo/webhook") ? "Zalo OA (webhook)"
        : null;

    /// <summary>Gắn tên thao tác + nguồn cho mọi endpoint trong nhóm /api/v1.</summary>
    public static RouteGroupBuilder GanTenThaoTac(this RouteGroupBuilder api) =>
        api.AddEndpointFilter(async (ctx, next) =>
        {
            var c = ctx.HttpContext;
            if (c.GetEndpoint() is RouteEndpoint ep && ep.RoutePattern.RawText is { } mau
                && Ten.TryGetValue($"{c.Request.Method} {(mau.StartsWith('/') ? mau : "/" + mau)}", out var ten))
                NhatKy.DatTenThaoTac(c, ten);
            if (Nguon(c.Request.Path.Value ?? "") is { } nguon) NhatKy.DatNguon(c, nguon);
            return await next(ctx);
        });
}
