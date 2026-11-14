# Sinh test cho mpcake: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '5', '6', '10', '11', '13', '20', '21', '50', '51', '99', '100', '101', '500', '1000']
print(json.dumps([t + "\n" for t in TESTS]))
