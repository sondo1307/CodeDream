import sys, random, json
random.seed(166)
def mk(n,d,v): return '%d %d\n%s\n'%(n,d,' '.join(map(str,v)))
T=[mk(1,1,[1]),mk(2,1,[1,2]),mk(2,2,[1,2]),mk(3,6,[1,2,3]),mk(5,10,[5,5,5,5,5]),mk(5,10,[1,2,3,4,5]),mk(5,100,[5,4,3,2,1])]
T.append(mk(1000,10**9,[random.randint(1,1000) for _ in range(1000)]))
T.append(mk(1000,1000,[random.randint(1,1000) for _ in range(1000)]))
T.append(mk(1000,10**9,list(range(1,1001))))
T.append(mk(1000,12,[random.choice([1,2,3,4,6,12]) for _ in range(1000)]))
while len(T)<15:
    n=random.randint(5,60); T.append(mk(n,random.randint(1,200),[random.randint(1,20) for _ in range(n)]))
print(json.dumps(T))
