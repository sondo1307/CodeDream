package models

import (
	"time"

	"github.com/google/uuid"
)

// Trạng thái điểm danh (SRS FR-DD-01).
const (
	DiemDanhCoMat = "co_mat"
	DiemDanhVang  = "vang"
	DiemDanhTre   = "tre"
	DiemDanhPhep  = "co_phep" // vắng có phép (báo nghỉ)
)

// DiemDanh — điểm danh một học viên trong một buổi (SRS mục 6).
type DiemDanh struct {
	Base
	BuoiHocID uuid.UUID `gorm:"type:uuid;not null;index:idx_diemdanh_buoi_hv,unique" json:"buoi_hoc_id"`
	BuoiHoc   *BuoiHoc  `gorm:"foreignKey:BuoiHocID" json:"buoi_hoc,omitempty"`
	HocVienID uuid.UUID `gorm:"type:uuid;not null;index:idx_diemdanh_buoi_hv,unique" json:"hoc_vien_id"`
	HocVien   *HocVien  `gorm:"foreignKey:HocVienID" json:"hoc_vien,omitempty"`

	TrangThai string     `gorm:"size:20;not null;default:'co_mat';index" json:"trang_thai"`
	GhiChu    string     `gorm:"type:text" json:"ghi_chu"`
	GioVao    *time.Time `json:"gio_vao"`
}

func (DiemDanh) TableName() string { return "diem_danh" }

// Phương thức & trạng thái thanh toán (SRS FR-TC-03).
const (
	TTTienMat     = "tien_mat"
	TTChuyenKhoan = "chuyen_khoan"
	TTOnline      = "online"

	TTDaThanhToan = "da_thanh_toan"
	TTChoXuLy     = "cho_xu_ly"
	TTHoan        = "hoan"
)

// ThanhToan — ghi nhận thu học phí theo ghi danh (SRS mục 6).
type ThanhToan struct {
	Base
	GhiDanhID uuid.UUID `gorm:"type:uuid;not null;index" json:"ghi_danh_id"`
	GhiDanh   *GhiDanh  `gorm:"foreignKey:GhiDanhID" json:"ghi_danh,omitempty"`

	SoTien     float64    `gorm:"type:numeric(12,2);not null" json:"so_tien"`
	Ngay       time.Time  `gorm:"not null;index" json:"ngay"`
	PhuongThuc string     `gorm:"size:20;not null" json:"phuong_thuc"`
	TrangThai  string     `gorm:"size:20;not null;default:'da_thanh_toan';index" json:"trang_thai"`
	MaGiaoDich string     `gorm:"size:100" json:"ma_giao_dich"` // mã CK/online để đối soát
	GhiChu     string     `gorm:"type:text" json:"ghi_chu"`
	NguoiThuID *uuid.UUID `gorm:"type:uuid" json:"nguoi_thu_id"` // nhân viên thu
}

func (ThanhToan) TableName() string { return "thanh_toan" }

// Loại mục đánh giá.
const (
	DGBaiTap  = "bai_tap"
	DGDuAn    = "du_an"
	DGNhanXet = "nhan_xet"
	DGSanPham = "san_pham"
)

// BaiTapDanhGia — bài tập, dự án, nhận xét, điểm, sản phẩm học viên
// (SRS FR-DG-02/03/04, mục 6).
type BaiTapDanhGia struct {
	Base
	HocVienID uuid.UUID  `gorm:"type:uuid;not null;index" json:"hoc_vien_id"`
	HocVien   *HocVien   `gorm:"foreignKey:HocVienID" json:"hoc_vien,omitempty"`
	LopHocID  uuid.UUID  `gorm:"type:uuid;not null;index" json:"lop_hoc_id"`
	LopHoc    *LopHoc    `gorm:"foreignKey:LopHocID" json:"lop_hoc,omitempty"`
	BuoiHocID *uuid.UUID `gorm:"type:uuid;index" json:"buoi_hoc_id,omitempty"`

	Loai       string     `gorm:"size:20;not null;index" json:"loai"`
	TieuDe     string     `gorm:"size:200" json:"tieu_de"`
	NoiDung    string     `gorm:"type:text" json:"noi_dung"`
	Diem       *float64   `gorm:"type:numeric(5,2)" json:"diem"`
	Link       string     `gorm:"size:500" json:"link"` // link/ảnh sản phẩm
	HanNop     *time.Time `json:"han_nop"`
	DaNop      bool       `gorm:"default:false" json:"da_nop"`
	NgayNop    *time.Time `json:"ngay_nop"`
	GiaoVienID *uuid.UUID `gorm:"type:uuid" json:"giao_vien_id"`
}

func (BaiTapDanhGia) TableName() string { return "bai_tap_danh_gia" }
