import sys,random
i=int(sys.argv[1]);random.seed(18000+i)
fix=[1,2,3,216,101,1000,10**9,999999999,1000000001-11,20,198+18]
if i<len(fix): n=fix[i]
elif i<13: n=random.randint(1,1000)
else:
    x=random.randint(1000,10**9-100); n=min(10**9,x+sum(map(int,str(x))))
print(n)
