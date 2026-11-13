import sys
A,B=map(int,sys.stdin.read().split()[:2])
MAXS=81*9
def nxt(x):
    s=0
    while x: x,d=divmod(x,10); s+=d*d
    return s
happy=[False]*(MAXS+1)
for t in range(1,MAXS+1):
    x=t;seen=set()
    while x!=1 and x not in seen:
        seen.add(x);x=nxt(x)
    happy[t]=(x==1)
def count(X):
    # numbers in [0,X] whose digit-square-sum s is happy (s=0 -> no)
    if X<0: return 0
    ds=list(map(int,str(X)))
    L=len(ds)
    # ways[r][s]: count of r free digits giving square sum s
    ways=[[0]*(MAXS+1) for _ in range(L+1)]
    ways[0][0]=1
    for r in range(1,L+1):
        p=ways[r-1];c=ways[r]
        for s in range(MAXS+1):
            if p[s]:
                v=p[s]
                for d in range(10):
                    c[s+d*d]+=v
    res=0;pre=0
    for i,d in enumerate(ds):
        r=L-i-1
        for x in range(d):
            base=pre+x*x
            w=ways[r]
            for s in range(MAXS+1-base):
                if w[s] and happy[base+s]: res+=w[s]
        pre+=d*d
    if happy[pre]: res+=1
    return res
print(count(B)-count(A-1))
