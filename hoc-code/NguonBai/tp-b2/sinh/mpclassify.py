# Sinh test cho mpclassify: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['8\n5\n9', '8\n5\n4', '1\n1\n1', '0\n0\n0', '10\n10\n10', '4\n4\n4', '4\n4\n3', '5\n5\n2', '5\n5\n5', '10\n2\n0', '0\n10\n10', '5\n5\n1', '6\n6\n0', '3\n3\n5', '5\n4\n10']
print(json.dumps([t + "\n" for t in TESTS]))
