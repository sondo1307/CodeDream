# Sinh test cho mpblue: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '3', '1', '2', '3', '1', '2', '3', '1', '2', '3', '1', '2', '3']
print(json.dumps([t + '\n' for t in TESTS]))
