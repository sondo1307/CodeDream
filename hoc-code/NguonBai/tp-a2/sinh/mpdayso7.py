# Sinh test cho mpdayso7: in danh sach input dang JSON
import json
import random
random.seed(39)
T = [(1,1,1),(1,10**9,10**9),(2,1,10**9),(10**9,1,10**9),(10**9,1,1),(5,2,34),(3,5,5),(2,7,8),(10**9,10**9,10**9)]
while len(T) < 15:
    n = random.randint(2, 10**5); d = random.randint(0, (10**9 - 1)//(n-1)); x = random.randint(1, 10**9 - (n-1)*d)
    T.append((n, x, x + (n-1)*d))
inputs = ['%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
