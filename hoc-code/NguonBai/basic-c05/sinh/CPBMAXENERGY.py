import random,json
random.seed(115)
B=10**6
def mk(a):return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
T=[mk([1,2,3]),mk([1,3,2]),mk([5,5,5]),mk([-B,0,B]),mk([B,-B,B]),mk([-B,B,-B]),mk([B,0,-B,B,0,-B]),mk(list(range(10))),mk([3,1,4,1,5,9,2,6])]
T.append(mk([random.randint(-B,B) for _ in range(40000)]))
T.append(mk([random.randint(-5,5) for _ in range(40000)]))
while len(T)<15:T.append(mk([random.randint(-random.choice([10,B]),random.choice([10,B])) for _ in range(random.randint(3,40))]))
print(json.dumps(T))
