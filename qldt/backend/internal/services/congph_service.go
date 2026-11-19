package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var ErrKhongCoQuyenXemHV = errors.New("bạn không có quyền xem thông tin học viên này")

// CongPHService phục vụ cổng phụ huynh & học sinh (SRS mục 5).
// Mọi truy vấn đều giới hạn theo quan hệ: PH chỉ thấy con mình, HS thấy chính mình.
type CongPHService struct {
	db       *gorm.DB
	diemDanh *DiemDanhService
	taiChinh *TaiChinhService
}

func NewCongPHService(db *gorm.DB, dd *DiemDanhService, tc *TaiChinhService) *CongPHService {
	return &CongPHService{db: db, diemDanh: dd, taiChinh: tc}
}

// idsConCuaUser trả về danh sách hoc_vien_id mà user này được phép xem.
func (s *CongPHService) idsConCuaUser(userID uuid.UUID) []uuid.UUID {
	var ids []uuid.UUID
	// Qua phụ huynh.
	s.db.Table("hoc_vien hv").
		Select("hv.id").
		Joins("JOIN hocvien_phuhuynh hp ON hp.hoc_vien_id = hv.id").
		Joins("JOIN phu_huynh ph ON ph.id = hp.phu_huynh_id").
		Where("ph.user_id = ? AND hv.deleted_at IS NULL", userID).
		Scan(&ids)
	// Bản thân học sinh (nếu user là tài khoản học sinh).
	var hv models.HocVien
	if err := s.db.Select("id").First(&hv, "user_id = ?", userID).Error; err == nil {
		ids = append(ids, hv.ID)
	}
	return ids
}

func (s *CongPHService) duocPhepXem(userID, hvID uuid.UUID) bool {
	for _, id := range s.idsConCuaUser(userID) {
		if id == hvID {
			return true
		}
	}
	return false
}

// DanhSachCon trả về hồ sơ các con (hoặc chính học sinh) — FR-PH-01.
func (s *CongPHService) DanhSachCon(userID uuid.UUID) ([]models.HocVien, error) {
	ids := s.idsConCuaUser(userID)
	if len(ids) == 0 {
		return []models.HocVien{}, nil
	}
	var ds []models.HocVien
	err := s.db.Where("id IN ?", ids).Find(&ds).Error
	return ds, err
}

// LichCon trả về các buổi học của 1 con trong khoảng ngày (FR-PH-01).
func (s *CongPHService) LichCon(userID, hvID uuid.UUID, tu, den *time.Time) ([]models.BuoiHoc, error) {
	if !s.duocPhepXem(userID, hvID) {
		return nil, ErrKhongCoQuyenXemHV
	}
	tx := s.db.Model(&models.BuoiHoc{}).
		Joins("JOIN ghi_danh gd ON gd.lop_hoc_id = buoi_hoc.lop_hoc_id").
		Where("gd.hoc_vien_id = ? AND gd.deleted_at IS NULL", hvID).
		Preload("LopHoc.KhoaHoc").Preload("LopHoc.GiaoVien")
	if tu != nil {
		tx = tx.Where("buoi_hoc.ngay_gio >= ?", *tu)
	}
	if den != nil {
		tx = tx.Where("buoi_hoc.ngay_gio <= ?", *den)
	}
	var ds []models.BuoiHoc
	err := tx.Order("buoi_hoc.ngay_gio ASC").Find(&ds).Error
	return ds, err
}

// DiemDanhCon trả về lịch sử điểm danh + chuyên cần của 1 con (FR-PH-02).
func (s *CongPHService) DiemDanhCon(userID, hvID uuid.UUID) ([]models.DiemDanh, *ThongKeChuyenCan, error) {
	if !s.duocPhepXem(userID, hvID) {
		return nil, nil, ErrKhongCoQuyenXemHV
	}
	var ds []models.DiemDanh
	s.db.Preload("BuoiHoc.LopHoc").
		Where("hoc_vien_id = ?", hvID).
		Order("created_at DESC").Find(&ds)
	tk, err := s.diemDanh.ThongKeTheoHocVien(hvID, nil)
	return ds, tk, err
}

// TienDoCon trả về bài tập/nhận xét/điểm/sản phẩm của con (FR-PH-03).
func (s *CongPHService) TienDoCon(userID, hvID uuid.UUID) ([]models.BaiTapDanhGia, error) {
	if !s.duocPhepXem(userID, hvID) {
		return nil, ErrKhongCoQuyenXemHV
	}
	var ds []models.BaiTapDanhGia
	err := s.db.Preload("LopHoc").
		Where("hoc_vien_id = ?", hvID).
		Order("created_at DESC").Find(&ds).Error
	return ds, err
}

// HocPhiCon trả về công nợ học phí của con (FR-PH-04).
func (s *CongPHService) HocPhiCon(userID, hvID uuid.UUID) ([]CongNo, error) {
	if !s.duocPhepXem(userID, hvID) {
		return nil, ErrKhongCoQuyenXemHV
	}
	var gds []models.GhiDanh
	if err := s.db.Preload("HocVien").Preload("LopHoc.KhoaHoc").
		Where("hoc_vien_id = ?", hvID).Find(&gds).Error; err != nil {
		return nil, err
	}
	var out []CongNo
	for _, gd := range gds {
		out = append(out, *s.taiChinh.tinhCongNo(gd))
	}
	return out, nil
}

// BaoNghi tạo đơn báo nghỉ/xin phép cho 1 buổi của con (FR-PH-06).
func (s *CongPHService) BaoNghi(userID, hvID, buoiID uuid.UUID, lyDo string) (*models.DonBaoNghi, error) {
	if !s.duocPhepXem(userID, hvID) {
		return nil, ErrKhongCoQuyenXemHV
	}
	var dem int64
	s.db.Model(&models.BuoiHoc{}).Where("id = ?", buoiID).Count(&dem)
	if dem == 0 {
		return nil, errors.New("buổi học không tồn tại")
	}
	don := models.DonBaoNghi{
		HocVienID:  hvID,
		BuoiHocID:  buoiID,
		LyDo:       lyDo,
		TrangThai:  models.BaoNghiChoDuyet,
		NguoiGuiID: userID,
	}
	if err := s.db.Create(&don).Error; err != nil {
		return nil, err
	}
	return &don, nil
}
