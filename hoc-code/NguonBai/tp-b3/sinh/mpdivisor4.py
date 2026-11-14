# Sinh test cho mpdivisor4: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1', '2\n2', '6\n6', '1\n5', '6\n12', '7\n11', '12\n12', '1\n100', '999990\n1000000', '1000000\n1000000', '999996\n999996', '3\n3', '4\n4', '1\n6000', '994000\n1000000']
print(json.dumps([t + '\n' for t in TESTS]))
