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
