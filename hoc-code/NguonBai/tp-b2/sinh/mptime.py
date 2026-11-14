# Sinh test cho mptime: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['0', '11', '12', '17', '18', '23', '1', '6', '13', '14', '16', '19', '21', '22', '10']
print(json.dumps([t + '\n' for t in TESTS]))
