# Sinh test cho mpcountch1
import json, random, string
random.seed(172)
T = ['Ngay02tHAng09naM1945@', 'a', 'A', '7', '@#$%', 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz', '0123456789', 'Hello World 2025!']
L = string.ascii_letters + string.digits + '!@#$%^&*()_+-=.,'
for n in [50, 1000, 45000, 44999, 5000, 300]:
    T.append('Z' + ''.join(random.choice(L) for _ in range(n - 2)) + '9')
print(json.dumps([t + '\n' for t in T]))
