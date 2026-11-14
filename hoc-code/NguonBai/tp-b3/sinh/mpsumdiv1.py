# Sinh test cho mpsumdiv1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['1', '2', '6', '12', '28', '97', '100', '720720', '1000000', '999983', '524288', '999999', '735134', '1', '496']
print(json.dumps([t + '\n' for t in TESTS]))
