# Sinh test cho mpcomb: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0\n0', '0\n15', '15\n15', '1\n15', '7\n15', '8\n15', '3\n6', '1\n1', '0\n1', '2\n4', '5\n10', '6\n12', '14\n15', '4\n9', '10\n13']
print(json.dumps([t + '\n' for t in TESTS]))
