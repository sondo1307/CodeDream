using CodeDream.Api.Infrastructure;
using CodeDream.Api.Services;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Data;

/// <summary>
/// Nạp dữ liệu mẫu thực tế để demo giao diện. Không có --giu: xóa sạch dữ liệu nghiệp vụ rồi nạp mới.
/// Tái sử dụng chính các service nên dữ liệu sinh ra nhất quán với nghiệp vụ thật;
/// dùng GoRand cùng hạt giống 42 và đúng thứ tự gọi nên dãy ngẫu nhiên giống lệnh seed Go.
/// </summary>
public static class SeedDemo
{
    public static async Task Run(AppDb db, bool giuDuLieu)
    {
        if (!giuDuLieu)
        {
            Console.WriteLine("🧹 Xóa sạch dữ liệu cũ...");
            await Wipe(db);
        }

        Console.WriteLine("🌱 Nạp vai trò + admin...");
        await DbBootstrap.Seed(db);
        db.ChangeTracker.Clear();

        var s = new Seeder(db);
        await s.Chay();

        Console.WriteLine("✅ Hoàn tất nạp dữ liệu mẫu!");
        await s.InTomTat();
    }

    /// <summary>Xóa toàn bộ dữ liệu (kể cả bản ghi xóa mềm) bằng TRUNCATE CASCADE.</summary>
    private static async Task Wipe(AppDb db)
    {
        string[] tables =
        [
            "diem_danh", "bai_tap_danh_gia", "thanh_toan", "ghi_danh", "buoi_hoc",
            "don_bao_nghi", "danh_gia_buoi", "phan_hoi_luong_lich_su", "don_xin_nghi_gv_buoi", "don_xin_nghi_gv", "thong_bao", "thiet_bi", "lead",
            "hocvien_phuhuynh", "phu_huynh", "hoc_vien",
            "lop_hoc", "khoa_hoc",
            "nguoidung_vaitro", "nguoi_dung", "vai_tro",
        ];
        db.ChangeTracker.Clear();
        foreach (var t in tables)
        {
            try
            {
                await db.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE {t} RESTART IDENTITY CASCADE");
            }
            catch (Npgsql.PostgresException)
            {
                // Như Go: bỏ qua lỗi từng bảng.
            }
        }
    }

    private sealed class Seeder
    {
        private readonly GoRand _rng = new(42); // cố định seed để dữ liệu tái lập
        private readonly AppDb _db;
        private readonly LopHocService _lopSvc;
        private readonly GhiDanhService _ghiSvc;
        private readonly DiemDanhService _ddSvc;
        private readonly TaiChinhService _tcSvc;
        private readonly DanhGiaService _dgSvc;

        private readonly List<NguoiDung> _giaoViens = [];
        private readonly List<NguoiDung> _sales = [];
        private readonly List<NguoiDung> _quanLys = [];
        private readonly List<KhoaHoc> _khoas = [];
        private List<LopHoc> _lops = [];
        private List<HocVien> _hocViens = [];

        public Seeder(AppDb db)
        {
            _db = db;
            var tb = new ThongBaoService(db);
            _lopSvc = new LopHocService(db, new AppConfig()); // không tự điền link học online cho dữ liệu mẫu
            _ghiSvc = new GhiDanhService(db);
            _ddSvc = new DiemDanhService(db, tb);
            _tcSvc = new TaiChinhService(db, tb);
            _dgSvc = new DanhGiaService(db, tb);
        }

        public async Task Chay()
        {
            await TaoNhanVien();
            await TaoKhoaHoc();
            _lops = await TaoLopVaSinhLich();
            await TaoHocVienVaPhuHuynh(_lops);
            await DiemDanhQuaKhu();
            await TaoLead();
            await TaoTaiKhoanTest(); // tài khoản test cho từng vai trò (sau khi có lớp + học viên)
        }

        private static string HashMk(string mk) => BCrypt.Net.BCrypt.HashPassword(mk, 10);

        /// <summary>Lưu; lỗi thì dọn change tracker và trả false (Go bỏ qua lỗi Create).</summary>
        private async Task<bool> Luu()
        {
            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                _db.ChangeTracker.Clear();
                return false;
            }
        }

        // ===== Nhân viên =====

