import sys,random
t=int(sys.argv[1]);random.seed(5800+t)
if t==0: R=[(1,1,1),(1,1,1)]
elif t==1: R=[(1,2,1),(1,3,1)]
elif t==2: R=[(1,2,1),(1,3,2)]
elif t==3: R=[(5,5,2)]*10
elif t<10:
    n=random.randint(2,30);m=random.choice([2,3,100])
    R=[(random.randint(1,m),random.randint(1,m),random.randint(1,2)) for _ in range(n)]
elif t<13:
    n=random.randint(1000,5000);m=random.choice([3,10,100])
    R=[(random.randint(1,m),random.randint(1,m),random.randint(1,2)) for _ in range(n)]
elif t==13: R=[(random.randint(1,100),random.randint(1,100),random.randint(1,2)) for _ in range(40000)]
else: R=[(random.randint(1,3),random.randint(1,3),1) for _ in range(40000)]
print(len(R));print("\n".join("%d %d %d"%r for r in R))
