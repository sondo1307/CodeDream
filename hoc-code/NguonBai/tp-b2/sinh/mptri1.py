# Sinh test cho mptri1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n', '1\n2\n3\n', '3\n1\n2\n', '2\n3\n1\n', '1\n1\n2\n', '10\n3\n4\n', '3\n10\n4\n', '3\n4\n6\n', '1000000000\n1000000000\n1000000000\n', '1000000000\n1000000000\n1\n', '1\n1000000000\n1000000000\n', '1000000000\n1\n1\n', '5\n5\n9\n', '5\n5\n10\n', '7\n24\n25\n']
print(json.dumps(TESTS))
