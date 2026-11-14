# Sinh test cho mpsign: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n2', '1\n-2', '-1\n2', '-1\n-2', '1000000000\n1000000000', '-1000000000\n-1000000000', '1000000000\n-1000000000', '-1000000000\n1000000000', '7\n7', '-5\n-5', '123456789\n-987654321', '-3\n999999999', '42\n17', '-8\n-100', '1\n1']
print(json.dumps([t + "\n" for t in TESTS]))
