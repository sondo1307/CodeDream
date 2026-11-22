using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Infrastructure.DocBang;

namespace CodeDream.Api.Services;

/// <summary>
/// Import hàng loạt từ file mẫu Excel/CSV (mẫu ở src/CodeDream.Ui/wwwroot/mau-import, tạo bằng scripts/tao-mau-import.py):
/// học viên, giáo viên, nhân sự công ty, lớp học (lớp tự sinh lịch dạy).
/// Hai bước: kiểm tra (không ghi gì) → xác nhận. Còn dòng lỗi thì không nhập dòng nào; dòng trùng dữ liệu đã có thì bỏ qua.
/// Mỗi dòng nhập qua đúng service như khi thêm tay; cả lần import là một mục trong nhật ký.
/// </summary>
public partial class NhapDuLieuService(AppDb db, HocVienService hocVienSvc, AuthService authSvc, LopHocService lopSvc, PhanBoQuanLyService phanBo,
    IHttpContextAccessor http)
{
    public const int DongToiDa = 2000;

    public static readonly Dictionary<string, string> TenLoai = new()
    {
        ["hoc-vien"] = "học viên", ["giao-vien"] = "giáo viên", ["nhan-su"] = "nhân sự công ty", ["lop-hoc"] = "lớp học",
    };

    /// <summary>Cột bắt buộc phải có trong file (khoá đã chuẩn hoá).</summary>
    private static readonly Dictionary<string, string[]> CotBatBuoc = new()
    {
        ["hoc-vien"] = ["ho ten"],
        ["giao-vien"] = ["ho ten", "sdt"],
        ["nhan-su"] = ["ho ten", "sdt", "vai tro"],
        ["lop-hoc"] = ["khoa hoc", "ten lop", "ngay bat dau", "lich hoc"],
    };

    /// <summary>Quyền theo loại, như khi thêm tay ở trang tương ứng.</summary>
    public static void KiemTraQuyen(NguoiDung user, string loai)
    {
        var duoc = loai switch
        {
            "hoc-vien" => user.CoQuyen(Modules.HocVien, Actions.Create),
            "giao-vien" or "nhan-su" => user.CoVaiTro(Roles.Admin),
            "lop-hoc" => user.CoQuyen(Modules.LopLich, Actions.Create),
            _ => throw ApiException.NotFound("Không có loại import này"),
        };
        if (!duoc) throw ApiException.Forbidden("Bạn không có quyền import " + TenLoai[loai]);
    }

    public async Task<KetQuaNhap> Xu(NguoiDung user, string loai, Stream file, string tenFile, bool xacNhan)
    {
        KiemTraQuyen(user, loai);
        var kq = new KetQuaNhap { Loai = loai };
        var dongs = Doc(file, tenFile);
        if (dongs.Count == 0) { kq.LoiFile.Add("File không có dòng dữ liệu nào (dòng 1 là tiêu đề)."); return kq; }
        if (dongs.Count > DongToiDa) { kq.LoiFile.Add($"Tối đa {DongToiDa} dòng mỗi lần import."); return kq; }
        var thieu = CotBatBuoc[loai].Where(c => !dongs[0].O.ContainsKey(c)).ToList();
        if (thieu.Count > 0)
        {
            kq.LoiFile.Add("File thiếu cột bắt buộc: " + string.Join(", ", thieu) + ". Hãy dùng đúng file mẫu.");
            return kq;
        }

        Func<Task>? nhap = loai switch
        {
            "hoc-vien" => await HocVien(dongs, kq),
            "giao-vien" => await GiaoVien(dongs, kq),
            "nhan-su" => await NhanSu(dongs, kq),
            _ => await LopHoc(dongs, kq, user),
        };
        if (!xacNhan || kq.SoLoi > 0 || kq.SoSeNhap == 0) return kq;
        if (http.HttpContext is { } c) NhatKy.DatTenThaoTac(c, $"Import {TenLoai[loai]} ({kq.SoSeNhap} dòng)");
        await nhap();
        kq.DaNhap = kq.SoThanhCong > 0;
        if (!kq.DaNhap) kq.LoiFile.Add("Không dòng nào nhập được, xem lỗi từng dòng bên dưới.");
        return kq;
    }

    /// <summary>Giá trị ô dạng chữ (ô số Excel hiện như chữ).</summary>
    /// <summary>Cột "Danh xưng" (không bắt buộc): "thầy"/"thay" → Thầy, "cô"/"co" → Cô, còn lại bỏ trống.</summary>
    private static string? DanhXungTu(string s) => s.Trim().ToLowerInvariant() switch
    {
        "thầy" or "thay" => "Thầy",
        "cô" or "co" => "Cô",
        _ => null,
    };

    private static string O(DongDoc d, string khoa) => Chu(d.O.GetValueOrDefault(khoa, ""));

    /// <summary>Giá trị ô thô (giữ dấu ô số) — dùng cho cột ngày.</summary>
    private static string Tho(DongDoc d, string khoa) => d.O.GetValueOrDefault(khoa, "");

    /// <summary>Chạy từng dòng; lỗi của một dòng không làm hỏng các dòng khác (mỗi dòng một transaction riêng của service).</summary>
    private Func<Task> ChayTung<T>(List<(DongNhap Dong, T Du)> ds, Func<T, Task<string>> lam) => async () =>
    {
        foreach (var (dong, du) in ds)
        {
            try
            {
                dong.KetQua = await lam(du);
                dong.DaNhap = true;
            }
            catch (Exception e) when (e is ApiException or DbUpdateException)
            {
                db.ChangeTracker.Clear();
                dong.Loi.Add("Không nhập được: " + (e is ApiException ? e.Message : "lỗi lưu dữ liệu"));
            }
        }
    };

    // ───────────────────────── Học viên ─────────────────────────

    private async Task<Func<Task>> HocVien(List<DongDoc> dongs, KetQuaNhap kq)
    {
        var daCo = (await db.HocViens.AsNoTracking().Select(h => new { h.HoTen, h.NgaySinh }).ToListAsync())
            .Select(h => (BoDau(h.HoTen), h.NgaySinh?.ToOffset(Vn.Offset).Date)).ToHashSet();
        var tenDaCo = daCo.Select(x => x.Item1).ToHashSet();
        var trongFile = new HashSet<(string, DateTime?)>();
        var lam = new List<(DongNhap, TaoHocVienInput)>();
        foreach (var d in dongs)
        {
            var dong = new DongNhap { Dong = d.SoDong, MoTa = O(d, "ho ten") };
            var input = new TaoHocVienInput { HoTen = O(d, "ho ten"), Truong = O(d, "truong"), GhiChu = O(d, "ghi chu") };
            if (input.HoTen == "") dong.Loi.Add("Thiếu họ tên");
            if (!Ngay(Tho(d, "ngay sinh"), out var ns)) dong.Loi.Add("Ngày sinh không đúng dạng dd/mm/yyyy");
            if (!Ngay(Tho(d, "ngay vao"), out var nv)) dong.Loi.Add("Ngày vào không đúng dạng dd/mm/yyyy");
            input.NgaySinh = ns;
            input.NgayVao = nv;
            input.GioiTinh = BoDau(O(d, "gioi tinh")) switch
            {
                "" => "", "nam" => "nam", "nu" => "nu",
                var x => Loi(dong, $"Giới tính \"{O(d, "gioi tinh")}\" phải là Nam hoặc Nữ"),
            };
            input.TrangThai = BoDau(O(d, "trang thai")) switch
            {
                "" or "dang hoc" => HocVienStatus.DangHoc,
                "bao luu" => HocVienStatus.BaoLuu, "nghi" or "nghi han" or "nghi hoc" => HocVienStatus.Nghi,
                _ => Loi(dong, $"Trạng thái \"{O(d, "trang thai")}\" không hợp lệ (Đang học / Bảo lưu / Nghỉ hẳn)"),
            };
            input.SoDienThoai = SdtHopLe(dong, O(d, "sdt hoc vien"), "SĐT học viên");
            input.Email = EmailHopLe(dong, O(d, "email"));
            input.BoHoTen = O(d, "ho ten bo");
            input.BoSdt = SdtHopLe(dong, O(d, "sdt bo"), "SĐT bố");
            input.MeHoTen = O(d, "ho ten me");
            input.MeSdt = SdtHopLe(dong, O(d, "sdt me"), "SĐT mẹ");
            if (input.SoDienThoai != "") dong.MoTa += " · " + input.SoDienThoai;

            var khoa = (BoDau(input.HoTen), ns?.Date);
            if (dong.Loi.Count == 0 && daCo.Contains(khoa)) { dong.BoQua = true; dong.CanhBao.Add("Đã có học viên cùng họ tên và ngày sinh — bỏ qua"); }
            else if (dong.Loi.Count == 0 && !trongFile.Add(khoa)) { dong.BoQua = true; dong.CanhBao.Add("Trùng với một dòng phía trên trong file — bỏ qua"); }
            else if (dong.Loi.Count == 0 && tenDaCo.Contains(khoa.Item1))
                dong.CanhBao.Add("Đã có học viên cùng họ tên (khác hoặc thiếu ngày sinh) — vẫn tạo mới, kiểm tra kẻo trùng");
            DaiToiDa(dong, d, ("ho ten", "Họ tên", 150), ("truong", "Trường", 200), ("email", "Email", 150), ("ho ten bo", "Họ tên bố", 150), ("ho ten me", "Họ tên mẹ", 150));
            kq.Dong.Add(dong);
            if (dong.Loi.Count == 0 && !dong.BoQua) lam.Add((dong, input));
        }
        return ChayTung(lam, async input =>
        {
            var hv = await hocVienSvc.Tao(input);
            return $"Đã tạo · TK học code: {hv.TaiKhoanHocCode} / {hv.MatKhauHocCode}";
        });
    }

    // ───────────────────────── Giáo viên ─────────────────────────

    private async Task<Func<Task>> GiaoVien(List<DongDoc> dongs, KetQuaNhap kq)
    {
        var dangDung = await TaiKhoanDangDung();
        var bacs = await db.BacGiaoViens.AsNoTracking().ToListAsync();
        var lam = new List<(DongNhap, TaoGiaoVienInput)>();
        foreach (var d in dongs)
        {
            var dong = new DongNhap { Dong = d.SoDong, MoTa = O(d, "ho ten") };
            var input = new TaoGiaoVienInput
            {
                HoTen = O(d, "ho ten"), MaNhanVien = O(d, "ma nv"), PhongBan = O(d, "phong ban"), ChucVu = O(d, "chuc vu"),
                NoiCongTac = O(d, "noi cong tac"), BangCap = O(d, "bang cap"), LopMucTieu = O(d, "lop muc tieu"),
                DanhXung = DanhXungTu(O(d, "danh xung")),
            };
            if (input.HoTen == "") dong.Loi.Add("Thiếu họ tên");
            input.SoDienThoai = TaiKhoanMoi(dong, O(d, "sdt"), dangDung);
            input.Email = EmailMoi(dong, O(d, "email"), dangDung);
            input.MatKhau = MatKhauHopLe(dong, O(d, "mat khau"));
            input.Loai = BoDau(O(d, "loai")) switch
            {
                "" or "giao vien" => Roles.GiaoVien, "tro giang" => Roles.TroGiang,
                _ => Loi(dong, $"Loại \"{O(d, "loai")}\" phải là Giáo viên hoặc Trợ giảng"),
            };
            if (!Ngay(Tho(d, "ngay sinh"), out var ns)) dong.Loi.Add("Ngày sinh không đúng dạng dd/mm/yyyy");
            input.NgaySinh = ns;
            if (O(d, "bac luong") is { Length: > 0 } tenBac)
            {
                var bac = bacs.FirstOrDefault(b => BoDau(b.Ten) == BoDau(tenBac));
                if (bac is null) dong.Loi.Add($"Không có bậc lương \"{tenBac}\" (xem trang Bậc & lương)");
                input.BacGiaoVienId = bac?.Id.ToString();
            }
            if (O(d, "tong gio tich luy") is { Length: > 0 } g)
            {
                if (decimal.TryParse(g.Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var gio) && gio >= 0)
                    input.TongGioTichLuy = gio;
                else dong.Loi.Add("Tổng giờ tích luỹ phải là số");
            }
            dong.MoTa += " · " + input.SoDienThoai;
            DaiToiDa(dong, d, ("ho ten", "Họ tên", 150), ("email", "Email", 150), ("ma nv", "Mã NV", 20), ("phong ban", "Phòng ban", 100), ("chuc vu", "Chức vụ", 100), ("noi cong tac", "Nơi công tác", 255), ("lop muc tieu", "Lớp mục tiêu", 255));
            kq.Dong.Add(dong);
            if (dong.Loi.Count == 0) lam.Add((dong, input));
        }
        return ChayTung(lam, async input =>
        {
            await authSvc.TaoGiaoVien(input);
            return $"Đã tạo · đăng nhập {input.SoDienThoai} / {input.MatKhau}";
        });
    }

    // ───────────────────────── Nhân sự công ty ─────────────────────────

    private async Task<Func<Task>> NhanSu(List<DongDoc> dongs, KetQuaNhap kq)
    {
        var dangDung = await TaiKhoanDangDung();
        var lam = new List<(DongNhap, (TaoNhanVienInput Tk, string MaNv, string PhongBan, string ChucVu))>();
        foreach (var d in dongs)
        {
            var dong = new DongNhap { Dong = d.SoDong, MoTa = O(d, "ho ten") };
            var input = new TaoNhanVienInput { HoTen = O(d, "ho ten") };
            if (input.HoTen == "") dong.Loi.Add("Thiếu họ tên");
            input.SoDienThoai = TaiKhoanMoi(dong, O(d, "sdt"), dangDung);
            input.Email = EmailMoi(dong, O(d, "email"), dangDung);
            input.MatKhau = MatKhauHopLe(dong, O(d, "mat khau"));
            var vaiTros = new List<string>();
            foreach (var vt in O(d, "vai tro").Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var ma = BoDau(vt).Replace("-", " ").Replace("/", " ") switch
                {
                    var x when x.Contains("quan ly") => Roles.QuanLy,
                    var x when x.Contains("le tan") || x.Contains("ke toan") => Roles.LeTanKeToan,
                    var x when x.Contains("sale") || x.Contains("tu van") => Roles.Sale,
                    var x when x.Contains("admin") || x.Contains("chu trung tam") => Roles.Admin,
                    _ => null,
                };
                if (ma is null) dong.Loi.Add($"Vai trò \"{vt}\" không hợp lệ (Quản lý / Lễ tân - Kế toán / Sale / Admin)");
                else if (!vaiTros.Contains(ma)) vaiTros.Add(ma);
            }
            if (vaiTros.Count == 0 && O(d, "vai tro") == "") dong.Loi.Add("Thiếu vai trò");
            input.VaiTros = vaiTros;
            dong.MoTa += " · " + input.SoDienThoai;
            DaiToiDa(dong, d, ("ho ten", "Họ tên", 150), ("email", "Email", 150), ("ma nv", "Mã NV", 20), ("phong ban", "Phòng ban", 100), ("chuc vu", "Chức vụ", 100));
            kq.Dong.Add(dong);
            if (dong.Loi.Count == 0) lam.Add((dong, (input, O(d, "ma nv"), O(d, "phong ban"), O(d, "chuc vu"))));
        }
        return ChayTung(lam, async x =>
        {
            // Tài khoản và thông tin thêm lưu cùng một transaction: không có chuyện tạo nửa chừng.
            await using var tx = await db.Database.BeginTransactionAsync();
            var u = await authSvc.TaoNhanVien(x.Tk);
            if (x.MaNv != "" || x.PhongBan != "" || x.ChucVu != "")
            {
                var nv = await db.NguoiDungs.FirstAsync(n => n.Id == u.Id);
                nv.MaNhanVien = x.MaNv == "" ? null : x.MaNv;
                nv.PhongBan = x.PhongBan == "" ? null : x.PhongBan;
                nv.ChucVu = x.ChucVu == "" ? null : x.ChucVu;
                await db.SaveChangesAsync();
            }
            await tx.CommitAsync();
            return $"Đã tạo · đăng nhập {x.Tk.SoDienThoai} / {x.Tk.MatKhau}";
        });
    }

    // ───────────────────────── Lớp học ─────────────────────────

    private async Task<Func<Task>> LopHoc(List<DongDoc> dongs, KetQuaNhap kq, NguoiDung user)
    {
        var khoas = await db.KhoaHocs.AsNoTracking().ToListAsync();
        var coSos = await db.CoSos.AsNoTracking().ToListAsync();
        var nguoi = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros).Where(u => u.TrangThai == UserStatus.Active).ToListAsync();
        var tenLopDaCo = (await db.LopHocs.AsNoTracking().Select(l => l.Ten).ToListAsync()).Select(BoDau).ToHashSet();
        var tenTrongFile = new HashSet<string>();
        var lam = new List<(DongNhap, TaoLopHocInput)>();
        foreach (var d in dongs)
        {
            var dong = new DongNhap { Dong = d.SoDong, MoTa = O(d, "ten lop") };
            var input = new TaoLopHocInput
            {
                Ten = O(d, "ten lop"), MaLop = O(d, "ma lop"), Phong = O(d, "phong"), LinkHoc = O(d, "link hoc"),
                LinkZalo = O(d, "link nhom zalo"), GhiChu = O(d, "ghi chu"),
            };
            if (input.Ten == "") dong.Loi.Add("Thiếu tên lớp");
            else if (tenLopDaCo.Contains(BoDau(input.Ten))) dong.Loi.Add("Đã có lớp cùng tên trong hệ thống");
            else if (!tenTrongFile.Add(BoDau(input.Ten))) dong.Loi.Add("Trùng tên lớp với một dòng phía trên");

            var tenKhoa = O(d, "khoa hoc");
            // Theo tên khoá; không khớp thì theo mã (cột Mã ở trang Khoá học) nếu đúng một khoá có mã đó.
            var theoTen = khoas.Where(k => BoDau(k.Ten) == BoDau(tenKhoa)).ToList();
            var theoMa = khoas.Where(k => k.Mon is { } m && BoDau(m) == BoDau(tenKhoa)).ToList();
            var khoa = theoTen.Count == 1 ? theoTen[0] : theoTen.Count == 0 && theoMa.Count == 1 ? theoMa[0] : null;
            if (tenKhoa == "") dong.Loi.Add("Thiếu khoá học");
            else if (theoTen.Count > 1 || (theoTen.Count == 0 && theoMa.Count > 1)) dong.Loi.Add($"Có nhiều khoá khớp \"{tenKhoa}\" — ghi đúng tên khoá");
            else if (khoa is null) dong.Loi.Add($"Không có khoá học \"{tenKhoa}\" (tên hoặc mã như ở trang Khoá học)");
            else
            {
                input.KhoaHocId = khoa.Id.ToString();
                if (khoa.KichHoat == false) dong.CanhBao.Add("Khoá này đang ngừng");
            }

            input.GiaoVienId = TimNguoi(dong, O(d, "giao vien"), nguoi, [Roles.GiaoVien], "giáo viên");
            input.TroGiangId = TimNguoi(dong, O(d, "tro giang"), nguoi, [Roles.TroGiang, Roles.GiaoVien], "trợ giảng");
            input.QuanLyId = TimNguoi(dong, O(d, "quan ly"), nguoi, [Roles.QuanLy, Roles.Admin], "quản lý");

            if (O(d, "co so") is { Length: > 0 } cs)
            {
                var coSo = coSos.FirstOrDefault(c => BoDau(c.Ma) == BoDau(cs) || BoDau(c.Ten) == BoDau(cs));
                if (coSo is null) dong.Loi.Add($"Không có cơ sở \"{cs}\" (mã hoặc tên như ở trang Cơ sở)");
                input.CoSoId = coSo?.Id.ToString();
            }
            input.HinhThuc = BoDau(O(d, "hinh thuc")) switch
            {
                "" or "offline" => HinhThuc.Offline, "online" => HinhThuc.Online,
                _ => Loi(dong, "Hình thức phải là Offline hoặc Online"),
            };
            if (O(d, "si so toi da") is { Length: > 0 } ss)
            {
                if (int.TryParse(ss, out var siSo) && siSo is >= 0 and <= 500) input.SiSoToiDa = siSo;
                else dong.Loi.Add("Sĩ số tối đa phải là số nguyên");
            }
            if (!Ngay(Tho(d, "ngay bat dau"), out var bd) || bd is null) dong.Loi.Add("Thiếu hoặc sai ngày bắt đầu (dd/mm/yyyy)");
            if (!Ngay(Tho(d, "ngay ket thuc"), out var kt)) dong.Loi.Add("Ngày kết thúc không đúng dạng dd/mm/yyyy");
            if (bd is not null && kt is not null && kt < bd) dong.Loi.Add("Ngày kết thúc trước ngày bắt đầu");
            input.NgayBatDau = bd;
            input.NgayKetThuc = kt;
            input.Lich = DocLich(dong, O(d, "lich hoc"));

            input.LaHocThu = BoDau(O(d, "lop hoc thu")) switch { "co" or "x" or "1" or "yes" => true, _ => false };
            if (O(d, "so buoi hoc thu") is { Length: > 0 } sbt)
            {
                if (!input.LaHocThu) dong.CanhBao.Add("Có số buổi học thử nhưng không đánh dấu Lớp học thử — bỏ qua số buổi thử");
                else if (int.TryParse(sbt, out var n) && n is >= 1 and <= 20) input.SoBuoiHocThu = n;
                else dong.Loi.Add("Số buổi học thử từ 1 đến 20");
            }
            if (khoa is not null) dong.MoTa += " · " + khoa.Ten;
            DaiToiDa(dong, d, ("ten lop", "Tên lớp", 255), ("ma lop", "Mã lớp", 100), ("phong", "Phòng", 255), ("link hoc", "Link học", 500), ("link nhom zalo", "Link nhóm Zalo", 500));
            kq.Dong.Add(dong);
            if (dong.Loi.Count == 0) lam.Add((dong, input));
        }
        return ChayTung(lam, async input =>
        {
            // Như khi mở lớp bằng tay: không chọn quản lý thì tự giao người đang ít lớp nhất.
            var tuDong = string.IsNullOrEmpty(input.QuanLyId) && await phanBo.ChonQuanLy() is { } ql ? ql : (Guid?)null;
            if (tuDong is { } q) input.QuanLyId = q.ToString();
            var lop = await lopSvc.Tao(input);
            // Lớp đã tạo xong: lỗi ở bước sau (báo quản lý, sinh lịch) chỉ là cảnh báo, không tính dòng là chưa nhập.
            try { if (tuDong is { } nguoiQl && nguoiQl != user.Id) await phanBo.BaoTuDongGiao(nguoiQl, lop.Ten); }
            catch (Exception e) when (e is ApiException or DbUpdateException) { db.ChangeTracker.Clear(); }
            try
            {
                var sl = await lopSvc.SinhLich(lop.Id, new SinhLichInput { XoaBuoiCu = true });
                return $"Đã tạo, sinh {sl.SoBuoiTao} buổi" + (sl.Trung is { Count: > 0 } t ? $" ({t.Count} buổi trùng GV/phòng bị bỏ)" : "");
            }
            catch (Exception e) when (e is ApiException or DbUpdateException)
            {
                db.ChangeTracker.Clear();
                return "Đã tạo lớp nhưng CHƯA sinh được lịch (" + (e is ApiException ? e.Message : "lỗi lưu") + ") — mở lớp và bấm \"Sinh lịch buổi học\"";
            }
        });
    }

    // ───────────────────────── Tiện ích kiểm tra ─────────────────────────

    private static string Loi(DongNhap dong, string loi)
    {
        dong.Loi.Add(loi);
        return "";
    }

    private static string SdtHopLe(DongNhap dong, string s, string ten)
    {
        if (s == "") return "";
        var sdt = Sdt(s);
        if (!SdtRe().IsMatch(sdt)) dong.Loi.Add($"{ten} \"{s}\" không hợp lệ");
        return sdt;
    }

    private static string EmailHopLe(DongNhap dong, string s)
    {
        if (s == "") return "";
        if (!EmailRe().IsMatch(s)) dong.Loi.Add($"Email \"{s}\" không hợp lệ");
        return s;
    }

    /// <summary>Email cũng là tên đăng nhập: không trùng tài khoản khác hay dòng phía trên.</summary>
    private static string EmailMoi(DongNhap dong, string s, HashSet<string> dangDung)
    {
        var e = EmailHopLe(dong, s);
        if (e != "" && dong.Loi.Count == 0 && !dangDung.Add(e.ToLowerInvariant()))
            dong.Loi.Add($"Email {e} đã có tài khoản (trong hệ thống hoặc dòng phía trên)");
        return e;
    }

    /// <summary>Độ dài tối đa như cột CSDL; quá thì báo lỗi ngay ở bước kiểm tra.</summary>
    private static void DaiToiDa(DongNhap dong, DongDoc d, params (string Khoa, string Ten, int Max)[] cot)
    {
        foreach (var (khoa, ten, max) in cot)
            if (O(d, khoa).Length > max) dong.Loi.Add($"{ten} dài quá {max} ký tự");
    }

    /// <summary>Mật khẩu ≥ 6 ký tự; trống thì tự tạo 8 ký tự (hiện lại sau khi nhập và ở cột Tài khoản trang Nhân sự).</summary>
    private static string MatKhauHopLe(DongNhap dong, string s)
    {
        if (s == "")
        {
            const string kyTu = "abcdefghjkmnpqrstuvwxyz23456789";
            return new string(Enumerable.Range(0, 8).Select(_ => kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)]).ToArray());
        }
        if (s.Length < 6) dong.Loi.Add("Mật khẩu phải có ít nhất 6 ký tự");
        return s;
    }

    /// <summary>Tên đăng nhập (SĐT/email) đang dùng, tính cả tài khoản đã xoá mềm (cột unique).</summary>
    private async Task<HashSet<string>> TaiKhoanDangDung() =>
        (await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Select(u => new { u.SoDienThoai, u.Email }).ToListAsync())
        .SelectMany(u => new[] { u.SoDienThoai, u.Email }).Where(x => !string.IsNullOrEmpty(x)).Select(x => x!.ToLowerInvariant()).ToHashSet();

    private static string TaiKhoanMoi(DongNhap dong, string s, HashSet<string> dangDung)
    {
        if (s == "") { dong.Loi.Add("Thiếu SĐT (dùng để đăng nhập)"); return ""; }
        var sdt = Sdt(s);
        if (!SdtRe().IsMatch(sdt)) dong.Loi.Add($"SĐT \"{s}\" không hợp lệ");
        else if (!dangDung.Add(sdt)) dong.Loi.Add($"SĐT {sdt} đã có tài khoản (trong hệ thống hoặc dòng phía trên)");
        return sdt;
    }

    /// <summary>Tìm người theo SĐT/email hoặc họ tên (không phân biệt dấu), trong các vai trò cho phép.</summary>
    private static string? TimNguoi(DongNhap dong, string s, List<NguoiDung> nguoi, string[] vaiTro, string ten)
    {
        if (s == "") return null;
        var hop = nguoi.Where(u => u.VaiTros?.Any(v => vaiTro.Contains(v.Ma)) == true).ToList();
        var sdt = Sdt(s);
        var tim = hop.Where(u => (sdt.Length >= 8 && u.SoDienThoai == sdt) || string.Equals(u.Email, s, StringComparison.OrdinalIgnoreCase)).ToList();
        if (tim.Count == 0) tim = hop.Where(u => BoDau(u.HoTen) == BoDau(s)).ToList();
        if (tim.Count == 1) return tim[0].Id.ToString();
        dong.Loi.Add(tim.Count == 0 ? $"Không tìm thấy {ten} \"{s}\"" : $"Có {tim.Count} {ten} tên \"{s}\" — hãy ghi SĐT thay cho họ tên");
        return null;
    }

    /// <summary>"T3 18:30-20:30; T5 18:30-20:30" (cũng nhận "Thứ 3", "CN", "chủ nhật", dấu "–").</summary>
    private static List<KhungLich>? DocLich(DongNhap dong, string s)
    {
        if (s == "") { dong.Loi.Add("Thiếu lịch học (VD: T3 18:30-20:30; T5 18:30-20:30)"); return null; }
        var ds = new List<KhungLich>();
        foreach (var phan in s.Split([';', '\n', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var m = LichRe().Match(BoDau(phan).Replace('–', '-').Replace('—', '-'));
            if (!m.Success) { dong.Loi.Add($"Lịch \"{phan}\" không đúng dạng (VD: T3 18:30-20:30)"); continue; }
            var thu = m.Groups["cn"].Success ? 7 : int.Parse(m.Groups["t"].Value) - 1;
            if (thu is < 1 or > 7) { dong.Loi.Add($"Thứ trong \"{phan}\" phải là T2..T7 hoặc CN"); continue; }
            var bd = Gio(m.Groups["bd"].Value);
            var kt = Gio(m.Groups["kt"].Value);
            if (bd is null || kt is null || string.CompareOrdinal(kt, bd) <= 0) { dong.Loi.Add($"Giờ trong \"{phan}\" không hợp lệ"); continue; }
            ds.Add(new KhungLich { Thu = thu, GioBatDau = bd, GioKetThuc = kt });
        }
        return ds.Count == 0 ? null : ds;
    }

    private static string? Gio(string s)
    {
        var p = s.Replace('h', ':').Split(':');
        if (!int.TryParse(p[0], out var h) || h is < 0 or > 23) return null;
        var m = p.Length > 1 && p[1] != "" ? int.TryParse(p[1], out var mm) && mm is >= 0 and <= 59 ? mm : -1 : 0;
        return m < 0 ? null : $"{h:D2}:{m:D2}";
    }

    [GeneratedRegex(@"^\+?\d{8,15}$")]
    private static partial Regex SdtRe();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRe();

    [GeneratedRegex(@"^(?:(?:thu|t)\s*(?<t>[2-7])|(?<cn>cn|chu nhat))\s*:?\s*(?<bd>\d{1,2}(?:[:h]\d{0,2})?)\s*-\s*(?<kt>\d{1,2}(?:[:h]\d{0,2})?)$")]
    private static partial Regex LichRe();
}
