import sys,random
t=int(sys.argv[1]); R=random.Random(8600+t)
def rnd(mx):
    return R.randint(1,mx)
n=[1,2,2,5,10,20,50,100,1000,5000,10000,20000,25000,25000,25000][t-1]
if t==1: a=[121]
elif t==2: a=[12,21]
elif t==3: a=[10,1]
elif t==14: a=[R.choice([7,11,1000000001,123,321,1000000000]) for _ in range(n)]
elif t==15: a=[R.randint(1,10**9) for _ in range(n)]
else:
    base=[rnd([10,100,1000,10**5,10**9][min(4,t//3)]) for _ in range(max(1,n//4))]
    a=[]
    for _ in range(n):
        x=R.choice(base)
        if R.random()<0.5:
            y=int(str(x)[::-1])
            if y<=10**9: x=y
        a.append(x)
print(n); print(*a)
