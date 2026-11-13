import sys
d=sys.stdin.buffer.read().split()
from math import gcd
n=int(d[0]);g=0
for x in d[1:1+n]: g=gcd(g,int(x))
print(g)
