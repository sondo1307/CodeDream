import sys
import numpy as np
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    a=np.array(list(map(int,t[1:n+1])),dtype=np.int64)
    tot=n*(n+1)//2
    # K: pair sums a[x]+a[y] (x<=y) packed with the larger index y
    K=np.empty(tot,dtype=np.int64)
    # Q: needed values a[i]-a[x] (x<i) packed with i
    Q=np.empty(tot-n,dtype=np.int64)
    pk=0; pq=0
    for y in range(n):
        K[pk:pk+y+1]=(a[:y+1]+a[y])*8192+y; pk+=y+1
        if y: Q[pq:pq+y]=(a[y]-a[:y])*8192+y; pq+=y
    K.sort(); Q.sort()
    base=(Q>>13)<<13
    p=np.searchsorted(K,base); m=len(K); p[p>=m]=m-1
    k=K[p]
    ok=((k>>13)==(Q>>13))&((k&8191)<(Q&8191))
    print(len(np.unique(Q[ok]&8191)))
main()
