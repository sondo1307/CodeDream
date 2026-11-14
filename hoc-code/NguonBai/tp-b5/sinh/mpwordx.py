# Sinh test cho mpwordx
import json, random, string
random.seed(167)
T = [(3, 'Math   and Python Code Dream'), (1, 'Hello'), (1, '   Hello   '), (5, 'Math   and Python Code Dream'), (1, '  first second'),
     (2, 'first second   '), (7, 'a b c d e f g'), (4, 'one  two   three    four')]
for n in [50, 100, 255, 255, 200, 255, 120]:
    s = ''.join(random.choice(string.ascii_letters + '    ') for _ in range(n))
    if not s.split(): s = 'x' + s[1:]
    k = len(s.split())
    x = random.choice([1, k, random.randint(1, k)])
    T.append((x, s))
print(json.dumps([f"{x}\n{s}\n" for x, s in T]))
