package services

import (
	"errors"
	"fmt"
	"strconv"
	"strings"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type TaiChinhService struct {
	db       *gorm.DB
	thongBao *ThongBaoService
}

func NewTaiChinhService(db *gorm.DB, tb *ThongBaoService) *TaiChinhService {
	return &TaiChinhService{db: db, thongBao: tb}
}

// GhiNhanThanhToan ghi nhận thu học phí cho một ghi danh (FR-TC-03).
func (s *TaiChinhService) GhiNhanThanhToan(in dto.GhiNhanThanhToanInput, nguoiThuID uuid.UUID) (*models.ThanhToan, error) {
	gdID := uuid.MustParse(in.GhiDanhID)
	var dem int64
	s.db.Model(&models.GhiDanh{}).Where("id = ?", gdID).Count(&dem)
	if dem == 0 {
		return nil, errors.New("ghi danh không tồn tại")
	}
	ngay := time.Now()
	if in.Ngay != nil {
		ngay = *in.Ngay
	}
	tt := models.ThanhToan{
		GhiDanhID:  gdID,
		SoTien:     in.SoTien,
		Ngay:       ngay,
		PhuongThuc: in.PhuongThuc,
		TrangThai:  models.TTDaThanhToan,
		MaGiaoDich: in.MaGiaoDich,
		GhiChu:     in.GhiChu,
	}
	if nguoiThuID != uuid.Nil {
		tt.NguoiThuID = &nguoiThuID
	}
	if err := s.db.Create(&tt).Error; err != nil {
		return nil, err
	}
	return &tt, nil
}

// HoanPhi ghi nhận hoàn học phí (FR-TC-05).
func (s *TaiChinhService) HoanPhi(in dto.HoanPhiInput) (*models.ThanhToan, error) {
	gdID := uuid.MustParse(in.GhiDanhID)
	tt := models.ThanhToan{
		GhiDanhID:  gdID,
		SoTien:     in.SoTien,
		Ngay:       time.Now(),
		PhuongThuc: models.TTTienMat,
		TrangThai:  models.TTHoan,
		GhiChu:     in.GhiChu,
	}
	if err := s.db.Create(&tt).Error; err != nil {
		return nil, err
	}
	// Đánh dấu ghi danh bảo lưu.
	s.db.Model(&models.GhiDanh{}).Where("id = ?", gdID).Update("trang_thai", models.GhiDanhBaoLuu)
	return &tt, nil
}

// CongNo — tình trạng công nợ của một ghi danh.
type CongNo struct {
	GhiDanhID   uuid.UUID `json:"ghi_danh_id"`
	HocVienID   uuid.UUID `json:"hoc_vien_id"`
	HocVien     string    `json:"hoc_vien"`
	LopHoc      string    `json:"lop_hoc"`
	HocPhi      float64   `json:"hoc_phi"`
	DaThanhToan float64   `json:"da_thanh_toan"`
	DaHoan      float64   `json:"da_hoan"`
	ConNo       float64   `json:"con_no"`
}

// CongNoTheoGhiDanh tính công nợ 1 ghi danh = học phí khóa − (đã thu − đã hoàn).
func (s *TaiChinhService) CongNoTheoGhiDanh(gdID uuid.UUID) (*CongNo, error) {
	var gd models.GhiDanh
	err := s.db.Preload("HocVien").Preload("LopHoc.KhoaHoc").First(&gd, "id = ?", gdID).Error
	if err != nil {
		return nil, ErrKhongTimThay
	}
	return s.tinhCongNo(gd), nil
}

func (s *TaiChinhService) tinhCongNo(gd models.GhiDanh) *CongNo {
	var hocPhi float64
	if gd.LopHoc != nil && gd.LopHoc.KhoaHoc != nil {
		hocPhi = gd.LopHoc.KhoaHoc.HocPhi
	}
	var daThu, daHoan float64
	s.db.Model(&models.ThanhToan{}).
		Where("ghi_danh_id = ? AND trang_thai = ?", gd.ID, models.TTDaThanhToan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daThu)
	s.db.Model(&models.ThanhToan{}).
		Where("ghi_danh_id = ? AND trang_thai = ?", gd.ID, models.TTHoan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daHoan)

	cn := &CongNo{
		GhiDanhID:   gd.ID,
		HocVienID:   gd.HocVienID,
		HocPhi:      hocPhi,
		DaThanhToan: daThu,
		DaHoan:      daHoan,
		ConNo:       hocPhi - (daThu - daHoan),
	}
	if gd.HocVien != nil {
		cn.HocVien = gd.HocVien.HoTen
	}
	if gd.LopHoc != nil {
		cn.LopHoc = gd.LopHoc.Ten
	}
	return cn
}

// DanhSachCongNo liệt kê công nợ còn > 0 (FR-TC-04).
// quanLyID/giaoVienID rỗng = toàn trung tâm; có giá trị = chỉ lớp của người đó.
func (s *TaiChinhService) DanhSachCongNo(chiConNo bool, quanLyID, giaoVienID string) ([]CongNo, error) {
	tx := s.db.Preload("HocVien").Preload("LopHoc.KhoaHoc").
		Where("ghi_danh.trang_thai IN ?", []string{models.GhiDanhDangHoc, models.GhiDanhBaoLuu})
	if quanLyID != "" || giaoVienID != "" {
		tx = tx.Joins("JOIN lop_hoc lh ON lh.id = ghi_danh.lop_hoc_id")
		if quanLyID != "" {
			tx = tx.Where("lh.quan_ly_id = ?", quanLyID)
		}
		if giaoVienID != "" {
			tx = tx.Where("lh.giao_vien_id = ?", giaoVienID)
		}
	}
	var gds []models.GhiDanh
	err := tx.Find(&gds).Error
	if err != nil {
		return nil, err
	}
	var out []CongNo
	for _, gd := range gds {
		cn := s.tinhCongNo(gd)
		if chiConNo && cn.ConNo <= 0 {
			continue
		}
		out = append(out, *cn)
	}
	return out, nil
}

// DanhSachThanhToan liệt kê lịch sử thanh toán của 1 ghi danh.
func (s *TaiChinhService) DanhSachThanhToan(gdID uuid.UUID) ([]models.ThanhToan, error) {
	var ds []models.ThanhToan
	err := s.db.Where("ghi_danh_id = ?", gdID).Order("ngay DESC").Find(&ds).Error
	return ds, err
}

// NhacPhiTuDong gửi thông báo nhắc phí tới phụ huynh các ghi danh còn nợ (FR-TC-04).
func (s *TaiChinhService) NhacPhiTuDong() (int, error) {
	ds, err := s.DanhSachCongNo(true, "", "")
	if err != nil {
		return 0, err
	}
	dem := 0
	for _, cn := range ds {
		n := s.thongBao.GuiChoPhuHuynhCuaHocVien(cn.HocVienID, models.TBNhacPhi,
			"Nhắc học phí",
			fmt.Sprintf("Lớp %s còn nợ học phí %s₫. Vui lòng thanh toán giúp trung tâm.",
				cn.LopHoc, formatTien(cn.ConNo)),
			map[string]interface{}{"loai": "nhac_phi", "ghi_danh_id": cn.GhiDanhID.String()},
		)
		if n > 0 {
			dem++
		}
	}
	return dem, nil
}

// BaoCaoDoanhThu — tổng hợp doanh thu & công nợ theo kỳ (FR-BC-02).
type BaoCaoDoanhThu struct {
	Tu           time.Time `json:"tu"`
	Den          time.Time `json:"den"`
	TongDoanhThu float64   `json:"tong_doanh_thu"`
	TongHoan     float64   `json:"tong_hoan"`
	ThucThu      float64   `json:"thuc_thu"`
	SoGiaoDich   int64     `json:"so_giao_dich"`
}

func (s *TaiChinhService) DoanhThuTheoKy(tu, den time.Time) (*BaoCaoDoanhThu, error) {
	bc := &BaoCaoDoanhThu{Tu: tu, Den: den}
	s.db.Model(&models.ThanhToan{}).
		Where("ngay BETWEEN ? AND ? AND trang_thai = ?", tu, den, models.TTDaThanhToan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&bc.TongDoanhThu)
	s.db.Model(&models.ThanhToan{}).
		Where("ngay BETWEEN ? AND ? AND trang_thai = ?", tu, den, models.TTHoan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&bc.TongHoan)
	s.db.Model(&models.ThanhToan{}).
		Where("ngay BETWEEN ? AND ?", tu, den).Count(&bc.SoGiaoDich)
	bc.ThucThu = bc.TongDoanhThu - bc.TongHoan
	return bc, nil
}

// TongQuanTaiChinh — báo cáo tài chính tổng quan của tháng.
type TongQuanTaiChinh struct {
	Thang        string  `json:"thang"`
	TongThu      float64 `json:"tong_thu"`       // doanh thu đã thu trong tháng
	TongHoan     float64 `json:"tong_hoan"`      // hoàn phí trong tháng
	ThucThu      float64 `json:"thuc_thu"`       // thu ròng
	TongChiLuong float64 `json:"tong_chi_luong"` // lương GV phải trả trong tháng
	TongChi      float64 `json:"tong_chi"`       // tổng chi (hiện = lương; mở rộng sau)
	LoiNhuan     float64 `json:"loi_nhuan"`      // thực thu − tổng chi
	TongCongNo   float64 `json:"tong_cong_no"`   // công nợ phải thu (hiện tại)
	SoGiaoDich   int64   `json:"so_giao_dich"`
	SoBuoiDay    int64   `json:"so_buoi_day"`
}

func (s *TaiChinhService) TongQuanThang(tu, den time.Time) (*TongQuanTaiChinh, error) {
	dt, _ := s.DoanhThuTheoKy(tu, den)
	tq := &TongQuanTaiChinh{
		Thang:      tu.Format("2006-01"),
		TongThu:    dt.TongDoanhThu,
		TongHoan:   dt.TongHoan,
		ThucThu:    dt.ThucThu,
		SoGiaoDich: dt.SoGiaoDich,
	}

	// Lương GV phải trả = tổng đơn giá của GV hiệu lực trên các buổi đã dạy trong tháng.
	s.db.Raw(`
		SELECT COALESCE(SUM(nd.luong_moi_buoi),0)
		FROM buoi_hoc bh
		JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id
		JOIN nguoi_dung nd ON nd.id = COALESCE(bh.giao_vien_thay_id, lh.giao_vien_id)
		WHERE bh.deleted_at IS NULL AND bh.ngay_gio >= ? AND bh.ngay_gio < ?
		  AND bh.trang_thai IN (?, ?)`,
		tu, den, models.BuoiDaDay, models.BuoiDayBu).Scan(&tq.TongChiLuong)
	s.db.Model(&models.BuoiHoc{}).
		Where("ngay_gio >= ? AND ngay_gio < ? AND trang_thai IN ?", tu, den,
			[]string{models.BuoiDaDay, models.BuoiDayBu}).Count(&tq.SoBuoiDay)

	tq.TongChi = tq.TongChiLuong
	tq.LoiNhuan = tq.ThucThu - tq.TongChi

	// Công nợ phải thu hiện tại (toàn trung tâm).
	var tongHP, daThu, daHoan float64
	s.db.Table("ghi_danh gd").
		Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
		Joins("JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id").
		Where("gd.deleted_at IS NULL AND gd.trang_thai IN ?", []string{models.GhiDanhDangHoc, models.GhiDanhBaoLuu}).
		Select("COALESCE(SUM(kh.hoc_phi),0)").Scan(&tongHP)
	s.db.Model(&models.ThanhToan{}).Where("trang_thai = ?", models.TTDaThanhToan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daThu)
	s.db.Model(&models.ThanhToan{}).Where("trang_thai = ?", models.TTHoan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daHoan)
	tq.TongCongNo = tongHP - (daThu - daHoan)
	if tq.TongCongNo < 0 {
		tq.TongCongNo = 0
	}

	return tq, nil
}

// DanhSachThanhToanThang — các giao dịch thu trong tháng (cho tab Thu).
func (s *TaiChinhService) DanhSachThanhToanThang(tu, den time.Time) ([]models.ThanhToan, error) {
	var ds []models.ThanhToan
	err := s.db.
		Preload("GhiDanh.HocVien").Preload("GhiDanh.LopHoc").
		Where("ngay >= ? AND ngay < ?", tu, den).
		Order("ngay DESC").Find(&ds).Error
	return ds, err
}

// formatTien định dạng số tiền nguyên với dấu chấm ngăn cách hàng nghìn.
func formatTien(v float64) string {
	n := int64(v)
	neg := n < 0
	if neg {
		n = -n
	}
	s := strconv.FormatInt(n, 10)
	var parts []string
	for len(s) > 3 {
		parts = append([]string{s[len(s)-3:]}, parts...)
		s = s[:len(s)-3]
	}
	parts = append([]string{s}, parts...)
	res := strings.Join(parts, ".")
	if neg {
		res = "-" + res
	}
	return res
}