        private async Task TaoNhanVien()
        {
            (string HoTen, string Sdt, string VaiTro)[] ds =
            [
                ("Nguyễn Minh Quản", "0901000001", Roles.QuanLy),
                ("Trần Thu Sale", "0901000002", Roles.Sale),
                ("Phạm Văn Sơn", "0901000003", Roles.Sale),
                ("Lê Thị Lễ Tân", "0901000004", Roles.LeTanKeToan),
                ("Cô Nguyễn Thanh Hằng", "0902000001", Roles.GiaoVien),
                ("Thầy Trần Đức Anh", "0902000002", Roles.GiaoVien),
                ("Cô Lê Mai Phương", "0902000003", Roles.GiaoVien),
                ("Thầy Phạm Quốc Bảo", "0902000004", Roles.GiaoVien),
            ];
            foreach (var x in ds)
            {
                var vt = await _db.VaiTros.FirstOrDefaultAsync(v => v.Ma == x.VaiTro);
                if (vt is null) continue;
                var u = new NguoiDung
                {
                    HoTen = x.HoTen, SoDienThoai = x.Sdt, Email = $"{x.Sdt}@codedream.edu.vn",
                    MatKhau = HashMk("123456"), TrangThai = UserStatus.Active, LuongMoiBuoi = 0, VaiTros = [vt],
                };
                // Đơn giá: GV 150k–250k/buổi; Sale 300k–500k/lead chốt.
                if (x.VaiTro == Roles.GiaoVien) u.LuongMoiBuoi = 150000 + _rng.Intn(3) * 50000;
                else if (x.VaiTro == Roles.Sale) u.LuongMoiBuoi = 300000 + _rng.Intn(3) * 100000;
                _db.NguoiDungs.Add(u);
                if (!await Luu()) continue;
                if (x.VaiTro == Roles.GiaoVien) _giaoViens.Add(u);
                else if (x.VaiTro == Roles.Sale) _sales.Add(u);
                else if (x.VaiTro == Roles.QuanLy) _quanLys.Add(u);
            }
            _db.ChangeTracker.Clear();
            Console.WriteLine($"  + {_giaoViens.Count} giáo viên, {_sales.Count} sale + nhân viên khác");
        }

        // ===== Khóa học =====

        private async Task TaoKhoaHoc()
        {
            (string Ten, string Mon, string Cap, int SoBuoi, decimal HocPhi)[] ds =
            [
                ("Scratch Căn Bản", "Scratch", "Cơ bản", 12, 2400000),
                ("Scratch Nâng Cao", "Scratch", "Nâng cao", 16, 3200000),
                ("Lập Trình Python Cho Trẻ", "Python", "Cơ bản", 16, 3600000),
                ("Python Thuật Toán", "Python", "Nâng cao", 20, 4800000),
                ("Robotics & STEM", "Robotics", "Cơ bản", 12, 3000000),
                ("Thiết Kế Web Cơ Bản", "Web", "Cơ bản", 14, 2800000),
                ("Tư Duy Lập Trình Nhí", "Tư duy", "Vỡ lòng", 8, 1600000),
            ];
            foreach (var x in ds)
            {
                var k = new KhoaHoc
                {
                    Ten = x.Ten, Mon = x.Mon, CapDo = x.Cap, SoBuoi = x.SoBuoi, HocPhi = x.HocPhi,
                    MoTa = $"Khóa {x.Ten} dành cho học viên trình độ {x.Cap}.", KichHoat = true,
                };
                _db.KhoaHocs.Add(k);
                if (await Luu()) _khoas.Add(k);
            }
            _db.ChangeTracker.Clear();
            Console.WriteLine($"  + {_khoas.Count} khóa học");
        }

        // ===== Lớp học + sinh lịch =====

        private static readonly string[] Phongs = ["P1", "P2", "P3", "Lab A", "Lab B"];

        /// <summary>time.Time.AddDate: chuẩn hóa tràn ngày như Go (31/1 + 1 tháng = 3/3), khác AddMonths của .NET.</summary>
        private static DateTimeOffset AddDate(DateTimeOffset t, int nam, int thang, int ngay)
        {
            var v = t.ToOffset(Vn.Offset);
            var d = new DateTime(v.Year + nam, 1, 1).AddMonths(v.Month - 1 + thang).AddDays(v.Day - 1 + ngay).Add(v.TimeOfDay);
            return new DateTimeOffset(d, Vn.Offset);
        }

