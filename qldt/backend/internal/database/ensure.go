package database

import (
	"fmt"
	"log"

	"github.com/codedream/qldt-backend/internal/config"
	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

// EnsureDatabase tạo database đích nếu chưa tồn tại, bằng cách kết nối vào
// database hệ thống "postgres" rồi CREATE DATABASE. Nhờ vậy không cần client
// tool (psql/createdb) cài sẵn trên máy.
func EnsureDatabase(cfg *config.Config) error {
	adminDSN := fmt.Sprintf(
		"host=%s port=%s user=%s password=%s dbname=postgres sslmode=%s TimeZone=Asia/Ho_Chi_Minh",
		cfg.DBHost, cfg.DBPort, cfg.DBUser, cfg.DBPassword, cfg.DBSSLMode,
	)
	admin, err := gorm.Open(postgres.Open(adminDSN), &gorm.Config{
		Logger: logger.Default.LogMode(logger.Silent),
	})
	if err != nil {
		return fmt.Errorf("không kết nối database quản trị 'postgres': %w", err)
	}
	defer func() {
		if sqlDB, e := admin.DB(); e == nil {
			_ = sqlDB.Close()
		}
	}()

	var tonTai bool
	if err := admin.Raw("SELECT EXISTS(SELECT 1 FROM pg_database WHERE datname = ?)", cfg.DBName).
		Scan(&tonTai).Error; err != nil {
		return err
	}
	if tonTai {
		return nil
	}

	// Tên database an toàn (chỉ chữ/số/gạch dưới) nên nối trực tiếp được.
	if err := admin.Exec(fmt.Sprintf(`CREATE DATABASE "%s"`, cfg.DBName)).Error; err != nil {
		return fmt.Errorf("không tạo được database %s: %w", cfg.DBName, err)
	}
	log.Printf("✅ Đã tạo database '%s'", cfg.DBName)
	return nil
}
