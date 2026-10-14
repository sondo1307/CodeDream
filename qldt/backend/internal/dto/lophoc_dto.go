package dto

import (
	"time"

	"github.com/codedream/qldt-backend/internal/models"
)

// --- Khóa học (FR-LH-01, FR-TC-01) ---

type TaoKhoaHocInput struct {
	Ten    string  `json:"ten" validate:"required"`
	Mon    string  `json:"mon"`
	CapDo  string  `json:"cap_do"`
	SoBuoi int     `json:"so_buoi" validate:"min=0"`
	HocPhi float64 `json:"hoc_phi" validate:"min=0"`
	MoTa   string  `json:"mo_ta"`
}

type CapNhatKhoaHocInput struct {
	Ten      *string  `json:"ten"`
	Mon      *string  `json:"mon"`
	CapDo    *string  `json:"cap_do"`
	SoBuoi   *int     `json:"so_buoi"`
	HocPhi   *float64 `json:"hoc_phi"`
	MoTa     *string  `json:"mo_ta"`
	KichHoat *bool    `json:"kich_hoat"`
}

// --- Lớp học (FR-LH-01..05) ---

type TaoLopHocInput struct {
	KhoaHocID   string             `json:"khoa_hoc_id" validate:"required,uuid4"`
	Ten         string             `json:"ten" validate:"required"`
	GiaoVienID  string             `json:"giao_vien_id" validate:"omitempty,uuid4"`
	QuanLyID    string             `json:"quan_ly_id" validate:"omitempty,uuid4"`
	HinhThuc    string             `json:"hinh_thuc"` // offline | online
	Phong       string             `json:"phong"`
	LinkHoc     string             `json:"link_hoc"`
	SiSoToiDa   int                `json:"si_so_toi_da" validate:"min=0"`
	NgayBatDau  *time.Time         `json:"ngay_bat_dau"`
	NgayKetThuc *time.Time         `json:"ngay_ket_thuc"`
	Lich        []models.KhungLich `json:"lich"`
}

type CapNhatLopHocInput struct {
	Ten         *string            `json:"ten"`
	GiaoVienID  *string            `json:"giao_vien_id"`
	QuanLyID    *string            `json:"quan_ly_id"`
	HinhThuc    *string            `json:"hinh_thuc"`
	Phong       *string            `json:"phong"`
	LinkHoc     *string            `json:"link_hoc"`
	SiSoToiDa   *int               `json:"si_so_toi_da"`
	NgayBatDau  *time.Time         `json:"ngay_bat_dau"`
	NgayKetThuc *time.Time         `json:"ngay_ket_thuc"`
	TrangThai   *string            `json:"trang_thai"`
	Lich        []models.KhungLich `json:"lich"`
}

// SinhLichInput — sinh các buổi học theo lịch lặp (FR-LH-02).
type SinhLichInput struct {
	XoaBuoiCu bool `json:"xoa_buoi_cu"` // xóa các buổi theo-kế-hoạch cũ trước khi sinh
}

// DoiLichBuoiInput — đổi lịch / dạy bù / gán GV dạy thay một buổi (FR-LH-05).
type DoiLichBuoiInput struct {
	NgayGio        *time.Time `json:"ngay_gio"`
	Phong          *string    `json:"phong"`
	TrangThai      *string    `json:"trang_thai"`
	NoiDung        *string    `json:"noi_dung"`
	GiaoVienThayID *string    `json:"giao_vien_thay_id"` // "" = bỏ GV dạy thay
}

type LocLopHocQuery struct {
	TuKhoa     string `query:"tu_khoa"`
	KhoaHocID  string `query:"khoa_hoc_id"`
	GiaoVienID string `query:"giao_vien_id"`
	QuanLyID   string `query:"quan_ly_id"`
	TrangThai  string `query:"trang_thai"`
	PhanTrang
}

// --- Ghi danh (FR-LH-03) ---

type GhiDanhInput struct {
	HocVienID   string     `json:"hoc_vien_id" validate:"required,uuid4"`
	LopHocID    string     `json:"lop_hoc_id" validate:"required,uuid4"`
	NgayGhiDanh *time.Time `json:"ngay_ghi_danh"`
	GhiChu      string     `json:"ghi_chu"`
}

// ChuyenLopInput — chuyển học viên sang lớp khác (FR-LH-03).
type ChuyenLopInput struct {
	LopMoiID string `json:"lop_moi_id" validate:"required,uuid4"`
}
