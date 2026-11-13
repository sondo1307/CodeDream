import sys
from collections import Counter
d=sys.stdin.buffer.read().split()
n=int(d[0]); c=Counter(map(int,d[1:1+n]))
m=max(c.values()); print(min(k for k in c if c[k]==m))
