import sys
import numpy as np
d=sys.stdin.buffer.read().split();n=int(d[0])
a=np.sort(np.array(d[1:1+n],dtype=np.int64));r=0
for k in range(2,n):
    p=a[:k];idx=np.searchsorted(p,a[k]-p,side='right')
    c=np.arange(k)-idx;r+=int(c[c>0].sum())
print(r)
