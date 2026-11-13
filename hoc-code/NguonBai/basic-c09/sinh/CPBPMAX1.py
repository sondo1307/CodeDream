import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,1),(1,300),(300,1),(230,230),(230,230),(5,7),(2,2),(10,10),(50,80),(100,100),(3,1000),(1000,3),(200,250),(20,30),(230,230)]
m,n=cases[i]
if i==3: a=[[-100]*n for _ in range(m)]
elif i==14: a=[[100]*n for _ in range(m)]
else: a=[[R(-100,100) for _ in range(n)] for _ in range(m)]
print(m,n);print('\n'.join(' '.join(map(str,r)) for r in a))
