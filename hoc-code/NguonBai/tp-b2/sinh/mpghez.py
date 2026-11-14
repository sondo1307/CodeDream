# Sinh test cho mpghez: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1\n1\n1\n', '1\n5\n9\n1\n', '5\n1\n1\n9\n', '5\n1\n9\n1\n', '2\n3\n4\n5\n', '3\n7\n7\n2\n', '7\n3\n2\n7\n', '1000000000\n1000000000\n1000000000\n1000000000\n', '1000000000\n1\n2\n1000000000\n', '1000000000\n999999999\n1\n2\n', '4\n4\n4\n9\n', '6\n8\n9\n10\n', '2\n2\n3\n3\n', '12\n13\n13\n12\n', '1\n1000000000\n999999999\n2\n']
print(json.dumps(TESTS))
