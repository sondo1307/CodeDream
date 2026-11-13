import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,1),(1000000,1000000),(7,1000000),(999999,1000000),(500000,1000000),(1,20),(3,3),(13,1000000)]
if i<len(fix): m,n=fix[i]
else:
  n=r.randint(1,100000); m=r.randint(max(1,n//2000),n)
print(m,n)
