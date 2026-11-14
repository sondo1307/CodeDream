# Sinh test cho mpsumn: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1', '2\n2', '6\n6', '1\n5', '6\n12', '7\n11', '1\n100', '1\n1000000', '500000\n1000000', '1000000\n1000000', '999996\n999996', '3\n3', '4\n4', '123456\n654321', '999999\n1000000']
print(json.dumps([t + '\n' for t in TESTS]))
