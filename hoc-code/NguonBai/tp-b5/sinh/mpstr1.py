# Sinh test cho mpstr1: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(157)
L = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
TESTS = ['a', 'codedream', 'Code Dream', 'hello world 123', 'x' * 255, 'Ab' * 127, '12345', 'Toan va Python', 'a b c d e', 'Z']
for n in [3, 50, 100, 200, 254]:
    TESTS.append(''.join(random.choice(L) for _ in range(n)))
print(json.dumps([t + "\n" for t in TESTS]))
