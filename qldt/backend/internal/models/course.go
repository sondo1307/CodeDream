package models

import (
	"time"

	"github.com/google/uuid"
)

// KhoaHoc — khóa/chương trình học (SRS FR-LH-01, mục 6).
type KhoaHoc struct {
	Base
	Ten      string  `gorm:"size:200;not null;index" json:"ten"`
	Mon      string  `gorm:"size:100" json:"mon"`   // Scratch, Python, Robotics...
	CapDo    string  `gorm:"size:50" json:"cap_do"` // cơ bản, nâng cao...
	SoBuoi   int     `gorm:"not null;default:0" json:"so_buoi"`
	HocPhi   float64 `gorm:"type:numeric(12,2);not null;default:0" json:"hoc_phi"`
	MoTa     string  `gorm:"type:text" json:"mo_ta"`
	KichHoat bool    `gorm:"default:true" json:"kich_hoat"`

	LopHocs []LopHoc `gorm:"foreignKey:KhoaHocID" json:"lop_hocs,omitempty"`
}

func (KhoaHoc) TableName() string { return "khoa_hoc" }

// Hình thức học.
const (
	HinhThucOffline = "offline"
	HinhThucOnline  = "online"
)

// Trạng thái lớp học.
const (
	LopSapMo     = "sap_mo"
	LopDangHoc   = "dang_hoc"
	LopHoanThanh = "hoan_thanh"
	LopTamDung   = "tam_dung"
)

// LopHoc — lớp cụ thể của một khóa (SRS mục 6).
// lịch lặp theo tuần lưu ở LichLop (JSON) để sinh BuoiHoc.
type LopHoc struct {
	Base
	KhoaHocID uuid.UUID `gorm:"type:uuid;not null;index" json:"khoa_hoc_id"`
	KhoaHoc   *KhoaHoc  `gorm:"foreignKey:KhoaHocID" json:"khoa_hoc,omitempty"`

	Ten        string     `gorm:"size:200;not null" json:"ten"`
	GiaoVienID *uuid.UUID `gorm:"type:uuid;index" json:"giao_vien_id"` // -> NguoiDung (vai trò GV)
	GiaoVien   *NguoiDung `gorm:"foreignKey:GiaoVienID" json:"giao_vien,omitempty"`
	QuanLyID   *uuid.UUID `gorm:"type:uuid;index" json:"quan_ly_id"` // -> NguoiDung (vai trò Quản lý) phụ trách lớp
	QuanLy     *NguoiDung `gorm:"foreignKey:QuanLyID" json:"quan_ly,omitempty"`

	HinhThuc    string     `gorm:"size:20;not null;default:'offline'" json:"hinh_thuc"` // offline | online
	Phong       string     `gorm:"size:50" json:"phong"`                                // khi học offline
	LinkHoc     string     `gorm:"size:500" json:"link_hoc"`                            // khi học online
	SiSoToiDa   int        `gorm:"default:0" json:"si_so_toi_da"`
	NgayBatDau  *time.Time `json:"ngay_bat_dau"`
	NgayKetThuc *time.Time `json:"ngay_ket_thuc"`
	TrangThai   string     `gorm:"size:20;not null;default:'sap_mo';index" json:"trang_thai"`

	// Lịch lặp theo tuần: danh sách khung giờ cố định (SRS FR-LH-02).
	Lich LichLopList `gorm:"type:jsonb" json:"lich"`

	BuoiHocs []BuoiHoc `gorm:"foreignKey:LopHocID" json:"buoi_hocs,omitempty"`
	GhiDanhs []GhiDanh `gorm:"foreignKey:LopHocID" json:"ghi_danhs,omitempty"`
}

func (LopHoc) TableName() string { return "lop_hoc" }

// Trạng thái buổi học.
const (
	BuoiTheoKeHoach = "theo_ke_hoach"
	BuoiDaDay       = "da_day"
	BuoiHuy         = "huy"
	BuoiDayBu       = "day_bu"
)

// BuoiHoc — một buổi học cụ thể của lớp (SRS mục 6, FR-DD-02).
type BuoiHoc struct {
	Base
	LopHocID uuid.UUID `gorm:"type:uuid;not null;index" json:"lop_hoc_id"`
	LopHoc   *LopHoc   `gorm:"foreignKey:LopHocID" json:"lop_hoc,omitempty"`

	NgayGio     time.Time  `gorm:"not null;index" json:"ngay_gio"`
	ThoiLuong   int        `gorm:"default:90" json:"thoi_luong"` // phút
	NoiDung     string     `gorm:"type:text" json:"noi_dung"`    // nội dung đã dạy
	Phong       string     `gorm:"size:50" json:"phong"`
	TrangThai   string     `gorm:"size:20;not null;default:'theo_ke_hoach';index" json:"trang_thai"`
	BuoiBuChoID *uuid.UUID `gorm:"type:uuid" json:"buoi_bu_cho_id,omitempty"` // nếu là buổi dạy bù cho buổi nào

	// Giáo viên dạy thay riêng buổi này (nếu khác GV mặc định của lớp).
	GiaoVienThayID *uuid.UUID `gorm:"type:uuid;index" json:"giao_vien_thay_id"`
	GiaoVienThay   *NguoiDung `gorm:"foreignKey:GiaoVienThayID" json:"giao_vien_thay,omitempty"`

	DiemDanhs []DiemDanh `gorm:"foreignKey:BuoiHocID" json:"diem_danhs,omitempty"`
}

func (BuoiHoc) TableName() string { return "buoi_hoc" }

// Trạng thái ghi danh.
const (
	GhiDanhDangHoc   = "dang_hoc"
	GhiDanhHoanThanh = "hoan_thanh"
	GhiDanhBaoLuu    = "bao_luu"
	GhiDanhNghi      = "nghi"
)

// GhiDanh — đăng ký học viên vào lớp (SRS mục 6, FR-LH-03).
type GhiDanh struct {
	Base
	HocVienID uuid.UUID `gorm:"type:uuid;not null;index:idx_ghidanh_hv_lop,unique" json:"hoc_vien_id"`
	HocVien   *HocVien  `gorm:"foreignKey:HocVienID" json:"hoc_vien,omitempty"`
	LopHocID  uuid.UUID `gorm:"type:uuid;not null;index:idx_ghidanh_hv_lop,unique" json:"lop_hoc_id"`
	LopHoc    *LopHoc   `gorm:"foreignKey:LopHocID" json:"lop_hoc,omitempty"`

	NgayGhiDanh time.Time `gorm:"not null" json:"ngay_ghi_danh"`
	TrangThai   string    `gorm:"size:20;not null;default:'dang_hoc';index" json:"trang_thai"`
	GhiChu      string    `gorm:"type:text" json:"ghi_chu"`

	ThanhToans []ThanhToan `gorm:"foreignKey:GhiDanhID" json:"thanh_toans,omitempty"`
}

func (GhiDanh) TableName() string { return "ghi_danh" }
