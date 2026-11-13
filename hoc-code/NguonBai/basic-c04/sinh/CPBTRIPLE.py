import sys,random
t=int(sys.argv[1]); R=random.Random(8900+t)
cfg={1:(3,3),2:(3,2),3:(5,2),4:(10,3),5:(50,2),6:(200,2),7:(200,5),8:(1000,3),9:(5000,2),10:(20000,2),11:(25000,2),12:(25000,200000),13:(25000,3),14:(25000,2),15:(25000,10)}
n,X=cfg[t]
if X<3 and t!=2: pass
X=max(X,3)
if t==1: a=[1,3,9]
elif t==2: a=[9,3,1]
elif t==3: a=[0,0,0,0,0]
elif t==12: a=[R.choice([1,200000,0,-1,-200000]) for _ in range(n)]
elif t==14: a=[0]*n
elif t==11: a=[R.randint(-10**9,10**9) for _ in range(n)]
else:
    base=[R.choice([1,-1,3,5,-7,0,R.randint(-50,50)]) for _ in range(5)]
    a=[]
    for _ in range(n):
        b=R.choice(base); e=R.randint(0,3); v=b*X**e
        if abs(v)>10**9: v=b
        a.append(v)
print(n,X); print(*a)
