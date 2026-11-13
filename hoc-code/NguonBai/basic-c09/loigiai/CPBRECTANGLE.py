import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);R=np.array(list(map(int,d[1:1+4*n])),dtype=np.int64).reshape(n,4)
    ar=(R[:,2]-R[:,0])*(R[:,3]-R[:,1])
    o=np.lexsort((np.arange(n),-ar));R=R[o]
    x1=R[:,0].copy();y1=R[:,1].copy();x2=R[:,2].copy();y2=R[:,3].copy()
    dp=np.ones(n,dtype=np.int64)
    for i in range(1,n):
        m=(x1[:i]<=x1[i])&(y1[:i]<=y1[i])&(x2[:i]>=x2[i])&(y2[:i]>=y2[i])
        if m.any(): dp[i]=dp[:i][m].max()+1
    print(int(dp.max()))
main()
