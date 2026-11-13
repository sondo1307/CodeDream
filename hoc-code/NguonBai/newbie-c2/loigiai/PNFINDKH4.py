import sys
d=list(map(int,sys.stdin.buffer.read().split()))
def solve(n,k,m,dd):
    if k<1 or k>n: return -1
    q,rem=divmod(n,m)
    # residue ranges in order: [dd,m-1] then [0,dd-1]
    segs=[]
    for L,R in ((dd,m-1),(0,dd-1)):
        if L>R: continue
        for lo,hi,c in ((0,0,q),(1,rem,q+1),(rem+1,m-1,q)):
            a=max(L,lo);b=min(R,hi)
            if a<=b and c>0: segs.append((a,b,c))
    for a,b,c in segs:
        tot=(b-a+1)*c
        if k<=tot:
            r=a+(k-1)//c;i=(k-1)%c
            return r+i*m if r>=1 else (i+1)*m
        k-=tot
    return -1
n,k,m=d[:3];print(solve(n,k,m,1%m))
