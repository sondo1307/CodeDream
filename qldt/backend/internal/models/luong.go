package models

import "github.com/google/uuid"

// Trạng thái xác nhận lương của nhân viên theo tháng.
const (
	XacNhanChua    = "chua"        // chưa xác nhận
	XacNhanDong    = "da_xac_nhan" // nhân viên xác nhận đúng
	XacNhanPhanHoi = "phan_hoi"    // nhân viên phản hồi sai (có nội dung gửi admin)
)

// XacNhanLuong — nhân viên (GV/sale) xác nhận hoặc phản hồi bảng lương tháng.
// Mỗi (nguoi_dung_id, thang) chỉ có 1 bản ghi.
type XacNhanLuong struct {
	Base
	NguoiDungID uuid.UUID  `gorm:"type:uuid;not null;index:idx_xacnhan_nd_thang,unique" json:"nguoi_dung_id"`
	NguoiDung   *NguoiDung `gorm:"foreignKey:NguoiDungID" json:"nguoi_dung,omitempty"`
	Thang       string     `gorm:"size:7;not null;index:idx_xacnhan_nd_thang,unique" json:"thang"` // YYYY-MM

	TrangThai string  `gorm:"size:20;not null;default:'da_xac_nhan';index" json:"trang_thai"`
	LuongTinh float64 `gorm:"type:numeric(12,2)" json:"luong_tinh"` // lương tại thời điểm xác nhận
	SoLuong   int     `json:"so_luong"`                             // số buổi/lead
	NoiDung   string  `gorm:"type:text" json:"noi_dung"`            // nội dung phản hồi gửi admin
	DaXem     bool    `gorm:"default:false;index" json:"da_xem"`    // admin đã xem phản hồi
}

func (XacNhanLuong) TableName() string { return "xac_nhan_luong" }
