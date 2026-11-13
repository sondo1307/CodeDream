import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

ns=[1,1,2,3,20000,20000,10,100,1000,5000,15000,4,7,2,50]
n=ns[i]
if i==1: rows=[(0,0,0)]
elif i==4: rows=[(1000,1000,1000)]*n
elif i==13: rows=[(1000,0,0),(1000,0,0)]
elif i==14: rows=[(R(0,1000),0,0) for _ in range(n)]
else:
  mx=[10,1000,1000][i%3];rows=[(R(0,mx),R(0,mx),R(0,mx)) for _ in range(n)]
print(n);print('\n'.join('%d %d %d'%r for r in rows))
