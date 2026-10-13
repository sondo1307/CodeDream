package services

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type PhuHuynhService struct {
	db *gorm.DB
}

func NewPhuHuynhService(db *gorm.DB) *PhuHuynhService {
	return &PhuHuynhService{db: db}
}

// Tao tạo phụ huynh, tùy chọn tạo tài khoản đăng nhập + liên kết con.
func (s *PhuHuynhService) Tao(in dto.TaoPhuHuynhInput) (*models.PhuHuynh, error) {
	ph := models.PhuHuynh{
		HoTen:       in.HoTen,
		SoDienThoai: in.SoDienThoai,
		Email:       in.Email,
		QuanHe:      in.QuanHe,
	}

	err := s.db.Transaction(func(tx *gorm.DB) error {
		// Tùy chọn: tạo tài khoản đăng nhập cho phụ huynh.
		if in.TaoTaiKhoan {
			if in.MatKhau == "" {
				return errors.New("cần mật khẩu để tạo tài khoản phụ huynh")
			}
			var dem int64
			tx.Model(&models.NguoiDung{}).Where("so_dien_thoai = ?", in.SoDienThoai).Count(&dem)
			if dem > 0 {
				return ErrTaiKhoanTonTai
			}
			var vt models.VaiTro
			if err := tx.Where("ma = ?", models.RolePhuHuynh).First(&vt).Error; err != nil {
				return err
			}
			hash, err := utils.HashMatKhau(in.MatKhau)
			if err != nil {
				return err
			}
			user := models.NguoiDung{
				HoTen: in.HoTen, SoDienThoai: in.SoDienThoai, Email: in.Email,
				MatKhau: hash, TrangThai: models.UserStatusActive,
				VaiTros: []models.VaiTro{vt},
			}
			if err := tx.Create(&user).Error; err != nil {
				return err
			}
			ph.UserID = &user.ID
		}

		if err := tx.Create(&ph).Error; err != nil {
			return err
		}

		if len(in.HocVienIDs) > 0 {
			var hvs []models.HocVien
			if err := tx.Where("id IN ?", parseUUIDs(in.HocVienIDs)).Find(&hvs).Error; err != nil {
				return err
			}
			if err := tx.Model(&ph).Association("HocViens").Replace(hvs); err != nil {
				return err
			}
		}
		return nil
	})
	if err != nil {
		return nil, err
	}
	return s.LayTheoID(ph.ID)
}

func (s *PhuHuynhService) LayTheoID(id uuid.UUID) (*models.PhuHuynh, error) {
	var ph models.PhuHuynh
	if err := s.db.Preload("HocViens").First(&ph, "id = ?", id).Error; err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &ph, nil
}

func (s *PhuHuynhService) DanhSach(q dto.LocPhuHuynhQuery) ([]models.PhuHuynh, int64, error) {
	_, kichThuoc, offset := q.Chuan()

	tx := s.db.Model(&models.PhuHuynh{})
	if q.TuKhoa != "" {
		kw := "%" + q.TuKhoa + "%"
		tx = tx.Where("ho_ten ILIKE ? OR so_dien_thoai ILIKE ?", kw, kw)
	}
	var tong int64
	if err := tx.Count(&tong).Error; err != nil {
		return nil, 0, err
	}
	var ds []models.PhuHuynh
	err := tx.Preload("HocViens").Order("created_at DESC").
		Limit(kichThuoc).Offset(offset).Find(&ds).Error
	return ds, tong, err
}

func (s *PhuHuynhService) CapNhat(id uuid.UUID, in dto.CapNhatPhuHuynhInput) (*models.PhuHuynh, error) {
	var ph models.PhuHuynh
	if err := s.db.First(&ph, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.HoTen != nil {
		updates["ho_ten"] = *in.HoTen
	}
	if in.SoDienThoai != nil {
		updates["so_dien_thoai"] = *in.SoDienThoai
	}
	if in.Email != nil {
		updates["email"] = *in.Email
	}
	if in.QuanHe != nil {
		updates["quan_he"] = *in.QuanHe
	}
	if err := s.db.Model(&ph).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

// LienKetCon thêm các học viên vào phụ huynh (FR-HV-02).
func (s *PhuHuynhService) LienKetCon(id uuid.UUID, hocVienIDs []string) (*models.PhuHuynh, error) {
	var ph models.PhuHuynh
	if err := s.db.First(&ph, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	var hvs []models.HocVien
	if err := s.db.Where("id IN ?", parseUUIDs(hocVienIDs)).Find(&hvs).Error; err != nil {
		return nil, err
	}
	if err := s.db.Model(&ph).Association("HocViens").Append(hvs); err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

// HuyLienKetCon gỡ liên kết PH–HV.
func (s *PhuHuynhService) HuyLienKetCon(id uuid.UUID, hocVienIDs []string) (*models.PhuHuynh, error) {
	var ph models.PhuHuynh
	if err := s.db.First(&ph, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	var hvs []models.HocVien
	if err := s.db.Where("id IN ?", parseUUIDs(hocVienIDs)).Find(&hvs).Error; err != nil {
		return nil, err
	}
	if err := s.db.Model(&ph).Association("HocViens").Delete(hvs); err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

func (s *PhuHuynhService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.PhuHuynh{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}
