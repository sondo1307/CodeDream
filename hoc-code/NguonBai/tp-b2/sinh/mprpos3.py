# Sinh test cho mprpos3: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n', '2\n2\n1\n', '1\n1\n1000000\n', '6\n8\n5\n', '8\n7\n5\n', '3\n4\n3\n', '1000000\n1000000\n1000000\n', '1000000\n1000000\n707107\n', '1000000\n1000000\n707106\n', '6\n8\n4\n', '12\n16\n10\n', '12\n17\n10\n', '2\n1\n1\n', '1\n1000000\n500000\n', '600000\n800000\n500000\n']
print(json.dumps(TESTS))
