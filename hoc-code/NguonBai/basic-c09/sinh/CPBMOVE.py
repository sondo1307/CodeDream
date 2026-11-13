import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,1),(1,200),(200,1),(200,200),(150,200),(5,5),(10,20),(50,50),(100,100),(2,2),(3,1000),(1000,3),(200,180),(30,40),(200,200)]
m,n=cases[i]
if i==3: a=[[-10000]*n for _ in range(m)]
elif i==14: a=[[10000]*n for _ in range(m)]
elif i==0: a=[[-7]]
else: a=[[R(-10000,10000) if i%2 else R(-10,10) for _ in range(n)] for _ in range(m)]
print(m,n);print('\n'.join(' '.join(map(str,r)) for r in a))
