package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type CRMService struct {
	db *gorm.DB
}

func NewCRMService(db *gorm.DB) *CRMService {
	return &CRMService{db: db}
}

func (s *CRMService) Tao(in dto.TaoLeadInput) (*models.Lead, error) {
	lead := models.Lead{
		Ten: in.Ten, SoDienThoai: in.SoDienThoai, Email: in.Email,
		Nguon: in.Nguon, QuanTam: in.QuanTam, GhiChu: in.GhiChu,
		TrangThai: models.LeadMoi, LichGoiKe: in.LichGoiKe,
	}
	if in.Nguon == "" {
		lead.Nguon = models.NguonThuCong
	}
	if in.SaleID != "" {
		sid := uuid.MustParse(in.SaleID)
		lead.SaleID = &sid
	}
	if err := s.db.Create(&lead).Error; err != nil {
		return nil, err
	}
	return &lead, nil
}

func (s *CRMService) LayTheoID(id uuid.UUID) (*models.Lead, error) {
	var lead models.Lead
	if err := s.db.Preload("Sale").First(&lead, "id = ?", id).Error; err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &lead, nil
}

func (s *CRMService) DanhSach(q dto.LocLeadQuery) ([]models.Lead, int64, error) {
	_, kichThuoc, offset := q.Chuan()
	tx := s.db.Model(&models.Lead{})
	if q.TuKhoa != "" {
		kw := "%" + q.TuKhoa + "%"
		tx = tx.Where("ten ILIKE ? OR so_dien_thoai ILIKE ?", kw, kw)
	}
	if q.TrangThai != "" {
		tx = tx.Where("trang_thai = ?", q.TrangThai)
	}
	if q.Nguon != "" {
		tx = tx.Where("nguon = ?", q.Nguon)
	}
	if q.SaleID != "" {
		tx = tx.Where("sale_id = ?", q.SaleID)
	}
	var tong int64
	if err := tx.Count(&tong).Error; err != nil {
		return nil, 0, err
	}
	var ds []models.Lead
	err := tx.Preload("Sale").Order("created_at DESC").Limit(kichThuoc).Offset(offset).Find(&ds).Error
	return ds, tong, err
}

func (s *CRMService) CapNhat(id uuid.UUID, in dto.CapNhatLeadInput) (*models.Lead, error) {
	var lead models.Lead
	if err := s.db.First(&lead, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.Ten != nil {
		updates["ten"] = *in.Ten
	}
	if in.SoDienThoai != nil {
		updates["so_dien_thoai"] = *in.SoDienThoai
	}
	if in.Email != nil {
		updates["email"] = *in.Email
	}
	if in.Nguon != nil {
		updates["nguon"] = *in.Nguon
	}
	if in.QuanTam != nil {
		updates["quan_tam"] = *in.QuanTam
	}
	if in.GhiChu != nil {
		updates["ghi_chu"] = *in.GhiChu
	}
	if in.TrangThai != nil {
		updates["trang_thai"] = *in.TrangThai
	}
	if in.LichGoiKe != nil {
		updates["lich_goi_ke"] = *in.LichGoiKe
	}
	if in.SaleID != nil {
		if *in.SaleID == "" {
			updates["sale_id"] = nil
		} else {
			sid, err := uuid.Parse(*in.SaleID)
			if err != nil {
				return nil, errors.New("sale_id không hợp lệ")
			}
			updates["sale_id"] = sid
		}
	}
	if err := s.db.Model(&lead).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

func (s *CRMService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.Lead{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}

// Chot chuyển lead thành hồ sơ học viên (FR-CRM-01, FR-CRM-04).
func (s *CRMService) Chot(id uuid.UUID, in dto.ChotLeadInput) (*models.HocVien, error) {
	var lead models.Lead
	if err := s.db.First(&lead, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	var hv models.HocVien
	err := s.db.Transaction(func(tx *gorm.DB) error {
		hv = models.HocVien{
			HoTen:       lead.Ten,
			SoDienThoai: lead.SoDienThoai,
			NgaySinh:    in.NgaySinh,
			Truong:      in.Truong,
			GhiChu:      in.GhiChu,
			TrangThai:   models.HVTiemNang,
		}
		if err := tx.Create(&hv).Error; err != nil {
			return err
		}
		now := time.Now()
		return tx.Model(&lead).Updates(map[string]interface{}{
			"trang_thai": models.LeadChot, "ngay_chot": now,
		}).Error
	})
	if err != nil {
		return nil, err
	}
	return &hv, nil
}

// PhanLoaiPheu — thống kê phễu chuyển đổi (FR-CRM-04).
type PhanLoaiPheu struct {
	TrangThai string `json:"trang_thai"`
	SoLuong   int64  `json:"so_luong"`
}

type ThongKePheu struct {
	Pheu          []PhanLoaiPheu `json:"pheu"`
	Tong          int64          `json:"tong"`
	DaChot        int64          `json:"da_chot"`
	TyLeChuyenDoi float64        `json:"ty_le_chuyen_doi"` // %
}

func (s *CRMService) ThongKePheu() (*ThongKePheu, error) {
	var rows []PhanLoaiPheu
	if err := s.db.Model(&models.Lead{}).
		Select("trang_thai, COUNT(*) as so_luong").
		Group("trang_thai").Scan(&rows).Error; err != nil {
		return nil, err
	}
	tk := &ThongKePheu{Pheu: rows}
	for _, r := range rows {
		tk.Tong += r.SoLuong
		if r.TrangThai == models.LeadChot {
			tk.DaChot = r.SoLuong
		}
	}
	if tk.Tong > 0 {
		tk.TyLeChuyenDoi = float64(tk.DaChot) / float64(tk.Tong) * 100
	}
	return tk, nil
}