        private async Task<List<LopHoc>> TaoLopVaSinhLich()
        {
            var ketQua = new List<LopHoc>();
            if (_giaoViens.Count == 0 || _khoas.Count == 0) return [];
            const int soLop = 10;
            for (var i = 0; i < soLop; i++)
            {
                var khoa = _khoas[i % _khoas.Count];
                var gv = _giaoViens[i % _giaoViens.Count];

                // Phần lớn lớp bắt đầu trong quá khứ để có buổi đã học + điểm danh.
                DateTimeOffset batDau;
                var trangThaiCuoi = LopStatus.DangHoc;
                if (i < 7) // đang học: bắt đầu 4-9 tuần trước
                {
                    batDau = AddDate(Vn.Now, 0, 0, -7 * (4 + _rng.Intn(6)));
                }
                else if (i < 9) // sắp mở: bắt đầu 1-2 tuần tới
                {
                    batDau = AddDate(Vn.Now, 0, 0, 7 + _rng.Intn(7));
                    trangThaiCuoi = LopStatus.SapMo;
                }
                else // hoàn thành: bắt đầu từ lâu
                {
                    batDau = AddDate(Vn.Now, 0, 0, -7 * 20);
                    trangThaiCuoi = LopStatus.HoanThanh;
                }
                batDau = Vn.DauNgay(batDau);
                var ketThuc = AddDate(batDau, 0, 0, 7 * (khoa.SoBuoi / 2 + 2));

                // Lịch: 2 buổi/tuần.
                int[][] capThuDs = [[1, 4], [2, 5], [3, 6], [2, 6], [1, 5]];
                var capThu = capThuDs[i % 5];
                var gio = new[] { "17:30", "18:00", "19:00", "14:00", "09:00" }[i % 5];
                var gioKt = DongGio(gio, 90);
                List<KhungLich> lich =
                [
                    new() { Thu = capThu[0], GioBatDau = gio, GioKetThuc = gioKt },
                    new() { Thu = capThu[1], GioBatDau = gio, GioKetThuc = gioKt },
                ];

                // ~1/3 lớp học online (có link), còn lại offline (có phòng).
                var hinhThuc = HinhThuc.Offline;
                var phong = Phongs[i % Phongs.Length];
                var linkHoc = "";
                if (i % 3 == 0)
                {
                    hinhThuc = HinhThuc.Online;
                    phong = "";
                    linkHoc = $"https://meet.google.com/cd-lop-{(char)('a' + i)}";
                }
                var input = new TaoLopHocInput
                {
                    KhoaHocId = khoa.Id.ToString(),
                    Ten = $"{khoa.Mon} - Lớp {(char)('A' + i)}",
                    GiaoVienId = gv.Id.ToString(),
                    HinhThuc = hinhThuc,
                    Phong = phong,
                    LinkHoc = linkHoc,
                    SiSoToiDa = 8 + _rng.Intn(6),
                    NgayBatDau = batDau,
                    NgayKetThuc = ketThuc,
                    Lich = lich,
                };
                LopHoc lop;
                try
                {
                    lop = await _lopSvc.Tao(input);
                }
                catch (Exception e) when (e is ApiException or DbUpdateException)
                {
                    _db.ChangeTracker.Clear();
                    Console.WriteLine($"    ! lỗi tạo lớp: {e.Message}");
                    continue;
                }
                // Lớp sắp mở không sinh lịch buổi (chưa bắt đầu học).
                if (trangThaiCuoi != LopStatus.SapMo)
                {
                    try
                    {
                        await _lopSvc.SinhLich(lop.Id, new SinhLichInput { XoaBuoiCu = true });
                    }
                    catch (Exception e) when (e is ApiException or DbUpdateException)
                    {
                        _db.ChangeTracker.Clear();
                        Console.WriteLine($"    ! lỗi sinh lịch: {e.Message}");
                    }
                }
                await DatTrangThaiLop(lop.Id, trangThaiCuoi);
                lop.TrangThai = trangThaiCuoi; // đồng bộ object trong bộ nhớ
                ketQua.Add(lop);
                _db.ChangeTracker.Clear();
            }

            // Các cụm lớp CỐ TÌNH TRÙNG GIỜ (cùng thứ + giờ, khác phòng + khác GV) để
            // kiểm thử hiển thị lịch chồng giờ dạng cột cạnh nhau.
            ketQua.AddRange(await TaoLopTrungGio());

            Console.WriteLine($"  + {ketQua.Count} lớp học (đã sinh lịch buổi học)");
            return ketQua;
        }

        private Task DatTrangThaiLop(Guid id, string trangThai)
        {
            var now = Vn.Now;
            return _db.LopHocs.Where(x => x.Id == id).ExecuteUpdateAsync(s => s
                .SetProperty(x => x.TrangThai, trangThai)
                .SetProperty(x => x.UpdatedAt, now));
        }

