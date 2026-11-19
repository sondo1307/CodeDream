package dto

// TaoPhuHuynhInput — tạo phụ huynh (FR-HV-02).
type TaoPhuHuynhInput struct {
	HoTen       string `json:"ho_ten" validate:"required"`
	SoDienThoai string `json:"so_dien_thoai" validate:"required"`
	Email       string `json:"email" validate:"omitempty,email"`
	QuanHe      string `json:"quan_he"`
	// Danh sách học viên (con) liên kết.
	HocVienIDs []string `json:"hoc_vien_ids"`
	// Nếu true, tạo luôn tài khoản đăng nhập cho phụ huynh (dùng sđt + mật khẩu).
	TaoTaiKhoan bool   `json:"tao_tai_khoan"`
	MatKhau     string `json:"mat_khau" validate:"omitempty,min=6"`
}

// CapNhatPhuHuynhInput — cập nhật phụ huynh.
type CapNhatPhuHuynhInput struct {
	HoTen       *string `json:"ho_ten"`
	SoDienThoai *string `json:"so_dien_thoai"`
	Email       *string `json:"email"`
	QuanHe      *string `json:"quan_he"`
}

// LienKetInput — liên kết/huỷ liên kết PH–HV.
type LienKetInput struct {
	HocVienIDs []string `json:"hoc_vien_ids" validate:"required,min=1"`
}

// LocPhuHuynhQuery — tìm/lọc/phân trang phụ huynh.
type LocPhuHuynhQuery struct {
	TuKhoa string `query:"tu_khoa"`
	PhanTrang
}
