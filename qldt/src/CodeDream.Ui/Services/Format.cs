using System.Globalization;

namespace CodeDream.Ui.Services;

/// <summary>Tiện ích định dạng tiếng Việt.</summary>
public static class Format
{
    private static readonly NumberFormatInfo SoViet = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = ",", NegativeSign = "-" };

    /// <summary>Số kiểu vi-VN: 1.500.000 hoặc 12,5 (tối đa 3 số lẻ, không số 0 thừa).</summary>
    public static string So(decimal? v) => (v ?? 0).ToString("#,##0.###", SoViet);

    public static string Tien(decimal? v) => So(v) + "₫";

    public static string Ngay(DateTimeOffset? d) => d?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "—";

    /// <summary>Tuổi tròn theo ngày hôm nay (giờ Việt Nam); null nếu chưa có ngày sinh hoặc ngày sinh ở tương lai.</summary>
    public static int? Tuoi(DateTimeOffset? ngaySinh)
    {
        if (ngaySinh is not { } ns) return null;
        var vn = TimeSpan.FromHours(7);
        var homNay = DateTimeOffset.UtcNow.ToOffset(vn).Date;
        var sinh = ns.ToOffset(vn).Date;
        var tuoi = homNay.Year - sinh.Year;
        if (homNay < sinh.AddYears(tuoi)) tuoi--;
        return tuoi >= 0 ? tuoi : null;
    }

    /// <summary>"12 tuổi" (dưới 1 tuổi thì tính theo tháng); rỗng nếu không tính được.</summary>
    public static string NhanTuoi(DateTimeOffset? ngaySinh)
    {
        if (Tuoi(ngaySinh) is not { } t) return "";
        if (t > 0) return $"{t} tuổi";
        var vn = TimeSpan.FromHours(7);
        var homNay = DateTimeOffset.UtcNow.ToOffset(vn).Date;
        var sinh = ngaySinh!.Value.ToOffset(vn).Date;
        var thang = (homNay.Year - sinh.Year) * 12 + homNay.Month - sinh.Month - (homNay.Day < sinh.Day ? 1 : 0);
        return $"{Math.Max(thang, 0)} tháng tuổi";
    }

    /// <summary>Tuổi từ giá trị ô nhập ngày (yyyy-MM-dd).</summary>
    public static string NhanTuoi(string? ngayInput) =>
        DateTime.TryParseExact(ngayInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? NhanTuoi(new DateTimeOffset(d, TimeSpan.FromHours(7))) : "";

    public static string NgayGio(DateTimeOffset? d) => d?.ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "—";

    public static string Gio(DateTimeOffset? d) => d?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "—";

    /// <summary>Giá trị cho input type=date.</summary>
    public static string NgayInput(DateTimeOffset? d) => d?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";

    /// <summary>Đổi yyyy-MM-dd từ input type=date thành 00:00 giờ Việt Nam; rỗng/sai → null.</summary>
    public static DateTimeOffset? TuNgayInput(string? s) =>
        DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? new DateTimeOffset(d.Year, d.Month, d.Day, 0, 0, 0, TimeSpan.FromHours(7))
            : null;

    /// <summary>Như new Date("yyyy-MM-dd") của JS: 00:00 UTC; rỗng/sai → null.</summary>
    public static DateTimeOffset? NgayUtc(string? s) =>
        DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? new DateTimeOffset(d.Year, d.Month, d.Day, 0, 0, 0, TimeSpan.Zero)
            : null;

    /// <summary>Chuỗi rỗng/null hiển thị "—".</summary>
    public static string Gach(string? s) => string.IsNullOrEmpty(s) ? "—" : s;

    /// <summary>Tháng hiện tại theo giờ Việt Nam, dạng yyyy-MM.</summary>
    public static string ThangNay() => DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)).ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>Như new Date("yyyy-MM-dd") của JS: 00:00 UTC; rỗng/sai → null.</summary>
    public static DateTimeOffset? TuNgayInputUtc(string? s) =>
        DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? new DateTimeOffset(d.Year, d.Month, d.Day, 0, 0, 0, TimeSpan.Zero)
            : null;

    public static string TenThu(int thu) => thu switch
    {
        1 => "Thứ 2", 2 => "Thứ 3", 3 => "Thứ 4", 4 => "Thứ 5", 5 => "Thứ 6", 6 => "Thứ 7", 7 => "Chủ nhật",
        _ => $"Thứ {thu}",
    };

    /// <summary>Nhãn trạng thái dễ đọc.</summary>
    public static readonly IReadOnlyDictionary<string, string> NhanTrangThai = new Dictionary<string, string>
    {
        // học viên
        ["dang_hoc"] = "Đang học", ["bao_luu"] = "Bảo lưu", ["nghi"] = "Nghỉ", ["tiem_nang"] = "Tiềm năng", ["hoan_thanh"] = "Hoàn thành",
        // lớp
        ["sap_mo"] = "Sắp mở", ["tam_dung"] = "Tạm dừng",
        // buổi
        ["theo_ke_hoach"] = "Theo kế hoạch", ["da_day"] = "Đã dạy", ["huy"] = "Hủy", ["day_bu"] = "Dạy bù",
        // điểm danh
        ["co_mat"] = "Có mặt", ["vang"] = "Vắng", ["tre"] = "Trễ", ["co_phep"] = "Có phép",
        // lead
        ["moi"] = "Mới", ["dang_tu_van"] = "Đang tư vấn", ["hoc_thu"] = "Học thử", ["chot"] = "Đã chốt", ["mat"] = "Mất",
        // tài khoản
        ["active"] = "Hoạt động", ["inactive"] = "Chưa kích hoạt", ["locked"] = "Đã khóa",
        // thanh toán
        ["tien_mat"] = "Tiền mặt", ["chuyen_khoan"] = "Chuyển khoản", ["online"] = "Online",
        ["da_thanh_toan"] = "Đã thanh toán", ["cho_xu_ly"] = "Chờ xử lý", ["hoan"] = "Hoàn phí",
        ["chuyen_di"] = "Chuyển bảo lưu đi", ["chuyen_den"] = "Chuyển từ bảo lưu",
        // bảo lưu, tái tục
        ["dang_bao_luu"] = "Đang bảo lưu", ["sap_het_han"] = "Sắp hết hạn", ["het_han"] = "Hết hạn", ["da_hoc_lai"] = "Đã học lại",
        ["chua_lien_he"] = "Chưa liên hệ", ["da_lien_he"] = "Đã liên hệ", ["hen"] = "Hẹn", ["khong_tai_tuc"] = "Không tái tục", ["da_tai_tuc"] = "Đã tái tục",
        ["sap_ket_thuc"] = "Sắp kết thúc", ["vua_ket_thuc"] = "Vừa kết thúc",
        // đơn xin nghỉ
        ["cho_duyet"] = "Chờ duyệt", ["da_duyet"] = "Đã duyệt", ["tu_choi"] = "Từ chối", ["da_huy"] = "Đã hủy",
        ["mot_buoi"] = "Nghỉ 1 buổi", ["nhieu_buoi"] = "Nghỉ nhiều buổi", ["nghi_lop"] = "Nghỉ hẳn lớp",
        // loại nhân sự
        ["giao_vien"] = "Giáo viên", ["tro_giang"] = "Trợ giảng",
        // loại giờ dạy
        ["basic_adv_on_thi"] = "Basic / Adv / Ôn thi", ["tu_ra"] = "Tự Ra",
        // lý do nghỉ
        ["nghi_le"] = "Nghỉ lễ", ["nghi_1_buoi"] = "Nghỉ 1 buổi",
        // đánh giá
        ["bai_tap"] = "Bài tập", ["du_an"] = "Dự án", ["nhan_xet"] = "Nhận xét", ["san_pham"] = "Sản phẩm",
    };

    public static string NhanBasicAdv(string? loaiGio) =>
        "Basic/Adv/Ôn thi: " + (loaiGio == CodeDream.Shared.Models.LoaiGioDay.BasicAdvOnThi ? "có" : "không");

    /// <summary>Tên những người thực dạy buổi; null nếu buổi chưa ghi người dạy riêng.</summary>
    public static string? TenNguoiDay(CodeDream.Shared.Models.BuoiHoc b)
    {
        var ten = (b.GiaoViens ?? []).Select(g => g.NguoiDung?.HoTen).Where(t => !string.IsNullOrEmpty(t)).ToList();
        return ten.Count == 0 ? null : string.Join(", ", ten);
    }

    public static string Nhan(string? tt) => string.IsNullOrEmpty(tt) ? "—" : NhanTrangThai.GetValueOrDefault(tt, tt);

    /// <summary>Chỉ link http/https mới được gắn vào href (chặn javascript: do người dùng nhập).</summary>
    public static bool LinkAnToan(string? s) =>
        Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);

    /// <summary>Lấy bố / mẹ từ danh sách phụ huynh của học viên theo quan hệ.</summary>
    public static CodeDream.Shared.Models.PhuHuynh? LayBo(CodeDream.Shared.Models.HocVien hv) => hv.PhuHuynhs?.FirstOrDefault(p => p.QuanHe == "bo");

    public static CodeDream.Shared.Models.PhuHuynh? LayMe(CodeDream.Shared.Models.HocVien hv) => hv.PhuHuynhs?.FirstOrDefault(p => p.QuanHe == "me");
}
