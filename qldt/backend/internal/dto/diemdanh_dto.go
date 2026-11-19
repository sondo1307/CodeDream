package dto

// DiemDanhItem — một dòng điểm danh trong buổi.
type DiemDanhItem struct {
	HocVienID string `json:"hoc_vien_id" validate:"required,uuid4"`
	TrangThai string `json:"trang_thai" validate:"required"` // co_mat / vang / tre / co_phep
	GhiChu    string `json:"ghi_chu"`
}

// DiemDanhBuoiInput — điểm danh cả buổi (FR-DD-01).
type DiemDanhBuoiInput struct {
	Items   []DiemDanhItem `json:"items" validate:"required,min=1"`
	NoiDung string         `json:"noi_dung"` // nội dung đã dạy (FR-DD-02)
}
