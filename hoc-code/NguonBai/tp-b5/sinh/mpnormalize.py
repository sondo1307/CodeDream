# Sinh test cho mpnormalize
import json, random, string
random.seed(168)
T = ['    coDE     DREAM', 'a', 'Z', 'hello', 'HELLO WORLD', '   aBc   ', 'Code dream', 'tOAN   va    PYTHON  ', 'x y z']
for n in [50, 1000, 45000, 44999, 5000, 300]:
    s = ''.join(random.choice(string.ascii_letters + '    ') for _ in range(n))
    if not s.split(): s = 'x' + s[1:]
    T.append(s)
print(json.dumps([t + '\n' for t in T]))
