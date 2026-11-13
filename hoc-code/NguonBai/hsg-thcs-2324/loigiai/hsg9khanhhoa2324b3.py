import sys
from collections import Counter
d=sys.stdin.buffer.read().split()
n=int(d[0]); c=Counter(d[1:1+n])
pairs=[]
for v,k in c.items():
    v=int(v); t=k//2
    pairs.extend([v]*min(t,2))
pairs.sort(reverse=True)
print(2*(pairs[0]+pairs[1]) if len(pairs)>=2 else -1)
