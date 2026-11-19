package models

import (
	"time"

	"github.com/google/uuid"
)

// Trạng thái đơn báo nghỉ (SRS FR-PH-06).
const (
	BaoNghiChoDuyet = "cho_duyet"
	BaoNghiDuyet    = "da_duyet"
	BaoNghiTuChoi   = "tu_choi"
)

// DonBaoNghi — phụ huynh báo nghỉ/xin phép cho một buổi học của con.
type DonBaoNghi struct {
	Base
	HocVienID uuid.UUID `gorm:"type:uuid;not null;index" json:"hoc_vien_id"`
	HocVien   *HocVien  `gorm:"foreignKey:HocVienID" json:"hoc_vien,omitempty"`
	BuoiHocID uuid.UUID `gorm:"type:uuid;not null;index" json:"buoi_hoc_id"`
	BuoiHoc   *BuoiHoc  `gorm:"foreignKey:BuoiHocID" json:"buoi_hoc,omitempty"`

	LyDo         string     `gorm:"type:text" json:"ly_do"`
	TrangThai    string     `gorm:"size:20;not null;default:'cho_duyet';index" json:"trang_thai"`
	NguoiGuiID   uuid.UUID  `gorm:"type:uuid;not null" json:"nguoi_gui_id"` // PH gửi
	NguoiDuyetID *uuid.UUID `gorm:"type:uuid" json:"nguoi_duyet_id"`
	NgayDuyet    *time.Time `json:"ngay_duyet"`
}

func (DonBaoNghi) TableName() string { return "don_bao_nghi" }
