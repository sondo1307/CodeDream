package utils

import "github.com/gofiber/fiber/v2"

// Chuẩn hóa response API: { success, message, data } hoặc { success, message, error }.

func OK(c *fiber.Ctx, data interface{}) error {
	return c.JSON(fiber.Map{"success": true, "data": data})
}

func OKMsg(c *fiber.Ctx, message string, data interface{}) error {
	return c.JSON(fiber.Map{"success": true, "message": message, "data": data})
}

func Created(c *fiber.Ctx, data interface{}) error {
	return c.Status(fiber.StatusCreated).JSON(fiber.Map{"success": true, "data": data})
}

// Page trả về dữ liệu phân trang.
func Page(c *fiber.Ctx, data interface{}, tong int64, trang, kichThuoc int) error {
	return c.JSON(fiber.Map{
		"success": true,
		"data":    data,
		"phan_trang": fiber.Map{
			"tong":       tong,
			"trang":      trang,
			"kich_thuoc": kichThuoc,
		},
	})
}

func Err(c *fiber.Ctx, status int, message string) error {
	return c.Status(status).JSON(fiber.Map{"success": false, "message": message})
}

func BadRequest(c *fiber.Ctx, message string) error {
	return Err(c, fiber.StatusBadRequest, message)
}

func Unauthorized(c *fiber.Ctx, message string) error {
	return Err(c, fiber.StatusUnauthorized, message)
}

func Forbidden(c *fiber.Ctx, message string) error {
	return Err(c, fiber.StatusForbidden, message)
}

func NotFound(c *fiber.Ctx, message string) error {
	return Err(c, fiber.StatusNotFound, message)
}

func ServerError(c *fiber.Ctx, message string) error {
	return Err(c, fiber.StatusInternalServerError, message)
}
