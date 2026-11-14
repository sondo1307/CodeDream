# Sinh test cho mpstr4: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(160)
TESTS = ['a', 'ab', 'aba', 'code', 'codedream', 'level', 'python', 'z' * 255, 'mathandpython', 'abcdefghijklmnopqrstuvwxyz']
for n in [3, 20, 100, 200, 255]:
    TESTS.append(''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(n)))
print(json.dumps([t + "\n" for t in TESTS]))
