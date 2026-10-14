package database

import (
	"fmt"
	"log"
	"time"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/models"
	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

// Connect mở kết nối PostgreSQL qua GORM và cấu hình connection pool.
func Connect(cfg *config.Config) (*gorm.DB, error) {
	gormLog := logger.Default.LogMode(logger.Warn)
	if !cfg.IsProduction() {
		gormLog = logger.Default.LogMode(logger.Info)
	}

	db, err := gorm.Open(postgres.Open(cfg.DSN()), &gorm.Config{
		Logger: gormLog,
	})
	if err != nil {
		return nil, fmt.Errorf("không kết nối được PostgreSQL: %w", err)
	}

	sqlDB, err := db.DB()
	if err != nil {
		return nil, err
	}
	sqlDB.SetMaxOpenConns(25)
	sqlDB.SetMaxIdleConns(5)
	sqlDB.SetConnMaxLifetime(time.Hour)

	log.Println("✅ Đã kết nối PostgreSQL")
	return db, nil
}

// AllModels trả về danh sách mọi model để AutoMigrate.
func AllModels() []interface{} {
	return []interface{}{
		&models.VaiTro{},
		&models.NguoiDung{},
		&models.HocVien{},
		&models.PhuHuynh{},
		&models.KhoaHoc{},
		&models.LopHoc{},
		&models.BuoiHoc{},
		&models.GhiDanh{},
		&models.DiemDanh{},
		&models.ThanhToan{},
		&models.BaiTapDanhGia{},
		&models.Lead{},
		&models.ThongBao{},
		&models.ThietBi{},
		&models.DonBaoNghi{},
		&models.XacNhanLuong{},
	}
}

// Migrate chạy AutoMigrate cho toàn bộ model.
func Migrate(db *gorm.DB) error {
	// Bật extension uuid-ossp phòng khi cần (UUID sinh ở app nên không bắt buộc).
	db.Exec(`CREATE EXTENSION IF NOT EXISTS "uuid-ossp"`)

	if err := db.AutoMigrate(AllModels()...); err != nil {
		return fmt.Errorf("AutoMigrate thất bại: %w", err)
	}
	log.Println("✅ Đã migrate schema")
	return nil
}
