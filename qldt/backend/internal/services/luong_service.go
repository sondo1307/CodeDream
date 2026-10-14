package services

import (
	"fmt"
	"time"

	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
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

// CapNhatDonGia đặt đơn giá cho một nhân viên (buổi/lead).
func (s *LuongService) CapNhatDonGia(giaoVienID string, donGia float64) error {
	return s.db.Model(&models.NguoiDung{}).Where("id = ?", giaoVienID).
		Update("luong_moi_buoi", donGia).Error
}

// ChiTietLuong — một dòng cơ sở tính lương (buổi dạy hoặc lead chốt).
type ChiTietLuong struct {
	Ngay time.Time `json:"ngay"`
	MoTa string    `json:"mo_ta"`
}

// LuongNhanVien — lương tháng của một nhân viên hưởng lương biến động (GV/Sale).
type LuongNhanVien struct {
	NguoiDungID string         `json:"nguoi_dung_id"`
	HoTen       string         `json:"ho_ten"`
	VaiTro      string         `json:"vai_tro"` // giao_vien | sale
	DonVi       string         `json:"don_vi"`  // "buổi" | "lead chốt"
	SoLuong     int            `json:"so_luong"`
	DonGia      float64        `json:"don_gia"`
	Luong       float64        `json:"luong"`
	ChiTiet     []ChiTietLuong `json:"chi_tiet"`
}

// LuongNhanVienThang trả về lương tháng của giáo viên + sale.
// vaiTro rỗng = cả hai; "giao_vien" hoặc "sale" = lọc.
func (s *LuongService) LuongNhanVienThang(tu, den time.Time, vaiTro string) ([]LuongNhanVien, error) {
	var out []LuongNhanVien

	if vaiTro == "" || vaiTro == models.RoleGiaoVien {
		gvs, err := s.BaoCaoThang(tu, den, "")
		if err != nil {
			return nil, err
		}
		for _, g := range gvs {
			ct := make([]ChiTietLuong, 0, len(g.ChiTiet))
			for _, b := range g.ChiTiet {
				mo := fmt.Sprintf("%s · %s · %s", b.LopTen, chuoiMon(b.Mon, b.KhoaTen), phongHoacOnline(b.Phong))
				if b.LaDayThay {
					mo += " · (dạy thay)"
				}
				ct = append(ct, ChiTietLuong{Ngay: b.NgayGio, MoTa: mo})
			}
			out = append(out, LuongNhanVien{
				NguoiDungID: g.GiaoVienID, HoTen: g.GiaoVienTen, VaiTro: models.RoleGiaoVien,
				DonVi: "buổi", SoLuong: g.SoBuoiDay, DonGia: g.LuongMoiBuoi,
				Luong: g.LuongThucNhan, ChiTiet: ct,
			})
		}
	}

	if vaiTro == "" || vaiTro == models.RoleSale {
		out = append(out, s.luongSale(tu, den)...)
	}
	return out, nil
}

// luongSale tính lương sale = số lead chốt trong tháng × hoa hồng/lead (luong_moi_buoi).
func (s *LuongService) luongSale(tu, den time.Time) []LuongNhanVien {
	type saleRow struct {
		ID    string
		HoTen string
		Rate  float64
	}
	var sales []saleRow
	s.db.Raw(`
		SELECT nd.id, nd.ho_ten, nd.luong_moi_buoi AS rate
		FROM nguoi_dung nd
		JOIN nguoidung_vaitro nv ON nv.nguoi_dung_id = nd.id
		JOIN vai_tro vt ON vt.id = nv.vai_tro_id
		WHERE vt.ma = ? AND nd.deleted_at IS NULL
		ORDER BY nd.ho_ten ASC`, models.RoleSale).Scan(&sales)

	var out []LuongNhanVien
	for _, sl := range sales {
		type leadRow struct {
			Ten      string
			Nguon    string
			NgayChot time.Time
		}
		var leads []leadRow
		s.db.Raw(`
			SELECT ten, nguon, ngay_chot
			FROM lead
			WHERE sale_id = ? AND trang_thai = ? AND deleted_at IS NULL
			  AND ngay_chot >= ? AND ngay_chot < ?
			ORDER BY ngay_chot ASC`, sl.ID, models.LeadChot, tu, den).Scan(&leads)

		ct := make([]ChiTietLuong, 0, len(leads))
		for _, l := range leads {
			ct = append(ct, ChiTietLuong{Ngay: l.NgayChot, MoTa: fmt.Sprintf("Chốt lead: %s (%s)", l.Ten, l.Nguon)})
		}
		out = append(out, LuongNhanVien{
			NguoiDungID: sl.ID, HoTen: sl.HoTen, VaiTro: models.RoleSale,
			DonVi: "lead chốt", SoLuong: len(leads), DonGia: sl.Rate,
			Luong: float64(len(leads)) * sl.Rate, ChiTiet: ct,
		})
	}
	return out
}

// LuongMotNguoi trả về lương biến động của một nhân viên trong tháng (hoặc nil).
func (s *LuongService) LuongMotNguoi(userID string, tu, den time.Time) *LuongNhanVien {
	all, err := s.LuongNhanVienThang(tu, den, "")
	if err != nil {
		return nil
	}
	for i := range all {
		if all[i].NguoiDungID == userID {
			return &all[i]
		}
	}
	return nil
}

// LayXacNhan lấy bản ghi xác nhận lương của 1 nhân viên theo tháng (nil nếu chưa có).
func (s *LuongService) LayXacNhan(userID, thang string) *models.XacNhanLuong {
	var x models.XacNhanLuong
	if err := s.db.Where("nguoi_dung_id = ? AND thang = ?", userID, thang).First(&x).Error; err != nil {
		return nil
	}
	return &x
}

// GhiXacNhan tạo/cập nhật xác nhận hoặc phản hồi lương.
func (s *LuongService) GhiXacNhan(userID, thang, trangThai, noiDung string, luong float64, soLuong int) error {
	uid, err := uuid.Parse(userID)
	if err != nil {
		return err
	}
	var x models.XacNhanLuong
	err = s.db.Where("nguoi_dung_id = ? AND thang = ?", uid, thang).First(&x).Error
	if err == gorm.ErrRecordNotFound {
		x = models.XacNhanLuong{
			NguoiDungID: uid, Thang: thang, TrangThai: trangThai,
			LuongTinh: luong, SoLuong: soLuong, NoiDung: noiDung, DaXem: false,
		}
		return s.db.Create(&x).Error
	} else if err != nil {
		return err
	}
	return s.db.Model(&x).Updates(map[string]interface{}{
		"trang_thai": trangThai, "luong_tinh": luong, "so_luong": soLuong,
		"noi_dung": noiDung, "da_xem": false,
	}).Error
}

// DanhSachPhanHoi trả về hộp thư xác nhận/phản hồi lương cho admin (mới nhất trước).
func (s *LuongService) DanhSachPhanHoi(thang string) ([]models.XacNhanLuong, error) {
	tx := s.db.Preload("NguoiDung.VaiTros").Order("created_at DESC")
	if thang != "" {
		tx = tx.Where("thang = ?", thang)
	}
	var ds []models.XacNhanLuong
	err := tx.Find(&ds).Error
	return ds, err
}

// DemPhanHoiChuaXem đếm số phản hồi (sai lương) admin chưa xem.
func (s *LuongService) DemPhanHoiChuaXem() int64 {
	var n int64
	s.db.Model(&models.XacNhanLuong{}).
		Where("trang_thai = ? AND da_xem = ?", models.XacNhanPhanHoi, false).Count(&n)
	return n
}

// DanhDauDaXem đánh dấu một phản hồi đã xem.
func (s *LuongService) DanhDauDaXem(id string) error {
	return s.db.Model(&models.XacNhanLuong{}).Where("id = ?", id).Update("da_xem", true).Error
}

func chuoiMon(mon, khoa string) string {
	if mon != "" {
		return mon
	}
	return khoa
}

func phongHoacOnline(phong string) string {
	if phong == "" {
		return "Online"
	}
	return "P." + phong
}
