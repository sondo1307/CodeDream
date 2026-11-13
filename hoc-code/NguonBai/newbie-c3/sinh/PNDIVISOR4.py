import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(0,2),(2,2),(4,4),(0,200000),(990000,1000000),(1,100),(0,10),(999990,999999)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(0,999000); n=min(1000000,m+r.randint(2,5000))
print(m,n)
