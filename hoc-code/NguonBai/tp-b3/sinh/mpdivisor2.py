# Sinh test cho mpdivisor2: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['3\n10', '1\n1', '1000000\n1000000', '1\n1000', '7\n7', '7\n13', '7\n14', '2\n100', '1000\n1000000', '999999\n1000000', '500000\n1000000', '333\n100000', '13\n12345', '10\n99', '5000\n999999']
print(json.dumps([t + '\n' for t in TESTS]))
