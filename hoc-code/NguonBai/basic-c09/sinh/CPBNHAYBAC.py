import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,0),(2,0),(2,1),(10000,0),(10000,10),(5,2),(100,10),(1000,5),(10,1),(9999,3),(20,0),(50,10),(10000,1),(7,3),(4,1)]
n,k=cases[i]
if i==2: bad=[2]
elif i==8: bad=[10]
elif i==14: bad=[3]
elif i==13: bad=[3,4,6]
elif i==5: bad=[2,3]
else:
  while True:
    bad=random.sample(range(2,n+1),k)
    sb=sorted(bad)
    if n not in bad and all(b-a>1 for a,b in zip(sb,sb[1:])): break
print(n,k)
if k: print(*bad)
