# Sinh test cho mpdivisor1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['22', '5', '6', '9', '10', '100', '99', '95', '96', '11', '25', '50', '64', '77', '15']
print(json.dumps([t + '\n' for t in TESTS]))
