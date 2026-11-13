import sys,random
t=int(sys.argv[1]);random.seed(5000+t)
M=30000
if t==0: n,m=1,1
elif t==1: n,m=1,5
elif t==2: n,m=5,5
elif t<10: n=random.randint(1,30);m=random.randint(n,40)
elif t==10: n,m=10,10
elif t<13: n=random.randint(100,1000);m=random.randint(n,2000)
else: n=random.randint(15000,20000);m=25000
if t==10: d=[30000]*n;v=[30000]*m
else:
    hi=random.choice([10,30000]) if t>=3 else 30000
    d=[random.randint(1,hi) for _ in range(n)];v=[random.randint(1,hi) for _ in range(m)]
print(n,m);print(*d);print(*v)
