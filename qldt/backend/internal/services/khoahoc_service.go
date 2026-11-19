package services

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type KhoaHocService struct {
	db *gorm.DB
}

func NewKhoaHocService(db *gorm.DB) *KhoaHocService {
	return &KhoaHocService{db: db}
}

func (s *KhoaHocService) Tao(in dto.TaoKhoaHocInput) (*models.KhoaHoc, error) {
	kh := models.KhoaHoc{
		Ten: in.Ten, Mon: in.Mon, CapDo: in.CapDo,
		SoBuoi: in.SoBuoi, HocPhi: in.HocPhi, MoTa: in.MoTa, KichHoat: true,
	}
	if err := s.db.Create(&kh).Error; err != nil {
		return nil, err
	}
	return &kh, nil
}

func (s *KhoaHocService) LayTheoID(id uuid.UUID) (*models.KhoaHoc, error) {
	var kh models.KhoaHoc
	if err := s.db.Preload("LopHocs").First(&kh, "id = ?", id).Error; err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &kh, nil
}

func (s *KhoaHocService) DanhSach(tuKhoa string, p dto.PhanTrang) ([]models.KhoaHoc, int64, error) {
	_, kichThuoc, offset := p.Chuan()
	tx := s.db.Model(&models.KhoaHoc{})
	if tuKhoa != "" {
		kw := "%" + tuKhoa + "%"
		tx = tx.Where("ten ILIKE ? OR mon ILIKE ?", kw, kw)
	}
	var tong int64
	if err := tx.Count(&tong).Error; err != nil {
		return nil, 0, err
	}
	var ds []models.KhoaHoc
	err := tx.Order("created_at DESC").Limit(kichThuoc).Offset(offset).Find(&ds).Error
	return ds, tong, err
}

func (s *KhoaHocService) CapNhat(id uuid.UUID, in dto.CapNhatKhoaHocInput) (*models.KhoaHoc, error) {
	var kh models.KhoaHoc
	if err := s.db.First(&kh, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.Ten != nil {
		updates["ten"] = *in.Ten
	}
	if in.Mon != nil {
		updates["mon"] = *in.Mon
	}
	if in.CapDo != nil {
		updates["cap_do"] = *in.CapDo
	}
	if in.SoBuoi != nil {
		updates["so_buoi"] = *in.SoBuoi
	}
	if in.HocPhi != nil {
		updates["hoc_phi"] = *in.HocPhi
	}
	if in.MoTa != nil {
		updates["mo_ta"] = *in.MoTa
	}
	if in.KichHoat != nil {
		updates["kich_hoat"] = *in.KichHoat
	}
	if err := s.db.Model(&kh).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

func (s *KhoaHocService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.KhoaHoc{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}
