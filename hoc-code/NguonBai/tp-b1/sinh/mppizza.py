import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(1,1),(8,1),(1,8),(7,1),(9,1),(10**9,100),(10**9,1),(1,100),(4,2),(3,5)]
if i<len(c): n,a=c[i]
else: n,a=random.randint(1,10**random.randint(1,9)),random.randint(1,100)
print(n);print(a)
