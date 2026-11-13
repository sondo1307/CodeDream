import random,json
random.seed(108)
M=10**5
def rq(m=M):
    l=random.randint(1,m);r=random.randint(l,m);return (l,r)
def mk(qs):return '%d\n%s\n'%(len(qs),'\n'.join('%d %d'%x for x in qs))
T=[mk([(1,1)]),mk([(2,2)]),mk([(1,M),(M,M),(99991,M),(4,4),(1,2)]),mk([(i,i) for i in range(1,31)]),mk([(14,16),(24,28),(90,96)])]
T.append(mk([rq() for _ in range(20000)]))
T.append(mk([(1,M)]*10000+[rq() for _ in range(15000)]))
while len(T)<15:T.append(mk([rq(random.choice([50,1000,M])) for _ in range(random.randint(1,30))]))
print(json.dumps(T))
