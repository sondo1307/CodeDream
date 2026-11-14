import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(1000,1000),(1000,10**6),(10**6,1000),(10**6,10**6),(5000,1000),(4999,1000),(6000,1000),(10000,1000),(9999,1000),(3000,2000)]
if i<len(c): n,x=c[i]
else: n,x=random.randint(1000,10**6),random.randint(1000,20000)
print(n);print(x)
