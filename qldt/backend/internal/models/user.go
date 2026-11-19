package models

import (
	"github.com/google/uuid"
)

// Mã vai trò chuẩn trong hệ thống (SRS mục 2).
const (
	RoleAdmin       = "admin"          // Admin / Chủ trung tâm
	RoleQuanLy      = "quan_ly"        // Quản lý / Vận hành
	RoleSale        = "sale"           // Sale / Tư vấn
	RoleLeTanKeToan = "le_tan_ke_toan" // Lễ tân / Kế toán
	RoleGiaoVien    = "giao_vien"      // Giáo viên
	RolePhuHuynh    = "phu_huynh"      // Phụ huynh
	RoleHocSinh     = "hoc_sinh"       // Học sinh
)

// Trạng thái tài khoản.
const (
	UserStatusActive   = "active"
	UserStatusInactive = "inactive"
	UserStatusLocked   = "locked"
)

// NguoiDung — tài khoản đăng nhập. Một người dùng có 1..n vai trò (SRS mục 6).
type NguoiDung struct {
	Base
	HoTen        string  `gorm:"size:150;not null" json:"ho_ten"`
	SoDienThoai  string  `gorm:"column:so_dien_thoai;size:20;uniqueIndex" json:"so_dien_thoai"`
	Email        string  `gorm:"size:150;index" json:"email"`
	MatKhau      string  `gorm:"size:255;not null" json:"-"` // bcrypt hash, không bao giờ trả ra JSON
	TrangThai    string  `gorm:"size:20;not null;default:'active';index" json:"trang_thai"`
	LuongMoiBuoi float64 `gorm:"type:numeric(12,2);default:0" json:"luong_moi_buoi"` // đơn giá/buổi (GV)

	VaiTros []VaiTro `gorm:"many2many:nguoidung_vaitro;" json:"vai_tros,omitempty"`
}

func (NguoiDung) TableName() string { return "nguoi_dung" }

// CoVaiTro kiểm tra người dùng có vai trò theo mã hay không.
func (u *NguoiDung) CoVaiTro(ma string) bool {
	for _, vt := range u.VaiTros {
		if vt.Ma == ma {
			return true
		}
	}
	return false
}

// VaiTro — vai trò & tập quyền (SRS mục 6 & 7).
// Quyền lưu dạng danh sách chuỗi "module:action", ví dụ "hoc_vien:manage".
type VaiTro struct {
	Base
	Ma      string    `gorm:"size:50;uniqueIndex;not null" json:"ma"`
	Ten     string    `gorm:"size:100;not null" json:"ten"`
	MoTa    string    `gorm:"size:255" json:"mo_ta"`
	Quyen   QuyenList `gorm:"type:jsonb" json:"quyen"`
	HeThong bool      `gorm:"default:false" json:"he_thong"` // vai trò mặc định của hệ thống, không cho xóa

	NguoiDungs []NguoiDung `gorm:"many2many:nguoidung_vaitro;" json:"-"`
}

func (VaiTro) TableName() string { return "vai_tro" }

// IDFromString helper.
func MustUUID(s string) uuid.UUID {
	id, _ := uuid.Parse(s)
	return id
}
