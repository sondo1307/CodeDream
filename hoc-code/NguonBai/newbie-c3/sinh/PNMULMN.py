import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,1),(1,15),(15,15),(2,15),(7,8),(1,13)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(1,15); n=r.randint(m,15)
print(m,n)
