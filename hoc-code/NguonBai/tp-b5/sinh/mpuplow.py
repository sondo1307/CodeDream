# Sinh test cho mpuplow
import json, random, string
random.seed(165)
T = [('CodeDream', 3, 6), ('a', 1, 1), ('Z', 1, 1), ('Hello World', 1, 11), ('Hello World', 6, 6), ('abcDEF', 1, 3), ('abcDEF', 4, 6),
     ('Python 3 is FUN!', 1, 16), ('xYz', 2, 3)]
L = string.ascii_letters + '  0123456789'
for n in [100, 1000, 45000, 45000, 30000, 10]:
    s = ''.join(random.choice(L) for _ in range(n))
    s = 'A' + s[1:-1] + 'b' if n > 2 else s
    i = random.randint(1, n); j = random.randint(i, n)
    if n == 45000 and len(T) == 11:
        i, j = 1, n
    T.append((s, i, j))
print(json.dumps([f"{s}\n{i}\n{j}\n" for s, i, j in T]))
