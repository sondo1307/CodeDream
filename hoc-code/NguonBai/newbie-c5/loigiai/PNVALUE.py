import sys
from collections import Counter
d=sys.stdin.buffer.read().split();n=int(d[0])
print(sum(1 for v in Counter(d[1:1+n]).values() if v>=2))
