import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,1),(100,1),(100,100),(51,50),(2,1)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(1,100); n=r.randint(1,m)
print(m,n)
