# Sinh test cho mpmonth1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11', '12', '2', '9', '7']
print(json.dumps([t + '\n' for t in TESTS]))
