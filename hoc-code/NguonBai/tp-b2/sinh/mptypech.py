# Sinh test cho mptypech: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['a', 'z', 'A', 'Z', 'm', '0', '9', '5', '#', '@', '!', '~', '/', '[', '{']
print(json.dumps([t + "\n" for t in TESTS]))
