import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(0,0),(0,100),(100,100),(1,1),(0,1),(99,100)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(0,100); n=r.randint(m,100)
print(m,n)
