# Sinh test cho mprepstr: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['5\nabc', '1\na', '1\nhello', '100\nx', '100\nCodeDream', '2\nxin chao', '3\nPython 3', '10\n12345', '7\nabcdefghijklmnopqrstuvwxyz', '50\nHoc lap trinh', '4\nA', '99\nzz', '2\n!@#', '20\nhello world', '6\nOK']
print(json.dumps([t + '\n' for t in TESTS]))
