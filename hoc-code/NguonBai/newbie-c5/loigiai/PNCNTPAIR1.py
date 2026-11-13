import sys
d=sys.stdin.buffer.read().split()
from collections import Counter
n=int(d[0]);c=Counter(d[1+n:1+2*n])
print(sum(c[v] for v in d[1:1+n]))
