package services

import (
	"errors"
	"fmt"
	"sort"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

// Múi giờ Việt Nam cho việc sinh lịch.
var vnLoc = func() *time.Location {
	loc, err := time.LoadLocation("Asia/Ho_Chi_Minh")
	if err != nil {
		return time.FixedZone("ICT", 7*3600)
	}
	return loc
}()

type LopHocService struct {
	db *gorm.DB
}

func NewLopHocService(db *gorm.DB) *LopHocService {
	return &LopHocService{db: db}
}

func (s *LopHocService) Tao(in dto.TaoLopHocInput) (*models.LopHoc, error) {
	hinhThuc := in.HinhThuc
	if hinhThuc != models.HinhThucOnline {
		hinhThuc = models.HinhThucOffline
	}
	lop := models.LopHoc{
		KhoaHocID:   uuid.MustParse(in.KhoaHocID),
		Ten:         in.Ten,
		HinhThuc:    hinhThuc,
		Phong:       in.Phong,
		LinkHoc:     in.LinkHoc,
		SiSoToiDa:   in.SiSoToiDa,
		NgayBatDau:  in.NgayBatDau,
		NgayKetThuc: in.NgayKetThuc,
		TrangThai:   models.LopSapMo,
		Lich:        models.LichLopList(in.Lich),
	}
	if in.GiaoVienID != "" {
		gv := uuid.MustParse(in.GiaoVienID)
		lop.GiaoVienID = &gv
	}
	if in.QuanLyID != "" {
		ql := uuid.MustParse(in.QuanLyID)
		lop.QuanLyID = &ql
	}
	// Kiểm tra khóa tồn tại.
	var dem int64
	s.db.Model(&models.KhoaHoc{}).Where("id = ?", lop.KhoaHocID).Count(&dem)
	if dem == 0 {
		return nil, errors.New("khóa học không tồn tại")
	}
	if err := s.db.Create(&lop).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(lop.ID)
}

func (s *LopHocService) LayTheoID(id uuid.UUID) (*models.LopHoc, error) {
	var lop models.LopHoc
	err := s.db.
		Preload("KhoaHoc").
		Preload("GiaoVien").
		Preload("QuanLy").
		First(&lop, "id = ?", id).Error
	if err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &lop, nil
}

func (s *LopHocService) DanhSach(q dto.LocLopHocQuery) ([]models.LopHoc, int64, error) {
	_, kichThuoc, offset := q.Chuan()
	tx := s.db.Model(&models.LopHoc{})
	if q.TuKhoa != "" {
		tx = tx.Where("ten ILIKE ?", "%"+q.TuKhoa+"%")
	}
	if q.KhoaHocID != "" {
		tx = tx.Where("khoa_hoc_id = ?", q.KhoaHocID)
	}
	if q.GiaoVienID != "" {
		tx = tx.Where("giao_vien_id = ?", q.GiaoVienID)
	}
	if q.QuanLyID != "" {
		tx = tx.Where("quan_ly_id = ?", q.QuanLyID)
	}
	if q.TrangThai != "" {
		tx = tx.Where("trang_thai = ?", q.TrangThai)
	}
	var tong int64
	if err := tx.Count(&tong).Error; err != nil {
		return nil, 0, err
	}
	var ds []models.LopHoc
	err := tx.Preload("KhoaHoc").Preload("GiaoVien").Preload("QuanLy").
		Order("created_at DESC").Limit(kichThuoc).Offset(offset).Find(&ds).Error
	return ds, tong, err
}

func (s *LopHocService) CapNhat(id uuid.UUID, in dto.CapNhatLopHocInput) (*models.LopHoc, error) {
	var lop models.LopHoc
	if err := s.db.First(&lop, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.Ten != nil {
		updates["ten"] = *in.Ten
	}
	if in.GiaoVienID != nil {
		if *in.GiaoVienID == "" {
			updates["giao_vien_id"] = nil
		} else {
			gv, err := uuid.Parse(*in.GiaoVienID)
			if err != nil {
				return nil, errors.New("giao_vien_id không hợp lệ")
			}
			updates["giao_vien_id"] = gv
		}
	}
	if in.QuanLyID != nil {
		if *in.QuanLyID == "" {
			updates["quan_ly_id"] = nil
		} else {
			ql, err := uuid.Parse(*in.QuanLyID)
			if err != nil {
				return nil, errors.New("quan_ly_id không hợp lệ")
			}
			updates["quan_ly_id"] = ql
		}
	}
	if in.HinhThuc != nil {
		updates["hinh_thuc"] = *in.HinhThuc
	}
	if in.Phong != nil {
		updates["phong"] = *in.Phong
	}
	if in.LinkHoc != nil {
		updates["link_hoc"] = *in.LinkHoc
	}
	if in.SiSoToiDa != nil {
		updates["si_so_toi_da"] = *in.SiSoToiDa
	}
	if in.NgayBatDau != nil {
		updates["ngay_bat_dau"] = *in.NgayBatDau
	}
	if in.NgayKetThuc != nil {
		updates["ngay_ket_thuc"] = *in.NgayKetThuc
	}
	if in.TrangThai != nil {
		updates["trang_thai"] = *in.TrangThai
	}
	if in.Lich != nil {
		updates["lich"] = models.LichLopList(in.Lich)
	}
	if err := s.db.Model(&lop).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

func (s *LopHocService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.LopHoc{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}

// KetQuaSinhLich — kết quả sinh lịch: số buổi tạo + các buổi bị bỏ do trùng.
type KetQuaSinhLich struct {
	SoBuoiTao int              `json:"so_buoi_tao"`
	Trung     []XungDotLich    `json:"trung"`
	Buois     []models.BuoiHoc `json:"buois"`
}

type XungDotLich struct {
	NgayGio  time.Time `json:"ngay_gio"`
	LyDo     string    `json:"ly_do"` // "trùng phòng X" / "trùng GV"
	LopTrung string    `json:"lop_trung"`
}

// SinhLich sinh các buổi học theo lịch lặp theo tuần, tránh trùng GV/phòng
// (FR-LH-02). Buổi trùng sẽ bị bỏ qua và báo lại trong kết quả.
func (s *LopHocService) SinhLich(lopID uuid.UUID, in dto.SinhLichInput) (*KetQuaSinhLich, error) {
	lop, err := s.LayTheoID(lopID)
	if err != nil {
		return nil, err
	}
	if lop.NgayBatDau == nil {
		return nil, errors.New("lớp chưa có ngày bắt đầu")
	}
	if len(lop.Lich) == 0 {
		return nil, errors.New("lớp chưa có lịch lặp theo tuần")
	}

	soBuoiMuc := 0
	if lop.KhoaHoc != nil {
		soBuoiMuc = lop.KhoaHoc.SoBuoi
	}

	// Giới hạn ngày: dùng ngày kết thúc, hoặc +1 năm làm chặn an toàn.
	gioiHan := lop.NgayBatDau.AddDate(1, 0, 0)
	if lop.NgayKetThuc != nil {
		gioiHan = *lop.NgayKetThuc
	}

	// Sinh danh sách buổi dự kiến.
	candidates := sinhCandidate(lop, soBuoiMuc, gioiHan)
	if len(candidates) == 0 {
		return &KetQuaSinhLich{}, nil
	}

	// Lấy khoảng ngày để truy vấn các buổi hiện có (phục vụ chống trùng).
	minT, maxT := candidates[0].NgayGio, candidates[len(candidates)-1].NgayGio
	existing := s.layBuoiChongTrung(lopID, minT, maxT.Add(24*time.Hour))

	kq := &KetQuaSinhLich{}
	var taoDS []models.BuoiHoc
	for _, cand := range candidates {
		if xung := kiemTraTrung(cand, lop, existing); xung != nil {
			kq.Trung = append(kq.Trung, *xung)
			continue
		}
		taoDS = append(taoDS, cand)
		// Thêm vào existing để các buổi trong cùng đợt sinh cũng không tự đè nhau.
		existing = append(existing, buoiGon{
			NgayGio: cand.NgayGio, ThoiLuong: cand.ThoiLuong,
			Phong: cand.Phong, GiaoVienID: lop.GiaoVienID, TenLop: lop.Ten,
		})
	}

	err = s.db.Transaction(func(tx *gorm.DB) error {
		if in.XoaBuoiCu {
			if err := tx.Where("lop_hoc_id = ? AND trang_thai = ?", lopID, models.BuoiTheoKeHoach).
				Delete(&models.BuoiHoc{}).Error; err != nil {
				return err
			}
		}
		if len(taoDS) > 0 {
			if err := tx.Create(&taoDS).Error; err != nil {
				return err
			}
		}
		// Cập nhật trạng thái lớp sang đang học nếu còn "sắp mở".
		tx.Model(&models.LopHoc{}).Where("id = ? AND trang_thai = ?", lopID, models.LopSapMo).
			Update("trang_thai", models.LopDangHoc)
		return nil
	})
	if err != nil {
		return nil, err
	}

	kq.SoBuoiTao = len(taoDS)
	kq.Buois = taoDS
	return kq, nil
}

// sinhCandidate duyệt từng ngày từ NgayBatDau, tạo buổi cho mỗi khung lịch khớp thứ.
func sinhCandidate(lop *models.LopHoc, soBuoiMuc int, gioiHan time.Time) []models.BuoiHoc {
	// Sắp khung theo thứ rồi giờ để sinh có thứ tự.
	khung := append(models.LichLopList{}, lop.Lich...)
	sort.Slice(khung, func(i, j int) bool {
		if khung[i].Thu != khung[j].Thu {
			return khung[i].Thu < khung[j].Thu
		}
		return khung[i].GioBatDau < khung[j].GioBatDau
	})

	start := time.Date(lop.NgayBatDau.Year(), lop.NgayBatDau.Month(), lop.NgayBatDau.Day(), 0, 0, 0, 0, vnLoc)
	var out []models.BuoiHoc
	for d := start; !d.After(gioiHan); d = d.AddDate(0, 0, 1) {
		for _, k := range khung {
			if !khopThu(d.Weekday(), k.Thu) {
				continue
			}
			gioBD, phutBD, ok1 := tachGio(k.GioBatDau)
			gioKT, phutKT, ok2 := tachGio(k.GioKetThuc)
			if !ok1 {
				continue
			}
			ngayGio := time.Date(d.Year(), d.Month(), d.Day(), gioBD, phutBD, 0, 0, vnLoc)
			thoiLuong := 90
			if ok2 {
				end := time.Date(d.Year(), d.Month(), d.Day(), gioKT, phutKT, 0, 0, vnLoc)
				if m := int(end.Sub(ngayGio).Minutes()); m > 0 {
					thoiLuong = m
				}
			}
			out = append(out, models.BuoiHoc{
				LopHocID:  lop.ID,
				NgayGio:   ngayGio,
				ThoiLuong: thoiLuong,
				Phong:     lop.Phong,
				TrangThai: models.BuoiTheoKeHoach,
			})
			if soBuoiMuc > 0 && len(out) >= soBuoiMuc {
				return out
			}
		}
	}
	return out
}

// khopThu so khớp time.Weekday (CN=0..T7=6) với quy ước SRS (1=T2..7=CN).
func khopThu(wd time.Weekday, thu int) bool {
	return int(wd) == thu%7
}

func tachGio(s string) (gio, phut int, ok bool) {
	var h, m int
	if _, err := fmt.Sscanf(s, "%d:%d", &h, &m); err != nil {
		return 0, 0, false
	}
	if h < 0 || h > 23 || m < 0 || m > 59 {
		return 0, 0, false
	}
	return h, m, true
}

// buoiGon — bản gọn của buổi học để kiểm tra trùng (phòng/GV).
type buoiGon struct {
	NgayGio    time.Time
	ThoiLuong  int
	Phong      string
	GiaoVienID *uuid.UUID
	TenLop     string
}

func (s *LopHocService) layBuoiChongTrung(lopID uuid.UUID, tu, den time.Time) []buoiGon {
	var rows []buoiGon
	s.db.Table("buoi_hoc bh").
		Select("bh.ngay_gio, bh.thoi_luong, bh.phong, lh.giao_vien_id, lh.ten as ten_lop").
		Joins("JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id").
		Where("bh.deleted_at IS NULL AND bh.trang_thai <> ?", models.BuoiHuy).
		Where("bh.lop_hoc_id <> ?", lopID).
		Where("bh.ngay_gio BETWEEN ? AND ?", tu, den).
		Scan(&rows)
	return rows
}

// kiemTraTrung trả về xung đột nếu buổi dự kiến trùng phòng hoặc trùng GV.
func kiemTraTrung(cand models.BuoiHoc, lop *models.LopHoc, existing []buoiGon) *XungDotLich {
	candEnd := cand.NgayGio.Add(time.Duration(cand.ThoiLuong) * time.Minute)
	for _, e := range existing {
		eEnd := e.NgayGio.Add(time.Duration(e.ThoiLuong) * time.Minute)
		if !trungKhoang(cand.NgayGio, candEnd, e.NgayGio, eEnd) {
			continue
		}
		// Trùng phòng (nếu lớp có chỉ định phòng).
		if lop.Phong != "" && e.Phong == lop.Phong {
			return &XungDotLich{NgayGio: cand.NgayGio, LyDo: "trùng phòng " + lop.Phong, LopTrung: e.TenLop}
		}
		// Trùng giáo viên.
		if lop.GiaoVienID != nil && e.GiaoVienID != nil && *lop.GiaoVienID == *e.GiaoVienID {
			return &XungDotLich{NgayGio: cand.NgayGio, LyDo: "trùng giáo viên", LopTrung: e.TenLop}
		}
	}
	return nil
}

func trungKhoang(a1, a2, b1, b2 time.Time) bool {
	return a1.Before(b2) && b1.Before(a2)
}
