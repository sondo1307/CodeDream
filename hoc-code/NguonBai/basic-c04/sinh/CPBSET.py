import sys,random
t=int(sys.argv[1]); R=random.Random(9200+t)
m=[1,3,10,20,50,100,300,1000,5000,10000,20000,25000,25000,25000,25000][t-1]
V=[1,3,5,10,10,20,100,1000,10**9,10,10**4,10**9,10**9,1000,5][t-1]
ops=[]
if t==1: ops=["3"]
elif t==2: ops=["1 -1000000000","7 -1000000000","8 -1000000000"]
else:
    for _ in range(m):
        o=R.choices(range(1,9),weights=[4,2,1,1,1,1,1,1])[0]
        ops.append(str(o) if o in (3,4) else f"{o} {R.randint(-V,V)}")
print('\n'.join(ops)); print(0)
