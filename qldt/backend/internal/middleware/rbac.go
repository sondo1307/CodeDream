package middleware

import (
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
)

// CoQuyen yêu cầu người dùng có quyền (module:action) trên ít nhất một vai trò.
// Dùng sau BatBuocDangNhap. Áp dụng ma trận phân quyền SRS mục 7.
func CoQuyen(module, action string) fiber.Handler {
	return func(c *fiber.Ctx) error {
		user := LayUser(c)
		if user == nil {
			return utils.Unauthorized(c, "Chưa đăng nhập")
		}
		for _, vt := range user.VaiTros {
			if vt.Quyen.ChoPhep(module, action) {
				return c.Next()
			}
		}
		return utils.Forbidden(c, "Bạn không có quyền thực hiện thao tác này")
	}
}

// CoVaiTro yêu cầu người dùng thuộc ít nhất một trong các vai trò liệt kê.
func CoVaiTro(maVaiTros ...string) fiber.Handler {
	return func(c *fiber.Ctx) error {
		user := LayUser(c)
		if user == nil {
			return utils.Unauthorized(c, "Chưa đăng nhập")
		}
		for _, ma := range maVaiTros {
			if user.CoVaiTro(ma) {
				return c.Next()
			}
		}
		return utils.Forbidden(c, "Bạn không có quyền truy cập")
	}
}

// LaNhanVien chặn phụ huynh/học sinh truy cập các endpoint nội bộ.
func LaNhanVien() fiber.Handler {
	return func(c *fiber.Ctx) error {
		user := LayUser(c)
		if user == nil {
			return utils.Unauthorized(c, "Chưa đăng nhập")
		}
		for _, vt := range user.VaiTros {
			switch vt.Ma {
			case models.RolePhuHuynh, models.RoleHocSinh:
				continue
			default:
				return c.Next()
			}
		}
		return utils.Forbidden(c, "Chỉ nhân viên mới được truy cập")
	}
}
