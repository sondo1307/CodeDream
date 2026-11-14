# Sinh test cho mpmulmn: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1', '1\n15', '15\n15', '1\n2', '3\n5', '2\n7', '10\n15', '5\n5', '1\n10', '7\n9', '14\n15', '11\n13', '1\n5', '8\n12', '6\n15']
print(json.dumps([t + '\n' for t in TESTS]))
