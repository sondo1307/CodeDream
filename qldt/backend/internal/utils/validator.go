package utils

import (
	"strings"

	"github.com/go-playground/validator/v10"
)

var validate = validator.New()

// Validate kiểm tra struct theo tag `validate`, trả về thông báo lỗi tiếng Việt gọn.
func Validate(s interface{}) error {
	if err := validate.Struct(s); err != nil {
		var msgs []string
		for _, e := range err.(validator.ValidationErrors) {
			msgs = append(msgs, moTaLoi(e))
		}
		return &ValidationError{Message: strings.Join(msgs, "; ")}
	}
	return nil
}

type ValidationError struct{ Message string }

func (e *ValidationError) Error() string { return e.Message }

func moTaLoi(e validator.FieldError) string {
	field := e.Field()
	switch e.Tag() {
	case "required":
		return field + " là bắt buộc"
	case "email":
		return field + " không đúng định dạng email"
	case "min":
		return field + " phải có tối thiểu " + e.Param() + " ký tự/phần tử"
	case "max":
		return field + " vượt quá độ dài cho phép " + e.Param()
	default:
		return field + " không hợp lệ"
	}
}
