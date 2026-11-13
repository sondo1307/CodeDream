import sys
from collections import Counter
d=sys.stdin.buffer.read().split()
n=int(d[0])
c=Counter(d[1:1+2*n:2])
print(sum(k*(k-1)//2 for k in c.values()))
