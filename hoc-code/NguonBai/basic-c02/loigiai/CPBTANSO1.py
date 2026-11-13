import sys
from collections import Counter
d=sys.stdin.buffer.read().split()
n=int(d[0]); c=Counter(map(int,d[1:1+n]))
sys.stdout.write(''.join('%d %d\n'%(k,c[k]) for k in sorted(c)))
