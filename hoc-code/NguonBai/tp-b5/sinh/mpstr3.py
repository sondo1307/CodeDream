# Sinh test cho mpstr3: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(159)
L = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
TESTS = ['a', 'ab', 'aba', 'maerdedoc', 'CodeDream', 'racecar', 'abc123', 'x' * 255, 'MathAndPython', 'noHtyPdnAhtaM']
for n in [5, 20, 100, 200, 255]:
    TESTS.append(''.join(random.choice(L) for _ in range(n)))
print(json.dumps([t + "\n" for t in TESTS]))
