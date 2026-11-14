import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(0,1),(0,10**6),(1,1),(10**6,10**6),(10**6,1),(1,10**6),(7,7),(999983,10**6),(720720,360360)]
if i<len(c): a,b=c[i]
else: a,b=random.randint(0,10**6),random.randint(1,10**6)
print(a);print(b)
