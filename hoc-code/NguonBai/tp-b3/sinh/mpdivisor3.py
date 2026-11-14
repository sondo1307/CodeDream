# Sinh test cho mpdivisor3: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1\n1', '3\n1', '5\n5', '15\n15', '30\n1', '100\n90', '45\n44', '1000000\n999990', '999999\n999985', '7\n7', '20\n6', '3000\n1', '1000000\n997000', '10\n9', '61\n59']
print(json.dumps([t + '\n' for t in TESTS]))
