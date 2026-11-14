# Sinh test cho mpprmn1: in danh sach input (moi phan tu la mot input)
import json
TESTS = ['5\n12', '1\n1', '100\n100', '1\n100', '1\n2', '99\n100', '50\n50', '7\n8', '10\n20', '3\n97', '42\n43', '1\n10', '60\n90', '25\n75', '88\n100']
print(json.dumps([t + '\n' for t in TESTS]))
