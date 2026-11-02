namespace CodeDream.Shared.Models;

/// <summary>Các module trong hệ thống (SRS mục 7 — ma trận phân quyền).</summary>
public static class Modules
{
    public const string HocVien = "hoc_vien";
    public const string LopLich = "lop_lich";
    public const string DiemDanh = "diem_danh";
    public const string LoTrinh = "lo_trinh";
    public const string HocPhi = "hoc_phi";
    public const string Crm = "crm";
    public const string BaoCao = "bao_cao";
    public const string CauHinh = "cau_hinh";
}

/// <summary>Hành động trên module.</summary>
public static class Actions
{
    public const string View = "view";
    public const string Create = "create";
    public const string Update = "update";
    public const string Delete = "delete";
    public const string Manage = "manage";
}

public static class Quyen
{
    /// <summary>Kiểm tra quyền trên 1 module/action, có xét "manage" là bao trùm và "*" là siêu quyền.</summary>
    public static bool ChoPhep(this IEnumerable<string>? quyen, string module, string action)
    {
        if (quyen is null) return false;
        foreach (var p in quyen)
        {
            if (p == "*" || p == $"{module}:{Actions.Manage}" || p == $"{module}:{action}") return true;
        }
        return false;
    }

    public static bool CoQuyen(this NguoiDung? user, string module, string action) =>
        user?.VaiTros?.Any(vt => vt.Quyen.ChoPhep(module, action)) == true;

    private static IEnumerable<string> ToanBo(string m) => [$"{m}:{Actions.Manage}"];
    private static IEnumerable<string> Xem(string m) => [$"{m}:{Actions.View}"];
    private static IEnumerable<string> Sua(string m) => [$"{m}:{Actions.View}", $"{m}:{Actions.Create}", $"{m}:{Actions.Update}"];

    /// <summary>
    /// Bộ vai trò + quyền mặc định theo ma trận SRS mục 7 (T=toàn quyền, S=sửa, X=xem, –=không):
    /// <code>
    /// Module               Admin QuanLy Sale  LT/KT  GV   PH/HS
    /// Học viên &amp; PH          T     S     X     S     X     –
    /// Lớp &amp; lịch             T     T     X     X     X     X(mình)
    /// Điểm danh              T     X     –     –     S     X(mình)
    /// Lộ trình &amp; đánh giá    T     S     –     –     S     X(mình)
    /// Học phí &amp; công nợ      T     X     –     T     –     X(mình)
    /// CRM &amp; Sale             T     S     S     –     –     –
    /// Báo cáo &amp; Dashboard    T     S     X     X     –     –
    /// Cấu hình hệ thống      T     –     –     –     –     –
    /// </code>
    /// </summary>
    public static List<VaiTro> DanhSachVaiTroMacDinh() =>
    [
        new()
        {
            Ma = Roles.Admin, Ten = "Admin / Chủ trung tâm", HeThong = true,
            MoTa = "Toàn quyền; cấu hình hệ thống, phân quyền, xem mọi báo cáo",
            Quyen = ["*"],
        },
        new()
        {
            Ma = Roles.QuanLy, Ten = "Quản lý / Vận hành", HeThong = true,
            MoTa = "Quản lý lớp, lịch, nhân sự, duyệt, theo dõi KPI",
            Quyen = [.. Sua(Modules.HocVien), .. ToanBo(Modules.LopLich), .. Xem(Modules.DiemDanh), .. Sua(Modules.LoTrinh),
                .. Xem(Modules.HocPhi), .. Sua(Modules.Crm), .. Sua(Modules.BaoCao)],
        },
        new()
        {
            Ma = Roles.Sale, Ten = "Sale / Tư vấn", HeThong = true,
            MoTa = "Quản lý lead, tư vấn, chốt, đặt lịch học thử",
            Quyen = [.. Xem(Modules.HocVien), .. Xem(Modules.LopLich), .. Sua(Modules.Crm), .. Xem(Modules.BaoCao)],
        },
        new()
        {
            Ma = Roles.LeTanKeToan, Ten = "Lễ tân / Kế toán", HeThong = true,
            MoTa = "Ghi danh, thu phí, công nợ, hợp đồng",
            Quyen = [.. Sua(Modules.HocVien), .. Xem(Modules.LopLich), .. ToanBo(Modules.HocPhi), .. Xem(Modules.BaoCao)],
        },
        new()
        {
            Ma = Roles.GiaoVien, Ten = "Giáo viên", HeThong = true,
            MoTa = "Xem lớp, điểm danh, nhập nhận xét/điểm, giao bài",
            Quyen = [.. Xem(Modules.HocVien), .. Xem(Modules.LopLich), .. Sua(Modules.DiemDanh), .. Sua(Modules.LoTrinh)],
        },
        new()
        {
            Ma = Roles.TroGiang, Ten = "Trợ giảng", HeThong = true,
            MoTa = "Hỗ trợ lớp học; hiện chưa có quyền truy cập dữ liệu",
            Quyen = [],
        },
        new()
        {
            Ma = Roles.PhuHuynh, Ten = "Phụ huynh", HeThong = true,
            MoTa = "Theo dõi tiến độ con, lịch, học phí, nhận thông báo, báo nghỉ (chỉ dữ liệu của con mình)",
            Quyen = [], // quyền của PH/HS xử lý bằng lọc dữ liệu theo quan hệ, không qua ma trận
        },
        new()
        {
            Ma = Roles.HocSinh, Ten = "Học sinh", HeThong = true,
            MoTa = "Xem lịch, bài tập, sản phẩm, tiến độ của mình",
            Quyen = [],
        },
    ];
}
