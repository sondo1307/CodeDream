import random,json
random.seed(109)
B=10**9
def mk(a):return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
T=[mk([5,3]),mk([3,5]),mk([-B,B]),mk([B,-B]),mk([7]*6),mk(list(range(10,0,-1))),mk(list(range(-5,6))),mk([5,1,9,-3,4,2])]
T.append(mk([random.randint(-B,B) for _ in range(28000)]))
T.append(mk(sorted([random.randint(-B,B) for _ in range(30000)],reverse=True)))
while len(T)<15:T.append(mk([random.randint(-random.choice([10,B]),random.choice([10,B])) for _ in range(random.randint(2,50))]))
print(json.dumps(T))
