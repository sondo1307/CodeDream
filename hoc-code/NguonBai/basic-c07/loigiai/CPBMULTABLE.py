import sys
import numpy as np
def main():
    m,n,k=map(int,sys.stdin.read().split())
    if m>n: m,n=n,m
    i=np.arange(1,m+1,dtype=np.int64)
    lo,hi=1,m*n
    while lo<hi:
        mid=(lo+hi)//2
        if int(np.minimum(n,mid//i).sum())>=k: hi=mid
        else: lo=mid+1
    print(lo)
main()
