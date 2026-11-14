import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(1,1,1),(5,7,1),(5,7,2),(5,7,3),(10**5,10**5,10**6),(10**5,1,10**6),(1,10**5,999999),(3,3,7),(100,200,4)]
if i<len(c): a,b,n=c[i]
else: a,b,n=random.randint(1,10**5),random.randint(1,10**5),random.randint(1,10**6)
print(a);print(b);print(n)
