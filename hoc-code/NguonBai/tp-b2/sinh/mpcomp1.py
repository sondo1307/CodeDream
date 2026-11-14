# Sinh test cho mpcomp1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0', '1', '-1', '1000000000', '-1000000000', '5', '-10', '999999999', '-999999999', '2', '123456', '-123456', '100', '-7', '42']
print(json.dumps([t + '\n' for t in TESTS]))
