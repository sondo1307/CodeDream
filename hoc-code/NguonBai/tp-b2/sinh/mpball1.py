# Sinh test cho mpball1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '3', '4', '5', '6', '7', '8', '9', '100', '998', '999999998', '999999999', '1000000000', '123456789']
print(json.dumps([t + "\n" for t in TESTS]))
