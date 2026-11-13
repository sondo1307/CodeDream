import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(0,0),(0,1),(6,6),(2,2),(0,1000000),(1000000,1000000),(1,1000000),(999994,1000000)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(0,1000000); n=r.randint(m,1000000)
print(m,n)
