import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,1),(1,10),(2,3),(3,3),(4,3),(200,250),(250,200),(5,5),(10,10),(50,60),(100,100),(3,1000),(1000,3),(7,4),(230,230)]
m,n=cases[i]
if i==14: a=[[1000]*n for _ in range(m)]
else: a=[[R(1,[9,100,1000][i%3]) for _ in range(n)] for _ in range(m)]
print(m,n);print('\n'.join(' '.join(map(str,r)) for r in a))
