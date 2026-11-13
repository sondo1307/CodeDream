import sys,random
t=int(sys.argv[1]);random.seed(5700+t)
from math import gcd
def cnt(n): return 1+sum(1 for b in range(1,n+1) for a in range(0,b+1) if gcd(a,b)==1) if n<=60 else None
def tot(n):
    ph=list(range(n+1))
    for i in range(2,n+1):
        if ph[i]==i:
            for j in range(i,n+1,i): ph[j]-=ph[j]//i
    return 1+sum(ph[1:])
C=[(2,1),(2,3),(2,2),(5,11),(1000,1),(1000,tot(1000)),(1000,tot(1000)//2),(7,10)]
if t<len(C): n,k=C[t]
else:
    n=random.randint(2,1000) if t<13 else 1000
    k=random.randint(1,tot(n))
print(n,k)
