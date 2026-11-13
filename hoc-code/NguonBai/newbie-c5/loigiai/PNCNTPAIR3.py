import sys
from collections import Counter
d=sys.stdin.buffer.read().split();n=int(d[0]);x=int(d[1])
c=Counter(map(int,d[2:2+n]));r=0
for v,k in c.items():
    w=x-v
    if v<w: r+=k*c.get(w,0)
    elif v==w: r+=k*(k-1)//2
print(r)
