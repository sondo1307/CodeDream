# Sinh test cho mpprsum: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '3', '5', '4', '10', '20', '100', '999', '1000', '5000', '12345', '50000', '99999', '100000']
print(json.dumps([t + '\n' for t in TESTS]))
