package dto

// PhanTrang chuẩn hóa tham số phân trang cho mọi danh sách.
type PhanTrang struct {
	Trang     int `query:"trang"`
	KichThuoc int `query:"kich_thuoc"`
}

// Chuan trả về trang & kích thước hợp lệ (mặc định trang 1, 20 dòng, tối đa 200).
func (p PhanTrang) Chuan() (trang, kichThuoc, offset int) {
	trang = p.Trang
	kichThuoc = p.KichThuoc
	if trang < 1 {
		trang = 1
	}
	if kichThuoc < 1 || kichThuoc > 200 {
		kichThuoc = 20
	}
	offset = (trang - 1) * kichThuoc
	return
}
