package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var ErrKhongTimThay = errors.New("không tìm thấy dữ liệu")

type HocVienService struct {
	db *gorm.DB
}

func NewHocVienService(db *gorm.DB) *HocVienService {
	return &HocVienService{db: db}
}

// Tao tạo hồ sơ học viên, liên kết phụ huynh nếu có (FR-HV-01/02).
func (s *HocVienService) Tao(in dto.TaoHocVienInput) (*models.HocVien, error) {
	hv := models.HocVien{
		HoTen:       in.HoTen,
		NgaySinh:    in.NgaySinh,
		GioiTinh:    in.GioiTinh,
		Truong:      in.Truong,
		SoDienThoai: in.SoDienThoai,
		Email:       in.Email,
		TaiKhoanOJ:  in.TaiKhoanOJ,
		GhiChu:      in.GhiChu,
		TrangThai:   in.TrangThai,
	}
	if hv.TrangThai == "" {
		hv.TrangThai = models.HVTiemNang
	}

	err := s.db.Transaction(func(tx *gorm.DB) error {
		if err := tx.Create(&hv).Error; err != nil {
			return err
		}
		if len(in.PhuHuynhIDs) > 0 {
			var phs []models.PhuHuynh
			ids := parseUUIDs(in.PhuHuynhIDs)
			if err := tx.Where("id IN ?", ids).Find(&phs).Error; err != nil {
				return err
			}
			if err := tx.Model(&hv).Association("PhuHuynhs").Replace(phs); err != nil {
				return err
			}
		}
		// Bố/mẹ nhập trực tiếp cùng hồ sơ.
		if err := s.upsertPhuHuynh(tx, &hv, "bo", in.BoHoTen, in.BoSdt); err != nil {
			return err
		}
		if err := s.upsertPhuHuynh(tx, &hv, "me", in.MeHoTen, in.MeSdt); err != nil {
			return err
		}
		return nil
	})
	if err != nil {
		return nil, err
	}
	return s.LayTheoID(hv.ID)
}

// LayTheoID lấy hồ sơ kèm phụ huynh & lịch sử ghi danh (FR-HV-03).
func (s *HocVienService) LayTheoID(id uuid.UUID) (*models.HocVien, error) {
	var hv models.HocVien
	err := s.db.
		Preload("PhuHuynhs").
		Preload("GhiDanhs.LopHoc.KhoaHoc").
		First(&hv, "id = ?", id).Error
	if err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &hv, nil
}

// DanhSach tìm kiếm, lọc, phân trang (FR-HV-04).
func (s *HocVienService) DanhSach(q dto.LocHocVienQuery) ([]models.HocVien, int64, error) {
	if q.Trang < 1 {
		q.Trang = 1
	}
	if q.KichThuoc < 1 || q.KichThuoc > 200 {
		q.KichThuoc = 20
	}

	tx := s.db.Model(&models.HocVien{})
	if q.TuKhoa != "" {
		kw := "%" + q.TuKhoa + "%"
		// Tìm trên mọi trường của học viên + thông tin phụ huynh liên kết.
		phSub := s.db.Table("hocvien_phuhuynh hp").
			Select("hp.hoc_vien_id").
			Joins("JOIN phu_huynh ph ON ph.id = hp.phu_huynh_id").
			Where("ph.ho_ten ILIKE ? OR ph.so_dien_thoai ILIKE ? OR ph.email ILIKE ?", kw, kw, kw)
		tx = tx.Where(
			"ho_ten ILIKE ? OR so_dien_thoai ILIKE ? OR email ILIKE ? OR tai_khoan_oj ILIKE ? OR truong ILIKE ? OR id IN (?)",
			kw, kw, kw, kw, kw, phSub,
		)
	}
	if q.TrangThai != "" {
		tx = tx.Where("trang_thai = ?", q.TrangThai)
	}
	// Scope theo vai trò: chỉ học viên có ghi danh trong lớp của GV/quản lý.
	if q.ScopeGiaoVienID != "" || q.ScopeQuanLyID != "" {
		sub := s.db.Table("ghi_danh gd").
			Select("gd.hoc_vien_id").
			Joins("JOIN lop_hoc lh ON lh.id = gd.lop_hoc_id").
			Where("gd.deleted_at IS NULL")
		if q.ScopeGiaoVienID != "" {
			sub = sub.Where("lh.giao_vien_id = ?", q.ScopeGiaoVienID)
		}
		if q.ScopeQuanLyID != "" {
			sub = sub.Where("lh.quan_ly_id = ?", q.ScopeQuanLyID)
		}
		tx = tx.Where("id IN (?)", sub)
	}

	var tong int64
	if err := tx.Count(&tong).Error; err != nil {
		return nil, 0, err
	}

	var ds []models.HocVien
	err := tx.Preload("PhuHuynhs").
		Order("created_at DESC").
		Limit(q.KichThuoc).
		Offset((q.Trang - 1) * q.KichThuoc).
		Find(&ds).Error
	return ds, tong, err
}

