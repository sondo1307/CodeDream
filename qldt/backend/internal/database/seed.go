package database

import (
	"log"
	"os"

	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"gorm.io/gorm"
)

// Seed khởi tạo dữ liệu nền: vai trò mặc định + tài khoản admin đầu tiên.
// Idempotent — chạy nhiều lần không tạo trùng.
func Seed(db *gorm.DB) error {
	if err := seedVaiTro(db); err != nil {
		return err
	}
	return seedAdmin(db)
}

// seedVaiTro tạo/cập nhật 7 vai trò mặc định theo ma trận phân quyền (SRS mục 7).
func seedVaiTro(db *gorm.DB) error {
	for _, vt := range models.DanhSachVaiTroMacDinh() {
		var ton models.VaiTro
		err := db.Where("ma = ?", vt.Ma).First(&ton).Error
		if err == gorm.ErrRecordNotFound {
			if err := db.Create(&vt).Error; err != nil {
				return err
			}
			log.Printf("  + Tạo vai trò: %s (%s)", vt.Ten, vt.Ma)
		} else if err == nil {
			// Cập nhật lại bộ quyền để đồng bộ khi ma trận thay đổi.
			ton.Ten = vt.Ten
			ton.MoTa = vt.MoTa
			ton.Quyen = vt.Quyen
			ton.HeThong = vt.HeThong
			if err := db.Save(&ton).Error; err != nil {
				return err
			}
		} else {
			return err
		}
	}
	return nil
}

// seedAdmin tạo tài khoản admin đầu tiên nếu chưa có admin nào.
// Lấy thông tin từ biến môi trường ADMIN_PHONE / ADMIN_PASSWORD (mặc định dev).
func seedAdmin(db *gorm.DB) error {
	var vtAdmin models.VaiTro
	if err := db.Where("ma = ?", models.RoleAdmin).First(&vtAdmin).Error; err != nil {
		return err
	}

	phone := getenv("ADMIN_PHONE", "0900000000")
	var dem int64
	db.Model(&models.NguoiDung{}).Where("so_dien_thoai = ?", phone).Count(&dem)
	if dem > 0 {
		return nil // đã có admin
	}

	pass := getenv("ADMIN_PASSWORD", "admin123")
	hash, err := utils.HashMatKhau(pass)
	if err != nil {
		return err
	}
	admin := models.NguoiDung{
		HoTen:       getenv("ADMIN_NAME", "Quản trị viên"),
		SoDienThoai: phone,
		Email:       getenv("ADMIN_EMAIL", "admin@codedream.edu.vn"),
		MatKhau:     hash,
		TrangThai:   models.UserStatusActive,
		VaiTros:     []models.VaiTro{vtAdmin},
	}
	if err := db.Create(&admin).Error; err != nil {
		return err
	}
	log.Printf("  + Tạo admin: %s / mật khẩu: %s (ĐỔI NGAY sau khi đăng nhập!)", phone, pass)
	return nil
}

func getenv(k, def string) string {
	if v := os.Getenv(k); v != "" {
		return v
	}
	return def
}
