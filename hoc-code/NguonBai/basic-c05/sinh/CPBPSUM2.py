import random,json
random.seed(106)
def rq(n):
    l=random.randint(1,n);r=random.randint(l,n);return (l,r)
def mk(a,qs):return '%d %d\n%s\n%s\n'%(len(a),len(qs),' '.join(map(str,a)),'\n'.join('%d %d'%x for x in qs))
T=[mk([1],[(1,1)]),mk([10**9]*5,[(1,5),(3,3),(2,4)]),mk(list(range(1,11)),[(i,i) for i in range(1,11)]+[(1,10)])]
T.append(mk([random.randint(1,10**9) for _ in range(20000)],[rq(20000) for _ in range(10000)]))
T.append(mk([10**9]*12000,[(1,12000)]*3000+[rq(12000) for _ in range(9000)]))
while len(T)<15:
    n=random.randint(1,60);T.append(mk([random.randint(1,random.choice([10,10**9])) for _ in range(n)],[rq(n) for _ in range(random.randint(1,30))]))
print(json.dumps(T))
