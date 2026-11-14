# Sinh test cho mpprword
import json, random, string
random.seed(169)
T = [' Code Dream - Where  your dreams come  true', 'hello', '   HELLO   ', 'a b C', 'toan VA python', 'mIxEd CaSe WoRdS', 'x',
     'a' * 1000, '  one  two   three  ']
for n in [50, 200, 1000, 999, 500, 100]:
    s = ''.join(random.choice(string.ascii_letters + '    ') for _ in range(n))
    if not s.split(): s = 'x' + s[1:]
    T.append(s)
print(json.dumps([t + '\n' for t in T]))
