package middleware

import (
	"strings"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

// Khóa lưu thông tin người dùng trong fiber context.
const (
	CtxUserID  = "userID"
	CtxUser    = "user"
	CtxVaiTros = "vaiTros"
)

// BatBuocDangNhap xác thực JWT, nạp người dùng (kèm vai trò) vào context.
func BatBuocDangNhap(cfg *config.Config, db *gorm.DB) fiber.Handler {
	return func(c *fiber.Ctx) error {
		header := c.Get("Authorization")
		if header == "" || !strings.HasPrefix(header, "Bearer ") {
			return utils.Unauthorized(c, "Thiếu token xác thực")
		}
		tokenStr := strings.TrimPrefix(header, "Bearer ")

		claims, err := utils.XacThucToken(cfg.JWTSecret, tokenStr)
		if err != nil {
			return utils.Unauthorized(c, "Token không hợp lệ hoặc đã hết hạn")
		}

		var user models.NguoiDung
		if err := db.Preload("VaiTros").First(&user, "id = ?", claims.UserID).Error; err != nil {
			return utils.Unauthorized(c, "Tài khoản không tồn tại")
		}
		if user.TrangThai != models.UserStatusActive {
			return utils.Forbidden(c, "Tài khoản đã bị khóa hoặc chưa kích hoạt")
		}

		c.Locals(CtxUserID, user.ID)
		c.Locals(CtxUser, &user)

		vaiTros := make([]string, 0, len(user.VaiTros))
		for _, vt := range user.VaiTros {
			vaiTros = append(vaiTros, vt.Ma)
		}
		c.Locals(CtxVaiTros, vaiTros)

		return c.Next()
	}
}

// LayUser lấy người dùng hiện tại từ context.
func LayUser(c *fiber.Ctx) *models.NguoiDung {
	if u, ok := c.Locals(CtxUser).(*models.NguoiDung); ok {
		return u
	}
	return nil
}

// LayUserID lấy id người dùng hiện tại từ context.
func LayUserID(c *fiber.Ctx) uuid.UUID {
	if id, ok := c.Locals(CtxUserID).(uuid.UUID); ok {
		return id
	}
	return uuid.Nil
}
