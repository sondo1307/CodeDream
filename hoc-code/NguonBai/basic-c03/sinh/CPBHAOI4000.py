import sys,random
t=int(sys.argv[1]);random.seed(5100+t)
G=2*10**9
if t==0: a=[5];k=4
elif t==1: a=[5];k=5
elif t==2: a=[3,3,3];k=0
elif t==3: a=[G,G];k=G
elif t==4: a=[1]*10;k=G
elif t==5: a=[G]*5;k=G-1
elif t<11: n=random.randint(1,30);a=[random.randint(1,100) for _ in range(n)];k=random.randint(0,sum(a))
elif t<13: n=25000;a=[random.randint(1,G) for _ in range(n)];k=random.randint(0,G)
else: n=30000;a=[random.randint(1,200000) for _ in range(n)];k=random.randint(10**8,G)
print(len(a),k);print(*a)
