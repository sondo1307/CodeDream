// Lệnh seed: nạp dữ liệu mẫu thực tế để demo giao diện.
//
// Dùng:  go run ./cmd/seed            (xóa sạch dữ liệu nghiệp vụ rồi nạp mới)
//
//	go run ./cmd/seed -giu       (giữ dữ liệu cũ, chỉ thêm — có thể trùng)
//
// Tái sử dụng chính các service đã kiểm thử (sinh lịch, điểm danh, thu phí) nên
// dữ liệu sinh ra nhất quán với nghiệp vụ thật.
package main

import (
	"flag"
	"fmt"
	"log"
	"math/rand"
	"time"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/database"
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var rng = rand.New(rand.NewSource(42)) // cố định seed để dữ liệu tái lập

func main() {
	giu := flag.Bool("giu", false, "giữ dữ liệu cũ, chỉ thêm (mặc định: xóa sạch rồi nạp)")
	flag.Parse()

	cfg := config.Load()
	if err := database.EnsureDatabase(cfg); err != nil {
		log.Fatal(err)
	}
	db, err := database.Connect(cfg)
	if err != nil {
		log.Fatal(err)
	}
	if err := database.Migrate(db); err != nil {
		log.Fatal(err)
	}

	if !*giu {
		log.Println("🧹 Xóa sạch dữ liệu cũ...")
		wipe(db)
	}

	log.Println("🌱 Nạp vai trò + admin...")
	if err := database.Seed(db); err != nil {
		log.Fatal(err)
	}

	s := newSeeder(db, cfg)
	s.chay()

	log.Println("✅ Hoàn tất nạp dữ liệu mẫu!")
	s.inTomTat()
}

// wipe xóa toàn bộ dữ liệu (kể cả bản ghi xóa mềm) bằng TRUNCATE CASCADE.
func wipe(db *gorm.DB) {
	tables := []string{
		"diem_danh", "bai_tap_danh_gia", "thanh_toan", "ghi_danh", "buoi_hoc",
		"don_bao_nghi", "thong_bao", "thiet_bi", "lead",
		"hocvien_phuhuynh", "phu_huynh", "hoc_vien",
		"lop_hoc", "khoa_hoc",
		"nguoidung_vaitro", "nguoi_dung", "vai_tro",
	}
	for _, t := range tables {
		db.Exec(fmt.Sprintf("TRUNCATE TABLE %s RESTART IDENTITY CASCADE", t))
	}
}

type seeder struct {
	db     *gorm.DB
	cfg    *config.Config
	lopSvc *services.LopHocService
	ghiSvc *services.GhiDanhService
	ddSvc  *services.DiemDanhService
	tcSvc  *services.TaiChinhService
	dgSvc  *services.DanhGiaService

	giaoViens []models.NguoiDung
	sales     []models.NguoiDung
	quanLys   []models.NguoiDung
	khoas     []models.KhoaHoc
	lops      []models.LopHoc
	hocViens  []models.HocVien
}

func newSeeder(db *gorm.DB, cfg *config.Config) *seeder {
	tb := services.NewThongBaoService(db)
	return &seeder{
		db:     db,
		cfg:    cfg,
		lopSvc: services.NewLopHocService(db),
		ghiSvc: services.NewGhiDanhService(db),
		ddSvc:  services.NewDiemDanhService(db, tb),
		tcSvc:  services.NewTaiChinhService(db, tb),
		dgSvc:  services.NewDanhGiaService(db, tb),
	}
}

func (s *seeder) chay() {
	s.taoNhanVien()
	s.taoKhoaHoc()
	s.lops = s.taoLopVaSinhLich()
	s.taoHocVienVaPhuHuynh(s.lops)
	s.diemDanhQuaKhu()
	s.taoLead()
	s.taoTaiKhoanTest() // tài khoản test cho từng vai trò (sau khi có lớp + học viên)
}

// ===== Nhân viên =====

func (s *seeder) taoNhanVien() {
	type nv struct {
		hoTen, sdt, vaiTro string
	}
	ds := []nv{
		{"Nguyễn Minh Quản", "0901000001", models.RoleQuanLy},
		{"Trần Thu Sale", "0901000002", models.RoleSale},
		{"Phạm Văn Sơn", "0901000003", models.RoleSale},
		{"Lê Thị Lễ Tân", "0901000004", models.RoleLeTanKeToan},
		{"Cô Nguyễn Thanh Hằng", "0902000001", models.RoleGiaoVien},
		{"Thầy Trần Đức Anh", "0902000002", models.RoleGiaoVien},
		{"Cô Lê Mai Phương", "0902000003", models.RoleGiaoVien},
		{"Thầy Phạm Quốc Bảo", "0902000004", models.RoleGiaoVien},
	}
	for _, x := range ds {
		var vt models.VaiTro
		if err := s.db.Where("ma = ?", x.vaiTro).First(&vt).Error; err != nil {
			continue
		}
		hash, _ := utils.HashMatKhau("123456")
		u := models.NguoiDung{
			HoTen: x.hoTen, SoDienThoai: x.sdt,
			Email:   fmt.Sprintf("%s@codedream.edu.vn", x.sdt),
			MatKhau: hash, TrangThai: models.UserStatusActive,
			VaiTros: []models.VaiTro{vt},
		}
		// Đơn giá: GV 150k–250k/buổi; Sale 300k–500k/lead chốt.
		switch x.vaiTro {
		case models.RoleGiaoVien:
			u.LuongMoiBuoi = float64(150000 + rng.Intn(3)*50000)
		case models.RoleSale:
			u.LuongMoiBuoi = float64(300000 + rng.Intn(3)*100000)
		}
		if err := s.db.Create(&u).Error; err != nil {
			continue
		}
		switch x.vaiTro {
		case models.RoleGiaoVien:
			s.giaoViens = append(s.giaoViens, u)
		case models.RoleSale:
			s.sales = append(s.sales, u)
		case models.RoleQuanLy:
			s.quanLys = append(s.quanLys, u)
		}
	}
	log.Printf("  + %d giáo viên, %d sale + nhân viên khác", len(s.giaoViens), len(s.sales))
}

// ===== Khóa học =====

func (s *seeder) taoKhoaHoc() {
	type kh struct {
		ten, mon, cap string
		soBuoi        int
		hocPhi        float64
	}
	ds := []kh{
		{"Scratch Căn Bản", "Scratch", "Cơ bản", 12, 2400000},
		{"Scratch Nâng Cao", "Scratch", "Nâng cao", 16, 3200000},
		{"Lập Trình Python Cho Trẻ", "Python", "Cơ bản", 16, 3600000},
		{"Python Thuật Toán", "Python", "Nâng cao", 20, 4800000},
		{"Robotics & STEM", "Robotics", "Cơ bản", 12, 3000000},
		{"Thiết Kế Web Cơ Bản", "Web", "Cơ bản", 14, 2800000},
		{"Tư Duy Lập Trình Nhí", "Tư duy", "Vỡ lòng", 8, 1600000},
	}
	for _, x := range ds {
		k := models.KhoaHoc{
			Ten: x.ten, Mon: x.mon, CapDo: x.cap, SoBuoi: x.soBuoi, HocPhi: x.hocPhi,
			MoTa:     fmt.Sprintf("Khóa %s dành cho học viên trình độ %s.", x.ten, x.cap),
			KichHoat: true,
		}
		if err := s.db.Create(&k).Error; err == nil {
			s.khoas = append(s.khoas, k)
		}
	}
	log.Printf("  + %d khóa học", len(s.khoas))
}

// ===== Lớp học + sinh lịch =====

var phongs = []string{"P1", "P2", "P3", "Lab A", "Lab B"}

func (s *seeder) taoLopVaSinhLich() []models.LopHoc {
	if len(s.giaoViens) == 0 || len(s.khoas) == 0 {
		return nil
	}
	var out []models.LopHoc
	soLop := 10
	for i := 0; i < soLop; i++ {
		khoa := s.khoas[i%len(s.khoas)]
		gv := s.giaoViens[i%len(s.giaoViens)]

		// Phần lớn lớp bắt đầu trong quá khứ để có buổi đã học + điểm danh.
		var batDau time.Time
		trangThaiCuoi := models.LopDangHoc
		switch {
		case i < 7: // đang học: bắt đầu 4-9 tuần trước
			batDau = time.Now().AddDate(0, 0, -7*(4+rng.Intn(6)))
		case i < 9: // sắp mở: bắt đầu 1-2 tuần tới
			batDau = time.Now().AddDate(0, 0, 7+rng.Intn(7))
			trangThaiCuoi = models.LopSapMo
		default: // hoàn thành: bắt đầu từ lâu
			batDau = time.Now().AddDate(0, 0, -7*20)
			trangThaiCuoi = models.LopHoanThanh
		}
		batDau = time.Date(batDau.Year(), batDau.Month(), batDau.Day(), 0, 0, 0, 0, time.Local)
		ketThuc := batDau.AddDate(0, 0, 7*((khoa.SoBuoi/2)+2))

		// Lịch: 2 buổi/tuần.
		capThu := [][2]int{{1, 4}, {2, 5}, {3, 6}, {2, 6}, {1, 5}}[i%5]
		gio := []string{"17:30", "18:00", "19:00", "14:00", "09:00"}[i%5]
		gioKt := dongGio(gio, 90)
		lich := []models.KhungLich{
			{Thu: capThu[0], GioBatDau: gio, GioKetThuc: gioKt},
			{Thu: capThu[1], GioBatDau: gio, GioKetThuc: gioKt},
		}

		// ~1/3 lớp học online (có link), còn lại offline (có phòng).
		hinhThuc := models.HinhThucOffline
		phong := phongs[i%len(phongs)]
		linkHoc := ""
		if i%3 == 0 {
			hinhThuc = models.HinhThucOnline
			phong = ""
			linkHoc = fmt.Sprintf("https://meet.google.com/cd-lop-%c", 'a'+rune(i))
		}
		in := dto.TaoLopHocInput{
			KhoaHocID:   khoa.ID.String(),
			Ten:         fmt.Sprintf("%s - Lớp %c", khoa.Mon, 'A'+rune(i)),
			GiaoVienID:  gv.ID.String(),
			HinhThuc:    hinhThuc,
			Phong:       phong,
			LinkHoc:     linkHoc,
			SiSoToiDa:   8 + rng.Intn(6),
			NgayBatDau:  &batDau,
			NgayKetThuc: &ketThuc,
			Lich:        lich,
		}
		lop, err := s.lopSvc.Tao(in)
		if err != nil {
			log.Printf("    ! lỗi tạo lớp: %v", err)
			continue
		}
		// Lớp sắp mở không sinh lịch buổi (chưa bắt đầu học).
		if trangThaiCuoi != models.LopSapMo {
			if _, err := s.lopSvc.SinhLich(lop.ID, dto.SinhLichInput{XoaBuoiCu: true}); err != nil {
				log.Printf("    ! lỗi sinh lịch: %v", err)
			}
		}
		s.db.Model(&models.LopHoc{}).Where("id = ?", lop.ID).Update("trang_thai", trangThaiCuoi)
		lop.TrangThai = trangThaiCuoi // đồng bộ struct trong bộ nhớ
		out = append(out, *lop)
	}

	// Các cụm lớp CỐ TÌNH TRÙNG GIỜ (cùng thứ + giờ, khác phòng + khác GV) để
	// kiểm thử hiển thị lịch chồng giờ dạng cột cạnh nhau.
	out = append(out, s.taoLopTrungGio()...)

	log.Printf("  + %d lớp học (đã sinh lịch buổi học)", len(out))
	return out
}

// taoLopTrungGio tạo các lớp chạy đúng cùng khung giờ để test lịch chồng.
func (s *seeder) taoLopTrungGio() []models.LopHoc {
	if len(s.giaoViens) == 0 || len(s.khoas) == 0 {
		return nil
	}
	bd := time.Now().AddDate(0, 0, -21) // 3 tuần trước để có buổi trong tuần này
	bd = time.Date(bd.Year(), bd.Month(), bd.Day(), 0, 0, 0, 0, time.Local)
	kt := bd.AddDate(0, 0, 7*10)
	phongCum := []string{"P1", "P2", "P3", "Lab A"}

	// Mỗi cụm: 1 thứ + 1 giờ, tạo soLop lớp song song (mỗi lớp 1 GV + 1 phòng riêng).
	cums := []struct {
		thu   int
		gio   string
		soLop int
	}{
		{3, "18:00", len(s.giaoViens)}, // Thứ 4, 18:00 — 4 lớp trùng giờ
		{6, "09:00", 3},                // Thứ 7, 09:00 — 3 lớp trùng giờ
	}

	var out []models.LopHoc
	idx := 0
	for _, c := range cums {
		for k := 0; k < c.soLop && k < len(s.giaoViens); k++ {
			khoa := s.khoas[idx%len(s.khoas)]
			gv := s.giaoViens[k]
			phong := phongCum[k%len(phongCum)]
			in := dto.TaoLopHocInput{
				KhoaHocID:   khoa.ID.String(),
				Ten:         fmt.Sprintf("%s - %s (%s)", khoa.Mon, tenThuNgan(c.thu), phong),
				GiaoVienID:  gv.ID.String(),
				Phong:       phong,
				SiSoToiDa:   10,
				NgayBatDau:  &bd,
				NgayKetThuc: &kt,
				Lich:        []models.KhungLich{{Thu: c.thu, GioBatDau: c.gio, GioKetThuc: dongGio(c.gio, 90)}},
			}
			lop, err := s.lopSvc.Tao(in)
			if err != nil {
				continue
			}
			s.lopSvc.SinhLich(lop.ID, dto.SinhLichInput{XoaBuoiCu: true})
			s.db.Model(&models.LopHoc{}).Where("id = ?", lop.ID).Update("trang_thai", models.LopDangHoc)
			lop.TrangThai = models.LopDangHoc
			out = append(out, *lop)
			idx++
		}
	}
	log.Printf("  + %d lớp trùng giờ (test lịch chồng)", len(out))
	return out
}

func tenThuNgan(thu int) string {
	m := map[int]string{1: "T2", 2: "T3", 3: "T4", 4: "T5", 5: "T6", 6: "T7", 7: "CN"}
	return m[thu]
}

// ===== Học viên + phụ huynh + ghi danh + học phí =====

var ho = []string{"Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Đặng", "Bùi", "Đỗ", "Ngô", "Dương", "Lý"}
var demDm = []string{"Văn", "Thị", "Hữu", "Đức", "Minh", "Gia", "Hải", "Quang", "Thanh", "Ngọc", "Khánh", "Bảo"}
var tenNam = []string{"An", "Bình", "Cường", "Dũng", "Khoa", "Long", "Minh", "Nam", "Phúc", "Quân", "Sơn", "Tuấn", "Việt", "Hiếu", "Đạt"}
var tenNu = []string{"Anh", "Chi", "Dung", "Hà", "Hương", "Lan", "Linh", "Mai", "Ngân", "Như", "Phương", "Quỳnh", "Thảo", "Trang", "Vy"}
var truongs = []string{"TH Lê Lợi", "TH Nguyễn Du", "THCS Trần Phú", "THCS Lê Quý Đôn", "TH Kim Đồng", "THCS Nguyễn Huệ", "TH Hoa Sen"}

func (s *seeder) taoHocVienVaPhuHuynh(lops []models.LopHoc) {
	soHV := 42
	var hocViens []models.HocVien
	phoneSeq := 3000

	for i := 0; i < soHV; i++ {
		nam := rng.Intn(2) == 0
		var ten string
		if nam {
			ten = tenNam[rng.Intn(len(tenNam))]
		} else {
			ten = tenNu[rng.Intn(len(tenNu))]
		}
		hoTen := fmt.Sprintf("%s %s %s", ho[rng.Intn(len(ho))], demDm[rng.Intn(len(demDm))], ten)
		tuoi := 8 + rng.Intn(9)
		ns := time.Now().AddDate(-tuoi, -rng.Intn(12), -rng.Intn(28))

		hv := models.HocVien{
			HoTen: hoTen, NgaySinh: &ns,
			GioiTinh:   map[bool]string{true: "nam", false: "nu"}[nam],
			Truong:     truongs[rng.Intn(len(truongs))],
			Email:      fmt.Sprintf("hocvien%04d@email.com", i+1),
			TaiKhoanOJ: fmt.Sprintf("cd%05d", 10001+i),
			TrangThai:  models.HVTiemNang,
		}
		// Học viên lớn (>=13) có thể có sđt riêng.
		if tuoi >= 13 && rng.Intn(2) == 0 {
			phoneSeq++
			hv.SoDienThoai = fmt.Sprintf("09%08d", phoneSeq)
		}
		if err := s.db.Create(&hv).Error; err != nil {
			continue
		}
		hocViens = append(hocViens, hv)

		// Tạo 1 phụ huynh cho mỗi học viên, ~70% có tài khoản app.
		phoneSeq++
		phPhone := fmt.Sprintf("09%08d", phoneSeq)
		coTK := rng.Intn(10) < 7
		ph := models.PhuHuynh{
			HoTen:       "PH " + hoTen,
			SoDienThoai: phPhone,
			QuanHe:      map[bool]string{true: "bo", false: "me"}[rng.Intn(2) == 0],
		}
		if coTK {
			hash, _ := utils.HashMatKhau("123456")
			var vt models.VaiTro
			s.db.Where("ma = ?", models.RolePhuHuynh).First(&vt)
			u := models.NguoiDung{
				HoTen: ph.HoTen, SoDienThoai: phPhone,
				MatKhau: hash, TrangThai: models.UserStatusActive,
				VaiTros: []models.VaiTro{vt},
			}
			if s.db.Create(&u).Error == nil {
				ph.UserID = &u.ID
			}
		}
		if s.db.Create(&ph).Error == nil {
			s.db.Model(&ph).Association("HocViens").Append(&hv)
		}
	}
	s.hocViens = hocViens
	log.Printf("  + %d học viên + phụ huynh", len(hocViens))

	// Ghi danh học viên vào lớp đang-học / hoàn-thành, kèm thanh toán.
	soGhiDanh := 0
	for _, lop := range lops {
		if lop.TrangThai == models.LopSapMo {
			continue // lớp sắp mở ghi danh ít
		}
		// mỗi lớp 5-8 học viên ngẫu nhiên
		n := 5 + rng.Intn(4)
		perm := rng.Perm(len(hocViens))
		var hocPhi float64
		var kh models.KhoaHoc
		if s.db.First(&kh, "id = ?", lop.KhoaHocID).Error == nil {
			hocPhi = kh.HocPhi
		}
		for j := 0; j < n && j < len(perm); j++ {
			hv := hocViens[perm[j]]
			gd, err := s.ghiSvc.Tao(dto.GhiDanhInput{
				HocVienID: hv.ID.String(), LopHocID: lop.ID.String(),
			})
			if err != nil {
				continue
			}
			soGhiDanh++
			// Thanh toán: 55% đóng đủ, 30% đóng một nửa, 15% chưa đóng.
			r := rng.Intn(100)
			if r < 55 {
				s.tcSvc.GhiNhanThanhToan(dto.GhiNhanThanhToanInput{
					GhiDanhID: gd.ID.String(), SoTien: hocPhi, PhuongThuc: pt(),
				}, uuid.Nil)
			} else if r < 85 {
				s.tcSvc.GhiNhanThanhToan(dto.GhiNhanThanhToanInput{
					GhiDanhID: gd.ID.String(), SoTien: hocPhi / 2, PhuongThuc: pt(),
				}, uuid.Nil)
			}
		}
	}
	log.Printf("  + %d lượt ghi danh (kèm thanh toán/công nợ)", soGhiDanh)
}

// ===== Điểm danh các buổi đã qua + đánh giá =====

func (s *seeder) diemDanhQuaKhu() {
	var buois []models.BuoiHoc
	s.db.Where("ngay_gio < ? AND trang_thai = ?", time.Now(), models.BuoiTheoKeHoach).
		Order("ngay_gio ASC").Find(&buois)

	soBuoiDd := 0
	for _, b := range buois {
		var gds []models.GhiDanh
		s.db.Where("lop_hoc_id = ? AND trang_thai = ?", b.LopHocID, models.GhiDanhDangHoc).Find(&gds)
		if len(gds) == 0 {
			continue
		}
		items := make([]dto.DiemDanhItem, 0, len(gds))
		for _, gd := range gds {
			items = append(items, dto.DiemDanhItem{
				HocVienID: gd.HocVienID.String(),
				TrangThai: trangThaiDiemDanh(),
			})
		}
		_, err := s.ddSvc.DiemDanhBuoi(b.ID, dto.DiemDanhBuoiInput{
			Items:   items,
			NoiDung: noiDungBuoi(),
		})
		if err == nil {
			soBuoiDd++
		}
	}
	log.Printf("  + Điểm danh %d buổi đã qua (tự sinh thông báo vắng cho PH)", soBuoiDd)

	// Đánh giá: mỗi lớp đang học, chấm 1-2 nhận xét cho vài học viên.
	var lops []models.LopHoc
	s.db.Where("trang_thai = ?", models.LopDangHoc).Find(&lops)
	soDg := 0
	for _, lop := range lops {
		var gds []models.GhiDanh
		s.db.Where("lop_hoc_id = ?", lop.ID).Limit(4).Find(&gds)
		for _, gd := range gds {
			diem := 6.0 + rng.Float64()*4 // 6.0 - 10.0
			diem = float64(int(diem*10)) / 10
			s.dgSvc.Tao(dto.TaoDanhGiaInput{
				HocVienID: gd.HocVienID.String(),
				LopHocID:  lop.ID.String(),
				Loai:      models.DGNhanXet,
				TieuDe:    "Nhận xét định kỳ",
				NoiDung:   nhanXet(),
				Diem:      &diem,
			}, uuid.Nil)
			soDg++
		}
	}
	log.Printf("  + %d nhận xét/đánh giá", soDg)
}

// ===== CRM Lead =====

func (s *seeder) taoLead() {
	nguons := []string{models.NguonForm, models.NguonAds, models.NguonThuCong, models.NguonReferral}
	ttPheu := []string{models.LeadMoi, models.LeadMoi, models.LeadDangTuVan, models.LeadDangTuVan, models.LeadHocThu, models.LeadChot, models.LeadMat}
	quanTam := []string{"Scratch", "Python", "Robotics", "Web", "Tư duy lập trình"}
	phoneSeq := 5000
	n := 24
	for i := 0; i < n; i++ {
		phoneSeq++
		nam := rng.Intn(2) == 0
		var ten string
		if nam {
			ten = tenNam[rng.Intn(len(tenNam))]
		} else {
			ten = tenNu[rng.Intn(len(tenNu))]
		}
		lead := models.Lead{
			Ten:         fmt.Sprintf("PH bé %s", ten),
			SoDienThoai: fmt.Sprintf("09%08d", phoneSeq),
			Nguon:       nguons[rng.Intn(len(nguons))],
			TrangThai:   ttPheu[rng.Intn(len(ttPheu))],
			QuanTam:     quanTam[rng.Intn(len(quanTam))],
		}
		if len(s.sales) > 0 {
			sid := s.sales[rng.Intn(len(s.sales))].ID
			lead.SaleID = &sid
		}
		if lead.TrangThai == models.LeadChot {
			nc := time.Now().AddDate(0, 0, -rng.Intn(30))
			lead.NgayChot = &nc
		} else {
			lg := time.Now().AddDate(0, 0, rng.Intn(7))
			lead.LichGoiKe = &lg
		}
		s.db.Create(&lead)
	}
	log.Printf("  + %d lead (CRM)", n)
}

// ===== Tài khoản test cho từng vai trò =====

// taoTaiKhoanTest tạo tài khoản đăng nhập dễ nhớ cho mỗi vai trò, phân công lớp
// cho quản lý/giáo viên test và liên kết con cho phụ huynh test.
func (s *seeder) taoTaiKhoanTest() {
	taoTK := func(hoTen, taiKhoan, vaiTro string) *models.NguoiDung {
		var vt models.VaiTro
		if err := s.db.Where("ma = ?", vaiTro).First(&vt).Error; err != nil {
			return nil
		}
		hash, _ := utils.HashMatKhau("123456")
		u := models.NguoiDung{
			HoTen: hoTen, SoDienThoai: taiKhoan,
			Email:   taiKhoan + "@codedream.edu.vn",
			MatKhau: hash, TrangThai: models.UserStatusActive,
			VaiTros: []models.VaiTro{vt},
		}
		if err := s.db.Create(&u).Error; err != nil {
			return nil
		}
		return &u
	}

	quanly := taoTK("QL Nguyễn Văn An", "quanly", models.RoleQuanLy)
	quanly2 := taoTK("QL Trần Thị Bình", "quanly2", models.RoleQuanLy)
	if sale := taoTK("Sale Trần Thị Thu", "sale", models.RoleSale); sale != nil {
		s.db.Model(&models.NguoiDung{}).Where("id = ?", sale.ID).Update("luong_moi_buoi", 400000)
		// Chốt sẵn 6 lead trong tháng này cho sale test để có dữ liệu lương.
		var leadIDs []uuid.UUID
		s.db.Model(&models.Lead{}).Limit(6).Pluck("id", &leadIDs)
		now := time.Now()
		s.db.Model(&models.Lead{}).Where("id IN ?", leadIDs).
			Updates(map[string]interface{}{"sale_id": sale.ID, "trang_thai": models.LeadChot, "ngay_chot": now})
	}
	taoTK("Lễ tân Lê Thị Hoa", "letan", models.RoleLeTanKeToan)
	giaovien := taoTK("GV Phạm Văn Dạy", "giaovien", models.RoleGiaoVien)
	if giaovien != nil {
		s.db.Model(&models.NguoiDung{}).Where("id = ?", giaovien.ID).Update("luong_moi_buoi", 200000)
	}
	phuhuynh := taoTK("PH Nguyễn Văn Bố", "phuhuynh", models.RolePhuHuynh)

	// Phân công quản lý lớp: chia đều các lớp cho 2 quản lý test (để dễ test scope).
	var managers []models.NguoiDung
	if quanly != nil {
		managers = append(managers, *quanly)
	}
	if quanly2 != nil {
		managers = append(managers, *quanly2)
	}
	if len(managers) > 0 {
		for i, lop := range s.lops {
			m := managers[i%len(managers)]
			s.db.Model(&models.LopHoc{}).Where("id = ?", lop.ID).Update("quan_ly_id", m.ID)
		}
	}

	// Giáo viên test đảm nhiệm 3 lớp đang học đầu tiên.
	if giaovien != nil {
		dem := 0
		for _, lop := range s.lops {
			if lop.TrangThai != models.LopDangHoc {
				continue
			}
			s.db.Model(&models.LopHoc{}).Where("id = ?", lop.ID).Update("giao_vien_id", giaovien.ID)
			if dem++; dem >= 3 {
				break
			}
		}
	}

	// Phụ huynh test liên kết 2 học viên đang học (để cổng PH có dữ liệu).
	if phuhuynh != nil {
		var hvIDs []uuid.UUID
		s.db.Model(&models.GhiDanh{}).Where("trang_thai = ?", models.GhiDanhDangHoc).
			Distinct("hoc_vien_id").Limit(2).Pluck("hoc_vien_id", &hvIDs)
		if len(hvIDs) > 0 {
			ph := models.PhuHuynh{HoTen: "PH Test", SoDienThoai: "0908888888", QuanHe: "bo", UserID: &phuhuynh.ID}
			if s.db.Create(&ph).Error == nil {
				var hvs []models.HocVien
				s.db.Where("id IN ?", hvIDs).Find(&hvs)
				for i := range hvs {
					s.db.Model(&ph).Association("HocViens").Append(&hvs[i])
				}
			}
		}
	}

	log.Printf("  + Tài khoản test: quanly / sale / letan / giaovien / phuhuynh (mật khẩu 123456)")
}

// ===== Helpers =====

func pt() string {
	return []string{models.TTTienMat, models.TTChuyenKhoan, models.TTOnline}[rng.Intn(3)]
}

func trangThaiDiemDanh() string {
	r := rng.Intn(100)
	switch {
	case r < 82:
		return models.DiemDanhCoMat
	case r < 90:
		return models.DiemDanhTre
	case r < 96:
		return models.DiemDanhVang
	default:
		return models.DiemDanhPhep
	}
}

func noiDungBuoi() string {
	ds := []string{
		"Ôn tập kiến thức buổi trước, giới thiệu chủ đề mới.",
		"Thực hành dự án nhỏ theo nhóm.",
		"Học khái niệm vòng lặp và điều kiện.",
		"Làm bài tập trên lớp, chữa lỗi.",
		"Xây dựng game đơn giản.",
	}
	return ds[rng.Intn(len(ds))]
}

func nhanXet() string {
	ds := []string{
		"Tiếp thu tốt, hăng hái phát biểu.",
		"Cần luyện tập thêm ở nhà.",
		"Tư duy logic tốt, sáng tạo.",
		"Tiến bộ rõ rệt so với đầu khóa.",
		"Chăm chỉ nhưng còn rụt rè.",
	}
	return ds[rng.Intn(len(ds))]
}

// dongGio cộng thêm phút vào chuỗi "HH:MM".
func dongGio(hhmm string, phut int) string {
	t, err := time.Parse("15:04", hhmm)
	if err != nil {
		return hhmm
	}
	return t.Add(time.Duration(phut) * time.Minute).Format("15:04")
}

func (s *seeder) inTomTat() {
	var soHV, soLop, soBuoi, soGd, soTT, soLead, soTB int64
	s.db.Model(&models.HocVien{}).Count(&soHV)
	s.db.Model(&models.LopHoc{}).Count(&soLop)
	s.db.Model(&models.BuoiHoc{}).Count(&soBuoi)
	s.db.Model(&models.GhiDanh{}).Count(&soGd)
	s.db.Model(&models.ThanhToan{}).Count(&soTT)
	s.db.Model(&models.Lead{}).Count(&soLead)
	s.db.Model(&models.ThongBao{}).Count(&soTB)

	fmt.Println("\n────────── TÓM TẮT DỮ LIỆU MẪU ──────────")
	fmt.Printf("  Học viên:    %d\n", soHV)
	fmt.Printf("  Lớp học:     %d\n", soLop)
	fmt.Printf("  Buổi học:    %d\n", soBuoi)
	fmt.Printf("  Ghi danh:    %d\n", soGd)
	fmt.Printf("  Thanh toán:  %d\n", soTT)
	fmt.Printf("  Lead (CRM):  %d\n", soLead)
	fmt.Printf("  Thông báo:   %d\n", soTB)
	fmt.Println("──────────────────────────────────────────")
	fmt.Println("  TÀI KHOẢN TEST (mật khẩu 123456, trừ admin):")
	fmt.Println("    admin      / admin123   — Admin / Chủ trung tâm")
	fmt.Println("    quanly     / 123456     — Quản lý lớp #1 (một nửa số lớp)")
	fmt.Println("    quanly2    / 123456     — Quản lý lớp #2 (nửa còn lại)")
	fmt.Println("    sale       / 123456     — Sale / Tư vấn")
	fmt.Println("    letan      / 123456     — Lễ tân / Kế toán")
	fmt.Println("    giaovien   / 123456     — Giáo viên (đảm nhiệm 3 lớp)")
	fmt.Println("    phuhuynh   / 123456     — Phụ huynh (app, không vào web)")
	fmt.Println("──────────────────────────────────────────")
}
