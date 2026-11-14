# Sinh test cho mprpos1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n1\n', '5\n6\n4\n3\n', '6\n5\n3\n4\n', '6\n5\n4\n3\n', '5\n6\n6\n6\n', '5\n6\n6\n5\n', '10\n2\n3\n3\n', '2\n10\n3\n1\n', '1000000\n1000000\n1000000\n1000000\n', '1000000\n1\n1\n1000000\n', '1000000\n1\n2\n2\n', '1\n1\n2\n2\n', '100\n200\n150\n150\n', '100\n200\n50\n199\n', '7\n3\n8\n8\n']
print(json.dumps(TESTS))
