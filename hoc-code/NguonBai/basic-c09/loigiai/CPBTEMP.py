import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);a=np.array(list(map(int,d[1:1+n])),dtype=np.int64)
    INF=np.int64(1<<60)
    dp=np.full(n,INF,dtype=np.int64);dp[0]=0
    for i in range(1,n):
        ok=a[:i]<a[i]
        if ok.any():
            v=np.maximum(dp[:i],a[i]-a[:i]);v[~ok]=INF
            dp[i]=v.min()
    print(int(dp[n-1]))
main()
