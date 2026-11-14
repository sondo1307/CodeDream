# Sinh test cho mpsumsqr: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0\n0', '0\n100', '1\n1', '100\n100', '1\n100', '5\n5', '3\n7', '0\n1', '50\n60', '99\n100', '10\n20', '1\n10', '37\n73', '2\n3', '0\n10']
print(json.dumps([t + '\n' for t in TESTS]))