        /// <summary>Tạo các lớp chạy đúng cùng khung giờ để test lịch chồng.</summary>
        private async Task<List<LopHoc>> TaoLopTrungGio()
        {
            var ketQua = new List<LopHoc>();
            if (_giaoViens.Count == 0 || _khoas.Count == 0) return ketQua;
            var bd = Vn.DauNgay(AddDate(Vn.Now, 0, 0, -21)); // 3 tuần trước để có buổi trong tuần này
            var kt = AddDate(bd, 0, 0, 7 * 10);
            string[] phongCum = ["P1", "P2", "P3", "Lab A"];

            // Mỗi cụm: 1 thứ + 1 giờ, tạo soLop lớp song song (mỗi lớp 1 GV + 1 phòng riêng).
            (int Thu, string Gio, int SoLop)[] cums =
            [
                (3, "18:00", _giaoViens.Count), // Thứ 4, 18:00 — 4 lớp trùng giờ
                (6, "09:00", 3),                // Thứ 7, 09:00 — 3 lớp trùng giờ
            ];

            var idx = 0;
            foreach (var c in cums)
            {
                for (var k = 0; k < c.SoLop && k < _giaoViens.Count; k++)
                {
                    var khoa = _khoas[idx % _khoas.Count];
                    var gv = _giaoViens[k];
                    var phong = phongCum[k % phongCum.Length];
                    var input = new TaoLopHocInput
                    {
                        KhoaHocId = khoa.Id.ToString(),
                        Ten = $"{khoa.Mon} - {TenThuNgan(c.Thu)} ({phong})",
                        GiaoVienId = gv.Id.ToString(),
                        Phong = phong,
                        SiSoToiDa = 10,
                        NgayBatDau = bd,
                        NgayKetThuc = kt,
                        Lich = [new KhungLich { Thu = c.Thu, GioBatDau = c.Gio, GioKetThuc = DongGio(c.Gio, 90) }],
                    };
                    LopHoc lop;
                    try
                    {
                        lop = await _lopSvc.Tao(input);
                    }
                    catch (Exception e) when (e is ApiException or DbUpdateException)
                    {
                        _db.ChangeTracker.Clear();
                        continue;
                    }
                    try
                    {
                        await _lopSvc.SinhLich(lop.Id, new SinhLichInput { XoaBuoiCu = true });
                    }
                    catch (Exception e) when (e is ApiException or DbUpdateException)
                    {
                        _db.ChangeTracker.Clear();
                    }
                    await DatTrangThaiLop(lop.Id, LopStatus.DangHoc);
                    lop.TrangThai = LopStatus.DangHoc;
                    ketQua.Add(lop);
                    idx++;
                    _db.ChangeTracker.Clear();
                }
            }
            Console.WriteLine($"  + {ketQua.Count} lớp trùng giờ (test lịch chồng)");
            return ketQua;
        }

        private static string TenThuNgan(int thu) => thu switch
        {
            1 => "T2", 2 => "T3", 3 => "T4", 4 => "T5", 5 => "T6", 6 => "T7", 7 => "CN", _ => "",
        };

        // ===== Học viên + phụ huynh + ghi danh + học phí =====

        private static readonly string[] Ho = ["Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Đặng", "Bùi", "Đỗ", "Ngô", "Dương", "Lý"];
        private static readonly string[] DemDm = ["Văn", "Thị", "Hữu", "Đức", "Minh", "Gia", "Hải", "Quang", "Thanh", "Ngọc", "Khánh", "Bảo"];
        private static readonly string[] TenNam = ["An", "Bình", "Cường", "Dũng", "Khoa", "Long", "Minh", "Nam", "Phúc", "Quân", "Sơn", "Tuấn", "Việt", "Hiếu", "Đạt"];
        private static readonly string[] TenNu = ["Anh", "Chi", "Dung", "Hà", "Hương", "Lan", "Linh", "Mai", "Ngân", "Như", "Phương", "Quỳnh", "Thảo", "Trang", "Vy"];
        private static readonly string[] Truongs = ["TH Lê Lợi", "TH Nguyễn Du", "THCS Trần Phú", "THCS Lê Quý Đôn", "TH Kim Đồng", "THCS Nguyễn Huệ", "TH Hoa Sen"];

