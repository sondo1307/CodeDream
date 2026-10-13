package services

import (
	"time"

	"github.com/codedream/qldt-backend/internal/models"
	"gorm.io/gorm"
)

type DashboardService struct {
	db *gorm.DB
}

func NewDashboardService(db *gorm.DB) *DashboardService {
	return &DashboardService{db: db}
}

// TongQuan — số liệu dashboard tổng quan (FR-BC-01).
type TongQuan struct {
	HocVienDangHoc int64   `json:"hoc_vien_dang_hoc"`
	TongHocVien    int64   `json:"tong_hoc_vien"`
	LopDangHoc     int64   `json:"lop_dang_hoc"`
	DoanhThuThang  float64 `json:"doanh_thu_thang"`
	TongCongNo     float64 `json:"tong_cong_no"`
	LeadMoiThang   int64   `json:"lead_moi_thang"`
	TyLeChuyenDoi  float64 `json:"ty_le_chuyen_doi"`
	BuoiHomNay     int64   `json:"buoi_hom_nay"`
}

func (s *DashboardService) TongQuan() (*TongQuan, error) {
	tq := &TongQuan{}

	s.db.Model(&models.HocVien{}).Where("trang_thai = ?", models.HVDangHoc).Count(&tq.HocVienDangHoc)
	s.db.Model(&models.HocVien{}).Count(&tq.TongHocVien)
	s.db.Model(&models.LopHoc{}).Where("trang_thai = ?", models.LopDangHoc).Count(&tq.LopDangHoc)

	now := time.Now()
	dauThang := time.Date(now.Year(), now.Month(), 1, 0, 0, 0, 0, now.Location())

	s.db.Model(&models.ThanhToan{}).
		Where("ngay >= ? AND trang_thai = ?", dauThang, models.TTDaThanhToan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&tq.DoanhThuThang)

	s.db.Model(&models.Lead{}).Where("created_at >= ?", dauThang).Count(&tq.LeadMoiThang)

	// Buổi học hôm nay.
	dauNgay := time.Date(now.Year(), now.Month(), now.Day(), 0, 0, 0, 0, now.Location())
	cuoiNgay := dauNgay.Add(24 * time.Hour)
	s.db.Model(&models.BuoiHoc{}).
		Where("ngay_gio >= ? AND ngay_gio < ?", dauNgay, cuoiNgay).Count(&tq.BuoiHomNay)

	// Tỷ lệ chuyển đổi lead (tổng).
	var tongLead, daChot int64
	s.db.Model(&models.Lead{}).Count(&tongLead)
	s.db.Model(&models.Lead{}).Where("trang_thai = ?", models.LeadChot).Count(&daChot)
	if tongLead > 0 {
		tq.TyLeChuyenDoi = float64(daChot) / float64(tongLead) * 100
	}

	// Tổng công nợ (ước tính: tổng học phí khóa của các ghi danh đang học − đã thu ròng).
	type row struct {
		TongHocPhi float64
	}
	var r row
	s.db.Raw(`
		SELECT COALESCE(SUM(kh.hoc_phi),0) AS tong_hoc_phi
		FROM ghi_danh gd
		JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id
		JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id
		WHERE gd.deleted_at IS NULL AND gd.trang_thai IN (?, ?)`,
		models.GhiDanhDangHoc, models.GhiDanhBaoLuu).Scan(&r)
	var daThu, daHoan float64
	s.db.Model(&models.ThanhToan{}).Where("trang_thai = ?", models.TTDaThanhToan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daThu)
	s.db.Model(&models.ThanhToan{}).Where("trang_thai = ?", models.TTHoan).
		Select("COALESCE(SUM(so_tien),0)").Scan(&daHoan)
	tq.TongCongNo = r.TongHocPhi - (daThu - daHoan)
	if tq.TongCongNo < 0 {
		tq.TongCongNo = 0
	}

	return tq, nil
}

// TuyenSinhTheoNguon — báo cáo tuyển sinh theo nguồn (FR-BC-03).
type TuyenSinhNguon struct {
	Nguon  string `json:"nguon"`
	SoLead int64  `json:"so_lead"`
	DaChot int64  `json:"da_chot"`
}

func (s *DashboardService) TuyenSinhTheoNguon() ([]TuyenSinhNguon, error) {
	var rows []TuyenSinhNguon
	err := s.db.Model(&models.Lead{}).
		Select(`nguon,
			COUNT(*) as so_lead,
			COUNT(*) FILTER (WHERE trang_thai = ?) as da_chot`, models.LeadChot).
		Group("nguon").Scan(&rows).Error
	return rows, err
}
