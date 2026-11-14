# Sinh test cho mpstr2: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(158)
TESTS = ['abcdefg', 'codedream', 'aaaaaaa', 'zzzzzzzzzz', 'mathandpython', 'abcdefghijklmnopqrstuvwxyz', 'z' * 255, 'pythonx', 'bluegreen', 'qwertyuiop']
for n in [7, 8, 30, 120, 255]:
    TESTS.append(''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(n)))
print(json.dumps([t + "\n" for t in TESTS]))
