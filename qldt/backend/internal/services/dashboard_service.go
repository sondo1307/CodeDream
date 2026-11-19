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

// TongQuan tính số liệu tổng quan, có scope theo vai trò: quản lý/GV chỉ thấy
// số liệu các lớp của mình (truyền quanLyID hoặc giaoVienID; rỗng = toàn trung tâm).
func (s *DashboardService) TongQuan(quanLyID, giaoVienID string) (*TongQuan, error) {
	tq := &TongQuan{}
	scoped := quanLyID != "" || giaoVienID != ""
	cond := "lh.giao_vien_id = ?"
	var args []interface{}
	if quanLyID != "" {
		cond, args = "lh.quan_ly_id = ?", []interface{}{quanLyID}
	} else if giaoVienID != "" {
		cond, args = "lh.giao_vien_id = ?", []interface{}{giaoVienID}
	}
	apScope := func(tx *gorm.DB) *gorm.DB {
		if scoped {
			return tx.Where(cond, args...)
		}
		return tx
	}

	now := time.Now()
	dauThang := time.Date(now.Year(), now.Month(), 1, 0, 0, 0, 0, now.Location())
	dauNgay := time.Date(now.Year(), now.Month(), now.Day(), 0, 0, 0, 0, now.Location())
	cuoiNgay := dauNgay.Add(24 * time.Hour)

	// Lớp đang học.
	apScope(s.db.Table("lop_hoc lh").Where("lh.deleted_at IS NULL AND lh.trang_thai = ?", models.LopDangHoc)).
		Count(&tq.LopDangHoc)

	// Buổi học hôm nay.
	apScope(s.db.Table("buoi_hoc bh").Joins("JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id").
		Where("bh.deleted_at IS NULL AND bh.ngay_gio >= ? AND bh.ngay_gio < ?", dauNgay, cuoiNgay)).
		Count(&tq.BuoiHomNay)

	// Học viên.
	if scoped {
		apScope(s.db.Table("ghi_danh gd").Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
			Where("gd.deleted_at IS NULL")).Distinct("gd.hoc_vien_id").Count(&tq.TongHocVien)
		apScope(s.db.Table("ghi_danh gd").
			Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
			Joins("JOIN hoc_vien hv ON hv.id = gd.hoc_vien_id").
			Where("gd.deleted_at IS NULL AND hv.deleted_at IS NULL AND hv.trang_thai = ?", models.HVDangHoc)).
			Distinct("gd.hoc_vien_id").Count(&tq.HocVienDangHoc)
	} else {
		s.db.Model(&models.HocVien{}).Count(&tq.TongHocVien)
		s.db.Model(&models.HocVien{}).Where("trang_thai = ?", models.HVDangHoc).Count(&tq.HocVienDangHoc)
	}

	// Doanh thu tháng (qua ghi_danh -> lớp).
	apScope(s.db.Table("thanh_toan tt").
		Joins("JOIN ghi_danh gd ON gd.id = tt.ghi_danh_id").
		Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
		Where("tt.ngay >= ? AND tt.trang_thai = ?", dauThang, models.TTDaThanhToan)).
		Select("COALESCE(SUM(tt.so_tien),0)").Scan(&tq.DoanhThuThang)

	// Tổng công nợ = tổng học phí khóa (ghi danh đang học/bảo lưu) − đã thu ròng.
	var tongHP, daThu, daHoan float64
	apScope(s.db.Table("ghi_danh gd").
		Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
		Joins("JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id").
		Where("gd.deleted_at IS NULL AND gd.trang_thai IN ?", []string{models.GhiDanhDangHoc, models.GhiDanhBaoLuu})).
		Select("COALESCE(SUM(kh.hoc_phi),0)").Scan(&tongHP)
	apScope(s.db.Table("thanh_toan tt").
		Joins("JOIN ghi_danh gd ON gd.id = tt.ghi_danh_id").
		Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
		Where("tt.trang_thai = ?", models.TTDaThanhToan)).
		Select("COALESCE(SUM(tt.so_tien),0)").Scan(&daThu)
	apScope(s.db.Table("thanh_toan tt").
		Joins("JOIN ghi_danh gd ON gd.id = tt.ghi_danh_id").
		Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
		Where("tt.trang_thai = ?", models.TTHoan)).
		Select("COALESCE(SUM(tt.so_tien),0)").Scan(&daHoan)
	tq.TongCongNo = tongHP - (daThu - daHoan)
	if tq.TongCongNo < 0 {
		tq.TongCongNo = 0
	}

	// Lead (CRM) — toàn trung tâm (không gắn với lớp).
	s.db.Model(&models.Lead{}).Where("created_at >= ?", dauThang).Count(&tq.LeadMoiThang)
	var tongLead, daChot int64
	s.db.Model(&models.Lead{}).Count(&tongLead)
	s.db.Model(&models.Lead{}).Where("trang_thai = ?", models.LeadChot).Count(&daChot)
	if tongLead > 0 {
		tq.TyLeChuyenDoi = float64(daChot) / float64(tongLead) * 100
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
