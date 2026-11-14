# Sinh test cho mpdihoc: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['7\n30\n9\n60', '7\n30\n5\n20', '1\n1\n1\n1', '10\n5\n20\n10', '100\n1\n1\n100', '1\n100\n100\n1', '100\n100\n100\n100', '3\n4\n5\n6', '5\n6\n3\n4', '50\n50\n49\n50', '49\n50\n50\n50', '99\n100\n100\n100', '60\n20\n90\n30', '61\n20\n90\n30', '59\n20\n90\n30']
print(json.dumps([t + "\n" for t in TESTS]))
