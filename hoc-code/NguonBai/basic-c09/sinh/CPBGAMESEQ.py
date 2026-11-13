import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,1),(1,5),(2,1),(10000,10),(10000,1),(10,3),(100,10),(1000,2),(5000,5),(10000,7),(20,10),(3,3),(50,1),(8,2),(10000,10)]
n,k=cases[i]
if i==4: a=[R(-999,999) for _ in range(n)]
elif i==12: a=[-5]*n; a[0]=0
elif i==14: a=[999]*n
elif i==3: a=[R(-999,200) for _ in range(n)]
else: a=[R(-999,999) for _ in range(n)]
# ensure a reachable non-negative score so the answer is >= 0 in every interpretation
if max(a[:k])<0: a[random.randrange(min(k,n))]=R(0,999)
print(n,k);print(*a)
