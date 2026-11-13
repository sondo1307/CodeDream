import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[(0,0),(0,15),(15,15),(7,15),(8,15),(1,15),(1,1),(14,15)]
if i<len(fix): k,n=fix[i]
else:
  n=r.randint(0,15); k=r.randint(0,n)
print(k,n)
