package dto

import "time"

// GhiNhanThanhToanInput — ghi nhận một lần thu học phí (FR-TC-03).
type GhiNhanThanhToanInput struct {
	GhiDanhID  string     `json:"ghi_danh_id" validate:"required,uuid4"`
	SoTien     float64    `json:"so_tien" validate:"required,gt=0"`
	PhuongThuc string     `json:"phuong_thuc" validate:"required"` // tien_mat/chuyen_khoan/online
	Ngay       *time.Time `json:"ngay"`
	MaGiaoDich string     `json:"ma_giao_dich"`
	GhiChu     string     `json:"ghi_chu"`
}

// HoanPhiInput — hoàn/bảo lưu học phí (FR-TC-05).
type HoanPhiInput struct {
	GhiDanhID string  `json:"ghi_danh_id" validate:"required,uuid4"`
	SoTien    float64 `json:"so_tien" validate:"required,gt=0"`
	GhiChu    string  `json:"ghi_chu"`
}
