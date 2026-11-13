import sys,random
i=int(sys.argv[1]);random.seed(22000+i)
good=[2,3,5,7,23,29,31,37,53,59,71,73,233,239,293,311,313,317,373,593,599,719,733,739,797,2333,2339,2393,2399,2939,3119,3137,3733,3739,3793,3797,5939,7193,7331,7333,7393,23333,23339,31193,31379,37337,37339,37397,59393,59399,71933,73331,73939,233993,239933,293999,373379,373393,593933,593993,719333,739391,739393,739397,739399]
if i==0: a=[1];q=[(1,1)]
elif i==1: a=[2];q=[(1,1)]
elif i==2: a=[59,12,57,53,23,313];q=[(1,3),(2,5),(3,6),(1,6)]
else:
    n=[10,50,200,1000,1000,1000,1000,15000,15000,15000,15000,15000][i-3]
    V=1000 if i<9 else 10**6
    m=[10,50,200,1000,1000,1000,1000,15000,15000,15000,15000,15000][i-3]
    a=[]
    for _ in range(n):
        r=random.random()
        if r<0.4:
            g=[x for x in good if x<=V]; a.append(random.choice(g))
        elif r<0.6:
            g=[x for x in good if x<=V//10]; a.append(random.choice(g)*10+random.randint(0,9))
        else: a.append(random.randint(1,V))
    if i==14: a=[10**6]*n
    q=[]
    for _ in range(m):
        u=random.randint(1,n);v=random.randint(u,n);q.append((u,v))
print(len(a));print(*a);print(len(q))
print('\n'.join(f"{u} {v}" for u,v in q))
