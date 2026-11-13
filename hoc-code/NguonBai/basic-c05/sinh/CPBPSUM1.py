import random,json
random.seed(105)
def mk(a,qs):return '%d %d\n%s\n%s\n'%(len(a),len(qs),' '.join(map(str,a)),'\n'.join(map(str,qs)))
T=[mk([1],[1]),mk([10**9]*5,[1,5,3]),mk([1]*10,list(range(1,11))),mk([10**9]*1000,[1000,1,500])]
T.append(mk([random.randint(1,10**9) for _ in range(15000)],[random.randint(1,15000) for _ in range(15000)]))
T.append(mk([random.randint(1,10**9) for _ in range(15000)],[15000]*5000+[1]*5000+[random.randint(1,15000) for _ in range(10000)]))
while len(T)<15:
    n=random.randint(1,60);T.append(mk([random.randint(1,random.choice([10,10**9])) for _ in range(n)],[random.randint(1,n) for _ in range(random.randint(1,30))]))
print(json.dumps(T))
