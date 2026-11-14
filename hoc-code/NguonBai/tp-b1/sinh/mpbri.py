import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(1,1),(9,1000),(1,1000),(9,1),(2,2),(3,10),(9,999),(7,123)]
if i<len(c): n,k=c[i]
else: n,k=random.randint(1,9),random.randint(1,1000)
print(n);print(k)
