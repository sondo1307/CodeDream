package dto

import "time"

// TaoHocVienInput — tạo hồ sơ học viên (FR-HV-01).
type TaoHocVienInput struct {
	HoTen       string     `json:"ho_ten" validate:"required"`
	NgaySinh    *time.Time `json:"ngay_sinh"`
	GioiTinh    string     `json:"gioi_tinh"`
	Truong      string     `json:"truong"`
	SoDienThoai string     `json:"so_dien_thoai"`
	Email       string     `json:"email" validate:"omitempty,email"`
	TaiKhoanOJ  string     `json:"tai_khoan_oj"`
	GhiChu      string     `json:"ghi_chu"`
	TrangThai   string     `json:"trang_thai"`
	// Liên kết phụ huynh sẵn có (FR-HV-02).
	PhuHuynhIDs []string `json:"phu_huynh_ids"`
	// Thông tin bố/mẹ nhập trực tiếp cùng hồ sơ (gộp quản lý phụ huynh).
	BoHoTen string `json:"bo_ho_ten"`
	BoSdt   string `json:"bo_sdt"`
	MeHoTen string `json:"me_ho_ten"`
	MeSdt   string `json:"me_sdt"`
}

// CapNhatHocVienInput — cập nhật hồ sơ. Con trỏ để phân biệt "không đổi".
type CapNhatHocVienInput struct {
	HoTen       *string    `json:"ho_ten"`
	NgaySinh    *time.Time `json:"ngay_sinh"`
	GioiTinh    *string    `json:"gioi_tinh"`
	Truong      *string    `json:"truong"`
	SoDienThoai *string    `json:"so_dien_thoai"`
	Email       *string    `json:"email"`
	TaiKhoanOJ  *string    `json:"tai_khoan_oj"`
	GhiChu      *string    `json:"ghi_chu"`
	TrangThai   *string    `json:"trang_thai"`
	// Thông tin bố/mẹ (nil = không đổi). Có giá trị thì upsert phụ huynh tương ứng.
	BoHoTen *string `json:"bo_ho_ten"`
	BoSdt   *string `json:"bo_sdt"`
	MeHoTen *string `json:"me_ho_ten"`
	MeSdt   *string `json:"me_sdt"`
}

// LocHocVienQuery — tham số tìm kiếm/lọc/phân trang (FR-HV-04).
type LocHocVienQuery struct {
	TuKhoa    string `query:"tu_khoa"` // tìm theo tên / sđt
	TrangThai string `query:"trang_thai"`
	Trang     int    `query:"trang"`
	KichThuoc int    `query:"kich_thuoc"`

	// Scope theo vai trò (handler đặt, không nhận từ URL): chỉ lấy học viên có
	// ghi danh trong lớp do GV/quản lý này phụ trách.
	ScopeGiaoVienID string `query:"-"`
	ScopeQuanLyID   string `query:"-"`
}
