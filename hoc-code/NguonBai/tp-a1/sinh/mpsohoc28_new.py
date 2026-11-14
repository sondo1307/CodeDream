import random, sys
from math import gcd
i = int(sys.argv[1]); random.seed(i)
# n/2 chia het cho (a'+b') voi a'/b' la a/b toi gian (phan so co the chua toi gian)
fixed = [(1,1,1),(2500,1,1),(1,1,4999),(1,4999,1),(1,2,3),(1000,2,3),(5,1,2),(1,2500,2500),(1250,1,3),(1,2,2),(3,4,6),(1,10000,10000)]
if i < len(fixed): k, a, b = fixed[i]
else:
    a = random.randint(1, 50); b = random.randint(a, 100)
    g = gcd(a, b)
    k = random.randint(1, 5000 // ((a + b) // g))
g = gcd(a, b)
print(2*k*((a+b)//g)); print(a); print(b)
