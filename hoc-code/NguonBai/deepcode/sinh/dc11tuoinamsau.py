import json

# Tránh chuỗi mơ hồ với "là số nguyên": khoảng trắng đầu/cuối, dấu +, số 0 ở đầu, dấu _, chữ số unicode.
cases = ["0", "1", "9", "10", "11", "99", "100", "2024", "123456789012345",
         "12.5", "abc", "12a", "tuoi12", "1 2", "3e2", "--5", "twelve",
         "mười hai", "9.0", "?"]
print(json.dumps([c + "\n" for c in cases]))
