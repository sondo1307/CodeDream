# Sinh test cho mptri2: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n', '1000000000\n1000000000\n1000000000\n', '5\n5\n8\n', '5\n8\n5\n', '8\n5\n5\n', '1000000000\n1000000000\n1\n', '1\n1000000000\n1000000000\n', '1000000000\n1\n1000000000\n', '3\n4\n5\n', '5\n4\n3\n', '4\n3\n5\n', '1000000000\n999999999\n999999998\n', '6\n7\n8\n', '2\n2\n3\n', '7\n7\n7\n']
print(json.dumps(TESTS))
