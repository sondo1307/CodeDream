# Sinh test cho mplight: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0', '1', '49', '50', '51', '69', '70', '71', '100', '25', '60', '85', '10', '65', '80']
print(json.dumps([t + '\n' for t in TESTS]))
