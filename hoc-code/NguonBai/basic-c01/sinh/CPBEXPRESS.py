import sys, random, json
random.seed(174)
def mk(a): return '%d\n%s\n'%(len(a),'\n'.join(map(str,a)))
T=[mk([1,1,1,1]),mk([1,2,3,4]),mk([10000]*4),mk([10000]*1000),mk([1]*1000),mk([2,2,2,2,2]),mk([1,1,10000,1,1]),mk([1,1,100,100,100,1,1]),
   mk([3,1,3,1,3]),mk([1]*500+[10000,10000]+[1]*498)]
T.append(mk([random.randint(1,10000) for _ in range(1000)]))
while len(T)<15:
    n=random.randint(4,30); T.append(mk([random.randint(1,random.choice([3,20,10000])) for _ in range(n)]))
print(json.dumps(T))