// CapNhat cập nhật các trường được gửi (FR-HV-01/05).
func (s *HocVienService) CapNhat(id uuid.UUID, in dto.CapNhatHocVienInput) (*models.HocVien, error) {
	var hv models.HocVien
	if err := s.db.First(&hv, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}

	updates := map[string]interface{}{}
	if in.HoTen != nil {
		updates["ho_ten"] = *in.HoTen
	}
	if in.NgaySinh != nil {
		updates["ngay_sinh"] = *in.NgaySinh
	}
	if in.GioiTinh != nil {
		updates["gioi_tinh"] = *in.GioiTinh
	}
	if in.Truong != nil {
		updates["truong"] = *in.Truong
	}
	if in.SoDienThoai != nil {
		updates["so_dien_thoai"] = *in.SoDienThoai
	}
	if in.Email != nil {
		updates["email"] = *in.Email
	}
	if in.TaiKhoanOJ != nil {
		updates["tai_khoan_oj"] = *in.TaiKhoanOJ
	}
	if in.GhiChu != nil {
		updates["ghi_chu"] = *in.GhiChu
	}
	if in.TrangThai != nil {
		updates["trang_thai"] = *in.TrangThai
	}
	updates["updated_at"] = time.Now()

	err := s.db.Transaction(func(tx *gorm.DB) error {
		if err := tx.Model(&hv).Updates(updates).Error; err != nil {
			return err
		}
		if in.BoHoTen != nil || in.BoSdt != nil {
			if err := s.upsertPhuHuynh(tx, &hv, "bo", strVal(in.BoHoTen), strVal(in.BoSdt)); err != nil {
				return err
			}
		}
		if in.MeHoTen != nil || in.MeSdt != nil {
			if err := s.upsertPhuHuynh(tx, &hv, "me", strVal(in.MeHoTen), strVal(in.MeSdt)); err != nil {
				return err
			}
		}
		return nil
	})
	if err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

// upsertPhuHuynh tạo mới hoặc cập nhật phụ huynh (bố/mẹ) liên kết với học viên.
// Bỏ qua nếu cả tên và sđt đều rỗng.
func (s *HocVienService) upsertPhuHuynh(tx *gorm.DB, hv *models.HocVien, quanHe, hoTen, sdt string) error {
	if hoTen == "" && sdt == "" {
		return nil
	}
	var existing models.PhuHuynh
	err := tx.Model(&models.PhuHuynh{}).
		Joins("JOIN hocvien_phuhuynh hp ON hp.phu_huynh_id = phu_huynh.id").
		Where("hp.hoc_vien_id = ? AND phu_huynh.quan_he = ?", hv.ID, quanHe).
		First(&existing).Error
	if err == nil {
		return tx.Model(&existing).Updates(map[string]interface{}{
			"ho_ten": hoTen, "so_dien_thoai": sdt,
		}).Error
	}
	if !errors.Is(err, gorm.ErrRecordNotFound) {
		return err
	}
	ph := models.PhuHuynh{HoTen: hoTen, SoDienThoai: sdt, QuanHe: quanHe}
	if err := tx.Create(&ph).Error; err != nil {
		return err
	}
	return tx.Model(hv).Association("PhuHuynhs").Append(&ph)
}

func strVal(p *string) string {
	if p == nil {
		return ""
	}
	return *p
}

// Xoa xóa mềm hồ sơ học viên.
func (s *HocVienService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.HocVien{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}

func parseUUIDs(ss []string) []uuid.UUID {
	out := make([]uuid.UUID, 0, len(ss))
	for _, s := range ss {
		if id, err := uuid.Parse(s); err == nil {
			out = append(out, id)
		}
	}
	return out
}
