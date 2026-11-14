# Sinh test cho mpcntword
import json, random, string
random.seed(166)
T = ['  Math   and Python', 'Hello', '   Hello   ', 'a b c d e f g', 'Code Dream - Where your dreams come true', ' ' * 10 + 'x' + ' ' * 10,
     'a' * 1000, ('ab ' * 333) + 'a', 'one  two   three    four']
for n in [30, 200, 1000, 999, 500, 1000]:
    s = ''.join(random.choice(string.ascii_letters + '      ') for _ in range(n))
    if not s.split(): s = 'x' + s[1:]
    T.append(s)
print(json.dumps([t + '\n' for t in T]))
