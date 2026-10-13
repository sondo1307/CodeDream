package dto

import "time"

// TaoDanhGiaInput — tạo bài tập/dự án/nhận xét/sản phẩm (FR-DG-02/03/04).
type TaoDanhGiaInput struct {
	HocVienID string     `json:"hoc_vien_id" validate:"required,uuid4"`
	LopHocID  string     `json:"lop_hoc_id" validate:"required,uuid4"`
	BuoiHocID string     `json:"buoi_hoc_id" validate:"omitempty,uuid4"`
	Loai      string     `json:"loai" validate:"required"` // bai_tap/du_an/nhan_xet/san_pham
	TieuDe    string     `json:"tieu_de"`
	NoiDung   string     `json:"noi_dung"`
	Diem      *float64   `json:"diem"`
	Link      string     `json:"link"`
	HanNop    *time.Time `json:"han_nop"`
}

// CapNhatDanhGiaInput — cập nhật (chấm điểm, đánh dấu đã nộp...).
type CapNhatDanhGiaInput struct {
	TieuDe  *string    `json:"tieu_de"`
	NoiDung *string    `json:"noi_dung"`
	Diem    *float64   `json:"diem"`
	Link    *string    `json:"link"`
	HanNop  *time.Time `json:"han_nop"`
	DaNop   *bool      `json:"da_nop"`
}

// BaoCaoTienDoInput — gửi báo cáo tiến độ cho phụ huynh (FR-DG-05).
type BaoCaoTienDoInput struct {
	HocVienID string `json:"hoc_vien_id" validate:"required,uuid4"`
	LopHocID  string `json:"lop_hoc_id" validate:"omitempty,uuid4"`
	TieuDe    string `json:"tieu_de" validate:"required"`
	NoiDung   string `json:"noi_dung" validate:"required"`
}
