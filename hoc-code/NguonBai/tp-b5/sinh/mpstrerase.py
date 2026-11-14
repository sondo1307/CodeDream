# Sinh test cho mpstrerase: in danh sach input (moi phan tu la mot input)
import json
import random
random.seed(162)
A = 'abcdefghijklmnopqrstuvwxyz'
def r(n):
    return ''.join(random.choice(A) for _ in range(n))
TESTS = ['mathandpy\n5\n7', 'codedream\n1\n4', 'codedream\n5\n9', 'codedream\n3\n3', 'abcdef\n1\n1', 'abcdef\n6\n6', 'ab\n1\n2', 'xyz\n2\n3', 'hello\n2\n4', 'mathandpython\n1\n12']
s = r(1000); TESTS.append(s + '\n1\n999')
s = r(1000); TESTS.append(s + '\n500\n1000')
s = r(1000); TESTS.append(s + '\n250\n750')
s = r(300); TESTS.append(s + '\n17\n17')
s = r(60); TESTS.append(s + '\n10\n45')
print(json.dumps([t + "\n" for t in TESTS]))
