import sys
import numpy as np
data=sys.stdin.buffer.read().split()
m,n=int(data[0]),int(data[1])
a=np.array(data[2:2+m*n],dtype=np.int64).reshape(m,n)
P=np.full((m+2,n+2),-(10**18),dtype=np.int64)
P[1:-1,1:-1]=a
ok=np.ones((m,n),dtype=bool)
for dx in (-1,0,1):
    for dy in (-1,0,1):
        if dx==0 and dy==0: continue
        ok &= a>=P[1+dx:1+dx+m,1+dy:1+dy+n]
print(int(ok.sum()))
