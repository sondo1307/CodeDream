import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,1),(15,15),(3,3),(5,5),(1000000,1000000),(1000000,950000),(30,1),(100,1),(999999,999990)]
if i<len(fix): n,m=fix[i]
else:
  m=r.randint(1,1000000); n=min(1000000,m+r.randint(0,2000))
print(n,m)
