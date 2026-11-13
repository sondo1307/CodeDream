import sys,random
t=int(sys.argv[1]);random.seed(5900+t)
def gen(n,k):
    good=[random.random()<0.6 for _ in range(n+1)]
    T=[]
    for _ in range(k):
        i=random.randint(1,n);j=random.randint(1,n)
        while j==i: j=random.randint(1,n)
        T.append((i,j,1 if good[i] and good[j] else 0))
    return n,T
if t==0: n,T=2,[]
elif t==1: n,T=2,[(1,2,1)]
elif t==2: n,T=2,[(1,2,0)]
elif t==3: n,T=3,[(1,2,0),(2,3,1),(1,2,0)]
elif t<10: n,T=gen(random.randint(2,15),random.randint(0,20))
elif t<13: n,T=gen(random.randint(100,2000),random.randint(100,2000))
else: n,T=gen(15000,15000)
print(n,len(T))
for x in T: print(*x)
