import random,json
random.seed(111)
B=10**9
def mk(a):return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
T=[mk([1,1,1]),mk([B,B,B]),mk([B,1,1]),mk([1,1,B,1]),mk(list(range(10,0,-1))),mk(list(range(1,11))),mk([5]*8)]
T.append(mk([random.randint(1,B) for _ in range(30000)]))
T.append(mk(sorted([random.randint(1,B) for _ in range(30000)],reverse=True)))
while len(T)<15:T.append(mk([random.randint(1,random.choice([10,B])) for _ in range(random.randint(3,50))]))
print(json.dumps(T))
