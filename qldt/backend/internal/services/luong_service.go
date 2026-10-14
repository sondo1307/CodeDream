package services

import (
	"time"

	"github.com/codedream/qldt-backend/internal/models"
	"gorm.io/gorm"
)

type LuongService struct {
	db *gorm.DB
}

func NewLuongService(db *gorm.DB) *LuongService {
	return &LuongService{db: db}
}

// BuoiDayItem — một buổi đã dạy, quy cho giáo viên hiệu lực (dạy thay nếu có).
type BuoiDayItem struct {
	BuoiID    string    `json:"buoi_id"`
	NgayGio   time.Time `json:"ngay_gio"`
	LopID     string    `json:"lop_id"`
	LopTen    string    `json:"lop_ten"`
	KhoaTen   string    `json:"khoa_ten"`
	Mon       string    `json:"mon"`
	CapDo     string    `json:"cap_do"`
	Phong     string    `json:"phong"`
	ThoiLuong int       `json:"thoi_luong"`
	TrangThai string    `json:"trang_thai"`
	LaDayThay bool      `json:"la_day_thay"` // GV này dạy thay (không phải GV mặc định của lớp)
}

// LuongGiaoVien — tổng kết buổi dạy & lương của một giáo viên trong tháng.
type LuongGiaoVien struct {
	GiaoVienID    string        `json:"giao_vien_id"`
	GiaoVienTen   string        `json:"giao_vien_ten"`
	LuongMoiBuoi  float64       `json:"luong_moi_buoi"`
	SoBuoiDay     int           `json:"so_buoi_day"`
	SoBuoiDayThay int           `json:"so_buoi_day_thay"`
	TongPhut      int           `json:"tong_phut"`
	LuongThucNhan float64       `json:"luong_thuc_nhan"`
	ChiTiet       []BuoiDayItem `json:"chi_tiet"`
}

// rowLuong — dòng phẳng đọc từ truy vấn.
type rowLuong struct {
	GvID      string
	GvTen     string
	GvRate    float64
	BuoiID    string
	NgayGio   time.Time
	LopID     string
	LopTen    string
	KhoaTen   string
	Mon       string
	CapDo     string
	Phong     string
	ThoiLuong int
	TrangThai string
	LaDayThay bool
}

// BaoCaoThang tổng hợp lương GV trong tháng (YYYY-MM). giaoVienID rỗng = mọi GV.
// Chỉ tính các buổi đã dạy / dạy bù; GV hiệu lực = GV dạy thay nếu có, else GV lớp.
func (s *LuongService) BaoCaoThang(tu, den time.Time, giaoVienID string) ([]LuongGiaoVien, error) {
	q := s.db.Table("buoi_hoc bh").
		Select(`
			nd.id AS gv_id, nd.ho_ten AS gv_ten, nd.luong_moi_buoi AS gv_rate,
			bh.id AS buoi_id, bh.ngay_gio, bh.thoi_luong, bh.phong, bh.trang_thai,
			(bh.giao_vien_thay_id IS NOT NULL) AS la_day_thay,
			lh.id AS lop_id, lh.ten AS lop_ten,
			kh.ten AS khoa_ten, kh.mon AS mon, kh.cap_do AS cap_do`).
		Joins("JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id").
		Joins("JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id").
		Joins("JOIN nguoi_dung nd ON nd.id = COALESCE(bh.giao_vien_thay_id, lh.giao_vien_id)").
		Where("bh.deleted_at IS NULL AND bh.ngay_gio >= ? AND bh.ngay_gio < ?", tu, den).
		Where("bh.trang_thai IN ?", []string{models.BuoiDaDay, models.BuoiDayBu})
	if giaoVienID != "" {
		q = q.Where("COALESCE(bh.giao_vien_thay_id, lh.giao_vien_id) = ?", giaoVienID)
	}
	q = q.Order("nd.ho_ten ASC, bh.ngay_gio ASC")

	var rows []rowLuong
	if err := q.Scan(&rows).Error; err != nil {
		return nil, err
	}

	// Gom theo giáo viên, giữ thứ tự xuất hiện.
	idx := map[string]int{}
	var out []LuongGiaoVien
	for _, r := range rows {
		i, ok := idx[r.GvID]
		if !ok {
			i = len(out)
			idx[r.GvID] = i
			out = append(out, LuongGiaoVien{
				GiaoVienID:   r.GvID,
				GiaoVienTen:  r.GvTen,
				LuongMoiBuoi: r.GvRate,
			})
		}
		g := &out[i]
		g.SoBuoiDay++
		g.TongPhut += r.ThoiLuong
		if r.LaDayThay {
			g.SoBuoiDayThay++
		}
		g.ChiTiet = append(g.ChiTiet, BuoiDayItem{
			BuoiID: r.BuoiID, NgayGio: r.NgayGio, LopID: r.LopID, LopTen: r.LopTen,
			KhoaTen: r.KhoaTen, Mon: r.Mon, CapDo: r.CapDo, Phong: r.Phong,
			ThoiLuong: r.ThoiLuong, TrangThai: r.TrangThai, LaDayThay: r.LaDayThay,
		})
	}
	for i := range out {
		out[i].LuongThucNhan = float64(out[i].SoBuoiDay) * out[i].LuongMoiBuoi
	}
	return out, nil
}

// CapNhatDonGia đặt đơn giá/buổi cho một giáo viên.
func (s *LuongService) CapNhatDonGia(giaoVienID string, donGia float64) error {
	return s.db.Model(&models.NguoiDung{}).Where("id = ?", giaoVienID).
		Update("luong_moi_buoi", donGia).Error
}
