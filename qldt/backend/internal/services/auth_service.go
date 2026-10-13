package services

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var (
	ErrSaiThongTin      = errors.New("số điện thoại/email hoặc mật khẩu không đúng")
	ErrTaiKhoanTonTai   = errors.New("số điện thoại đã được sử dụng")
	ErrVaiTroKhongHopLe = errors.New("vai trò không hợp lệ")
	ErrSaiMatKhauCu     = errors.New("mật khẩu cũ không đúng")
)

type AuthService struct {
	db  *gorm.DB
	cfg *config.Config
}

func NewAuthService(db *gorm.DB, cfg *config.Config) *AuthService {
	return &AuthService{db: db, cfg: cfg}
}

// DangNhap xác thực theo sđt/email + mật khẩu, trả JWT.
func (s *AuthService) DangNhap(in dto.DangNhapInput) (*dto.TokenOutput, error) {
	var user models.NguoiDung
	err := s.db.Preload("VaiTros").
		Where("so_dien_thoai = ? OR email = ?", in.TaiKhoan, in.TaiKhoan).
		First(&user).Error
	if err != nil {
		return nil, ErrSaiThongTin
	}
	if !utils.KiemTraMatKhau(user.MatKhau, in.MatKhau) {
		return nil, ErrSaiThongTin
	}
	if user.TrangThai != models.UserStatusActive {
		return nil, errors.New("tài khoản đã bị khóa hoặc chưa kích hoạt")
	}
	return s.phatToken(&user)
}

// TaoNhanVien tạo tài khoản nhân viên với các vai trò chỉ định.
func (s *AuthService) TaoNhanVien(in dto.TaoNhanVienInput) (*models.NguoiDung, error) {
	var dem int64
	s.db.Model(&models.NguoiDung{}).Where("so_dien_thoai = ?", in.SoDienThoai).Count(&dem)
	if dem > 0 {
		return nil, ErrTaiKhoanTonTai
	}

	var vaiTros []models.VaiTro
	if err := s.db.Where("ma IN ?", in.VaiTros).Find(&vaiTros).Error; err != nil {
		return nil, err
	}
	if len(vaiTros) != len(in.VaiTros) {
		return nil, ErrVaiTroKhongHopLe
	}

	hash, err := utils.HashMatKhau(in.MatKhau)
	if err != nil {
		return nil, err
	}

	user := models.NguoiDung{
		HoTen:       in.HoTen,
		SoDienThoai: in.SoDienThoai,
		Email:       in.Email,
		MatKhau:     hash,
		TrangThai:   models.UserStatusActive,
		VaiTros:     vaiTros,
	}
	if err := s.db.Create(&user).Error; err != nil {
		return nil, err
	}
	return &user, nil
}

// DoiMatKhau cho người dùng tự đổi mật khẩu.
func (s *AuthService) DoiMatKhau(userID uuid.UUID, in dto.DoiMatKhauInput) error {
	var user models.NguoiDung
	if err := s.db.First(&user, "id = ?", userID).Error; err != nil {
		return err
	}
	if !utils.KiemTraMatKhau(user.MatKhau, in.MatKhauCu) {
		return ErrSaiMatKhauCu
	}
	hash, err := utils.HashMatKhau(in.MatKhauMoi)
	if err != nil {
		return err
	}
	return s.db.Model(&user).Update("mat_khau", hash).Error
}

// DanhSachNhanVien liệt kê người dùng nội bộ, tùy chọn lọc theo mã vai trò.
func (s *AuthService) DanhSachNhanVien(vaiTro string) ([]models.NguoiDung, error) {
	tx := s.db.Preload("VaiTros").
		Where("trang_thai = ?", models.UserStatusActive)
	if vaiTro != "" {
		tx = tx.Where("id IN (?)",
			s.db.Table("nguoidung_vaitro nv").
				Select("nv.nguoi_dung_id").
				Joins("JOIN vai_tro vt ON vt.id = nv.vai_tro_id").
				Where("vt.ma = ?", vaiTro),
		)
	}
	var ds []models.NguoiDung
	err := tx.Order("ho_ten ASC").Find(&ds).Error
	return ds, err
}

func (s *AuthService) phatToken(user *models.NguoiDung) (*dto.TokenOutput, error) {
	vaiTros := make([]string, 0, len(user.VaiTros))
	for _, vt := range user.VaiTros {
		vaiTros = append(vaiTros, vt.Ma)
	}
	token, err := utils.TaoToken(s.cfg.JWTSecret, user.ID, vaiTros, s.cfg.JWTExpire())
	if err != nil {
		return nil, err
	}
	return &dto.TokenOutput{
		AccessToken: token,
		TokenType:   "Bearer",
		ExpiresIn:   int64(s.cfg.JWTExpire().Seconds()),
		User:        user,
	}, nil
}
