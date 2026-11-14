# Sinh test cho mpmulodd: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n2', '1\n15', '14\n15', '2\n3', '3\n8', '2\n4', '1\n3', '13\n15', '5\n6', '6\n8', '1\n10', '9\n14', '4\n5', '7\n11', '2\n15']
print(json.dumps([t + '\n' for t in TESTS]))
