package dto

import "time"

// TaoHocVienInput — tạo hồ sơ học viên (FR-HV-01).
type TaoHocVienInput struct {
	HoTen       string     `json:"ho_ten" validate:"required"`
	NgaySinh    *time.Time `json:"ngay_sinh"`
	GioiTinh    string     `json:"gioi_tinh"`
	Truong      string     `json:"truong"`
	SoDienThoai string     `json:"so_dien_thoai"`
	GhiChu      string     `json:"ghi_chu"`
	TrangThai   string     `json:"trang_thai"`
	// Liên kết phụ huynh sẵn có (FR-HV-02).
	PhuHuynhIDs []string `json:"phu_huynh_ids"`
}

// CapNhatHocVienInput — cập nhật hồ sơ. Con trỏ để phân biệt "không đổi".
type CapNhatHocVienInput struct {
	HoTen       *string    `json:"ho_ten"`
	NgaySinh    *time.Time `json:"ngay_sinh"`
	GioiTinh    *string    `json:"gioi_tinh"`
	Truong      *string    `json:"truong"`
	SoDienThoai *string    `json:"so_dien_thoai"`
	GhiChu      *string    `json:"ghi_chu"`
	TrangThai   *string    `json:"trang_thai"`
}

// LocHocVienQuery — tham số tìm kiếm/lọc/phân trang (FR-HV-04).
type LocHocVienQuery struct {
	TuKhoa    string `query:"tu_khoa"` // tìm theo tên / sđt
	TrangThai string `query:"trang_thai"`
	Trang     int    `query:"trang"`
	KichThuoc int    `query:"kich_thuoc"`
}
