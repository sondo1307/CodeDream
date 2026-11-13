import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0])
    a=np.array(d[1:1+n*n],dtype=np.int64).reshape(n,n)
    # C[r][c] = sum of rows < r in column c (prefix over rows)
    C=np.zeros((n+1,n),dtype=np.int64);C[1:]=np.cumsum(a,axis=0)
    best=None;bpos=None
    iu=np.triu_indices(n+1,1)  # (c1-1, c2) pairs with c1-1 < c2
    for r1 in range(n):
        S=C[r1+1:]-C[r1]                     # (n-r1, n) column sums for r2=r1..n-1
        P=np.zeros((S.shape[0],n+1),dtype=np.int64);P[:,1:]=np.cumsum(S,axis=1)
        V=P[:,iu[1]]-P[:,iu[0]]              # (rows, pairs)
        m=V.max()
        if best is None or m>best:
            best=int(m)
            ri,pi=np.nonzero(V==m)
            c1=iu[0][pi];c2=iu[1][pi]
            o=np.lexsort((c2,ri,c1))[0]
            bpos=(r1+1,int(c1[o])+1,r1+int(ri[o])+1,int(c2[o]))
    print(*bpos);print(best)
main()
