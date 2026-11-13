import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

ns=[1,2,3,2000,2000,10,50,100,500,1000,2000,7,1,30,2000]
n=ns[i]
if i==3: t=[100000]*n;r=[1]*(n-1)
elif i==4: t=[1]*n;r=[100000]*(n-1)
elif i==6: t=[5]*n;r=[5]*(n-1)
else:
  mx=[10,100,100000][i%3];t=[R(1,mx) for _ in range(n)];r=[R(1,2*mx) for _ in range(n-1)]
print(n);print(*t);print(*r)
