package models

import (
	"time"

	"github.com/google/uuid"
)

// Trạng thái học viên (SRS FR-HV-05).
const (
	HVDangHoc  = "dang_hoc"
	HVBaoLuu   = "bao_luu"
	HVNghi     = "nghi"
	HVTiemNang = "tiem_nang" // chưa ghi danh chính thức
)

// HocVien — hồ sơ học viên (SRS mục 6).
// sđt tùy chọn: học sinh có sđt sẽ được cấp tài khoản riêng (Phụ lục B).
type HocVien struct {
	Base
	HoTen       string     `gorm:"size:150;not null;index" json:"ho_ten"`
	NgaySinh    *time.Time `json:"ngay_sinh"`
	GioiTinh    string     `gorm:"size:10" json:"gioi_tinh"`
	Truong      string     `gorm:"size:200" json:"truong"`
	SoDienThoai string     `gorm:"column:so_dien_thoai;size:20;index" json:"so_dien_thoai"` // sđt học viên (tùy chọn)
	Email       string     `gorm:"size:150;index" json:"email"`
	TaiKhoanOJ  string     `gorm:"column:tai_khoan_oj;size:100" json:"tai_khoan_oj"` // tên tài khoản oj.codedream
	GhiChu      string     `gorm:"type:text" json:"ghi_chu"`
	TrangThai   string     `gorm:"size:20;not null;default:'tiem_nang';index" json:"trang_thai"`

	// Nếu học sinh có tài khoản đăng nhập riêng (có sđt, đủ lớn).
	UserID *uuid.UUID `gorm:"type:uuid;index" json:"user_id,omitempty"`
	User   *NguoiDung `gorm:"foreignKey:UserID" json:"user,omitempty"`

	PhuHuynhs []PhuHuynh `gorm:"many2many:hocvien_phuhuynh;" json:"phu_huynhs,omitempty"`
	GhiDanhs  []GhiDanh  `gorm:"foreignKey:HocVienID" json:"ghi_danhs,omitempty"`
}

func (HocVien) TableName() string { return "hoc_vien" }

// PhuHuynh — phụ huynh. Một PH có thể theo dõi nhiều con (SRS mục 5 & 6).
type PhuHuynh struct {
	Base
	HoTen       string `gorm:"size:150;not null" json:"ho_ten"`
	SoDienThoai string `gorm:"column:so_dien_thoai;size:20;index" json:"so_dien_thoai"`
	Email       string `gorm:"size:150" json:"email"`
	QuanHe      string `gorm:"size:50" json:"quan_he"` // bố, mẹ, người giám hộ...

	UserID *uuid.UUID `gorm:"type:uuid;index" json:"user_id,omitempty"`
	User   *NguoiDung `gorm:"foreignKey:UserID" json:"user,omitempty"`

	HocViens []HocVien `gorm:"many2many:hocvien_phuhuynh;" json:"hoc_viens,omitempty"`
}

func (PhuHuynh) TableName() string { return "phu_huynh" }
