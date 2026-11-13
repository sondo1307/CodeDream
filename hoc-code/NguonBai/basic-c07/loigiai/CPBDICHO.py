import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);S=int(d[1])
    a=np.array(d[2:2+n],dtype=np.int64);idx=np.arange(1,n+1,dtype=np.int64)
    def cost(k):
        if k==0: return 0
        c=a+idx*k
        return int(np.partition(c,k-1)[:k].sum())
    lo,hi=0,n
    while lo<hi:
        mid=(lo+hi+1)//2
        if cost(mid)<=S: lo=mid
        else: hi=mid-1
    print(lo,cost(lo))
main()
