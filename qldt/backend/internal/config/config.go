package config

import (
	"fmt"
	"os"
	"strconv"
	"time"

	"github.com/joho/godotenv"
)

// Config gom toàn bộ cấu hình ứng dụng, nạp từ biến môi trường / file .env.
type Config struct {
	AppEnv  string
	AppPort string

	DBHost     string
	DBPort     string
	DBUser     string
	DBPassword string
	DBName     string
	DBSSLMode  string

	JWTSecret         string
	JWTExpireHours    int
	RefreshExpireDays int

	CORSOrigins string
}

// Load đọc file .env (nếu có) rồi trả về Config.
func Load() *Config {
	// Không bắt buộc có .env (production dùng biến môi trường thật).
	_ = godotenv.Load()

	return &Config{
		AppEnv:  getEnv("APP_ENV", "development"),
		AppPort: getEnv("APP_PORT", "8080"),

		DBHost:     getEnv("DB_HOST", "localhost"),
		DBPort:     getEnv("DB_PORT", "5432"),
		DBUser:     getEnv("DB_USER", "postgres"),
		DBPassword: getEnv("DB_PASSWORD", "postgres"),
		DBName:     getEnv("DB_NAME", "codedream_qldt"),
		DBSSLMode:  getEnv("DB_SSLMODE", "disable"),

		JWTSecret:         getEnv("JWT_SECRET", "doi-secret-nay-trong-production"),
		JWTExpireHours:    getEnvInt("JWT_EXPIRE_HOURS", 24),
		RefreshExpireDays: getEnvInt("REFRESH_EXPIRE_DAYS", 30),

		CORSOrigins: getEnv("CORS_ORIGINS", "*"),
	}
}

// DSN tạo chuỗi kết nối PostgreSQL cho GORM.
func (c *Config) DSN() string {
	return fmt.Sprintf(
		"host=%s port=%s user=%s password=%s dbname=%s sslmode=%s TimeZone=Asia/Ho_Chi_Minh",
		c.DBHost, c.DBPort, c.DBUser, c.DBPassword, c.DBName, c.DBSSLMode,
	)
}

func (c *Config) JWTExpire() time.Duration {
	return time.Duration(c.JWTExpireHours) * time.Hour
}

func (c *Config) IsProduction() bool {
	return c.AppEnv == "production"
}

func getEnv(key, fallback string) string {
	if v, ok := os.LookupEnv(key); ok && v != "" {
		return v
	}
	return fallback
}

func getEnvInt(key string, fallback int) int {
	if v, ok := os.LookupEnv(key); ok {
		if n, err := strconv.Atoi(v); err == nil {
			return n
		}
	}
	return fallback
}
