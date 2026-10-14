package middleware

import (
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/gofiber/fiber/v2"
)

// PhamViLop mô tả phạm vi dữ liệu lớp mà người dùng hiện tại được xem.
// - XemTatCa: thấy mọi lớp (admin, lễ tân/kế toán, sale)
// - QuanLyID : chỉ thấy lớp mình quản lý (quản lý)
// - GiaoVienID: chỉ thấy lớp mình dạy (giáo viên)
// - TuChoi   : không có quyền xem lớp nào
type PhamViLop struct {
	XemTatCa   bool
	QuanLyID   string
	GiaoVienID string
	TuChoi     bool
}

// TinhPhamViLop xác định phạm vi theo vai trò (ưu tiên vai trò trung tâm).
func TinhPhamViLop(user *models.NguoiDung) PhamViLop {
	if user == nil {
		return PhamViLop{TuChoi: true}
	}
	switch {
	case user.CoVaiTro(models.RoleAdmin):
		return PhamViLop{XemTatCa: true}
	case user.CoVaiTro(models.RoleLeTanKeToan) || user.CoVaiTro(models.RoleSale):
		return PhamViLop{XemTatCa: true}
	case user.CoVaiTro(models.RoleQuanLy):
		return PhamViLop{QuanLyID: user.ID.String()}
	case user.CoVaiTro(models.RoleGiaoVien):
		return PhamViLop{GiaoVienID: user.ID.String()}
	default:
		return PhamViLop{TuChoi: true}
	}
}

// PhamViLopCuaCtx tính phạm vi từ người dùng trong context.
func PhamViLopCuaCtx(c *fiber.Ctx) PhamViLop {
	return TinhPhamViLop(LayUser(c))
}