        private async Task TaoHocVienVaPhuHuynh(List<LopHoc> lops)
        {
            const int soHv = 42;
            var hocViens = new List<HocVien>();
            var phoneSeq = 3000;

            for (var i = 0; i < soHv; i++)
            {
                var nam = _rng.Intn(2) == 0;
                var ten = nam ? TenNam[_rng.Intn(TenNam.Length)] : TenNu[_rng.Intn(TenNu.Length)];
                var ho = Ho[_rng.Intn(Ho.Length)];
                var dem = DemDm[_rng.Intn(DemDm.Length)];
                var hoTen = $"{ho} {dem} {ten}";
                var tuoi = 8 + _rng.Intn(9);
                var thangTru = _rng.Intn(12);
                var ngayTru = _rng.Intn(28);
                var ns = AddDate(Vn.Now, -tuoi, -thangTru, -ngayTru);

                var hv = new HocVien
                {
                    HoTen = hoTen, NgaySinh = ns, GioiTinh = nam ? "nam" : "nu",
                    Truong = Truongs[_rng.Intn(Truongs.Length)],
                    SoDienThoai = "", GhiChu = "",
                    Email = $"hocvien{i + 1:D4}@email.com",
                    TrangThai = HocVienStatus.DangHoc,
                };
                // Học viên lớn (>=13) có thể có sđt riêng.
                if (tuoi >= 13 && _rng.Intn(2) == 0)
                {
                    phoneSeq++;
                    hv.SoDienThoai = $"09{phoneSeq:D8}";
                }
                _db.HocViens.Add(hv);
                if (!await Luu()) continue;
                hocViens.Add(hv);

                // Tạo 1 phụ huynh cho mỗi học viên, ~70% có tài khoản app.
                phoneSeq++;
                var phPhone = $"09{phoneSeq:D8}";
                var coTk = _rng.Intn(10) < 7;
                var ph = new PhuHuynh
                {
                    HoTen = "PH " + hoTen, SoDienThoai = phPhone, Email = "",
                    QuanHe = _rng.Intn(2) == 0 ? "bo" : "me",
                };
                if (coTk)
                {
                    var vt = await _db.VaiTros.FirstAsync(v => v.Ma == Roles.PhuHuynh);
                    var u = new NguoiDung
                    {
                        HoTen = ph.HoTen, SoDienThoai = phPhone, Email = "", MatKhau = HashMk("123456"),
                        TrangThai = UserStatus.Active, LuongMoiBuoi = 0, VaiTros = [vt],
                    };
                    _db.NguoiDungs.Add(u);
                    if (await Luu()) ph.UserId = u.Id;
                }
                _db.Attach(hv);
                ph.HocViens = [hv];
                _db.PhuHuynhs.Add(ph);
                await Luu();
                _db.ChangeTracker.Clear();
            }
            _hocViens = hocViens;
            Console.WriteLine($"  + {hocViens.Count} học viên + phụ huynh");

            // Ghi danh học viên vào lớp đang-học / hoàn-thành, kèm thanh toán.
            var soGhiDanh = 0;
            foreach (var lop in lops)
            {
                if (lop.TrangThai == LopStatus.SapMo) continue; // lớp sắp mở ghi danh ít
                // mỗi lớp 5-8 học viên ngẫu nhiên
                var n = 5 + _rng.Intn(4);
                var perm = _rng.Perm(hocViens.Count);
                var kh = await _db.KhoaHocs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == lop.KhoaHocId);
                var hocPhi = kh?.HocPhi ?? 0;
                for (var j = 0; j < n && j < perm.Length; j++)
                {
                    var hv = hocViens[perm[j]];
                    GhiDanh gd;
                    try
                    {
                        gd = await _ghiSvc.Tao(new GhiDanhInput { HocVienId = hv.Id.ToString(), LopHocId = lop.Id.ToString() });
                    }
                    catch (Exception e) when (e is ApiException or DbUpdateException)
                    {
                        _db.ChangeTracker.Clear();
                        continue;
                    }
                    soGhiDanh++;
                    // Thanh toán: 55% đóng đủ, 30% đóng một nửa, 15% chưa đóng.
                    var r = _rng.Intn(100);
                    if (r < 85)
                    {
                        var soTien = r < 55 ? hocPhi : hocPhi / 2;
                        await ThuPhi(gd.Id, soTien, Pt());
                    }
                    _db.ChangeTracker.Clear();
                }
            }
            Console.WriteLine($"  + {soGhiDanh} lượt ghi danh (kèm thanh toán/công nợ)");
        }

        private async Task ThuPhi(Guid gdId, decimal soTien, string phuongThuc)
        {
            try
            {
                await _tcSvc.GhiNhanThanhToan(new GhiNhanThanhToanInput
                {
                    GhiDanhId = gdId.ToString(), SoTien = soTien, PhuongThuc = phuongThuc,
                }, Guid.Empty);
            }
            catch (ApiException)
            {
                // Như Go: bỏ qua lỗi thu phí mẫu.
            }
        }

        // ===== Điểm danh các buổi đã qua + đánh giá =====

        private async Task DiemDanhQuaKhu()
        {
            var now = Vn.Now;
            var buois = await _db.BuoiHocs.AsNoTracking()
                .Where(x => x.NgayGio < now && x.TrangThai == BuoiStatus.TheoKeHoach)
                .OrderBy(x => x.NgayGio).ToListAsync();

            var soBuoiDd = 0;
            foreach (var b in buois)
            {
                var gds = await _db.GhiDanhs.AsNoTracking()
                    .Where(x => x.LopHocId == b.LopHocId && x.TrangThai == GhiDanhStatus.DangHoc).ToListAsync();
                if (gds.Count == 0) continue;
                var items = new List<DiemDanhItem>(gds.Count);
                foreach (var gd in gds)
                    items.Add(new DiemDanhItem { HocVienId = gd.HocVienId.ToString(), TrangThai = TrangThaiDiemDanh() });
                try
                {
                    await _ddSvc.DiemDanhBuoi(null, b.Id, new DiemDanhBuoiInput { Items = items, NoiDung = NoiDungBuoi() });
                    soBuoiDd++;
                }
                catch (Exception e) when (e is ApiException or DbUpdateException)
                {
                    // Như Go: buổi lỗi thì không tính.
                }
                _db.ChangeTracker.Clear();
            }
            Console.WriteLine($"  + Điểm danh {soBuoiDd} buổi đã qua (tự sinh thông báo vắng cho PH)");

            // Đánh giá: mỗi lớp đang học, chấm 1-2 nhận xét cho vài học viên.
            var lops = await _db.LopHocs.AsNoTracking().Where(x => x.TrangThai == LopStatus.DangHoc).ToListAsync();
            var soDg = 0;
            foreach (var lop in lops)
            {
                var gds = await _db.GhiDanhs.AsNoTracking().Where(x => x.LopHocId == lop.Id).Take(4).ToListAsync();
                foreach (var gd in gds)
                {
                    var diem = 6.0 + _rng.Float64() * 4; // 6.0 - 10.0
                    diem = (int)(diem * 10) / 10.0;
                    try
                    {
                        await _dgSvc.Tao(new TaoDanhGiaInput
                        {
                            HocVienId = gd.HocVienId.ToString(),
                            LopHocId = lop.Id.ToString(),
                            Loai = LoaiDanhGia.NhanXet,
                            TieuDe = "Nhận xét định kỳ",
                            NoiDung = NhanXet(),
                            Diem = (decimal)diem,
                        }, new NguoiDung { Id = Guid.Empty, VaiTros = [new VaiTro { Ma = Roles.Admin }] });
                    }
                    catch (ApiException)
                    {
                        // Như Go: bỏ qua lỗi, vẫn đếm.
                    }
                    soDg++;
                }
                _db.ChangeTracker.Clear();
            }
            Console.WriteLine($"  + {soDg} nhận xét/đánh giá");
        }

        // ===== CRM Lead =====

        private async Task TaoLead()
        {
            string[] nguons = [NguonLead.Form, NguonLead.Ads, NguonLead.ThuCong, NguonLead.Referral];
            string[] ttPheu = [LeadStatus.Moi, LeadStatus.Moi, LeadStatus.DangTuVan, LeadStatus.DangTuVan, LeadStatus.HocThu, LeadStatus.Chot, LeadStatus.Mat];
            string[] quanTam = ["Scratch", "Python", "Robotics", "Web", "Tư duy lập trình"];
            var phoneSeq = 5000;
            const int n = 24;
            for (var i = 0; i < n; i++)
            {
                phoneSeq++;
                var nam = _rng.Intn(2) == 0;
                var ten = nam ? TenNam[_rng.Intn(TenNam.Length)] : TenNu[_rng.Intn(TenNu.Length)];
                var lead = new Lead
                {
                    Ten = $"PH bé {ten}",
                    SoDienThoai = $"09{phoneSeq:D8}",
                    Email = "", GhiChu = "",
                    Nguon = nguons[_rng.Intn(nguons.Length)],
                    TrangThai = ttPheu[_rng.Intn(ttPheu.Length)],
                    QuanTam = quanTam[_rng.Intn(quanTam.Length)],
                };
                if (_sales.Count > 0) lead.SaleId = _sales[_rng.Intn(_sales.Count)].Id;
                if (lead.TrangThai == LeadStatus.Chot) lead.NgayChot = AddDate(Vn.Now, 0, 0, -_rng.Intn(30));
                else lead.LichGoiKe = AddDate(Vn.Now, 0, 0, _rng.Intn(7));
                _db.Leads.Add(lead);
                await Luu();
            }
            _db.ChangeTracker.Clear();
            Console.WriteLine($"  + {n} lead (CRM)");
        }

        // ===== Tài khoản test cho từng vai trò =====

        private async Task<NguoiDung?> TaoTk(string hoTen, string taiKhoan, string vaiTro)
        {
            var vt = await _db.VaiTros.FirstOrDefaultAsync(v => v.Ma == vaiTro);
            if (vt is null) return null;
            var u = new NguoiDung
            {
                HoTen = hoTen, SoDienThoai = taiKhoan, Email = taiKhoan + "@codedream.edu.vn",
                MatKhau = HashMk("123456"), TrangThai = UserStatus.Active, LuongMoiBuoi = 0, VaiTros = [vt],
            };
            _db.NguoiDungs.Add(u);
            return await Luu() ? u : null;
        }

        private Task DatDonGia(Guid id, decimal donGia)
        {
            var now = Vn.Now;
            return _db.NguoiDungs.Where(x => x.Id == id).ExecuteUpdateAsync(s => s
                .SetProperty(x => x.LuongMoiBuoi, (decimal?)donGia)
                .SetProperty(x => x.UpdatedAt, now));
        }

        /// <summary>Tài khoản dễ nhớ cho mỗi vai trò, phân công lớp cho QL/GV test, liên kết con cho PH test.</summary>
        private async Task TaoTaiKhoanTest()
        {
            var quanly = await TaoTk("QL Nguyễn Văn An", "quanly", Roles.QuanLy);
            var quanly2 = await TaoTk("QL Trần Thị Bình", "quanly2", Roles.QuanLy);
            var sale = await TaoTk("Sale Trần Thị Thu", "sale", Roles.Sale);
            if (sale is not null)
            {
                await DatDonGia(sale.Id, 400000);
                // Chốt sẵn 6 lead trong tháng này cho sale test để có dữ liệu lương.
                var leadIds = await _db.Leads.AsNoTracking().Take(6).Select(x => x.Id).ToListAsync();
                var now = Vn.Now;
                await _db.Leads.Where(x => leadIds.Contains(x.Id)).ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.SaleId, (Guid?)sale.Id)
                    .SetProperty(x => x.TrangThai, LeadStatus.Chot)
                    .SetProperty(x => x.NgayChot, (DateTimeOffset?)now)
                    .SetProperty(x => x.UpdatedAt, now));
            }
            await TaoTk("Lễ tân Lê Thị Hoa", "letan", Roles.LeTanKeToan);
            var giaovien = await TaoTk("GV Phạm Văn Dạy", "giaovien", Roles.GiaoVien);
            if (giaovien is not null) await DatDonGia(giaovien.Id, 200000);
            var phuhuynh = await TaoTk("PH Nguyễn Văn Bố", "phuhuynh", Roles.PhuHuynh);

            // Phân công quản lý lớp: chia đều các lớp cho 2 quản lý test (để dễ test scope).
            var managers = new List<NguoiDung>();
            if (quanly is not null) managers.Add(quanly);
            if (quanly2 is not null) managers.Add(quanly2);
            if (managers.Count > 0)
            {
                for (var i = 0; i < _lops.Count; i++)
                {
                    var (lopId, mId, t) = (_lops[i].Id, managers[i % managers.Count].Id, Vn.Now);
                    await _db.LopHocs.Where(x => x.Id == lopId).ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.QuanLyId, (Guid?)mId)
                        .SetProperty(x => x.UpdatedAt, t));
                }
            }

            // Giáo viên test đảm nhiệm 3 lớp đang học đầu tiên.
            if (giaovien is not null)
            {
                var dem = 0;
                foreach (var lop in _lops)
                {
                    if (lop.TrangThai != LopStatus.DangHoc) continue;
                    var (lopId, gvId, t) = (lop.Id, giaovien.Id, Vn.Now);
                    await _db.LopHocs.Where(x => x.Id == lopId).ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.GiaoVienId, (Guid?)gvId)
                        .SetProperty(x => x.UpdatedAt, t));
                    if (++dem >= 3) break;
                }
            }

            // Phụ huynh test liên kết 2 học viên đang học (để cổng PH có dữ liệu).
            if (phuhuynh is not null)
            {
                var hvIds = await _db.GhiDanhs.AsNoTracking().Where(x => x.TrangThai == GhiDanhStatus.DangHoc)
                    .Select(x => x.HocVienId).Distinct().Take(2).ToListAsync();
                if (hvIds.Count > 0)
                {
                    var hvs = await _db.HocViens.Where(x => hvIds.Contains(x.Id)).ToListAsync();
                    _db.PhuHuynhs.Add(new PhuHuynh
                    {
                        HoTen = "PH Test", SoDienThoai = "0908888888", Email = "", QuanHe = "bo",
                        UserId = phuhuynh.Id, HocViens = hvs,
                    });
                    await Luu();
                }
            }
            _db.ChangeTracker.Clear();

            Console.WriteLine("  + Tài khoản test: quanly / sale / letan / giaovien / phuhuynh (mật khẩu 123456)");
        }

        // ===== Helpers =====

        private string Pt() => new[] { PhuongThucTT.TienMat, PhuongThucTT.ChuyenKhoan, PhuongThucTT.Online }[_rng.Intn(3)];

        private string TrangThaiDiemDanh()
        {
            var r = _rng.Intn(100);
            return r switch
            {
                < 82 => DiemDanhStatus.CoMat,
                < 90 => DiemDanhStatus.Tre,
                < 96 => DiemDanhStatus.Vang,
                _ => DiemDanhStatus.CoPhep,
            };
        }

        private string NoiDungBuoi()
        {
            string[] ds =
            [
                "Ôn tập kiến thức buổi trước, giới thiệu chủ đề mới.",
                "Thực hành dự án nhỏ theo nhóm.",
                "Học khái niệm vòng lặp và điều kiện.",
                "Làm bài tập trên lớp, chữa lỗi.",
                "Xây dựng game đơn giản.",
            ];
            return ds[_rng.Intn(ds.Length)];
        }

        private string NhanXet()
        {
            string[] ds =
            [
                "Tiếp thu tốt, hăng hái phát biểu.",
                "Cần luyện tập thêm ở nhà.",
                "Tư duy logic tốt, sáng tạo.",
                "Tiến bộ rõ rệt so với đầu khóa.",
                "Chăm chỉ nhưng còn rụt rè.",
            ];
            return ds[_rng.Intn(ds.Length)];
        }

        /// <summary>Cộng thêm phút vào chuỗi "HH:MM".</summary>
        private static string DongGio(string hhmm, int phut) =>
            TimeOnly.TryParseExact(hhmm, "HH:mm", out var t) ? t.AddMinutes(phut).ToString("HH:mm") : hhmm;

        public async Task InTomTat()
        {
            var soHv = await _db.HocViens.LongCountAsync();
            var soLop = await _db.LopHocs.LongCountAsync();
            var soBuoi = await _db.BuoiHocs.LongCountAsync();
            var soGd = await _db.GhiDanhs.LongCountAsync();
            var soTt = await _db.ThanhToans.LongCountAsync();
            var soLead = await _db.Leads.LongCountAsync();
            var soTb = await _db.ThongBaos.LongCountAsync();

            Console.WriteLine("\n────────── TÓM TẮT DỮ LIỆU MẪU ──────────");
            Console.WriteLine($"  Học viên:    {soHv}");
            Console.WriteLine($"  Lớp học:     {soLop}");
            Console.WriteLine($"  Buổi học:    {soBuoi}");
            Console.WriteLine($"  Ghi danh:    {soGd}");
            Console.WriteLine($"  Thanh toán:  {soTt}");
            Console.WriteLine($"  Lead (CRM):  {soLead}");
            Console.WriteLine($"  Thông báo:   {soTb}");
            Console.WriteLine("──────────────────────────────────────────");
            Console.WriteLine("  TÀI KHOẢN TEST (mật khẩu 123456, trừ admin):");
            Console.WriteLine("    admin      / admin123   — Admin / Chủ trung tâm");
            Console.WriteLine("    quanly     / 123456     — Quản lý lớp #1 (một nửa số lớp)");
            Console.WriteLine("    quanly2    / 123456     — Quản lý lớp #2 (nửa còn lại)");
            Console.WriteLine("    sale       / 123456     — Sale / Tư vấn");
            Console.WriteLine("    letan      / 123456     — Lễ tân / Kế toán");
            Console.WriteLine("    giaovien   / 123456     — Giáo viên (đảm nhiệm 3 lớp)");
            Console.WriteLine("    phuhuynh   / 123456     — Phụ huynh (app, không vào web)");
            Console.WriteLine("──────────────────────────────────────────");
        }
    }
}
