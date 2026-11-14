# Sinh test cho mprepch: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['b', 'a', 'z', 'A', 'Z', '0', '9', 'x', '#', '*', '@', '+', '?', 'M', 'k']
print(json.dumps([t + '\n' for t in TESTS]))
