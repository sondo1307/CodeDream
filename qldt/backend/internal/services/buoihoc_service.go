package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type BuoiHocService struct {
	db *gorm.DB
}

func NewBuoiHocService(db *gorm.DB) *BuoiHocService {
	return &BuoiHocService{db: db}
}

// LichQuery — lọc lịch tổng theo GV / quản lý lớp / phòng / lớp / khoảng ngày (FR-LH-04).
type LichQuery struct {
	LopHocID   string
	GiaoVienID string
	QuanLyID   string
	Phong      string
	Tu         *time.Time
	Den        *time.Time
}

// DanhSach trả về các buổi học theo bộ lọc, kèm lớp & khóa.
func (s *BuoiHocService) DanhSach(q LichQuery) ([]models.BuoiHoc, error) {
	tx := s.db.Model(&models.BuoiHoc{}).
		Joins("JOIN lop_hoc lh ON lh.id = buoi_hoc.lop_hoc_id").
		Preload("LopHoc.KhoaHoc").Preload("LopHoc.GiaoVien").Preload("LopHoc.QuanLy").Preload("GiaoVienThay")

	if q.LopHocID != "" {
		tx = tx.Where("buoi_hoc.lop_hoc_id = ?", q.LopHocID)
	}
	if q.GiaoVienID != "" {
		tx = tx.Where("lh.giao_vien_id = ?", q.GiaoVienID)
	}
	if q.QuanLyID != "" {
		tx = tx.Where("lh.quan_ly_id = ?", q.QuanLyID)
	}
	if q.Phong != "" {
		tx = tx.Where("buoi_hoc.phong = ?", q.Phong)
	}
	if q.Tu != nil {
		tx = tx.Where("buoi_hoc.ngay_gio >= ?", *q.Tu)
	}
	if q.Den != nil {
		tx = tx.Where("buoi_hoc.ngay_gio <= ?", *q.Den)
	}
	var ds []models.BuoiHoc
	err := tx.Order("buoi_hoc.ngay_gio ASC").Find(&ds).Error
	return ds, err
}

func (s *BuoiHocService) LayTheoID(id uuid.UUID) (*models.BuoiHoc, error) {
	var b models.BuoiHoc
	err := s.db.Preload("LopHoc.KhoaHoc").Preload("LopHoc.GiaoVien").
		Preload("GiaoVienThay").Preload("DiemDanhs.HocVien").
		First(&b, "id = ?", id).Error
	if err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &b, nil
}

// CapNhat đổi lịch / nội dung / trạng thái một buổi (FR-DD-02, FR-LH-05).
func (s *BuoiHocService) CapNhat(id uuid.UUID, in dto.DoiLichBuoiInput) (*models.BuoiHoc, error) {
	var b models.BuoiHoc
	if err := s.db.First(&b, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.NgayGio != nil {
		updates["ngay_gio"] = *in.NgayGio
	}
	if in.Phong != nil {
		updates["phong"] = *in.Phong
	}
	if in.TrangThai != nil {
		updates["trang_thai"] = *in.TrangThai
	}
	if in.NoiDung != nil {
		updates["noi_dung"] = *in.NoiDung
	}
	if in.GiaoVienThayID != nil {
		if *in.GiaoVienThayID == "" {
			updates["giao_vien_thay_id"] = nil
		} else {
			gv, err := uuid.Parse(*in.GiaoVienThayID)
			if err != nil {
				return nil, errors.New("giao_vien_thay_id không hợp lệ")
			}
			updates["giao_vien_thay_id"] = gv
		}
	}
	if err := s.db.Model(&b).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

// TaoBuoiBu tạo một buổi dạy bù cho lớp (FR-LH-05).
func (s *BuoiHocService) TaoBuoiBu(lopID uuid.UUID, ngayGio time.Time, phong string, buChoID *uuid.UUID) (*models.BuoiHoc, error) {
	var dem int64
	s.db.Model(&models.LopHoc{}).Where("id = ?", lopID).Count(&dem)
	if dem == 0 {
		return nil, errors.New("lớp học không tồn tại")
	}
	b := models.BuoiHoc{
		LopHocID:    lopID,
		NgayGio:     ngayGio,
		ThoiLuong:   90,
		Phong:       phong,
		TrangThai:   models.BuoiDayBu,
		BuoiBuChoID: buChoID,
	}
	if err := s.db.Create(&b).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(b.ID)
}
