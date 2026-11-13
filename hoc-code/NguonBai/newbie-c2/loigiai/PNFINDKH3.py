import sys
d=list(map(int,sys.stdin.buffer.read().split()))
def blk(n,k,m):
    b=(k-1)//m;p=(k-1)%m;s=b*m+1;e=min(b*m+m,n)
    return s+p if b%2==0 else e-p
n,k,m=d[:3];print(blk(n,k,m) if 1<=k<=n else -1)
