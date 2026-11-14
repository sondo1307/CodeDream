# Sinh test cho mprpos2: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n', '1\n2\n2\n', '1\n2\n1\n', '1\n1\n2\n', '5\n8\n20\n', '5\n10\n20\n', '5\n10\n9\n', '500000\n1000000\n1000000\n', '500001\n1000000\n1000000\n', '1000000\n1000000\n1000000\n', '3\n7\n6\n', '3\n5\n100\n', '100\n300\n199\n', '100\n200\n200\n', '1\n1000000\n1000000\n']
print(json.dumps(TESTS))
