import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(1,1),(1,100),(100,100),(50,51),(1,2)]
if i<len(fix): m,n=fix[i]
else:
  m=r.randint(1,100); n=r.randint(m,100)
print(m,n)
