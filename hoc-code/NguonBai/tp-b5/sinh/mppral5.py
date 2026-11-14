# Sinh test cho mppral5: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['A', 'B', 'Z', 'Y', 'M', 'N', 'C', 'J', 'K', 'Q', 'E', 'W', 'H', 'P', 'T']
print(json.dumps([t + "\n" for t in TESTS]))
