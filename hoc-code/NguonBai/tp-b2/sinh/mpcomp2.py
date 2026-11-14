# Sinh test cho mpcomp2: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['5\n5', '0\n0', '-1\n0', '0\n-1', '1000000000\n-1000000000', '-1000000000\n1000000000', '1000000000\n1000000000', '-1000000000\n-1000000000', '7\n8', '8\n7', '-5\n-6', '-6\n-5', '999999999\n1000000000', '123\n45', '-3\n-3']
print(json.dumps([t + '\n' for t in TESTS]))
