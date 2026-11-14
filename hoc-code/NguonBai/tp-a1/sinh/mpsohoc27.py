import random, sys
from math import gcd
i = int(sys.argv[1]); random.seed(i)
# n = k*(a'+b') voi a/b = a'/b' toi gian (phan so co the chua toi gian)
fixed = [(1,1,2),(1,5000,5000),(2,1,1),(1,1,9999),(1,9999,1),(2500,2,2),(10,3,5),(7,7,7),(1,2,4),(3,6,9),(5,10,4)]
if i < len(fixed): k, a, b = fixed[i]
else:
    a = random.randint(1, 100); b = random.randint(1, 100)
    g = gcd(a, b)
    k = random.randint(1, 10000 // ((a + b) // g))
g = gcd(a, b)
print(k*((a+b)//g)); print(a); print(b)
