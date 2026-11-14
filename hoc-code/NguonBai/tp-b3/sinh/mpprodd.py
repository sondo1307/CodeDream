# Sinh test cho mpprodd: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['20', '1', '2', '3', '4', '100', '99', '98', '10', '11', '37', '50', '64', '77', '5']
print(json.dumps([t + '\n' for t in TESTS]))
