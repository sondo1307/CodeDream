package utils

import (
	"errors"
	"time"

	"github.com/golang-jwt/jwt/v5"
	"github.com/google/uuid"
)

var ErrTokenKhongHopLe = errors.New("token không hợp lệ hoặc đã hết hạn")

// AppClaims là payload JWT: id người dùng + danh sách mã vai trò.
type AppClaims struct {
	UserID  uuid.UUID `json:"uid"`
	VaiTros []string  `json:"roles"`
	jwt.RegisteredClaims
}

// TaoToken sinh JWT access token.
func TaoToken(secret string, userID uuid.UUID, vaiTros []string, ttl time.Duration) (string, error) {
	claims := AppClaims{
		UserID:  userID,
		VaiTros: vaiTros,
		RegisteredClaims: jwt.RegisteredClaims{
			Subject:   userID.String(),
			ExpiresAt: jwt.NewNumericDate(time.Now().Add(ttl)),
			IssuedAt:  jwt.NewNumericDate(time.Now()),
			Issuer:    "codedream-qldt",
		},
	}
	token := jwt.NewWithClaims(jwt.SigningMethodHS256, claims)
	return token.SignedString([]byte(secret))
}

// XacThucToken kiểm tra & giải mã JWT.
func XacThucToken(secret, tokenStr string) (*AppClaims, error) {
	claims := &AppClaims{}
	token, err := jwt.ParseWithClaims(tokenStr, claims, func(t *jwt.Token) (interface{}, error) {
		if _, ok := t.Method.(*jwt.SigningMethodHMAC); !ok {
			return nil, ErrTokenKhongHopLe
		}
		return []byte(secret), nil
	})
	if err != nil || !token.Valid {
		return nil, ErrTokenKhongHopLe
	}
	return claims, nil
}
