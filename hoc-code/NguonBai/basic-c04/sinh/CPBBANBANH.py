import sys,random
t=int(sys.argv[1]); R=random.Random(8800+t)
n=[1,2,2,3,5,10,100,1000,2000,5000,10000,14000,14000,14000,14000][t-1]
P=[]
for i in range(n):
    if t==2: P.append((1,1))
    elif t==3: P.append((5,3) if i==0 else (3,5))
    elif t==12: P.append((10**9,10**9))
    elif t==13: a=R.randint(1,10**9); b=R.randint(1,10**9); P.append((a,b))
    else:
        d=R.randint(-[1,3,10,1000,3][t%5],[1,3,10,1000,3][t%5])
        b=R.randint(10,10**9-2000); P.append((b+d,b))
print(n); print('\n'.join(f"{a} {b}" for a,b in P))
