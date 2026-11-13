import random,json
random.seed(107)
def rq(n):
    l=random.randint(1,n);r=random.randint(l,n);return (l,r)
def mk(a,qs):return '%d %d\n%s\n%s\n'%(len(a),len(qs),' '.join(map(str,a)),'\n'.join('%d %d'%x for x in qs))
T=[mk([1],[(1,1)]),mk([3],[(1,1)]),mk([2]*8,[(1,8),(3,5)]),mk([1,2,3]*5,[(i,i) for i in range(1,16)]+[(1,15)])]
T.append(mk([random.randint(1,3) for _ in range(20000)],[rq(20000) for _ in range(15000)]))
T.append(mk([3]*20000,[(1,20000)]+[rq(20000) for _ in range(15000)]))
while len(T)<15:
    n=random.randint(1,60);T.append(mk([random.randint(1,3) for _ in range(n)],[rq(n) for _ in range(random.randint(1,30))]))
print(json.dumps(T))
