import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,2),(1,15),(14,15),(2,3),(1,14),(13,15)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(1,14); n=r.randint(m+1,15)
print(m,n)
