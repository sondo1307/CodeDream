import sys,random
t=int(sys.argv[1]); R=random.Random(8400+t)
def tm(s): return "%02d%02d%02d"%(s//3600,s%3600//60,s%60)
sizes=[1,1,2,3,5,10,20,50,100,500,1000,3000,5000,8000,8000]
n=sizes[t-1]; npool=[2,2,2,3,3,5,5,10,20,50,100,1000,200,8000,5][t-1]
pool=[''.join(R.choice('0123456789') for _ in range(10)) for _ in range(npool)]
L=[]
for i in range(n):
    a=R.choice(pool); b=R.choice(pool)
    while b==a and npool>1: b=R.choice(pool)
    if t==1: s,e=0,86399
    elif t==2: s=e=R.randint(0,86399)
    else:
        s=R.randint(0,86399); e=min(86399,s+R.choice([R.randint(0,60),R.randint(0,3600),R.randint(0,86399)]))
    L.append(f"{a} {b} {tm(s)} {tm(e)}")
print(n); print('\n'.join(L))
