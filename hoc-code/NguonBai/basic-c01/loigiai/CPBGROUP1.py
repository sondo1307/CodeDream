import sys
n,k,m=map(int,sys.stdin.read().split()[:3])
cyc=2*(n-1)
C=m//(k*cyc)
res=[2*C*k]*(n+1)
res[1]=C*k;res[n]=C*k
m-=C*k*cyc
order=list(range(1,n+1))+list(range(n-1,1,-1))
for g in order:
    if m<=0:break
    t=min(k,m);res[g]+=t;m-=t
print(' '.join(map(str,res[1:])))
