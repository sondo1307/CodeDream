package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var (
	ErrLopDayToiDa = errors.New("lớp đã đủ sĩ số tối đa")
	ErrDaGhiDanh   = errors.New("học viên đã ghi danh lớp này")
)

type GhiDanhService struct {
	db *gorm.DB
}

func NewGhiDanhService(db *gorm.DB) *GhiDanhService {
	return &GhiDanhService{db: db}
}

// Tao ghi danh học viên vào lớp, kiểm tra sĩ số & trùng (FR-LH-03).
func (s *GhiDanhService) Tao(in dto.GhiDanhInput) (*models.GhiDanh, error) {
	hvID := uuid.MustParse(in.HocVienID)
	lopID := uuid.MustParse(in.LopHocID)

	var lop models.LopHoc
	if err := s.db.First(&lop, "id = ?", lopID).Error; err != nil {
		return nil, errors.New("lớp học không tồn tại")
	}

	var dem int64
	s.db.Model(&models.GhiDanh{}).
		Where("hoc_vien_id = ? AND lop_hoc_id = ?", hvID, lopID).Count(&dem)
	if dem > 0 {
		return nil, ErrDaGhiDanh
	}

	if lop.SiSoToiDa > 0 {
		var siSo int64
		s.db.Model(&models.GhiDanh{}).
			Where("lop_hoc_id = ? AND trang_thai = ?", lopID, models.GhiDanhDangHoc).Count(&siSo)
		if int(siSo) >= lop.SiSoToiDa {
			return nil, ErrLopDayToiDa
		}
	}

	ngay := time.Now()
	if in.NgayGhiDanh != nil {
		ngay = *in.NgayGhiDanh
	}
	gd := models.GhiDanh{
		HocVienID:   hvID,
		LopHocID:    lopID,
		NgayGhiDanh: ngay,
		TrangThai:   models.GhiDanhDangHoc,
		GhiChu:      in.GhiChu,
	}
	if err := s.db.Create(&gd).Error; err != nil {
		return nil, err
	}

	// Học viên đã ghi danh chính thức -> chuyển trạng thái sang đang học.
	s.db.Model(&models.HocVien{}).Where("id = ? AND trang_thai = ?", hvID, models.HVTiemNang).
		Update("trang_thai", models.HVDangHoc)

	return s.LayTheoID(gd.ID)
}

func (s *GhiDanhService) LayTheoID(id uuid.UUID) (*models.GhiDanh, error) {
	var gd models.GhiDanh
	err := s.db.Preload("HocVien").Preload("LopHoc.KhoaHoc").Preload("ThanhToans").
		First(&gd, "id = ?", id).Error
	if err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &gd, nil
}

// DanhSachTheoLop liệt kê học viên trong một lớp.
func (s *GhiDanhService) DanhSachTheoLop(lopID uuid.UUID) ([]models.GhiDanh, error) {
	var ds []models.GhiDanh
	err := s.db.Preload("HocVien").
		Where("lop_hoc_id = ?", lopID).
		Order("created_at ASC").Find(&ds).Error
	return ds, err
}

// ChuyenLop chuyển học viên sang lớp khác (FR-LH-03).
func (s *GhiDanhService) ChuyenLop(id uuid.UUID, lopMoiID uuid.UUID) (*models.GhiDanh, error) {
	var gd models.GhiDanh
	if err := s.db.First(&gd, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	var dem int64
	s.db.Model(&models.LopHoc{}).Where("id = ?", lopMoiID).Count(&dem)
	if dem == 0 {
		return nil, errors.New("lớp mới không tồn tại")
	}
	if err := s.db.Model(&gd).Update("lop_hoc_id", lopMoiID).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

// CapNhatTrangThai đổi trạng thái ghi danh (bảo lưu/nghỉ/hoàn thành) — FR-HV-05.
func (s *GhiDanhService) CapNhatTrangThai(id uuid.UUID, trangThai string) (*models.GhiDanh, error) {
	var gd models.GhiDanh
	if err := s.db.First(&gd, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	if err := s.db.Model(&gd).Update("trang_thai", trangThai).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}
