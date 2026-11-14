# Sinh test cho mpprmn2: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['12\n5', '1\n1', '100\n100', '100\n1', '2\n1', '100\n99', '50\n50', '8\n7', '20\n10', '97\n3', '43\n42', '10\n1', '90\n60', '75\n25', '100\n88']
print(json.dumps([t + '\n' for t in TESTS]))
