# Sinh test cho mpelectric: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '49', '50', '51', '70', '100', '101', '150', '200', '201', '300', '301', '555', '999', '1000']
print(json.dumps([t + "\n" for t in TESTS]))
