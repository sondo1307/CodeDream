package utils

import "golang.org/x/crypto/bcrypt"

// HashMatKhau băm mật khẩu bằng bcrypt (SRS mục 9 — bảo mật).
func HashMatKhau(matKhau string) (string, error) {
	b, err := bcrypt.GenerateFromPassword([]byte(matKhau), bcrypt.DefaultCost)
	return string(b), err
}

// KiemTraMatKhau so khớp mật khẩu thô với hash.
func KiemTraMatKhau(hash, matKhau string) bool {
	return bcrypt.CompareHashAndPassword([]byte(hash), []byte(matKhau)) == nil
}
