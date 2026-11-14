# Sinh test cho mpstrfni: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(163)
A = 'abcde'
def r(n):
    return ''.join(random.choice(A) for _ in range(n))
TESTS = ['codecode\ndream', 'mathpy\nand', 'code\nX', 'xxcode\nyy', 'cod\nabc', 'ccoodde\nz', 'mycodeisgood\n123', 'CODEcode\n_', 'cocode\nde', 'abcodecodeab\ncode']
TESTS.append(r(996) + 'code' + '\n' + r(1000))
TESTS.append('code' + r(996) + '\n' + r(5))
TESTS.append(r(1000) + '\n' + r(1000))
TESTS.append('a' * 1000 + '\nb')
TESTS.append(r(300) + 'code' + r(300) + 'code' + '\nzz')
print(json.dumps([t + "\n" for t in TESTS]))
