package main

import (
	"log"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/database"
	"github.com/codedream/qldt-backend/internal/routes"
	"github.com/gofiber/fiber/v2"
	"github.com/gofiber/fiber/v2/middleware/cors"
	"github.com/gofiber/fiber/v2/middleware/logger"
	"github.com/gofiber/fiber/v2/middleware/recover"
)

// @title       API Quản lý Đào tạo Code Dream
// @description Backend Golang (Fiber + GORM + PostgreSQL) — Giai đoạn 0 (Nền tảng)
func main() {
	cfg := config.Load()

	// Tạo database nếu chưa có (không cần psql/createdb).
	if err := database.EnsureDatabase(cfg); err != nil {
		log.Fatalf("❌ %v", err)
	}

	// Kết nối & migrate CSDL.
	db, err := database.Connect(cfg)
	if err != nil {
		log.Fatalf("❌ %v", err)
	}
	if err := database.Migrate(db); err != nil {
		log.Fatalf("❌ %v", err)
	}
	log.Println("🌱 Seed dữ liệu nền...")
	if err := database.Seed(db); err != nil {
		log.Fatalf("❌ Seed thất bại: %v", err)
	}

	// Khởi tạo Fiber.
	app := fiber.New(fiber.Config{
		AppName:               "Code Dream QLĐT API",
		DisableStartupMessage: cfg.IsProduction(),
	})

	app.Use(recover.New())
	app.Use(logger.New())
	app.Use(cors.New(cors.Config{
		AllowOrigins: cfg.CORSOrigins,
		AllowHeaders: "Origin, Content-Type, Accept, Authorization",
		AllowMethods: "GET, POST, PUT, DELETE, OPTIONS",
	}))

	routes.Setup(app, db, cfg)

	addr := ":" + cfg.AppPort
	log.Printf("🚀 API chạy tại http://localhost%s (env=%s)", addr, cfg.AppEnv)
	if err := app.Listen(addr); err != nil {
		log.Fatalf("❌ Server dừng: %v", err)
	}
}
