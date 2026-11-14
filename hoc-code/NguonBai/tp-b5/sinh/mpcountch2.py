# Sinh test cho mpcountch2
import json, random, string
random.seed(173)
T = ['whereyourdreamscometrue', 'a', 'b', 'c', 'x', 'abc', 'aaabbbccc', 'ABCabc', 'zzzz']
for n, L in [(50, 'abcd'), (1000, string.ascii_lowercase), (45000, 'abcxyz'), (44999, string.ascii_letters + string.digits), (5000, 'abc'), (300, 'abcABC123')]:
    T.append('a' + ''.join(random.choice(L) for _ in range(n - 2)) + 'c')
print(json.dumps([t + '\n' for t in T]))
