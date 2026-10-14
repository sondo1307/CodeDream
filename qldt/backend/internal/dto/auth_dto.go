package dto

// DangNhapInput — đăng nhập bằng số điện thoại hoặc email + mật khẩu.
type DangNhapInput struct {
	TaiKhoan string `json:"tai_khoan" validate:"required"` // sđt hoặc email
	MatKhau  string `json:"mat_khau" validate:"required"`
}

// TaoNhanVienInput — tạo tài khoản nhân viên (chỉ Admin/Quản lý).
type TaoNhanVienInput struct {
	HoTen       string   `json:"ho_ten" validate:"required"`
	SoDienThoai string   `json:"so_dien_thoai" validate:"required"`
	Email       string   `json:"email" validate:"omitempty,email"`
	MatKhau     string   `json:"mat_khau" validate:"required,min=6"`
	VaiTros     []string `json:"vai_tros" validate:"required,min=1"` // danh sách mã vai trò
}

// DoiMatKhauInput — người dùng tự đổi mật khẩu.
type DoiMatKhauInput struct {
	MatKhauCu  string `json:"mat_khau_cu" validate:"required"`
	MatKhauMoi string `json:"mat_khau_moi" validate:"required,min=6"`
}

// TaoGiaoVienInput — tạo tài khoản giáo viên.
type TaoGiaoVienInput struct {
	HoTen        string  `json:"ho_ten" validate:"required"`
	SoDienThoai  string  `json:"so_dien_thoai" validate:"required"`
	Email        string  `json:"email" validate:"omitempty,email"`
	MatKhau      string  `json:"mat_khau" validate:"required,min=6"`
	LuongMoiBuoi float64 `json:"luong_moi_buoi" validate:"min=0"`
}

// CapNhatGiaoVienInput — cập nhật giáo viên (nil = không đổi).
type CapNhatGiaoVienInput struct {
	HoTen        *string  `json:"ho_ten"`
	SoDienThoai  *string  `json:"so_dien_thoai"`
	Email        *string  `json:"email"`
	TrangThai    *string  `json:"trang_thai"`
	LuongMoiBuoi *float64 `json:"luong_moi_buoi"`
	MatKhauMoi   *string  `json:"mat_khau_moi"` // nếu có thì đặt lại mật khẩu
}

// TokenOutput — phản hồi sau khi đăng nhập.
type TokenOutput struct {
	AccessToken string      `json:"access_token"`
	TokenType   string      `json:"token_type"`
	ExpiresIn   int64       `json:"expires_in"` // giây
	User        interface{} `json:"user"`
}
