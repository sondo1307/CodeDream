# Sinh test cho mpari: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n5\n9', '3\n12\n48', '1\n3\n4', '1\n1\n1', '1000000000\n1000000000\n1000000000', '13\n9\n5', '10\n7\n4', '1\n2\n4', '48\n24\n12', '1\n1000\n1000000', '1\n500000000\n999999999', '2\n3\n5', '5\n3\n2', '7\n7\n8', '1000000000\n1\n1000000000']
print(json.dumps([t + "\n" for t in TESTS]))
