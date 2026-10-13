package dto

import "time"

// TaoLeadInput — thu lead (FR-CRM-01).
type TaoLeadInput struct {
	Ten         string     `json:"ten" validate:"required"`
	SoDienThoai string     `json:"so_dien_thoai" validate:"required"`
	Email       string     `json:"email" validate:"omitempty,email"`
	Nguon       string     `json:"nguon"`
	QuanTam     string     `json:"quan_tam"`
	GhiChu      string     `json:"ghi_chu"`
	SaleID      string     `json:"sale_id" validate:"omitempty,uuid4"`
	LichGoiKe   *time.Time `json:"lich_goi_ke"`
}

type CapNhatLeadInput struct {
	Ten         *string    `json:"ten"`
	SoDienThoai *string    `json:"so_dien_thoai"`
	Email       *string    `json:"email"`
	Nguon       *string    `json:"nguon"`
	QuanTam     *string    `json:"quan_tam"`
	GhiChu      *string    `json:"ghi_chu"`
	TrangThai   *string    `json:"trang_thai"`
	SaleID      *string    `json:"sale_id"`
	LichGoiKe   *time.Time `json:"lich_goi_ke"`
}

type LocLeadQuery struct {
	TuKhoa    string `query:"tu_khoa"`
	TrangThai string `query:"trang_thai"`
	Nguon     string `query:"nguon"`
	SaleID    string `query:"sale_id"`
	PhanTrang
}

// ChotLeadInput — chốt lead thành học viên (FR-CRM-01).
type ChotLeadInput struct {
	NgaySinh *time.Time `json:"ngay_sinh"`
	Truong   string     `json:"truong"`
	GhiChu   string     `json:"ghi_chu"`
}
