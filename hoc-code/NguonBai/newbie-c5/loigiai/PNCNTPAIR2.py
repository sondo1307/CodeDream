import sys
from collections import Counter
d=sys.stdin.buffer.read().split();n=int(d[0])
print(sum(v*(v-1)//2 for v in Counter(d[1:1+n]).values()))
