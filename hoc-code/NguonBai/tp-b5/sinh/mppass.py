# Sinh test cho mppass
import json, random, string
random.seed(179)
T = ['dung', 'Dung12345', 'dung123', 'Ab1', 'Abc12', 'Abc1234', 'Abcd1234', 'abcd1234', 'ABCD1234', 'Abcdefgh', '12345678', 'Dung 12345', 'ab cdef', 'aaaaa']
al = string.ascii_letters + string.digits
T.append(''.join(random.choice(al) for _ in range(100000)))
print(json.dumps([t + "\n" for t in T]))
