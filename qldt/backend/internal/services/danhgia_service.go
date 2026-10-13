package services

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type DanhGiaService struct {
	db       *gorm.DB
	thongBao *ThongBaoService
}

func NewDanhGiaService(db *gorm.DB, tb *ThongBaoService) *DanhGiaService {
	return &DanhGiaService{db: db, thongBao: tb}
}

func (s *DanhGiaService) Tao(in dto.TaoDanhGiaInput, giaoVienID uuid.UUID) (*models.BaiTapDanhGia, error) {
	dg := models.BaiTapDanhGia{
		HocVienID: uuid.MustParse(in.HocVienID),
		LopHocID:  uuid.MustParse(in.LopHocID),
		Loai:      in.Loai,
		TieuDe:    in.TieuDe,
		NoiDung:   in.NoiDung,
		Diem:      in.Diem,
		Link:      in.Link,
		HanNop:    in.HanNop,
	}
	if giaoVienID != uuid.Nil {
		dg.GiaoVienID = &giaoVienID
	}
	if in.BuoiHocID != "" {
		b := uuid.MustParse(in.BuoiHocID)
		dg.BuoiHocID = &b
	}
	if err := s.db.Create(&dg).Error; err != nil {
		return nil, err
	}
	return &dg, nil
}

func (s *DanhGiaService) LayTheoID(id uuid.UUID) (*models.BaiTapDanhGia, error) {
	var dg models.BaiTapDanhGia
	err := s.db.Preload("HocVien").Preload("LopHoc").First(&dg, "id = ?", id).Error
	if err != nil {
		if errors.Is(err, gorm.ErrRecordNotFound) {
			return nil, ErrKhongTimThay
		}
		return nil, err
	}
	return &dg, nil
}

// DanhSach lọc theo học viên / lớp / loại.
func (s *DanhGiaService) DanhSach(hocVienID, lopID, loai string) ([]models.BaiTapDanhGia, error) {
	tx := s.db.Model(&models.BaiTapDanhGia{}).Preload("HocVien").Preload("LopHoc")
	if hocVienID != "" {
		tx = tx.Where("hoc_vien_id = ?", hocVienID)
	}
	if lopID != "" {
		tx = tx.Where("lop_hoc_id = ?", lopID)
	}
	if loai != "" {
		tx = tx.Where("loai = ?", loai)
	}
	var ds []models.BaiTapDanhGia
	err := tx.Order("created_at DESC").Find(&ds).Error
	return ds, err
}

func (s *DanhGiaService) CapNhat(id uuid.UUID, in dto.CapNhatDanhGiaInput) (*models.BaiTapDanhGia, error) {
	var dg models.BaiTapDanhGia
	if err := s.db.First(&dg, "id = ?", id).Error; err != nil {
		return nil, ErrKhongTimThay
	}
	updates := map[string]interface{}{}
	if in.TieuDe != nil {
		updates["tieu_de"] = *in.TieuDe
	}
	if in.NoiDung != nil {
		updates["noi_dung"] = *in.NoiDung
	}
	if in.Diem != nil {
		updates["diem"] = *in.Diem
	}
	if in.Link != nil {
		updates["link"] = *in.Link
	}
	if in.HanNop != nil {
		updates["han_nop"] = *in.HanNop
	}
	if in.DaNop != nil {
		updates["da_nop"] = *in.DaNop
		if *in.DaNop {
			now := time.Now()
			updates["ngay_nop"] = now
		}
	}
	if err := s.db.Model(&dg).Updates(updates).Error; err != nil {
		return nil, err
	}
	return s.LayTheoID(id)
}

func (s *DanhGiaService) Xoa(id uuid.UUID) error {
	res := s.db.Delete(&models.BaiTapDanhGia{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}

// GuiBaoCaoTienDo gửi báo cáo tiến độ cho phụ huynh của học viên (FR-DG-05).
func (s *DanhGiaService) GuiBaoCaoTienDo(in dto.BaoCaoTienDoInput) (int, error) {
	hvID := uuid.MustParse(in.HocVienID)
	var dem int64
	s.db.Model(&models.HocVien{}).Where("id = ?", hvID).Count(&dem)
	if dem == 0 {
		return 0, ErrKhongTimThay
	}
	n := s.thongBao.GuiChoPhuHuynhCuaHocVien(hvID, models.TBTienDo, in.TieuDe, in.NoiDung,
		map[string]interface{}{"loai": "tien_do", "hoc_vien_id": in.HocVienID})
	return n, nil
}
