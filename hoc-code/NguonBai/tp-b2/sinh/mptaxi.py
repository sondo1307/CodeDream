# Sinh test cho mptaxi: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '3', '4', '5', '6', '7', '10', '50', '99', '100', '250', '500', '999', '1000']
print(json.dumps([t + "\n" for t in TESTS]))
