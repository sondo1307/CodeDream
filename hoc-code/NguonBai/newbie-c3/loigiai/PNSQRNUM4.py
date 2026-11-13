import sys
d=sys.stdin.buffer.read().split()
from math import isqrt
n=int(d[0]);c=0
for x in d[1:1+n]:
    v=int(x);r=isqrt(v)
    if r*r==v:c+=1
print(c)
