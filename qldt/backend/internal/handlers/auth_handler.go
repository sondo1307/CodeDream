package handlers

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type AuthHandler struct {
	svc *services.AuthService
}

func NewAuthHandler(svc *services.AuthService) *AuthHandler {
	return &AuthHandler{svc: svc}
}

// POST /api/v1/auth/login
func (h *AuthHandler) DangNhap(c *fiber.Ctx) error {
	var in dto.DangNhapInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	out, err := h.svc.DangNhap(in)
	if err != nil {
		return utils.Unauthorized(c, err.Error())
	}
	return utils.OK(c, out)
}

// POST /api/v1/auth/nhan-vien  (tạo tài khoản nhân viên — Admin/Quản lý)
func (h *AuthHandler) TaoNhanVien(c *fiber.Ctx) error {
	var in dto.TaoNhanVienInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	user, err := h.svc.TaoNhanVien(in)
	if err != nil {
		switch {
		case errors.Is(err, services.ErrTaiKhoanTonTai), errors.Is(err, services.ErrVaiTroKhongHopLe):
			return utils.BadRequest(c, err.Error())
		default:
			return utils.ServerError(c, "Không tạo được tài khoản")
		}
	}
	return utils.Created(c, user)
}

// GET /api/v1/auth/me
func (h *AuthHandler) ThongTinCuaToi(c *fiber.Ctx) error {
	user := middleware.LayUser(c)
	if user == nil {
		return utils.Unauthorized(c, "Chưa đăng nhập")
	}
	return utils.OK(c, user)
}

// GET /api/v1/auth/nhan-vien?vai_tro=giao_vien
func (h *AuthHandler) DanhSachNhanVien(c *fiber.Ctx) error {
	ds, err := h.svc.DanhSachNhanVien(c.Query("vai_tro"))
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách nhân viên")
	}
	return utils.OK(c, ds)
}

// GET /api/v1/giao-vien — thư mục giáo viên kèm số lớp đang dạy.
func (h *AuthHandler) DanhSachGiaoVien(c *fiber.Ctx) error {
	ds, err := h.svc.DanhSachGiaoVienChiTiet()
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách giáo viên")
	}
	return utils.OK(c, ds)
}

// POST /api/v1/giao-vien
func (h *AuthHandler) TaoGiaoVien(c *fiber.Ctx) error {
	var in dto.TaoGiaoVienInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	u, err := h.svc.TaoGiaoVien(in)
	if err != nil {
		if errors.Is(err, services.ErrTaiKhoanTonTai) {
			return utils.BadRequest(c, err.Error())
		}
		return utils.ServerError(c, "Không tạo được giáo viên")
	}
	return utils.Created(c, u)
}

// PUT /api/v1/giao-vien/:id
func (h *AuthHandler) CapNhatGiaoVien(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatGiaoVienInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := h.svc.CapNhatGiaoVien(id, in); err != nil {
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OKMsg(c, "Đã cập nhật giáo viên", nil)
}

// DELETE /api/v1/giao-vien/:id
func (h *AuthHandler) XoaGiaoVien(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.XoaGiaoVien(id); err != nil {
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa giáo viên", nil)
}

// POST /api/v1/auth/doi-mat-khau
func (h *AuthHandler) DoiMatKhau(c *fiber.Ctx) error {
	var in dto.DoiMatKhauInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	if err := h.svc.DoiMatKhau(middleware.LayUserID(c), in); err != nil {
		if errors.Is(err, services.ErrSaiMatKhauCu) {
			return utils.BadRequest(c, err.Error())
		}
		return utils.ServerError(c, "Không đổi được mật khẩu")
	}
	return utils.OKMsg(c, "Đổi mật khẩu thành công", nil)
}
