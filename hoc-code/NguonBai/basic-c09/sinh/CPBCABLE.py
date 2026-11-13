import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

ns=[2,3,4,25000,25000,6,10,100,1000,5000,20000,5,8,3,25000]
n=ns[i]
if i==3: a=[40]*(n-1)
elif i==4: a=[R(1,80) for _ in range(n-1)]
elif i==14: a=[R(1,2) for _ in range(n-1)]
else:
  mx=min(10**6//(n-1),[5,100,10**6][i%3]);a=[R(1,max(1,mx)) for _ in range(n-1)]
print(n);print('\n'.join(map(str,a)))
