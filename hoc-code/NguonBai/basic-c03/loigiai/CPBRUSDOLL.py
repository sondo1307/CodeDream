import sys
from bisect import insort, bisect_left
from operator import lt
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
L=[];R=[];best=-1
for K in range(1,n//2+1):
    # left = a[0..K-1], right = a[K..2K-1]
    insort(L,a[K-1])
    if K>1:
        del R[bisect_left(R,a[K-1])]
        insort(R,a[2*K-2])
    insort(R,a[2*K-1])
    if all(map(lt,L,R)): best=K
print(best)
