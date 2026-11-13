import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1])
    a=np.array(d[2:2+n],dtype=np.int64);b=np.array(d[2+n:2+2*n],dtype=np.int64)
    lo,hi=0,int(b.max())+k+1
    while lo<hi:
        mid=(lo+hi+1)//2
        need=int(np.maximum(a*mid-b,0).sum())
        if need<=k: lo=mid
        else: hi=mid-1
    print(lo)
main()
