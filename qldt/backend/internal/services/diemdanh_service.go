package services

import (
	"fmt"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
	"gorm.io/gorm/clause"
)

type DiemDanhService struct {
	db       *gorm.DB
	thongBao *ThongBaoService
}

func NewDiemDanhService(db *gorm.DB, tb *ThongBaoService) *DiemDanhService {
	return &DiemDanhService{db: db, thongBao: tb}
}

// DiemDanhBuoi ghi điểm danh cả buổi (upsert theo buổi+học viên) và lưu nội dung
// đã dạy. Tự động báo phụ huynh khi học sinh vắng (FR-DD-01/02/03).
func (s *DiemDanhService) DiemDanhBuoi(buoiID uuid.UUID, in dto.DiemDanhBuoiInput) ([]models.DiemDanh, error) {
	var buoi models.BuoiHoc
	if err := s.db.Preload("LopHoc.KhoaHoc").First(&buoi, "id = ?", buoiID).Error; err != nil {
		return nil, ErrKhongTimThay
	}

	var ketQua []models.DiemDanh
	var vangDS []uuid.UUID

	err := s.db.Transaction(func(tx *gorm.DB) error {
		for _, item := range in.Items {
			hvID, err := uuid.Parse(item.HocVienID)
			if err != nil {
				return fmt.Errorf("hoc_vien_id không hợp lệ: %s", item.HocVienID)
			}
			dd := models.DiemDanh{
				BuoiHocID: buoiID,
				HocVienID: hvID,
				TrangThai: item.TrangThai,
				GhiChu:    item.GhiChu,
			}
			if item.TrangThai == models.DiemDanhCoMat || item.TrangThai == models.DiemDanhTre {
				now := time.Now()
				dd.GioVao = &now
			}
			// Upsert theo ràng buộc unique (buoi_hoc_id, hoc_vien_id).
			if err := tx.Clauses(clause.OnConflict{
				Columns:   []clause.Column{{Name: "buoi_hoc_id"}, {Name: "hoc_vien_id"}},
				DoUpdates: clause.AssignmentColumns([]string{"trang_thai", "ghi_chu", "gio_vao", "updated_at"}),
			}).Create(&dd).Error; err != nil {
				return err
			}
			ketQua = append(ketQua, dd)
			if item.TrangThai == models.DiemDanhVang {
				vangDS = append(vangDS, hvID)
			}
		}
		// Lưu nội dung đã dạy + đánh dấu buổi đã dạy.
		updates := map[string]interface{}{"trang_thai": models.BuoiDaDay}
		if in.NoiDung != "" {
			updates["noi_dung"] = in.NoiDung
		}
		return tx.Model(&models.BuoiHoc{}).Where("id = ?", buoiID).Updates(updates).Error
	})
	if err != nil {
		return nil, err
	}

	// Tự động báo phụ huynh các học sinh vắng (ngoài transaction).
	s.baoVang(buoi, vangDS)
	return ketQua, nil
}

func (s *DiemDanhService) baoVang(buoi models.BuoiHoc, vangDS []uuid.UUID) {
	if s.thongBao == nil || len(vangDS) == 0 {
		return
	}
	tenLop := ""
	if buoi.LopHoc != nil {
		tenLop = buoi.LopHoc.Ten
	}
	ngay := buoi.NgayGio.In(vnLoc).Format("15:04 02/01/2006")
	for _, hvID := range vangDS {
		s.thongBao.GuiChoPhuHuynhCuaHocVien(hvID, models.TBVang,
			"Con vắng mặt buổi học",
			fmt.Sprintf("Học sinh vắng buổi học lớp %s lúc %s.", tenLop, ngay),
			map[string]interface{}{"loai": "diem_danh", "buoi_hoc_id": buoi.ID.String()},
		)
	}
}

// DanhSachTheoBuoi lấy điểm danh của một buổi.
func (s *DiemDanhService) DanhSachTheoBuoi(buoiID uuid.UUID) ([]models.DiemDanh, error) {
	var ds []models.DiemDanh
	err := s.db.Preload("HocVien").Where("buoi_hoc_id = ?", buoiID).Find(&ds).Error
	return ds, err
}

// ThongKeChuyenCan — thống kê chuyên cần (FR-DD-04).
type ThongKeChuyenCan struct {
	TongBuoi int     `json:"tong_buoi"`
	CoMat    int     `json:"co_mat"`
	Vang     int     `json:"vang"`
	Tre      int     `json:"tre"`
	CoPhep   int     `json:"co_phep"`
	TyLe     float64 `json:"ty_le_chuyen_can"` // % (co_mat+tre)/tong
}

// ThongKeTheoHocVien tính chuyên cần của một học viên (toàn bộ hoặc theo lớp).
func (s *DiemDanhService) ThongKeTheoHocVien(hvID uuid.UUID, lopID *uuid.UUID) (*ThongKeChuyenCan, error) {
	tx := s.db.Model(&models.DiemDanh{}).
		Joins("JOIN buoi_hoc bh ON bh.id = diem_danh.buoi_hoc_id").
		Where("diem_danh.hoc_vien_id = ?", hvID)
	if lopID != nil {
		tx = tx.Where("bh.lop_hoc_id = ?", *lopID)
	}

	type row struct {
		TrangThai string
		SL        int
	}
	var rows []row
	if err := tx.Select("diem_danh.trang_thai as trang_thai, COUNT(*) as sl").
		Group("diem_danh.trang_thai").Scan(&rows).Error; err != nil {
		return nil, err
	}
	tk := &ThongKeChuyenCan{}
	for _, r := range rows {
		switch r.TrangThai {
		case models.DiemDanhCoMat:
			tk.CoMat = r.SL
		case models.DiemDanhVang:
			tk.Vang = r.SL
		case models.DiemDanhTre:
			tk.Tre = r.SL
		case models.DiemDanhPhep:
			tk.CoPhep = r.SL
		}
	}
	tk.TongBuoi = tk.CoMat + tk.Vang + tk.Tre + tk.CoPhep
	if tk.TongBuoi > 0 {
		tk.TyLe = float64(tk.CoMat+tk.Tre) / float64(tk.TongBuoi) * 100
	}
	return tk, nil
}

// ThongKeTheoLop tổng hợp chuyên cần toàn lớp.
func (s *DiemDanhService) ThongKeTheoLop(lopID uuid.UUID) (map[string]*ThongKeChuyenCan, error) {
	var gds []models.GhiDanh
	if err := s.db.Preload("HocVien").Where("lop_hoc_id = ?", lopID).Find(&gds).Error; err != nil {
		return nil, err
	}
	out := map[string]*ThongKeChuyenCan{}
	for _, gd := range gds {
		tk, err := s.ThongKeTheoHocVien(gd.HocVienID, &lopID)
		if err != nil {
			return nil, err
		}
		ten := gd.HocVienID.String()
		if gd.HocVien != nil {
			ten = gd.HocVien.HoTen
		}
		out[ten] = tk
	}
	return out, nil
}
