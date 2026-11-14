# Sinh test cho mppreven: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['20', '2', '3', '4', '5', '100', '99', '98', '10', '11', '37', '50', '64', '77', '6']
print(json.dumps([t + '\n' for t in TESTS]))
