package models

import (
	"time"

	"github.com/google/uuid"
)

// Trạng thái lead trong phễu CRM (SRS FR-CRM-02/04).
const (
	LeadMoi       = "moi"         // mới tiếp nhận
	LeadDangTuVan = "dang_tu_van" // đang tư vấn
	LeadHocThu    = "hoc_thu"     // đã đặt/đi học thử
	LeadChot      = "chot"        // đã chốt -> chuyển thành học viên
	LeadMat       = "mat"         // không chuyển đổi
)

// Nguồn lead.
const (
	NguonForm     = "form"
	NguonAds      = "ads"
	NguonThuCong  = "thu_cong"
	NguonReferral = "referral"
)

// Lead — khách tiềm năng (SRS mục 6, module CRM).
type Lead struct {
	Base
	Ten         string `gorm:"size:150;not null;index" json:"ten"`
	SoDienThoai string `gorm:"column:so_dien_thoai;size:20;index" json:"so_dien_thoai"`
	Email       string `gorm:"size:150" json:"email"`
	Nguon       string `gorm:"size:30;index" json:"nguon"`
	TrangThai   string `gorm:"size:20;not null;default:'moi';index" json:"trang_thai"`
	GhiChu      string `gorm:"type:text" json:"ghi_chu"`
	QuanTam     string `gorm:"size:200" json:"quan_tam"` // khóa/môn quan tâm

	SaleID *uuid.UUID `gorm:"type:uuid;index" json:"sale_id"` // -> NguoiDung (sale)
	Sale   *NguoiDung `gorm:"foreignKey:SaleID" json:"sale,omitempty"`

	LichGoiKe *time.Time `json:"lich_goi_ke"` // nhắc lịch gọi
	NgayChot  *time.Time `json:"ngay_chot"`

	// Nếu lead được giới thiệu (referral) bởi phụ huynh/học viên hiện hữu.
	NguoiGioiThieuID *uuid.UUID `gorm:"type:uuid" json:"nguoi_gioi_thieu_id,omitempty"`
}

func (Lead) TableName() string { return "lead" }

// Loại & trạng thái thông báo (SRS FR-PH-05, module thông báo).
const (
	TBVang    = "vang"
	TBNhacPhi = "nhac_phi"
	TBLich    = "lich"
	TBSuKien  = "su_kien"
	TBTienDo  = "tien_do"
	TBChung   = "chung"

	TBChuaDoc = "chua_doc"
	TBDaDoc   = "da_doc"
)

// ThongBao — thông báo đẩy tới người dùng (SRS mục 6).
// Giai đoạn đầu gửi qua FCM push trong app (Phụ lục B).
type ThongBao struct {
	Base
	NguoiNhanID uuid.UUID  `gorm:"type:uuid;not null;index" json:"nguoi_nhan_id"`
	NguoiNhan   *NguoiDung `gorm:"foreignKey:NguoiNhanID" json:"-"`

	Loai      string     `gorm:"size:20;not null;index" json:"loai"`
	TieuDe    string     `gorm:"size:200;not null" json:"tieu_de"`
	NoiDung   string     `gorm:"type:text" json:"noi_dung"`
	TrangThai string     `gorm:"size:10;not null;default:'chua_doc';index" json:"trang_thai"`
	DuLieu    string     `gorm:"type:jsonb" json:"du_lieu"` // payload điều hướng (deep-link)
	NgayDoc   *time.Time `json:"ngay_doc"`
}

func (ThongBao) TableName() string { return "thong_bao" }

// ThietBi — token FCM của thiết bị người dùng (phục vụ push notification).
type ThietBi struct {
	Base
	NguoiDungID uuid.UUID `gorm:"type:uuid;not null;index" json:"nguoi_dung_id"`
	FCMToken    string    `gorm:"size:500;not null;uniqueIndex" json:"fcm_token"`
	NenTang     string    `gorm:"size:20" json:"nen_tang"` // ios / android
}

func (ThietBi) TableName() string { return "thiet_bi" }
