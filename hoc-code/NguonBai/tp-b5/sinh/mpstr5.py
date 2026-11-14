# Sinh test cho mpstr5: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(161)
A = 'abcdefghijklmnopqrstuvwxyz'
def r(n):
    return ''.join(random.choice(A) for _ in range(n))
TESTS = ['ab cd', 'abcd efghij', 'efghij abcd', 'abcd abcd', 'xy abcdefgh', 'abcdefgh xy', 'aa bb', 'code dreams', 'python mathpy', 'zz zzzzzz']
TESTS.append(r(4000) + ' ' + r(4000))
TESTS.append(r(2) + ' ' + r(6000))
TESTS.append(r(6000) + ' ' + r(2))
TESTS.append(r(50) + ' ' + r(36))
TESTS.append(r(1000) + ' ' + r(998))
print(json.dumps([t + "\n" for t in TESTS]))
