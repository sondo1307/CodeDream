import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[(1,1),(1,10**9),(10**9,10**9),(10**9,999999999),(7,7),(12,4),(4,12),(536870912,10**9),(999999937,999999929)]
if i<len(c): a,b=c[i]
else:
    g=random.randint(1,1000); a,b=g*random.randint(1,10**6),g*random.randint(1,10**6)
print(a);print(b)
