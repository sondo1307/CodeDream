# Sinh test cho mpcomp3: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0\n0', '-1\n1', '1\n-1', '1000000000\n1000000000', '-1000000000\n-1000000000', '1000000000\n-1000000000', '999999999\n1000000000', '-7\n-7', '7\n-7', '2\n1', '123456789\n123456789', '123456789\n123456788', '0\n1', '-5\n-6', '42\n42']
print(json.dumps([t + '\n' for t in TESTS]))
