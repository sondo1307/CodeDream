import random,json
random.seed(110)
B=10**6
def mk(a):return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
T=[mk([1,2,3]),mk([B,B,-B]),mk([-B,-B,B]),mk([5]*7),mk(list(range(1,11))),mk(list(range(10,0,-1))),mk([-3,-1,-7,-2,-9])]
T.append(mk([random.randint(-B,B) for _ in range(40000)]))
T.append(mk([random.randint(0,B) for _ in range(40000)]))
while len(T)<15:T.append(mk([random.randint(-random.choice([10,B]),random.choice([10,B])) for _ in range(random.randint(3,50))]))
print(json.dumps(T))
