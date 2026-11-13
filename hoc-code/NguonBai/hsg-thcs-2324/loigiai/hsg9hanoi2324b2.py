import sys
from math import gcd
a, b = map(int, sys.stdin.read().split()[:2])
g = gcd(a, b)
if g == 1:
    print(-1)
else:
    p = None
    i = 2
    while i * i <= g:
        if g % i == 0:
            p = i
            break
        i += 1
    if p is None:
        p = g
    print(g // p)
